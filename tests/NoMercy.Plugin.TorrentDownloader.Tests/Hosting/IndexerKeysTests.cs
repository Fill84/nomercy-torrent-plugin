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
    /// An indexer's id is short and can be guessed. A site that answers with a redirect naming another
    /// indexer's stand-in is asking for a key that is not its own.
    /// </remarks>
    [Fact]
    public async Task ARedirectThatNamesAnotherIndexersPlaceIsNotGivenThatIndexersKey()
    {
        FakeSecretStore secrets = await Holding(InTheQuery, Key);
        await secrets.SetAsync(SettingsStore.IndexerApiKey(InThePath.Id), "the-other-key-1234");

        FakeHttp http = new FakeHttp()
            .Answers(HttpStatusCode.Found, "", ("Location", $"https://mine.example/x?k={IndexerKeys.StandInFor(InThePath.Id)}"))
            .Answers(HttpStatusCode.OK, "done");

        await Fetch(http, secrets).GetAsync(Asked(InTheQuery), gated: false, CancellationToken.None);

        Assert.Equal(2, http.Attempts.Count);
        Assert.DoesNotContain("the-other-key-1234", http.Attempts[1].RequestUri!.AbsoluteUri, StringComparison.Ordinal);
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
        IPageSource? pages = null)
    {
        FakeGrants grants = new();
        grants.Grant("mine.example");

        // The real clock and no interval: two of these tests ask one host twice, and what the gate does with
        // an interval is HostGateTests' business.
        HostGate gate = new(TimeProvider.System);
        gate.Configure("mine.example", TimeSpan.Zero);

        return new(
            http.Client(),
            gate,
            grants,
            new ClearanceStore(),
            solver,
            pages,
            keys: new IndexerKeys(() => secrets));
    }
}
