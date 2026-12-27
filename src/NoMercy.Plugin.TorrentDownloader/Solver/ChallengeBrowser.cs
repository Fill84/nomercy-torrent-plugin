namespace NoMercy.Plugin.TorrentDownloader.Solver;

/// <summary>What there is to tell the owner about solving challenges.</summary>
/// <param name="Sentence">The sentence, or null when there is nothing to do.</param>
/// <param name="Off">Whether the sources behind a challenge are off, rather than tried another way.</param>
public sealed record BrowserVerdict(string? Sentence, bool Off);

/// <summary>
/// The browser a run solves in: the plugin's own when it may start one, the server's browser otherwise
/// (<c>docs/07-solver.md</c> § Which browser a run uses).
/// </summary>
public sealed class ChallengeBrowser(HostTabs server, OwnChromeTabs own, ChromeGrant grant) : IBrowserTabs
{
    /// <summary>What the owner is told when this server has no browser the plugin can start.</summary>
    public const string NoChrome =
        "The sources behind a challenge need Chrome, Edge, Brave or Chromium on this server, and none was found. "
        + "Install one of them; the plugin then asks to use it.";

    /// <summary>How the plugin stood with its own Chrome when last looked.</summary>
    private ChromeState _state = new(ChromeStanding.Unavailable);

    /// <summary>What the owner is told when a Chrome waits for their yes.</summary>
    /// <param name="path">The file to approve.</param>
    /// <param name="oldCopy">Whether that file is the plugin's own download, which gets one sentence more.</param>
    public static string Approve(string path, bool oldCopy = false)
    {
        string asked = "The sources behind a challenge are read in a browser this plugin starts out of sight. "
                       + $"Approve it on the plugin's page in the server's dashboard: {path}.";

        return oldCopy
            ? $"{asked} It is an old copy that gets no updates; a browser installed on the server is the better choice."
            : asked;
    }

    /// <summary>
    /// The sentence for a standing, a refusal to start the Chrome, and the server's own reason for having no
    /// browser.
    /// </summary>
    /// <remarks>
    /// A Chrome waiting for a yes is said even where the server has a browser, because no challenge clears in
    /// that one and the owner would otherwise only see sources failing.
    /// </remarks>
    public static BrowserVerdict Verdict(ChromeState state, string? refusal, string? serverWhy)
    {
        bool off = serverWhy is not null;

        return state.Standing switch
        {
            ChromeStanding.Usable when refusal is not null => new(
                $"{refusal.TrimEnd('.')}, {(off ? HostTabs.Consequence : "so the server's browser is used instead.")}",
                off),
            ChromeStanding.Usable when state.StartedInstead is string old => new(
                $"The server still starts the old copy at {old}, which gets no updates. Take back its approval on "
                + $"the plugin's page in the server's dashboard, and {state.Path} is started instead.",
                false),
            ChromeStanding.Usable => new(null, false),
            ChromeStanding.AwaitingApproval => new(Approve(state.Path!, state.OldCopy), off),
            ChromeStanding.NotFound when off => new(NoChrome, true),
            _ => new(serverWhy, off),
        };
    }

    /// <summary>Why no challenge can be solved here, or null while either browser can hand out a tab.</summary>
    public string? WhyNot => Now() is { Off: true, Sentence: string why } ? why : null;

    /// <summary>What the owner has to hear, whether or not another browser stands in.</summary>
    public string? Notice => Now().Sentence;

    /// <summary>Looks at how the plugin stands with its own Chrome, and asks for nothing.</summary>
    public async Task LookAsync(CancellationToken ct)
    {
        _state = await grant.LookAsync(ct);
    }

    /// <summary>The same, and asks the owner for a Chrome that waits for a yes.</summary>
    public async Task AskAsync(CancellationToken ct)
    {
        _state = await grant.AskAsync(ct);
    }

    public async Task<IBrowserTab?> ForAsync(string host, CancellationToken ct)
    {
        return await own.ForAsync(host, ct) ?? await server.ForAsync(host, ct);
    }

    public async Task CloseAllAsync(CancellationToken ct)
    {
        await own.CloseAllAsync(ct);
        await server.CloseAllAsync(ct);
    }

    public async ValueTask DisposeAsync()
    {
        await own.DisposeAsync();
        await server.DisposeAsync();
    }

    private BrowserVerdict Now()
    {
        return Verdict(_state, own.Refused, server.WhyNot);
    }
}
