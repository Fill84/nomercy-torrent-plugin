using System.Net;
using Microsoft.Extensions.Time.Testing;
using NoMercy.Plugin.TorrentDownloader.Core.Sources;
using NoMercy.Plugin.TorrentDownloader.Hosting;
using NoMercy.Plugin.TorrentDownloader.Tests.TestSupport;
using Xunit;

namespace NoMercy.Plugin.TorrentDownloader.Tests.Hosting;

public class ChallengeAwareFetchTests
{
    private static readonly Uri WithKey = new("https://mine.example/api?t=search&q=Silo&apikey=hunter2&rss_key=abc");

    /// <remarks>
    /// <strong>G1.</strong> Both halves of it. 0.3.4's refusal said "search
    /// returned HTTP 429" and left nobody able to tell which of seventeen
    /// sources meant it; when the address was added, it published the owner's
    /// API key into the log.
    /// </remarks>
    [Fact]
    public async Task ARefusalNamesTheAddressAndBlanksTheSecretsInIt()
    {
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.TooManyRequests);

        FetchResult result = await Fetch(http).GetAsync(WithKey, gated: false, CancellationToken.None);

        FetchFailure failure = Assert.IsType<FetchFailure>(result.Failure);

        Assert.Contains("mine.example", failure.Address, StringComparison.Ordinal);
        Assert.Contains("q=Silo", failure.Address, StringComparison.Ordinal);
        Assert.DoesNotContain("hunter2", failure.Address, StringComparison.Ordinal);
        Assert.DoesNotContain("abc", failure.Address, StringComparison.Ordinal);
        Assert.Contains($"apikey={Addresses.Blanked}", failure.Address, StringComparison.Ordinal);
        Assert.Contains($"rss_key={Addresses.Blanked}", failure.Address, StringComparison.Ordinal);
        Assert.DoesNotContain("hunter2", failure.ToString(), StringComparison.Ordinal);
    }

    /// <remarks>
    /// A gated address goes to the browser without an HTTP attempt. Finding out
    /// by trying costs a guaranteed refusal before every single fetch of that
    /// host, and it teaches the gate to back off from a site that never said
    /// anything of the kind.
    /// </remarks>
    [Fact]
    public async Task AGatedAddressNeverMakesAnHttpAttempt()
    {
        FakeHttp http = new();
        FakePages pages = new("<html>the real page</html>");

        FetchResult result = await Fetch(http, pages: pages)
            .GetAsync(new("https://www.1337x.to/search/Silo/"), gated: true, CancellationToken.None);

        Assert.Empty(http.Attempts);
        Assert.Single(pages.Asked);
        Assert.Equal("<html>the real page</html>", result.Body);
    }

    /// <remarks>
    /// A gated address with no browser says so as the plugin's own gap. The
    /// owner can act on "this needs a browser" and cannot act on "the site
    /// refused us".
    /// </remarks>
    [Fact]
    public async Task AGatedAddressWithNoBrowserSaysThatIsWhatIsMissing()
    {
        FakeHttp http = new();

        FetchResult result = await Fetch(http)
            .GetAsync(new("https://www.1337x.to/search/Silo/"), gated: true, CancellationToken.None);

        Assert.Empty(http.Attempts);
        Assert.Equal(FetchOutcome.NoBrowser, result.Failure?.Outcome);
        Assert.Contains("browser", result.Failure?.Reason ?? string.Empty, StringComparison.OrdinalIgnoreCase);
    }

    /// <remarks>
    /// GitHub issue 6. Where the browser is off, a source behind a challenge is skipped at once and the reason
    /// is the plugin's own gap in the owner's words — no solve, no page read, no attempt at a browser that
    /// cannot start — while a source that is not behind one is read as it always was.
    /// </remarks>
    [Fact]
    public async Task WhereTheBrowserIsOffASourceBehindAChallengeIsSkippedAndTheOthersStillAnswer()
    {
        const string Why = "Xvfb is not installed, so sources behind a challenge are off.";
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.OK, "the open body");
        FakeSolver solver = new(new("cookie", "a user agent"));
        FakePages pages = new("<html>never asked</html>");
        ChallengeAwareFetch fetch = Fetch(http, solver, pages, browserOff: Why);

        FetchResult skipped = await fetch.GetAsync(new("https://www.1337x.to/search/Silo/"), gated: true, CancellationToken.None);
        FetchResult answered = await fetch.GetAsync(new("https://mine.example/api?q=Silo"), gated: false, CancellationToken.None);

        Assert.Equal(FetchOutcome.NoBrowser, skipped.Failure?.Outcome);
        Assert.Contains(Why, skipped.Failure?.Reason ?? string.Empty, StringComparison.Ordinal);
        Assert.Equal(0, solver.Solves);
        Assert.Empty(pages.Asked);
        Assert.Equal("the open body", answered.Body);
        Assert.Single(http.Attempts);
    }

    /// <remarks>
    /// A clearance already in hand needs no browser, so a gated host that cleared before is still read.
    /// Skipping it would turn a source that works into one that is off.
    /// </remarks>
    [Fact]
    public async Task WhereTheBrowserIsOffAGatedHostWithAClearanceIsStillRead()
    {
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.OK, "the real body");
        ClearanceStore clearances = new();
        clearances.Keep("www.1337x.to", new("cookie", "a user agent"));

        FetchResult result = await Fetch(http, clearances: clearances, browserOff: "Xvfb is not installed, so sources behind a challenge are off.")
            .GetAsync(new("https://www.1337x.to/search/Silo/"), gated: true, CancellationToken.None);

        Assert.Equal("the real body", result.Body);
    }

    /// <remarks>
    /// A challenge on an address nobody marked is met once and the fetch tried
    /// again. Gating is per address, so a source not marked still reaches the
    /// solver when one of its addresses needs it.
    /// </remarks>
    [Fact]
    public async Task AChallengeIsSolvedOnceAndTheFetchRetried()
    {
        FakeHttp http = new FakeHttp()
            .Answers(HttpStatusCode.Forbidden, "<html>Just a moment...</html>")
            .Answers(HttpStatusCode.OK, "the real body");
        FakeSolver solver = new(new("cookie", "a user agent"));
        ClearanceStore clearances = new();

        FetchResult result = await Fetch(http, solver, clearances: clearances)
            .GetAsync(new("https://predb.me/?search=Silo&rss=1"), gated: false, CancellationToken.None);

        Assert.Equal("the real body", result.Body);
        Assert.Equal(1, solver.Solves);
        Assert.Equal(2, http.Attempts.Count);

        // The clearance it earned is kept and sent with the retry.
        Assert.Equal("cookie", clearances.For("predb.me")?.Cookie);
        Assert.Contains(
            http.Attempts[1].Headers.GetValues("Cookie"),
            value => value.Contains("cf_clearance=cookie", StringComparison.Ordinal));
    }

    /// <remarks>
    /// <c>docs/specs/run.md</c> § When a site or a source fails, the owner's rule of 15 September 2026: a
    /// question to a site that stays behind a challenge is asked at most twice, each time after the challenge
    /// is solved again. Here the challenge is still there after the first solve, is solved again, and the
    /// second try is answered.
    /// </remarks>
    [Fact]
    public async Task AChallengeStillThereAfterASolveIsSolvedAgainOnce()
    {
        FakeHttp http = new FakeHttp()
            .Answers(HttpStatusCode.Forbidden, "<html>Just a moment...</html>")
            .Answers(HttpStatusCode.Forbidden, "<html>Just a moment...</html>")
            .Answers(HttpStatusCode.OK, "the real body");
        FakeSolver solver = new(new("cookie", "a user agent"));

        FetchResult result = await Fetch(http, solver)
            .GetAsync(new("https://predb.me/?search=Silo&rss=1"), gated: false, CancellationToken.None);

        Assert.Equal("the real body", result.Body);
        Assert.Equal(2, solver.Solves);
        Assert.Equal(3, http.Attempts.Count);
    }

    /// <remarks>
    /// Two tries after a solve and no third: a challenge still there after the second solve is a site this
    /// plugin cannot read this run, and it says so in a sentence that is not "the site refused us".
    /// </remarks>
    [Fact]
    public async Task AChallengeStillThereAfterTwoSolvesGivesUpAndSaysWhy()
    {
        FakeHttp http = new FakeHttp()
            .Answers(HttpStatusCode.Forbidden, "<html>Just a moment...</html>")
            .Answers(HttpStatusCode.Forbidden, "<html>Just a moment...</html>")
            .Answers(HttpStatusCode.Forbidden, "<html>Just a moment...</html>");
        FakeSolver solver = new(new("cookie", "a user agent"));
        ClearanceStore clearances = new();

        FetchResult result = await Fetch(http, solver, clearances: clearances)
            .GetAsync(new("https://predb.me/?search=Silo"), gated: false, CancellationToken.None);

        Assert.Equal(FetchOutcome.Challenged, result.Failure?.Outcome);
        Assert.Contains("solved twice", result.Failure?.Reason ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(2, solver.Solves);
        Assert.Equal(3, http.Attempts.Count);
        Assert.Null(clearances.For("predb.me"));
    }

    /// <remarks>
    /// And a gated host the same: solved and read, and when the challenge is still there it is solved a second
    /// time and read again — never a third.
    /// </remarks>
    [Fact]
    public async Task AGatedHostStillBehindAChallengeIsSolvedAgainOnce()
    {
        FakeHttp http = new FakeHttp()
            .Answers(HttpStatusCode.Forbidden, "<html>Just a moment...</html>")
            .Answers(HttpStatusCode.OK, "<html>the real page</html>");
        FakeSolver solver = new(new("cookie", "a user agent"));
        FakePages pages = new("<html>through the browser</html>");

        FetchResult result = await Fetch(http, solver, pages)
            .GetAsync(new("https://www.1337x.to/search/Silo/"), gated: true, CancellationToken.None);

        Assert.Equal("<html>the real page</html>", result.Body);
        Assert.Equal(2, solver.Solves);
        Assert.Empty(pages.Asked);
    }

    /// <remarks>
    /// Seen on the owner's server on 27 December 2026: SceneSource's JSON address answered the plugin's plain
    /// request with a challenge and answered the browser with the page and no challenge at all, so the solve
    /// left no cookie. That was reported as "did not clear". A page a browser can read is read there, as a
    /// marked address's already is.
    /// </remarks>
    [Fact]
    public async Task AnUnmarkedAddressTheBrowserReadsWithoutACookieIsReadThroughTheBrowser()
    {
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.Forbidden, "<html>Just a moment...</html>");
        FakeSolver solver = new(clearance: null);
        FakePages pages = new("[{\"title\":{\"rendered\":\"Silo S02E01 1080p WEB H264-FLUX\"}}]");

        Uri address = new("https://predb.me/wp-json/wp/v2/posts?per_page=40");

        FetchResult result = await Fetch(http, solver, pages).GetAsync(address, gated: false, CancellationToken.None);

        Assert.Null(result.Failure);
        Assert.Contains("Silo S02E01 1080p WEB H264-FLUX", result.Body!, StringComparison.Ordinal);
        Assert.Equal(1, solver.Solves);
        Assert.Equal(address, Assert.Single(pages.Asked));
    }

    /// <remarks>
    /// And where the browser cannot read it either, that is the sentence: the browser could not get past it.
    /// </remarks>
    [Fact]
    public async Task AnUnmarkedAddressTheBrowserCannotReadEitherSaysTheBrowserCouldNotGetPastIt()
    {
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.Forbidden, "<html>Just a moment...</html>");

        FetchResult result = await Fetch(http, new FakeSolver(clearance: null), new FakePages(null))
            .GetAsync(new("https://predb.me/?search=Silo&rss=1"), gated: false, CancellationToken.None);

        Assert.Equal(FetchOutcome.Challenged, result.Failure!.Outcome);
        Assert.Contains("the browser could not get past it", result.Failure.Reason, StringComparison.Ordinal);
    }

    /// <remarks>
    /// <c>run.md</c>: a question to a site that does not answer is asked a second time — and only a second.
    /// </remarks>
    [Fact]
    public async Task ASiteThatDoesNotAnswerIsAskedASecondTime()
    {
        FakeHttp answersLate = new FakeHttp()
            .Throws(new HttpRequestException("no answer"))
            .Answers(HttpStatusCode.OK, "the real body");

        FetchResult second = await Fetch(answersLate).GetAsync(new("https://mine.example/x"), gated: false, CancellationToken.None);

        Assert.Equal("the real body", second.Body);
        Assert.Equal(2, answersLate.Attempts.Count);

        FakeHttp neverAnswers = new FakeHttp()
            .Throws(new HttpRequestException("no answer"))
            .Throws(new HttpRequestException("no answer"));

        FetchResult gone = await Fetch(neverAnswers).GetAsync(new("https://mine.example/x"), gated: false, CancellationToken.None);

        Assert.Equal(FetchOutcome.Unreachable, gone.Failure?.Outcome);
        Assert.Equal(2, neverAnswers.Attempts.Count);
    }

    /// <remarks>
    /// Clearance is spent on refusal rather than trusted until it expires. It
    /// is invalidated for reasons no client can see coming, so the refusal is
    /// the only honest signal that it has gone — and holding one that has
    /// stopped working turns every later request into a 403 that looks like the
    /// site.
    /// </remarks>
    [Fact]
    public async Task ClearanceIsSpentOnRefusalRatherThanTrustedUntilItExpires()
    {
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.Forbidden, "plainly refused");
        ClearanceStore clearances = new();
        clearances.Keep("mine.example", new("cookie", "a user agent"));

        FetchResult result = await Fetch(http, clearances: clearances)
            .GetAsync(new("https://mine.example/x"), gated: false, CancellationToken.None);

        Assert.Equal(FetchOutcome.Refused, result.Failure?.Outcome);
        Assert.Null(clearances.For("mine.example"));
    }

    /// <remarks>
    /// A host the server has not granted is not asked at all, and the gate is
    /// told it was our own doing — that is B3, and it is why a source does not
    /// stay parked after the owner says yes.
    /// </remarks>
    [Fact]
    public async Task AHostWithNoGrantIsNeverAskedAndEarnsNoBackoff()
    {
        FakeHttp http = new();
        FakeGrants grants = new();
        HostGate gate = new(new FakeTimeProvider());
        gate.Configure("mine.example", TimeSpan.FromSeconds(15));

        ChallengeAwareFetch fetch = new(http.Client(), gate, grants, new ClearanceStore());

        FetchResult result = await fetch.GetAsync(new("https://mine.example/x"), gated: false, CancellationToken.None);

        Assert.Empty(http.Attempts);
        Assert.Equal(FetchOutcome.NotPermitted, result.Failure?.Outcome);
        Assert.Equal(TimeSpan.FromSeconds(15), gate.IntervalFor("mine.example"));
    }

    /// <remarks>
    /// A host that says it has had enough is asked less often; one that answers
    /// is asked at its own rate again.
    /// </remarks>
    [Fact]
    public async Task ARateLimitWidensTheGateAndASuccessNarrowsIt()
    {
        // A millisecond, not ten seconds: the numbers only have to move, and
        // the second fetch really does wait for the widened gap.
        HostGate gate = new(TimeProvider.System);
        gate.Configure("mine.example", TimeSpan.FromMilliseconds(1));

        FakeHttp http = new FakeHttp()
            .Answers(HttpStatusCode.TooManyRequests)
            .Answers(HttpStatusCode.OK, "a body");

        ChallengeAwareFetch fetch = Fetch(http, gate: gate);
        Uri address = new("https://mine.example/x");

        await fetch.GetAsync(address, gated: false, CancellationToken.None);
        Assert.Equal(TimeSpan.FromMilliseconds(2), gate.IntervalFor("mine.example"));

        await fetch.GetAsync(address, gated: false, CancellationToken.None);
        Assert.Equal(TimeSpan.FromMilliseconds(1), gate.IntervalFor("mine.example"));
    }

    /// <remarks>
    /// A host that does not answer at all is unreachable, not refusing, and the
    /// message says which.
    /// </remarks>
    [Fact]
    public async Task AHostThatDoesNotAnswerIsUnreachable()
    {
        FakeHttp http = new FakeHttp()
            .Throws(new HttpRequestException("no such host"))
            .Throws(new HttpRequestException("no such host"));

        FetchResult result = await Fetch(http).GetAsync(WithKey, gated: false, CancellationToken.None);

        Assert.Equal(FetchOutcome.Unreachable, result.Failure?.Outcome);
        Assert.DoesNotContain("hunter2", result.Failure?.Address ?? string.Empty, StringComparison.Ordinal);
    }

    /// <remarks>
    /// The health tool reports the page a source returned so a broken reader
    /// can be repaired from it — and it is the caller's job to clear it between
    /// sources. 0.3.4's health check attributed one source's page to another
    /// because whoever held it never let go.
    /// </remarks>
    [Fact]
    public async Task TheLastBodyIsKeptForTheHealthToolAndCanBeCleared()
    {
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.OK, "what the site said");
        ChallengeAwareFetch fetch = Fetch(http);

        await fetch.GetAsync(new("https://mine.example/x"), gated: false, CancellationToken.None);

        Assert.Equal("what the site said", fetch.LastBody);

        fetch.LastBody = null;

        Assert.Null(fetch.LastBody);
    }

    /// <summary>The hosts these tests use, all granted.</summary>
    private static readonly string[] Hosts = ["mine.example", "predb.me", "www.1337x.to", "extranet.torrentbay.st", "torrentgalaxy.one"];

    /// <remarks>
    /// <para>
    /// <strong>A gated host whose challenge has already been solved is read
    /// over plain HTTP, and the browser stays shut.</strong> The owner's
    /// decision of 11 September 2026: Chrome is for solving a challenge and
    /// nothing else. Once the clearance cookie is in hand it travels on an
    /// ordinary request, which is what the unmarked path has always done.
    /// </para>
    /// <para>
    /// It used to go straight to the browser on anything the catalogue marked
    /// gated, and never stored a clearance for those hosts at all — so every
    /// page of every gated site, every cycle, needed Chrome.
    /// </para>
    /// </remarks>
    [Fact]
    public async Task AGatedHostWithAClearanceIsReadOverHttpAndNeverInTheBrowser()
    {
        FakeHttp http = new();
        http.Answers(System.Net.HttpStatusCode.OK, "<html>the real page</html>");

        FakePages pages = new("<html>through the browser</html>");
        ClearanceStore clearances = new();
        clearances.Keep("www.1337x.to", new("cookie", "a user agent"));

        FetchResult result = await Fetch(http, pages: pages, clearances: clearances)
            .GetAsync(new("https://www.1337x.to/search/Silo/"), gated: true, CancellationToken.None);

        Assert.Empty(pages.Asked);
        Assert.Single(http.Attempts);
        Assert.Equal("<html>the real page</html>", result.Body);
    }

    /// <remarks>
    /// And a gated host with no clearance yet is solved once — in the browser,
    /// which is what a browser is for — and then read over plain HTTP with what
    /// the solve earned.
    /// </remarks>
    [Fact]
    public async Task AGatedHostIsSolvedOnceAndThenReadOverHttp()
    {
        FakeHttp http = new();
        http.Answers(System.Net.HttpStatusCode.OK, "<html>the real page</html>");

        FakeSolver solver = new(new("cookie", "a user agent"));
        FakePages pages = new("<html>through the browser</html>");
        ClearanceStore clearances = new();

        FetchResult result = await Fetch(http, solver: solver, pages: pages, clearances: clearances)
            .GetAsync(new("https://www.1337x.to/search/Silo/"), gated: true, CancellationToken.None);

        Assert.Equal(1, solver.Solves);
        Assert.Empty(pages.Asked);
        Assert.Equal("<html>the real page</html>", result.Body);
        Assert.NotNull(clearances.For("www.1337x.to"));
    }

    /// <remarks>
    /// <para>
    /// <strong>TorrentBay names its torrent over plain HTTP, in the session its page was read in.</strong>
    /// Measured on 15 September 2026: the signed request sent from a fresh browser tab, which is what the
    /// plugin did since 30 August, failed with <c>Failed to fetch</c> — the tab was on no page of the site,
    /// so it was another origin with none of its cookies. The same request sent over HTTP with the
    /// clearance and session the listing was read with answered the magnet.
    /// </para>
    /// <para>
    /// So it goes out like a page does: through the host's gate, with the clearance cookie and the user
    /// agent it was issued to, as the form the page's own script sends.
    /// </para>
    /// </remarks>
    [Fact]
    public async Task ASignedRequestIsPostedOverHttpWithTheClearanceThePageWasReadWith()
    {
        FakeHttp http = new();
        http.Answers(System.Net.HttpStatusCode.OK, "{\"success\":true,\"url\":\"magnet:?xt=urn:btih:0123456789ABCDEF0123456789ABCDEF01234567\"}");

        ClearanceStore clearances = new();
        clearances.Keep("extranet.torrentbay.st", new("the clearance", "the agent it was issued to"));

        string? answered = await Fetch(http, clearances: clearances).PostAsync(
            new("https://extranet.torrentbay.st/ajax/getSearchMagnet.php"),
            "torrent_id=15272923&hash=&name=&timestamp=1&hmac=ab&sessid=cd",
            CancellationToken.None);

        Assert.Contains("0123456789ABCDEF0123456789ABCDEF01234567", answered!, StringComparison.Ordinal);

        HttpRequestMessage sent = Assert.Single(http.Attempts);

        Assert.Equal(HttpMethod.Post, sent.Method);
        Assert.Equal("https://extranet.torrentbay.st/ajax/getSearchMagnet.php", sent.RequestUri!.ToString());
        Assert.Equal("application/x-www-form-urlencoded", sent.Content!.Headers.ContentType!.MediaType);
        Assert.Equal("torrent_id=15272923&hash=&name=&timestamp=1&hmac=ab&sessid=cd", Assert.Single(http.Bodies));
        Assert.Contains("cf_clearance=the clearance", sent.Headers.GetValues("Cookie"));
        Assert.Contains("the agent it was issued to", string.Join(" ", sent.Headers.GetValues("User-Agent")), StringComparison.Ordinal);
    }

    /// <remarks>
    /// A post the site refuses, or a host that is not granted, answers nothing: the caller says the site would
    /// not name the torrent, and the row takes no part.
    /// </remarks>
    [Fact]
    public async Task APostTheSiteRefusesOrAHostNotGrantedAnswersNothing()
    {
        FakeHttp http = new();
        http.Answers(System.Net.HttpStatusCode.Forbidden, "no");

        Assert.Null(await Fetch(http).PostAsync(new("https://extranet.torrentbay.st/ajax/getSearchMagnet.php"), "a=1", CancellationToken.None));
        Assert.Null(await Fetch(new FakeHttp()).PostAsync(new("https://not.granted.test/ajax/getSearchMagnet.php"), "a=1", CancellationToken.None));
    }

    /// <remarks>
    /// TorrentGalaxy answers a search without <c>tgok=1</c> with a page that sets it and reloads, measured
    /// 27 December 2026. Every plain request to its host carries it, the posted form too.
    /// </remarks>
    [Fact]
    public async Task TheCataloguesCookieGoesWithEveryRequestToItsHost()
    {
        FakeHttp http = new();
        http.Answers(HttpStatusCode.OK, "the listing").Answers(HttpStatusCode.OK, "the answer");
        ChallengeAwareFetch fetch = Fetch(http, clearances: new ClearanceStore(CookieSources));

        await fetch.GetAsync(new("https://torrentgalaxy.one/get-posts/keywords:Silo/"), gated: false, CancellationToken.None);
        await fetch.PostAsync(new("https://torrentgalaxy.one/ajax"), "a=1", CancellationToken.None);

        Assert.All(http.Attempts, sent => Assert.Equal("tgok=1", Assert.Single(sent.Headers.GetValues("Cookie"))));
        Assert.Equal(2, http.Attempts.Count);
    }

    /// <remarks>One header with both: a second <c>Cookie</c> header is one a server may not read.</remarks>
    [Fact]
    public async Task TheCataloguesCookieAndAClearanceTravelInOneHeader()
    {
        FakeHttp http = new();
        http.Answers(HttpStatusCode.OK, "the listing").Answers(HttpStatusCode.OK, "the answer");
        ClearanceStore clearances = new(CookieSources);
        clearances.Keep("torrentgalaxy.one", new("cookie", "a user agent"));
        ChallengeAwareFetch fetch = Fetch(http, clearances: clearances);

        await fetch.GetAsync(new("https://torrentgalaxy.one/get-posts/keywords:Silo/"), gated: false, CancellationToken.None);
        await fetch.PostAsync(new("https://torrentgalaxy.one/ajax"), "a=1", CancellationToken.None);

        Assert.All(
            http.Attempts,
            sent => Assert.Equal("tgok=1; cf_clearance=cookie", Assert.Single(sent.Headers.GetValues("Cookie"))));
        Assert.Equal(2, http.Attempts.Count);
    }

    [Fact]
    public async Task AHostWithNoCatalogueCookieIsSentNone()
    {
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.OK, "a body");

        await Fetch(http, clearances: new ClearanceStore(CookieSources))
            .GetAsync(new("https://mine.example/x"), gated: false, CancellationToken.None);

        Assert.False(Assert.Single(http.Attempts).Headers.Contains("Cookie"));
    }

    /// <remarks>
    /// <strong>C9.</strong> The agent was a constant, Chrome 131, for two years. Measured 27 December 2026 with
    /// this very client: SceneSource's JSON address and PreDB's feed answer Chrome 147 and older with a
    /// challenge and Chrome 153 and newer plainly. So a request with no clearance names the Chrome of its day.
    /// </remarks>
    [Fact]
    public async Task ARequestWithNoClearanceCallsItselfAChromeOfItsDay()
    {
        FakeHttp http = new();
        http.Answers(HttpStatusCode.OK, "<rss></rss>");

        FakeTimeProvider clock = new(new DateTimeOffset(2026, 12, 27, 12, 0, 0, TimeSpan.Zero));

        await Fetch(http, time: clock).GetAsync(new("https://predb.me/?rss=1"), gated: false, CancellationToken.None);

        // The header is handed back a word at a time.
        string agent = string.Join(" ", Assert.Single(http.Attempts).Headers.GetValues("User-Agent"));

        Assert.Equal(BrowserAgent.For(clock.GetUtcNow()), agent);
        Assert.Contains("Chrome/158.", agent, StringComparison.Ordinal);
    }

    /// <remarks>
    /// The agent a clearance was issued to still goes with it, alone: a second agent beside it is a request the
    /// site has never seen.
    /// </remarks>
    [Fact]
    public async Task ARequestWithAClearanceCallsItselfOnlyWhatTheClearanceWasIssuedTo()
    {
        FakeHttp http = new();
        http.Answers(HttpStatusCode.OK, "<html></html>");

        ClearanceStore clearances = new();
        clearances.Keep("www.1337x.to", new("the clearance", "the agent it was issued to"));

        await Fetch(http, clearances: clearances, time: new FakeTimeProvider(new DateTimeOffset(2026, 12, 27, 12, 0, 0, TimeSpan.Zero)))
            .GetAsync(new("https://www.1337x.to/sort-category-search/Silo/TV/time/desc/1/"), gated: true, CancellationToken.None);

        Assert.Equal("the agent it was issued to", string.Join(" ", Assert.Single(http.Attempts).Headers.GetValues("User-Agent")));
    }

    /// <remarks>
    /// The <c>Cookie</c> header is set by hand, per host. A client that follows a redirect by itself takes it
    /// along, so a source answering 302 to another host handed that host this one's cookie and clearance.
    /// </remarks>
    [Fact]
    public async Task ARedirectToAnotherHostIsDressedForThatHostAndNotForTheOneItCameFrom()
    {
        FakeHttp http = new FakeHttp()
            .Answers(HttpStatusCode.Found, "", ("Location", "https://predb.me/listing"))
            .Answers(HttpStatusCode.OK, "the listing");
        ClearanceStore clearances = new(TwoCookies);
        clearances.Keep("mine.example", new("the-clearance", "the agent it was issued to"));
        FakeTimeProvider clock = new(new DateTimeOffset(2026, 12, 28, 12, 0, 0, TimeSpan.Zero));

        FetchResult result = await Fetch(http, clearances: clearances, time: clock)
            .GetAsync(new("https://mine.example/search"), gated: false, CancellationToken.None);

        Assert.Equal("the listing", result.Body);
        Assert.Equal(2, http.Attempts.Count);
        Assert.Equal("https://predb.me/listing", http.Attempts[1].RequestUri!.ToString());
        Assert.Equal("first=1; cf_clearance=the-clearance", Assert.Single(http.Attempts[0].Headers.GetValues("Cookie")));
        Assert.Equal("second=2", Assert.Single(http.Attempts[1].Headers.GetValues("Cookie")));
        Assert.Equal(BrowserAgent.For(clock.GetUtcNow()), string.Join(" ", http.Attempts[1].Headers.GetValues("User-Agent")));
    }

    /// <remarks>
    /// The first request to a host is refused where the owner has not permitted it. A redirect was a way
    /// round that: the second host was asked without the question ever being put.
    /// </remarks>
    [Fact]
    public async Task ARedirectToAHostThatIsNotPermittedIsNotFollowedAndNamesBothHosts()
    {
        FakeHttp http = new FakeHttp()
            .Answers(HttpStatusCode.Found, "", ("Location", "https://elsewhere.example/listing?apikey=hunter2"));

        FetchResult result = await Fetch(http)
            .GetAsync(new("https://mine.example/search"), gated: false, CancellationToken.None);

        Assert.Equal(FetchOutcome.NotPermitted, result.Failure?.Outcome);
        Assert.Contains("mine.example", result.Failure!.Reason, StringComparison.Ordinal);
        Assert.Contains("elsewhere.example", result.Failure.Reason, StringComparison.Ordinal);
        Assert.DoesNotContain("hunter2", result.Failure.ToString(), StringComparison.Ordinal);
        Assert.Single(http.Attempts);
    }

    [Fact]
    public async Task ARedirectOnTheSameHostIsFollowedAndStillCarriesThatHostsCookie()
    {
        FakeHttp http = new FakeHttp()
            .Answers(HttpStatusCode.MovedPermanently, "", ("Location", "https://mine.example/moved"))
            .Answers(HttpStatusCode.OK, "the listing");

        FetchResult result = await Fetch(http, clearances: new ClearanceStore(TwoCookies))
            .GetAsync(new("https://mine.example/search"), gated: false, CancellationToken.None);

        Assert.Equal("the listing", result.Body);
        Assert.Equal("first=1", Assert.Single(http.Attempts[1].Headers.GetValues("Cookie")));
    }

    [Theory]
    [InlineData(HttpStatusCode.MovedPermanently)]
    [InlineData(HttpStatusCode.Found)]
    [InlineData(HttpStatusCode.SeeOther)]
    [InlineData(HttpStatusCode.TemporaryRedirect)]
    [InlineData(HttpStatusCode.PermanentRedirect)]
    public async Task ARelativeLocationIsReadAgainstTheAddressItCameFrom(HttpStatusCode status)
    {
        FakeHttp http = new FakeHttp()
            .Answers(status, "", ("Location", "../other/page?q=Silo"))
            .Answers(HttpStatusCode.OK, "the final body");

        FetchResult result = await Fetch(http)
            .GetAsync(new("https://mine.example/search/deep/listing"), gated: false, CancellationToken.None);

        Assert.Equal("https://mine.example/search/other/page?q=Silo", http.Attempts[1].RequestUri!.ToString());
        Assert.Equal("the final body", result.Body);
    }

    [Fact]
    public async Task FiveRedirectsInARowAreFollowed()
    {
        FakeHttp http = Redirecting(5).Answers(HttpStatusCode.OK, "the final body");

        FetchResult result = await Fetch(http)
            .GetAsync(new("https://mine.example/0"), gated: false, CancellationToken.None);

        Assert.Equal("the final body", result.Body);
        Assert.Equal(6, http.Attempts.Count);
    }

    /// <remarks>The request itself and five followed: the sixth redirect is answered and not followed.</remarks>
    [Fact]
    public async Task SixRedirectsInARowFailAfterSixRequests()
    {
        FakeHttp http = Redirecting(6);

        FetchResult result = await Fetch(http)
            .GetAsync(new("https://mine.example/0"), gated: false, CancellationToken.None);

        Assert.Equal(FetchOutcome.Refused, result.Failure?.Outcome);
        Assert.Contains("more than 5 times", result.Failure!.Reason, StringComparison.Ordinal);
        Assert.Equal(6, http.Attempts.Count);
    }

    /// <remarks>
    /// A hop is a request to that host, so what the host says about being asked too often widens its own
    /// gap and leaves the first host's alone.
    /// </remarks>
    [Fact]
    public async Task AHopGoesThroughTheGateOfTheHostItGoesTo()
    {
        HostGate gate = new(TimeProvider.System);
        gate.Configure("mine.example", TimeSpan.FromMilliseconds(1));
        gate.Configure("predb.me", TimeSpan.FromMilliseconds(1));

        FakeHttp http = new FakeHttp()
            .Answers(HttpStatusCode.Found, "", ("Location", "https://predb.me/listing"))
            .Answers(HttpStatusCode.TooManyRequests);

        FetchResult result = await Fetch(http, gate: gate)
            .GetAsync(new("https://mine.example/search"), gated: false, CancellationToken.None);

        Assert.Equal(FetchOutcome.RateLimited, result.Failure?.Outcome);
        Assert.Equal(TimeSpan.FromMilliseconds(2), gate.IntervalFor("predb.me"));
        Assert.Equal(TimeSpan.FromMilliseconds(1), gate.IntervalFor("mine.example"));
    }

    /// <remarks>
    /// The challenge is the last host's, so that is the address the browser is given and the host the
    /// clearance is kept for. Solved for the first one, the cookie would go to a host it was not issued by.
    /// </remarks>
    [Fact]
    public async Task AChallengeAfterARedirectIsSolvedForTheHostThatPutItUp()
    {
        FakeHttp http = new FakeHttp()
            .Answers(HttpStatusCode.Found, "", ("Location", "https://predb.me/listing"))
            .Answers(HttpStatusCode.Forbidden, "<html>Just a moment...</html>")
            .Answers(HttpStatusCode.Found, "", ("Location", "https://predb.me/listing"))
            .Answers(HttpStatusCode.OK, "the listing");
        FakeSolver solver = new(new("cookie", "a user agent"));
        ClearanceStore clearances = new();

        FetchResult result = await Fetch(http, solver, clearances: clearances)
            .GetAsync(new("https://mine.example/search"), gated: false, CancellationToken.None);

        Assert.Equal("the listing", result.Body);
        Assert.Equal("cookie", clearances.For("predb.me")?.Cookie);
        Assert.Null(clearances.For("mine.example"));
    }

    /// <remarks>
    /// The cookie header and whatever the address carries would go over the wire in the clear. The client
    /// never followed such a redirect by itself, and the fetch does not start to.
    /// </remarks>
    [Fact]
    public async Task ARedirectFromHttpsToPlainHttpIsNotFollowed()
    {
        FakeHttp http = new FakeHttp()
            .Answers(HttpStatusCode.Found, "", ("Location", "http://mine.example/listing"));

        FetchResult result = await Fetch(http)
            .GetAsync(new("https://mine.example/search"), gated: false, CancellationToken.None);

        Assert.Equal(FetchOutcome.Refused, result.Failure?.Outcome);
        Assert.Single(http.Attempts);
    }

    /// <remarks>
    /// A signed form belongs to the page and the session it was signed for. Sent on to another address it is
    /// another request, so it is not sent on.
    /// </remarks>
    [Fact]
    public async Task APostAnsweredWithARedirectAnswersNothingAndIsSentOnce()
    {
        FakeHttp http = new FakeHttp()
            .Answers(HttpStatusCode.Found, "", ("Location", "https://predb.me/listing"));

        string? answered = await Fetch(http)
            .PostAsync(new("https://extranet.torrentbay.st/ajax/getSearchMagnet.php"), "a=1", CancellationToken.None);

        Assert.Null(answered);
        Assert.Single(http.Attempts);
    }

    /// <remarks>
    /// The browser keeps a profile, and a profile keeps its history: an owner's indexer address with its key
    /// in it must not be written there.
    /// </remarks>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AnAddressThatCarriesAKeyIsNeverOpenedInABrowser(bool gated)
    {
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.Forbidden, "<html>Just a moment...</html>");
        FakeSolver solver = new(clearance: null);
        FakePages pages = new("<rss></rss>");

        FetchResult result = await Fetch(http, solver, pages)
            .GetAsync(new("https://mine.example/api?q=Silo&apikey=hunter2"), gated, CancellationToken.None);

        Assert.Equal(0, solver.Solves);
        Assert.Empty(pages.Asked);
        Assert.Equal(FetchOutcome.Challenged, result.Failure?.Outcome);
        Assert.Equal(
            "mine.example answered with a challenge, and its address carries a key, so it is not opened in a browser.",
            result.Failure!.Reason);
        Assert.DoesNotContain("hunter2", result.Failure.ToString(), StringComparison.Ordinal);

        // The same address with no key in it is solved and read as before.
        FakeHttp plain = new FakeHttp().Answers(HttpStatusCode.Forbidden, "<html>Just a moment...</html>");

        FetchResult read = await Fetch(plain, solver, pages)
            .GetAsync(new("https://mine.example/api?q=Silo"), gated, CancellationToken.None);

        Assert.Equal(1, solver.Solves);
        Assert.Single(pages.Asked);
        Assert.Equal("<rss></rss>", read.Body);
    }

    /// <remarks>A password in front of the host is as much a key as one in the query.</remarks>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AnAddressWithAPasswordInItIsNeverOpenedInABrowser(bool gated)
    {
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.Forbidden, "<html>Just a moment...</html>");
        FakeSolver solver = new(clearance: null);
        FakePages pages = new("<rss></rss>");

        FetchResult result = await Fetch(http, solver, pages)
            .GetAsync(new("https://someone:hunter2@mine.example/api?q=Silo"), gated, CancellationToken.None);

        Assert.Equal(0, solver.Solves);
        Assert.Empty(pages.Asked);
        Assert.Equal(FetchOutcome.Challenged, result.Failure?.Outcome);
        Assert.DoesNotContain("someone", result.Failure!.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain("hunter2", result.Failure.ToString(), StringComparison.Ordinal);
    }

    /// <summary>So many redirects in a row, each to the next page of the same host.</summary>
    private static FakeHttp Redirecting(int times)
    {
        FakeHttp http = new();

        for (int at = 1; at <= times; at++)
        {
            http.Answers(HttpStatusCode.Found, "", ("Location", $"/{at}"));
        }

        return http;
    }

    private static readonly SourceDefinition[] TwoCookies =
    [
        new("First", "site", "https://mine.example/{query}") { Cookie = "first=1" },
        new("Second", "site", "https://predb.me/{query}") { Cookie = "second=2" },
    ];

    private static readonly SourceDefinition[] CookieSources =
    [
        new("TorrentGalaxy", "site", "https://torrentgalaxy.one/get-posts/keywords:{query}/") { Cookie = "tgok=1" },
    ];

    private static ChallengeAwareFetch Fetch(
        FakeHttp http,
        IChallengeSolver? solver = null,
        IPageSource? pages = null,
        ClearanceStore? clearances = null,
        HostGate? gate = null,
        string? browserOff = null,
        TimeProvider? time = null)
    {
        FakeGrants grants = new();

        foreach (string host in Hosts)
        {
            grants.Grant(host);
        }

        return new(
            http.Client(),
            gate ?? Ungated(),
            grants,
            clearances ?? new ClearanceStore(),
            solver,
            pages,
            browserOff,
            time);
    }

    /// <summary>
    /// A gate that never makes anything wait.
    /// </summary>
    /// <remarks>
    /// The real clock with a nought interval, deliberately. A fake clock would
    /// be better in every way except the one that matters here: several of
    /// these tests fetch the same host twice, and a fake clock nothing advances
    /// leaves the second request waiting for ever — the suite hangs instead of
    /// failing. What the gate does with intervals is HostGateTests' business,
    /// not this file's.
    /// </remarks>
    private static HostGate Ungated()
    {
        HostGate gate = new(TimeProvider.System);

        foreach (string host in Hosts)
        {
            gate.Configure(host, TimeSpan.Zero);
        }

        return gate;
    }
}
