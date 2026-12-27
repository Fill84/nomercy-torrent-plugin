using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;
using NoMercy.Plugin.TorrentDownloader.Solver.DevTools;
using NoMercy.PluginSdk.Abstractions;

namespace NoMercy.Plugin.TorrentDownloader.Solver;

/// <summary>
/// The solver's tabs, over a Chrome the plugin starts itself (<c>docs/07-solver.md</c> § The browser).
/// </summary>
/// <remarks>
/// One page per host, kept for the run, as <see cref="HostTabs"/> does and for the same reason: a clearance
/// is issued per host. Chrome itself is closed once no tab has been in use or asked for during 60 seconds,
/// so its control port is not left open until the run ends; the next page starts it again, and the kept
/// profile still has its cookies. No tab is handed out unless a Chrome is granted and on disk. The server's refusal to
/// start it is kept for the rest of the run and forgotten at its end, so an approval given in the meantime
/// takes effect on the next run without a restart.
/// </remarks>
public sealed class OwnChromeTabs : IBrowserTabs
{
    /// <summary>Whether the page is past its first parse.</summary>
    public const string ReadyExpression = "document.readyState !== 'loading'";

    /// <summary>The document as it stands.</summary>
    public const string ContentExpression = "document.documentElement ? document.documentElement.outerHTML : ''";

    /// <summary>What the document says it is.</summary>
    public const string ContentTypeExpression = "document.contentType";

    /// <summary>Whether the document is worth reading: the same question the server's page is asked.</summary>
    public const string LoadedExpression =
        "document.readyState !== 'loading' && !!document.body && document.body.children.length > 0";

    /// <summary>The user agent the page presents.</summary>
    public const string UserAgentExpression = "navigator.userAgent";

    /// <summary>Where the page is now.</summary>
    public const string AddressExpression = "location.href";

    /// <summary>How long no tab is in use or asked for before the Chrome is closed.</summary>
    private static readonly TimeSpan IdleAfter = TimeSpan.FromSeconds(60);

    private readonly ChromeGrant _grant;
    private readonly ILogger _logger;
    private readonly TimeProvider _time;
    private readonly OwnChrome _chrome;
    private readonly Dictionary<string, OwnChromeTab> _tabs = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Held over the tabs, how often each is handed out, and the idle clock.</summary>
    private readonly Lock _guard = new();

    private ITimer? _idleClock;

    /// <summary>Which idle time the clock is counting. A tick of an earlier one closes nothing.</summary>
    private long _idleTime;

    private string? _binary;
    private string? _refused;
    private string? _lastRefusal;

    /// <param name="process">The server's process facade, read at each start.</param>
    /// <param name="grant">Which Chrome may be started.</param>
    /// <param name="dataFolder">Where the Chrome's profile is kept.</param>
    /// <param name="logger">The plugin's log.</param>
    /// <param name="time">A test's clock.</param>
    /// <param name="connect">A test's control channel. A WebSocket otherwise.</param>
    /// <param name="startTimeout">How long Chrome is given to open its control channel; 60 seconds.</param>
    /// <param name="stopTimeout">How long it is given to close when asked; 5 seconds.</param>
    /// <param name="ask">A test's answer to where Chrome's control channel is. Chrome itself otherwise.</param>
    public OwnChromeTabs(
        Func<IPluginProcess> process,
        ChromeGrant grant,
        string dataFolder,
        ILogger logger,
        TimeProvider? time = null,
        Func<Uri, CancellationToken, Task<IDevToolsSocket>>? connect = null,
        TimeSpan? startTimeout = null,
        TimeSpan? stopTimeout = null,
        Func<int, CancellationToken, Task<Uri?>>? ask = null)
    {
        _grant = grant;
        _logger = logger;
        _time = time ?? TimeProvider.System;
        _chrome = new(
            process,
            dataFolder,
            logger,
            _time,
            connect ?? WebSocketDevToolsSocket.ConnectAsync,
            startTimeout ?? TimeSpan.FromSeconds(60),
            stopTimeout ?? TimeSpan.FromSeconds(5),
            ask);
    }

    /// <summary>The server's refusal to start the Chrome this run, or null.</summary>
    public string? Refused => Volatile.Read(ref _refused);

    /// <summary>
    /// The last refusal, kept after the run until a Chrome does start: the owner opens the page when the run
    /// is over.
    /// </summary>
    public string? LastRefusal => Volatile.Read(ref _lastRefusal);

    public async Task<IBrowserTab?> ForAsync(string host, CancellationToken ct)
    {
        if (Refused is not null)
        {
            return null;
        }

        if (await _grant.LookAsync(ct) is not { Standing: ChromeStanding.Usable, Path: string granted })
        {
            return null;
        }

        // The server finds the granted file by its name.
        _binary = Path.GetFileNameWithoutExtension(granted);

        lock (_guard)
        {
            if (!_tabs.TryGetValue(host, out OwnChromeTab? tab))
            {
                tab = new(ConnectAsync, HandBack, _time, _logger);
                _tabs[host] = tab;
            }

            tab.InUse++;
            StopIdleClock();

            return tab;
        }
    }

    public async Task CloseAllAsync(CancellationToken ct)
    {
        OwnChromeTab[] open;

        lock (_guard)
        {
            open = [.. _tabs.Values];
            _tabs.Clear();
            StopIdleClock();
        }

        foreach (OwnChromeTab tab in open)
        {
            await tab.CloseAsync();
        }

        await _chrome.StopAsync();

        // The run is over, and so is what it was refused.
        Volatile.Write(ref _refused, null);
    }

    public async ValueTask DisposeAsync()
    {
        await CloseAllAsync(CancellationToken.None);

        _chrome.Dispose();
    }

    /// <summary>Takes one hand-out of a tab back. With no tab left in use, the idle time starts.</summary>
    private void HandBack(OwnChromeTab tab)
    {
        lock (_guard)
        {
            if (tab.InUse == 0)
            {
                return;
            }

            tab.InUse--;

            // Only the tabs of this run count: one from before the run's end holds nothing open.
            if (_tabs.Values.Any(one => one.InUse > 0))
            {
                return;
            }

            StopIdleClock();
            long idleTime = _idleTime;

            // A clock for each idle time: a tick already on its way cannot be called back, only told apart.
            _idleClock = _time.CreateTimer(_ => _ = CloseIdleAsync(idleTime), null, IdleAfter, Timeout.InfiniteTimeSpan);
        }
    }

    /// <summary>Called with <see cref="_guard"/> held.</summary>
    private void StopIdleClock()
    {
        _idleTime++;
        _idleClock?.Dispose();
        _idleClock = null;
    }

    private Task CloseIdleAsync(long idleTime)
    {
        return _chrome.StopIfAsync(() =>
        {
            lock (_guard)
            {
                return idleTime == _idleTime;
            }
        });
    }

    private async Task<DevToolsClient> ConnectAsync(CancellationToken ct)
    {
        try
        {
            DevToolsClient client = await _chrome.ConnectAsync(_binary!, ct);
            Volatile.Write(ref _lastRefusal, null);

            return client;
        }
        catch (PluginRefusedException denied)
        {
            Volatile.Write(ref _lastRefusal, denied.Message);

            if (Interlocked.Exchange(ref _refused, denied.Message) is null)
            {
                _logger.LogWarning("The server would not start a browser for the plugin: {Reason}", denied.Message);
            }

            throw;
        }
    }
}

/// <summary>One host's page in the plugin's own Chrome, opened at its first navigation.</summary>
internal sealed class OwnChromeTab(
    Func<CancellationToken, Task<DevToolsClient>> connect,
    Action<OwnChromeTab> handBack,
    TimeProvider time,
    ILogger logger) : IBrowserTab
{
    /// <summary>How long a page is given to be past its first parse, as the server's page is.</summary>
    private static readonly TimeSpan LoadTimeout = TimeSpan.FromSeconds(30);

    private DevToolsClient? _client;
    private string? _target;
    private string? _session;
    private Uri? _address;
    private bool _closed;

    /// <summary>How often it is handed out and not yet back. The tabs' to count, under their lock.</summary>
    public int InUse { get; set; }

    public async Task GoToAsync(Uri url, CancellationToken ct)
    {
        DevToolsClient client = await PageAsync(ct);

        JsonElement answer = await client.SendAsync("Page.navigate", new() { ["url"] = url.AbsoluteUri }, _session, ct);

        // Chrome answers a navigation it gave up on, a download among them, with the reason rather than an
        // error. The solver reads a throw as a page that did not load.
        if (answer.TryGetProperty("errorText", out JsonElement error) && error.GetString() is { Length: > 0 } why)
        {
            throw new InvalidOperationException($"The browser could not load {url.Host}: {why}");
        }

        _address = url;

        await ReadyAsync(url, ct);
    }

    public async Task ReloadAsync(CancellationToken ct)
    {
        if (_client is null || _address is null)
        {
            return;
        }

        await _client.SendAsync("Page.reload", null, _session, ct);
        await ReadyAsync(_address, ct);
    }

    public async Task<string> ContentAsync(CancellationToken ct)
    {
        return await TextAsync(OwnChromeTabs.ContentExpression, ct);
    }

    public async Task<string> ContentTypeAsync(CancellationToken ct)
    {
        return await TextAsync(OwnChromeTabs.ContentTypeExpression, ct);
    }

    public async Task<bool> IsLoadedAsync(CancellationToken ct)
    {
        return await EvaluateAsync(OwnChromeTabs.LoadedExpression, ct) is { ValueKind: JsonValueKind.True };
    }

    public async Task<string> UserAgentAsync(CancellationToken ct)
    {
        return await TextAsync(OwnChromeTabs.UserAgentExpression, ct);
    }

    public async Task<string> FetchInPageAsync(Uri url, CancellationToken ct)
    {
        string address = JsonValue.Create(url.AbsoluteUri).ToJsonString();

        return await TextAsync($"fetch({address}, {{ credentials: 'include' }}).then(r => r.text())", ct);
    }

    /// <remarks>
    /// Asked of the network and not of the document: <c>cf_clearance</c> is HttpOnly. A page that was
    /// redirected to another host gives nothing: that host's clearance, which the kept profile may hold,
    /// would be kept and sent under the name of the one that was asked.
    /// </remarks>
    public async Task<string?> CookieAsync(string name, CancellationToken ct)
    {
        if (_client is null || _address is null)
        {
            return null;
        }

        string at = await TextAsync(OwnChromeTabs.AddressExpression, ct) is { Length: > 0 } now ? now : _address.AbsoluteUri;

        if (!Uri.TryCreate(at, UriKind.Absolute, out Uri? here)
            || !string.Equals(here.Host, _address.Host, StringComparison.OrdinalIgnoreCase))
        {
            logger.LogDebug("{Host} sent the page elsewhere, so no cookie is read for it.", _address.Host);

            return null;
        }

        JsonElement answer = await _client.SendAsync("Network.getCookies", new() { ["urls"] = new JsonArray(at) }, _session, ct);

        foreach (JsonElement cookie in answer.GetProperty("cookies").EnumerateArray())
        {
            if (cookie.GetProperty("name").GetString() == name)
            {
                return cookie.GetProperty("value").GetString();
            }
        }

        return null;
    }

    /// <summary>Handed back, not closed: the page is the run's, or the Chrome's until it stands idle.</summary>
    public ValueTask DisposeAsync()
    {
        handBack(this);

        return ValueTask.CompletedTask;
    }

    /// <summary>Closes the page. Never throws: it ends a run.</summary>
    public async Task CloseAsync()
    {
        _closed = true;

        if (_client is not { IsClosed: false } client || _target is null)
        {
            return;
        }

        try
        {
            await client.SendAsync("Target.closeTarget", new() { ["targetId"] = _target }, null, CancellationToken.None);
        }
        catch (Exception gone)
        {
            logger.LogDebug("A page could not be closed: {Reason}", gone.Message);
        }
    }

    private async Task<DevToolsClient> PageAsync(CancellationToken ct)
    {
        // A tab from before the run's end opens nothing after it, and starts no Chrome nobody would stop.
        ObjectDisposedException.ThrowIf(_closed, this);

        DevToolsClient client = await connect(ct);

        if (ReferenceEquals(client, _client))
        {
            return client;
        }

        JsonElement created = await client.SendAsync("Target.createTarget", new() { ["url"] = "about:blank" }, null, ct);
        _target = created.GetProperty("targetId").GetString();

        JsonElement attached = await client.SendAsync(
            "Target.attachToTarget",
            new() { ["targetId"] = _target, ["flatten"] = true },
            null,
            ct);
        _session = attached.GetProperty("sessionId").GetString();
        _client = client;

        return client;
    }

    private async Task ReadyAsync(Uri url, CancellationToken ct)
    {
        DateTimeOffset giveUpAt = time.GetUtcNow() + LoadTimeout;

        while (await EvaluateAsync(OwnChromeTabs.ReadyExpression, ct) is not { ValueKind: JsonValueKind.True })
        {
            if (time.GetUtcNow() >= giveUpAt)
            {
                throw new TimeoutException($"{url.Host} was still loading after {(int)LoadTimeout.TotalSeconds} seconds.");
            }

            await Task.Delay(TimeSpan.FromMilliseconds(100), time, ct);
        }
    }

    private async Task<string> TextAsync(string expression, CancellationToken ct)
    {
        return await EvaluateAsync(expression, ct) is { ValueKind: JsonValueKind.String } value
            ? value.GetString() ?? string.Empty
            : string.Empty;
    }

    /// <summary>
    /// What the expression comes to in the page, or null when the page cannot say: it has not been opened, or
    /// it is navigating. That is a page not there yet, exactly as the server's page answers it.
    /// </summary>
    private async Task<JsonElement?> EvaluateAsync(string expression, CancellationToken ct)
    {
        if (_client is null)
        {
            return null;
        }

        JsonObject asked = new() { ["expression"] = expression, ["returnByValue"] = true, ["awaitPromise"] = true };
        JsonElement answer;

        try
        {
            answer = await _client.SendAsync("Runtime.evaluate", asked, _session, ct);
        }
        catch (DevToolsException notYet)
        {
            logger.LogDebug("The page could not be read yet: {Reason}", notYet.Message);

            return null;
        }

        return !answer.TryGetProperty("exceptionDetails", out _)
               && answer.TryGetProperty("result", out JsonElement result)
               && result.TryGetProperty("value", out JsonElement value)
            ? value
            : null;
    }
}
