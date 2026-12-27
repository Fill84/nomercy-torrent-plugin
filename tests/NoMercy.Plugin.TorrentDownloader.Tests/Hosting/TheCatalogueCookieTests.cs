using NoMercy.Plugin.TorrentDownloader.Configuration;
using NoMercy.Plugin.TorrentDownloader.Core.Activity;
using NoMercy.Plugin.TorrentDownloader.Core.Pipeline;
using NoMercy.Plugin.TorrentDownloader.Core.Sources;
using NoMercy.Plugin.TorrentDownloader.Hosting;
using NoMercy.Plugin.TorrentDownloader.Tests.TestSupport;

using Xunit;

namespace NoMercy.Plugin.TorrentDownloader.Tests.Hosting;

/// <summary>TorrentGalaxy's cookie, sent by the chain that ships.</summary>
public sealed class TheCatalogueCookieTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "nomercy-cookie-" + Guid.NewGuid().ToString("n")[..8]);

    /// <remarks>
    /// The fetch can carry a cookie and the chain still never hand it one, which is the shape of fault C2: each
    /// part working and nothing joining them. So this asks through the chain, with the shipped catalogue.
    /// </remarks>
    [Fact]
    public async Task TheChainAsksTorrentGalaxyWithItsCookie()
    {
        FakeHttp http = new();
        http.Answers(System.Net.HttpStatusCode.OK, "<html></html>");

        FakeGrants grants = new();
        grants.Grant("torrentgalaxy.one");

        FakePluginContext context = new() { DataFolderPath = _folder, Permits = grants };
        IReadOnlyList<SourceDefinition> shipped = new CatalogueLoader(new CapturingLogger()).Load();

        await using Chain chain = new(context, new ActivityJournal(), shipped, http);

        await chain.Find(new Settings()).AskAsync(
            shipped.Single(one => one.Name == "TorrentGalaxy"),
            new SearchTerm("Silo S02E01", Exact: false),
            about: null,
            CancellationToken.None);

        Assert.Equal("tgok=1", Assert.Single(Assert.Single(http.Attempts).Headers.GetValues("Cookie")));
    }

    /// <remarks>
    /// <strong>C9.</strong> The chain's own requests name the Chrome of the day, not the constant of 2024 that
    /// SceneSource and PreDB's feed had come to answer with a challenge.
    /// </remarks>
    [Fact]
    public async Task TheChainCallsItselfAChromeOfTheDay()
    {
        FakeHttp http = new();
        http.Answers(System.Net.HttpStatusCode.OK, "<html></html>");

        FakeGrants grants = new();
        grants.Grant("torrentgalaxy.one");

        FakePluginContext context = new() { DataFolderPath = _folder, Permits = grants };
        IReadOnlyList<SourceDefinition> shipped = new CatalogueLoader(new CapturingLogger()).Load();

        string before = BrowserAgent.For(DateTimeOffset.UtcNow);

        await using Chain chain = new(context, new ActivityJournal(), shipped, http);

        await chain.Find(new Settings()).AskAsync(
            shipped.Single(one => one.Name == "TorrentGalaxy"),
            new SearchTerm("Silo S02E01", Exact: false),
            about: null,
            CancellationToken.None);

        string agent = string.Join(" ", Assert.Single(http.Attempts).Headers.GetValues("User-Agent"));

        Assert.Contains(agent, new[] { before, BrowserAgent.For(DateTimeOffset.UtcNow) });
        Assert.DoesNotContain("Chrome/131.", agent, StringComparison.Ordinal);
    }

    public void Dispose()
    {
        TemporaryFolder.Forget(_folder);
    }
}
