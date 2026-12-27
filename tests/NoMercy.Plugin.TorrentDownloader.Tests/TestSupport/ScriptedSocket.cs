using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using NoMercy.Plugin.TorrentDownloader.Solver.DevTools;

namespace NoMercy.Plugin.TorrentDownloader.Tests.TestSupport;

/// <summary>A control channel whose other end is the test: what was sent is kept, what arrives is pushed.</summary>
public sealed class ScriptedSocket : IDevToolsSocket
{
    private readonly Channel<(byte[] Bytes, bool End)> _incoming = Channel.CreateUnbounded<(byte[], bool)>();
    private readonly List<JsonElement> _sent = [];

    /// <summary>Called for every message sent, so a test can answer as a browser would.</summary>
    public Action<JsonElement>? OnSent { get; set; }

    public bool Disposed { get; private set; }

    /// <summary>Every message sent, in order.</summary>
    public IReadOnlyList<JsonElement> Sent
    {
        get
        {
            lock (_sent)
            {
                return [.. _sent];
            }
        }
    }

    public IReadOnlyList<string> Methods => [.. Sent.Select(one => one.GetProperty("method").GetString()!)];

    /// <summary>One whole message arrives.</summary>
    public void Push(string message)
    {
        PushFrames(message);
    }

    /// <summary>One message arrives in as many frames as there are parts.</summary>
    public void PushFrames(params string[] parts)
    {
        for (int at = 0; at < parts.Length; at++)
        {
            _incoming.Writer.TryWrite((Encoding.UTF8.GetBytes(parts[at]), at == parts.Length - 1));
        }
    }

    /// <summary>Part of a message arrives, and its end never does.</summary>
    public void PushUnfinished(string part)
    {
        _incoming.Writer.TryWrite((Encoding.UTF8.GetBytes(part), false));
    }

    /// <summary>The other end goes away.</summary>
    public void Close()
    {
        _incoming.Writer.TryComplete();
    }

    public Task SendAsync(ReadOnlyMemory<byte> message, CancellationToken ct)
    {
        JsonElement sent = JsonDocument.Parse(message.ToArray()).RootElement;

        lock (_sent)
        {
            _sent.Add(sent);
        }

        OnSent?.Invoke(sent);

        return Task.CompletedTask;
    }

    public async Task<DevToolsRead> ReceiveAsync(Memory<byte> into, CancellationToken ct)
    {
        if (!await _incoming.Reader.WaitToReadAsync(ct) || !_incoming.Reader.TryRead(out (byte[] Bytes, bool End) frame))
        {
            return new(0, true, Closed: true);
        }

        frame.Bytes.CopyTo(into);

        return new(frame.Bytes.Length, frame.End, Closed: false);
    }

    public ValueTask DisposeAsync()
    {
        Disposed = true;
        Close();

        return ValueTask.CompletedTask;
    }
}
