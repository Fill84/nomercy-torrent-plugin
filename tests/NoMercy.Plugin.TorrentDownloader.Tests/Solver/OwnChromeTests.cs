using System.Globalization;
using System.Text.Json;
using NoMercy.Plugin.TorrentDownloader.Core.Sources;
using NoMercy.Plugin.TorrentDownloader.Solver;
using NoMercy.Plugin.TorrentDownloader.Tests.TestSupport;
using NoMercy.PluginSdk.Abstractions;
using Xunit;

namespace NoMercy.Plugin.TorrentDownloader.Tests.Solver;

/// <summary>
/// The Chrome the plugin starts for itself (<c>docs/07-solver.md</c> § The browser): when it starts, with
/// what, what its tabs say to it, and how it goes away.
/// </summary>
public sealed class OwnChromeTests : IDisposable
{
    private static readonly Uri Listing = new("https://www.1337x.to/sort-category-search/a/TV/time/desc/1/");
    private static readonly Uri Elsewhere = new("https://extranet.torrentbay.st/browse/?q=a");

    private readonly string _folder =
        Path.Combine(Path.GetTempPath(), "nomercy-torrent-tests", Guid.NewGuid().ToString("n"));

    private OwnChromeTabs Tabs(FakeChrome chrome, TimeSpan? stopTimeout = null, TimeSpan? startTimeout = null)
    {
        string binary = Path.Combine(_folder, "installed", "chrome.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(binary)!);
        File.WriteAllText(binary, string.Empty);

        FakeGrants grants = new();
        grants.Hold(ChromeGrant.Kind, binary);

        ChromeGrant grant = new(() => chrome, () => grants, _folder, new CapturingLogger(), new(_ => [binary], true));

        return new(() => chrome, grant, _folder, new CapturingLogger(), connect: chrome.ConnectAsync,
            startTimeout: startTimeout, stopTimeout: stopTimeout, ask: chrome.AskAsync);
    }

    private static async Task<IBrowserTab> Open(OwnChromeTabs tabs, Uri url)
    {
        IBrowserTab tab = (await tabs.ForAsync(url.Host, CancellationToken.None))!;
        await tab.GoToAsync(url, CancellationToken.None);

        return tab;
    }

    [Fact]
    public async Task NothingIsStartedAtTheAskAndOneChromeAtTheFirstNavigation()
    {
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome);

        IBrowserTab tab = (await tabs.ForAsync(Listing.Host, CancellationToken.None))!;

        Assert.Empty(chrome.Spawned);

        await tab.GoToAsync(Listing, CancellationToken.None);
        await tab.GoToAsync(Listing, CancellationToken.None);

        Assert.Equal("chrome", Assert.Single(chrome.Spawned).Binary);
    }

    /// <remarks>
    /// Port nought is what makes Chrome announce it is automated, and no challenge then clears
    /// (<c>docs/10-known-failures.md</c> D5).
    /// </remarks>
    [Fact]
    public async Task ChromeIsStartedOnANamedPortOffTheScreenAndNeverHeadlessOrAutomated()
    {
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Open(tabs, Listing);

        IReadOnlyList<string> arguments = Assert.Single(chrome.Spawned).Arguments;
        string port = arguments.Single(one => one.StartsWith("--remote-debugging-port=", StringComparison.Ordinal));
        int number = int.Parse(port["--remote-debugging-port=".Length..], CultureInfo.InvariantCulture);

        Assert.True(number > 0, port);
        Assert.Contains("--remote-debugging-address=127.0.0.1", arguments);
        Assert.Contains($"--user-data-dir={Path.Combine(_folder, "chrome-profile")}", arguments);
        Assert.Contains("--window-position=-32000,-32000", arguments);
        Assert.Contains("--window-size=1280,1024", arguments);
        Assert.Contains("--disable-features=CalculateNativeWinOcclusion", arguments);
        Assert.Contains("--disable-backgrounding-occluded-windows", arguments);
        Assert.Contains("--disable-renderer-backgrounding", arguments);
        Assert.Contains("--disable-background-mode", arguments);
        Assert.Contains("--no-first-run", arguments);
        Assert.Contains("--no-default-browser-check", arguments);
        Assert.Equal("about:blank", arguments[^1]);
        Assert.DoesNotContain(arguments, one => one.StartsWith("--headless", StringComparison.Ordinal));
        Assert.DoesNotContain("--enable-automation", arguments);
        Assert.Equal(new Uri($"ws://127.0.0.1:{number}/devtools/browser/the-browser"), Assert.Single(chrome.Connected));
    }

    /// <remarks>
    /// Chrome writes where its control channel is to a file only when it was given port 0, so on a named
    /// port it is asked on that port (measured 27 December 2026).
    /// </remarks>
    [Fact]
    public async Task ChromeIsAskedForItsControlChannelOnThePortItWasStartedOn()
    {
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Open(tabs, Listing);

        Assert.Contains($"--remote-debugging-port={Assert.Single(chrome.Asked)}", Assert.Single(chrome.Spawned).Arguments);
    }

    [Fact]
    public async Task AChromeStillComingUpIsAskedAgainUntilItNamesItsChannel()
    {
        FakeChrome chrome = new() { NotYet = 3 };
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Open(tabs, Listing).WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal(4, chrome.Asked.Count);
        Assert.Equal(new Uri($"ws://127.0.0.1:{chrome.Asked[0]}/devtools/browser/the-browser"), Assert.Single(chrome.Connected));
    }

    [Fact]
    public async Task AChromeThatNeverAnswersFailsInTimeAndIsEnded()
    {
        FakeChrome chrome = new() { NeverAnswers = true };
        await using OwnChromeTabs tabs = Tabs(chrome, startTimeout: TimeSpan.FromMilliseconds(300));

        TimeoutException late = await Assert.ThrowsAsync<TimeoutException>(
            () => Open(tabs, Listing).WaitAsync(TimeSpan.FromSeconds(10)));

        Assert.StartsWith("Chrome did not open its control channel within", late.Message, StringComparison.Ordinal);
        Assert.True(chrome.Handles[0].Killed);
        Assert.True(chrome.Handles[0].Disposed);
    }

    /// <remarks>What answers on the port is spoken to and told where to go: it must be on this machine.</remarks>
    [Fact]
    public async Task AControlChannelOnAnotherHostIsRefused()
    {
        FakeChrome chrome = new() { AnswersWith = new("ws://192.0.2.7:9222/devtools/browser/elsewhere") };
        await using OwnChromeTabs tabs = Tabs(chrome);

        InvalidOperationException refused = await Assert.ThrowsAsync<InvalidOperationException>(
            () => Open(tabs, Listing).WaitAsync(TimeSpan.FromSeconds(10)));

        Assert.Contains("192.0.2.7", refused.Message, StringComparison.Ordinal);
        Assert.Empty(chrome.Connected);
    }

    [Fact]
    public async Task ASecondHostOpensASecondPageInTheSameChrome()
    {
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Open(tabs, Listing);
        await Open(tabs, Elsewhere);
        await Open(tabs, Listing);

        Assert.Single(chrome.Spawned);
        Assert.Equal(2, chrome.Commands.Count(one => Method(one) == "Target.createTarget"));
    }

    [Fact]
    public async Task GoingToAnAddressNavigatesItsOwnPageAndWaitsUntilItIsNoLongerLoading()
    {
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Open(tabs, Listing);

        List<JsonElement> commands = [.. chrome.Commands];
        Assert.Equal(
            ["Target.createTarget", "Target.attachToTarget", "Page.navigate", "Runtime.evaluate"],
            commands.Select(Method));
        Assert.True(commands[1].GetProperty("params").GetProperty("flatten").GetBoolean());
        Assert.Equal(Listing.AbsoluteUri, commands[2].GetProperty("params").GetProperty("url").GetString());
        Assert.Equal("session-2", commands[2].GetProperty("sessionId").GetString());
        Assert.Equal(OwnChromeTabs.ReadyExpression, commands[3].GetProperty("params").GetProperty("expression").GetString());
    }

    /// <remarks>The solver reads a throw as "did not load", and relies on that for a feed Chrome downloads.</remarks>
    [Fact]
    public async Task ANavigationChromeReportsAnErrorForThrows()
    {
        FakeChrome chrome = new() { NavigateError = "net::ERR_ABORTED" };
        await using OwnChromeTabs tabs = Tabs(chrome);

        Exception failed = await Assert.ThrowsAnyAsync<Exception>(() => Open(tabs, Listing));

        Assert.Contains("net::ERR_ABORTED", failed.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AReadMadeWhileThePageNavigatesIsAPageNotThereYet()
    {
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome);

        IBrowserTab tab = await Open(tabs, Listing);
        chrome.EvaluateFails = true;

        Assert.Equal(string.Empty, await tab.ContentAsync(CancellationToken.None));
        Assert.False(await tab.IsLoadedAsync(CancellationToken.None));
    }

    /// <remarks><c>cf_clearance</c> is HttpOnly, so no script in the page can see it.</remarks>
    [Fact]
    public async Task TheCookieComesFromTheNetworkForThePagesOwnAddress()
    {
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome);

        IBrowserTab tab = await Open(tabs, Listing);

        Assert.Equal("the-token", await tab.CookieAsync("cf_clearance", CancellationToken.None));
        Assert.Null(await tab.CookieAsync("absent", CancellationToken.None));

        JsonElement asked = chrome.Commands.First(one => Method(one) == "Network.getCookies");

        Assert.Equal("https://www.1337x.to/here", asked.GetProperty("params").GetProperty("urls")[0].GetString());
    }

    /// <remarks>
    /// <c>Runtime.enable</c> is what a site sees an automated browser by, and nothing here needs it.
    /// </remarks>
    [Fact]
    public async Task AWholeSolveAndReadNeverEnablesTheRuntime()
    {
        FakeChrome chrome = new() { ContentType = "application/json", InPageBody = "[{\"id\":1}]" };
        await using OwnChromeTabs tabs = Tabs(chrome);
        BrowserSolver solver = new(tabs, new CapturingLogger());

        Clearance? clearance = await solver.SolveAsync(Listing, CancellationToken.None);
        string? body = await solver.GetPageAsync(Listing, CancellationToken.None);

        Assert.Equal(new("the-token", "Mozilla/5.0 (the own Chrome)"), clearance);
        Assert.Equal("[{\"id\":1}]", body);
        Assert.Contains(chrome.Commands, one => Method(one) == "Runtime.evaluate");
        Assert.DoesNotContain(chrome.Commands, one => Method(one) == "Runtime.enable");
    }

    [Fact]
    public async Task AReloadAsksThePageToReloadAndAClosedRunClosesItsPages()
    {
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome);

        IBrowserTab tab = await Open(tabs, Listing);
        await tab.ReloadAsync(CancellationToken.None);
        await tabs.CloseAllAsync(CancellationToken.None);

        Assert.Contains(chrome.Commands, one => Method(one) == "Page.reload");
        Assert.Contains(chrome.Commands, one => Method(one) == "Target.closeTarget");
        await Assert.ThrowsAsync<ObjectDisposedException>(() => tab.GoToAsync(Listing, CancellationToken.None));
    }

    [Fact]
    public async Task TheRunsEndClosesTheBrowserAndTheNextRunStartsAnother()
    {
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Open(tabs, Listing);
        await tabs.CloseAllAsync(CancellationToken.None);

        Assert.Contains(chrome.Commands, one => Method(one) == "Browser.close");
        Assert.False(chrome.Handles[0].Killed);
        Assert.True(chrome.Handles[0].Disposed);

        await Open(tabs, Listing);

        Assert.Equal(2, chrome.Spawned.Count);
    }

    [Fact]
    public async Task AChromeThatDoesNotExitIsKilledAndItsHandleDisposed()
    {
        FakeChrome chrome = new() { ExitsOnClose = false };
        await using OwnChromeTabs tabs = Tabs(chrome, TimeSpan.FromMilliseconds(50));

        await Open(tabs, Listing);
        await tabs.CloseAllAsync(CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(10));

        Assert.True(chrome.Handles[0].Killed);
        Assert.True(chrome.Handles[0].Disposed);
    }

    [Fact]
    public async Task AStopThatThrowsDoesNotThrowOutOfTheRunsEnd()
    {
        FakeChrome chrome = new() { ExitsOnClose = false, FailsToStop = true };
        await using OwnChromeTabs tabs = Tabs(chrome, TimeSpan.FromMilliseconds(50));

        await Open(tabs, Listing);
        await tabs.CloseAllAsync(CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(10));

        Assert.True(chrome.Handles[0].Disposed);
    }

    [Fact]
    public async Task AChromeThatExitsBeforeItsControlChannelFailsWithItsLastWords()
    {
        FakeChrome chrome = new() { DiesSaying = "first line\nThe profile appears to be in use." };
        await using OwnChromeTabs tabs = Tabs(chrome);

        Exception failed = await Assert.ThrowsAnyAsync<Exception>(() => Open(tabs, Listing).WaitAsync(TimeSpan.FromSeconds(10)));

        Assert.Contains("The profile appears to be in use.", failed.Message, StringComparison.Ordinal);

        // Once a run: a Chrome that will not start is not started again for every host.
        await Assert.ThrowsAnyAsync<Exception>(() => Open(tabs, Elsewhere).WaitAsync(TimeSpan.FromSeconds(10)));
        Assert.Single(chrome.Spawned);
        Assert.True(chrome.Handles[0].Disposed);
    }

    [Fact]
    public async Task ARefusedCapabilityIsRememberedForTheRunAndForgottenWithIt()
    {
        PluginRefusal refusal = PluginRefusalMessages.ProcessSpawnUndeclared("test", "chrome");
        FakeChrome chrome = new() { Refuses = new(refusal) };
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Assert.ThrowsAsync<PluginRefusedException>(() => Open(tabs, Listing));

        Assert.StartsWith(refusal.What, tabs.Refused, StringComparison.Ordinal);
        Assert.Null(await tabs.ForAsync(Elsewhere.Host, CancellationToken.None));
        Assert.Single(chrome.Spawned);

        await tabs.CloseAllAsync(CancellationToken.None);

        Assert.Null(tabs.Refused);
        // Still sayable after the run, which is when the owner opens the page.
        Assert.NotNull(tabs.LastRefusal);
        Assert.NotNull(await tabs.ForAsync(Elsewhere.Host, CancellationToken.None));
    }

    private static string Method(JsonElement command)
    {
        return command.GetProperty("method").GetString()!;
    }

    public void Dispose()
    {
        TemporaryFolder.Forget(_folder);
    }
}
