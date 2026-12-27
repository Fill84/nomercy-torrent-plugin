using Microsoft.Extensions.Logging;
using NoMercy.Plugin.TorrentDownloader.Configuration;
using NoMercy.Plugin.TorrentDownloader.Core.Activity;
using NoMercy.Plugin.TorrentDownloader.Core.Pipeline;
using NoMercy.Plugin.TorrentDownloader.Core.Ports;
using NoMercy.Plugin.TorrentDownloader.Core.Sources;
using NoMercy.Plugin.TorrentDownloader.Core.Sources.Readers;
using NoMercy.Plugin.TorrentDownloader.Solver;
using NoMercy.PluginSdk.Abstractions;

namespace NoMercy.Plugin.TorrentDownloader.Hosting;

/// <summary>
/// Everything that talks to the outside, assembled once.
/// </summary>
/// <remarks>
/// <para>
/// The catalogue, the host gate, the grants, the browser, the solver, the
/// readers and the pool, built together and kept for the plugin's life. Two
/// earlier slices deliberately left their cadence unwired and said so, because
/// half a chain reports failures the owner cannot act on: a fetch with no grant
/// refuses every host, and a gated source with no browser is a source that
/// looks dead.
/// </para>
/// <para>
/// One <see cref="HostGate"/> and one <see cref="ChallengeBrowser"/> for the process,
/// or two cadences ticking at once would each keep their own pace against the
/// same host and each hold their own pages in a browser.
/// </para>
/// </remarks>
public sealed class Chain : IAsyncDisposable
{
    private readonly IPluginContext _context;
    private readonly ILogger _logger;
    private readonly IActivityJournal _journal;
    private readonly HostGate _gate;
    private readonly Readers _readers = Readers.Shipped();
    private readonly ClearanceStore _clearances;
    private readonly HttpClient _http;
    private readonly ChallengeBrowser _tabs;
    private readonly OwnChromeTabs _ownChrome;
    private readonly BrowserSolver _solver;
    private readonly ISourceLedger? _ledger;
    private readonly ITorrentEngine? _engine;

    public Chain(
        IPluginContext context,
        IActivityJournal journal,
        IReadOnlyList<SourceDefinition> shipped,
        HttpMessageHandler? handler = null,
        ITorrentEngine? engine = null,
        ISourceLedger? ledger = null,
        ILogger? logger = null,
        ChromeLocations? chromes = null)
    {
        _context = context;

        // The plugin's own log when it hands one over, so the solver's Debug lines
        // reach its file: the server's logger drops everything below Information.
        _logger = logger ?? context.Logger;
        _journal = journal;
        _engine = engine;
        _ledger = ledger;
        _gate = new(TimeProvider.System);
        Shipped = shipped;
        _clearances = new(shipped);

        // A handler a test hands over is the test's, and is shared with the
        // trackers' client: disposing it with this client would pull the wire
        // out from under the other.
        // What a request calls itself is set on each request by the fetch (BrowserAgent), not once here: a
        // version named at start-up is the version of the day the server was started.
        // The chain's own client follows no redirect: the fetch does, so that each host is asked for as itself
        // (ChallengeAwareFetch).
        _http = handler is null
            ? new(new HttpClientHandler { AllowAutoRedirect = false })
            : new(handler, disposeHandler: false);

        // Both read through the context at each ask rather than taken now: a
        // context's facade refuses until the owner has approved the capability,
        // and one approved later must take effect without a restart
        // (media-server #601, S16-06).
        ChromeGrant chrome = new(() => context.Process, () => context.Grants, context.DataFolderPath, _logger, chromes);
        _ownChrome = new(() => context.Process, chrome, context.DataFolderPath, _logger);
        _tabs = new(new(() => context.Browser, _logger), _ownChrome, chrome);
        _solver = new(_tabs, _logger);
    }

    /// <summary>The server's last refusal to start the plugin's own Chrome, or null.</summary>
    public string? ChromeRefusal => _ownChrome.LastRefusal;

    /// <summary>The sources that ship, built into the assembly.</summary>
    public IReadOnlyList<SourceDefinition> Shipped { get; }

    /// <summary>
    /// The catalogue as it stands now: shipped, plus the owner's own, minus
    /// what they switched off.
    /// </summary>
    /// <remarks>
    /// Built per call rather than kept, because the owner can change it between
    /// two ticks and a cadence running yesterday's catalogue would ask a source
    /// that was switched off this morning.
    /// </remarks>
    public SourceCatalogue Catalogue(Settings settings)
    {
        return Catalogue(Shipped, settings);
    }

    /// <summary>
    /// The same catalogue, without a chain to build it with.
    /// </summary>
    /// <remarks>
    /// A page that lists the sources needs the catalogue and none of the rest
    /// of the chain: rendering it must not start a browser or ask the server
    /// for a grant.
    /// </remarks>
    public static SourceCatalogue Catalogue(IReadOnlyList<SourceDefinition> shipped, Settings settings)
    {
        return SourceCatalogue.Build(
            shipped,
            [.. settings.Indexers.Select(Owned)],
            settings.DisabledDefaultSources);
    }

    /// <summary>
    /// How long this source is being left between asks, as the gate has it now.
    /// </summary>
    /// <remarks>
    /// The gate's own figure, not the configured one: a refusal widens it and a
    /// success halves it again, and the widened figure is what the Sources page
    /// has to say — a site being left alone for fifteen minutes after refusing
    /// is not the same as one on its ordinary fifteen-second pace.
    /// </remarks>
    public TimeSpan IntervalFor(SourceDefinition source)
    {
        return source.Hosts.FirstOrDefault() is string host
            ? _gate.IntervalFor(host)
            : TimeSpan.FromSeconds(source.MinimumIntervalSeconds);
    }

    /// <summary>
    /// Asks the server for every host the owner's own sources reach, and paces
    /// every host in the catalogue.
    /// </summary>
    /// <remarks>
    /// <strong>C2.</strong> Shipped hosts are in the manifest and granted by
    /// installing the plugin; the owner's own are not, and 0.3.4 asked for
    /// nothing at all on a default install while searching the whole shipped
    /// catalogue.
    /// </remarks>
    public async Task PrepareAsync(Settings settings, CancellationToken ct)
    {
        SourceCatalogue catalogue = Catalogue(settings);

        foreach (SourceDefinition source in catalogue.Enabled)
        {
            foreach (string host in source.Hosts)
            {
                _gate.Configure(host, TimeSpan.FromSeconds(source.MinimumIntervalSeconds));
            }
        }

        // Every source the pipeline will actually ask, not only the ones the
        // owner typed in.
        //
        // C2, and it had already happened once. This asked for
        // settings.Indexers alone while the search reached the shipped
        // catalogue too, so on a default install — where the owner has added
        // none — nothing was ever asked for. The dashboard had no request to
        // show, no host was ever granted, and every shipped source refused
        // itself with "the server has not granted access", which reads exactly
        // like the sites turning us away.
        //
        // Declaring a host in the manifest is not being granted it: the
        // manifest says what the plugin may ask for, and the owner still says
        // yes once per host. They cannot say yes to a question nobody asked.
        await new HostGrants(_context.Grants, _logger).RequestAsync(
            [.. catalogue.Enabled, .. settings.Indexers.Select(Owned)],
            ct);

        // So a search started without a clearance pass knows whether it has a browser. Asks for nothing.
        await _tabs.LookAsync(ct);
    }

    /// <summary>
    /// Clears every challenge the run will meet, before the run starts.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <strong>The owner's design, 11 September 2026.</strong> Chrome exists to
    /// get past Cloudflare and for nothing else. So every source and indexer
    /// whose address sits behind a challenge is cleared first, in one pass; the
    /// cookies that earns go into the clearance store; the browser is closed;
    /// and the whole run then goes over ordinary HTTP with no browser at all.
    /// </para>
    /// <para>
    /// Solved together rather than one at a time as each is first needed: a
    /// challenge met halfway through a cycle is a browser started halfway
    /// through a cycle, and the owner watched ten Chrome processes sitting on
    /// their server because of it.
    /// </para>
    /// <para>
    /// A host that will not clear is not a failure here. It is left without a
    /// clearance and meets its challenge the ordinary way when it is asked,
    /// which is one browser rather than none and still says so in the journal.
    /// </para>
    /// </remarks>
    public async Task ClearTheWayAsync(Settings settings, CancellationToken ct)
    {
        SourceCatalogue catalogue = Catalogue(settings);

        Uri[] behindAChallenge =
        [
            .. catalogue.Enabled
                .Where(source => source.NeedsABrowser)
                .Select(source => source.SearchAddress ?? source.Url)
                .Select(address => new Uri(address.Replace("{query}", "a", StringComparison.Ordinal)))

                // One per host: a clearance is issued to a host and not to a
                // path, so a second address on the same host is a challenge
                // already cleared.
                .GroupBy(address => address.Host, StringComparer.OrdinalIgnoreCase)
                .Select(perHost => perHost.First()),
        ];

        if (behindAChallenge.Length == 0)
        {
            return;
        }

        // A Chrome that waits for the owner's yes is asked for before anything is decided about browsers.
        await _tabs.AskAsync(ct);

        // Debug: the decisions behind a search, which is the step the owner sees.
        _logger.LogDebug(
            "Looking at {Count} hosts that may challenge us, before the run, so the run itself needs no browser.",
            behindAChallenge.Length);

        // Said on the page, not only in the log. This is the first thing a run
        // does and it can take a minute; a dashboard with nothing on it is a
        // plugin that looks asleep.
        string pass = $"{behindAChallenge.Length} sites that may need a browser";

        _journal.Started(ActivityStage.Clearance, pass);
        _journal.Counted(RunCounter.SitesLookedAt, behindAChallenge.Length);

        // Asked over plain HTTP first, with no solver behind it, purely to find
        // out which of them really challenges us today. The catalogue's gated
        // flag is what a site did when it was written down; this is what it
        // does now, and a site that has stopped challenging costs no browser
        // at all.
        ChallengeAwareFetch asking = new(_http, _gate, _context.Grants, _clearances);

        Uri[] unsettled = [.. behindAChallenge.Where(one => _clearances.For(one.Host) is null)];

        bool[] challenged = await Task.WhenAll(unsettled.Select(async address =>
        {
            FetchResult plainly = await asking.GetAsync(address, gated: false, ct);

            return plainly.Failure?.Outcome == FetchOutcome.Challenged;
        }));

        Uri[] needing = [.. unsettled.Where((_, at) => challenged[at])];

        _journal.Counted(RunCounter.SitesChallenged, needing.Length);

        foreach (Uri settled in unsettled.Where((_, at) => !challenged[at]))
        {
            _logger.LogDebug("{Host} answered without a challenge, so it needs no browser.", settled.Host);
            _journal.Finished(ActivityStage.Clearance, settled.Host, "answered without a challenge");
        }

        if (needing.Length == 0)
        {
            _journal.Finished(ActivityStage.Clearance, pass, "none of them needed a browser");

            return;
        }

        // Nothing to clear them with. The sources behind these challenges are skipped when they are asked, and
        // the Sources page says which and why; starting a browser that cannot start would only repeat that here.
        if (_tabs.WhyNot is string browserOff)
        {
            _journal.Finished(ActivityStage.Clearance, pass, browserOff);

            return;
        }

        _logger.LogDebug(
            "Clearing {Count} challenges together, so the run itself needs no browser.",
            needing.Length);

        // **All of them at once, in one browser.** The owner's rule of
        // 11 September 2026. Solved one after another, each tab closes behind
        // itself and takes the browser with it — measured that day as Chrome
        // going up and down five times in a row, which is five cold starts and
        // five challenges met from nothing.
        int cleared = 0;
        int notCleared = 0;

        await Task.WhenAll(needing.Select(async address =>
        {
            _journal.Started(ActivityStage.Clearance, address.Host, "clearing its challenge in the browser");

            try
            {
                Clearance? earned = await _solver.SolveAsync(address, ct);

                if (earned is not null)
                {
                    Interlocked.Increment(ref cleared);
                    _journal.Counted(RunCounter.SitesCleared);
                    _clearances.Keep(address.Host, earned);
                    _journal.Finished(ActivityStage.Clearance, address.Host, "cleared, and its cookie kept");
                }
                else if (_solver.WhyUnsolved(address.Host) is string why)
                {
                    // No clearance because nothing cleared: no browser, a page that would not load, a
                    // challenge still there. Said as that, and counted as that: it used to be written down as
                    // cleared without a cookie, which is the one thing it was not.
                    Interlocked.Increment(ref notCleared);
                    _journal.Counted(RunCounter.SitesFailed);
                    _journal.Failed(ActivityStage.Clearance, address.Host, why);
                }
                else
                {
                    Interlocked.Increment(ref cleared);
                    _journal.Counted(RunCounter.SitesCleared);

                    _logger.LogDebug(
                        "{Host} cleared without a cookie, so its pages come from the browser.",
                        address.Host);

                    _journal.Finished(
                        ActivityStage.Clearance,
                        address.Host,
                        "cleared without a cookie, so its pages come from the browser");
                }
            }
            catch (Exception wrong) when (wrong is not OperationCanceledException)
            {
                // One host is one host. What it costs is that host meeting its
                // challenge again when it is really asked.
                _logger.LogDebug(wrong, "The challenge on {Host} could not be cleared up front.", address.Host);
                Interlocked.Increment(ref notCleared);
                _journal.Counted(RunCounter.SitesFailed);
                _journal.Failed(ActivityStage.Clearance, address.Host, wrong.Message);
            }
        }));

        // What the owner still has to do, though the pass went on: a Chrome waiting for a yes, or one the
        // server would not start. Read before the close, which forgets a refusal.
        if (_tabs.Notice is string notice)
        {
            _journal.Finished(ActivityStage.Clearance, "Browser", notice);
        }

        // Everything that could be cleared has been, so the browser has nothing
        // left to do until the next run.
        await _tabs.CloseAllAsync(ct);

        _journal.Finished(
            ActivityStage.Clearance,
            pass,
            notCleared == 0
                ? $"{cleared} cleared, and the browser closed"
                : $"{cleared} cleared, {notCleared} not cleared, and the browser closed");
    }

    /// <summary>The whole search chain: names, indexers, decision, grab.</summary>
    /// <param name="settings">What the owner will accept.</param>
    /// <param name="written">
    /// Where each decision is written the moment it is made, or null when
    /// nothing is keeping them.
    /// </param>
    public SearchCycle Search(Settings settings, ICycleJournal? written = null)
    {
        SourceCatalogue catalogue = Catalogue(settings);
        IFetch fetch = Fetch(settings);

        return new(
            // The four name sources: their feeds read at the start of the run,
            // and their searches for an episode no feed named.
            new NameSources(catalogue, fetch, _readers, _journal, TimeProvider.System, _ledger),
            Find(settings),
            _journal,

            // Through the grab, which checks there is room before anything is
            // handed over. A cycle that reached the client directly went round
            // that check, and a torrent that fills the disk takes the media
            // server with it.
            _engine is null ? null : new Grab(_engine, new DiskSpace(), _journal),
            written);
    }

    /// <summary>The four name sources, as a run asks them.</summary>
    /// <remarks>
    /// For checking a delivery from before the plugin wrote down where a release came from: the same search a
    /// run asks, so the check and the run cannot disagree about what a source names.
    /// </remarks>
    public IReleaseNames Names(Settings settings)
    {
        return new NameSources(Catalogue(settings), Fetch(settings), _readers, _journal, TimeProvider.System, _ledger);
    }

    /// <summary>Who is serving a release, asked of this catalogue's indexers.</summary>
    /// <remarks>
    /// The fetch is also what posts TorrentBay's signed request: in the session its listing was read in.
    /// It was the browser, from a fresh tab on no page of the site, and every TorrentBay row came back with
    /// no torrent from 30 August until that was found on 15 September 2026.
    /// </remarks>
    public Find Find(Settings settings)
    {
        ChallengeAwareFetch fetch = Fetch(settings);

        return new(Catalogue(settings), fetch, _readers, _journal, _ledger, TimeProvider.System, fetch);
    }

    /// <summary>
    /// A run has ended: every tab closed and the browser taken down.
    /// </summary>
    /// <remarks>
    /// A tab is kept per site and reused while a run lasts, so a gated site
    /// meets its challenge once for the whole cycle instead of once per page.
    /// The run's end is the only moment anything knows it is safe to let go,
    /// and the owner asked on 11 September 2026 that it be let go then: ten
    /// Chrome processes sitting on a finished server is two hundred megabytes
    /// held for nothing.
    /// </remarks>
    public Task RunEndedAsync(CancellationToken ct)
    {
        return _tabs.CloseAllAsync(ct);
    }

    public async ValueTask DisposeAsync()
    {
        // Every page of the run goes: the plugin's own Chrome is stopped, and the
        // host stops its own with the last of its pages.
        await _tabs.DisposeAsync();

        _http.Dispose();
    }

    /// <summary>
    /// The fetch every stage uses: the grant, the gate, plain HTTP, and the
    /// browser when there is no other way.
    /// </summary>
    /// <remarks>
    /// Made for one stage of one run, with the owner's indexers as the settings have them now: the keys are
    /// read from the secret store once for each fetch, and each is written only for its own indexer's host.
    /// </remarks>
    private ChallengeAwareFetch Fetch(Settings settings)
    {
        return new(
            _http,
            _gate,
            _context.Grants,
            _clearances,
            _solver,
            _solver,
            _tabs.WhyNot,
            keys: new IndexerKeys(() => _context.Secrets, settings.Indexers));
    }

    /// <summary>An indexer the owner added, as a source like any other.</summary>
    /// <remarks>
    /// Where the owner wrote <c>{apikey}</c> the address carries the indexer's stand-in, and the key itself is
    /// put into the request by the fetch (<see cref="IndexerKeys"/>). So nothing built from this definition
    /// has the key in it to show.
    /// </remarks>
    private static SourceDefinition Owned(OwnIndexer indexer)
    {
        return new(indexer.Name, indexer.Kind, IndexerKeys.Carried(indexer))
        {
            Priority = indexer.Priority,
            MinimumIntervalSeconds = indexer.MinimumIntervalSeconds,
            Enabled = indexer.Enabled,
        };
    }
}
