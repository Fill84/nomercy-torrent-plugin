using NoMercy.Plugin.TorrentDownloader.Core.Sources;
using NoMercy.Plugin.TorrentDownloader.Core.Sources.Readers;
using Xunit;

namespace NoMercy.Plugin.TorrentDownloader.Core.Tests.Sources;

/// <summary>
/// The sources that answer data rather than a page, each against what it really
/// sent on 15 August 2026.
/// </summary>
public class DataReaderTests
{
    /// <remarks>
    /// The website is a JavaScript shell with no results in it; this endpoint
    /// is what it calls, and it answers an info hash and honest seeder counts.
    /// </remarks>
    [Fact]
    public void ApibayAnswersHashesAndSeeders()
    {
        IReadOnlyList<SourceRow> rows = new ApibayReader().Read(
            Fixture("the-pirate-bay.json"),
            new("https://apibay.org/q.php?q=Silo+S03E06&cat="));

        Assert.NotEmpty(rows);
        Assert.Equal("Silo S03E06 1080p WEB H264-CAKES", rows[0].Title);
        Assert.Equal("92D8A3F6864911EF292B4BE0DD5286406396D2B3", rows[0].InfoHash);
        Assert.Equal(4024, rows[0].Seeders);
        Assert.Equal(1793, rows[0].Leechers);
        Assert.Equal(4388742440, rows[0].SizeBytes);
    }

    /// <remarks>
    /// It says "nothing found" as a single row saying so, rather than as an
    /// empty array. Taking that row puts a release called "No results returned"
    /// into the name pool, where it would be searched for on every indexer.
    /// </remarks>
    [Fact]
    public void ApibayTakesNoRowFromItsWayOfSayingNothing()
    {
        Assert.Empty(new ApibayReader().Read(
            $$"""[{"id":"0","name":"{{ApibayReader.NothingFound}}","info_hash":"0000000000000000000000000000000000000000","seeders":"0","leechers":"0","size":"0"}]""",
            new("https://apibay.org/q.php?q=nothing&cat=")));
    }

    /// <remarks>
    /// EZTV's endpoint publishes the magnet outright, which is the one shipped
    /// source that does.
    /// </remarks>
    [Fact]
    public void TheEztvEndpointAnswersMagnetsOutright()
    {
        IReadOnlyList<SourceRow> rows = new EztvApiReader().Read(
            Fixture("eztv-latest.json"),
            new("https://eztv.re/api/get-torrents?limit=100"));

        Assert.NotEmpty(rows);
        Assert.All(rows, row => Assert.StartsWith("magnet:", row.Magnet ?? string.Empty, StringComparison.Ordinal));
        Assert.All(rows, row => Assert.NotNull(row.InfoHash));
        Assert.Equal(
            "The.Young.and.the.Restless.S53E217.XviD-AFG[EZTVx.to].avi",
            rows[0].Title);
    }

    /// <remarks>
    /// Names, not torrents, and that is the point: it says what an episode from
    /// three weeks ago is actually called, and only a name like that is fit to
    /// put to an indexer.
    /// </remarks>
    [Fact]
    public void SrrdbAnswersNamesAndNoTorrents()
    {
        IReadOnlyList<SourceRow> rows = new SrrdbReader().Read(
            Fixture("srrdb-search.json"),
            new("https://api.srrdb.com/v1/search/silo-s03e06"));

        Assert.NotEmpty(rows);
        Assert.Equal("Silo.S03E06.1080p.WEB.H264-CAKES", rows[0].Title);
        Assert.All(rows, row => Assert.Null(row.Magnet));
        Assert.All(rows, row => Assert.Null(row.InfoHash));
    }

    /// <remarks>
    /// A show with no scene releases honestly answers zero, and zero is an
    /// answer rather than a broken reader. The health tool has to tell those
    /// two apart, and this is the shape it must not flag.
    /// </remarks>
    [Fact]
    public void SrrdbAnsweringZeroIsAnAnswerAndNotAFailure()
    {
        IReadOnlyList<SourceRow> rows = new SrrdbReader().Read(
            """{"results":[],"resultsCount":"0","warnings":[],"query":["nothing-at-all"]}""",
            new("https://api.srrdb.com/v1/search/nothing-at-all"));

        Assert.Empty(rows);
    }

    /// <remarks>
    /// srrDB writes every dash in a release name as an entity, so
    /// <c>Persiana_Jones&amp;#45;Una_Vita</c> matches nothing at all until it
    /// is decoded — and a scene name is mostly dashes.
    /// </remarks>
    [Fact]
    public void AFeedsEncodedDashesAreDecodedBackIntoTheName()
    {
        IReadOnlyList<SourceRow> rows = new RssNameReader().Read(
            Fixture("srrdb.xml"),
            new("https://www.srrdb.com/feed/srrs"));

        Assert.NotEmpty(rows);
        Assert.All(rows, row => Assert.DoesNotContain("&#", row.Title, StringComparison.Ordinal));
        Assert.Contains(rows, row => row.Title.Contains('-', StringComparison.Ordinal));
        Assert.Equal("Persiana_Jones-Una_Vita_Fantastica-WEB-IT-2023-SDR", rows[0].Title);
    }

    /// <remarks>
    /// <para>
    /// SceneSource has a search, and it is the same RSS the feed is:
    /// <c>/feed/?s={query}</c> answers "You searched for X" with an item per
    /// release. The catalogue said it had none, so a show was left to srrDB's
    /// archive — which answers with years of foreign and 2160p releases and
    /// almost never the one that aired last week.
    /// </para>
    /// <para>
    /// Off the real search, captured through the browser on 22 August 2026:
    /// the address is behind a challenge and answers a plain request with 403.
    /// </para>
    /// </remarks>
    [Fact]
    public void SceneSourcesSearchAnswersTheEpisodesOfTheShowAskedFor()
    {
        IReadOnlyList<SourceRow> rows = new RssNameReader().Read(
            Fixture("scenesource-search-silo.xml"),
            new("https://www.scnsrc.me/feed/?s=Silo"));

        IReadOnlyList<string> titles = [.. rows.Select(row => row.Title)];

        Assert.Contains("Silo S03E08 1080p WEB H264-CAKES", titles);
        Assert.Contains("Silo S03E01 1080p WEB h264-ETHEL", titles);

        // Eight episodes of the season the owner is missing, in one ask.
        Assert.Equal(8, titles.Count(title => title.StartsWith("Silo S03E", StringComparison.Ordinal)));
    }

    /// <remarks>
    /// A feed answers what came out recently, and every item is a name.
    /// </remarks>
    [Theory]
    [InlineData("predb.xml", "https://predb.me/?rss=1")]
    [InlineData("scenesource.xml", "https://www.scnsrc.me/feed/")]
    public void AFeedAnswersNames(string fixture, string address)
    {
        IReadOnlyList<SourceRow> rows = new RssNameReader().Read(Fixture(fixture), new(address));

        Assert.NotEmpty(rows);
        Assert.All(rows, row => Assert.NotEmpty(row.Title));
        Assert.All(rows, row => Assert.NotNull(row.DetailUrl));
    }

    /// <remarks>
    /// Nyaa is an indexer in XML: every item links a real torrent and carries
    /// its hash. For anime it is often the only source that has the release.
    /// </remarks>
    [Fact]
    public void NyaaAnswersTorrentsWithTheirHashes()
    {
        IReadOnlyList<SourceRow> rows = new TorrentRssReader().Read(
            Fixture("nyaa.xml"),
            new("https://nyaa.si/?page=rss&q=Frieren+S01E13"));

        Assert.NotEmpty(rows);
        Assert.Equal("C5B9337296E01CA2C1CC6D7938451F49C47011F2", rows[0].InfoHash);
        Assert.Equal(28, rows[0].Seeders);
        Assert.Contains("Frieren", rows[0].Title, StringComparison.Ordinal);
    }

    /// <remarks>
    /// And it answers nothing for anything that is not anime, which is an
    /// answer. The capture is Nyaa asked for a live-action show.
    /// </remarks>
    [Fact]
    public void NyaaAnsweringNothingIsAnAnswer()
    {
        Assert.Empty(new TorrentRssReader().Read(
            Fixture("nyaa-nothing.xml"),
            new("https://nyaa.si/?page=rss&q=Silo+S03E06")));
    }

    /// <remarks>
    /// A body that is not JSON at all — a challenge page, an outage notice —
    /// answers no rows rather than throwing. Whether that is a fault is the
    /// health tool's judgement, not the reader's.
    /// </remarks>
    [Fact]
    public void ABodyThatIsNotWhatWasExpectedAnswersNothingRatherThanThrowing()
    {
        Uri from = new("https://apibay.org/q.php?q=x");

        Assert.Empty(new ApibayReader().Read("<html>Just a moment...</html>", from));
        Assert.Empty(new EztvApiReader().Read("not json at all", from));
        Assert.Empty(new SrrdbReader().Read(string.Empty, from));
        Assert.Empty(new RssNameReader().Read("<html><body>no feed here</body></html>", from));
    }

    /// <remarks>
    /// SceneSource's RSS is challenged for every plain request and its WordPress address is not, measured
    /// 27 December 2026. These are that address's own answers, saved the same day.
    /// </remarks>
    [Fact]
    public void SceneSourcesNewestPostsAreFortyNamesWithTheirDates()
    {
        IReadOnlyList<SourceRow> rows = Posts("scenesource-posts-newest.json");

        Assert.Equal(40, rows.Count);
        Assert.Equal("Rose of Nevada 2025 UHD BluRay 2160p DTS-HD MA 51 HEVC REMUX-BLoz", rows[0].Title);
        Assert.All(rows, row => Assert.NotNull(row.Published));
        Assert.All(rows, row => Assert.NotNull(row.DetailUrl));
    }

    [Fact]
    public void SceneSourcesSearchForOneEpisodeNamesTheReleaseAndWhenItWasPosted()
    {
        SourceRow row = Assert.Single(Posts("scenesource-posts-search-silo-s02e01.json"));

        Assert.Equal("Silo S02E01 The Engineer 1080p ATVP WEB-DL DDP5 1 Atmos H264-FLUX", row.Title);

        // date_gmt, not the site's own clock five hours behind it.
        Assert.Equal(new DateTimeOffset(2024, 11, 15, 2, 0, 45, TimeSpan.Zero), row.Published);
    }

    [Fact]
    public void SceneSourcesLooseSearchStillCarriesTheReleaseThatWasAskedFor()
    {
        Assert.Contains(
            Posts("scenesource-posts-search-12-12-12-s01e08.json"),
            row => row.Title == "12 12 12 S01E08 1080p WEB h264-ETHEL");
    }

    /// <remarks>
    /// A post as the site sent it on 27 December 2026, its dash written <c>&amp;#8211;</c> and its ampersand
    /// <c>&amp;amp;</c>.
    /// </remarks>
    [Fact]
    public void AnEntityInAPostsTitleIsDecoded()
    {
        Assert.Contains(
            Posts("scenesource-posts-search-ampersand.json"),
            row => row.Title == "Batchwork Software December 2026 \u2013 CHM, HXS, Word, Excel, PowerPoint, HTML & PDF Converters Incl Keymaker-CORE");
    }

    /// <remarks>
    /// WordPress escapes the <c>&amp;</c> of a reference already in the title it stored, so the site sends
    /// <c>Timoth&amp;amp;eacute;e</c> as <c>Timoth&amp;eacute;e</c> in one place and encoded once more in
    /// another. This is a title as it was captured on 27 December 2026.
    /// </remarks>
    [Fact]
    public void ATitleStillCarryingAReferenceAfterDecodingIsDecodedOnceMore()
    {
        Assert.Contains(
            Posts("scenesource-posts-search-ampersand.json"),
            row => row.Title == "Saturday Night Live S52E09 Timoth\u00e9e Chalamet Charli XCX December 19 2026 1080p HULU WEB-DL DDP5 1 H 264-None");
    }

    /// <remarks>
    /// The second pass means a title that was written to show a reference shows its character instead:
    /// <c>&amp;amp;amp;</c> ends as <c>&amp;</c>. Accepted for titles, because a release name carries no
    /// reference by intent. There is no third pass.
    /// </remarks>
    [Theory]
    [InlineData("Law &amp; Order &#45; SVU", "Law & Order - SVU")]
    [InlineData("Law &amp;amp; Order", "Law & Order")]
    [InlineData("Law &amp;amp;amp; Order", "Law &amp; Order")]
    [InlineData("Timoth&amp;eacute;e", "Timoth\u00e9e")]
    public void ATitleIsDecodedTwiceAtMost(string written, string read)
    {
        Assert.Equal(read, Html.Text(written));
    }

    /// <remarks>
    /// A reference that names no character is left as it was written: half a surrogate pair, a number too
    /// long to be one, letters where a number goes. These are synthetic by nature, as no site is known to
    /// send one; every other reader test reads a real capture.
    /// </remarks>
    [Theory]
    [InlineData("&#xD800;")]
    [InlineData("&#99999999999999999999;")]
    [InlineData("&#abc;")]
    public void AReferenceThatNamesNoCharacterIsLeftAsItWasWritten(string reference)
    {
        Assert.Equal($"A-B {reference} C&D", Html.Decode($"A&#45;B {reference} C&amp;D"));
    }

    /// <remarks>
    /// One such title used to lose every row its source answered. The listing is a real one; the reference
    /// written into one title of it is synthetic by nature.
    /// </remarks>
    [Theory]
    [InlineData("&#xD800;")]
    [InlineData("&#99999999999999999999;")]
    [InlineData("&#abc;")]
    public void OneTitleWithABadReferenceDoesNotCostAListingItsOtherRows(string reference)
    {
        const string first = "Rose of Nevada 2025 UHD BluRay 2160p DTS-HD MA 51 HEVC REMUX-BLoz";

        string body = Fixture("scenesource-posts-newest.json")
            .Replace($"\"{first}\"", $"\"{first} {reference}\"", StringComparison.Ordinal);

        IReadOnlyList<SourceRow> rows = PostsReader().Read(body, PostsAddress);

        Assert.Equal(40, rows.Count);
        Assert.Equal($"{first} {reference}", rows[0].Title);
    }

    /// <remarks>
    /// A challenge page or an error object in place of the list is not "no posts": read as that, the source
    /// would be dead with nothing to say so.
    /// </remarks>
    [Theory]
    [InlineData("cloudflare-interstitial-1337x.html")]
    [InlineData("srrdb-search.json")]
    public void SomethingThatIsNotAListOfPostsIsAFailureAndNotNoNames(string fixture)
    {
        ISourceReader reader = PostsReader();

        UnreadableAnswerException said = Assert.Throws<UnreadableAnswerException>(
            () => reader.Read(Fixture(fixture), PostsAddress));

        Assert.Equal("It answered something other than a list of posts, so it gave no names.", said.Message);
    }

    [Fact]
    public void AnEmptyListOfPostsIsNoNamesAndNoFailure()
    {
        Assert.Empty(PostsReader().Read("[]", PostsAddress));
    }

    private static readonly Uri PostsAddress = new("https://www.scnsrc.me/wp-json/wp/v2/posts?per_page=40");

    private static ISourceReader PostsReader()
    {
        ISourceReader? reader = Readers.Shipped().Named("wp-posts");

        Assert.NotNull(reader);

        return reader;
    }

    private static IReadOnlyList<SourceRow> Posts(string fixture)
    {
        return PostsReader().Read(Fixture(fixture), PostsAddress);
    }

    private static string Fixture(string name)
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);

        while (directory is not null
               && !File.Exists(Path.Combine(directory.FullName, "NoMercy.Plugin.TorrentDownloader.sln")))
        {
            directory = directory.Parent;
        }

        return File.ReadAllText(Path.Combine(directory!.FullName, "tests", "fixtures", name));
    }
}
