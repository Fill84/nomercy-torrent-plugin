using System.Globalization;
using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using NoMercy.Plugin.TorrentDownloader.Solver.DevTools;
using NoMercy.PluginSdk.Abstractions;

namespace NoMercy.Plugin.TorrentDownloader.Solver;

/// <summary>
/// The one Chrome the plugin starts for itself: started when a page is first wanted, stopped at the run's
/// end.
/// </summary>
/// <remarks>
/// <para>
/// Why it is the plugin's own: the server's browser starts Chrome on debugging port 0, Chrome then says it
/// is automated, and no challenge clears (measured 27 December 2026, <c>docs/07-solver.md</c>).
/// </para>
/// <para>
/// So the port is named, never 0. It is a real window, not headless, placed off the screen: the server can
/// hide no window for a program a plugin starts. A start that failed is not tried again until the run ends,
/// or every host would wait out the same dead Chrome.
/// </para>
/// </remarks>
internal sealed class OwnChrome(
    Func<IPluginProcess> process,
    string dataFolder,
    ILogger logger,
    TimeProvider time,
    Func<Uri, CancellationToken, Task<IDevToolsSocket>> connect,
    TimeSpan startTimeout,
    TimeSpan stopTimeout)
{
    /// <summary>The file Chrome writes its port and its WebSocket path into once it can be spoken to.</summary>
    private const string ChannelFile = "DevToolsActivePort";

    private const int StderrLinesKept = 5;

    private readonly SemaphoreSlim _turn = new(1, 1);
    private Started? _running;
    private Exception? _failed;

    private sealed record Started(IPluginProcessHandle Handle, DevToolsClient Client);

    /// <summary>The control channel of the running Chrome, starting one when there is none.</summary>
    /// <param name="binary">The name of the granted program, which the server resolves to the granted file.</param>
    /// <param name="ct">The caller's cancellation.</param>
    public async Task<DevToolsClient> ConnectAsync(string binary, CancellationToken ct)
    {
        await _turn.WaitAsync(ct);

        try
        {
            if (_running is { Client.IsClosed: false } alive)
            {
                return alive.Client;
            }

            // One that died under the run is let go of before another is started.
            await EndAsync();

            if (_failed is not null)
            {
                throw _failed;
            }

            try
            {
                _running = await StartAsync(binary, ct);
            }
            catch (Exception failure) when (failure is not OperationCanceledException)
            {
                _failed = failure;

                throw;
            }

            return _running.Client;
        }
        finally
        {
            _turn.Release();
        }
    }

    /// <summary>Stops Chrome and forgets a failed start. Never throws: it ends a run.</summary>
    public async Task StopAsync()
    {
        await _turn.WaitAsync();

        try
        {
            await EndAsync();
            _failed = null;
        }
        finally
        {
            _turn.Release();
        }
    }

    /// <summary>
    /// The arguments measured clearing on 27 December 2026. The last three switches keep a window nobody can
    /// see from being slowed down, which matters on a locked server.
    /// </summary>
    private static string[] Arguments(int port, string profile)
    {
        return
        [
            $"--remote-debugging-port={port.ToString(CultureInfo.InvariantCulture)}",
            "--remote-debugging-address=127.0.0.1",
            $"--user-data-dir={profile}",
            "--no-first-run",
            "--no-default-browser-check",
            "--disable-background-mode",
            "--window-position=-32000,-32000",
            "--window-size=1280,1024",
            "--disable-features=CalculateNativeWinOcclusion",
            "--disable-backgrounding-occluded-windows",
            "--disable-renderer-backgrounding",
            "about:blank",
        ];
    }

    /// <summary>A port nothing listens on, as the system hands one out.</summary>
    private static int FreePort()
    {
        using TcpListener listener = new(IPAddress.Loopback, 0);
        listener.Start();

        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();

        return port;
    }

    private async Task<Started> StartAsync(string binary, CancellationToken ct)
    {
        // Kept between runs: a kept profile keeps its cookies and needs no clearing up.
        string profile = Path.Combine(dataFolder, "chrome-profile");
        string channel = Path.Combine(profile, ChannelFile);

        Directory.CreateDirectory(profile);

        // A file left by the last Chrome names a port nothing is behind.
        File.Delete(channel);

        IPluginProcessHandle handle = await process().SpawnAsync(binary, Arguments(FreePort(), profile), ct: ct);

        // Both are read to their end, or Chrome blocks on a full pipe.
        Queue<string> lastWords = new();
        _ = DrainAsync(handle.StandardOutput, null);
        Task errors = DrainAsync(handle.StandardError, lastWords);

        try
        {
            Uri address = await AddressAsync(handle, channel, errors, lastWords, ct);
            IDevToolsSocket socket = await connect(address, ct).WaitAsync(startTimeout, time, ct);

            logger.LogDebug("Started a Chrome of the plugin's own, process {Id}.", handle.Id);

            return new(handle, new(socket, time));
        }
        catch
        {
            await LetGoAsync(handle);

            throw;
        }
    }

    private async Task<Uri> AddressAsync(
        IPluginProcessHandle handle,
        string channel,
        Task errors,
        Queue<string> lastWords,
        CancellationToken ct)
    {
        DateTimeOffset giveUpAt = time.GetUtcNow() + startTimeout;

        while (true)
        {
            if (Read(channel) is Uri address)
            {
                return address;
            }

            if (handle.HasExited)
            {
                // Its last lines may still be on their way out of the pipe.
                await Task.WhenAny(errors, Task.Delay(TimeSpan.FromSeconds(2), time, ct));

                string said;

                lock (lastWords)
                {
                    said = string.Join(" ", lastWords);
                }

                throw new InvalidOperationException(
                    $"Chrome exited with code {handle.ExitCode} before it opened its control channel. It said: {said}");
            }

            if (time.GetUtcNow() >= giveUpAt)
            {
                throw new TimeoutException(
                    $"Chrome did not open its control channel within {(int)startTimeout.TotalSeconds} seconds.");
            }

            await Task.Delay(TimeSpan.FromMilliseconds(100), time, ct);
        }
    }

    /// <summary>The address in the file, or null while it is not there or not whole yet.</summary>
    private static Uri? Read(string channel)
    {
        try
        {
            if (!File.Exists(channel))
            {
                return null;
            }

            string[] lines = File.ReadAllLines(channel);

            return lines.Length >= 2
                   && int.TryParse(lines[0], NumberStyles.None, CultureInfo.InvariantCulture, out int port)
                   && lines[1].StartsWith('/')
                ? new($"ws://127.0.0.1:{port.ToString(CultureInfo.InvariantCulture)}{lines[1]}")
                : null;
        }
        catch (IOException)
        {
            // Still being written.
            return null;
        }
    }

    private static async Task DrainAsync(TextReader reader, Queue<string>? keep)
    {
        try
        {
            while (await reader.ReadLineAsync() is string line)
            {
                if (keep is null)
                {
                    continue;
                }

                lock (keep)
                {
                    keep.Enqueue(line);

                    if (keep.Count > StderrLinesKept)
                    {
                        keep.Dequeue();
                    }
                }
            }
        }
        catch (Exception)
        {
            // The pipe went with the process. There is nothing left to read.
        }
    }

    /// <summary>Asks Chrome to close, gives it a moment, and ends it if it will not.</summary>
    private async Task EndAsync()
    {
        if (_running is not Started running)
        {
            return;
        }

        _running = null;

        try
        {
            await running.Client
                .SendAsync("Browser.close", null, null, CancellationToken.None)
                .WaitAsync(stopTimeout, time);
            await running.Handle.WaitForExitAsync().WaitAsync(stopTimeout, time);
        }
        catch (Exception slow)
        {
            logger.LogDebug("Chrome did not close when asked, so it is ended: {Reason}", slow.Message);
        }

        try
        {
            await running.Client.DisposeAsync();
        }
        catch (Exception gone)
        {
            logger.LogDebug("The control channel to Chrome did not close cleanly: {Reason}", gone.Message);
        }

        await LetGoAsync(running.Handle);
    }

    /// <summary>Kills what still runs and hands the handle back. A process already gone is not a fault.</summary>
    private async Task LetGoAsync(IPluginProcessHandle handle)
    {
        try
        {
            if (!handle.HasExited)
            {
                handle.Kill();
            }
        }
        catch (Exception stubborn)
        {
            logger.LogDebug("Chrome could not be ended: {Reason}", stubborn.Message);
        }

        try
        {
            await handle.DisposeAsync();
        }
        catch (Exception stubborn)
        {
            logger.LogDebug("Chrome's process could not be let go of: {Reason}", stubborn.Message);
        }
    }
}
