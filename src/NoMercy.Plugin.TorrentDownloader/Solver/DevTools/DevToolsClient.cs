using System.Buffers;
using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace NoMercy.Plugin.TorrentDownloader.Solver.DevTools;

/// <summary>Chrome answered a command with an error.</summary>
public sealed class DevToolsException(string message) : Exception(message);

/// <summary>
/// The DevTools protocol, as far as this plugin speaks it: a command goes out with a number, and the
/// answer that carries the same number is its answer.
/// </summary>
/// <remarks>
/// <para>
/// Events carry no number and are ignored. Nothing here enables any of them: the plugin asks and reads,
/// and <c>Runtime.enable</c> in particular is what a site sees an automated browser by.
/// </para>
/// <para>
/// A channel that closes fails every command still waiting, and every command asked afterwards. A command
/// Chrome never answers fails after <see cref="DefaultTimeout"/>, so a hung Chrome cannot hold a run. One
/// message longer than <see cref="DefaultMaxMessageBytes"/> closes the channel, so no page can make the
/// server's memory grow without end.
/// </para>
/// </remarks>
public sealed class DevToolsClient : IAsyncDisposable
{
    /// <summary>How long Chrome is given to answer one command.</summary>
    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);

    /// <summary>
    /// The most one message from the browser may hold: 32 MB. A page's markup is the largest thing asked
    /// for, and EZTV's measured 680 KB.
    /// </summary>
    public const int DefaultMaxMessageBytes = 32 * 1024 * 1024;

    private readonly IDevToolsSocket _socket;
    private readonly TimeProvider _time;
    private readonly TimeSpan _timeout;
    private readonly ConcurrentDictionary<int, TaskCompletionSource<JsonElement>> _waiting = new();
    private readonly SemaphoreSlim _sending = new(1, 1);
    private readonly CancellationTokenSource _closing = new();
    private readonly Task _listening;
    private readonly int _maxMessageBytes;
    private int _last;
    private volatile bool _closed;
    private string _whyClosed = "The control channel to the browser is closed.";

    public DevToolsClient(IDevToolsSocket socket, TimeProvider? time = null, TimeSpan? timeout = null, int maxMessageBytes = DefaultMaxMessageBytes)
    {
        _socket = socket;
        _time = time ?? TimeProvider.System;
        _timeout = timeout ?? DefaultTimeout;
        _maxMessageBytes = maxMessageBytes;
        _listening = ListenAsync(_closing.Token);
    }

    /// <summary>Whether nothing more can be asked.</summary>
    public bool IsClosed => _closed;

    /// <summary>Done when the channel has closed, which is also how a browser that ends says so.</summary>
    public Task Closed => _listening;

    /// <summary>Sends one command and answers with its <c>result</c>.</summary>
    /// <param name="method">The protocol's name for it, such as <c>Page.navigate</c>.</param>
    /// <param name="parameters">What it takes, or null.</param>
    /// <param name="sessionId">The page it is for, or null for the browser itself.</param>
    /// <param name="ct">The caller's cancellation.</param>
    public async Task<JsonElement> SendAsync(string method, JsonObject? parameters, string? sessionId, CancellationToken ct)
    {
        int id = Interlocked.Increment(ref _last);
        TaskCompletionSource<JsonElement> answer = new(TaskCreationOptions.RunContinuationsAsynchronously);
        _waiting[id] = answer;

        try
        {
            // Asked after it is listed: a channel that closes in between has either failed it or is seen here.
            if (_closed)
            {
                throw Gone();
            }

            byte[] message = Message(id, method, parameters, sessionId);

            await _sending.WaitAsync(ct);

            try
            {
                await _socket.SendAsync(message, ct);
            }
            finally
            {
                _sending.Release();
            }

            return await answer.Task.WaitAsync(_timeout, _time, ct);
        }
        catch (TimeoutException)
        {
            throw new TimeoutException($"The browser did not answer {method} within {(int)_timeout.TotalSeconds} seconds.");
        }
        finally
        {
            _waiting.TryRemove(id, out _);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _closing.CancelAsync();
        await _socket.DisposeAsync();
        await _listening;
    }

    private static byte[] Message(int id, string method, JsonObject? parameters, string? sessionId)
    {
        ArrayBufferWriter<byte> bytes = new();

        using (Utf8JsonWriter writer = new(bytes))
        {
            writer.WriteStartObject();
            writer.WriteNumber("id", id);
            writer.WriteString("method", method);

            if (parameters is not null)
            {
                writer.WritePropertyName("params");
                parameters.WriteTo(writer);
            }

            if (sessionId is not null)
            {
                writer.WriteString("sessionId", sessionId);
            }

            writer.WriteEndObject();
        }

        return bytes.WrittenSpan.ToArray();
    }

    private IOException Gone()
    {
        return new(_whyClosed);
    }

    /// <summary>Reads until the channel closes, putting a message split over several frames together.</summary>
    private async Task ListenAsync(CancellationToken ct)
    {
        ArrayBufferWriter<byte> message = new();

        try
        {
            while (true)
            {
                DevToolsRead read = await _socket.ReceiveAsync(message.GetMemory(16 * 1024), ct);

                if (read.Closed)
                {
                    return;
                }

                message.Advance(read.Count);

                // Looked at with every frame: a message need never end.
                if (message.WrittenCount > _maxMessageBytes)
                {
                    _whyClosed = $"The browser sent more than the limit of {_maxMessageBytes} bytes in one message, "
                                 + "so its control channel was closed.";
                    _closed = true;
                    await _socket.DisposeAsync();

                    return;
                }

                if (!read.EndOfMessage)
                {
                    continue;
                }

                Take(message.WrittenMemory);
                message.ResetWrittenCount();
            }
        }
        catch (Exception)
        {
            // However the reading ended, the channel is done with: what was waiting is told below.
        }
        finally
        {
            _closed = true;

            foreach (TaskCompletionSource<JsonElement> waiting in _waiting.Values)
            {
                waiting.TrySetException(Gone());
            }
        }
    }

    private void Take(ReadOnlyMemory<byte> message)
    {
        using JsonDocument document = JsonDocument.Parse(message);
        JsonElement root = document.RootElement;

        if (!root.TryGetProperty("id", out JsonElement id)
            || !_waiting.TryGetValue(id.GetInt32(), out TaskCompletionSource<JsonElement>? waiting))
        {
            return;
        }

        if (root.TryGetProperty("error", out JsonElement error))
        {
            string said = error.TryGetProperty("message", out JsonElement words) ? words.GetString() ?? string.Empty : string.Empty;
            waiting.TrySetException(new DevToolsException($"The browser refused a command: {said}"));

            return;
        }

        waiting.TrySetResult(root.TryGetProperty("result", out JsonElement result) ? result.Clone() : default);
    }
}
