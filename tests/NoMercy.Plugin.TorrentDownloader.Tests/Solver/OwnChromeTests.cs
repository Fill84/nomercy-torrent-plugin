using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Time.Testing;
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

    private OwnChromeTabs Tabs(
        FakeChrome chrome,
        TimeSpan? stopTimeout = null,
        TimeSpan? startTimeout = null,
        bool askItself = false,
        TimeProvider? time = null)
    {
        string binary = Path.Combine(_folder, "installed", "chrome.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(binary)!);
        File.WriteAllText(binary, string.Empty);

        FakeGrants grants = new();
        grants.Hold(ChromeGrant.Kind, binary);

        ChromeGrant grant = new(() => chrome, () => grants, _folder, new CapturingLogger(), new(_ => [binary], true));

        return new(() => chrome, grant, _folder, new CapturingLogger(), time, chrome.ConnectAsync,
            startTimeout: startTimeout, stopTimeout: stopTimeout, ask: askItself ? null : chrome.AskAsync);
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
    public async Task ChromeIsStartedOnANamedPortWithoutAWindowAndNeverHeadlessOrAutomated()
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
        Assert.Contains("--no-startup-window", arguments);
        Assert.DoesNotContain("about:blank", arguments);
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

        Assert.StartsWith("The browser did not open its control channel within", late.Message, StringComparison.Ordinal);
        Assert.True(chrome.Handles[0].Killed);
        Assert.True(chrome.Handles[0].Disposed);
    }

    /// <remarks>What answers on the port is spoken to and told where to go: it must be on this machine.</remarks>
    [Fact]
    public async Task AControlChannelOnAnotherHostIsRefused()
    {
        FakeChrome chrome = new() { AnswersWith = _ => "ws://192.0.2.7:9222/devtools/browser/elsewhere" };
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
        Assert.Equal(2, chrome.Commands.Count(one => Method(one) == "Target.attachToTarget"));
    }

    [Fact]
    public async Task GoingToAnAddressNavigatesItsOwnPageAndWaitsUntilItIsNoLongerLoading()
    {
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Open(tabs, Listing);

        List<JsonElement> commands = [.. chrome.Commands];
        Assert.Equal(
            [
                "Browser.setDownloadBehavior",
                "Target.createBrowserContext",
                "Target.createTarget",
                "Target.createTarget",
                "Target.disposeBrowserContext",
                "Target.createTarget",
                "Target.attachToTarget",
                "Page.navigate",
                "Runtime.evaluate",
            ],
            commands.Select(Method));
        commands.RemoveRange(0, 5);
        Assert.True(commands[1].GetProperty("params").GetProperty("flatten").GetBoolean());
        Assert.Equal(Listing.AbsoluteUri, commands[2].GetProperty("params").GetProperty("url").GetString());
        Assert.Equal("session-7", commands[2].GetProperty("sessionId").GetString());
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

    /// <remarks>
    /// <c>docs/10-known-failures.md</c> D11: Edge 159 starts itself again as another process, on the same port,
    /// and the one that was started ends with code 0 (29 December 2026). That was read as a browser gone.
    /// </remarks>
    [Fact]
    public async Task ABrowserThatStartsItselfAgainIsUsedAndIsAskedToClose()
    {
        FakeChrome chrome = new() { StartsItselfAgain = true, NotYet = 3 };
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Open(tabs, Listing).WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Single(chrome.Spawned);
        Assert.Equal(0, Closes(chrome));

        await tabs.CloseAllAsync(CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal(1, Closes(chrome));
        Assert.True(chrome.Handles[0].Disposed);
    }

    /// <remarks>Handing over to a browser that already has the profile looks the same, and nothing answers then.</remarks>
    [Fact]
    public async Task ABrowserThatEndsWithCodeNoughtAndNeverAnswersFailsAfterTenSeconds()
    {
        FakeTimeProvider clock = new();
        FakeChrome chrome = new() { StartsItselfAgain = true, NeverAnswers = true };
        await using OwnChromeTabs tabs = Tabs(chrome, time: clock);

        Task<IBrowserTab> opening = Open(tabs, Listing);
        DateTimeOffset began = clock.GetUtcNow();
        await Until(() =>
        {
            clock.Advance(TimeSpan.FromMilliseconds(500));

            return opening.IsCompleted;
        });

        InvalidOperationException failed = await Assert.ThrowsAsync<InvalidOperationException>(() => opening);

        Assert.Contains("exited with code 0", failed.Message, StringComparison.Ordinal);
        Assert.True(clock.GetUtcNow() - began >= TimeSpan.FromSeconds(10));
    }

    /// <remarks>A browser whose own process is gone can be ended in no other way than by asking it.</remarks>
    [Fact]
    public async Task ABrowserThatCouldNotBeMadeReadyIsAskedToClose()
    {
        FakeChrome chrome = new() { RefusesPages = true };
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Assert.ThrowsAnyAsync<Exception>(() => Open(tabs, Listing).WaitAsync(TimeSpan.FromSeconds(10)));

        Assert.Equal(1, Closes(chrome));
        Assert.True(chrome.Handles[0].Disposed);
    }

    /// <remarks>
    /// Left running it would hold the profile, and every later start would hand over to it and fail. It has no
    /// process here to kill, so it is found on its port.
    /// </remarks>
    [Fact]
    public async Task ABrowserThatStartedItselfAgainIsClosedWhenItsStartFails()
    {
        FakeChrome chrome = new() { StartsItselfAgain = true, ConnectFails = 1 };
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Assert.ThrowsAsync<IOException>(() => Open(tabs, Listing).WaitAsync(TimeSpan.FromSeconds(10)));

        Assert.Equal(1, Closes(chrome));
    }

    [Fact]
    public async Task ABrowserThatStartedItselfAgainIsClosedWhenItsStartIsCancelled()
    {
        FakeChrome chrome = new() { StartsItselfAgain = true, NotYet = 3 };
        await using OwnChromeTabs tabs = Tabs(chrome);
        using CancellationTokenSource stop = new();
        IBrowserTab tab = (await tabs.ForAsync(Listing.Host, CancellationToken.None))!;

        Task going = tab.GoToAsync(Listing, stop.Token);
        await stop.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => going.WaitAsync(TimeSpan.FromSeconds(10)));
        Assert.Equal(1, Closes(chrome));
    }

    [Fact]
    public async Task ABrowserThatStartedItselfAgainIsClosedWhenItsChannelWasLost()
    {
        FakeChrome chrome = new() { StartsItselfAgain = true };
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Open(tabs, Listing).WaitAsync(TimeSpan.FromSeconds(10));
        chrome.Sockets[0].Close();
        await tabs.CloseAllAsync(CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal(1, Closes(chrome));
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

    /// <remarks>
    /// A window nobody sees must not drop a file into the server user's Downloads folder, and a feed Chrome
    /// will not show would be saved there on every run.
    /// </remarks>
    [Fact]
    public async Task EveryStartedChromeIsToldToDownloadNothingBeforeItOpensAPage()
    {
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Open(tabs, Listing);
        await Open(tabs, Elsewhere);

        JsonElement rule = Assert.Single(chrome.Commands, one => Method(one) == "Browser.setDownloadBehavior");

        Assert.Equal("deny", rule.GetProperty("params").GetProperty("behavior").GetString());
        Assert.False(rule.TryGetProperty("sessionId", out _));
        Assert.Equal("Browser.setDownloadBehavior", Method(chrome.Commands[0]));

        await tabs.CloseAllAsync(CancellationToken.None);
        await Open(tabs, Listing);

        Assert.Equal("Browser.setDownloadBehavior", Method(chrome.Sockets[1].Sent[0]));
    }

    [Fact]
    public async Task AChromeThatRefusesTheDownloadRuleStillSolves()
    {
        FakeChrome chrome = new() { RefusesDownloadRule = true };
        await using OwnChromeTabs tabs = Tabs(chrome);
        BrowserSolver solver = new(tabs, new CapturingLogger());

        Clearance? clearance = await solver.SolveAsync(Listing, CancellationToken.None);

        Assert.Equal("the-token", clearance?.Cookie);
        Assert.Contains(chrome.Commands, one => Method(one) == "Browser.setDownloadBehavior");
    }

    /// <remarks>
    /// The kept profile may hold another host's clearance. Read there after a redirect it would be kept, and
    /// sent, under the name of the host that was asked.
    /// </remarks>
    [Fact]
    public async Task APageRedirectedToAnotherHostGivesNoCookieAndAsksForNone()
    {
        FakeChrome chrome = new() { Address = "https://another.example/landed" };
        await using OwnChromeTabs tabs = Tabs(chrome);

        IBrowserTab tab = await Open(tabs, Listing);

        Assert.Null(await tab.CookieAsync("cf_clearance", CancellationToken.None));
        Assert.DoesNotContain(chrome.Commands, one => Method(one) == "Network.getCookies");
    }

    [Theory]
    [InlineData("ws://127.0.0.1:{1}/devtools/browser/x")]
    [InlineData("ws://localhost:{0}/devtools/browser/x")]
    [InlineData("wss://127.0.0.1:{0}/devtools/browser/x")]
    public async Task OnlyTheAddressOnTheVeryPortAskedIsAccepted(string answered)
    {
        FakeChrome chrome = new()
        {
            AnswersWith = port => string.Format(CultureInfo.InvariantCulture, answered, port, port == 65535 ? 1 : port + 1),
        };
        await using OwnChromeTabs tabs = Tabs(chrome);

        InvalidOperationException refused = await Assert.ThrowsAsync<InvalidOperationException>(
            () => Open(tabs, Listing).WaitAsync(TimeSpan.FromSeconds(10)));

        Assert.Contains("ws://127.0.0.1:", refused.Message, StringComparison.Ordinal);
        Assert.Empty(chrome.Connected);
    }

    /// <remarks>
    /// The one test of the real question, over the loopback address: the port answers with a redirect to a
    /// second listener that would name a channel, and it must not be followed.
    /// </remarks>
    [Fact]
    public async Task ARedirectFromThePortIsNotFollowed()
    {
        using TcpListener elsewhere = new(IPAddress.Loopback, 0);
        using CancellationTokenSource done = new(TimeSpan.FromSeconds(20));
        elsewhere.Start();

        int other = ((IPEndPoint)elsewhere.LocalEndpoint).Port;
        int followed = 0;
        TcpListener? asked = null;

        FakeChrome chrome = new()
        {
            Listens = port =>
            {
                asked = new(IPAddress.Loopback, port);
                asked.Start();

                _ = Serve(asked, $"HTTP/1.1 302 Found\r\nLocation: http://127.0.0.1:{other}/json/version\r\nContent-Length: 0\r\nConnection: close\r\n\r\n", null, done.Token);

                string body = $$"""{"webSocketDebuggerUrl":"ws://127.0.0.1:{{port}}/devtools/browser/x"}""";
                _ = Serve(elsewhere, $"HTTP/1.1 200 OK\r\nContent-Length: {body.Length}\r\nConnection: close\r\n\r\n{body}", () => followed++, done.Token);
            },
        };

        try
        {
            await using OwnChromeTabs tabs = Tabs(chrome, startTimeout: TimeSpan.FromSeconds(1), askItself: true);

            await Assert.ThrowsAsync<TimeoutException>(() => Open(tabs, Listing).WaitAsync(TimeSpan.FromSeconds(10)));

            Assert.Equal(0, followed);
            Assert.Empty(chrome.Connected);
        }
        finally
        {
            await done.CancelAsync();
            asked?.Dispose();
        }
    }

    /// <remarks>
    /// The list is compared whole: started with it, Chrome, Brave and Edge cleared every challenge asked of
    /// them (measured 29 December 2026). The cache limit is there because the kept profile
    /// measured 161 MB on the owner's server after one run.
    /// </remarks>
    [Fact]
    public async Task TheArgumentsAreExactlyTheMeasuredOnes()
    {
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Open(tabs, Listing);

        Assert.Equal(
            [
                $"--remote-debugging-port={Assert.Single(chrome.Asked)}",
                "--remote-debugging-address=127.0.0.1",
                $"--user-data-dir={Path.Combine(_folder, "chrome-profile")}",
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
            ],
            Assert.Single(chrome.Spawned).Arguments);
    }

    /// <remarks><c>docs/10-known-failures.md</c> D6: it stood with its control port open until the run ended.</remarks>
    [Fact]
    public async Task ABrowserIdleForSixtySecondsIsClosedAndTheNextPageStartsAnother()
    {
        FakeTimeProvider clock = new();
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome, time: clock);

        await (await Open(tabs, Listing)).DisposeAsync();

        clock.Advance(TimeSpan.FromSeconds(59));
        Assert.Equal(0, Closes(chrome));

        clock.Advance(TimeSpan.FromSeconds(1));
        Assert.Equal(1, Closes(chrome));
        await Until(() => chrome.Handles[0].Disposed);

        await Open(tabs, Listing).WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal(2, chrome.Spawned.Count);
    }

    [Fact]
    public async Task ATabInUseKeepsTheBrowserOpenHoweverLongItTakes()
    {
        FakeTimeProvider clock = new();
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome, time: clock);

        IBrowserTab busy = await Open(tabs, Listing);
        await (await Open(tabs, Elsewhere)).DisposeAsync();

        clock.Advance(TimeSpan.FromSeconds(60));
        clock.Advance(TimeSpan.FromMinutes(30));
        Assert.Equal(0, Closes(chrome));

        await busy.DisposeAsync();
        clock.Advance(TimeSpan.FromSeconds(60));

        Assert.Equal(1, Closes(chrome));
    }

    [Fact]
    public async Task ATabAskedForAtFiftyNineSecondsStartsTheClockAgain()
    {
        FakeTimeProvider clock = new();
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome, time: clock);

        await (await Open(tabs, Listing)).DisposeAsync();
        clock.Advance(TimeSpan.FromSeconds(59));

        IBrowserTab again = (await tabs.ForAsync(Listing.Host, CancellationToken.None))!;
        clock.Advance(TimeSpan.FromSeconds(10));
        Assert.Equal(0, Closes(chrome));

        await again.DisposeAsync();
        clock.Advance(TimeSpan.FromSeconds(59));
        Assert.Equal(0, Closes(chrome));

        clock.Advance(TimeSpan.FromSeconds(1));
        Assert.Equal(1, Closes(chrome));
    }

    /// <remarks>
    /// A timer that has fired cannot be called back: its tick may arrive after a tab was asked for. The test
    /// gives that late tick by hand.
    /// </remarks>
    [Fact]
    public async Task ALateTickOfAnEarlierIdleTimeClosesNothing()
    {
        KeptTicks clock = new();
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome, time: clock);

        await (await Open(tabs, Listing)).DisposeAsync();
        Action late = clock.Idle[^1];

        await (await tabs.ForAsync(Listing.Host, CancellationToken.None))!.DisposeAsync();
        late();

        Assert.Equal(0, Closes(chrome));
    }

    [Fact]
    public async Task ATabOfTheLastRunHandedBackLateDoesNotCloseTheNextRunsBrowser()
    {
        FakeTimeProvider clock = new();
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome, time: clock);

        IBrowserTab earlier = await Open(tabs, Listing);
        await tabs.CloseAllAsync(CancellationToken.None);
        await Open(tabs, Listing);

        await earlier.DisposeAsync();
        clock.Advance(TimeSpan.FromSeconds(60));

        Assert.Equal(1, Closes(chrome));
    }

    [Fact]
    public async Task APageAskedForWhileTheIdleCloseIsBusyStartsOnlyAfterItHasEnded()
    {
        FakeTimeProvider clock = new();
        FakeChrome chrome = new() { ExitsOnClose = false };
        await using OwnChromeTabs tabs = Tabs(chrome, time: clock);
        using ExitsAtTheEnd exits = new(chrome);

        await (await Open(tabs, Listing)).DisposeAsync();
        clock.Advance(TimeSpan.FromSeconds(60));
        Assert.Equal(1, Closes(chrome));

        Task<IBrowserTab> next = Open(tabs, Listing);
        Assert.Single(chrome.Spawned);

        chrome.Handles[0].Exit(0);
        await next.WaitAsync(TimeSpan.FromSeconds(10));

        Assert.True(chrome.Handles[0].Disposed);
        Assert.Equal(2, chrome.Spawned.Count);
    }

    [Fact]
    public async Task AnIdleCloseThatFailsThrowsNothingAndALaterPageStillWorks()
    {
        FakeTimeProvider clock = new();
        FakeChrome chrome = new() { ExitsOnClose = false, FailsToStop = true };
        await using OwnChromeTabs tabs = Tabs(chrome, time: clock);
        using ExitsAtTheEnd exits = new(chrome);

        await (await Open(tabs, Listing)).DisposeAsync();
        clock.Advance(TimeSpan.FromSeconds(60));
        Assert.Equal(1, Closes(chrome));

        // The close is waiting for an exit that never comes; its five seconds pass on the test's clock.
        await Until(() =>
        {
            clock.Advance(TimeSpan.FromSeconds(1));

            return chrome.Handles[0].Disposed;
        });

        await Open(tabs, Listing).WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal(2, chrome.Spawned.Count);
    }

    [Fact]
    public async Task TheRunsEndWhileAnIdleCloseIsPendingClosesTheBrowserOnce()
    {
        FakeTimeProvider clock = new();
        FakeChrome chrome = new() { ExitsOnClose = false };
        await using OwnChromeTabs tabs = Tabs(chrome, time: clock);
        using ExitsAtTheEnd exits = new(chrome);

        await (await Open(tabs, Listing)).DisposeAsync();
        clock.Advance(TimeSpan.FromSeconds(60));
        Assert.Equal(1, Closes(chrome));

        Task ending = tabs.CloseAllAsync(CancellationToken.None);

        // The run's end waits for the close that is under way: it does not call the browser gone before it is.
        Assert.False(ending.IsCompleted);

        chrome.Handles[0].Exit(0);
        await ending.WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal(1, Closes(chrome));
        Assert.True(chrome.Handles[0].Disposed);
    }

    [Fact]
    public async Task TheLineOnTheErrorOutputAloneConnects()
    {
        FakeChrome chrome = new()
        {
            AskHangs = true,
            Announces = port => $"DevTools listening on ws://127.0.0.1:{port}/devtools/browser/said",
        };
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Open(tabs, Listing).WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal(new Uri($"ws://127.0.0.1:{chrome.Asked[0]}/devtools/browser/said"), Assert.Single(chrome.Connected));
    }

    /// <remarks>Another program may take the port between the plugin choosing it and the browser binding it.</remarks>
    [Fact]
    public async Task AnAnswerThatDiffersFromTheLineIsAnotherProgramAndIsRefused()
    {
        FakeChrome chrome = new()
        {
            Announces = port => $"DevTools listening on ws://127.0.0.1:{port}/devtools/browser/said",
        };
        await using OwnChromeTabs tabs = Tabs(chrome);

        InvalidOperationException refused = await Assert.ThrowsAsync<InvalidOperationException>(
            () => Open(tabs, Listing).WaitAsync(TimeSpan.FromSeconds(10)));

        Assert.Contains("Another program answered on port", refused.Message, StringComparison.Ordinal);
        Assert.Empty(chrome.Connected);
    }

    [Fact]
    public async Task ALineThatComesAfterAnotherProgramsAnswerStillRefusesIt()
    {
        FakeStderr errors = new();
        FakeChrome chrome = new() { Errors = errors };
        await using OwnChromeTabs tabs = Tabs(chrome, time: new FakeTimeProvider());

        Task<IBrowserTab> opening = Open(tabs, Listing);
        errors.Write($"DevTools listening on ws://127.0.0.1:{chrome.Asked[0]}/devtools/browser/said");

        InvalidOperationException refused = await Assert.ThrowsAsync<InvalidOperationException>(
            () => opening.WaitAsync(TimeSpan.FromSeconds(10)));

        Assert.Contains("Another program answered on port", refused.Message, StringComparison.Ordinal);
        Assert.Empty(chrome.Connected);
    }

    /// <remarks>Edge 159 writes no such line (measured 27 December 2026), so the answer must still serve.</remarks>
    [Fact]
    public async Task AnAnswerWithNoLineWithinTwoSecondsIsUsed()
    {
        FakeTimeProvider clock = new();
        FakeChrome chrome = new() { Errors = new() };
        await using OwnChromeTabs tabs = Tabs(chrome, time: clock);

        Task<IBrowserTab> opening = Open(tabs, Listing);

        clock.Advance(TimeSpan.FromMilliseconds(1900));
        Assert.Empty(chrome.Connected);

        clock.Advance(TimeSpan.FromMilliseconds(100));
        await opening.WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal(new Uri($"ws://127.0.0.1:{chrome.Asked[0]}/devtools/browser/the-browser"), Assert.Single(chrome.Connected));
    }

    [Theory]
    [InlineData("ws://127.0.0.1:{1}/devtools/browser/x")]
    [InlineData("ws://192.0.2.7:{0}/devtools/browser/x")]
    public async Task ALineWithAnotherPortOrAnotherHostIsRefused(string said)
    {
        FakeChrome chrome = new()
        {
            NeverAnswers = true,
            Announces = port => "DevTools listening on "
                                + string.Format(CultureInfo.InvariantCulture, said, port, port == 65535 ? 1 : port + 1),
        };
        await using OwnChromeTabs tabs = Tabs(chrome, startTimeout: TimeSpan.FromSeconds(2));

        InvalidOperationException refused = await Assert.ThrowsAsync<InvalidOperationException>(
            () => Open(tabs, Listing).WaitAsync(TimeSpan.FromSeconds(10)));

        Assert.Contains("and not at ws://127.0.0.1:", refused.Message, StringComparison.Ordinal);
        Assert.Empty(chrome.Connected);
    }

    /// <remarks>
    /// <c>docs/10-known-failures.md</c> D9: a page in a window has a button on the taskbar, and one click on it
    /// put the browser on the owner's screen.
    /// </remarks>
    [Fact]
    public async Task NoPageThatIsSentAnywhereIsInAWindow()
    {
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Open(tabs, Listing);
        await Open(tabs, Elsewhere);

        // The one that makes the others possible, and one for each host.
        Assert.Equal(3, chrome.Pages.Count);
        Assert.DoesNotContain(true, chrome.Pages.Values);

        List<string> asked = [.. chrome.Commands.Select(Method)];

        Assert.True(asked.IndexOf("Target.disposeBrowserContext") < asked.IndexOf("Page.navigate"));
    }

    /// <remarks>The one page that has a window, for as long as it takes to make the first without.</remarks>
    [Fact]
    public async Task TheFirstPageStandsOffTheScreen()
    {
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Open(tabs, Listing);

        JsonElement first = chrome.Commands.First(one => Method(one) == "Target.createTarget").GetProperty("params");

        Assert.Equal("about:blank", first.GetProperty("url").GetString());
        Assert.Equal(-32000, first.GetProperty("left").GetInt32());
        Assert.Equal(-32000, first.GetProperty("top").GetInt32());
        Assert.True(first.GetProperty("background").GetBoolean());

        // A private window, which is the one kind that never brings the last pages back.
        Assert.Equal("private", first.GetProperty("browserContextId").GetString());
    }

    /// <remarks>After a run closed its pages, and after an idle close, the next page must be possible again.</remarks>
    [Fact]
    public async Task TheNextRunsBrowserHasNoWindowEither()
    {
        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Open(tabs, Listing);
        await tabs.CloseAllAsync(CancellationToken.None);
        await Open(tabs, Listing);

        Assert.Equal(2, chrome.Spawned.Count);
        Assert.Equal(2, chrome.Pages.Count);
        Assert.DoesNotContain(true, chrome.Pages.Values);
    }

    /// <remarks>
    /// <c>docs/10-known-failures.md</c> D10: Brave opens every page of the last time again, so each start added
    /// to them until the browser no longer answered.
    /// </remarks>
    [Fact]
    public async Task ThePagesOfTheLastTimeAreForgottenBeforeAStartAndTheCookiesAreNot()
    {
        string kept = Path.Combine(_folder, "chrome-profile", "Default");
        Directory.CreateDirectory(Path.Combine(kept, "Sessions"));
        Directory.CreateDirectory(Path.Combine(kept, "Network"));
        await File.WriteAllTextAsync(Path.Combine(kept, "Sessions", "Tabs_1"), "pages");
        await File.WriteAllTextAsync(Path.Combine(kept, "Network", "Cookies"), "cookies");

        FakeChrome chrome = new();
        await using OwnChromeTabs tabs = Tabs(chrome);

        await Open(tabs, Listing);

        Assert.False(Directory.Exists(Path.Combine(kept, "Sessions")));
        Assert.True(File.Exists(Path.Combine(kept, "Network", "Cookies")));
    }

    private static int Closes(FakeChrome chrome)
    {
        return chrome.Commands.Count(one => Method(one) == "Browser.close");
    }

    /// <summary>Waits, in real time, for what another thread is finishing.</summary>
    private static async Task Until(Func<bool> done)
    {
        using CancellationTokenSource late = new(TimeSpan.FromSeconds(10));

        while (!done())
        {
            await Task.Delay(TimeSpan.FromMilliseconds(5), late.Token);
        }
    }

    /// <summary>
    /// Ends every process the fake started, before the tabs are disposed: a test that failed part way would
    /// otherwise wait for ever, on its own clock, for an exit that never comes.
    /// </summary>
    private sealed class ExitsAtTheEnd(FakeChrome chrome) : IDisposable
    {
        public void Dispose()
        {
            foreach (FakeHandle handle in chrome.Handles)
            {
                handle.Exit(0);
            }
        }
    }

    /// <summary>A test clock that also keeps each sixty-second tick, so a test can give one late.</summary>
    private sealed class KeptTicks : FakeTimeProvider
    {
        public List<Action> Idle { get; } = [];

        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            if (dueTime == TimeSpan.FromSeconds(60))
            {
                Idle.Add(() => callback(state));
            }

            return base.CreateTimer(callback, state, dueTime, period);
        }
    }

    private static async Task Serve(TcpListener listener, string answer, Action? served, CancellationToken ct)
    {
        try
        {
            while (true)
            {
                using TcpClient client = await listener.AcceptTcpClientAsync(ct);
                NetworkStream stream = client.GetStream();
                _ = await stream.ReadAsync(new byte[4096], ct);
                served?.Invoke();
                await stream.WriteAsync(Encoding.ASCII.GetBytes(answer), ct);
            }
        }
        catch (Exception) when (ct.IsCancellationRequested)
        {
            // The test is over.
        }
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
