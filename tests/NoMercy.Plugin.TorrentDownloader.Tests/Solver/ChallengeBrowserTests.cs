using System.Net;
using NoMercy.Plugin.TorrentDownloader.Configuration;
using NoMercy.Plugin.TorrentDownloader.Core.Activity;
using NoMercy.Plugin.TorrentDownloader.Core.Sources;
using NoMercy.Plugin.TorrentDownloader.Hosting;
using NoMercy.Plugin.TorrentDownloader.Solver;
using NoMercy.Plugin.TorrentDownloader.Tests.TestSupport;
using NoMercy.Plugin.TorrentDownloader.Views;
using NoMercy.PluginSdk.Abstractions;
using Xunit;

namespace NoMercy.Plugin.TorrentDownloader.Tests.Solver;

/// <summary>
/// Which browser a run uses: the plugin's own Chrome when it may, the server's otherwise, and the sentence
/// the owner is told (<c>docs/07-solver.md</c> § Which browser a run uses).
/// </summary>
public sealed class ChallengeBrowserTests : IDisposable
{
    private static readonly Uri Listing = new("https://www.1337x.to/sort-category-search/a/TV/time/desc/1/");

    private const string HostReason = "Chrome is not installed on this host.";
    private const string HostWhy = "Chrome is not installed on this host, so sources behind a challenge are off.";

    private readonly string _folder =
        Path.Combine(Path.GetTempPath(), "nomercy-torrent-tests", Guid.NewGuid().ToString("n"));

    private string Binary()
    {
        string path = Path.Combine(_folder, "installed", "chrome.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, string.Empty);

        return path;
    }

    private ChallengeBrowser Browser(FakeChrome chrome, FakeBrowser server, bool granted, params string[] candidates)
    {
        FakeGrants grants = new();

        if (granted)
        {
            grants.Hold(ChromeGrant.Kind, Binary());
        }

        ChromeGrant grant = new(() => chrome, () => grants, _folder, new CapturingLogger(), new(_ => candidates, true));

        return new(
            new(() => server, new CapturingLogger()),
            new(() => chrome, grant, _folder, new CapturingLogger(), connect: chrome.ConnectAsync, ask: chrome.AskAsync),
            grant);
    }

    [Fact]
    public async Task AUsableOwnChromeIsUsedAndTheServersBrowserIsNotAsked()
    {
        FakeChrome chrome = new();
        FakeBrowser server = new();
        await using ChallengeBrowser browser = Browser(chrome, server, granted: true);

        await browser.LookAsync(CancellationToken.None);
        IBrowserTab tab = (await browser.ForAsync(Listing.Host, CancellationToken.None))!;
        await tab.GoToAsync(Listing, CancellationToken.None);

        Assert.Single(chrome.Spawned);
        Assert.Equal(0, server.Opens);
        Assert.Null(browser.WhyNot);
        Assert.Null(browser.Notice);
    }

    [Fact]
    public async Task WithNoUsableOwnChromeTheServersBrowserIsUsedAsBefore()
    {
        FakeChrome chrome = new();
        FakeBrowser server = new();
        string waiting = Binary();
        await using ChallengeBrowser browser = Browser(chrome, server, granted: false, waiting);

        await browser.LookAsync(CancellationToken.None);
        IBrowserTab tab = (await browser.ForAsync(Listing.Host, CancellationToken.None))!;
        await tab.GoToAsync(Listing, CancellationToken.None);

        Assert.Empty(chrome.Spawned);
        Assert.Equal(1, server.Opens);
        Assert.Null(browser.WhyNot);

        // The server's browser clears no challenge, so the approval is still worth asking for out loud.
        Assert.Equal(ChallengeBrowser.Approve(waiting), browser.Notice);
    }

    [Fact]
    public async Task WithNeitherTheSentenceSaysWhatTheOwnerCanDo()
    {
        string waiting = Binary();
        await using ChallengeBrowser browser = Browser(new(), new() { Reason = HostReason }, granted: false, waiting);

        await browser.LookAsync(CancellationToken.None);

        Assert.Equal(ChallengeBrowser.Approve(waiting), browser.WhyNot);
        Assert.Null(await browser.ForAsync(Listing.Host, CancellationToken.None));
    }

    [Fact]
    public void TheVerdictIsTheSentenceTheOwnerCanActOn()
    {
        const string Refusal = "The plugin may not start a process.";

        Assert.Equal(new(null, false), ChallengeBrowser.Verdict(new(ChromeStanding.Usable, "c"), null, HostWhy));
        Assert.Equal(
            new(
                "The sources behind a challenge are read in a browser this plugin starts out of sight. Approve it on the plugin's page in the server's dashboard: c.",
                true),
            ChallengeBrowser.Verdict(new(ChromeStanding.AwaitingApproval, "c"), null, HostWhy));
        Assert.Equal(
            new(
                "The sources behind a challenge need Chrome, Edge, Brave or Chromium on this server, and none was found. Install one of them; the plugin then asks to use it.",
                true),
            ChallengeBrowser.Verdict(new(ChromeStanding.NotFound), null, HostWhy));
        Assert.Equal(new(null, false), ChallengeBrowser.Verdict(new(ChromeStanding.NotFound), null, null));
        Assert.Equal(new(HostWhy, true), ChallengeBrowser.Verdict(new(ChromeStanding.Unavailable), null, HostWhy));
        Assert.Equal(new(null, false), ChallengeBrowser.Verdict(new(ChromeStanding.Unavailable), null, null));
        Assert.Equal(
            new("The plugin may not start a process, so sources behind a challenge are off.", true),
            ChallengeBrowser.Verdict(new(ChromeStanding.Usable, "c"), Refusal, HostWhy));
        Assert.Equal(
            new("The plugin may not start a process, so the server's browser is used instead.", false),
            ChallengeBrowser.Verdict(new(ChromeStanding.Usable, "c"), Refusal, null));
    }

    /// <remarks>
    /// <strong>G7.</strong> A browser that will not start is a host that was not cleared. The journal said
    /// "cleared without a cookie, so its pages come from the browser" of each such host, counted it as
    /// cleared, and closed the pass with "1 cleared": the Activity page of a run whose browser never came up
    /// read as a run that went well.
    /// </remarks>
    [Fact]
    public async Task AHostWhoseSolveFailedIsJournalledAsNotClearedWithItsReason()
    {
        IReadOnlyList<SourceDefinition> shipped = new CatalogueLoader(new CapturingLogger()).Load();
        Settings settings = new();

        foreach (SourceDefinition other in shipped.Where(one => one.Name != "1337x"))
        {
            settings.DisabledDefaultSources.Add(other.Name);
        }

        SourceDefinition gated = shipped.Single(one => one.Name == "1337x");
        Uri address = new((gated.SearchAddress ?? gated.Url).Replace("{query}", "a", StringComparison.Ordinal));

        FakeHttp http = new FakeHttp().Answers(
            HttpStatusCode.Forbidden,
            "<html><head><title>Just a moment...</title></head></html>",
            (CloudflareChallenge.MitigatedHeader, "challenge"));

        FakeGrants grants = new();
        grants.Grant(address.Host);

        string binary = Binary();
        grants.Hold(ChromeGrant.Kind, binary);

        ActivityJournal journal = new();

        await using Chain chain = new(
            new FakePluginContext
            {
                DataFolderPath = _folder,
                Permits = grants,
                Hidden = new() { Reason = HostReason },
                Processes = new() { DiesSaying = "The profile appears to be in use." },
            },
            journal,
            shipped,
            http,
            chromes: new(_ => [binary], true));

        await chain.ClearTheWayAsync(settings, CancellationToken.None);

        ActivitySnapshot after = journal.Snapshot();
        string[] said = [.. after.History.Where(one => one.Stage == ActivityStage.Clearance).Select(one => one.Detail ?? string.Empty)];

        Assert.DoesNotContain(said, one => one.Contains("cleared without a cookie", StringComparison.Ordinal));
        Assert.Contains(said, one => one.Contains("did not load", StringComparison.Ordinal)
                                     && one.Contains("The profile appears to be in use.", StringComparison.Ordinal));
        Assert.Contains("0 cleared, 1 not cleared, and the browser closed", said);
    }

    [Fact]
    public async Task TheClearancePassAsksForTheChromeAndSaysInTheJournalThatItIsWaiting()
    {
        IReadOnlyList<SourceDefinition> shipped = new CatalogueLoader(new CapturingLogger()).Load();
        Settings settings = new();

        foreach (SourceDefinition other in shipped.Where(one => one.Name != "1337x"))
        {
            settings.DisabledDefaultSources.Add(other.Name);
        }

        SourceDefinition gated = shipped.Single(one => one.Name == "1337x");
        Uri address = new((gated.SearchAddress ?? gated.Url).Replace("{query}", "a", StringComparison.Ordinal));

        FakeHttp http = new FakeHttp().Answers(
            HttpStatusCode.Forbidden,
            "<html><head><title>Just a moment...</title></head></html>",
            (CloudflareChallenge.MitigatedHeader, "challenge"));

        FakeGrants grants = new();
        grants.Grant(address.Host);

        ActivityJournal journal = new();
        string waiting = Binary();

        await using Chain chain = new(
            new FakePluginContext { DataFolderPath = _folder, Permits = grants, Hidden = new() { Reason = HostReason }, Processes = new() },
            journal,
            shipped,
            http,
            chromes: new(_ => [waiting], true));

        await chain.ClearTheWayAsync(settings, CancellationToken.None);

        Assert.Contains(grants.Requested, one => one.Kind == ChromeGrant.Kind && one.Host == waiting);
        Assert.Contains(
            journal.Snapshot().History,
            one => one.Stage == ActivityStage.Clearance && one.Detail == ChallengeBrowser.Approve(waiting));
    }

    /// <remarks>
    /// The server's browser stands in, and clears nothing: without the line in the journal a run with an
    /// unapproved or refused Chrome looks like sites failing.
    /// </remarks>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task WhereTheServersBrowserStandsInTheJournalStillSaysWhatTheOwnerHasToDo(bool refused)
    {
        IReadOnlyList<SourceDefinition> shipped = new CatalogueLoader(new CapturingLogger()).Load();
        Settings settings = new();

        foreach (SourceDefinition other in shipped.Where(one => one.Name != "1337x"))
        {
            settings.DisabledDefaultSources.Add(other.Name);
        }

        FakeHttp http = new FakeHttp().Answers(
            HttpStatusCode.Forbidden,
            "<html><head><title>Just a moment...</title></head></html>",
            (CloudflareChallenge.MitigatedHeader, "challenge"));

        FakeGrants grants = new();
        string binary = Binary();
        PluginRefusal refusal = PluginRefusalMessages.ProcessSpawnUndeclared("test", "chrome");

        if (refused)
        {
            grants.Hold(ChromeGrant.Kind, binary);
        }

        ActivityJournal journal = new();

        await using Chain chain = new(
            new FakePluginContext
            {
                DataFolderPath = _folder,
                Permits = grants,
                Hidden = new(),
                Processes = new() { Refuses = refused ? new(refusal) : null },
            },
            journal,
            shipped,
            http,
            chromes: new(_ => [binary], true));

        SourceDefinition gated = shipped.Single(one => one.Name == "1337x");
        grants.Grant(new Uri((gated.SearchAddress ?? gated.Url).Replace("{query}", "a", StringComparison.Ordinal)).Host);

        await chain.ClearTheWayAsync(settings, CancellationToken.None);

        string expected = refused
            ? $"{chain.ChromeRefusal?.TrimEnd('.')}, so the server's browser is used instead."
            : ChallengeBrowser.Approve(binary);

        Assert.Contains(
            journal.Snapshot().History,
            one => one.Stage == ActivityStage.Clearance && one.Detail == expected);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task TheSourcesPageSaysWhatTheOwnerHasToDoForAChromeAndStartsAndAsksNothing(bool found)
    {
        FakeGrants grants = new();
        FakeChrome chrome = new();
        string waiting = Binary();
        using TorrentDownloaderPlugin plugin = new() { Chromes = new(_ => found ? [waiting] : [], true) };

        plugin.Initialize(new FakePluginContext
        {
            DataFolderPath = _folder,
            Permits = grants,
            Hidden = new() { Reason = HostReason },
            Processes = chrome,
        });

        PluginView view = await plugin.GetViewAsync(Requests.View(Pages.SourcesRoute), CancellationToken.None);

        string words = string.Join(" ", Rendered.EveryValue(view));
        string sentence = found ? ChallengeBrowser.Approve(waiting) : ChallengeBrowser.NoChrome;

        Assert.Contains($"{sentence} Off:", words, StringComparison.Ordinal);
        Assert.Empty(chrome.Spawned);
        Assert.Empty(grants.Requested);
    }

    /// <remarks>A notice that switches nothing off names no source as off and leaves the rows their own words.</remarks>
    [Fact]
    public void ANoticeThatSwitchesNothingOffLeavesTheRowsAlone()
    {
        PluginView view = SourcesView.Render(
            [new("1337x", DateTimeOffset.UtcNow, 0, "an old refusal", TimeSpan.FromSeconds(1), null)],
            DateTimeOffset.UtcNow,
            browserOff: new(ChallengeBrowser.Approve("c"), ["1337x"], Off: false));

        string words = string.Join(" ", Rendered.EveryValue(view));

        Assert.Contains(ChallengeBrowser.Approve("c"), words, StringComparison.Ordinal);
        Assert.DoesNotContain("Off:", words, StringComparison.Ordinal);
        Assert.Contains("an old refusal", words, StringComparison.Ordinal);
    }

    public void Dispose()
    {
        TemporaryFolder.Forget(_folder);
    }
}
