using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;
using NoMercy.Plugin.TorrentDownloader.Solver.DevTools;
using NoMercy.PluginSdk.Abstractions;

namespace NoMercy.Plugin.TorrentDownloader.Solver;

/// <summary>
/// The one Chrome the plugin starts for itself: started when a page is first wanted, stopped when it has
/// stood idle and at the run's end.
/// </summary>
/// <remarks>
/// <para>
/// Why it is the plugin's own: the server's browser starts Chrome on debugging port 0, Chrome then says it
/// is automated, and no challenge clears (measured 27 December 2026, <c>docs/07-solver.md</c>).
/// </para>
/// <para>
/// So the port is named, never 0. It is not headless, and it is started without a window: its pages are ones
/// no window shows, so nothing stays on the screen or the taskbar (measured 29 December 2026). A start that
/// failed is not tried again until the run ends, or every host would wait out the same dead Chrome.
/// </para>
/// <para>
/// Where its control channel is, Chrome is asked on the port it was given: <c>/json/version</c> on the
/// loopback address. It is this plugin's own Chrome that is asked and never another host. Chrome writes
/// that address to a file only when it was given port 0 (measured 27 December 2026).
/// </para>
/// <para>
/// Another program could take the port before the browser binds it, and answer for it. Chrome and Brave also
/// print the address on their error output, which only the process the plugin started can write. Where that
/// line is seen it is the address used, and a different answer is refused. Edge prints none (measured
/// 27 December 2026).
/// </para>
/// </remarks>
internal sealed class OwnChrome(
    Func<IPluginProcess> process,
    string dataFolder,
    ILogger logger,
    TimeProvider time,
    Func<Uri, CancellationToken, Task<IDevToolsSocket>> connect,
    TimeSpan startTimeout,
    TimeSpan stopTimeout,
    Func<int, CancellationToken, Task<Uri?>>? ask = null) : IDisposable
{
    private const int StderrLinesKept = 5;

    /// <summary>What Chrome and Brave write on their error output before the address of the control channel.</summary>
    private const string Listening = "DevTools listening on ";

    /// <summary>How long an answer on the port waits for that line before it is used without it.</summary>
    private static readonly TimeSpan LineGrace = TimeSpan.FromSeconds(2);

    /// <summary>How long a browser whose process ended with code 0 may take to answer as another process.</summary>
    /// <remarks>
    /// Edge starts itself again: the process that was started is gone within a second, and the new one has the
    /// same arguments and so the same port (measured 29 December 2026, on nine starts of nine).
    /// </remarks>
    private static readonly TimeSpan StartsAgainGrace = TimeSpan.FromSeconds(10);

    /// <summary>How long such a browser is given to let go of its profile once its channel has closed.</summary>
    private static readonly TimeSpan LetsGoAfter = TimeSpan.FromSeconds(1);

    /// <summary>How long one question on the port may take before it counts as not yet answered.</summary>
    private static readonly TimeSpan AskTimeout = TimeSpan.FromSeconds(2);

    /// <summary>For the loopback address only, so past any proxy the machine names.</summary>
    /// <remarks>No redirect is followed: the answer is the port's own or there is none.</remarks>
    private readonly HttpClient _asking = new(new SocketsHttpHandler { UseProxy = false, AllowAutoRedirect = false })
    {
        Timeout = AskTimeout,
    };

    private readonly SemaphoreSlim _turn = new(1, 1);
    private Started? _running;
    private Exception? _failed;

    private sealed record Started(IPluginProcessHandle Handle, DevToolsClient Client, int Port);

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

    /// <summary>
    /// Stops Chrome if <paramref name="stillIdle"/> still says so once it is this call's turn. Never throws:
    /// nobody waits for it.
    /// </summary>
    /// <remarks>
    /// The turn is the one a start takes, so the two never overlap. The question is asked inside it: a page
    /// asked for while this waited is seen, and one asked for afterwards starts a new Chrome.
    /// </remarks>
    public async Task StopIfAsync(Func<bool> stillIdle)
    {
        await _turn.WaitAsync();

        try
        {
            if (_running is not null && stillIdle())
            {
                logger.LogDebug("The plugin's own browser stood idle, so it is closed.");
                await EndAsync();
            }
        }
        catch (Exception failure)
        {
            logger.LogDebug("The idle browser could not be closed: {Reason}", failure.Message);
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

    public void Dispose()
    {
        _asking.Dispose();
    }

    /// <summary>What a page is made with: one that no window shows.</summary>
    internal static JsonObject HiddenPage()
    {
        return new() { ["url"] = "about:blank", ["hidden"] = true };
    }

    /// <summary>
    /// The arguments measured clearing on 27 and 29 December 2026. The three switches after the size keep a
    /// page nobody can see from being slowed down, which matters on a locked server. The cache limit is 50 MB:
    /// the kept profile measured 161 MB on the owner's server after one run. The place off the screen is for
    /// the one page that has a window, for a moment, and "Restore pages?" is a window of its own that Chrome puts
    /// on the screen after it was killed.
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
            "--disk-cache-size=52428800",
            "--hide-crash-restore-bubble",
            "--no-startup-window",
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
        int port = FreePort();

        Directory.CreateDirectory(profile);
        ForgetLastPages(profile);

        IPluginProcessHandle handle = await process().SpawnAsync(binary, Arguments(port, profile), ct: ct);

        // Both are read to their end, or Chrome blocks on a full pipe.
        Queue<string> lastWords = new();
        TaskCompletionSource<string> announced = new(TaskCreationOptions.RunContinuationsAsynchronously);
        _ = DrainAsync(handle.StandardOutput, null);
        Task errors = DrainAsync(handle.StandardError, lastWords, announced);

        bool closed = false;

        try
        {
            Uri address = await AddressAsync(handle, port, announced.Task, errors, lastWords, ct);
            IDevToolsSocket socket = await connect(address, ct).WaitAsync(startTimeout, time, ct);

            DevToolsClient client = new(socket, time);

            try
            {
                await DenyDownloadsAsync(client, ct);
                await OpenUnseenAsync(client, ct);
            }
            catch
            {
                closed = await AskToCloseAsync(handle, client);
                await client.DisposeAsync();

                throw;
            }

            logger.LogDebug("Started a browser of the plugin's own, process {Id}.", handle.Id);

            return new(handle, client, port);
        }
        catch
        {
            if (!closed)
            {
                await CloseAnotherProcessAsync(handle, port, stopTimeout);
            }

            await LetGoAsync(handle);

            throw;
        }
    }

    /// <summary>
    /// Takes away the browser's list of the pages it had open. The cookies are kept elsewhere and stay.
    /// </summary>
    /// <remarks>
    /// Brave opens them all again at a start, and the plugin adds its own: 4, 8, 12 pages in three starts here,
    /// and hundreds on the owner's server, until it no longer answered (29 December 2026).
    /// </remarks>
    private void ForgetLastPages(string profile)
    {
        string pages = Path.Combine(profile, "Default", "Sessions");

        try
        {
            if (Directory.Exists(pages))
            {
                Directory.Delete(pages, recursive: true);
            }
        }
        catch (Exception kept) when (kept is IOException or UnauthorizedAccessException)
        {
            logger.LogDebug("The browser's list of its last pages could not be removed: {Reason}", kept.Message);
        }
    }

    /// <summary>Opens the empty page no window shows that makes the others possible, and leaves no window behind.</summary>
    /// <remarks>
    /// <para>
    /// Chrome makes such a page only while it has a page already (<c>TargetHandler::CreateTarget</c> of Chromium),
    /// and started without a window it has none. So one is opened in a window off the screen and closed as soon
    /// as the unseen page is there (how long it stood: <c>docs/07-solver.md</c>). The unseen page stays for as
    /// long as the browser runs, because the next one needs it.
    /// </para>
    /// <para>
    /// That first page is in a browser context of its own, a private window: an ordinary window is where Brave
    /// puts the pages of the last time back, and then it stays (measured 29 December 2026).
    /// </para>
    /// </remarks>
    private static async Task OpenUnseenAsync(DevToolsClient client, CancellationToken ct)
    {
        JsonElement made = await client.SendAsync("Target.createBrowserContext", null, null, ct);
        string context = made.GetProperty("browserContextId").GetString()!;

        JsonObject offTheScreen = new()
        {
            ["browserContextId"] = context,
            ["url"] = "about:blank",
            ["newWindow"] = true,
            ["background"] = true,
            ["left"] = -32000,
            ["top"] = -32000,
            ["width"] = 1280,
            ["height"] = 1024,
        };

        await client.SendAsync("Target.createTarget", offTheScreen, null, ct);
        await client.SendAsync("Target.createTarget", HiddenPage(), null, ct);
        await client.SendAsync("Target.disposeBrowserContext", new() { ["browserContextId"] = context }, null, ct);
    }

    /// <summary>
    /// Told before any page is opened that nothing is downloaded: a window nobody sees must not drop a file
    /// into the server user's Downloads folder.
    /// </summary>
    /// <remarks>A Chrome that will not take the rule still solves, so its error is not the run's.</remarks>
    private async Task DenyDownloadsAsync(DevToolsClient client, CancellationToken ct)
    {
        try
        {
            await client.SendAsync("Browser.setDownloadBehavior", new() { ["behavior"] = "deny" }, null, ct);
        }
        catch (DevToolsException refused)
        {
            logger.LogDebug("Chrome would not be told to download nothing: {Reason}", refused.Message);
        }
    }

    private async Task<Uri> AddressAsync(
        IPluginProcessHandle handle,
        int port,
        Task<string> announced,
        Task errors,
        Queue<string> lastWords,
        CancellationToken ct)
    {
        DateTimeOffset giveUpAt = time.GetUtcNow() + startTimeout;
        DateTimeOffset? endedAt = null;

        while (true)
        {
            Task<Uri?> asking = (ask ?? AskChromeAsync)(port, ct).WaitAsync(startTimeout, time, ct);

            // The line needs no answer on the port beside it, so a question still open is not waited for.
            await Task.WhenAny(asking, announced);
            Uri? answered = asking.IsCompleted ? await asking : null;

            if (answered is not null && !announced.IsCompleted)
            {
                // An error output that has ended will say nothing more, so it is not waited for.
                await Task.WhenAny(announced, errors, Task.Delay(LineGrace, time, ct));
                ct.ThrowIfCancellationRequested();
            }

            if (announced.IsCompleted)
            {
                string line = await announced;
                Uri said = OnThePort(line, port);

                return answered is null || answered.OriginalString == line
                    ? said
                    : throw new InvalidOperationException(
                        $"Another program answered on port {port.ToString(CultureInfo.InvariantCulture)}: it named "
                        + $"{answered.OriginalString}, and the browser said {line}. So it is not used.");
            }

            if (answered is not null)
            {
                return OnThePort(answered.OriginalString, port);
            }

            if (handle.HasExited)
            {
                endedAt ??= time.GetUtcNow();
            }

            if (endedAt is DateTimeOffset ended && (handle.ExitCode != 0 || time.GetUtcNow() - ended >= StartsAgainGrace))
            {
                // Its last lines may still be on their way out of the pipe.
                await Task.WhenAny(errors, Task.Delay(TimeSpan.FromSeconds(2), time, ct));

                string said;

                lock (lastWords)
                {
                    said = string.Join(" ", lastWords);
                }

                throw new InvalidOperationException(
                    $"The browser exited with code {handle.ExitCode} before it opened its control channel. It said: {said}");
            }

            if (time.GetUtcNow() >= giveUpAt)
            {
                throw new TimeoutException(
                    $"The browser did not open its control channel within {(int)startTimeout.TotalSeconds} seconds.");
            }

            await Task.Delay(TimeSpan.FromMilliseconds(150), time, ct);
        }
    }

    /// <summary>The address as written, or a refusal when it is not this machine on that port.</summary>
    /// <remarks>
    /// What answers there is spoken to and told where to go, so it is exactly what was asked. Compared as
    /// written, since a name or another spelling is not it.
    /// </remarks>
    private static Uri OnThePort(string address, int port)
    {
        string expected = $"ws://127.0.0.1:{port.ToString(CultureInfo.InvariantCulture)}/";

        return address.StartsWith(expected, StringComparison.Ordinal)
            ? new(address)
            : throw new InvalidOperationException(
                $"The browser's control channel was said to be at {address} and not at {expected}, so it is not used.");
    }

    /// <summary>
    /// Asks the Chrome on <paramref name="port"/> of this machine for the address of its control channel.
    /// Null while it has none to give: a connection refused while Chrome is still coming up is not a failure.
    /// </summary>
    private async Task<Uri?> AskChromeAsync(int port, CancellationToken ct)
    {
        try
        {
            string body = await _asking.GetStringAsync(
                $"http://127.0.0.1:{port.ToString(CultureInfo.InvariantCulture)}/json/version",
                ct);

            using JsonDocument answer = JsonDocument.Parse(body);

            return answer.RootElement.TryGetProperty("webSocketDebuggerUrl", out JsonElement url)
                   && Uri.TryCreate(url.GetString(), UriKind.Absolute, out Uri? address)
                ? address
                : null;
        }
        catch (Exception notYet) when (notYet is HttpRequestException or JsonException
                                       || (notYet is OperationCanceledException && !ct.IsCancellationRequested))
        {
            return null;
        }
    }

    private static async Task DrainAsync(
        TextReader reader,
        Queue<string>? keep,
        TaskCompletionSource<string>? announced = null)
    {
        try
        {
            while (await reader.ReadLineAsync() is string line)
            {
                if (line.StartsWith(Listening, StringComparison.Ordinal))
                {
                    announced?.TrySetResult(line[Listening.Length..].Trim());
                }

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

        bool closed = await AskToCloseAsync(running.Handle, running.Client);

        try
        {
            await running.Client.DisposeAsync();
        }
        catch (Exception gone)
        {
            logger.LogDebug("The control channel to Chrome did not close cleanly: {Reason}", gone.Message);
        }

        if (!closed)
        {
            await CloseAnotherProcessAsync(running.Handle, running.Port, TimeSpan.Zero);
        }

        await LetGoAsync(running.Handle);
    }

    /// <summary>Asks the browser to close and waits until it has, up to the limit. Whether it did. Never throws.</summary>
    /// <remarks>
    /// One that started itself again has no process here to wait for or to kill: its channel closing is what
    /// says that it ended, just before it lets go of its profile.
    /// </remarks>
    private async Task<bool> AskToCloseAsync(IPluginProcessHandle handle, DevToolsClient client)
    {
        try
        {
            bool anotherProcess = handle.HasExited && !client.IsClosed;

            await client
                .SendAsync("Browser.close", null, null, CancellationToken.None)
                .WaitAsync(stopTimeout, time);
            await handle.WaitForExitAsync().WaitAsync(stopTimeout, time);

            if (anotherProcess)
            {
                await client.Closed.WaitAsync(stopTimeout, time);
                await Task.Delay(LetsGoAfter, time);
            }

            return true;
        }
        catch (Exception slow)
        {
            logger.LogDebug("Chrome did not close when asked, so it is ended: {Reason}", slow.Message);

            return false;
        }
    }

    /// <summary>
    /// Closes a browser that started itself again and that nothing here is connected to, found on the port it
    /// was given. Never throws, and takes no cancellation: a run that is stopped must not leave one behind.
    /// </summary>
    /// <param name="handle">The process that was started. One that still runs is killed instead.</param>
    /// <param name="port">The port it was given.</param>
    /// <param name="wait">How long to go on asking: one that is still coming up does not answer yet.</param>
    private async Task CloseAnotherProcessAsync(IPluginProcessHandle handle, int port, TimeSpan wait)
    {
        try
        {
            if (!handle.HasExited || handle.ExitCode != 0)
            {
                return;
            }

            DateTimeOffset giveUpAt = time.GetUtcNow() + wait;
            Uri? address;

            while ((address = await (ask ?? AskChromeAsync)(port, CancellationToken.None).WaitAsync(stopTimeout, time)) is null
                   && time.GetUtcNow() < giveUpAt)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(150), time);
            }

            if (address is null)
            {
                return;
            }

            IDevToolsSocket socket = await connect(OnThePort(address.OriginalString, port), CancellationToken.None)
                .WaitAsync(stopTimeout, time);
            DevToolsClient client = new(socket, time);

            await AskToCloseAsync(handle, client);
            await client.DisposeAsync();
        }
        catch (Exception unreachable)
        {
            logger.LogDebug("No other process of the browser could be closed: {Reason}", unreachable.Message);
        }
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
