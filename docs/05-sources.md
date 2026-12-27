# Sources

Fifteen entries ship in `src/.../sources.json`: five name sources and ten indexers. The build
writes them into the assembly (`docs/01-plugin.md` § Where it lives on disk), and on top of them the
owner may add their own indexers and their own private trackers.

**Two ship switched off**: YTS, which is films and out of scope, and EZTV latest, whose API takes a
search parameter and ignores it. Thirteen are asked.

**The two are not the same thing and this document does not use one word for both.** A name source
answers what a release is called; an indexer answers who is serving it. `SourceRole` decides which
from the kind and the presence of a search address, and known failure **A2** is what happened when
they were confused — a feed was put in the search set and asked a question per episode, forty
identical requests a cycle. This page used to open by calling all fifteen "sources", and by naming
two different totals three lines apart.

**The name sources are PreDB, srrDB, PreDB.net and SceneSource, for a show and for an anime alike.
Five entries: srrDB ships as its feed and, separately, its search API.** The owner's rule of
10 September 2026, with PreDB.net added and Nyaa named an indexer on 15 September 2026
(`docs/specs/release-names.md`). Everything else in the catalogue is an
indexer, EZTV included: its endpoint answers rows carrying a magnet, a hash, a seed count and a
size, which is what an indexer answers and not what a scene database does. It was counted a feed
until then, and 3,149 of its file names — a quarter of the owner's whole name pool — went in as
release names, spelled `Somebody.Knows.Something.S01E04.XviD-AFG[EZTVx.to].avi` with the site's tag
inside and the extension still on the end.

Thirteen are asked. YTS ships switched off because films are out of scope, and EZTV latest because
its API ignores the search term: measured 11 September 2026, it answered every question for every
episode with the same hundred newest torrents of every show, so it counted as having answered and
was asked the same thing over and over. The owner's decision; the EZTV site, which searches, stays. All of them were measured
working end to end on 13 August 2026 — each answered a real release name and produced a route to a
torrent. The traps below are what that took.

**Every source is on unless the owner switches it off.** The Sources page draws a switch for each
under Show advanced, and `DisabledDefaultSources` records the ones that are off — see
`docs/08-ui.md` § Sources. A shipped source is never editable: its address and reader are this
plugin's, tested against a capture.

## Roles

| Role | Answers | Asked with |
| --- | --- | --- |
| **Feed** | what was released recently | nothing — read whole, every one at once at the start of every run. A feed answers any question with the newest N posts |
| **Name database** | what a release is called | `Show SxxEyy` and nothing else, for an episode no feed named; answers names, never torrents |
| **Indexer** | who is serving a named release | the **full release name** letter for letter, then without its punctuation when that found nothing; answers rows, some with hashes |

A feed with a search address is both a feed and a name database. `SourceRole` is decided from `kind`
and the presence of `searchUrl`, and nothing else guesses.

## How a run uses the name sources

`Core/Pipeline/NameSources.cs`, `docs/specs/release-names.md` and `run.md`. Nothing is kept between
runs — the name pool is gone (migration `014`).

1. Every feed is read at once, before any episode is worked on. A feed name is taken for an episode
   being searched for when it names that show, that season and that episode (`EpisodeNaming`): the
   show's title with its words run together, or leading the name with only a year or a country after
   it. A season pack, a run of episodes, an absolute-numbered anime post and a film name no episode.
2. An episode no feed named is looked up in every name source's search at once, asked `Show SxxEyy` —
   no quality, no year, no absolute number. What the search answers for another episode is left.
3. Since 14 October 2026 (GitHub issue #1), a season with two or more episodes being searched for takes
   the feed names that are a pack of that season (`EpisodeNaming.NamesSeason`), and with none is looked up
   in every name source's search asked `Show Sxx`; only that season's packs are kept from the answer
   (`docs/04-domain.md` § Season packs).
4. A feed or a search that fails gives nothing that run; the others are read all the same.

**Measured on 14 October 2026**, saved as `tests/fixtures/names-*-search-adolescence-s01.*` (SceneSource's as
`scenesource-posts-search-adolescence-s01.json`, asked of its WordPress address on 27 December 2026): asked
`Adolescence S01`, SceneSource answered with FLUX's 1080p pack and nothing else, srrDB with two
HiggsBoson DIRFIX packs among the season's single episodes, and PreDB and PreDB.net with single episodes
only. Asked the same that day for Silo S02, Dark Matter S01, The Bear S03 and Slow Horses S04, srrDB and
PreDB.net named no pack at all; the packs SceneSource carries are P2P groups' (FLUX, TBN).

**Measured on 15 September 2026** through the plugin's own fetch, and saved as `tests/fixtures/names-*`
(SceneSource's as `scenesource-posts-before-2026-09-15.json` and `scenesource-posts-search-silo-s02e01.json`,
asked of its WordPress address on 27 December 2026):
the four feeds answered 40 (PreDB), 100 (srrDB), 20 (PreDB.net) and 40 (SceneSource) items. PreDB, srrDB
and PreDB.net carry largely the same scene posts, and srrDB's feed spells its dashes as `&#45;`, which the reader
turns back into dashes. SceneSource prints names with spaces and often with the episode's title
inside — `Silo S02E01 The Engineer 1080p ATVP WEB-DL DDP5 1 Atmos H264-FLUX` — and carries season packs
such as `Forever Home S01 1080p MY5 WEB-DL AAC2.0 H.264-TBN`. Asked `Silo S02E01`, PreDB answered 21
names, srrDB 21, PreDB.net 20 and SceneSource 1, every one of them for that episode.

## The shipped catalogue

| Source | Kind | Reader | Query | Gated | Prio | Interval | Role |
| --- | --- | --- | --- | --- | ---: | ---: | --- |
| PreDB | `rss` | — | words | no | 20 | 60s | feed + names |
| srrDB | `rss` | — | words | no | 20 | 60s | feed |
| srrDB search | `srrdb` | — | slug | no | 20 | 15s | names |
| PreDB.net | `rss` | — | words | no | 20 | 15s | feed + names |
| SceneSource | `wp-posts` | — | words | no | 20 | 60s | feed + names |
| EZTV latest | `eztv-api` | — | words | no | 30 | 60s | indexer — **switched off** |
| The Pirate Bay | `apibay` | — | words | no | 45 | 5s | indexer |
| 1337x | `site` | `1337x` | words | **yes** | 40 | 15s | indexer |
| LimeTorrents | `site` | generic | words | no | 35 | 15s | indexer, first choice 3 |
| TorrentBay | `site` | `torrentbay` | words | **yes** | 60 | 15s | indexer, first choice 2 |
| EZTV | `site` | `eztv` | words | **yes** | 30 | 15s | indexer |
| TorrentGalaxy | `site` | `torrentgalaxy` | **spaced** | no | 30 | 15s | indexer |
| TorrentDownloads | `site` | `torrentdownloads` | words | **yes** | 25 | 15s | indexer |
| Nyaa | `torrent-rss` | — | words | no | **70** | 15s | indexer, **anime libraries only**, first choice 1 |
| YTS | `yts` | — | words | no | 20 | 15s | films — **off** |

*Prio* is the `priority` each entry still carries in `sources.json`. Since 15 September 2026 it
decides no winner: seeders and a site's rating decide nothing, and the first-choice order is
`firstChoice` (§ How a run asks the indexers, `docs/specs/indexer-search.md`).

```
PreDB            https://predb.me/?rss=1
                 https://predb.me/?search={query}&rss=1
srrDB            https://www.srrdb.com/feed/srrs
srrDB search     https://api.srrdb.com/v1/search/{query}
SceneSource      https://www.scnsrc.me/wp-json/wp/v2/posts?per_page=40
                 https://www.scnsrc.me/wp-json/wp/v2/posts?search={query}&per_page=40
EZTV latest      https://eztv.re/api/get-torrents?limit=100&search={query}
The Pirate Bay   https://apibay.org/q.php?q={query}&cat=
1337x            https://www.1337x.to/sort-category-search/{query}/TV/time/desc/1/
LimeTorrents     https://www.limetorrents.fun/search/all/{query}/
TorrentBay       https://extranet.torrentbay.st/browse/?q={query}&sort=seeders&order=desc
EZTV             https://eztvx.to/search/{query}
TorrentGalaxy    https://torrentgalaxy.one/get-posts/keywords:{query}/
TorrentDownloads https://www.torrentdownloads.pro/search/?search={query}
Nyaa             https://nyaa.si/?page=rss&q={query}
YTS              https://yts.gg/api/v2/list_movies.json?query_term={query}
```

Every shipped host is declared in `plugin.json` under `capabilities.network.hosts`. A host the
server has not permitted refuses instantly and reads exactly like a site with nothing to offer. A
test keeps the two lists in agreement in both directions.

## The owner's own sources

A manifest cannot know a host the owner types in, so those are requested at runtime through
`IPluginGrants.RequestAsync(NetworkHost, host, reason, ct)` and the plugin says out loud which hosts
it is waiting on.

**Own indexers.** Name, address with `{query}`, kind (`torznab` or `site`), priority, minimum
interval, optional API key, enabled. Validated on save: the address must be absolute and contain the
placeholder. The API key is stored through `IPluginSecretStore` and never rendered. The owner writes
`{apikey}` in the address where the key goes, in the query or in the path, and the key is put there as the
request is sent: see point 10 of **Fetching**.

**Own private trackers.** Host and announce URL with passkey. The passkey is a secret: stored
through `IPluginSecretStore`, never rendered, never logged, never in an error message, never in the
activity journal. A torrent whose metadata says `private` announces only to its own tracker, with
DHT, peer exchange and local discovery disabled for that torrent.

An owner-configured source with the same name as a shipped one replaces it. A shipped source named
in `DisabledDefaultSources` is dropped.

## Query styles

| Style | Sends | For |
| --- | --- | --- |
| `words` | punctuation to spaces, joined with `+` | the default |
| `spaced` | punctuation to spaces, joined with `%20` | a site searching from its **path**, where a plus is a plus |
| `slug` | lowercase, everything else to a single dash | a site whose search *is* the path segment |
| `verbatim` | as given | an endpoint matching a string rather than tokenising |

`spaced` versus `words` is declared per site and cannot be derived: TorrentGalaxy and 1337x both
search from their path and want opposite things.

## Per-site readers

**1337x** (gated) — category-scoped address only; a plain search with dots returns their error page,
which says "No results were returned" and is not an error. No magnet on the listing: the row carries
its own page address.

**EZTV** (gated; also `eztv-api` as a feed) — appends its own tag to every title; strip it or nothing
matches. Measured `[eztv.re]` on 13 August 2026 and **`[eztv]`** on 14 August 2026, so the reader
strips both: a site that has changed this once will change it again. The listing carries **no magnet**
— the links sit behind a POST form — so the row's own page is the route, as with 1337x. The API form
is JSON and must not be read as HTML.

**KickassTorrents was removed on 22 August 2026**, on the owner's decision, and its host is out of
the manifest with it. Asked a full release name that day it answered with no listing at all, and the
one magnet anywhere on the page belonged to a wallpaper pack — so the only thing it could contribute
was a stranger's torrent wearing the page's own title. The reader's fallback for that shape, which no
capture had ever demonstrated, is what would have handed it over. Nothing here reads that site any
more.

**TorrentBay** (gated) — publishes **neither a magnet nor a hash**, on the listing or on a row's own
page. Both carry a button and an id, and nothing else. The magnet comes from a **signed POST** to
`/ajax/getSearchMagnet.php`, sent over plain HTTP in the session the listing was read in — never from
a browser tab, see `docs/07-solver.md` § The signed POST:

```
torrent_id  the row's data-id, off .search-magnet-btn
hash        empty — the button carries none and the site's script posts it anyway
name        empty — the same
timestamp   unix seconds, now
hmac        SHA-256 over "{torrent_id}|{timestamp}|{pageToken}", lower-case hex
sessid      the content of <meta name="csrf-token">
```

`pageToken` is `window.searchPageToken`, declared inline on the search page; the detail page declares
`window.pageToken` instead and the same session. Both belong to the page they were read from, so they
travel with the row and a token from another page is refused. The answer is
`{"success":true,"url":"magnet:?…"}`, and a refusal has the same shape — reading one as an address
hands the client something that is not a torrent.

This is the reason the source could not simply be dropped. It sorts by seeders and publishes honest
counts, so its rows outranked every other site's: while the request was unwritten its copy was chosen,
followed, found to name no torrent, and the episode was reported as though nobody were serving it.
Since 15 September 2026 seeders rank nothing, and TorrentBay is a first-choice indexer
(`docs/specs/indexer-search.md`).
Fifty rows to a page and it answers more, so `pageParameter` is `page` and three pages are read.

`[GeneratedRegex]` was measured returning zero matches here where the identical inline expression
returned fifty

**TorrentGalaxy** — `torrentgalaxy.one`; query style `spaced`. No magnet and no hash on the listing:
the dozen forty-character hex strings are element ids. Title from the anchor's `title` attribute —
the text is split across spans and joining the nodes glues words together. Seeders sit behind
`title="Seeders/Leechers"`, two tags away from the bracket.

**It asks for a cookie before it searches.** Measured on 27 December 2026: every search was answered
by a 374-byte page, `Searching...`, whose script sets `tgok=1` and reloads. The reader saw nought
rows in it and nothing failed, so the indexer was silently dead. Sent with `Cookie: tgok=1` the same
address answers 200 with the listing (489,877 bytes). The catalogue carries that cookie (`cookie` in
`sources.json`), and a page that sets a cookie and reloads instead of listing anything is now a failed
source, said on the Sources page.

**TorrentDownloads** — the first link is an advert for another site carrying the same terms. Match
rows on the numeric id every real release has in its address. Seeders and leechers are two bare
spans in that order followed by the size. Gated since 27 December 2026, when every plain request to it
was answered with a challenge (403, `Cf-Mitigated: challenge`): unmarked, each question cost a
refused request first.

**TorrentFunk was removed on 22 August 2026**, on the owner's decision, and its host is out of the
manifest with it. It answered nothing for the episodes of the owner's own library while every other
site answered plenty. Nothing here reads that site any more.

**Torrentz2 was removed on 15 October 2026**, on the owner's decision, and its host is out of the
manifest with it. `torrentz2.nz` no longer exists: DNS answered NXDOMAIN on 15 October 2026, asked of
1.1.1.1 and of 8.8.8.8, and the plugin on the owner's server reported "No such host is known" for it at
03:09Z that day. It last answered on 28 September 2026 (the Wayback Machine, HTTP 200), and the last
page captured from it is of 17 September 2026. Its entry, its reader and every capture of it went with
it; nothing here reads that site any more.

**LimeTorrents** — a hashed `.torrent` link on the listing; the generic reader handles it. It moved from
`limetorrents.lol` to `limetorrents.fun`, found on 16 September 2026: the old address answers 301 to the
new one, and the manifest permits only the hosts it names, so until the catalogue and the manifest moved
with it the indexer answered nothing. The page on the new address is the same shape
(`tests/fixtures/limetorrents-fun.html`).

**The Pirate Bay** — JSON at apibay; the website is a JavaScript shell with no results in it.
Rate-limits hard under a burst.

**Nyaa** — an indexer in XML; every item links a real torrent. For anime it is often the only source
that has the release. Like every indexer it is asked only for release names a name source gave; the
absolute form it was also asked with until 15 September 2026 is not searched for
(`docs/specs/release-names.md`).

It is the one source with a **library scope**: `"libraries": [ "anime" ]` in `sources.json`. A source
that names no library is asked about all of them, so the field switches nothing off by omission. A
television search does not ask Nyaa at all — a paced request per episode spent on a site carrying
almost no television is a request taken from the sources that would have answered.

**It is the first first-choice indexer for an anime**, which is what "ranked first for an anime show"
means: for anime it is often the only site with the release, so it is asked first, and of torrents
found on the same number of indexers the one Nyaa found wins over one found only on TorrentBay or
LimeTorrents (`docs/specs/indexer-search.md`). Until 15 September 2026 its priority above every
general indexer's said this; priority decides no winner now. For television it never comes up,
because it is not asked.

**srrDB / srrDB search** — name databases. `api.srrdb.com/v1/search/{query}` answers JSON with
`resultsCount` and `results[].release`. A show with no scene releases honestly answers zero; that is
not a broken reader.

**PreDB** — name database with an RSS search, paced at sixty seconds. `predb.me` answers a plain
`curl` with an empty feed but answers the plugin; do not conclude it is dead from a shell test.

**SceneSource** — read from the site's own WordPress address, over plain HTTP. Measured on
27 December 2026: the RSS feed, `/feed/` and `/feed/?s={query}`, answers every plain request with a
challenge (403, `Cf-Mitigated: challenge`), and `/wp-json/wp/v2/posts` answered 200 `application/json`
six times out of six with twenty seconds between them. The answer is a list of posts, one a release:
the name is `title.rendered`, written with spaces and HTML-encoded, and the date is `date_gmt`.
Some titles are encoded twice (`Timoth&amp;eacute;e`), so a reader decodes a title twice and no more.
**Do not add `_fields=`**: with it the same address was challenged three times out of three. Anything
that is not a list of posts is a failed source, not nought names. It is the one name source that also
names releases that are not scene releases.

**It does have a search, and this document once said it did not.** 0.3.4 put SceneSource's *feed*
address in the search set and asked it forty times a cycle, once per episode, getting the same
newest-posts answer every time. The lesson taken from that was "it has no search". The lesson was
"search the search address, once per show" — the fault was the address, not the site. With
SceneSource read only for what is new, a show that aired last week was left to srrDB's archive, which
answers with years of foreign and 2160p releases, and the page read as a plugin working hard and
finding nothing. Since 15 September 2026 the search address is asked `Show SxxEyy` for an episode no
feed named (§ How a run uses the name sources).

**The search is loose.** Asked `12 12 12 S01E08` on 27 December 2026 it answered
`12 12 12 S01E08 1080p WEB h264-ETHEL` first and then 39 other shows' `S01E08` posts. Those name
another show and are left out, as for any search.

## Fetching

1. A **gated** host goes straight to the browser.
   A source whose catalogue entry carries a `cookie` has it sent on every plain request to its hosts,
   in one `Cookie` header with a clearance where there is one (TorrentGalaxy, 27 December 2026).
2. Everything else tries plain HTTP first, through the host gate.
3. A challenge is solved and the question asked again — twice at most, each after a fresh solve. A
   host that does not answer is asked a second time. Still nothing, and the site is left out of the rest
   of the run: the indexer round asks it nothing more, a name source gives no names in it, and the
   Sources page carries the reason (`docs/specs/run.md`).
4. A JSON or XML endpoint fetched through the browser is re-fetched **inside the page** so the body
   is the body, not Chrome's viewer for it.
5. Gating is a property of an **address**, not a site: PreDB answers its feed over plain HTTP and
   puts its search behind a challenge.
6. **A plain request names a Chrome of its day** (`Hosting/BrowserAgent.cs`). The user agent was a
   constant, Chrome 131, from late 2024. Measured on 27 December 2026 with the plugin's own client:
   SceneSource's JSON address and PreDB's feed answer Chrome 147 and older with a challenge and Chrome 153
   and newer plainly; the Chrome of that day was 159. So the version follows the date, four weeks a version
   from 12 November 2024 (158 that day), and is set on every request. A clearance still goes under the
   agent it was issued to, alone.
7. **An unmarked address the browser reads without a challenge is read through the browser.** The solve
   leaves no cookie to replay there, and until 0.8.7 that was reported as "did not clear" (SceneSource on
   the owner's server, 27 December 2026).
8. **A redirect is followed by the fetch, never by the client** (27 December 2026). The `Cookie` header is
   set by hand for one host, and a client that follows by itself takes it to whichever host the answer
   names. At most five are followed, for 301, 302, 303, 307 and 308, and never from https to plain http.
   Each hop is a request in its own right: its host must be permitted, it goes through that host's gate,
   and it carries that host's cookie, clearance and user agent and no other. A hop to a host that is not
   permitted fails the source and names both hosts. A posted form (TorrentBay's signed request) is not sent
   on at all.
9. **An address that carries a key is never opened in a browser** (27 December 2026). The browser keeps a
   profile and the profile keeps its history. An address that the blanking rule below would change is not
   handed to the solver or read through a page: where it answers with a challenge, the source fails and
   says why. A user name and password in front of the host count as a key, and so does the place of an own
   indexer's stored key (point 10), wherever in the address it is. A key the owner typed into the path
   itself cannot be told from any other part of the path, so the rule does not see that one: a key belongs
   in the secret store, with `{apikey}` where it goes.
10. **An own indexer's API key is put into the request and into nothing else** (27 December 2026). Until
   0.8.8 nothing put it anywhere: `{apikey}` was documented, the key was stored, the Sources page said
   "set", and the request went out with the placeholder in it, so an own indexer that needs a key never
   answered. From the catalogue on, the address carries a stand-in that names the indexer
   (`IndexerKeys.StandInFor`), and the fetch reads the keys from the secret store once for a stage of a
   run and writes a key into the request only. So a failure, the journal, a page and the log are written
   from an address the key was never in. An indexer whose address has a place for a key and none is stored
   is not asked, and says so.
   - **A key goes to its own indexer's host and to no other**, and never over plain http for an indexer
     whose address is https. A stand-in is only letters and an indexer's id can be guessed, so anybody can
     write one: a name source in a release name, a site in a link or a redirect. Filled wherever it stood,
     the owner's key would have gone to whichever site was asked for that name. A stand-in at another host
     is sent as written. A redirect to another host does not take the key with it.
   - **A key a site wrote into an address goes out of it at the fetch's door.** A listing and a redirect
     are written from the request the site was sent, so a link can repeat the key, in a path as readily
     as in a parameter. The fetch puts the stand-in in its place before anything is said about the
     address or decided with it, and writes the key back as it is sent to its own host. A key of fewer
     than sixteen characters is taken out only of an address to its own host: to another host it would
     not be written back, and a short key can be part of a word. Two indexers with one key between them,
     or written down under one id, are each asked with it at their own host.

Every error names the address it failed on, with anything matching
`api_?key|apikey|passkey|token|secret|rss_?key` blanked out, and without any user name and password. A line
of the log follows the same two rules for every address in it, in a sentence or in an exception's message.

## How a run asks the indexers

`Core/Pipeline/IndexerRound.cs`, `docs/specs/indexer-search.md`. One wish group of release names at a
time, most wishes first.

1. **First-choice indexers one after another, then the rest together.** `firstChoice` in
   `sources.json`: Nyaa 1, TorrentBay 2, LimeTorrents 3. Nyaa serves only anime, so a show asks
   TorrentBay then LimeTorrents, and an anime Nyaa, TorrentBay, LimeTorrents. Every enabled indexer is
   asked; a result on a first-choice indexer does not end the round.
2. **Each name exactly, then without punctuation** where the exact name found nothing. A question
   already asked of an indexer this run is not asked again.
3. **A row counts only when its title is the name** — `TitleMatcher.Release`: letters and digits in
   order, with case, punctuation and the site's tag (`[TGx]`, a trailing `EZTV`, `[EZTVx.to].mkv`) set
   aside. A row is not judged against the show's settings.
4. **A counting row with no hash has its own page read for one** (or TorrentBay's signed request).
   Most indexers print no hash on a listing, and a row without one cannot be merged or counted. Only
   rows whose title is the name are read, one or two an indexer — C3 still holds.
5. **Merged by hash**, every tracker of every row on the one torrent. A row whose torrent cannot be
   read takes no part.
6. **The winner** is on the most indexers; level, the one found first — which is a first-choice
   indexer's find, and Nyaa's for an anime. A release or hash still refused takes no part. Only the
   winner is offered, and the next in order only when the winner cannot be offered. Seeders and a
   site's rating decide nothing.

**Measured on 15 September 2026**, `tests/fixtures/round-*`: `Silo.S02E01.1080p.WEB.H264-SuccessfulCrab`
was posted twice. The TGx upload (`87D8…`) is on LimeTorrents and The Pirate Bay with its hash, and on
1337x, TorrentGalaxy and TorrentDownloads behind the row's page — five indexers. The EZTV upload
(`41B0…`) is on The Pirate Bay and TorrentGalaxy — two; EZTV's own page for it answered 451. The Pirate
Bay lists the TGx upload first and TorrentGalaxy the EZTV upload first. On the day Torrentz2 listed both
as well, and two more uploads of the name on it alone, which made six and three; it was removed on
15 October 2026 (§ Per-site readers) and its captures with it. TorrentGalaxy answers the exact name with nothing
and the name as words with the release. Nyaa had nothing for the scene anime name
`Solo.Leveling.S02E01.1080p.WEB.H264-SKYANiME`; TorrentBay had it. **The capture tool's check of TorrentBay's signed request
failed with `Failed to fetch`**, sent after the browser had closed the tab that loaded the page — step 0
of `S13-08`, because TorrentBay is a first-choice indexer.

## The health tool

`tools/SourceHealth` walks every enabled source through the real chain — same catalogue, same fetch,
same reader — with a real release name in and a magnet out. It writes `health/report.md` and the page
each source returned.

A source is flagged when it does not answer, offers no route to a torrent, returns far fewer rows
than last time, or — the case it exists for — when **the page is covered in torrents and the reader
saw none of them**. It distinguishes that from a site that honestly has nothing by counting
release-shaped **names** in the body: six of the fifteen entries answer JSON or XML with no anchor and no
magnet anywhere in them, so a count of links would report every one of those as having nothing on
the day its reader broke. A name is release-shaped when it carries a resolution, a codec or a
source — never the episode number, which is in the term that was searched for and so appears on
every page that echoes the question back.

A route to a torrent is a magnet, an info hash **or the row's own page**. No shipped indexer
publishes a magnet on its listing, so insisting on one would flag all of them.

It clears the captured body between sources, and a source that rate-limits us is asked once more
after a wait rather than recorded as broken.

**Later, not now:** repairing a reader whose site changed is manual — the tool reports it, a fresh
capture is taken, the reader is fixed. Automating that repair is worth doing and is deliberately out
of scope for 0.4.0.
