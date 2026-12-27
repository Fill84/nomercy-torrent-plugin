using System.Text;
using System.Text.RegularExpressions;
using NoMercy.Plugin.TorrentDownloader.Configuration;
using NoMercy.PluginSdk.Abstractions;

namespace NoMercy.Plugin.TorrentDownloader.Hosting;

/// <summary>
/// The API keys of the owner's own indexers: put into a request to that indexer's own host as it is sent,
/// and into nothing else.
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
/// <strong>A key goes to its own indexer's host and to no other.</strong> A stand-in is only letters, and
/// an indexer's id can be guessed, so anybody can write one: a name source in a release name, a site in a
/// link or a redirect. Filled wherever it stood, the owner's key for one indexer would have gone to
/// whichever site was asked for that name (found by a security read on 27 December 2026, before any version
/// carried it). So the host of the indexer's own address is the one host its key is written for, and never
/// over plain http for an indexer whose address is https.
/// </para>
/// <para>
/// Read once for each fetch, which is made for one stage of one run: a key the owner changes is the key of
/// the next run.
/// </para>
/// </remarks>
public sealed class IndexerKeys(Func<IPluginSecretStore> secrets, IReadOnlyList<OwnIndexer> indexers)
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
        "__apikey_(?:[0-9A-F]{2})*__",
        RegexOptions.CultureInvariant);

    private Held? _held;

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

    /// <summary>
    /// Whether <paramref name="address"/> has what reads as a place for a key in it, whoever wrote it there.
    /// </summary>
    public static bool HasAPlaceForAKey(Uri address)
    {
        return StandIn.IsMatch(address.AbsoluteUri);
    }

    /// <summary>
    /// The keys, read from the secret store the first time this is asked.
    /// </summary>
    /// <remarks>
    /// A store that cannot be read is a key that is not stored: that indexer is not asked and says so, and
    /// every other source is asked as before.
    /// </remarks>
    public async Task<Held> ReadAsync(CancellationToken ct)
    {
        if (_held is Held read)
        {
            return read;
        }

        List<Place> places = [];

        // By id, so two indexers written down under one id are one read. They share the stored key and the
        // stand-in, and each still has its own host.
        Dictionary<string, string?> stored = new(StringComparer.Ordinal);

        foreach (OwnIndexer indexer in indexers)
        {
            if (!indexer.Address.Contains(Placeholder, StringComparison.OrdinalIgnoreCase)
                || !Uri.TryCreate(Carried(indexer).Replace("{query}", "q", StringComparison.Ordinal), UriKind.Absolute, out Uri? own))
            {
                continue;
            }

            if (!stored.TryGetValue(indexer.Id, out string? key))
            {
                try
                {
                    key = await secrets().GetAsync(SettingsStore.IndexerApiKey(indexer.Id), ct);
                }
                catch (Exception unread) when (unread is not OperationCanceledException)
                {
                    key = null;
                }

                stored[indexer.Id] = key;
            }

            places.Add(new(
                StandInFor(indexer.Id),
                own.IdnHost,
                own.Scheme == Uri.UriSchemeHttps,
                string.IsNullOrEmpty(key) ? null : key));
        }

        Held held = places.Count == 0 ? Held.None : new(places);

        _held = held;

        return held;
    }

    /// <param name="StandIn">What stands in an address for this indexer's key.</param>
    /// <param name="Host">The one host the key is written for.</param>
    /// <param name="Secure">Whether the indexer's own address is https, so the key never goes over http.</param>
    /// <param name="Key">The key, or null when none is stored.</param>
    internal sealed record Place(string StandIn, string Host, bool Secure, string? Key)
    {
        /// <summary>Whether this indexer's key may be written into a request to <paramref name="address"/>.</summary>
        public bool IsFor(Uri address)
        {
            return string.Equals(address.IdnHost, Host, StringComparison.OrdinalIgnoreCase)
                && !(Secure && address.Scheme == Uri.UriSchemeHttp);
        }
    }

    /// <summary>
    /// The keys as a fetch holds them: nothing here reads the store.
    /// </summary>
    public sealed class Held
    {
        /// <summary>
        /// The length from which a key is taken out of an address to any host.
        /// </summary>
        /// <remarks>
        /// An address to the indexer's own host loses any key, and gets it back as it is sent. To another
        /// host it does not get it back, so a short key that happened to be part of a word would cost that
        /// address the word. A real key is thirty-two characters or more.
        /// </remarks>
        public const int LongEnoughToBeNoWord = 16;

        /// <summary>No own indexer has a place for a key.</summary>
        public static readonly Held None = new([]);

        private readonly IReadOnlyList<Place> _places;

        internal Held(IReadOnlyList<Place> places)
        {
            _places = places;
        }

        /// <summary>
        /// Whether <paramref name="address"/> has a place for a key of its own host's indexer that is not
        /// stored.
        /// </summary>
        public bool Missing(Uri address)
        {
            if (_places.Count == 0)
            {
                return false;
            }

            string text = address.AbsoluteUri;

            return _places.Any(place => place.Key is null
                && place.IsFor(address)
                && text.Contains(place.StandIn, StringComparison.Ordinal));
        }

        /// <summary>
        /// <paramref name="address"/> as it is sent: the stand-in of each indexer on this host replaced with
        /// its key.
        /// </summary>
        /// <remarks>
        /// A stand-in for another host's indexer is sent as written, whoever wrote it there.
        /// </remarks>
        public Uri Sent(Uri address)
        {
            if (_places.Count == 0)
            {
                return address;
            }

            string text = address.AbsoluteUri;

            foreach (Place place in _places)
            {
                if (place.Key is not null && place.IsFor(address))
                {
                    text = text.Replace(place.StandIn, Uri.EscapeDataString(place.Key), StringComparison.Ordinal);
                }
            }

            return new(text);
        }

        /// <summary>
        /// <paramref name="address"/> as it is spoken of: each key in it replaced with its stand-in.
        /// </summary>
        /// <remarks>
        /// For an address a site wrote from the request it was sent, which can repeat the key: a redirect,
        /// or a link in a listing that is then asked for.
        /// </remarks>
        public Uri Hidden(Uri address)
        {
            if (_places.Count == 0)
            {
                return address;
            }

            string text = address.AbsoluteUri;
            string was = text;

            // The indexers of this address's own host first: where two indexers have one key between them,
            // the key is taken for the one whose host can have it written back.
            foreach (Place place in _places.OrderByDescending(place => place.IsFor(address)))
            {
                if (place.Key is null || (place.Key.Length < LongEnoughToBeNoWord && !place.IsFor(address)))
                {
                    continue;
                }

                text = text
                    .Replace(Uri.EscapeDataString(place.Key), place.StandIn, StringComparison.Ordinal)
                    .Replace(place.Key, place.StandIn, StringComparison.Ordinal);
            }

            return ReferenceEquals(text, was) ? address : new(text);
        }
    }
}
