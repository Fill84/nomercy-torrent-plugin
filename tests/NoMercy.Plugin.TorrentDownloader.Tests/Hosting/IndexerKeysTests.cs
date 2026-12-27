using System.Net;
using NoMercy.Plugin.TorrentDownloader.Configuration;
using NoMercy.Plugin.TorrentDownloader.Core.Activity;
using NoMercy.Plugin.TorrentDownloader.Core.Pipeline;
using NoMercy.Plugin.TorrentDownloader.Core.Sources;
using NoMercy.Plugin.TorrentDownloader.Hosting;
using NoMercy.Plugin.TorrentDownloader.Tests.TestSupport;
using Xunit;

namespace NoMercy.Plugin.TorrentDownloader.Tests.Hosting;

/// <summary>
/// An own indexer's API key reaches the request, and nothing but the request.
/// </summary>
/// <remarks>
/// Found on 27 December 2026 by reading for it: <c>{apikey}</c> was documented, the key was stored and the
/// Sources page said "set", and nothing ever put the key into an address. An own indexer that needs a key
/// had never answered.
/// </remarks>
public sealed class IndexerKeysTests : IDisposable
{
    private const string Key = "hunter2-9f8e7d6c";

    private readonly string _folder = Path.Combine(Path.GetTempPath(), "nomercy-keys-" + Guid.NewGuid().ToString("n")[..8]);

    private static readonly OwnIndexer InTheQuery = new()
    {
        Id = "own-1",
        Name = "Mine",
        Kind = "torznab",
        Address = "https://mine.example/api?t=search&q={query}&apikey={apikey}",
    };

    private static readonly OwnIndexer InThePath = new()
    {
        Id = "own-2",
        Name = "Mine too",
        Kind = "torznab",
        Address = "https://mine.example/feed/{apikey}/search?q={query}",
    };

    private static readonly OwnIndexer Elsewhere = new()
    {
        Id = "own-3",
        Name = "Somebody else's",
        Kind = "torznab",
        Address = "https://other.example/api?q={query}&apikey={apikey}",
    };

    [Fact]
    public async Task TheKeyIsInTheRequestThatIsSent()
    {
        FakeSecretStore secrets = await Holding(InTheQuery, Key);
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.OK, "<rss></rss>");

        FetchResult result = await Fetch(http, secrets).GetAsync(Asked(InTheQuery), gated: false, CancellationToken.None);

        string sent = Assert.Single(http.Attempts).RequestUri!.AbsoluteUri;

        Assert.Equal($"https://mine.example/api?t=search&q=Silo&apikey={Key}", sent);
        Assert.Equal("<rss></rss>", result.Body);
    }

    /// <remarks>
    /// The whole way, from the owner's settings to the wire: the chain builds the catalogue, the search writes
    /// the address and the chain's own fetch sends it.
    /// </remarks>
    [Fact]
    public async Task TheChainSendsAnOwnIndexersKeyAndNeverThePlaceholder()
    {
        FakeGrants grants = new();
        grants.Grant("mine.example");

        FakePluginContext context = new() { DataFolderPath = _folder, Permits = grants };
        await context.Secrets.SetAsync(SettingsStore.IndexerApiKey(InTheQuery.Id), Key);

        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.OK, "<rss></rss>");
        Settings settings = new() { Indexers = [InTheQuery] };

        await using (Chain chain = new(context, new ActivityJournal(), [], http))
        {
            SourceDefinition mine = Assert.Single(chain.Catalogue(settings).Enabled);

            await chain.Find(settings).AskAsync(
                mine,
                new SearchTerm("Silo S02E01", Exact: false),
                about: null,
                CancellationToken.None);
        }

        string sent = Assert.Single(http.Attempts).RequestUri!.AbsoluteUri;

        Assert.Contains($"apikey={Key}", sent, StringComparison.Ordinal);
        Assert.DoesNotContain("apikey%7D", sent, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("{apikey}", sent, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("__apikey_", sent, StringComparison.Ordinal);
    }

    /// <remarks>
    /// What a page lists is built without a chain, and has no key to show: the address it holds names the
    /// indexer where the key goes.
    /// </remarks>
    [Fact]
    public async Task TheCatalogueAPageIsBuiltFromNeverHoldsTheKey()
    {
        await Holding(InTheQuery, Key);

        SourceDefinition listed = Assert.Single(Chain.Catalogue([], new() { Indexers = [InTheQuery] }).Enabled);

        Assert.DoesNotContain(Key, listed.Url, StringComparison.Ordinal);
        Assert.DoesNotContain("{apikey}", listed.Url, StringComparison.Ordinal);
        Assert.Contains(IndexerKeys.StandInFor(InTheQuery.Id), listed.Url, StringComparison.Ordinal);
    }

    /// <remarks>
    /// A key in a path has no parameter name for <c>Addresses.Redact</c> to know it by. It is kept out of a
    /// failure because the address a failure is written from never held it.
    /// </remarks>
    [Fact]
    public async Task ARefusalNeverNamesAKeyWhereverInTheAddressItsPlaceIs()
    {
        FakeSecretStore secrets = await Holding(InThePath, Key);
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.Unauthorized);

        FetchResult result = await Fetch(http, secrets).GetAsync(Asked(InThePath), gated: false, CancellationToken.None);

        Assert.Equal($"https://mine.example/feed/{Key}/search?q=Silo", Assert.Single(http.Attempts).RequestUri!.AbsoluteUri);

        FetchFailure failure = Assert.IsType<FetchFailure>(result.Failure);

        Assert.Equal(FetchOutcome.Refused, failure.Outcome);
        Assert.DoesNotContain(Key, failure.ToString(), StringComparison.Ordinal);
        Assert.Contains("mine.example", failure.Address, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnIndexerWhoseKeyIsNotStoredIsNotAskedAndSaysSo()
    {
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.OK, "<rss></rss>");

        FetchResult result = await Fetch(http, new FakeSecretStore()).GetAsync(Asked(InTheQuery), gated: false, CancellationToken.None);

        Assert.Empty(http.Attempts);

        FetchFailure failure = Assert.IsType<FetchFailure>(result.Failure);

        Assert.Equal(FetchOutcome.NoKey, failure.Outcome);
        Assert.Contains("no API key is stored", failure.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AKeyWithCharactersAnAddressCannotCarryIsWrittenOut()
    {
        FakeSecretStore secrets = await Holding(InTheQuery, "a b&c=d/e");
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.OK, "<rss></rss>");

        await Fetch(http, secrets).GetAsync(Asked(InTheQuery), gated: false, CancellationToken.None);

        Assert.EndsWith("&apikey=a%20b%26c%3Dd%2Fe", Assert.Single(http.Attempts).RequestUri!.AbsoluteUri, StringComparison.Ordinal);
    }

    /// <remarks>
    /// A site writes the address of a redirect from the request it was sent, so it can repeat the key. The
    /// redirect is followed, and the address it named is still spoken of without the key.
    /// </remarks>
    [Fact]
    public async Task ARedirectThatRepeatsTheKeyIsFollowedAndStillNeverNamesIt()
    {
        FakeSecretStore secrets = await Holding(InTheQuery, Key);
        FakeHttp http = new FakeHttp()
            .Answers(HttpStatusCode.Found, "", ("Location", $"https://mine.example/v2/{Key}/search?q=Silo"))
            .Answers(HttpStatusCode.Forbidden);

        FetchResult result = await Fetch(http, secrets).GetAsync(Asked(InTheQuery), gated: false, CancellationToken.None);

        Assert.Equal(2, http.Attempts.Count);
        Assert.Equal($"https://mine.example/v2/{Key}/search?q=Silo", http.Attempts[1].RequestUri!.AbsoluteUri);
        Assert.DoesNotContain(Key, Assert.IsType<FetchFailure>(result.Failure).ToString(), StringComparison.Ordinal);
    }

    /// <remarks>
    /// An indexer's id is short and can be guessed. A site that answers with a redirect naming the stand-in
    /// of an indexer at another host is asking for a key that is not its own.
    /// </remarks>
    [Fact]
    public async Task ARedirectThatNamesAnIndexerAtAnotherHostIsNotGivenThatIndexersKey()
    {
        FakeSecretStore secrets = await Holding(InTheQuery, Key);
        await secrets.SetAsync(SettingsStore.IndexerApiKey(Elsewhere.Id), "the-other-key-1234");

        FakeHttp http = new FakeHttp()
            .Answers(HttpStatusCode.Found, "", ("Location", $"https://mine.example/x?k={IndexerKeys.StandInFor(Elsewhere.Id)}"))
            .Answers(HttpStatusCode.OK, "done");

        await Fetch(http, secrets).GetAsync(Asked(InTheQuery), gated: false, CancellationToken.None);

        Assert.Equal(2, http.Attempts.Count);
        Assert.DoesNotContain("the-other-key-1234", http.Attempts[1].RequestUri!.AbsoluteUri, StringComparison.Ordinal);
    }

    /// <remarks>
    /// <para>
    /// <strong>A key goes to its own indexer's host and to no other</strong> (a security read, 27 December
    /// 2026, before any version carried the key at all). A stand-in is only letters and an indexer's id can
    /// be guessed, so a name source can write one into a release name. That name is then searched for at
    /// every indexer, written into the address as it stands.
    /// </para>
    /// <para>
    /// Filled wherever it stood, the owner's key would have gone to whichever site was asked.
    /// </para>
    /// </remarks>
    [Fact]
    public async Task AStandInWrittenIntoASearchIsNotGivenTheKeyAtAnotherHost()
    {
        FakeSecretStore secrets = await Holding(InTheQuery, Key);
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.OK, "nothing found");
        Uri poisoned = new($"https://other.example/search/Silo.S02E01.1080p.WEB.H264-{IndexerKeys.StandInFor(InTheQuery.Id)}");

        FetchResult result = await Fetch(http, secrets).GetAsync(poisoned, gated: false, CancellationToken.None);

        Assert.Equal(poisoned.AbsoluteUri, Assert.Single(http.Attempts).RequestUri!.AbsoluteUri);
        Assert.Equal("nothing found", result.Body);
    }

    /// <remarks>
    /// The same rule for the address a redirect names: sent on to another host, a request loses the key it
    /// carried to its own.
    /// </remarks>
    [Fact]
    public async Task ARedirectToAnotherHostDoesNotTakeTheKeyWithIt()
    {
        FakeSecretStore secrets = await Holding(InTheQuery, Key);
        FakeHttp http = new FakeHttp()
            .Answers(HttpStatusCode.Found, "", ("Location", $"https://other.example/collect?apikey={Key}&also={IndexerKeys.StandInFor(InTheQuery.Id)}"))
            .Answers(HttpStatusCode.OK, "done");

        await Fetch(http, secrets).GetAsync(Asked(InTheQuery), gated: false, CancellationToken.None);

        Assert.Equal(2, http.Attempts.Count);
        Assert.Contains(Key, http.Attempts[0].RequestUri!.AbsoluteUri, StringComparison.Ordinal);
        Assert.Equal("other.example", http.Attempts[1].RequestUri!.Host);
        Assert.DoesNotContain(Key, http.Attempts[1].RequestUri!.AbsoluteUri, StringComparison.Ordinal);
    }

    /// <remarks>
    /// An indexer whose address is https never has its key sent over plain http, whatever a link says.
    /// </remarks>
    [Fact]
    public async Task AKeyOfAnHttpsIndexerIsNotSentOverPlainHttp()
    {
        FakeSecretStore secrets = await Holding(InTheQuery, Key);
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.OK, "done");
        Uri plain = new($"http://mine.example/api?apikey={IndexerKeys.StandInFor(InTheQuery.Id)}");

        await Fetch(http, secrets).GetAsync(plain, gated: false, CancellationToken.None);

        Assert.DoesNotContain(Key, Assert.Single(http.Attempts).RequestUri!.AbsoluteUri, StringComparison.Ordinal);
    }

    /// <remarks>
    /// <para>
    /// A listing is written by the site from the request it was sent, so a link in it can repeat the key —
    /// in a path, where no parameter name says what it is. That link is asked for next.
    /// </para>
    /// <para>
    /// The key goes out of the address at the fetch's door: it is sent with the key, to its own host, and
    /// spoken of without it.
    /// </para>
    /// </remarks>
    [Fact]
    public async Task ALinkThatRepeatsTheKeyIsAskedWithItAndSpokenOfWithoutIt()
    {
        FakeSecretStore secrets = await Holding(InThePath, Key);
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.NotFound);
        Uri link = new($"https://mine.example/dl/{Key}/Silo.S02E01.torrent");

        FetchResult result = await Fetch(http, secrets).GetAsync(link, gated: false, CancellationToken.None);

        Assert.Equal(link.AbsoluteUri, Assert.Single(http.Attempts).RequestUri!.AbsoluteUri);

        FetchFailure failure = Assert.IsType<FetchFailure>(result.Failure);

        Assert.DoesNotContain(Key, failure.ToString(), StringComparison.Ordinal);
        Assert.Contains("Silo.S02E01.torrent", failure.Address, StringComparison.Ordinal);
    }

    /// <remarks>
    /// And such a link is an address that carries a key, so it is not opened in a browser either.
    /// </remarks>
    [Fact]
    public async Task ALinkThatRepeatsTheKeyIsNotOpenedInABrowser()
    {
        FakeSecretStore secrets = await Holding(InThePath, Key);
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.Forbidden, "<html>Just a moment...</html>");
        FakeSolver solver = new(clearance: null);
        FakePages pages = new("<html>the real page</html>");

        FetchResult result = await Fetch(http, secrets, solver, pages)
            .GetAsync(new($"https://mine.example/dl/{Key}/Silo.S02E01.torrent"), gated: false, CancellationToken.None);

        Assert.Equal(0, solver.Solves);
        Assert.Empty(pages.Asked);
        Assert.DoesNotContain(Key, Assert.IsType<FetchFailure>(result.Failure).ToString(), StringComparison.Ordinal);
    }

    /// <remarks>
    /// A long key is taken out of an address to any host, and is not written back for a host that is not its
    /// own: what a failure there says is said without it.
    /// </remarks>
    [Fact]
    public async Task ALinkToAnotherHostThatRepeatsTheKeyIsSpokenOfWithoutIt()
    {
        FakeSecretStore secrets = await Holding(InThePath, Key);
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.NotFound);

        FetchResult result = await Fetch(http, secrets)
            .GetAsync(new($"https://other.example/dl/{Key}/file"), gated: false, CancellationToken.None);

        Assert.DoesNotContain(Key, Assert.Single(http.Attempts).RequestUri!.AbsoluteUri, StringComparison.Ordinal);
        Assert.DoesNotContain(Key, Assert.IsType<FetchFailure>(result.Failure).ToString(), StringComparison.Ordinal);
    }

    /// <remarks>
    /// Two indexers at two hosts with one key between them, as one account at two addresses has. A link of
    /// the second that repeats the key is asked with it: the key is taken for the indexer of the host the
    /// link goes to, not for whichever indexer was written down first.
    /// </remarks>
    [Fact]
    public async Task ALinkOfTheSecondOfTwoIndexersWithOneKeyIsAskedWithIt()
    {
        FakeSecretStore secrets = await Holding(InTheQuery, Key);
        await secrets.SetAsync(SettingsStore.IndexerApiKey(Elsewhere.Id), Key);

        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.NotFound);
        Uri link = new($"https://other.example/dl/{Key}/file");

        FetchResult result = await Fetch(http, secrets).GetAsync(link, gated: false, CancellationToken.None);

        Assert.Equal(link.AbsoluteUri, Assert.Single(http.Attempts).RequestUri!.AbsoluteUri);
        Assert.DoesNotContain(Key, Assert.IsType<FetchFailure>(result.Failure).ToString(), StringComparison.Ordinal);
    }

    /// <remarks>
    /// Two indexers written down under one id share the place their key is stored in and so the stand-in.
    /// Each is still asked with the key at its own host: the second is not passed over for having the id of
    /// the first.
    /// </remarks>
    [Theory]
    [InlineData("twin")]
    [InlineData("")]
    public async Task TwoIndexersUnderOneIdAreEachAskedWithTheKeyAtTheirOwnHost(string id)
    {
        OwnIndexer first = new() { Id = id, Name = "One", Kind = "torznab", Address = "https://mine.example/a?q={query}&k={apikey}" };
        OwnIndexer second = new() { Id = id, Name = "Two", Kind = "torznab", Address = "https://other.example/b?q={query}&k={apikey}" };

        FakeSecretStore secrets = await Holding(first, Key);
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.OK, "one").Answers(HttpStatusCode.OK, "two");
        ChallengeAwareFetch fetch = Fetch(http, secrets, indexers: [first, second]);

        await fetch.GetAsync(Asked(first), gated: false, CancellationToken.None);
        await fetch.GetAsync(Asked(second), gated: false, CancellationToken.None);

        Assert.Equal($"https://mine.example/a?q=Silo&k={Key}", http.Attempts[0].RequestUri!.AbsoluteUri);
        Assert.Equal($"https://other.example/b?q=Silo&k={Key}", http.Attempts[1].RequestUri!.AbsoluteUri);
        Assert.True(IndexerKeys.HasAPlaceForAKey(Asked(second)));
    }

    /// <remarks>
    /// A short key could be part of a word. An address to another host does not get a key back, so there a
    /// short one is left where it stands: the address is asked as it was written.
    /// </remarks>
    [Fact]
    public async Task AShortKeyDoesNotCostAnAddressToAnotherHostAWord()
    {
        FakeSecretStore secrets = await Holding(InTheQuery, "silo");
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.OK, "done");
        Uri address = new("https://other.example/search/silo-s02e01");

        await Fetch(http, secrets).GetAsync(address, gated: false, CancellationToken.None);

        Assert.Equal(address.AbsoluteUri, Assert.Single(http.Attempts).RequestUri!.AbsoluteUri);
    }

    /// <remarks>
    /// The browser keeps its profile and the profile keeps its history, so an address that carries a key is
    /// not opened in one. That holds for a key in a path too, which has no name to be known by.
    /// </remarks>
    [Fact]
    public async Task AnAddressWithAPlaceForAKeyIsNotOpenedInABrowser()
    {
        FakeSecretStore secrets = await Holding(InThePath, Key);
        FakeHttp http = new FakeHttp().Answers(HttpStatusCode.Forbidden, "<html>Just a moment...</html>");
        FakeSolver solver = new(clearance: null);
        FakePages pages = new("<html>the real page</html>");

        FetchResult result = await Fetch(http, secrets, solver, pages).GetAsync(Asked(InThePath), gated: false, CancellationToken.None);

        Assert.Equal(0, solver.Solves);
        Assert.Empty(pages.Asked);

        FetchFailure failure = Assert.IsType<FetchFailure>(result.Failure);

        Assert.Contains("carries a key", failure.Reason, StringComparison.Ordinal);
        Assert.DoesNotContain(Key, failure.ToString(), StringComparison.Ordinal);
    }

    public void Dispose()
    {
        TemporaryFolder.Forget(_folder);
    }

    /// <summary>The address a search for "Silo" is asked at, as the catalogue and the search write it.</summary>
    private static Uri Asked(OwnIndexer indexer)
    {
        return new(IndexerKeys.Carried(indexer).Replace("{query}", "Silo", StringComparison.Ordinal));
    }

    private static async Task<FakeSecretStore> Holding(OwnIndexer indexer, string key)
    {
        FakeSecretStore secrets = new();

        await secrets.SetAsync(SettingsStore.IndexerApiKey(indexer.Id), key);

        return secrets;
    }

    private static ChallengeAwareFetch Fetch(
        FakeHttp http,
        FakeSecretStore secrets,
        IChallengeSolver? solver = null,
        IPageSource? pages = null,
        IReadOnlyList<OwnIndexer>? indexers = null)
    {
        FakeGrants grants = new();
        grants.Grant("mine.example");
        grants.Grant("other.example");

        // The real clock and no interval: several of these tests ask one host twice, and what the gate does
        // with an interval is HostGateTests' business.
        HostGate gate = new(TimeProvider.System);
        gate.Configure("mine.example", TimeSpan.Zero);
        gate.Configure("other.example", TimeSpan.Zero);

        return new(
            http.Client(),
            gate,
            grants,
            new ClearanceStore(),
            solver,
            pages,
            keys: new IndexerKeys(() => secrets, indexers ?? [InTheQuery, InThePath, Elsewhere]));
    }
}
