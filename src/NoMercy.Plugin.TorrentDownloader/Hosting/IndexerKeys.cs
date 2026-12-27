using System.Text;
using System.Text.RegularExpressions;
using NoMercy.Plugin.TorrentDownloader.Configuration;
using NoMercy.PluginSdk.Abstractions;

namespace NoMercy.Plugin.TorrentDownloader.Hosting;

/// <summary>
/// The API keys of the owner's own indexers: read from the secret store as a request is sent, and put into
/// that request and into nothing else.
/// </summary>
/// <remarks>
/// <para>
/// The owner writes <c>{apikey}</c> in an indexer's address where its key goes. Until 0.8.8 nothing put the
/// key there: it was stored, the Sources page said "set", and the request went out with the placeholder
/// still in it. An own indexer that needs a key never answered.
/// </para>
/// <para>
/// From the catalogue to the request the address carries a stand-in that names the indexer and not its key.
/// So a failure, the journal, the Sources page and the log are written from an address the key was never
/// in, wherever in the address its place is. <c>Addresses.Redact</c> knows a key by the name of its
/// parameter, and a key in a path has no name.
/// </para>
/// <para>
/// Read at each request and kept nowhere: a key the owner changes is the key of the next request.
/// </para>
/// </remarks>
public sealed class IndexerKeys(Func<IPluginSecretStore> secrets)
{
    /// <summary>What the owner writes in an indexer's address where its key goes.</summary>
    public const string Placeholder = "{apikey}";

    /// <summary>
    /// A stand-in: the indexer's id as hexadecimal, between two fixed words.
    /// </summary>
    /// <remarks>
    /// Letters, digits and underscores only, which an address carries as written in its path and in its
    /// query. Braces do not: they are written out as <c>%7B</c> and <c>%7D</c>, in one place and not another.
    /// </remarks>
    private static readonly Regex StandIn = new(
        "__apikey_(?<id>(?:[0-9A-F]{2})+)__",
        RegexOptions.CultureInvariant);

    /// <summary>What stands in an address in place of this indexer's key.</summary>
    public static string StandInFor(string indexerId)
    {
        return $"__apikey_{Convert.ToHexString(Encoding.UTF8.GetBytes(indexerId))}__";
    }

    /// <summary>
    /// The indexer's address as the catalogue carries it: its stand-in where the owner wrote the placeholder.
    /// </summary>
    public static string Carried(OwnIndexer indexer)
    {
        return indexer.Address.Replace(Placeholder, StandInFor(indexer.Id), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Whether <paramref name="address"/> has a place for a key in it.</summary>
    public static bool HasAPlaceForAKey(Uri address)
    {
        return StandIn.IsMatch(address.AbsoluteUri);
    }

    /// <summary>
    /// The keys <paramref name="address"/> has a place for, read from the secret store now.
    /// </summary>
    public async Task<IndexerKeysOfARequest> ForAsync(Uri address, CancellationToken ct)
    {
        MatchCollection places = StandIn.Matches(address.AbsoluteUri);

        if (places.Count == 0)
        {
            return IndexerKeysOfARequest.None;
        }

        Dictionary<string, string> found = new(StringComparer.Ordinal);

        foreach (Match place in places)
        {
            if (found.ContainsKey(place.Value))
            {
                continue;
            }

            string indexerId = Encoding.UTF8.GetString(Convert.FromHexString(place.Groups["id"].Value));
            string? key = await secrets().GetAsync(SettingsStore.IndexerApiKey(indexerId), ct);

            if (string.IsNullOrEmpty(key))
            {
                return IndexerKeysOfARequest.NotStored;
            }

            found[place.Value] = key;
        }

        return new(found, missing: false);
    }
}

/// <summary>
/// The keys one request carries, for as long as that request and the redirects it is answered with last.
/// </summary>
public sealed class IndexerKeysOfARequest
{
    /// <summary>A request with no place for a key.</summary>
    public static readonly IndexerKeysOfARequest None = new(new Dictionary<string, string>(), missing: false);

    /// <summary>A request with a place for a key the secret store does not hold.</summary>
    public static readonly IndexerKeysOfARequest NotStored = new(new Dictionary<string, string>(), missing: true);

    private readonly IReadOnlyDictionary<string, string> _keyByStandIn;

    internal IndexerKeysOfARequest(IReadOnlyDictionary<string, string> keyByStandIn, bool missing)
    {
        _keyByStandIn = keyByStandIn;
        Missing = missing;
    }

    /// <summary>Whether the address has a place for a key that is not stored.</summary>
    public bool Missing { get; }

    /// <summary>
    /// <paramref name="address"/> as it is sent: each stand-in replaced with its key.
    /// </summary>
    /// <remarks>
    /// Only the stand-ins this request started with. A redirect that names another indexer's stand-in is a
    /// site asking for a key that is not its own, and it is sent on as written.
    /// </remarks>
    public Uri Sent(Uri address)
    {
        if (_keyByStandIn.Count == 0)
        {
            return address;
        }

        string text = address.AbsoluteUri;

        foreach ((string standIn, string key) in _keyByStandIn)
        {
            text = text.Replace(standIn, Uri.EscapeDataString(key), StringComparison.Ordinal);
        }

        return new(text);
    }

    /// <summary>
    /// <paramref name="address"/> as it is spoken of: each key in it replaced with its stand-in.
    /// </summary>
    /// <remarks>
    /// For the address a redirect names, which is written by the site from the request it was sent and so
    /// can repeat the key.
    /// </remarks>
    public Uri Hidden(Uri address)
    {
        if (_keyByStandIn.Count == 0)
        {
            return address;
        }

        string text = address.AbsoluteUri;

        foreach ((string standIn, string key) in _keyByStandIn)
        {
            text = text
                .Replace(Uri.EscapeDataString(key), standIn, StringComparison.Ordinal)
                .Replace(key, standIn, StringComparison.Ordinal);
        }

        return new(text);
    }
}
