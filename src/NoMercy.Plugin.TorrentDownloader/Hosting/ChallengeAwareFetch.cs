using System.Net;
using NoMercy.Plugin.TorrentDownloader.Core.Sources;
using NoMercy.PluginSdk.Abstractions;

namespace NoMercy.Plugin.TorrentDownloader.Hosting;

/// <summary>
/// The fetch every stage uses: the grant, the gate, plain HTTP, and the browser
/// when there is no other way.
/// </summary>
/// <remarks>
/// The order is from docs/05-sources.md § Fetching, and each step of it is
/// there because doing it in another order was measured costing something: a
/// gated host tried over HTTP first is a guaranteed refusal before every fetch;
/// a host we have no permission for tried at all is a refusal that reads like
/// the site's.
/// </remarks>
public sealed class ChallengeAwareFetch(
    HttpClient http,
    HostGate gate,
    IPluginGrants grants,
    ClearanceStore clearances,
    IChallengeSolver? solver = null,
    IPageSource? pages = null,
    string? browserOff = null,
    TimeProvider? time = null,
    IndexerKeys? keys = null) : IFetch, ISessionPost
{
    /// <summary>
    /// A form posted the way a page is read: granted, through the host's gate, with the clearance.
    /// </summary>
    /// <remarks>
    /// The signed request TorrentBay names its torrents to — see <see cref="ISessionPost"/> for why it goes
    /// over HTTP. Sent as the page's own script sends it, and in the same client the listing was read with,
    /// so the session the page's tokens belong to travels with it. Null for anything that is not an answer:
    /// no grant, a challenge, a refusal, a host that did not answer.
    /// </remarks>
    public async Task<string?> PostAsync(Uri url, string formBody, CancellationToken ct)
    {
        string host = url.Host;

        if (!await grants.HasAsync(PluginGrantKind.NetworkHost, host, ct))
        {
            gate.NotPermitted(host);

            return null;
        }

        return await gate.RunAsync(host, async token => await Posting(url, host, formBody, token), ct);
    }

    private async Task<string?> Posting(Uri url, string host, string formBody, CancellationToken ct)
    {
        try
        {
            using HttpRequestMessage request = new(HttpMethod.Post, url)
            {
                Content = new StringContent(formBody, System.Text.Encoding.UTF8, "application/x-www-form-urlencoded"),
            };

            request.Headers.TryAddWithoutValidation("X-Requested-With", "XMLHttpRequest");

            Dress(request, host);

            using HttpResponseMessage response = await http.SendAsync(request, ct);
            string body = await response.Content.ReadAsStringAsync(ct);

            if (CloudflareChallenge.IsChallenge(response, body))
            {
                clearances.Spend(host);

                return null;
            }

            if (IsRateLimited(response.StatusCode))
            {
                gate.Refused(host);

                return null;
            }

            return response.IsSuccessStatusCode ? body : null;
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException && !ct.IsCancellationRequested)
        {
            return null;
        }
    }

    /// <summary>
    /// The body of the last fetch, whatever came of it.
    /// </summary>
    /// <remarks>
    /// For the health tool, which reports the page a source returned so a
    /// broken reader can be repaired from it. <strong>Cleared by the caller</strong>
    /// between sources: 0.3.4's health check attributed one source's page to
    /// another because whoever held it never let go.
    /// </remarks>
    public string? LastBody { get; set; }

    public async Task<FetchResult> GetAsync(Uri address, bool gated, CancellationToken ct)
    {
        // A key a site wrote into this address — a link in a listing, read from the request it was sent —
        // goes out of it here, before anything is said about the address or decided with it. It is written
        // back as the request is sent, and only to its own indexer's host (IndexerKeys).
        address = (await Keys(ct)).Hidden(address);

        string host = address.Host;

        if (!await grants.HasAsync(PluginGrantKind.NetworkHost, host, ct))
        {
            // Not an attempt, and not the site's fault. The gate is told so it
            // does not treat our own missing permission as the host misbehaving.
            gate.NotPermitted(host);

            return FetchResult.Failed(FetchFailure.For(
                FetchOutcome.NotPermitted,
                address,
                $"The server has not granted access to {host}, so it was not asked."));
        }

        if (gated)
        {
            return await Gated(address, ct);
        }

        Answer first = await Twice(address, ct);

        if (first.Result.Failure?.Outcome != FetchOutcome.Challenged)
        {
            return first.Result;
        }

        // A challenge on an address nobody marked, solved and tried again.
        if (solver is null)
        {
            return first.Result;
        }

        if (KeptFromTheBrowser(first.At) is FetchResult keyed)
        {
            return keyed;
        }

        if (browserOff is not null)
        {
            return NoBrowserFailure(first.At, first.At.Host);
        }

        return await SolvedAndTried(address, first.At, ct);
    }

    /// <summary>
    /// The words every skip for want of a browser carries, after the host's name.
    /// </summary>
    /// <remarks>
    /// The Sources page knows a kept skip by them, and shows it in a few words: the whole sentence carries the
    /// instruction of the moment and the address, which is right for that run's journal and a wall of text on a
    /// page of thirteen sources.
    /// </remarks>
    public const string SkippedForWantOfABrowser = " is behind a challenge and was skipped";

    /// <summary>How many times a challenge is solved again for one question.</summary>
    /// <remarks>
    /// <c>docs/specs/run.md</c>, the owner's rule of 15 September 2026: a question to a site that stays
    /// behind a challenge is asked at most twice, each time after the challenge is solved again. It was once,
    /// and a site whose clearance simply took a second go was left unread.
    /// </remarks>
    public const int Solves = 2;

    /// <summary>How many redirects one request is followed through.</summary>
    private const int Redirects = 5;

    /// <summary>What a request came to, and the address that said so: the last one a redirect led to.</summary>
    private sealed record Answer(FetchResult Result, Uri At);

    /// <summary>One request's answer: a result, or the address it sends the request on to.</summary>
    private sealed record Reply(FetchResult? Result, Uri? Next = null);

    /// <summary>
    /// The challenge solved and the question asked again — twice at most — or the reason it could not be.
    /// </summary>
    /// <remarks>
    /// <paramref name="challenged"/> is the address that put the challenge up, which after a redirect is not
    /// the one asked. The browser is given that one and the clearance is kept for its host; the question is
    /// asked again from the start.
    /// </remarks>
    private async Task<FetchResult> SolvedAndTried(Uri address, Uri challenged, CancellationToken ct)
    {
        for (int solve = 0; solve < Solves; solve++)
        {
            if (KeptFromTheBrowser(challenged) is FetchResult keyed)
            {
                return keyed;
            }

            Clearance? clearance = await solver!.SolveAsync(challenged, ct);

            if (clearance is null)
            {
                // No cookie to replay. That is a challenge that did not clear, and it is also a page the
                // browser was simply shown: SceneSource's JSON address answered a plain request with a
                // challenge and the browser with the page (the owner's server, 27 December 2026). So the page
                // is asked of the browser, as a marked address's is, and its failure is the sentence.
                return await ThroughBrowser(challenged, ct, "This address answered with a challenge");
            }

            clearances.Keep(challenged.Host, clearance);

            Answer tried = await Twice(address, ct);

            if (tried.Result.Failure?.Outcome != FetchOutcome.Challenged)
            {
                return tried.Result;
            }

            challenged = tried.At;
        }

        // Not a third go. A challenge still there after it was solved twice is a site this plugin cannot read
        // this run, which is a different sentence from the site refusing us.
        return StillChallenged(challenged);
    }

    private FetchResult StillChallenged(Uri at)
    {
        clearances.Spend(at.Host);

        return FetchResult.Failed(FetchFailure.For(
            FetchOutcome.Challenged,
            at,
            $"{at.Host} was still behind a challenge after it was solved twice, so this plugin could not read it."));
    }

    /// <summary>
    /// The failure for an address that carries a key, or null for an address the browser may be given.
    /// </summary>
    /// <remarks>
    /// The browser keeps its profile, and the profile keeps its history: an owner's indexer address with
    /// <c>apikey=</c> in it would be written to disk there. What counts as a key is what
    /// <see cref="Addresses.Redact"/> blanks, so the two cannot disagree, and the place an own indexer's
    /// stored key goes (<see cref="IndexerKeys"/>), wherever in the address that is.
    /// </remarks>
    private static FetchResult? KeptFromTheBrowser(Uri address)
    {
        return Addresses.Redact(address) == address.ToString() && !IndexerKeys.HasAPlaceForAKey(address)
            ? null
            : FetchResult.Failed(FetchFailure.For(
                FetchOutcome.Challenged,
                address,
                $"{address.Host} answered with a challenge, and its address carries a key, so it is not opened in a browser."));
    }

    /// <summary>
    /// A plain request, and a second one when the host did not answer the first.
    /// </summary>
    /// <remarks>
    /// <c>run.md</c>: a question to a site that does not answer is asked at most twice. A host that answers
    /// — even with a refusal or a challenge — has answered, and is not asked again here.
    /// </remarks>
    private async Task<Answer> Twice(Uri address, CancellationToken ct)
    {
        Answer first = await Plain(address, ct);

        return first.Result.Failure?.Outcome == FetchOutcome.Unreachable
            ? await Plain(address, ct)
            : first;
    }

    /// <summary>
    /// A host the catalogue says puts up a challenge.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <strong>The browser is for solving the challenge and nothing else.</strong>
    /// The owner's decision of 11 September 2026, after watching ten Chrome
    /// processes sit on their server. A clearance cookie travels on an ordinary
    /// request, so once one is in hand every page of that host is read over
    /// plain HTTP and no browser is needed at all.
    /// </para>
    /// <para>
    /// <strong>What this replaces.</strong> A gated address went straight to
    /// the browser, every time, and that path stores no clearance — so the
    /// browser was needed again for the very next page, and again for the one
    /// after that, for as long as the plugin ran.
    /// </para>
    /// <para>
    /// The browser is still the last resort, because some hosts clear without
    /// issuing a cookie: there is then nothing to replay, and the page can only
    /// come from the tab that cleared it.
    /// </para>
    /// </remarks>
    private async Task<FetchResult> Gated(Uri address, CancellationToken ct)
    {
        Uri challenged = address;

        if (clearances.For(address.Host) is not null)
        {
            Answer kept = await Twice(address, ct);

            if (kept.Result.Failure?.Outcome != FetchOutcome.Challenged)
            {
                return kept.Result;
            }

            // It was good and is not any more. Spent rather than kept and
            // retried: a clearance that no longer clears is a clearance to
            // throw away.
            challenged = kept.At;
            clearances.Spend(challenged.Host);
        }

        if (KeptFromTheBrowser(challenged) is FetchResult keyed)
        {
            return keyed;
        }

        // Skipped here, before any solve is tried: with the browser off, every solve is a start that is
        // refused, and each of them cost the owner a log line for a source that could not have answered.
        // After the clearance above, because a host that cleared earlier needs no browser to be read.
        if (browserOff is not null)
        {
            return NoBrowserFailure(challenged, challenged.Host);
        }

        if (solver is not null)
        {
            for (int solve = 0; solve < Solves; solve++)
            {
                if (KeptFromTheBrowser(challenged) is FetchResult sentOn)
                {
                    return sentOn;
                }

                Clearance? earned = await solver.SolveAsync(challenged, ct);

                if (earned is null)
                {
                    // Cleared without a cookie to replay: the page can only come from the tab that cleared it.
                    return await ThroughBrowser(challenged, ct, "This address is behind a challenge");
                }

                clearances.Keep(challenged.Host, earned);

                Answer after = await Twice(address, ct);

                if (after.Result.Failure?.Outcome != FetchOutcome.Challenged)
                {
                    return after.Result;
                }

                challenged = after.At;
            }

            return StillChallenged(challenged);
        }

        return await ThroughBrowser(challenged, ct, "This address is behind a challenge");
    }

    /// <summary>
    /// A source behind a challenge, skipped because this machine cannot run a browser.
    /// </summary>
    /// <remarks>
    /// The plugin's own gap, in the sentence the Sources page shows, so the owner can act on it and does not
    /// read it as the site refusing us.
    /// </remarks>
    private FetchResult NoBrowserFailure(Uri address, string host)
    {
        return FetchResult.Failed(FetchFailure.For(
            FetchOutcome.NoBrowser,
            address,
            $"{host}{SkippedForWantOfABrowser}. {browserOff}"));
    }

    private async Task<FetchResult> ThroughBrowser(Uri address, CancellationToken ct, string why)
    {
        if (pages is null)
        {
            return FetchResult.Failed(FetchFailure.For(
                FetchOutcome.NoBrowser,
                address,
                // Named as the plugin's own gap, because it is one. The owner
                // can act on "this needs a browser" and cannot act on "the site
                // refused us".
                $"{why} and no browser is available, so it was not read."));
        }

        string? body = await pages.GetPageAsync(address, ct);

        LastBody = body;

        return body is null
            ? FetchResult.Failed(FetchFailure.For(
                FetchOutcome.Challenged,
                address,
                $"{why} and the browser could not get past it."))
            : FetchResult.Fetched(body);
    }

    /// <summary>
    /// A request over plain HTTP, followed through the redirects it is answered with.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Followed here and not by the client. The <c>Cookie</c> header is set by hand for one host, and a
    /// client that follows by itself takes it to whichever host the answer names, without asking whether
    /// that host is permitted.
    /// </para>
    /// <para>
    /// So every hop is a request in its own right: its host's grant, its host's gate, and its host's cookie,
    /// clearance and user agent. Outside the gate of the hop before, or two redirects to one host could each
    /// hold a place the other is waiting for.
    /// </para>
    /// </remarks>
    private async Task<Answer> Plain(Uri address, CancellationToken ct)
    {
        // The address in hand keeps the stand-in throughout, so whatever is said about this request is said
        // without the key.
        IndexerKeys.Held held = await Keys(ct);

        if (held.Missing(address))
        {
            return new(
                FetchResult.Failed(FetchFailure.For(
                    FetchOutcome.NoKey,
                    address,
                    $"The address of this indexer on {address.Host} has a place for an API key and no API key is stored for it, so it was not asked.")),
                address);
        }

        Uri at = address;

        for (int followed = 0; ; followed++)
        {
            Reply reply = await gate.RunAsync(at.Host, async token => await Send(at, held, at.Host, token), ct);

            if (reply.Next is not Uri next)
            {
                return new(reply.Result!, at);
            }

            if (followed == Redirects)
            {
                return new(
                    FetchResult.Failed(FetchFailure.For(
                        FetchOutcome.Refused,
                        at,
                        $"{at.Host} sent the request on more than {Redirects} times, so this plugin stopped following it.")),
                    at);
            }

            if (!await grants.HasAsync(PluginGrantKind.NetworkHost, next.Host, ct))
            {
                gate.NotPermitted(next.Host);

                return new(
                    FetchResult.Failed(FetchFailure.For(
                        FetchOutcome.NotPermitted,
                        next,
                        $"{at.Host} sent the request on to {next.Host}, which the server has not granted, so it was not asked.")),
                    next);
            }

            at = next;
        }
    }

    /// <summary>
    /// Where a redirect sends the request, or null when the answer is not one this fetch follows.
    /// </summary>
    /// <remarks>
    /// Never from https to plain http, where the cookie would cross the wire in the clear; the client that
    /// used to follow these did not either. An answer not followed is a refusal with its status.
    /// </remarks>
    private static Uri? SentOnTo(HttpResponseMessage response, Uri from)
    {
        if (response.StatusCode is not (HttpStatusCode.MovedPermanently
                or HttpStatusCode.Found
                or HttpStatusCode.SeeOther
                or HttpStatusCode.TemporaryRedirect
                or HttpStatusCode.PermanentRedirect)
            || response.Headers.Location is not Uri location
            || !Uri.TryCreate(from, location, out Uri? next)
            || (next.Scheme != Uri.UriSchemeHttps && next.Scheme != from.Scheme))
        {
            return null;
        }

        return next;
    }

    /// <summary>The owner's own indexers' keys, read once for this fetch.</summary>
    private async Task<IndexerKeys.Held> Keys(CancellationToken ct)
    {
        return keys is null ? IndexerKeys.Held.None : await keys.ReadAsync(ct);
    }

    private async Task<Reply> Send(Uri address, IndexerKeys.Held held, string host, CancellationToken ct)
    {
        try
        {
            // The one place a stored key is written into an address: the request itself, and only when it
            // goes to that key's own indexer's host.
            Uri sent = held.Sent(address);

            using HttpRequestMessage request = new(HttpMethod.Get, sent);

            Dress(request, host);

            using HttpResponseMessage response = await http.SendAsync(request, ct);
            string body = await response.Content.ReadAsStringAsync(ct);

            LastBody = body;

            if (CloudflareChallenge.IsChallenge(response, body))
            {
                // Whatever we were holding did not work, so it is gone. Keeping
                // it turns every later request into the same refusal.
                clearances.Spend(host);

                return new(FetchResult.Failed(FetchFailure.For(
                    FetchOutcome.Challenged,
                    address,
                    $"{host} answered with a challenge.")));
            }

            if (IsRateLimited(response.StatusCode))
            {
                gate.Refused(host);

                return new(FetchResult.Failed(FetchFailure.For(
                    FetchOutcome.RateLimited,
                    address,
                    $"{host} answered {(int)response.StatusCode} and is being asked less often.")));
            }

            // Before the refusal below: a redirect is an answer, and the clearance it was asked with still holds.
            if (SentOnTo(response, sent) is Uri next)
            {
                gate.Succeeded(host);

                // A site writes this address from the request it was sent, so it can repeat the key.
                return new(null, held.Hidden(next));
            }

            if (!response.IsSuccessStatusCode)
            {
                clearances.Spend(host);

                return new(FetchResult.Failed(FetchFailure.For(
                    FetchOutcome.Refused,
                    address,
                    $"{host} answered {(int)response.StatusCode}.")));
            }

            gate.Succeeded(host);

            return new(FetchResult.Fetched(body));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException && !ct.IsCancellationRequested)
        {
            // A cancellation the caller asked for is not a fetch failure, so it
            // is let through; anything else is the host not answering.
            return new(FetchResult.Failed(FetchFailure.For(
                FetchOutcome.Unreachable,
                address,
                $"{host} did not answer: {exception.Message}")));
        }
    }

    /// <summary>What every request to this host carries: its cookies, and what the request calls itself.</summary>
    private void Dress(HttpRequestMessage request, string host)
    {
        if (clearances.CookieHeader(host) is string cookie)
        {
            request.Headers.TryAddWithoutValidation("Cookie", cookie);
        }

        // A clearance goes under the user agent it was issued to, and no other: sending the cookie under
        // another is a refusal that reads like the site changing its mind. Every other request names a
        // Chrome of about today's version (BrowserAgent).
        string agent = clearances.For(host) is { UserAgent: { Length: > 0 } issuedTo }
            ? issuedTo
            : BrowserAgent.For((time ?? TimeProvider.System).GetUtcNow());

        request.Headers.Remove("User-Agent");
        request.Headers.TryAddWithoutValidation("User-Agent", agent);
    }

    private static bool IsRateLimited(HttpStatusCode status)
    {
        return status is HttpStatusCode.TooManyRequests
            or HttpStatusCode.ServiceUnavailable
            or (HttpStatusCode)509;
    }
}
