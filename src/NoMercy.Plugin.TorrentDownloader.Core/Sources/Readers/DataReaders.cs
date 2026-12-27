using System.Text.Json;
using System.Text.RegularExpressions;

namespace NoMercy.Plugin.TorrentDownloader.Core.Sources.Readers;

/// <summary>
/// A feed in RSS: names and nothing else.
/// </summary>
/// <remarks>
/// PreDB, srrDB and PreDB.net all answer this shape. They say what a release
/// is <em>called</em>, which is the point — only a full release name is fit to
/// put to an indexer, and an episode whose gaps rolled out of every feed months
/// ago is found no other way.
/// </remarks>
public sealed class RssNameReader : ISourceReader
{
    private static readonly Regex Items = new(
        "<item>(.*?)</item>",
        RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnoreCase);

    private static readonly Regex TitleTag = new(
        "<title>(.*?)</title>",
        RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnoreCase);

    private static readonly Regex LinkTag = new(
        "<link>(.*?)</link>",
        RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnoreCase);

    private static readonly Regex DateTag = new(
        "<pubDate>(.*?)</pubDate>",
        RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnoreCase);

    public string Name => "rss";

    public IReadOnlyList<SourceRow> Read(string body, Uri from)
    {
        List<SourceRow> rows = [];

        foreach (Match item in Items.Matches(body))
        {
            Match title = TitleTag.Match(item.Groups[1].Value);

            if (!title.Success)
            {
                continue;
            }

            Match link = LinkTag.Match(item.Groups[1].Value);
            Match date = DateTag.Match(item.Groups[1].Value);

            rows.Add(new(
                // Decoded, because srrDB writes every dash in a release name as
                // an entity and a scene name is mostly dashes.
                Html.Text(title.Groups[1].Value),
                link.Success ? Html.Absolute(Html.Text(link.Groups[1].Value), from) : null)
            {
                // When the name was published, which is what tells one programme's
                // S02E04 from another of the same name years apart. PreDB.net writes
                // the hour without its leading nought, which the invariant parse
                // takes; a date it cannot read is no date rather than a wrong one.
                Published = date.Success ? Html.Moment(date.Groups[1].Value) : null,
            });
        }

        return rows;
    }
}

/// <summary>
/// A WordPress site's own list of its posts, as JSON: names and nothing else.
/// </summary>
/// <remarks>
/// <para>
/// SceneSource, whose RSS feed is challenged for every plain request while this address is not (measured
/// 27 December 2026). One post is one release, its title the name written with spaces.
/// </para>
/// <para>
/// Anything but a list of posts is a failure rather than no names: a challenge page, or the error object
/// WordPress answers with, read as nought posts would leave the source dead with nothing to say so.
/// </para>
/// </remarks>
public sealed class WpPostsReader : ISourceReader
{
    private const string NotPosts = "It answered something other than a list of posts, so it gave no names.";

    public string Name => "wp-posts";

    public IReadOnlyList<SourceRow> Read(string body, Uri from)
    {
        List<JsonElement> posts = Json.ListOrNull(body) ?? throw new UnreadableAnswerException(NotPosts);
        List<SourceRow> rows = [];

        foreach (JsonElement post in posts)
        {
            if (Title(post) is not string title)
            {
                continue;
            }

            rows.Add(new(title, Html.Absolute(Json.Text(post, "link"), from))
            {
                // The GMT date: the other one is the site's own clock, with nothing to say which.
                Published = Html.Moment(Json.Text(post, "date_gmt")),
            });
        }

        // A list with things in it and not one title is a list of something else.
        if (rows.Count == 0 && posts.Count > 0)
        {
            throw new UnreadableAnswerException(NotPosts);
        }

        return rows;
    }

    /// <summary>The post's <c>title.rendered</c>, decoded, or null when it has none.</summary>
    private static string? Title(JsonElement post)
    {
        if (post.ValueKind != JsonValueKind.Object
            || !post.TryGetProperty("title", out JsonElement title)
            || Json.Text(title, "rendered") is not string rendered)
        {
            return null;
        }

        string text = Html.Text(rendered);

        return text.Length == 0 ? null : text;
    }
}

/// <summary>
/// Nyaa: an indexer in XML, where every item links a real torrent.
/// </summary>
/// <remarks>
/// For anime it is often the only source that has the release. It answers zero
/// honestly for anything that is not anime, and zero is an answer rather than a
/// fault.
/// </remarks>
public sealed class TorrentRssReader : ISourceReader
{
    private static readonly Regex Items = new(
        "<item>(.*?)</item>",
        RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnoreCase);

    private static readonly Regex Tag = new(
        "<(?:[a-z]+:)?(title|link|seeders|leechers|infoHash|size|pubDate)>(.*?)</(?:[a-z]+:)?\\1>",
        RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnoreCase);

    public string Name => "torrent-rss";

    public IReadOnlyList<SourceRow> Read(string body, Uri from)
    {
        List<SourceRow> rows = [];

        foreach (Match item in Items.Matches(body))
        {
            Dictionary<string, string> tags = Tag.Matches(item.Groups[1].Value)
                .GroupBy(tag => tag.Groups[1].Value.ToLowerInvariant())
                .ToDictionary(tag => tag.Key, tag => Html.Text(tag.First().Groups[2].Value));

            if (!tags.TryGetValue("title", out string? title))
            {
                continue;
            }

            rows.Add(new(
                title,
                Html.Absolute(tags.GetValueOrDefault("link"), from),
                InfoHash: tags.GetValueOrDefault("infohash")?.ToUpperInvariant(),
                Seeders: Html.Count(tags.GetValueOrDefault("seeders")),
                Leechers: Html.Count(tags.GetValueOrDefault("leechers")),
                SizeBytes: Html.Size(tags.GetValueOrDefault("size")),

                // When it was uploaded, which is what tells one programme's episode from another's of the
                // same title years apart: Dark Matter's S02E04 of 2016 taken for the one of 17 September 2026.
                Published: Html.Moment(tags.GetValueOrDefault("pubdate"))));
        }

        return rows;
    }
}

/// <summary>
/// The Pirate Bay's own endpoint: JSON, with an info hash and honest seeder
/// counts per row.
/// </summary>
/// <remarks>
/// The website is a JavaScript shell with no results in it; this is what it
/// calls. It answers "nothing found" as a single row saying so rather than as
/// an empty array, and that row is not a release.
/// </remarks>
public sealed class ApibayReader : ISourceReader
{
    /// <summary>What it says instead of answering nothing.</summary>
    public const string NothingFound = "No results returned";

    public string Name => "apibay";

    public IReadOnlyList<SourceRow> Read(string body, Uri from)
    {
        List<SourceRow> rows = [];

        foreach (JsonElement row in Json.Array(body))
        {
            string? name = Json.Text(row, "name");

            // Its way of saying nothing. Taking it would put a release called
            // "No results returned" into the pool.
            if (name is null || name.Equals(NothingFound, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            string? hash = Json.Text(row, "info_hash");

            rows.Add(new(
                name,
                InfoHash: hash?.ToUpperInvariant(),
                Seeders: Json.Number(row, "seeders"),
                Leechers: Json.Number(row, "leechers"),
                SizeBytes: Json.Long(row, "size"),

                // When it was added, as a unix timestamp in a string. On 17 September 2026 this site's
                // Dark Matter S02E04 remux of the 2015 programme, added that February, was the row taken for
                // the 2024 programme's S02E04 aired that day.
                Published: Json.Unix(row, "added")));
        }

        return rows;
    }
}

/// <summary>EZTV's own endpoint: JSON, and it publishes the magnet outright.</summary>
public sealed class EztvApiReader : ISourceReader
{
    public string Name => "eztv-api";

    public IReadOnlyList<SourceRow> Read(string body, Uri from)
    {
        List<SourceRow> rows = [];

        foreach (JsonElement row in Json.ArrayUnder(body, "torrents"))
        {
            string? filename = Json.Text(row, "filename") ?? Json.Text(row, "title");

            if (filename is null)
            {
                continue;
            }

            rows.Add(new(
                filename,
                Html.Absolute(Json.Text(row, "episode_url"), from),
                Json.Text(row, "magnet_url"),
                Json.Text(row, "hash")?.ToUpperInvariant(),
                Json.Number(row, "seeds"),
                Json.Number(row, "peers"),
                Json.Long(row, "size_bytes"),
                Published: Json.Unix(row, "date_released_unix")));
        }

        return rows;
    }
}

/// <summary>
/// srrDB's search: names, not torrents, and that is the point.
/// </summary>
/// <remarks>
/// It says what an episode from three weeks ago is actually called, and only a
/// name like that is fit to put to an indexer. A show with no scene releases
/// honestly answers zero — <c>resultsCount</c> of nought with no results — and
/// that is an answer, not a broken reader.
/// </remarks>
public sealed class SrrdbReader : ISourceReader
{
    public string Name => "srrdb";

    public IReadOnlyList<SourceRow> Read(string body, Uri from)
    {
        return
        [
            .. Json.ArrayUnder(body, "results")
                .Where(row => Json.Text(row, "release") is not null)
                .Select(row => new SourceRow(Json.Text(row, "release")!, SizeBytes: null)
                {
                    // When the release was added, written "2016-07-23 20:49:24". It is what tells one
                    // programme's S02E04 from another's of the same title, and left unread it let the 2015
                    // Dark Matter's FaiLED release through for the 2024 programme on 17 September 2026.
                    Published = DateTimeOffset.TryParseExact(
                        Json.Text(row, "date"),
                        "yyyy-MM-dd HH:mm:ss",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.AssumeUniversal,
                        out DateTimeOffset added)
                        ? added
                        : null,
                }),
        ];
    }
}

/// <summary>
/// A Torznab indexer the owner added.
/// </summary>
/// <remarks>
/// The standard shape an indexer manager answers, so one entry in the settings
/// reaches whatever the owner already runs. Its API key never appears here: the
/// address the fetch is given names the indexer where the key goes, and the key
/// is written into the request as it is sent.
/// </remarks>
public sealed class TorznabReader : ISourceReader
{
    private static readonly Regex Items = new(
        "<item>(.*?)</item>",
        RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnoreCase);

    private static readonly Regex TitleTag = new(
        "<title>(.*?)</title>",
        RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnoreCase);

    private static readonly Regex Attribute = new(
        @"<torznab:attr\s+name=""([^""]+)""\s+value=""([^""]*)""",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex Enclosure = new(
        @"<enclosure[^>]*url=""([^""]+)""",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Name => "torznab";

    public IReadOnlyList<SourceRow> Read(string body, Uri from)
    {
        List<SourceRow> rows = [];

        foreach (Match item in Items.Matches(body))
        {
            string markup = item.Groups[1].Value;
            Match title = TitleTag.Match(markup);

            if (!title.Success)
            {
                continue;
            }

            Dictionary<string, string> attributes = Attribute.Matches(markup)
                .GroupBy(attribute => attribute.Groups[1].Value.ToLowerInvariant())
                .ToDictionary(attribute => attribute.Key, attribute => attribute.First().Groups[2].Value);

            Match enclosure = Enclosure.Match(markup);
            string? url = enclosure.Success ? Html.Decode(enclosure.Groups[1].Value) : null;

            rows.Add(new(
                Html.Text(title.Groups[1].Value),
                Html.Absolute(Json.LinkOf(markup), from),
                url?.StartsWith("magnet:", StringComparison.OrdinalIgnoreCase) == true ? url : Html.Magnet(markup),
                attributes.GetValueOrDefault("infohash")?.ToUpperInvariant(),
                Html.Count(attributes.GetValueOrDefault("seeders")),
                Html.Count(attributes.GetValueOrDefault("peers")),
                long.TryParse(attributes.GetValueOrDefault("size"), out long size) ? size : Html.Size(markup)));
        }

        return rows;
    }
}

/// <summary>Reading the shapes a JSON endpoint answers in.</summary>
internal static class Json
{
    private static readonly Regex LinkTag = new(
        "<link>(.*?)</link>",
        RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnoreCase);

    public static string? LinkOf(string markup)
    {
        Match found = LinkTag.Match(markup);

        return found.Success ? Html.Text(found.Groups[1].Value) : null;
    }

    /// <summary>The rows of a body that is an array.</summary>
    public static IEnumerable<JsonElement> Array(string body)
    {
        return Parse(body) is JsonElement root && root.ValueKind == JsonValueKind.Array
            ? root.EnumerateArray()
            : [];
    }

    /// <summary>A body that is an array, or null when it is anything else.</summary>
    public static List<JsonElement>? ListOrNull(string body)
    {
        return Parse(body) is JsonElement root && root.ValueKind == JsonValueKind.Array
            ? [.. root.EnumerateArray()]
            : null;
    }

    /// <summary>The rows of an array under one property of an object.</summary>
    public static IEnumerable<JsonElement> ArrayUnder(string body, string property)
    {
        return Parse(body) is JsonElement root
               && root.ValueKind == JsonValueKind.Object
               && root.TryGetProperty(property, out JsonElement array)
               && array.ValueKind == JsonValueKind.Array
            ? array.EnumerateArray()
            : [];
    }

    public static string? Text(JsonElement row, string property)
    {
        if (row.ValueKind != JsonValueKind.Object || !row.TryGetProperty(property, out JsonElement value))
        {
            return null;
        }

        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString(),
            JsonValueKind.Number => value.ToString(),
            _ => null,
        };
    }

    /// <summary>
    /// A count, whether the endpoint writes it as a number or as a string.
    /// </summary>
    /// <remarks>
    /// apibay writes every one of them as a string and EZTV writes them as
    /// numbers, so insisting on either shape loses one of the two.
    /// </remarks>
    public static int? Number(JsonElement row, string property)
    {
        return int.TryParse(Text(row, property), out int number) ? number : null;
    }

    public static long? Long(JsonElement row, string property)
    {
        return long.TryParse(Text(row, property), out long number) ? number : null;
    }

    /// <summary>A moment written as seconds since 1970, as a number or as a string.</summary>
    /// <remarks>
    /// Nought and below are left undated: an endpoint writes nought for a date it does not have, and 1970
    /// is not when anything here was uploaded.
    /// </remarks>
    public static DateTimeOffset? Unix(JsonElement row, string property)
    {
        return long.TryParse(Text(row, property), out long seconds) && seconds > 0
            ? DateTimeOffset.FromUnixTimeSeconds(seconds)
            : null;
    }

    private static JsonElement? Parse(string body)
    {
        try
        {
            return JsonDocument.Parse(body).RootElement;
        }
        catch (JsonException)
        {
            // A body that is not JSON is a source that answered something else
            // — a challenge page, an error, an outage notice. No rows is the
            // honest reading, and the health tool is what says so out loud.
            return null;
        }
    }
}
