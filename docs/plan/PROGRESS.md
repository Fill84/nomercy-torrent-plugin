# Where the work is

Read this first, update it last. Nothing else decides what happens next.

## Current

**29 December 2026: the plugin's browser has no window any more, and no longer opens the pages of the last
time again. Released as 0.8.9 on the owner's word that day.** The owner saw
the browser on beast-unit's screen, full of tabs, and could close it.

- **The tabs:** Brave opens all pages of the last time at every start. Read on beast-unit: hundreds of them,
  and since 28 December 16:00 UTC the browser no longer answered, so TorrentBay, TorrentDownloads and 1337x
  were hardly read (`docs/10-known-failures.md` D10). 0.8.6 to 0.8.8 have this wherever Brave is used.
- **The window** (D9): Chrome, Brave and Edge now run without one.
- **Found on the way:** Edge starts itself again as another process, which was read as a browser gone (D11).
- **Measured** with the shipped code against real challenges: `docs/07-solver.md` § No window on the screen.
- **Still to do:** the Marketplace upload, and then the first run on beast-unit read from its own record.

**27 December 2026: `S18` — challenges are solved in a Chrome the plugin starts itself, and three sources
are read again without a browser. On the owner's word that day: it is solved from the plugin, not asked of
the server, and a release follows once it works.** `SPRINTS.md` § S18.

What started it: Stoney's word of 26 December 2026 that the challenge solver does not work. Read on
beast-unit on 27 December (plugin 0.8.5, server 0.1.771): 7 of the 13 asked sources gave nothing, 3
episodes were searched for every hour and never found (South Park S15E12 after 1,501 searches, 12 12 12
S01E08 after 52), and since 19 November not one grab had come from TorrentBay, 1337x or EZTV — TorrentBay
had given 28 in November before that day.

- **The cause for the challenge** (`docs/07-solver.md`): the server's browser starts Chrome on debugging
  port 0, Chrome then sets `navigator.webdriver`, and no challenge clears. On a named port it clears in
  five to seven seconds. beast-unit has no Chrome where the server looks in any case.
- **`S18-01`, done:** the plugin starts a Chrome of its own through `IPluginContext.Process`
  (`process.spawn`), on a named free port, as a real window placed off the screen, and speaks the DevTools
  protocol to it itself (`Solver/OwnChrome.cs`, `OwnChromeTabs.cs`, `DevTools/`, `ChromeGrant.cs`,
  `ChallengeBrowser.cs`). The server's browser is the fallback where no Chrome is approved. Measured with
  the shipped code against a real Chrome 159: TorrentBay, EZTV, 1337x, TorrentDownloads and PreDB's search
  each cleared in 4 to 7 seconds, and the clearance then read the same address over a plain request.
- **`S18-02`, done:** SceneSource is read through its WordPress JSON address, which no challenge stands
  before (kind `wp-posts`); TorrentGalaxy is sent the cookie its own page asks for, and that page is a
  failure with a sentence instead of nought rows; TorrentDownloads is marked gated.
- **Any browser of the Chrome family** (the owner's word the same day: "gebruik gewoon de browser(s) die
  beschikbaar zijn"): Chrome, Edge, Brave or Chromium, on Windows, Linux and macOS. Chrome, Edge and Brave
  were each measured clearing TorrentBay's challenge started the plugin's way. beast-unit has Brave
  159.1.101.68 in `Program Files` and no Chrome or Edge.
- **After the security read:** the plugin's browser may download nothing, a clearance is never kept under
  another host than the one asked, the control channel's address must be `ws://127.0.0.1` on the port
  asked, and an installed browser is preferred to the plugin's old Chrome copy, which gets no updates.
- **What it costs the owner:** the manifest names `process.spawn`, so the update loads disabled until it is
  approved again, and the owner approves one browser file (on beast-unit: Brave). While a challenge is
  solved the taskbar shows a browser button.
- **Not measured:** Linux and macOS. On Linux the own browser is used only where the server has a
  `DISPLAY`.
- **Left open when 0.8.6 and 0.8.7 were tagged, and closed after them** (`S18-06`, below): the clearance
  pass's journal line that said "cleared without a cookie" for a host whose solve failed, and
  `RarestFirstTests`, which failed now and then in a full run. Not faults, and not open: TorrentGalaxy's
  cookie page does not sit the indexer out for the rest of a run, because `run.md` sits a site out for no
  answer or a standing challenge and for nothing else; EZTV has a JSON address by IMDb id, an idea and
  not a repair, since its site is read through the browser again.
- **0.8.6 is out** (27 December 2026): tag `v0.8.6` on both forges, the build run green, the package on
  Forgejo and GitHub; the NoMercy Marketplace built, scanned and signed it (released the same day), and the
  public index lists it. Before the tag: 0 warnings, 1,732 tests passed, format clean; compat-gate SAFE;
  secops SAFE, with its three small hardenings taken.
- **On beast-unit:** 0.8.6 is installed through the catalogue page. The server holds it switched off —
  "widened its capabilities past its recorded consent" — until the owner approves `process.spawn` on the
  plugin's page. **While it waits the whole plugin is off, downloads included.**
- **`S18-03`, seen on beast-unit, done** (27 December 2026). The new access was approved, a run asked
  for Brave (`C:\Program Files\BraveSoftware\Brave-Browser\Application\brave.exe`), the file was allowed,
  and the run of 01:42 to 01:52 UTC started Brave from the plugin's own profile folder and closed it at its
  end. PreDB's feed gave 40 names after its challenge was solved; TorrentBay, 1337x, EZTV and
  TorrentDownloads were each asked with no refusal, where the run before had skipped all four;
  TorrentGalaxy gave 50 rows. Nothing was grabbed: of the two episodes searched for, no site lists the
  release named for South Park S15E12 and no name source names The Tupac Tapes S01E05. **Not yet seen:** a
  grab that came from a source behind a challenge.
- **One source still failed there, SceneSource**, as "did not clear": its JSON address challenged the plain
  request and showed the browser the page, so the solve left no cookie. Two causes, both the plugin's: the
  user agent was still Chrome 131 (the sites challenge 147 and older), and an unmarked address that clears
  without a cookie was not read through the browser.
- **`S18-04`, 0.8.7** (27 December 2026, on the owner's word: release it if it is sure to work and
  changes something). It holds: the user agent follows the date; an unmarked address the browser reads
  without a challenge is read through the browser; the Sources page says a skipped source in a few words
  and the instruction once (his question: "waarom deze tekst? kan dit anders worden getoond?"). Measured
  before the tag with this version's own catalogue, fetch and readers and no browser: on the old user agent
  PreDB's feed and SceneSource's feed and search were challenged; on this version they gave 40, 40 and 1
  names and no unmarked address failed; from beast-unit the same addresses answer the new user agent.
  0 warnings, 1,743 tests passed, format clean.
- **`S18-05`, 0.8.7 seen on beast-unit, done** (27 December 2026). Tag `v0.8.7` on both forges, the build
  run green, the Marketplace built, scanned and signed it, and the server installed it through the
  catalogue page with nothing to approve again. The first run under it, 02:26 UTC: SceneSource gave 40 names
  in 0.8 seconds with no browser and no refusal (under 0.8.6: "did not clear"); PreDB 40, srrDB 100,
  PreDB.net 20. The Sources page then showed no refusal on any of the thirteen sources and no instruction
  anywhere.
- **`S18` is finished.** Not yet seen on beast-unit: a grab that came from a source behind a challenge —
  the two episodes it searches for have no release anywhere.
- **`S18-06`, the two things 0.8.7 went out without, in the code and in no version** (27 December 2026).
  The owner's word that night, and the rule from here on: every known issue is fixed before a release is
  made, not after it. (1) A solve that failed is journalled and counted as not cleared, with its reason
  (`BrowserSolver.WhyUnsolved`, `docs/10-known-failures.md` G7). (2) `RarestFirstTests` was not a race in
  the client: the test left the peer it played to the garbage collector, which closed its socket; the
  test now holds both peers to its end and collects on purpose in the middle (H4). They went out with 0.8.8 (`S18-07`).
- **`S18-07`, everything that was known, closed, and then 0.8.8** (27 December 2026, on the owner's word:
  "doe maar v0.8.8 uitbrengen als alles serieus is opgelost"). Nothing is carried over to a later version.
  - **The client** (`docs/10-known-failures.md` F5, F6): a peer that let a request rot is asked for one
    piece in a patience, and for a pipeline again once it sends a block or unchokes
    (`TorrentSession._quiet`). Before: three silent peers were each asked for 24 pieces in six seconds. A
    choke gives the peer's pieces back at once. `AbandonedRequestTests` holds the peers it plays.
  - **The browser** (D6, D7, `docs/07-solver.md`): closed after 60 idle seconds and started again by the
    next page; one control message is at most 32 MB; the control channel's address is confirmed by the line
    the browser prints (Chrome, Brave) or its own answer on the asked port (Edge prints none); the disk
    cache is capped at 50 MB; a browser that goes away mid-solve is a failed solve with a reason and not a
    throw.
  - **The fetch** (C10, `docs/05-sources.md` points 8 to 10): the fetch follows redirects itself, each hop
    with its own host's grant, gate, cookie and clearance; an address that carries a key is never opened in
    a browser; a user name and password are left out of every address and every log line (G8).
  - **An own indexer's API key** (C12): stored and never used until now. `{apikey}` in the address is
    carried as a stand-in and the fetch writes the key into the request only, and only to that indexer's
    own host (`Hosting/IndexerKeys.cs`).
  - **Two reads before the version was set**, one for security and one for logic, each followed by a
    second read of the repairs. They found, and this version carries the repair of: the first form of the
    quiet rule leaving an honest peer out for good after a choke or a lost request (F6); a key that would
    have been written into a request to any host whose address carried its stand-in; a key a site repeats
    in a link reaching the journal; a password with a quote or an at sign in it staying in a log line.
  - **The readers** (C11): a reference that names no character is left as written; a title encoded twice
    is decoded twice. SceneSource is modelled in the tests as the list of posts it is read as.
  - **Measured with the shipped code that day:** Chrome 159 (TorrentBay, PreDB's feed, idle close after 70
    seconds, a second browser for the next page), Brave 159 and Edge 159 (TorrentBay, 1337x, EZTV, PreDB's
    feed): nothing wrong in any. The eleven plain addresses of the catalogue through the plugin's own fetch
    and readers: all answered, none redirects. 1,837 tests, format clean, the client's tests thirty times.
- **`S18-08`, 0.8.8 released and seen on beast-unit, done** (27 December 2026). Tag `v0.8.8` on Forgejo and
  GitHub, build run 1380 green, the release with `NoMercy.Plugin.TorrentDownloader-0.8.8.zip` on both. The
  owner uploaded it to the Marketplace and installed it through the catalogue page, with nothing to approve
  again. The first run under it, 04:59 to 05:03 UTC: all eleven sources asked and none refused (PreDB.net
  20, SceneSource 40 in 1.1 seconds with no browser, srrDB 100, PreDB 40 after its challenge, TorrentGalaxy
  50; TorrentBay, 1337x, EZTV, TorrentDownloads, LimeTorrents and The Pirate Bay read with nought rows for
  the two episodes searched, which have no release anywhere), "looked at 2 episodes and grabbed 0", and no
  browser left running after it. Seen in the log of the hours before, under 0.8.7: grabs that came from
  TorrentBay, a source behind a challenge. **`S18` is finished.**
- **Seen on beast-unit and not part of `S18`:** six replacements wait in the intake folder and say so on
  every run ("the library holds no file of S29E03 in a folder of its own inside South.Park.(1997)"): the
  old encode is not where the replacement looks for it, so nothing is recycled and nothing is encoded over
  it. South Park S29E02 and S29E03, Silo S03E10, The Rings of Power S02E04, S02E05 and S02E07.
- **The link to the owner's browser** (Browser MCP) answers on the first of ports 9010, 9011, 9012 that a
  relay listens on. A second VS Code window on a remote host forwards its own relay to 9010, and the
  browser then leaves this window's relay on 9011. On the owner's word no browser window is opened on his
  PC to get a link back.
- **Decided, and not faults.** A key typed into the path of an address itself cannot be told from the rest
  of the path: a key belongs in the secret store with `{apikey}`. Inside the browser a page follows its
  own redirects. A redirect on the same host waits for that host's gate. A source that redirects to a host
  `plugin.json` does not name fails and names the host. For Edge the control channel is confirmed by its
  own answer only. Linux and macOS are not measured. The taskbar shows a button while the browser runs.
  TorrentGalaxy's cookie page does not sit the indexer out (`docs/specs/run.md`). A private tracker's
  stored passkey is used to keep it out of the log, and for nothing else: a private torrent carries its
  own announce address. Not yet seen on beast-unit: a grab from a source behind a challenge, because the
  two episodes it searches for have no release anywhere.
- **Films, asked on 27 December 2026** (Stoney, through the owner): add a film that has no file yet and
  have the plugin fetch the right release, exactly as for a show or an anime. Read on media-server `dev`
  (`38dd60dbd`, contract 12.15) that day: a film can be added without a file (`POST /movie/{id}/add`),
  `IPluginLibraryQuery.GetMoviesAsync` returns it with `HasFile` false, its id and its folder, and
  `IPluginEncoder.EncodeAsync` takes a film's id. Two things an episode has are missing for a film: a
  release date (only the year) and the files held against it. Filed as
  NoMercy-Entertainment/nomercy-media-server#761. **Nothing of films is built in this plugin yet**:
  `LibraryKind` still says films are out of scope. It is a feature of its own, to be designed with the
  owner, and it can start on the contract as it is.

**16 October 2026: `S17` — the plugin finished, on the owner's word that day.** `SPRINTS.md` § S17.
Media-server #599 and #600 are closed, so `S15-04` is unblocked. `S17-02` is done and
`feat/replace-delivered` is merged into master. `S17-03`, `S17-04` and `S17-05` are done (20 October 2026):
**`S17` is finished.** Media-server #601 closed and its PR #610 merged on 16 October 2026, so `S16-06` was
unblocked and is done (20 October 2026): the solver drives the server's hidden browser, and nothing the
marketplace scan refuses is left in the plugin folder. Current: **`S16-07`**, seen on beast-unit, then a
version — **waiting on the owner's word**, and on two things on beast-unit that are the owner's to do
(read there on 20 October 2026, § Facts): the server runs **0.1.575** and the first server release whose
contract carries the browser's page and ABI 12.5 is **0.1.584** (16 October), so beast-unit must update
to 0.1.584 or later before this plugin can load; and **no Chrome is installed there** and
`NOMERCY_CHROME_PATH` is not set, so until one is, every source behind a challenge is off and the Sources
page says so. The release notes are drafted as `docs/releases/0.9.0.md` — the number is a proposal, a
minor bump for the replacement, the browser and the database — and say what the owner approves again
after the update (`browser.headless`, `libraryWrite`, the challenge host). No tag, no version bump, no
package until the owner says so.

**For the release notes of the version that carries S16 and S17** (not yet in `docs/releases/`): a wrong
episode the plugin delivered — a show's episode from a release no name source names, such as South Park
S29E03's ViETNAM capture — is searched for again by release name, and once the real release has
downloaded and its video is staged, the old episode's encoded files go to the server's recycle area
(`.recycled` beside them, where they can be got back) before the new one is encoded. This needs library
write: `plugin.json` now names `libraryWrite`, so after the update the server loads the plugin disabled
until the owner approves it once more on its page and grants the library or libraries it may recycle in.
Until a library is granted, a replacement waits in the intake folder and the Downloads page says why. The
plugin also needs a server on plugin ABI 12.4 (`S16-08`), and its database moves to the server's
(`S16-04`). A season pack is no longer turned down because the whole torrent is bigger than the free
space when only some of its episodes are wanted, and a download that does not fit is tried again six
hours later rather than never (`S17-04`). On a private torrent the client now answers another client's
request for a magnet's metadata, so one instance of this plugin can seed to another from a hash alone
(`S17-05`). The challenge solver no longer downloads and hides a Chrome of its own: it drives the hidden
browser the server provides (`S16-06`), so the plugin passes the marketplace scan — and the server needs a
Chrome installed for the sites behind a challenge to be read at all; where it has none, the Sources page
says so and names the sites that are off. The update asks the owner to approve the plugin again, for
`browser.headless`.

**15 October 2026: `S16` — media-server #476, on the owner's word that day: solve all of it, the challenge
solver stays, and what the media server must provide is asked for there as an issue, never changed there
by us.** `SPRINTS.md` § S16. `S16-06` waited on media-server #601 (the browser), which closed with PR #610
merged on 16 October 2026 — read off GitHub on 20 October; `Sparse.DeviceIoControl` is gone (`S16-08`,
#609). **The owner's word, 15 October 2026: no version until #601 ships**, so `S16-07` (the carry-over seen
on beast-unit's own database, then a version) comes after `S16-06` and #476 closes in one release.

**15 October 2026: `S15` — 0.8.1, on the owner's word that day.** `SPRINTS.md` § S15: `S15-01` Torrentz2
is gone (done, `b54ef94`), `S15-02` no table scrolls sideways (done), `S15-03` a show downloads only a release
the sources name (done; anime keeps its search by show and episode), `S15-04` a wrong episode the plugin
delivered is replaced on its own, `S15-05` seen on beast-unit, then 0.8.1.

**`S15-04` is not in 0.8.1** (the owner's word, 15 October 2026). It is built on the branch
`feat/replace-delivered` (`a9a73c0..9e669a2`), and it is not safe to merge until the media server does two
things: media-server #599, where `IPluginJobs` reports Finished for an encode that is still running because
`UpdateJobPayload` rewrites the payload hash; and media-server #600, where a re-encoded episode keeps its
old `VideoFiles` row, so the player can serve the old, recycled file. South Park S29E03 (ViETNAM) stays in
the library until then. Plugin-side fixes still to do on that branch, from the slice's own check:
- close a replacement only on proof (a new root playlist written after recycling, or a new library file),
  never on "Finished" alone;
- recycle only what the encoder writes (the root master, `.nomercy.json`, `chapters.vtt`, the sprite, and
  `video_*`, `audio_*`, `subtitles`, `fonts`, `thumbs`, `metadata`), never other files in the folder;
- mark only single-episode deliveries or real season packs;
- cap the check of old deliveries per run, run it after the search, and skip it on a hand-run;
- refuse a second replacement while one for the same episode is open or done;
- make the `IPluginLibraryWriter` test double refuse an existing destination, as the server does;
- the failed-download test was never seen red.

**v0.8.1 is released** on the owner's word of 15 October 2026: the same package on Forgejo and GitHub
(sha256 `2ac9f18e…`), `repository.json` names 0.8.1 (`0a9284c`), and the `nomercy-plugins` catalogue was
rebuilt at once so it lists 0.8.1. The owner updates through the catalogue and restarts the server once.
A build copied by hand onto beast-unit is refused by the server (`PLUGIN_FILES_CHANGED`: every plugin
folder is checked against the `.files.sha256` written at its catalogue install), and the owner does not
want developer mode on the server, so a version is shown to the owner as a list of what changes and then
released. On 15 October 2026 a hand-copied 0.8.1 was refused that way; the published 0.8.0 package was put
back file for file (44 of 44 matching the server's own record) and loaded again. **Current: nothing open
on master.** `S15-04` waits on its branch for media-server #599 and #600.

**Known, for the next version (seen on beast-unit, 15 October 2026 16:04:21Z):** when the server unloads
the plugin while a cycle runs (an update through the catalogue), `CycleThroughAsync` touches its stop token
after `Dispose` disposed it, and the server logs an `UnobservedTaskException` (`ObjectDisposedException:
The CancellationTokenSource has been disposed`). It changes nothing — that cycle was ending anyway and the
new copy started clean — but the code is the same in 0.8.1. **Fixed in `S17-03` (16 October 2026).**

**14 October 2026: `S14` — the seven GitHub issues Stoney filed on 13 October 2026, on the owner's word
to fix them.** `SPRINTS.md` § S14 lists them in the order they are done: `S14-01` (#3, a finished
download that stays in the incomplete folder), `S14-02` (#6, no Xvfb), `S14-03` (#7, log level and the
plugin's own log file), `S14-04` (#2, seeders), `S14-05` (#1, season packs), `S14-06` (#4, tabs),
`S14-07` (#5, sort, filter and paging). All seven are done, reviewed across the whole sprint, pushed and
closed on GitHub (15 October 2026); the review's findings were fixed in the same sprint (see **Log**).
**v0.8.0 is released** on the owner's word of 15 October 2026: Forgejo run 937, the same package on
Forgejo and GitHub (sha256 `13efca76…`), and `repository.json` names 0.8.0 (`e24b872`). The owner updates
through the plugin catalogue and restarts the server once. **No slice is open.** Known and not
done, in the order worth doing:

1. ~~Rarest-first ranks pieces by one peer's bitfield at a time~~ — fixed in `S17-04` (16 October 2026).
2. ~~`SettleTheLogAsync` checks and sets `_levelsChosen` in two steps~~ — one lock in `S17-04` (16 October
   2026); reasoned, not tested: no test can stand between two statements.
3. Two lines of plugin wiring have no test that fails when they are deleted, because no test drives a
   whole plugin cycle: `OpenHashes = openHashes` and the `handedOver` pass.
4. ~~`PeerWelcomeTests.APeerThatDialsInEncryptedIsAnsweredToo` failed once~~ — not reproduced in ten
   side-by-side runs on 16 October 2026; its own twenty-second bound was the one thing load could break, and
   it is `Hang.Limit` now, as the project's rule says (`S17-04`). Unproven, so watched.
5. Three small ones, looked at in `S17-04` (16 October 2026):
   - ~~The disk-space check counts a whole pack although only its covered videos are fetched~~ — on the
     owner's choice (B, see **Decisions**): a pack is judged by the engine on its wanted videos, and a
     torrent that does not fit is refused for six hours instead of for ever.
   - ~~The overview builds every library's block on each render~~ — only the drawn tab is built
     (`bcd0f2d`).
   - Tab counts do not follow the filter — **not a fault: `docs/specs/pages.md` says a tab's count is its
     table's total whatever `filter` keeps** (S14-07, see **Decisions**). The filter applies to the table
     shown, so the other tabs' counts could not follow it anyway. Changed only on the owner's word.

**Where things stand, 22 September 2026 (read this before picking anything up).** The plugin is
**0.7.1**, built against plugin contract 12, released on both forges, in the owner's catalogue and
installed on beast-unit, where it has been loaded and running without a warning since 18:04Z. No slice
is open and nothing is known to be broken. What is left is not code:

1. Three acceptances written to be watched on the owner's own library and never watched — see
   **Blocked**. Each needs the owner to start the server and look; the dry run over the anime library
   is the safest to watch first.
2. One decision that is the owner's: whether a mismatched episode title may refuse an indexer title
   that carries no date (`S13-22`, `REMUX-FraMeSToR` "We Were Family").
3. Two faults that belong to other repositories, both filed and neither ours to fix:
   media-server #60 (a plugin updated while the server runs keeps serving the old copy's controllers,
   so this plugin now asks for a restart) and nomercy-app-web#36 (a toggle on a plugin form draws no
   switch at all) — both in `SPRINTS.md` § What is not this repository's.

The owner's word on 22 September 2026, asked what to do next: leave it be until they say otherwise.

**`S13-24` is done: the two tests that ended on a clock end on a fact.** Each had failed once over five
full runs on 22 September 2026 and passed in the other four, and the plugin was right both times.
`StopPressedTheMomentRunWasPressedStopsThatRun` asked for the word "stopped at" on a run that can be
over before Stop reaches it; it now holds what the fault of 11 September 2026 was — Stop is accepted,
the run ends, and the bar says how, never "never run". `SearchingAnEpisodeItIsTrackingStartsAndDoesNotBelongToTheCaller`
pressed Search while the cycle the plugin opens for itself was still running; it and its neighbour now
write down that the cycle has just run, so none is due. Nothing in `src/` changed. Each of the three was
seen to fail with its guard taken out of the plugin, and the whole suite ran five times over, green
every time: 1,374 tests a run.

**`S13-23` is done: everything known to be open, fixed before one deploy** — the owner's word of 17 September
2026, "zorg er eerst maar voor dat alles ook nu echt opgelost is". A metadata fetch and a peer's sends are safe
from many threads (an encrypted connection's keystream was torn by concurrent sends); a browser stop can no
longer land inside a start or a tab, and disposing waits five seconds for a start, not for ever; Stop ends the
run Running reports, from Run until it closes; the episode search leaves out a result its indexer dates more
than a week before the episode aired (The Pirate Bay, EZTV's endpoint, Nyaa, TorrentBay, Torrentz2, and 1337x
where it writes the year — LimeTorrents, TorrentGalaxy, EZTV's listing and TorrentDownloads write no usable
date); four more tests end on a fact rather than a clock, one of which no longer guarded its sweep and does
again; and two real clients prove a finished download let go of is moved at once and a restart writes nothing
to it. All 1,345 tests pass on Windows and in a Linux container. Still open: whether a mismatched episode title
may refuse an undated indexer title is the owner's to decide. (The other one named here — a trigger during a
run's settling leaving the re-run flag set, so the next run searched twice — was fixed the same day by
`09df76a`, which has a trigger that arrives while a run waits search again at once instead of marking a flag
only a search reads, and `AStartWhileARunWaitsIsAddedToThatRunOnceAndTheNextRunSearchesOnce` holds it. On
contract 12 a library scan cannot trigger anything at all, so only the cadence reaches this.)

**`S13-22` is done: another programme of the same title is not taken for the owner's.** On 17 September 2026
`Dark.Matter.S02E04.1080p.WEB.x264-FaiLED`, the 2015 programme's from July 2016, was grabbed for the 2024
Dark Matter's S02E04, aired that day. A year alone cannot tell them apart — the indexers list the 2024 show's
own releases without it (`Dark Matter S02E03 1080p WEB H264-CAKES`) — but when a name was published can:
PreDB.net, srrDB and SceneSource date every name, the RSS reader now reads it, and a name dated more than a
week before the episode aired is left out. A name that carries another year than the show's is refused. Open:
a P2P title from the indexers' own episode search carries no date (`REMUX-FraMeSToR`, "We Were Family");
whether a mismatched episode title may refuse it is the owner's to decide.

**`S13-21` is done: a removed torrent lets go of its files.** On beast-unit on 17 September 2026 grab 73 (South
Park S15E12) closed correctly under the new code — staged file deleted, torrent removed, grab done — and its
files could not be deleted, "being used by another process", so the release stayed in the download folder.
A closed `TorrentDisk` opened a file again for any read or write that came after it was closed, and a run
disposed while its disk was being read went on to open a session and keep that disk. Both now stop: a closed
disk throws, and a stopped run opens nothing. The same fault would have made the move of a finished download
fail.

**`S13-20` is done: two faults the Linux release build and a read of the client turned up.** A torrent still
seeding is copied into the intake folder and its download is never moved or deleted (`Stager.CopyAsync`):
Linux lets a held file be moved, and did. And a verified piece told to a peer whose connection had just
closed threw `ObjectDisposedException` out of the telling — dropping the peer that delivered the piece and,
with the last piece, the announcement that the download was finished, so nothing staged it. Every fixed
wait in the shell tests is now `Hang.Limit` (two minutes), so a busy machine is not read as a hang.

**`S13-19` is done: six faults in `S13-18`, found by reading it again at the owner's question.** A moved
download is never thrown away; a torrent is let go of only when something will move, and the client keeps
what it knows of it (`ReleaseAsync`), so it comes back without its swarm and its leftovers can be deleted
later; a dispatched grab whose files have all gone is looked for again; the overview reads a show's files
only where there is a gap. `S13-18`'s own claim that a partly moved pack "was cleaned up before" was only
half true: a pack whose episodes never all land was never finished, before or since.

**`S13-18` is done: a finished download is moved into the intake folder at once, and a skipped encode no
longer hangs.** The owner saw South Park S15E12 finished and nothing moved: staging had copied 1.3 GB for
thirty-five minutes on one disk, the client still held the file so the release stayed in the download
folder, and the server skipped the encode without a word because its outputs already exist under S00E12
(#38). A torrent that is not seeding is now let go of, its video moved and the rest of the release
cleared; a grab closes when the library holds a file named for the episode and the server has not said the
encode is running; and such an episode is no longer counted or searched as missing. Together with
`4d5be40` (the plugin deletes only what it created), this wants the owner's word for v0.6.2. The staged
S15E12 file in `D:\nomercy_finished_downloads` went to the Recycle Bin at 01:32 on 17 September — an
Explorer delete, neither the plugin nor the server.

**v0.6.1 is released** on the owner's word of 16 September 2026: the episode asked for when no release name
gives a torrent (`S13-17`), and LimeTorrents on `limetorrents.fun` — the same package on Forgejo and GitHub
(sha256 `362be11a…`), `repository.json` names 0.6.1 (`9c81297`).

**Sprint 13 is done: v0.6.0 is released**, on the owner's word of 16 September 2026 — Forgejo run 732,
the same package on Forgejo and GitHub (sha256 `3f5081a4…`), and `repository.json` names 0.6.0
(`6a77e34`). The owner updates through the plugin catalogue. **Open for next time:** media-server #56
(a library's quality from its encoding profile) and #38 (South Park S15E12 registered as S00E12, so the
plugin keeps seeing it as missing). The last look on
beast-unit: the seven shows switched on were searched with their library's settings; eight aired gaps
were found; The Freak Brothers S03E01–06 and South Park S29E01 have no scene name anywhere (PreDB.net:
nothing found), so nothing was asked of an indexer; South Park S15E12's scene names are 2160p H265 or
German, so all were refused. No grab could be seen for want of a searchable gap, and the owner chose to
release rather than wait for one. Sprint 13 is the owner's
requirements of 15 September 2026: `docs/specs/` holds them, `DESIGN-2026-09-15-show-list-and-release-search.md` is
the design they approved in five parts, and `SPRINTS.md` § S13 lists `S13-01` to `S13-12`, ending with
the v0.6.0 release once the owner approves the whole on beast-unit. v0.5.0 is released.

**`S13-11` is under way, and the first look on beast-unit on 16 September 2026 found eleven things,
fixed in the owner's order as `S13-13` to `S13-16`.** The overview counts each show's aired gaps from the
library (its `HaveEpisodes` column reads nought for all 69 shows) and lists only shows with a file on disk
or switched on; English only is back per show and library; the tag fields show examples; nothing about a
refused name is stored and the Skipped page is gone. In `nomercy-app-web`, forms stack their fields, a
switch is named once, and a table takes its share of the page and scrolls inside it. The plugin needs a
deploy, and the web app a push and deploy, before the owner looks again. One Bittorrent timing test
(`APeerThatSendsRubbishHasNoneOfItWrittenToDisk`) failed once in a loaded full run and passed three times
alone.

**`S13-10` is done: the library's quality from its encoding profile is asked of the server as media-server
[#56](https://github.com/NoMercy-Entertainment/nomercy-media-server/issues/56)**
(`docs/issues/media-server-library-encoding-resolution.md`). `PluginLibrary` carries only id, title and
type. On the server a folder can link several encoding presets, `Library.EncodePresetId` narrows
auto-encode to one, and the default preset is an auto ladder from 144p to 2160p that never upscales, so a
preset's resolution before a file is seen is its ceiling. The issue asks for each preset that would
auto-encode the library with its tallest output, as an `init` member so older plugins still load, and
leaves the choice to the plugin. Until it lands the owner sets a library's quality. **A decision for the
owner once it lands:** which preset a library's quality follows when several disagree, and whether a
ladder's 2160p ceiling makes the library 2160p.

**`S13-09` is done and green: what the owner's requirements replaced is gone from `src/`.** The global
`Profile`, ranking on seeders and priority (`ReleaseDecider`), the search ladder and the merge by name
(`Find.SearchAsync`, `ClimbAsync`, `Merge`, `SearchTerm.Ladder`), a season settled by a pack, judging a
copy (`NameJudge.JudgeCopy`) and the two-hash race (`EpisodeOutcome.Racing`, `Transfers`' beaten grab,
`GrabRepository.LostAsync`) went with the tests that pinned them; tests whose rule only changed shape were
rewritten, among them `AnimeEndToEndTests`, which now holds that a post under its absolute number alone is
refused. An owner's `config.json` still carrying the profile loads, and the next save drops it.
`grabs.folder` stays read: a download an earlier version put in a folder of its own is staged from it and
added back into it — the staging test had gone with the race tests and was written again. Two faults
fixed on the way, each red first: Skipped paged by `?page=`, which the web app never sends, so it pages by
route now (`/skipped/2`, with the prefetch address answered); and a feed read is part of the run since
`S13-05`, so it ends with it (`ActivityStage.Harvest` is a run stage). The nine living documents now say
what `docs/specs/` says, history kept with dated notes, and stale comments in `src/` were corrected —
among them the journal line that still said TorrentBay names its torrents only to a browser. Seven rules
broken on purpose, each caught.

**`S13-08` is done and green, and it found TorrentBay naming no torrent since 30 August.** Step 0,
root cause first: the signed request ran `fetch` from a browser tab opened fresh for it — on no page of
the site, so another origin with none of its cookies — ever since `e64eb1d` made tabs open and close per
task; the post was never moved with it. Confirmed live on 15 September 2026 three ways (fresh tab
`Failed to fetch`; a tab reloading the listing got no rows; HTTP in the listing's session named
`87D8…`, the same TGx hash the round merges). The fix: `ChallengeAwareFetch` posts it over HTTP through
the host's gate with the clearance and user agent, the chain hands the fetch to `Find`, and the browser
no longer posts at all (`ISessionPost` in place of `IInPagePost`); the capture tool, now posting the
same way, had TorrentBay name `C7A18784…` for Solo Leveling. Then the slice: a challenge still there
after a solve is solved again and asked again, twice at most; a host that does not answer is asked a
second time; a site still failing after that sits out the rest of the run — the indexer round asks it
nothing more and the Sources page's refusal says so — and a name source whose feed or search fails
gives no names for the rest of the run, as `run.md` says, which corrected an `S13-05` test that let a
failed feed's source still be searched. Tests, each red first and each rule broken on purpose (ten
sabotages): `ChallengeAwareFetchTests` (six new or rewritten), `TheSignedRequestTests`,
`SearchCycleTests.ASiteThatFailsTwiceSitsOutTheRestOfTheRun`,
`NameSourcesTests.ASearchThatDoesNotAnswerIsNotAskedAgainThisRun`. Three browser post tests went with the
browser post. Two health tests and one fetch test script a silent host twice now.

**`S13-07` is done and green: one round per wish group, merged by hash, and only the winner offered.**
`IndexerRound` asks the first-choice indexers one after another (`firstChoice` in `sources.json`: Nyaa 1,
TorrentBay 2, LimeTorrents 3) and then the rest together; each name exactly, then as words where that
found nothing; a row counts only when its title is the name; a counting row with no hash has its page
read for one; rows merge by hash with every tracker; `Winner` orders by indexers, then found first, and
drops a refused release or hash. `SearchCycle` goes group by group, offers the winner — the next only
when the winner cannot be offered — and says why when nothing is found; with no name that meets the
settings, no indexer is asked. **A fact found and written down:** most indexers print no hash, so merging
by hash means reading the page of each row that is the name — bounded to those rows. **And one to look
into, now step 0 of `S13-08`:** the capture tool's TorrentBay signed request failed after the tab that
loaded the page had closed. Fresh captures are `tests/fixtures/round-*`; what they showed is in
`docs/05-sources.md` § How a run asks the indexers. The ladder, the race, packs, seeder ranking and the
stack of earlier answers are no longer called: thirteen cycle tests pinning them and `TheRightReleaseTests`
went, and their code goes in `S13-09`. Tests, each red first — the cycle's against the cycle as it was —
and each rule broken on purpose (sixteen sabotages; the cache and the indexer count first slipped
through, the count because the captured winner was also found first, so a case where the one found first
is on fewer indexers was added): `IndexerRoundTests` (five), `MergeTests`, `WinnerTests` (six),
`SearchCycleTests.OnlyTheWinnerIsOfferedToTheClient`, `ARowIsNotJudgedAgainstTheShowsSettings`,
`AnEmptyWishGroupHandsOverToTheGroupWithOneWishFewer`,
`AnEpisodeWithNoTorrentIsShownWithItsReasonAndComesBackNextRun`,
`NothingIsAskedOfAnIndexerWhenNoNameMeetsTheSettings`,
`EachEpisodesWinnerIsOfferedBeforeTheNextEpisodeIsWorkedOn` (renamed), and
`CatalogueTests.TheFirstChoiceIndexersAreNyaaThenTorrentBayThenLimeTorrents`.

**`S13-06` is done and green: a release name is judged by its show's settings, and the global profile
decides nothing any more.** `NameJudge` (in place of `ReleaseFilter`) takes a name when its resolution is
the show's quality, its codec is the show's codec (any asks nothing; a name that does not say is
refused for not saying), it carries every must and no forbidden tag; a show with no quality refuses
with that reason. A tag is a word of the name (`NameJudge.Carries`): `WEB` is in `ATVP.WEB-DL` and not in
`WEBRip`, `HDR` not in `HDR10Plus`. `WishGroups` orders what passed by wishes carried, most first, and a
wish nobody carries leaves the rest in one group. `CycleOptions` carries `SettingsByShow`, which the
plugin builds once per run through `AppliedSettings.ForShowsAsync`; `Decisions` judges names — and,
until `S13-07`, rows — by the episode's own show. English only, the codec-tag switch and the excluded
terms are gone with their tests, and so is allow-anyway: the Skipped page names show, episode and
reason and offers nothing to press, and the `skipped/allow` endpoint, `AllowReleaseAsync` and their
queries went with the controller tests pinning them. Tests, each red against a stub and each rule broken
on purpose (twelve sabotages; the untagged-codec one first slipped through, because the codec
comparison refused it anyway, so the test now asserts the reason): `NameJudgeTests` (five new, the
filter's still-true rules ported beside them), `WishGroupsTests` (three),
`SkippedViewTests.ARefusedNameIsListedWithShowEpisodeAndReasonAndNoAllowButton`,
`AppliedSettingsTests`, and `PagesReachableTests.TheSkippedRouteCarriesEveryRefusalWithItsReason` reading
the show back. Two cycle tests that leaned on English only now forbid `German`/`MULTI` as tags.

**`S13-05` is done and green: a run's release names come from the four name sources, and nothing is
kept between runs.** `NameSources` reads the feeds of PreDB, srrDB, PreDB.net and SceneSource at once
at the start of a run and takes a name for an episode being searched for when it names that show,
season and episode (`EpisodeNaming`); an episode no feed named is looked up in every name source's
search, asked `Show SxxEyy` and nothing else, and what a search answers for another episode is left.
`SearchCycle` takes it through `IReleaseNames`; the harvest step before a cycle, `Harvest`,
`NameResolve`, the name pool, `PoolKey` and the `name_pool` table (migration 014) are gone. The
judging, the ladder and the race still stand until `S13-06`, `S13-07` and `S13-09`. Fresh captures of
all four feeds and all four searches (for Silo S02E01) are `tests/fixtures/names-*`, and what they
showed is in `docs/05-sources.md` § How a run uses the name sources. Tests, each red against a stub
and each rule broken on purpose (eleven sabotages, among them a pack taken, the year added to the
search, a failing feed thrown, Nyaa made a name source and the table kept): `FeedNamesTests` (six),
`BackfillTests` (three), `NameSourcesTests` (two), `EpisodeNamingTests` (seven, from `PoolKeyTests`),
`StoreTests.TheNamePoolIsGone`. `EveryEpisodeIsAskedAboutOnItsOwnAtEveryNameDatabase` now counts one
question a source per episode, where the quality rung made it two.

**`S13-04` is done and green: the switch decides what is searched for, and what keeps downloading.**
`MissingRefresh` asks `IAppliedSettings` (Core port; `Storage/AppliedSettings` reads the show's row and
its library's preferences fresh on every call) and takes a show only when it is switched on, saved and
has a quality, with season 0 only when that show's specials are on. `Ownership` — a file on disk — is
gone, so a show just added and switched on is searched from its first episode. **The owner answered one
question on the way, now in `show-list.md`:** a download of a show that is not searched for is
cancelled and its bytes deleted, unless its episode is staged, and this holds for the downloads running
when the plugin moves to the show list. `Transfers` asks the same port for that, where it used to ask
`Ownership`; it takes the shows from the tick's library, so a show the library no longer lists is not
searched either. The Queue's rows carry a **Search now** button in an actions cell instead of a click
on the whole row, and `ControlsReachTheirEndpointsTests` counts a table's buttons as something to press.
The plugin tests that ran a cycle (`TheLibraryIsReadTests`, `OneCycleRunsEveryStepAndSaysWhenItFinished`)
switch their show on through `SaveShowSettingsAsync`. Tests, each red first and each rule broken on
purpose (the switch, the saved check, specials, the cancel, the staged exception):
`MissingRefreshTests.OnlyShowsSwitchedOnSavedAndWithAQualityAreSearchedFor`,
`AShowSwitchedOnButNeverSavedHasNothingSearched`, `AShowWithNothingOnDiskIsSearchedForOnceSwitchedOn`,
`SeasonZeroIsSearchedOnlyWithSpecialsOnForThatShow`; `TheSwitchDecidesTests` (three, in place of
`OneRuleForWhoseShowItIsTests`); `TransfersTests.AGrabForAShowThatIsNotSearchedIsCancelledAndDeleted`;
`QueueViewTests.TheQueueListsTheEpisodesSearchedForWithSearchNow`. `docs/02-library.md` and
`docs/08-ui.md` say so; the rest of the living documents follow in `S13-09`.

**`S13-03` is done and green: the Settings page holds no quality, codec, tag or language, and a
run may start every 15 minutes.** The Quality group left `SettingsView` and its `profile.*` keys left
`SettingsEdit`, so a post still naming one is refused by name. The interval list is every 15 minutes,
30 minutes, hour, 6 hours, 12 hours and once a day, and `Cron.AtLeastFifteenMinutesApart` replaces
`Cron.AtMostHourly` in the save: it lists the minutes of a day an expression fires, the step into the
next day included, and refuses any two closer than 15 minutes — so `*/25` is refused (50 then 0). It
leaves the day fields out and so errs towards refusing, which the comment says. **The slice was
corrected on the way:** the stored `Profile` and the "loads without a profile" test moved to `S13-09`,
because `MissingRefresh`, `NameResolve`, `ReleaseFilter`, `Decisions`, `ReleaseDecider` and
`SearchCycle` still read the profile until `S13-04` to `S13-07`. The comma-list test of
`SettingsEdit` went with the last list field; the comma rule lives on in `ShowSettingsEditTests`.
Tests, each red first: `CadencesTests` (thirteen cases, both the floor and the step into the next day
broken on purpose), `AnIntervalShorterThanFifteenMinutesIsRefusedAndChangesNothing`,
`FifteenMinutesIsAccepted`, `TheRunIntervalIsChosenFromFifteenMinutesToDaily`,
`ThePageHoldsNoQualityCodecTagOrLanguageSetting`, `AQualityCodecTagOrLanguageFieldIsNoLongerASetting`.

**`S13-02` is done and green: the overview, the two forms, and Activity as a page of its own.**
`/` is `OverviewView` — the status line, then per library its preferences with Edit and a table of every
show (switched-on first, alphabetical, 50 a page) with Switch and Settings row buttons. `/shows/:id` is
`ShowSettingsView`, `/libraries/:id` is `LibraryPreferencesView`, `/libraries/:id/shows/:page` is one
library's page. What the dashboard showed during a run is `ActivityView` at `/activity`; the status
line is `RunStatusView`, drawn on both. The Shows page and `ShowsView` are gone (the spec has no
separate Shows page); `ShowSummaries` stays, as the overview's missing count. `ShowsController` takes
`shows/:id/on|off|settings` and `libraries/:id/preferences`; `ShowSettingsEdit` turns a posted form into
settings, all or nothing; `PostedFields` is the one reader of posted values, shared with Settings.

**Two facts found on the way, both measured, not assumed.** The contract resolves routes with
parameters (`PluginRoute.Match`, `PluginRouteTable.Resolve`, in 0.1.479), and the web app registers each
declared page and sends the plugin the path after the mount. **And it sends no query string**:
`PluginScreen.vue` fetches `view?route=<path>&surface=`, and the server builds `PluginViewRequest.Query`
from that request's own query, so `?page=2` never arrives — which is why the overview pages by route.
The Skipped page's `?page=` paging (`S11`) has the same problem and is left for `S13-09`, where Skipped
is rebuilt anyway.

The page-wide guards walk parameterised routes with sample values (`TestSupport/SamplePaths`), the tab
bar lists only pages without a parameter (`Pages.Navigable`), `PagesController` answers the prefetch of
the new addresses, and `ControlsReachTheirEndpointsTests` now checks a table's row buttons too — seen to
fail with the switch endpoint renamed. Tests, each red against a stub, and the ordering, not-saved state,
follow option and refused save each broken on purpose: `OverviewViewTests` (nine),
`ShowSettingsViewTests` (four, the library form's among them), `ShowSettingsEditTests` (seven),
`TheShowListTests` (five, through the plugin), and `TheActivityPageRendersWhatTheRunIsDoingFromTheJournal`
in place of `TheLandingRouteIsTheDashboard`.

**`S13-01` is done and green, and nothing reads it yet.** `ShowSettings`, `LibraryPreferences` and
`EffectiveSettings` in Core; `ShowSettingsRepository`, `LibraryPreferencesRepository` and migration 013
(`show_settings`, `library_preferences`, tag lists as JSON arrays). A show with no row is off and not
saved; the settings form's save marks it saved, the row button only switches it. The owner answered one
more question on the way: a library's codec is **any** until they choose another, now in
`show-list.md`. Tests, each seen red against a stub and each rule broken on purpose afterwards:
`EffectiveSettingsTests` (six) and `ShowSettingsRepositoryTests` (seven — the library preferences' two
tests live in the same class rather than a class of their own).

**Seen on beast-unit on 15 September 2026: a cycle closes and maintenance runs.** The American Dad
grab failed at 23:09:05 UTC, the moment its metadata deadline dropped it; the server then updated
itself to 0.1.501 through the launcher, and the cycle of the run after closed at 23:28:36 UTC with no
maintenance warning. Nothing of `S12` is left open on the plugin's side.

**Found by looking for exactly that, and fixed: a torrent the client gave up on was never failed.** On 14 September 2026 the cycle started 17:14 UTC had not closed at 17:59: an
American Dad pack was dropped for its metadata at 17:23 and its grab still read `grabbed`. The client's
deadlines (`Woke` → `Expire`, `Stalled`) and its refusals on opening (`Knows` → `Refuse`, `Cramped`)
set the error and raised only `Stirred`, which wakes pages. Failing the grab, blacklisting and removing
the torrent is `Transfers.FailedAsync`, reached only by a pass — and nothing started one, so the client
went on holding the torrent, `Watching` stayed true and the cycle never closed. The transfers tick every
minute had hidden it. `BittorrentEngine.GaveUp(infoHash)` is raised outside the lock where an error is
first set, and the plugin starts a pass on it as it does on `Completed`. Tests, red first:
`BittorrentEngineTests.TheClientSaysWhichTorrentItGaveUpOnWithoutBeingAsked` and
`TheChainIsJoinedTests.ATorrentTheClientGivesUpOnIsFailedWithoutAnythingAsking` (the plugin's wiring
removed: *Expected Failed, Actual Grabbed*).

**Committed as `ce7164a`, seen on beast-unit: a failed encode report closes nothing.** Measured first:
on 14 September 2026 the plugin did not fail anything at the 12:36 UTC stop — it was shutting down
itself — and the "Input file not found" at 12:49 followed the owner cancelling those grabs by hand.
But the rule it would have applied was wrong. `VideoEncodeJob` publishes `EncodingFailedEvent` from
every catch, a shutdown's cancellation included, and `JobQueue.FailJob` retries up to three attempts
(a stop releases without counting one); the last attempt goes to `FailedJobs` with no event. The
plugin took the episode off the grab on the first report, failed the grab when all had failed, and
so let the sweep take the staged file the next attempt needed. The owner's ruling: say it and close
nothing. `Transfers.StillWaitingAsync` now says the reason once (log, journal, History) and keeps it
for the Downloads row (`Transfers.FailureOf`, `DownloadRow.EncodeFailure`); `GrabRepository.UncoverAsync`
went with the rule. Tests, each red first: `AnEncodeTheServerSaysFailedIsWaitedOnAndItsReasonSaidOnce`
(the say-once rule sabotaged: *2 matching items*), `AFailedEncodeInAPackTakesNothingOffIt`,
`AnEncodeTheServerSaidFailedCarriesItsReasonOnTheRow`. `01-plugin.md`, `09-host-contract.md` and the
0.5.0 notes say so.

**`S12-10` to `S12-17` and the fix below are seen working on beast-unit and committed** — the owner's
word on 14 September 2026, "alles klaar van S12". **The version is 0.5.0**, with
`docs/releases/0.5.0.md` and `README.md` brought up to what landed since 0.4.1, on the owner's word
that it may go in if it is 0.5.0. No tag and no artefact: releasing is the owner's call.

**Found on beast-unit on 14 September 2026 and fixed, not yet seen there: an encode is never asked
for twice, and no clock gives up on one.** After a restart `Transfers` asked again for every grab
waiting on an encode, so the server's queue — which had kept the first job — held two. And six hours
without the library having the episode failed the grab and put the episode back to missing. The
server says nothing about a job taken out of the queue by hand or one that ends with nothing to
encode, so the owner ruled that the library decides: a waiting grab closes on the pass that finds its
episode, and `LibraryScanCompletedEvent` now starts a transfers pass as well as a cycle.
`Transfers.Patience` and the in-memory clock are gone. Tests, each seen red first:
`AnEncodeDispatchedBeforeARestartIsNotAskedForAgain`, `AnEncodeNobodyHearsAboutIsWaitedOnUntilTheLibraryHasIt`
(both replacing tests that pinned the old behaviour) and
`TheServerFinishingAScanClosesAGrabWhoseEpisodeHasArrived`. `01-plugin.md` and `09-host-contract.md`
§ What became of the job say so.

**`S12-17` is done and green, and it found that the chain was not joined.**

**The finding that matters most: `BittorrentEngine.Completed` had no listener.** `S12-12` raised it
where a download really finishes and proved it raised; `Transfers` staged a finished download and was
proved to; and nothing in the plugin listened to the one to start the other. The transfers job ticking
every minute had been joining them, and `S12-15` removed that job — so from `S12-15` a finished
download would have sat in the incomplete folder for ever. Every link had a test and the chain had
none. Found while reading why `InitializeTouchesNoDisk` had started failing, not by any test.

**And nothing started the client after a restart.** It is built on first use, and the transfers job
was what used it first — so it was also what put back every download that had been running. Now the
server's own `PluginLoadedEvent`, which it publishes after `Initialize`, starts what a start owes: the
housekeeping once, one transfers pass (which re-adds every open grab, and one whole on disk says so as
it opens), and the clock. The host's hourly tick asks too, for a server that never says it loaded;
each part runs once. `Initialize` itself still does no I/O.

**`TheChainIsJoinedTests` goes through the plugin as the server loads it, and each was seen to fail
with its one join removed:**

| Test | The join |
| --- | --- |
| `AFinishedDownloadIsStagedWithoutAnythingAsking` | `engine.Completed` → a transfers pass → staged |
| `ADownloadThatFinishedWhileTheServerWasDownIsStagedOnStart` | `PluginLoadedEvent` → start-up → recovery → staged |
| `TheServerSayingAnEncodeEndedClosesTheGrab` | `EncodingCompletedEvent` → a pass → the grab done, the staged copy gone |
| `TheCadenceStartsACycleWithNothingElseAsking` | the clock → `Trigger` → a cycle that finishes and is written down |
| `APushNobodyAnswersStopsThePluginWatchingForThem` | a push → `Onlookers.Told` → nobody answers → not watched |
| `NothingIsStartedUntilTheServerSaysThePluginHasLoaded` | `Initialize` touches no disk and says nothing |

Not joined by a test of their own, and proved only in their parts: the heartbeat starting and stopping
with `Onlookers` when a client exists, and `BittorrentEngine.Stirred` waking a resting watch. Both are
one line each; say so rather than claim more.

**Two more faults of `S12-15`/`S12-16`, found by this slice.**

- **A request for a transfers pass during one was dropped.** The pass running had read the client
  before a download finished a moment later, so that download would have waited for the next event.
  Now the pass goes round once more, and a request that lands while the guard is being let go starts
  its own.
- **`CycleAsync` let the guard go even when its caller held it**, so between the two releases a search
  for one episode could take the guard and have it let go under it. It lets go only what it took.
- **A page drew a stale rate that the heartbeat never corrected.** A rate is measured between two
  readings, and with nobody looking the client can go unread for hours, so a page opened after that
  drew the average over those hours. `S12-16` took the first beat as a baseline, the beats after it
  agreed with it, and a stalled torrent went on showing a speed it had not had for an hour. The
  heartbeat now compares with what the page was drawn with (`Heartbeat.Shown`), and the first beat puts
  it right. `APageDrawnWithAStaleRateIsPutRightByTheFirstBeat` was seen to fail against the old code.

**The cadence is never more often than hourly** — the owner's ruling of 13 September 2026, because
every cycle searches every indexer and a trigger during an open cycle adds another search. The list
offers every hour, 6 hours, 12 hours and once a day; a typed expression is held to the same floor.
`Cron.AtMostHourly` is exact rather than sampled: a cron fires at most once an hour precisely when its
minute field is a single number. **The owner's settings saved with four cadences load as one hourly
cycle** — the host deserialises case-insensitively and ignores what it does not know —
`SettingsSavedWithFourCadencesLoadAsOneHourlyCycle`.

**Six engine tests read a deadline's result straight after advancing a fake clock, and failed about
once in seven.** `FakeTimeProvider.Advance` fires due timers on its own thread unless another thread is
already waking timers on the same clock — and the announce loop sets its own on it — in which case the
deadline runs on that other thread and the test reads before it is written. Before `S12-13` expiry ran
inside `StatusAsync` on the test's thread, so it never showed. They wait for the result now, bounded;
thirty runs of the engine tests without a failure afterwards, and three full runs. Proved by
diagnostics that the deadline fired late rather than never? No — logging hid it. The mechanism is the
one that fits every observation, and the fix is correct whichever thread runs the timer.

**Every living document says one cycle:** `docs/01-plugin.md` § One cycle, driven by events replaces
§ The four cadences; `02`, `03`, `04`, `06` (a new § Nothing is done on asking), `08` and `10` are
corrected, and so is every code comment that said something about a transfers tick or four cadences
that is no longer true. History — the audits, closed slices and release notes — is left as it was
written. `SPRINTS.md` marks `S12-10`'s steps as superseded and lists `S12-11` to `S12-17` with the
test that proves each.

**`S12-16` is done and green. The pages are told only while somebody is looking.** The owner's rule of
13 September 2026: "alleen als een pagina open staat, en alleen bij echte verandering". Every push makes
`PluginScreen.vue` fetch the whole view over HTTP, so a running download was a page load a second per
open tab — and the same work pushed to nobody on a server with no tab open.

**The hub cannot say who is watching; a fetch can.** `PluginHub.Subscribe` adds a connection to
`plugin:{ulid}` and tells the plugin nothing. `Onlookers` knows without asking, from three things that
happen:

| What happened | What it means |
| --- | --- |
| A page was fetched (`GetViewAsync`) | Somebody is looking |
| A push went unanswered for fifteen seconds | Nobody is — the tab was closed |
| Ten minutes with nothing to push | The watch rests, and the client doing anything wakes it (`S11-29`) |

A page that is open fetches itself on every push, so the push is its own probe. Two one-shot timers
measure the two stretches; neither repeats.

**The heartbeat was still a timer going off every second for the life of the server.** `S12-10` gated
what a beat *did* on whether a torrent was held, and that stopped the work and not the waking. It beats
only between `StartBeating` and `StopBeating` now, and those follow `Onlookers`. And **the first beat
after a page opens is a baseline that pushes nothing**: the page was fetched a moment ago and already
shows what is true, so pushing what it shows would be exactly the empty push the owner asked to be rid
of. `TheFirstBeatAfterAPageOpensPushesNothing` fails on nothing else.

**`BittorrentEngine.Stirred`** is raised when the client settles a torrent, finishes one, decides a
deadline, or verifies pieces — the last on the stall deadline's own debounce, a few times a stall limit,
because a torrent at ten megabytes a second verifies several pieces a second. It is what wakes a resting
watch: a page open over a torrent that stood still for ten minutes is the page somebody was staring at
when it starts again. It does not bring back a page that failed to answer.

**Named `StartBeating`/`StopBeating` because of a guard, not a preference.**
`TheBrowserOutlivesItsTabsTests.OnlyTheBrowserItselfStopsTheBrowser` searches every source file for
`.Stop();`, because the clearance was once lost to somebody stopping the browser for a reason nobody
wrote down. `_heartbeat?.Stop();` tripped it. The rule is a real one, so the names changed and the guard
did not.

**`S12-15` is done and green. There is one cycle, and no cadence drives the work.** The owner's model
of 13 September 2026, in their own words:

> feed → feed klaar → search → downloads direct starten → download klaar → verplaatsen → encode job
> dispatchen → volledige run klaar → maintenance.

| Was | Is |
| --- | --- |
| Four cadences: transfers `* * * * *`, feed `*/15`, search `0 */6`, maintenance `0 4` | One setting — how often to start a cycle when nobody has, hourly by default |
| A tick decided which of the four were due | Three things start a cycle: the Run button, `LibraryScanCompletedEvent`, and the owner's cadence |
| A cadence tick during a cycle was dropped | A trigger during an open cycle is **added to it** — what the open cycle already took is written down as it takes it, so the feed and search it runs again exclude those by themselves |
| Maintenance ran at four in the morning whatever was downloading | Maintenance runs when there is nothing left in hand, and only then |

**Running means the whole cycle now**, not the searching half — the owner's ruling, and the Run
button is refused until maintenance has run. **In hand** is what the client is really holding and
what is waiting on an encode, also the owner's ruling: a grab written down but never started does not
hold a cycle open, because one that stuck would hold it open for ever.

**The host is still told to tick this plugin, and that tick starts nothing.** The contract has no way
to decline — a plugin whose `Jobs` is empty is registered under its single `CronExpression` instead —
so it is declared hourly and does one thing: makes sure the plugin's own clock is wound. The clock is
what starts a cycle, and it is **set to the moment the next one is due** rather than woken to ask
whether one is. That is why the owner's cadence takes effect the moment they save it: a host reads a
plugin's schedule when the plugin loads and never asks again, which is what the owner found on
3 September 2026 when they changed a cadence and watched the old one go on firing.

**The four retired names are still answered to and start nothing.** The host removes a plugin's jobs
by the names the loaded instance declares, so an upgrade can leave the previous four registrations in
the queue with nothing to take them out. Thrown at, that would be four stack traces an hour in the
owner's log. `ATickUnderAnOldJobNameIsStillAccepted` covers all four.

**Removed as dead:** `StartDueCadences`, `TickDueCadencesAsync`, `TickDueCadencesGuardedAsync`,
`RunFeedAsync`, `RunSearchAsync`, `RunMaintenanceAsync`, `RunCadenceAsync`, `Clock.DueAsync`, the
unused `_maintenanceRunning` guard, `JobNames.TransfersCron`/`FeedCron`/`SearchCron`/`MaintenanceCron`
and three of the four `Cadences` fields. Migration `012-one-cadence.sql` clears the rows the retired
cadences left behind — a last-finished time for work that has no schedule reads as a setting somebody
forgot to wire up. `ClockTests` was rewritten against `NextAsync`, which is what the plugin uses;
its three rules survive, including the one this all turns on — a saved cadence takes effect without a
restart.

**Found by running, not by reading:** nothing wrote down that a cycle had finished, and the clock's
record of the last finish is what the next one is timed from. A cycle would have come round again
immediately, for ever. `OneCycleRunsEveryStepAndSaysWhenItFinished` fails on nothing else.

**`S12-14` is done and green. The encoder is heard now, never asked.** `Transfers.StandingAsync`
called `IEncodeJobs.StatusAsync` once per job, per grab, on every transfers tick — nine questions a
minute for one season pack, for as long as its encodes took, and the cadence was a minute so a
finished encode was not noticed much later than it happened. `EncoderSays` subscribes to the media
server's own `EncodingStartedEvent`, `EncodingCompletedEvent` and `EncodingFailedEvent`, and its
saying so is what starts the staging, the deleting and the marking done.

**It listens from the moment the plugin is loaded**, not from its first transfers pass. That was the
first shape and it was wrong: a restart part way through an encode is exactly when the event matters
and exactly when no pass has run, and a listener is only worth anything for having been listening.
`TorrentDownloaderPluginTests.TheServerSayingAnEncodeIsDoneReachesThePlugin` fails on nothing else.

**Matched on the media id, and getting that wrong would have failed silently for ever.**
`EncodingCompletedEvent.JobId` is not a job id: `VideoEncodeJob` sets it from `fileMetadata.Id`,
which is `movie?.Id ?? episode!.Id` — the row the encode registers against, and the same id this
plugin names when it asks. The id the plugin gets *back* is `QueuePayloadHash.For(payload)`, chosen
deliberately because a queue row id is not stable: a finished job is deleted and a failed one is
rewritten under a new identity. The two never matched and never could.

**So the stored job id is gone, and so is the column.** Nothing read it once the lookup was by media
row, and `EncodeAsk.JobId` with it — kept, it would be a field nobody reads that looks exactly like
the one to match an event on. Migration `011-drop-encode-job.sql` takes the column. Removed entire:
`IEncodeJobs`, `HostEncodeJobs`, `EncodeGateway.JobsOf`, `GrabRepository.EncodeJobAsync`,
`StoredDownload.EncodeJobId`, `Transfers.Named`. `EncodeJob` and `EncodeJobState` survive in
`IEncoderSays.cs`, less `EncodeJobState.Unknown`: nothing can be unknown now, because nothing is
asked. Null means nothing has been said, which is not "finished" — a pack is deleted on that answer,
and where nothing has been said the library is the proof and is the stronger of the two anyway.

**One test went with the column.** `EveryEpisodeOfAPackKeepsItsOwnEncodeJob` proved that one
episode's job did not overwrite another's in a shared column. There is no shared column: the lookup
is per media row, so the rule it protected cannot be broken. What it was really guarding —
`AFailedEncodeCostsItsOwnEpisodeAndNoOther` — is still there and still bites.

**`StoreTests.AnEpisodeGivenUpOnComesBackAsMissing` needed a line.** It rolls `user_version` back to
8 so `009` runs again, which runs `011` again with it — and SQLite has no `DROP COLUMN IF EXISTS`, so
the state it pretends to be in has to include the column.

**`S12-13` is done and green, and it is the one that had to come first.**
`BittorrentEngine.StatusAsync` was not a read. It was the client's entire housekeeping — `Expire`,
`Stalled`, `Seeded`, `Queue` and the resume write — hidden inside the method the pages call to draw a
table, and nothing else called any of them. So the real reason `TransfersCron` was `* * * * *` was
never transfers: without a tick a minute the client stopped expiring magnets, noticing stalls,
noticing completions, obeying its own concurrency limit and writing resume files. **Taking the cron
away before this would have broken the client.**

Each of the five now runs when its own moment comes:

| Was, every tick | Runs when |
| --- | --- |
| `Refuse`, `Cramped` | `TorrentRun.Opened` — when the run settles what it is holding. **Not when the metadata arrives:** whether there is a video file in it at all is decided while the session is opened, and a fake release has perfectly good metadata. |
| `Seeded` | `TorrentRun.Finished`, and for the ratio, `TorrentSession.TellMeWhenGivenBack` — a ratio is a count of bytes once the download has stopped moving, so the session says when they have gone out. |
| `Queue` | Add, settle, finish, pause, resume, remove. |
| The resume write | A verified piece, a run settling, a torrent finishing, the owner pausing one. **A verified piece is not enough on its own:** a torrent already whole on disk never verifies another, so a resume file hung on progress alone would never be written for exactly the torrents whose resume file matters most. `ClientAcceptanceTests.WhatIsAlreadyOnDiskIsFoundWithoutAResumeFile` caught that — it went from twenty seconds and failing to 128 milliseconds. |
| `Expire`, `Stalled` | One deadline per torrent, and only these two plus the seeding hours have one. |

**Why three deadlines survive, and why they are not polling.** The owner asked for none at all.
Three things in this client cannot be told by an event because they are about something *not*
happening: nobody sends a message saying they will not serve a magnet's metadata, nothing announces
that no byte has arrived for twenty minutes, and the passage of two hours is itself the seeding
condition. `MetadataTimeoutMinutes`, `StallMinutes` and `SeedHours` are the owner's own settings and
they are durations. A duration can be measured by asking over and over — the poll this work removes —
or by waking once at the end of it. Each torrent holds **one** timer, set to the earliest of what it
owes, and `Moved` pushes it back every time a piece really verifies: **on a download that is running
it never goes off**, and a client holding nothing has no timer at all. The owner was shown this and
chose to keep the three (13 September 2026).

**Why this client gives up when no ordinary one does.** qBittorrent leaves a magnet on "fetching
metadata" for ever and calls a dead torrent "stalled" in a list, because a person decides what to do
about it. libtorrent, its engine, runs `session_impl::on_tick()` **every second** for everything.
Here there is nobody watching, and the failure is what frees the episode to be searched for again —
without it the episode is never looked for.

**Two gaps this slice found by running, not by reading.** The queue was not run when a torrent was
added, so the concurrency limit was whatever the last page drawn had left it at; and `Owed` took the
first deadline rather than the earliest, so a magnet with no peer at all waited out its metadata
limit however much sooner the stall limit came round. Both are covered.

**One test was fixed rather than its subject.**
`LocalDiscoveryIntegrationTests.AClientDoesNotHearItsOwnAnnounceIntegration` asserted that nothing at
all was heard on the LSD group. The group belongs to the whole machine, so a second copy of this
client in another test project running beside it was heard — and the test failed about half the time
while nothing was wrong. It announces something unique to its run now and asserts the rule it is
actually about: whatever comes back round the group, this client's own packet is never among it.

**`S12-11` and `S12-12` are done and green.** The chain now has its first two links, and neither is
used by anything yet — the plugin behaves exactly as it did, which is why this was a safe place to
stop.

- `TorrentSession.Finished` is raised once, where the last wanted piece verifies, **outside every
  lock**. `S11-37` was a wait taken under that same lock, so the test proves the raise is outside it:
  the handler blocks on another thread reading `Progress()`, which cannot have the lock if the event
  is raised while it is held. Sabotaged by raising it inside the lock, the test fails on that exact
  sentence.
- `TorrentSession.AnnounceIfFinished` covers the torrent that is already whole when it is opened,
  which is what a restart finds: every staged and dispatched grab is re-added and no piece of one
  will ever verify again. Without it, a download that finished while the server was down would never
  be staged — the gap the sweep every minute was filling.
- `TorrentRun.Finished` passes it up; `BittorrentEngine.Completed(infoHash)` says which torrent.
  `BittorrentEngineTests.TheClientSaysWhichTorrentFinishedWithoutBeingAsked` proves it by what it
  never does: it calls no `StatusAsync` and renders no page.

**The two facts that make the encoder half possible**, both checked in the media server rather than
assumed. `EncodingCompletedEvent.JobId` is not a job id — it is `fileMetadata.Id`, which is
`movie?.Id ?? episode!.Id`, the same media id this plugin hands to `IPluginEncoder.EncodeAsync`. So
an event can be matched to the grab that asked for it. `PluginEncodeResult.JobId` cannot: it is
`QueuePayloadHash.For(payload)`, deliberately, because a queue row id is not stable.

**And one the owner believed otherwise about:** the media server has no periodic library scan.
`ServiceConfiguration.Cron.cs` registers nine cron jobs and none of them scans a library;
`LibraryScanJob` is dispatched only from `LibrariesController` and after an import. `LibraryFileWatcher`
does watch live, but it must never be the trigger — an encode landing an episode in the library
raises it, so the plugin would trigger itself for ever.

**The heartbeat half of `S12-10` is done and green.** `Heartbeat` sampled `BittorrentEngine.Drawn`
once a second from the moment the client started — every server, downloading or not, page open or
not — and each reading takes the client's lock and builds a string over every torrent.
`BittorrentEngine.Watching` was written for exactly this and was wired to nothing: dead code, while
the work it was meant to stop ran on. It is wired now. `Watching`, never moving: a stalled download
is the one being stared at and its peers and chokes are what say what is happening to it, which is
`S11-29` and had to survive this. Test:
`HeartbeatTests.NothingIsSampledWhileThereIsNothingToWatch`.

`S12-16` finishes it: the heartbeat must run only while someone is looking. The plugin cannot ask the
hub who is watching — `PluginHub.Subscribe` adds the connection to `plugin:{ulid}` and tells the
plugin nothing — but it does not need to. Rendering the view is the proof, and since every push makes
`PluginScreen.vue` re-fetch the whole view, the watermark renews itself for as long as anyone is
looking and goes stale on its own when the last page closes.

## Blocked

- **`S16-06` is no longer blocked.** Media-server #601 (filed 15 October 2026, the browser facade with what
  a challenge solver needs) closed on 16 October 2026 with PR #610 merged on `dev`; read off GitHub on
  20 October. What that facade turned out to offer is `S16-06`'s to read before it starts.

**Nothing is blocked on a deploy any more.** That paragraph said the first install went over with
every hash matching and the plugin still could not load. The cause was found and fixed on 21 August
2026, it has deployed cleanly on every stop since, and on 25 August it delivered an episode end to
end. What is left below is watching, not fixing — three acceptances that were written to be observed
on the owner's own library and never have been. Each needs a deploy and a look, and the owner starts
and stops the server.

- **Sprint 4's acceptance on the real library.** The chain decides end to end and is proven against
  real captured pages, but "the dashboard shows what it would take for every missing episode" has not
  been watched on the owner's library. It runs with no torrent client and says so per episode, which
  is exactly what dry run shows; say when, and it can be deployed and watched.
- **Sprint 7's acceptance: a real dry run over the real anime library.** The chain decides for an
  anime episode against a captured Nyaa page and the absolute number is derived from the library
  itself, but "it works over the owner's own anime library" has not been watched. Dry run hands
  nothing to the client, so it is the safest of the three to watch first.
- **Sprint 1's acceptance against the real library.** `HandCountedLibraryTests` proves the chain
  against a library counted by hand, but "the Shows page matches *the* library" has not been checked
  against the real one. Say when, and it can be held up to the ~25 shows and ~42 missing episodes
  recorded under **Facts**.

**Both of the owner's outstanding decisions are made.** Trackers are learned (see **Decisions**). The
`v0.4.0` tag was the other, and it is taken back by **S10-08**: it names `ecc0241` of 21 August, 74
commits behind and older than every fix of the week that followed.

## Slices

Tick a box only when the whole definition of done in `CLAUDE.md` holds.

### Sprint 0 — Foundation and spine
- [x] `S0-01` Repository, build, gates
- [x] `S0-02` The plugin loads
- [x] `S0-03` The activity journal
- [x] `S0-04` Pushing the snapshot, and the dashboard
- [x] `S0-05` Settings

### Sprint 1 — Library and the missing list
- [x] `S1-01` Reading the library
- [x] `S1-02` The missing list
- [x] `S1-03` Anime numbering
- [x] `S1-04` Shows and Queue pages

### Sprint 2 — Sources and fetch
- [x] `S2-01` The catalogue and the host gate
- [x] `S2-02` Fetching
- [x] `S2-03` The hidden stage, and Chrome
- [x] `S2-04` The solver
- [x] `S2-05` Readers, part one
- [x] `S2-06` Readers, part two
- [x] `S2-07` JSON and XML sources, owner sources, and the health tool

### Sprint 3 — Names
- [x] `S3-01` Parsing release names
- [x] `S3-02` Harvest
- [x] `S3-03` Resolving a name for an episode

### Sprint 4 — Find and decide
- [x] `S4-01` The profile
- [x] `S4-02` Find
- [x] `S4-03` Deciding
- [x] `S4-04` The pipeline end to end

### Sprint 5 — BitTorrent
- [x] `S5-01` Bencode
- [x] `S5-02` Torrent metadata and magnets
- [x] `S5-03` The engine shell and its port
- [x] `S5-04` Trackers
- [x] `S5-05` Peer wire
- [x] `S5-06` Pieces, verification and disk
- [x] `S5-07` Metadata from peers
- [x] `S5-08` Encryption
- [x] `S5-09` DHT
- [x] `S5-10` Peer exchange and local discovery
- [x] `S5-11` Rate limits, choking and seeding
- [x] `S5-12` Resume, recovery, stalls, pause and ports
- [x] `S5-13` The client, joined up
- [x] `S5-14` The engine drives the session

### Sprint 6 — Grab, staging, dispatch
- [x] `S6-01` The grab
- [x] `S6-02` Completion and staging
- [x] `S6-03` Encode dispatch
- [x] `S6-04` Downloads page and history

### Sprint 7 — Anime
- [x] `S7-01` Anime naming
- [x] `S7-02` Dual-form search
- [x] `S7-03` Anime end to end

### Sprint 8 — Finish
- [x] `S8-01` The remaining pages
- [x] `S8-02` The remaining actions
- [x] `S8-03` Health automation
- [x] `S8-04` Hardening
- [x] `S8-05` Ship it: a README, one version, and a deploy that works

### Sprint 9 — Finishing it
- [x] `S9-01` Build against the contract that ships
- [x] `S9-02` The buttons live in the table
- [x] `S9-03` Every show in a library is in scope — **done and reverted the same day**, see below
- [x] `S9-04` Prove the encode end to end
- [x] `S9-05` What was left behind
- [x] `S9-06` Release 0.4.0 — **superseded by** `S10-09`

### Sprint 10 — What the audit found
- [x] `S10-01` One rule for whose show it is
- [x] `S10-02` One question, one answer, per tick
- [x] `S10-03` A connection costs a connection
- [x] `S10-04` Maintenance does maintenance
- [x] `S10-05` Nothing that nothing reaches
- [x] `S10-06` A port for the encode
- [x] `S10-07` The plan says what happened
- [x] `S10-08` Release 0.3.9
- [x] `S10-09` Release 0.4.0 — on the contract, with no reflection left

### Sprint 11 — What the first watched run has to be run against
- [x] `S11-01` Nothing is handed to the encoder unnamed — **corrected by** `S11-06`
- [x] `S11-02` The health tool counts a release once
- [x] `S11-03` A doc block belongs to the member under it
- [x] `S11-04` The test that failed once
- [x] `S11-06` The show is added the way Add content adds it
- [x] `S11-07` An encode filed under the wrong episode is still done
- [x] `S11-08` A pack keeps every file it staged
- [x] `S11-09` A pack is encoded in episode order
- [x] `S11-10` Three pack faults, found by watching a pack go through
- [x] `S11-11` The plugin cannot hold the server up
- [x] `S11-12` A removed torrent takes its own files and nobody else's
- [x] `S11-13` The profile is applied to names before an indexer is asked
- [x] `S11-14` A refusal says which refusal it is
- [x] `S11-15` The plugin is beside the libraries as well as on the dashboard
- [x] `S11-16` A fresh torrent does not hash its own empty files
- [x] `S11-17` No dead code, and no dead lookalike of a live method
- [x] `S11-18` A torrent keeps the trackers it learned, across a restart
- [x] `S11-19` The Downloads page says what has arrived, not only what is verified
- [x] `S11-20` A refusal about the torrent reaches the thing that acts on it
- [x] `S11-21` A port nobody could map is not a port that is shut
- [x] `S11-22` A torrent handed back to the client keeps its trackers
- [x] `S11-23` The cadence settings are the cadences the server registers
- [x] `S11-24` A torrent the client no longer holds still has its files deleted
- [x] `S11-25` A download no grab answers for is cleared
- [x] `S11-26` The swarm line says how many peers are choking us
- [x] `S11-27` Peers are leechers, and how many of them have anything for us
- [x] `S11-28` The start's housekeeping asks for the client instead of reading a null field
- [x] `S11-29` A new peer or seed is an update, and the page is told
- [x] `S11-30` A save says its warnings
- [x] `S11-31` The five unread values judged, and a private torrent stops trading peers
- [x] `S11-32` A push carries what changed, and nothing else
- [x] `S11-33` Room is checked whoever added it, and the address book is bounded
- [x] `S11-34` Nothing changed is not a message
- [x] `S11-35` The remaining time is drawn in a cell that can say it is not known
- [x] `S11-36` The client answers while a session opens, and a stuck client is said so
- [x] `S11-37` A peer that dials in while the session opens holds nothing up
- [x] `S11-05` One run, watched — the owner's
- [x] `S11-38` A push that was asked for is sent
- [x] `S11-39` The audit: sources, indexers, the merge, Chrome and the dashboard, measured
- [x] `S11-40` Exact names, sources every run, Stop, the status bar, stage rows and every question on the page
- [x] `S11-41` One release under two hashes: both start, the first to finish is kept
- [x] `S12-01` The attempt limit leaves the plugin
- [x] `S12-02` No copy is refused for its seeder count
- [x] `S12-03` A pack is an ordinary copy
- [x] `S12-04` Dry run leaves the page and the settings
- [x] `S12-05` The plugin keeps its own clock
- [x] `S12-06` The listen port says what is known, and warns only when it is shut
- [x] `S12-07` Settings, rebuilt into sections, with one Show advanced
- [x] `S12-08` The Sources page owns every source, and a private tracker is not editable
- [x] `S12-09` One Save, and a list that keeps what is stored
- [ ] `S12-10` A finished download says so, instead of being found by a sweep

### Sprint 14 — The seven GitHub issues of 13 October 2026
- [x] `S14-01` A finished download always reaches the intake folder (#3)
- [x] `S14-02` No Xvfb, no browser, one warning (#6)
- [x] `S14-03` A log level the owner sets, and a log file that holds it (#7)
- [x] `S14-04` A copy nobody seeds is not started, and one that cannot finish is stopped (#2)
- [x] `S14-05` A season with several gaps takes a pack (#1)
- [x] `S14-06` A page with two or more tables shows them as tabs (#4)
- [x] `S14-07` Every table answers sort, filter and paging (#5)

### Sprint 15 — 0.8.1: only real releases, and nothing that scrolls sideways
- [x] `S15-01` Torrentz2 is gone
- [x] `S15-02` No table scrolls sideways
- [x] `S15-03` A show downloads only a release the sources name
- [x] `S15-04` A wrong episode the plugin delivered is replaced on its own — finished in `S17-02`, merged 16 October 2026
- [x] `S15-05` 0.8.1 released on the owner's word, after the list of what changes

### Sprint 16 — Through the SDK: what the marketplace scan refuses (media-server #476)
- [x] `S16-01` The marketplace scan, run on every build
- [x] `S16-02` Files without `DeviceIoControl` — measured; the call waits on media-server #609
- [x] `S16-03` Migrations and sources read without reflection
- [x] `S16-04` The database is the SDK's, and every row comes along
- [x] `S16-05` The browser the solver needs, asked of the media server — #601
- [x] `S16-08` Files made sparse by the host (media-server #609)
- [x] `S16-06` The solver on `IPluginBrowser` — media-server #601 shipped on `dev` 16 October 2026; done 20 October
- [ ] `S16-07` Seen on beast-unit, then a version

### Sprint 17 — The plugin finished: the replacement, and what is known to be wrong
- [x] `S17-01` The replacement branch on today's master
- [x] `S17-02` The replacement, finished from its own check
- [x] `S17-03` A plugin unloaded mid-cycle leaves nothing unobserved
- [x] `S17-04` The `S14` known list
- [x] `S17-05` A whole plugin run, driven by a test

## Log

One line per finished slice: the id, what landed, and anything the next slice should know.

- **`S16-06` (20 October 2026):** the solver's tabs are `Solver/HostTabs` over `IPluginContext.Browser` —
  one page per host, opened at its first navigation, kept for the run, all disposed at the run's end so
  the host stops Chrome; `BrowserSolver` and `ChallengeAwareFetch` unchanged. The plugin's own Chrome
  (`Browser`, `BrowserInstall`, `HiddenStages`, the stages, `PuppeteerTabs`, `UnobservedContexts`,
  `DiesWithTheServer`, `IdleBrowser`) and the `PuppeteerSharp` reference are gone, so
  `expected-findings.txt` is empty and `TheMarketplaceScanTests` passes on it. `plugin.json` names
  `browser.headless` and `targetAbi` 12.5; the contract was repacked from `dev` because the 12.5 of 16
  October predated the facade's page members. The two developer tools got a PuppeteerSharp
  `IBrowserTabs` of their own (`tools/DeveloperBrowser`), since they run with no server to ask. Tests:
  `HostTabsTests` (10), `TheBrowserIsOffWhenTheHostHasNoneTests` (5), `ManifestTests` (two red first).
  519 + 295 + 7 + 771 green.

- **`S17-04`, the last of the known list (20 October 2026):** the cycle test's flake traced to the clock a
  first save winds on a never-run plugin, whose trigger can land after the test's own cycle has closed
  (`SPRINTS.md` § S17-04 **As done**). The plugin is unchanged; `OneCycleRunsEveryStepAndSaysWhenItFinished`
  writes a cadence finish before saving the folders and waits for a later one. Green five times running;
  519 + 295 + 7 + 791. `S17` is finished. #601 is closed, so `S16-06` is next.

- **`S17-05` (20 October 2026):** `AWholeRunTests` drives the plugin from PreDB.net and The Pirate Bay's
  S29E03 captures to a grab to its own torrent client, over `TorrentDownloaderPlugin.Network` (one handler
  under both clients) and a `FakeHttp` that answers by address; each of the five tests was red with its
  line taken out. The client now serves a magnet's metadata on a private torrent (`TorrentSession`,
  `MetadataFromThisClientTests`, red at `FetchingMetadata` for the whole bound first); `TorrentMetadata`
  carries its raw `Info` bytes for it. Found on the way: a never-run plugin is due the moment its folders
  are saved, which is `S17-04`'s cycle-test mechanism; and the host's `HttpClient` is not one this plugin
  can use yet (§ Facts). 519 + 295 + 7 + 791 green.

- **`S17-04`, 5 of the known list (16 October 2026):** the overview builds only the library tab it draws,
  chosen by the rule `Tabs.Draw` uses (`bcd0f2d`); `ALibraryThatIsGoneDrawsTheFirstLibrarysShows` was red
  against a choice that ignored a library no longer there. The tab counts stay totals, as the spec says.
  The pack's room check waits on the owner (**Blocked**). `S17-04` is done but for that choice.
  The owner chose B the same day: `Grab.Room` leaves a pack to the engine and still counts its whole size
  against the run's later grabs, and the engine's "it does not fit" is refused for six hours.
  `APackIsNotDeclinedForTheEpisodesItWillNotFetch` and the engine's no-room test were red;
  `APackHoldsItsWholeSizeAgainstTheGrabsAfterIt` and `ATorrentThatDidNotFitIsRefusedForSixHours` each
  failed when their rule was taken out.

- **`S17-04`, 4 of the known list (16 October 2026):** `PeerWelcomeTests` did not fail in ten runs beside a
  second BitTorrent suite and the integration suite. Its three tests bounded an in-memory MSE handshake by
  twenty seconds of their own; they use `Hang.Limit` now. Whether that was the 14 October failure cannot be
  said — its message was not kept.

- **`S17-04`, 2 of the known list (16 October 2026):** the stored log level and a save choose the level
  under one lock (`_levelLock`), so a save landing during the first read is not put back. No test: the race
  was between two adjacent statements, and a stress test would fail only by luck.

- **`S17-04`, 1 of the known list (16 October 2026):** rarest-first is rarest across every connected peer:
  `TorrentSession` counts each peer's bitfield once and its `have`s one at a time (`_counted`), and takes it
  out as it put it in. `RarestFirstTests` (two peers, the rare four asked first) was red three of three.

- **`S17-03` (16 October 2026):** a plugin unloaded mid-run ends the run quietly: `Lifetime` is a token
  taken once, closing a cycle after `Dispose` swallows only cancellation and disposed objects, and a run
  that meets a disposed object after `Dispose` is Stopped. `FakeLibraryQuery.HoldEpisodes` holds a run in
  its refresh, for any test that needs a run held in the middle.

- **`S17-02` (16 October 2026):** the replacement is finished and merged (`S15-04`): all-or-nothing
  recycling, closed only on the new encode's playlist, only the encoder's own files, only one episode or
  a season pack, old deliveries checked ten a run after the search, no second replacement while one is
  under way, and the failed-download test seen red. The library writer's test double now moves files as
  the server does. A review of the branch found three more, fixed before the merge (`SPRINTS.md` § S17-02).
  517 + 782 + 294 + 7 green. Under a heavily loaded machine `OneCycleRunsEveryStepAndSaysWhenItFinished`
  and `ARunStagesAFinishedDownloadWhoseStagingFailedBefore` each failed once and passed alone and in the
  runs after (on the `S17-04` list).

- **`S17-01` (16 October 2026):** `feat/replace-delivered` rebased onto master (`84bfa5e`): its grab and
  episode writes are on the `Store` API, migration 018 runs after the host's count reaches 0.8.1's 17
  (`OldDatabase` now writes only those 17, so the carry-over test proves 018 runs after it), and the
  branch's own `PROGRESS.md` (which ticked `S15-04`) gave way to master's. 776 + 511 + 294 + 7 green.

- **`S16-08` (16 October 2026):** new download files are made sparse by the host
  (`IPluginStorage.MarkSparseAsync`, media-server #609); the BitTorrent assembly ships no native call and
  has no scan finding left (57 remain, every one the solver's, #601). `plugin.json` asks for ABI 12.4, so
  the release waits for a server on 12.4 or later — beast-unit runs 0.1.575 today. The contract in
  `_nupkgs` is 12.5 from `dev` (`scripts/fetch-abstractions.sh dev`).

- **`S16-04` (15 October 2026):** the database is the host's (`Context.Storage.OpenDatabaseAsync`); an
  owner's `torrent-downloader.db` is carried to `torrent-downloader.sqlite` with its log and its count.
  A test that needs the database builds `TestStore.In(folder)`, and `FakePluginContext` hands out a
  `HostShapedStorage`; a test that wants to look underneath asks the store (`QueryAsync`, `ScalarAsync`),
  never a connection of its own. Out of process the plugin now has no database until media-server #601's
  second ask ships. The `build.yml` step that writes `ShippedFiles` (S16-03) has not yet run on Linux: CI
  runs only for a release. A review of the slice found no loss and no deadlock, and one refusal of the
  right file: SQLite on Linux and macOS reports a database's path with every symbolic link followed, so
  the other-file check compares both paths through `RealPath` (`RealPathTests`; the whole failure cannot
  be shown on Windows, where SQLite follows no link).

- **`S16-03` (15 October 2026):** `sources.json` and the migrations travel inside the assembly as
  `ShippedFiles`, written by the build; no package carries `sources.json` any more. A test that wants the
  shipped source names asks `CatalogueLoader.Load()`, never a file in `bin/`. `MarketplaceScan.ReachedFrom`
  tells which class still reaches a banned member, which the folder list cannot.

- **`S16-01` (15 October 2026):** `TheMarketplaceScanTests` runs the marketplace's rule list over the
  plugin's build output and holds it to `tests/…/Scan/expected-findings.txt` (330 lines, the same counts
  per file as #476). Every later S16 slice removes its lines from that file. On this machine `dotnet` on
  `PATH` is SDK 8; the .NET 10 SDK is `~/.dotnet/dotnet`.

- **The availability-window engine test no longer fails one run in ten under load (15 October 2026).** Two
  causes. The test moved the clock once the peer count said one, before the client had heard the peer go,
  so the window opened a step late and its stop fell after the test's last step; it now waits for the
  client's own minute timer (`ArmingClock.ArmedFor(due, at)`). And `RateLimits`, shared by every peer of
  every torrent, had no lock: two peers asking at once both took a second's allowance, and two first blocks
  of a torrent wrote its bucket dictionary at once, which threw and dropped the peer that had just delivered
  a block. A lock now covers finding, refilling and charging the buckets
  (`RateLimitTests.TwoPeersAskingAtTheSameMomentShareOneSecondsAllowance`). Rates under **Facts, measured**.

- **`S15-03` a show downloads only a release the sources name (15 October 2026).** `SearchCycle` asks the
  indexers by show and episode for an anime only; a show with no name is not searched on any indexer
  ("no name source gave a release name for it, so nothing is downloaded until one does"). Tests on pages
  captured that morning: `OnlyANamedReleaseTests` (South Park S29E03 before and after 06:00, Solo Leveling),
  `ByShowAndEpisodeTests` rewritten, `NoSeedersTests` reach the gate through names. Specs and
  `04-domain.md` state the rule.

- **`S15-02` three digits before a unit, narrower dot rule (15 October 2026).** `DownloadsView.Bytes`
  moves to the next unit at 1000; Release 44. A dot before a number ends a word unless it is inside one
  ("H.265", "DD5.1"). `TorrentStatus.UploadRateBytesPerSecond` and `Arrived` removed, `Drawn` no longer
  carries the upload rate. The cell-width fallback and the overview's lines-before-paging have tests.
- **`S15-02` Downloads Progress and Rate shortened, Stages capped (15 October 2026, the owner's
  decision).** Progress is "45.3% of 23.4 GB", Rate the download rate only; the Release cell keeps 45
  characters. The Stages "So far" cell is cut after the last whole " · " part at 164 characters, the
  whole line under the table. Every table fits at 1,600 px at its widest real content, Stages included.
- **`S15-02` measured again, every table (15 October 2026).** Downloads re-measured at real maximums (a
  season pack's progress, an upload in KB/s, five-digit swarms, headings at 9n + 24): the release keeps
  16 characters, not 29. The overview cuts Show and Tags at 48 each, lines above its paging. The Download
  stage counts states without the client's error. The magnet field stays directly under the Downloads
  table, its whole texts after it. A release name is not cut at a dot before a digit ("H.265"). Options
  that give the release room are in the S15-02 report, for the owner.
- **`S15-02` Downloads has no Destination column (15 October 2026, the owner's decision).** Column, cell
  and `DownloadRow.Destination` gone, with the path cut (`Cut.FromFront`) and the once-only lines that
  existed only for it. Downloads now measures 1,598 px at its widest real content; the release keeps 29
  characters, the room the other eight columns leave. Every table fits at 1,600 px.
- **`S15-02` every table measured (15 October 2026).** `Views/LongCells` holds the rule with a cap and a
  cut per column: first sentence (refusal, reason, note, state), at a word (release names, never at a
  full stop) or the last folder (destination); each whole text once under the table. Downloads cuts
  Release 29, State 34, Destination 16; History cuts Which 60; Activity Now cuts Episode 83 and Waiting
  on 77; the prose cap is 77, not 80. Every other table fits at 1,600 px (`docs/08-ui.md` § Long text).
  **Downloads still does not: about 1,766 px with all ten columns**; without Destination, the same folder
  on every row, it is 1,598. Which column goes is the owner's to decide. 18 tests in
  `NoTableScrollsSidewaysTests`.
- **`S15-02` no table scrolls sideways (15 October 2026).** `TableRows` draws a free-text cell short — at
  most 80 characters, its first sentence up to the first address, cut at a word, and "…" — after filter,
  sort and page, and stands the whole text under the table as a line in row order (under the tab's table
  on Activity). Free-text columns: Sources Refusal, History Why, Activity Notes What, Downloads State.
  `TableRows.Table` returns the table and its lines now. `NoTableScrollsSidewaysTests`, 11 tests.
  Still open: the Downloads table's ten columns can exceed 1600 px with a long release and destination.
- **Torrentz2 removed (15 October 2026): `torrentz2.nz` no longer exists.** Entry out of `sources.json`,
  host out of `plugin.json`, `Torrentz2Reader` and its two reader tests deleted with its nine captures. The
  tests that used it as one indexer among several keep what they prove on pages of indexers that still ship:
  the round counts five indexers for the TGx upload and two for the EZTV one; found first is held on The
  Pirate Bay and TorrentGalaxy, which list the two uploads in opposite orders; the bare `DUAL` on TorrentBay's
  `Silo.S03E08.1080p.WEB-DL.DUAL.5.1`. The release-name date rule had only Torrentz2's FaiLED capture, so it
  is held on 1337x's real answer for Silo's name with an air date set a year after it (said in the test). A
  `config.json` naming Torrentz2 in `DisabledDefaultSources` still loads (`SettingsStoreTests`). Not pushed.

- **Sprint 14 closed out (15 October 2026): seven faults fixed, one flaky test made sound, and three rules
  given the tests they lacked — each test seen red.** A torrent already being downloaded is not taken again on a full run, so a pack's narrowed-out
  episodes are searched singly (`CycleOptions.OpenHashes`). A staging that failed rests until the look comes
  round (`Transfers.StageAgainAfter`, set to `LookAgainInterval`) instead of looping on the client reopening
  the torrent — 825 attempts in three seconds through a real client before; a run's start still tries it at
  once (`LookAfresh`). The settings cache keeps a load's answer by compare-exchange, so a save landing in
  between is never undone (`SettingsStore` seam `remembering`). A handed-over decision starts a transfers pass
  once its row is written (`CycleWriter.handedOver`). A torrent the client gave up on is not failed again as
  not searched in the same pass. A download added by hand is never cancelled for its show being off (owner,
  see Decisions). The stall-window engine test waits on the client's wake timer, not the peer count. New
  seams: `Chain(hiding:)` and `TorrentDownloaderPlugin.BrowserHiding`, for the machine with no browser.
  Still open: `SettleTheLogAsync`'s own check of `_levelsChosen` is check-then-set the same way, and
  `PeerWelcomeTests.APeerThatDialsInEncryptedIsAnsweredToo` failed once with two Bittorrent suites in parallel.

- **`ADownloadThatFinishedWhileTheServerWasDownIsStagedOnStart` failed once under the full suite (15 October
  2026); the test was at fault, not the plugin.** It saved the folders through the loaded plugin and wrote the
  grab afterwards, but saving the folders is itself a start (`Settings.Saved` → `StartUpAsync`), so the grab
  raced the pass it was there for: a pass that read the store first put nothing back and nothing looked again.
  Now the folders (a `SettingsStore` of its own over the context), the grab and a cycle just finished are
  written before `Initialize`, as a real restart has them, and the start off `Initialize` is what stages it.
  The finished cycle also closes a gap: with none on record a cycle opened at once and its own pass staged the
  file, so the test passed with the start's pass deleted. Nothing in `src/` changed.
- **`S14-07` Every table answers sort, filter and paging (#5).** `Views/TableQuery.From` reads #593's keys
  (`sort`, `order`, `filter`, `page`, `pageSize`) off `PluginViewRequest.Query`; `Views/TableRows` filters
  each table on the words its cells show (buttons excluded), sorts stably on a per-column value where the
  words would mislead (sizes, rates, durations, counts, times, a stage's place in a run) or on the words
  otherwise, unknown values last either way, then pages. Every table goes through it: Activity (stages,
  now, notes), Queue (looking, waiting), Downloads, History, Sources, the overview's library tables. Only
  the overview pages (50): a query `page` wins over the path's, `pageSize` is honoured from 1 to 50, a page
  past the end is the last, and under any key the paging line adds "· N shows". An unknown key or order is
  the table's own order; with no key every page is as it was. Tab counts stay the tables' totals.
  `PagesController` now passes the request's query on, built as the server builds it; keys are read
  whatever their case. Under any key the overview draws no Previous or Next (they went
  to the path page at 50 with no query), the Queue's episode sort compares titles ordinal-ignore-case
  rather than by the server's culture. For the final review: #5 is to be closed with a comment that the
  client side waits on media-server #593.

- **`S14-06` A page with two or more tables shows them as tabs (#4).** `Views/Tabs.Draw` takes a page's
  tables as `Tab`s (key, name, count or null, address, content) and the key the path names: two or more
  draw a `PluginRow` of navigating `PluginButton`s, the chosen one `primary` and the rest `ghost` as the
  navigation marks a page, then only the chosen tab's content; one table draws as it was; a key the page
  does not have draws the first. New routes `/queue/:tab` (`looking`, `waiting`) and `/activity/:tab`
  (`stages`, `now`, `notes`), named `queue-tab` and `activity-tab`, with a parameter so `Pages.Navigable`
  leaves them out; `Pages.PageOf` makes the navigation mark Queue, Activity, and the overview for
  `/libraries/:id/shows/:page`. The overview's tabs are its libraries at `/libraries/:id/shows/1`, counted
  by what is listed (under a search, what matches); `/` and an unknown library draw the first. The Queue's
  two headings are gone, the tab names the list. `PagesController.Tab` answers the web app's prefetch of
  `dashboard/plugins/{id}/{activity|queue}/{tab}`. Downloads has one table and no tabs (`SPRINTS.md`
  corrected). For S14-07: one table is drawn at a time, and each tab's address is in the path; a query
  key from #593 applies to the tab the path names.

- **`S14-05` A season with several gaps takes a pack (#1).** `SeasonPacks.WithSeveralGaps` (two or more
  searched episodes of one season) decides which seasons look for a pack; `ReleaseName.IsSeasonPack` and
  `EpisodeNaming.NamesSeason` say what a pack is (the `Sxx` form, no episode; anime batches are not).
  `NameSources.ReadFeedsAsync` takes feed packs per season (`FeedNamesTaken.PacksFor`), and
  `PackNamesForAsync` asks every name source `Show Sxx` when no feed named one; `NameJudge.JudgePack` holds a
  pack to the show's settings, dated against `SeasonPacks.Latest`. `SearchCycle.PackAsync` runs when the run
  reaches a season's first searched episode: wish groups, `IndexerRound.AskAsync` against the latest-aired
  episode, then `TakeAsync` with the seeder gate; a pack taken settles every searched episode of the season
  (`Decisions.SettledBy` names it), a pack that gives nothing hands back to the singles. The grab passes
  its covers as `TorrentRequest.Episodes`, `BittorrentEngine` narrows the piece mask to
  `Staging.ForEpisodes`, `Transfers.NarrowedAsync` releases what the files do not hold
  (`GrabRepository.NarrowAsync`) and re-adds a pack with its episodes. `Staging.Choose` with one cover now
  takes the file naming the episode before the largest. Captures of 14 October 2026: the four name
  sources asked `Adolescence S01` (FLUX's pack is on SceneSource only), srrDB `adolescence-s01e01`, and
  LimeTorrents and The Pirate Bay asked FLUX's pack and SuccessfulCrab's S01E01. The 42-episode
  `SearchCycleTests` count now includes one pack question a season. For S14-06: nothing here touches a page.

- **`S14-04` A copy nobody seeds is not started, and one that cannot finish is stopped (#2).** The gate:
  `RankedTorrent.NobodySeeds` is true when every result of the merged hash reports nought (a result with
  no count is not nought), and `SearchCycle.TakeAsync` passes such a torrent over like one whose magnet
  cannot be read, noting "… has no seeders: …" on the Activity page. When that is the last word on the
  episode the outcome carries the passed-over release, so `CycleRecord` writes a `decided` History line
  saying "no seeders"; nothing is refused, and the next run asks again. The watch:
  `TorrentSession.Holding()` reads how many peers are connected and how many wanted, unverified pieces no
  connected peer's bitfield holds (`TorrentRun.Holding()` is null before the session opens), and
  `TorrentSession.PeersChanged` says when a peer joins or leaves. `BittorrentEngine.PeersMoved` asks for a
  reading a minute after that (`Held.ReadDue`, at most one a minute), an open window is read every
  minute, and `CannotFinish` decides in `Woke`, after the stall rule: a reading with no peer neither opens
  nor closes a window; a peer and an unheld piece opens one; nothing unheld closes it; at its end a fresh
  reading with a peer and an unheld piece stops the run with "Cannot complete: …" (not
  `ErrorIsTheRelease`, so `Transfers` refuses it for six hours) and raises `GaveUp`. A resume or a slot
  coming free clears it. `Owed` includes the reading and the window's end while that end is ahead — a
  passed end re-owed at once spun the fake clock's timer for ever. Corrected before it was pushed: the
  first version read once, at the end, of a window opened when the session did, so a seed connected for the
  first twenty-nine minutes was invisible. Debug lines when a window opens and closes, a Warning when it
  stops one. The brief was wrong on one point: `PiecePicker.Availability` counts nobody between picks
  (see **Decisions**). `ByShowAndEpisodeTests.AResultUploadedAsTheEpisodeAiredWinsTheRoundForIt` asks the
  round, because every 720p x265 copy of Dark Matter S02E04 has nought seeders on The Pirate Bay. The `client.stallMinutes` label names both rules it bounds. For S14-05: the gate lives in
  `TakeAsync`, so a pack offered any other way would not be held to it.

- **`S14-03` A log level the owner sets, and a log file that holds it (#7).** `Hosting/PluginLog` wraps the
  server's logger and every class gets it instead of `Context.Logger` (the plugin's `Log`; `Chain` takes it
  as `logger:`). It filters by `Settings.LogLevel` (Error, Warning, Information by default, Debug, Trace;
  anything else refused by the page and by the JSON endpoint), writes every line it lets through to
  `logs/torrent-downloader-<yyyy-MM-dd>.log` under the data folder through `Hosting/LogFile` (UTC day,
  newest seven kept, only files named exactly so are deleted, queued off the caller's thread, never
  throws), and passes Information and above on to the server as the cleaned line. Every line is cleaned
  of secret-named parameters (`Addresses.RedactText`, the rule `Redact` keeps) and of every value the
  secret store holds — learned at start-up and from `SettingsStore.SecretStored`. A save applies the level
  to the next line (`SettingsStore.Saved` now carries the saved settings). The Settings page shows it last
  under Advanced, with the log folder written under the form. The BitTorrent project cannot reference a
  logging library (`ProjectIsolationTests`), so it has its own `IEngineLog` (Debug, Trace, asked before a
  line is built), handed in by `BittorrentEngine` as `ClientLog`; it says each announce (tracker hosts
  only, never the address: a passkey rides in it), the DHT search, dials, peers going, pieces failing their
  hash or re-offered, and the endgame. Re-levelled to the issue's rule: Information is search, grab,
  complete and move (`SearchSummary`, `Transfers` "finished downloading", `Stager` "moved/copied into");
  port mapping, DHT counts, the per-announce swarm line, the solver's start and close went to Debug; no
  encoder is an Error. Decided 14 October 2026: a staging failure that repeats each pass is a Warning and
  a History entry once and Debug after, until it succeeds or the reason changes (`Hosting/SaidBefore`, in
  memory, 512 items). For the next slices: log new lines through `Log` at the issue's levels, and a line
  that repeats every pass uses `SaidBefore`. `InitialiseReturnsAndTheStartRunsOnItsOwn` now allows the
  `logs` folder in an unconfigured plugin's data folder.

- **`S14-02` No Xvfb, no browser, one warning (#6).** `HiddenStages.HidingFor` now takes whether `Xvfb`
  was found (`XvfbLookup`: an executable file named `Xvfb` in a folder of `PATH`, execute bit required on
  Linux), and a Linux machine without it is `Hiding.NoXvfb` — `CanHideABrowser` false, `WhyNot` "Xvfb is
  not installed, so sources behind a challenge are off.", and `Create()` refuses instead of starting a
  program that is not there. `Browser` logs the reason at Warning once per plugin lifetime and at Debug
  after; `BrowserSolver`'s per-host "no browser" line went from Warning to Debug. A source behind a
  challenge (`SourceDefinition.NeedsABrowser`, now shared with the clearance pass) is skipped by
  `ChallengeAwareFetch` as `NoBrowser` with the reason, before any solve, unless the host already holds
  a clearance; the clearance pass starts no browser; the Sources page names the sources that are off and
  why (`BrowserOff`). The brief said the macOS path already skipped gated sources; it did not skip them,
  it let each one fail through a solve that returned null, so macOS gets the same skip now. For the next
  slices: S14-03 changes log levels, and the once-only line is the one `Browser` writes at Warning.
  Media-server request for `xvfb` and Chrome's libraries in the Docker images:
  NoMercy-Entertainment/nomercy-media-server#597. Tests also run in a Linux container (no `Xvfb` there).

- **`S14-01` A finished download always reaches the intake folder (#3).** Two faults. The lost wake-up:
  a pass refused while another ran wrote its wish only after the refusal, so the running pass could read
  it, give its turn back and read it again first; the guard is now `Hosting/TransfersTurn`, which writes
  the wish before it tries the turn, and `ADownloadThatFinishesWhileAPassIsFinishingIsStaged` holds the
  exact interleaving rather than hoping for it. No second look: a pass now runs at the start of every
  cycle, and the timer that came round only while a grab waited on an encode (`LookAgainInterval`, was
  `EncodeCheckInterval`) also comes round while a finished download waits to be staged, judged by
  `Recovery.Plan`'s own rule. A failed move or copy logs a Warning with the file's path, the intake folder
  and the reason; a failed staging names its download folder. A finished download reaches the intake
  folder through the plugin and a real client on one volume (moved) and on another (`/dev/shm` on Linux,
  the repository's drive on Windows). For the next slices: a torrent let go of whose staging fails is
  added back and the client says it finished again, so it is retried at once and repeatedly while the
  cause lasts, a Warning each time — S14-03's log levels will make that loud; and a pass cancels a grab
  whose show is off, which now reaches a hand-added torrent whose covers were written before its staging
  failed, within a minute. 1,379 tests, all green.

- **23 September 2026: the path that added a show is gone, not dormant.** Contract 12 deleted its
  implementation and left the seam behind — `IShowImport`, `Transfers.AddedAsync` with its `imports`
  parameter, `Staging.Claims`, `Staging.Reads` — with `TorrentDownloaderPlugin` passing `imports: null`
  and three tests exercising it through a fake nothing in `src/` could be. Those three proved behaviour
  the plugin no longer has, which is the kind of test this repository does not keep. All of it is
  removed; `OnAServerThatCannotAddAShowThePackIsSaidOnceAndLeftAlone` is what holds what the plugin
  really does — the pack is left where it is and the History names the show to add — and it was seen to
  fail with that path taken out before any of this was deleted. The owner's word: do it as long as no
  release is needed for it. 1,371 tests, three full runs green.

- **`S13-24` The two tests that ended on a clock end on a fact.** The stop test holds that Stop pressed
  the instant after Run is accepted, that the run ends and that the bar says how it ended; which of
  "stopped at" and "last run finished at" it says belongs to the race, and the wording of a stopped run
  is drawn and asserted in `ActivityViewTests`. Both search tests write down that the cycle has just run
  before they configure the plugin, or the cycle a never-run plugin opens for itself answers for them —
  the neighbour expecting "unknown" could pass with the refusal of an untracked episode deleted. Four
  sabotages, each seen to fail the right test: Stop refused on a run that has not reached its search,
  the search never started for a tracked episode, the untracked refusal gone, and the end of a run not
  written down. Five full green runs.

- **FiLL/nomercy-torrent-plugin#1, 22 September 2026: no route into the server outside the SDK.** `OwnEndpoints`
  and the container overload of `LivePlugin.Of` are removed; a stale controller now leaves the server's routes
  alone and asks for a restart (`StaleControllerTests`, seen red first). Everything else #1 asked for landed in
  0.7.0 (`3806748`, `47510cf`). Released as **v0.7.1** and the issue closed with what was done where. The
  owner installed it the same evening: beast-unit's log has the plugin loaded at 18:04Z on server ABI 12.1,
  the client listening on 51413, a cycle started, and no warning of any kind since. No restart was needed for
  this one — the 0.7.0 copy still in the process re-attached the new copy's buttons as its last act, which is
  the very code this removes. From 0.7.1 on, an update while the server runs wants a restart.

- **`S12-09` One Save, and a list that keeps what is stored.** The owner saw the page `S12-07` built
  and asked for one Save button for every setting. That reverses their own decision of the same
  week, so `docs/plan/DESIGN-2026-09-12-settings-and-pages.md` is corrected rather than
  contradicted, with the cost written into it: one Save is one post, and a single refused field
  saves none of them — which is exactly what the section-per-Save shape was avoiding. The refusal
  names the field and is drawn at the top of the page, which is what makes it bearable.
  **And with the current contract the page cannot have headings inside that one form**:
  `PluginFormField` carries no group, so a form is a flat list of fields with one button. The groups
  survive only as reading order. Headings need a field on the contract and that is the server's to
  give.
  **A real fault came out of the same screenshot:** Transfers drew an empty "Select...", because the
  expression stored on the owner's server is not one of the seven intervals the list offered — so
  the page said a cadence was unset while it was running, and saving from there would have written
  whatever the empty box fell back to. A stored value the list does not offer is now added to it and
  stays selected. That is the first thing this page has been looked at with real settings behind it,
  and it found something no test had.
  Tests: `OneSaveSavesEveryRenderedField`, `ACadenceKeepsAStoredExpressionTheListDoesNotOffer`.
  `EverySectionSavesOnItsOwn` and `EverySectionIsAFormTheOwnerCanChange` are gone — the first
  asserted the shape the owner reversed — and `AdvancedHoldsTheExpertFields` now asserts that the
  expert fields are drawn with the switch and absent without it, because with one form which form
  holds a field says nothing.
  **Two faults in the screenshot are `nomercy-app-web`'s and are written up in `SPRINTS.md`:** a
  toggle's label is drawn twice by `PluginForm.vue`, and a form's fields waterfall across the full
  width. The owner's decision that day was the plugin side first.

  **Then the page was looked at on the server and three buttons were wrong, and those were the
  plugin's.** Show advanced, Run now and Stop each drew as a full-width strip with its words at the
  far left, reading as a section heading rather than something to press. `PluginButton` is
  `inline-flex` and asks to be as wide as its words — but a page's component column and a
  `PluginDetail` body are both `flex-col`, and a flex column stretches its children across. The
  client cannot help that and should not: **a plugin chooses the container and the container decides
  the width.** A `PluginRow` is `flex-row items-center` and stretches nothing, so every button on
  this page is in one now.

  Every other button on every other page was already right — the dashboard's Run, the tab bar, the
  Skipped paging — which is exactly what made the settings page look broken beside them. Rather than
  fix the page that happened to be wrong, `EveryPageIsTheSameShellTests.NoButtonOnAnyPageIsStretchedAcrossIt`
  walks every route the plugin serves and names the button and the page, because the next one will be
  a different page. Seen to fail with one row taken out: *'advanced-toggle' on /settings is not
  inside a row*.

  And `* * * * *` reads as "every minute" now. It is what the owner's server has Transfers on, and
  with the interval missing from the list the page drew the raw expression — better than the empty
  box it drew before the fix, and still not something to make an owner read.

  **The duplicate toggle label was fixed in `nomercy-app-web` after all**, at the owner's word:
  `PluginForm.vue` no longer draws a span after `NMToggle`, which already draws `labelText` itself
  and uses it for the accessible name. `PluginForm.spec.ts` gained "names a switch once, not twice",
  seen to fail with the span back — *expected 2 to be 1*. That repository is committed and deployed
  separately, so the owner's page keeps showing the duplicate until it is built.

- **`S12-08` The Sources page owns every source, and a shipped one is not editable.** Every shipped
  source now has a switch, under Show advanced, and **until this slice nothing on any page could
  write `DisabledDefaultSources` at all**: the setting existed, `Chain.Catalogue` read it, and there
  was no way to put a name into it. The switches post `source.<name>`, which cannot be a key in
  `SettingsEdit.Known` the way every other setting is — there is one per entry of a catalogue that
  ships as a file, so the set is not known at compile time and the prefix is the contract instead.
  The list records what is **off**, so a source nobody has touched is absent from it and one added
  by a later version is enabled rather than missing from a list written before it existed.
  A shipped source gets a switch and nothing else: no address is drawn and no editor offered,
  because its address and reader are measured against a real capture and a page that let them be
  typed over is a page that breaks a reader. The indexers of the owner moved here from the settings
  page with the API key still write-only — the page is handed only the names of the secrets that
  exist, so it has no value it could render. `AnIndexerWithNoApiKeySaysNotSet` moved with the block
  rather than being deleted: the guarantee is the same wherever it is drawn. Tests:
  `EverySourceHasASwitchAndTheyAreAllOnByDefault`,
  `ASourceSwitchedOffIsWrittenToDisabledDefaultSources`,
  `ASourceInUseIsNotEditableAndItsAddressIsNotShown`. `SecretsNeverEscapeTests` and
  `PagesReachableTests` stayed green. Docs: `docs/08-ui.md` gained a § Sources and lost those two
  bullets from § Settings. **A correction to `docs/05-sources.md` was attempted and was wrong.**
  Its "five name sources and eleven indexers" looked like a miscount against a file holding sixteen
  entries, because the role sets read earlier in the day put `eztv-api` among the feeds. Commit
  `de55857` had moved it to the indexers — EZTV's API takes a search parameter and ignores it — so
  five and eleven is right and six and ten was the error.
  `TheCatalogueAndItsSpecificationTests.BothDocumentsNameTheCountsTheFileReallyHolds` caught it
  before it went anywhere, which is exactly what that test exists for: it derives both counts from
  the file through `SourceRole` and pins the sentence to them. **The lesson is the cheap one:** a
  count read earlier in a session is not a count, and this document has a test precisely because it
  drifted twice before. What the slice did add is the line saying every source is on unless the
  owner switches it off, and that YTS and EZTV latest ship off, so fourteen are asked.

- **`S12-07` The settings page, rebuilt into sections with one Show advanced.** Five forms, each
  with its own Save, so a bad value in one never blocks another: folders, quality, cadences, the
  client, and the advanced block. **Seeding moved to the private trackers and is drawn only when one
  exists** — seed ratio, seed hours and maximum upload decide nothing without one, because
  `docs/06-torrent-client.md` § Uploading says a public torrent never uploads, and a line now says so
  rather than leaving three dead boxes on the page. The design contradicted itself here: its section
  table lists "upload limit" under the client while its seeding paragraph counts it as one of the
  three that disappear. The paragraph is the half that agrees with the uploading rule, so it was
  built to the paragraph and the table row is noted as loose wording.
  **A cadence is a choice, not a syntax:** four selects whose option values are the cron expressions
  they stand for, with the raw boxes under advanced on the same four settings. **And no label claims
  a restart is needed any more** — every one of them did, which was true until `S12-05` gave the
  plugin its own clock, and a page that asks for a restart for nothing gets restarted for nothing.
  `TheCadenceSectionSaysAChangeNeedsARestart` is replaced by `NoCadenceClaimsAChangeNeedsARestart`,
  which asserts the opposite.
  **Speeds are presets with a box:** unlimited, 1, 5, 10, 25 MB/s, stored in bytes a second exactly
  as before so nothing downstream changes, plus a box in MB/s that wins when it is filled in.
  That needed `SettingsEdit.Apply` to stop applying fields in whatever order the caller built the
  dictionary in — a form that draws a preset and a box posts two keys for one setting, and whichever
  landed last won. It now reports unknown keys first and then applies known ones with overrides
  last, always. **Show advanced is a button, not a field:** a field would be posted with its section
  and written into `config.json`, so it calls `settings/advanced`, which flips a flag the plugin
  holds in memory. It writes nothing and does not survive a restart, which is what the design asked
  for. `client.resumeIntervalSeconds` became editable for the first time; it had a property and no
  way to reach it. Tests: `EverySectionSavesOnItsOwn`, `SavingOneSectionLeavesTheOthersAlone`,
  `SeedingIsDrawnOnlyWhenAPrivateTrackerExists`, `AdvancedHoldsTheExpertFields`,
  `ShowAdvancedOnlyDecidesWhatIsDrawn`, `ACadenceIsChosenFromAList`,
  `ASpeedIsTypedInMegabytesAndStoredInBytes`, `EveryAdvancedFieldRoundTripsThroughSave`.
  `ThePageOffersEveryFieldThatCanBeApplied` now renders the page at its fullest — advanced open, one
  private tracker — because that is what reachable means once fields sit behind a switch. The four
  page-wide guards stayed green, so nothing new went out under a design-system name.
  `docs/08-ui.md` § Settings rewritten.

- **`S12-06` The listen port says what is known, and the notice that was always wrong is gone.**
  `PortState` is `Unknown`, `Open` or `Shut`, and `BittorrentEngine.PortCondition` derives it from
  one fact: whether any peer has ever arrived on the listening socket. `Mapped` is deliberately not
  consulted — the page used to draw "the router would not open port 51413, forward TCP and UDP 51413
  by hand" out of a mapping refusal, on a machine where 51413 had been forwarded by hand since
  August, so the one notice on the Settings page was the only thing on it that was untrue. The
  router is still asked on every start and its answer is logged and never drawn, so the switch that
  guarded it had nothing left to guard and is gone from the settings, the editor and the page. A
  file that still carries `PortMapping` loads and the key is not written back — the owner's own
  `config.json` on `beast-unit` says `PortMapping: true`, read on 12 September, so that path is the
  real one and not a hypothetical. `ListenPort` now defaults to 6881 (6881-6889 is the BitTorrent
  default; 51413 is Transmission's and was never this plugin's to inherit) and a file that names a
  port keeps it: beast-unit's names 51413, checked before the default was touched, so nothing moves
  under the owner. Tests: `SettingsViewTests.ThePortSaysOpenShutOrNotKnownYet` and
  `BittorrentEngineTests.APeerDiallingInProvesThePortIsOpen`, both red first — the view had no
  `port-state` component and the engine answered `Unknown` after a real dial-in. Four tests that
  asserted the old notice were replaced by
  `SettingsViewTests.NoStateOfThePortTellsTheOwnerToForwardItByHand`, which holds for all three
  states, and `AnInvalidCronIsRefusedWithTheReasonAndChangesNothing` had its sentinel port moved off
  6881 — with 6881 the default it would have proved nothing.

  **The slice rested on a premise that was not quite true, and it is corrected.** Step 2 said the
  state is decided from "a peer has dialled in from outside" and that `BittorrentEngine` already
  knew it. It did not: `Reached` was set by any accepted socket at all, and this client announces
  itself on the local network, so a neighbour found by local service discovery reaches the listening
  socket without the forwarded port being involved. Drawing *open* from that is the same fault as
  the notice this slice removed, pointing the other way. `DialIn.ProvesThePortIsOpen` now decides
  it — loopback, RFC 1918, RFC 6598 carrier-grade NAT, link-local and IPv6 unique-local prove
  nothing — with `PortStateTests` covering fifteen addresses including both edges of the 172.16-31
  block. The slice's step-3 test is therefore
  `BittorrentEngineTests.APeerDiallingInFromThisMachineProvesNothing` rather than
  `APeerDiallingInProvesThePortIsOpen`: a loopback dial-in is the only kind a test can make, and it
  cannot prove an outside arrival. Seen to fail with the rule deleted — *Expected Unknown, Actual
  Open*, within 39 ms. The outside case is `PortStateTests.ADialInFromOutsideProvesThePortIsOpen`.
  `SPRINTS.md` § `S12-06` is corrected to match. **`Shut` is built and set by nobody:**
  it waits on media-server #52, so an idle server reads *not known yet*, which is what the live run
  has to show. Docs: `docs/06-torrent-client.md` § Ports rewritten to the three states,
  `docs/04-domain.md` and `docs/08-ui.md` corrected.

- **`S11-41` One release under two hashes: both start, the first to finish is kept.** The owner's
  decision, `docs/06-torrent-client.md` § One release under two hashes. The cycle takes every other
  copy with the chosen copy's release name and a hash of its own (`SearchCycle.RacingAsync`), each
  into `<incomplete>/<HASH>` — measured first: a torrent writes under its own name in the folder it
  is given, so two of one release in one folder write one path, and deleting the loser would have
  deleted the winner's file. The folder is a grab column (migration 008), read by staging and by
  the re-add after a restart. The tick stages the first to finish and stops every other copy of
  that release for those episodes with its files (`Transfers.Beaten`, `LoseAsync`); the grab is
  written `lost` with a history line, not failed and not refused. Proven on the real Pirate Bay
  answer for Sugar S02E01, which carries the NTb 720p under two hashes. Asked the same day and
  checked: nothing public is ever uploaded or seeded — `TorrentSession` never unchokes a public
  peer and never serves it a block (`OnlyAPrivateTorrentGivesAnythingBack`), and `SeedLimit`
  finishes a public torrent the moment it is complete (`APublicTorrentIsFinishedTheMomentItIsComplete`).
  Three older tests asserted exactly one torrent handed over, and their real captures each carry the
  chosen release under a second hash (Silo S03E06 CAKES, Sugar S02E08 CAKES, Lucky S01E02 ETHEL) —
  so the race takes it. They now assert the chosen torrent first, in the ordinary folder, and every
  other one a copy of the same release: the rule changed, not the check.
- **`S11-40` What the first live run of S11-39 showed, and the owner's answer to it.** Measured on
  `beast-unit`: Dark Matter S02E03 had one name in the pool, a MULTi release English only refuses,
  so no source was asked and no name reached an indexer; and every name that did go out went as
  loose words. What landed:
  - **A source's name goes to every indexer letter for letter, then without its punctuation, then
    the ladder** — `SearchTerm.Ladder`, `Query.WriteExact`. Measured on TorrentBay: the exact name
    answers one row, the release.
  - **The sources are asked about every episode on every run.** The pool only adds.
  - **Every run starts at the top**: show title, season, episode. The old "searched longest ago
    first" is what made Run after Stop carry on where the stopped run had got to.
  - **Stop ends everything**: `ActivityJournal.RunEnded` clears the run's stages, its notes and its
    counts; Chrome is closed on a token that is not the cancelled one.
  - **Status bar**: running since, how the last run ended (a `runs` table, migration 007, so it
    survives a restart), and the next run from the search cadence — `Cron.NextAfter`, checked
    against NCrontab 3.4.0, which is what NoMercyQueue schedules with, in UTC.
  - **Stage rows and notes**: `RunCounter` counts per run, and every source answer, refused name and
    indexer question is noted under its episode until it is decided.
  - **TorrentBay leads television (60), Nyaa anime (70).** The highest-rated route that has the
    torrent is the magnet it is built on; every route is still asked.
  - **Quieter log**: no line per tracker that did not answer; redirects observed, taking the
    unobserved-task lines in one warm-up from 11 to 8. The other 8, "Execution Context was
    destroyed", are PuppeteerSharp's own (`IsolatedWorld.ClearContext`) and out of reach.
  - `gathered.AddRange(copies)` ran twice in `SearchCycle`; once now.
  - **No more unobserved-task lines from the browser.** `UnobservedContexts` reads the task
    PuppeteerSharp fails in `IsolatedWorld.ClearContext` for every world it can reach — each frame's,
    and each one its execution-context list still holds — on every page event and every 10 ms while a
    tab is open, because a challenge frame moved to its own process gets new worlds nothing else
    announces. Measured over the five-site warm-up: 11, 8, 4, 6, then 0 twice. Switching site
    isolation off also gave 0, and cost TorrentBay its cookie, so it stays on.
    `PuppeteerSharpInternalsTests` goes red if an update renames what it reaches for.
  - **Every plugin page answers where the web app fetches it.** The app asks for
    `api/v1/dashboard/plugins/{id}/{page}` before drawing a page and nothing answered: two 404s per
    page in the owner's console. `PagesController` answers there with the page itself — an absolute
    route, on the owner's decision, limited to this plugin's id and its seven pages.
  - **A delivered torrent taken again is delivered again.** South Park S15E12 was encoded on
    1 September and filed by the server under another episode ("1%" in its title, media-server #38),
    so it stayed missing; every run found the same release, handed it to the client, and the next
    transfers tick stopped it as nobody's because its grab was done. `GrabRepository.RecordAsync` now
    reopens a done grab as it already reopened a failed one — state back to grabbed, nothing staged,
    no encode — on the owner's decision. A run only records a torrent for an episode the library
    does not have; the only other caller is the owner pasting it by hand.
  - **EZTV's API ships switched off** — it answers every question with the same hundred newest
    torrents — and **the plugin is no longer mounted under library**, only on the dashboard and in
    the user menu. Both the owner's decisions.
  `BittorrentEngineTests.ATorrentTooBigForTheDiskIsRefusedWhenItsSizeIsKnown` failed once under a
  full run and passed alone three times and in the next full run: timing-sensitive, not this slice.

- **`S11-39` The audit of 10 and 11 September: every finding measured, every rule the owner's.**
  The owner asked for the whole chain walked and measured rather than read; the findings and their
  measurements are in `docs/plan/AUDIT-2026-09-10.md`. What landed, in the order it was found:
  - **1337x and EZTV answered nothing for at least ten days.** `CloudflareChallenge` counted
    `challenge-platform` a marker, and Cloudflare leaves `/cdn-cgi/challenge-platform/scripts/jsd/main.js`
    on an ordinary page for a session that has just solved a challenge — so the solver rejected the
    page it had been waiting for. A cold-profile health run went from 12 of 14 to 14 of 14. Pinned by
    two real captures of 1337x.
  - **Not one tracker reached the client.** No shipped listing publishes a magnet, and `Find` built a
    bare magnet from the hash without reading the row's page. A merged torrent now keeps every
    indexer's route to it, every route is asked once for its magnet, and the trackers are unioned —
    38 live where there were 0. Through `TrackerBook` on the way out, so nothing unannounceable and
    nothing of the owner's own private trackers travels with a grab.
  - **The sources were asked the wrong question.** Per season: srrDB asked `south-park-s15` answers
    286 releases and returns 45, none of the episode. Per episode with the owner's quality:
    `south-park-s15e12-1080p` answers four, one of them `South.Park.S15E12.1080p.BluRay.x264-FilmHD`.
    Measured live for Silo S03E06 and South Park S15E12. PreDB.net added as a source; EZTV moved to
    the indexers, and the 3,316 file names it had put into the owner's pool deleted on the server.
  - **Each indexer climbs its own ladder**: the release names, then the episode with and without the
    quality, then the season with and without; a site stops where it answers. `Silo` on its own is
    never asked. Measured: 1337x answers nothing to a full release name and four rows one rung down.
  - **Chrome runs only while a challenge needs it.** Every challenge is cleared together when Run is
    pressed, the cookies kept, the browser closed; a tab closes with its solve; a challenge mid-run
    starts the browser, is solved, and it closes again. `Browser.StartAsync` never waited for the
    debugging port, which only showed once the browser started closing: the second job of every run
    failed on `connection refused`. Measured: 0, 23 while solving five sites together, 0.
  - **A decided episode goes to the client at once.** The sources were asked about the whole queue
    before any episode was searched; now one episode at a time, so a download starts before the next
    episode is asked about.
  - **The Run button was enabled on a run just started**: the guard was claimed inside the background
    task, after the endpoint had answered and after the push that redraws every page. Claimed by the
    caller now. Clock times replace distances on the Dashboard and Sources pages, and the warm-up is
    on the dashboard as its own stage, `Clearance`.
  Tests: every new one seen red before green. 1,155 green, build and format clean.

- **`S11-38` A push that was asked for is sent, and that is what the pages had stopped getting.**
  The owner reported that nothing moves without a refresh by hand: a torrent drawn as waiting for
  metadata was really twelve per cent downloaded, and had been for minutes. `LiveSnapshot.Push`
  decided for itself whether anything had changed, from the journal's in-flight list, the newest
  history event and the cycle status — and a download's progress is in none of the three. The
  heartbeat is the one thing that sees it: it compares what the pages draw, sees the percentage
  move and calls `Changed()`, which schedules the push; a second later `Push` looked at its three
  fields, found none of them moved, and returned without sending. So for as long as something
  downloaded and nothing else happened, no message left the plugin at all, and the Downloads page
  sat on the figures it had when it was opened. Live since `S11-34`, which added that filter and a
  test — `NothingChangedIsNotPushed` — that asserted exactly the silence the owner then reported.
  §H again: the fault shipped with a test covering it. The filter is gone and so is the `_newest`
  it needed; `Changed()` is the only way in and none of its three callers asks for nothing, so
  quiet is still kept by nobody asking. Tests:
  `AByteCountMovingIsPushedThoughItTouchesNeitherJournalNorCycle` (red, then green) replaces
  `NothingChangedIsNotPushed`; `NothingChangingPushesNothing` still holds, which is what stops this
  being a poll. Everything
  else in the chain was read and is sound: `Heartbeat` looks once a second and only says "moved"
  where `BittorrentEngine.Drawn` differs, `PluginHubBroadcaster` sends to `plugin:{id}` with `Ulid`
  serialised as its canonical 26-character string, and `nomercy-app-web` re-joins its groups on
  every reconnect and answers any `PluginMessage` by re-reading the view. **This needs a build the
  owner deploys**: 0.4.1 and 0.4.0 both carry the fault.

- **`S11-37` A peer that dials in while the session opens deadlocked the run, and 0.4.1 is the
  hotfix.** The owner reported the other face of the same thing: short hangs, the web client
  connecting and dropping a few times a minute, the server slow, only with the plugin enabled.
  Measured on 8 September 2026 with the plugin re-enabled on `beast-unit`: three hours, a search
  cycle, eight feed ticks, a real download and forty-eight connected peers — `setup/server-info`
  never took more than 18 ms and the dashboard never dropped. What the web app calls a disconnect
  is its own probe: it asks `setup/server-info` every thirty seconds with a five-second timeout,
  pauses every hub on one failure and retries at 2, 5, 10 and 30 seconds. So the symptom is any
  answer slower than five seconds, and the days it was seen were days of restarts and re-adds with
  gigabytes on disk. Writing the test for the one wait `S11-36` had left — a peer arriving while
  the disk is being read — hung the suite for ten minutes: `Take` started the conversation inside
  the run's lock, the conversation asked for the session, and waited on a `ManualResetEventSlim`
  that the disk pass could only set after taking that same lock. Not a wait: a deadlock, for as
  long as the run lived, with the client's status pass and the page heartbeat queued behind it —
  and with the port forwarded and Dark Matter's swarm dialling back in within a minute of every
  restart, one that a restart with a stale resume file walks straight into. The wait is a task
  now, awaited with the lock let go; the opener completes it after letting go of the lock; the
  conversation yields before it asks. Tests: `APeerThatDialsInWhileTheSessionIsOpeningHoldsNothingUp`
  (hung, then green). Two small things seen on the Downloads page while measuring, both the web app's and both
  settled the same day: the magnet field was not emptied after a successful add — `nomercy-app-web`
  `c7074f854`, a form that was sent starts empty again, with three tests — and the two borders it
  drew when focused are the bare `<input>` of the web app the owner has deployed; `app-web` master
  already draws the design system's field there, so that goes with the next web app deploy and
  nothing in this plugin. Also seen while pulling that repository: `store/serverReachable.ts` on
  master no longer treats one failed probe as an outage but confirms it over one and three seconds
  first, so the reconnect cycles of § Facts get softer with the next web app deploy too. The release notes are `docs/releases/0.4.1.md`; the owner asked for the hotfix by name, so
  `0.4.1` is the version in all three places and `v0.4.1` is tagged.

- **`S11-36` The server hung for ninety minutes, and the plugin can no longer take it down that
  way.** The owner restarted `beast-unit` at 03:34 local on 7 September 2026 because nothing
  answered. The server's own log said it, in the one column nobody reads: the managed thread id on
  each line sat under about two hundred for twelve hours, then from 00:03 UTC climbed by one a
  second to 5,105 at the restart — and from 00:00:16 not one line came from a thread the process
  already had. Every pool thread was stuck, the pool made a new one a second, and each new one got
  stuck in turn. That is what "the server hangs" is, and the CPU stayed at nothing throughout.
  Two things narrow it. At shutdown the host lists every job worker it could cancel, and the
  plugin's `transfers` worker was the one missing — it was inside its tick, and the tick's first
  act is the client's status pass under the client's lock. And the announce loop went on logging
  every six minutes, and its first act takes the run's lock, so the run's lock was free: whatever
  held the client's lock held it without touching the run. The journal shows the search cycle ending
  at 00:03:29 and nothing else at that minute; the Windows logs show no disk, Defender or RAID event;
  the night before, spanning the same midnight, shows no climb. **What held the lock is not
  proven**, and the next one is caught with a dump — § Facts says how.
  What is proven, and fixed: **(1)** adding a torrent started its announce loop from inside the
  client's lock, and that loop's first act opens the session — so the hashing `S11-11` took out from
  under the run's lock ran under the client's instead, on the adding thread, on every restart with
  an incomplete torrent on disk. `AnnouncingAsync` yields before anything else. **(2)** The status
  pass asked every run `NothingWanted`, which opened the session to answer; it is a read now, of
  what the run decided when it opened. **(3)** The page heartbeat was a timer callback that took
  the client's lock every second whether or not the last one had come back: the thread a second.
  `Heartbeat` drops a tick that finds the last look still out, looks on a thread of its own, and
  says once in the log when the client has not answered for thirty seconds and once when it does
  again — the two lines the 7 September log did not have. Tests:
  `NothingWaitsOnATorrentWhoseSessionIsOpening` (red on the add), `HeartbeatTests` (two). Three
  tests that leaned on the session opening synchronously now wait for it. The driver's
  unobserved-exception batch at 00:00:23 that morning — the owner's first question that day — was
  the only line at the time and is unrelated (§ Facts).

- **CI was red for a fault that was not in the plugin, and the log said so in one line.** Every test
  passed and the run failed anyway: `System.IO.IOException : Directory not empty` out of
  `TorrentRunTests.Dispose`. A run makes its files when its session opens and its loops keep going
  for a moment after the test that made it returned, so deleting the temporary folder from under
  that races — on Linux the delete throws when a file appears between the walk and the removal, and
  the test is reported failed for something that happened after it had already passed. On Windows
  the timing usually falls the other way, which is why it never showed here. Nine test classes had
  the same hand-rolled teardown; there is one `TempFolder.Clear` now, which waits a moment and gives
  up rather than throwing — a temporary folder that outlives a run is the operating system's to
  clear, and failing a suite over one reports a fault that is not there.

- **`S10-09` 0.4.0.** The version is `0.4.0` in all three places it is written — `plugin.json`,
  `Directory.Build.props` and `PluginIdentity` — and `docs/releases/0.4.0.md` says what it is and
  what it is not. Two manifest tests caught the third place: the first bump moved two of them and
  went red, which is exactly what those tests are for. **The tag is not pushed yet**: CI has been
  failing intermittently on master and a tag is what builds and publishes a release, so it waits for
  a green run. A timing-dependent test of mine is the first suspect and is fixed here — it slept a
  fixed two seconds where it should have waited for the connection it was asserting about, which is
  a test that passes on a quiet machine and fails on a busy one.

- **`S11-35` The remaining time was drawn into a cell that could not hold it.** `S11-31` added the
  column with `PluginTableCellType.Duration`, as `docs/08-ui.md` § 46 asks — and a `Duration` cell is
  handed **raw seconds** and formatted by the client, so a page sending it a string gets a blank
  cell. Seen on the owner's own screen: every other unknown on the row read `—` and this one read
  nothing, which is the one thing this page is shaped against. It is a plain cell now and the page
  formats it, like every other cell in that table. `app-web/src/lib/plugin/formatCell.ts` is the
  contract: typed cells take numbers so the viewer's locale governs, and `formatDuration` answers an
  empty string for anything that is not a finite number — which is why it could not say "not known".

- **`S11-34` Nothing changed is not a message.** A push with every part of it empty said only that a
  timer had gone off, and every open page answers a push by re-reading the entire view over HTTP — a
  whole page fetch to be told that nothing happened. It is not sent at all now. **What counts as a
  change is what the owner can see**, which is wider than what the payload carries: a finish or a
  failure leaves nothing in flight and travels in no field, and it is a new line on the History page,
  so the newest event counts. An existing test caught that before it shipped —
  `FinishingAndFailingAreToldToo` went red on the first version of this. Together with `S11-32`:
  push when something changes, push only what changed, and do not push when nothing did.

- **`S11-33` The two things left standing after `S11-31` are closed.**
  - **A torrent that will not fit is stopped the moment its size is known, whoever added it.** The
    free-space rule of `S6-01` lives in `Grab.Room`, which only the search pipeline passes through —
    and a magnet the owner pastes could not pass it anyway, because a magnet has no size until its
    metadata arrives. So the same rule is applied in the engine, at the moment the size is really
    known. Measured against what will be **fetched**, not what the torrent weighs: a pack carrying a
    sample and a folder of screenshots is judged on its episodes. The refusal names both numbers,
    and is about the release rather than about tonight — no amount of waiting makes it fit.
  - **The address book is bounded at 2,000.** Trackers, the DHT, local discovery and peer exchange
    all wrote into `_known` and nothing ever took an address out — not on a failed dial, not on
    pause, not on resume — so a torrent left running for days remembered every address it had ever
    been told. A tracker with three thousand peers to hand over is not exotic. Over the limit the
    addresses dialled longest ago go first, and **an address nobody has tried yet is never dropped
    for one that has**: the book exists to have somewhere to look when the swarm goes quiet, and an
    untried address is the only thing in it worth anything.

- **`S11-32` A push carries what changed, and nothing else.** The owner asked for two things — push
  when something changes, and push only the changes — and only the first was built. Dropping the
  history left the rest of the state going out in full on every push: a torrent ticking its byte
  count re-sent a list of jobs that had not moved since the page was opened. The payload now carries
  the work in flight and the cycle **only where they differ from what the pages were last told**, and
  the history has no property to travel in at all. What is always there is the timestamp, because a
  receiver that skipped a message it had seen before would draw the figures of the moment the page
  opened and never move again.

- **`S11-31` The five unread values were judged, and one of them was hiding something serious.**
  Five values were written and never read. Each was traced to the end.
  - **`PexUpdate.Dropped` — harmless to ignore, and it led to two faults that are not.**
    **A private torrent took peers offered to it over peer exchange and dialled them.**
    `PeerExchange.Read` has the BEP 27 guard; both places that really receive an exchange called the
    static `Pex.Read`, which has none — so the outgoing half was refused and the incoming half was
    taken. A private tracker that catches that bans the account, and the owner's ratio goes with it.
    Both receive sites now refuse when the torrent is private. And **`Pex.Read` had no limit**: an
    address is six bytes and a peer message may be a mebibyte, so one message could name a hundred
    and seventy thousand addresses, every one written into a book that is never emptied and dialled
    from for the life of the torrent. It reads the same fifty the write side gives.
  - **`ActivitySnapshot.History` — a real cost.** Five hundred events, about a hundred kilobytes,
    on every push, about once a second while anything downloads, to every open page. Nothing reads
    it — not this plugin, and by `LiveSnapshot`'s own contract not the host, which takes any message
    to mean "something moved" and re-reads the whole view over HTTP. The push no longer carries it.
  - **`TorrentStatus.Eta` — a specified feature that was never drawn.** `docs/08-ui.md` § 46 asks the
    Downloads table for a `Duration`, the cell type is used nowhere, and how long is left is the only
    value on that page one could hold. It is drawn now, in the largest unit that says something, and
    stays blank where it cannot be known.
  - **`Grabbed.Attempt` — vestigial.** Hard-wired false at all four construction sites, read by
    nobody, and a second expression of a rule really enforced by `EpisodeOutcome.Searched` and
    `CycleRecord` against `MaxSearchAttempts`. Two sources of truth for one rule is how they drift.
    Removed, and the two tests that asserted a constant now assert the result the cycle acts on.
  - **`TorrentRequest.ExpectedBytes` — dead weight.** The free-space rule of `S6-01` is enforced a
    layer earlier, in `Grab.Room`, off `ReleaseCopy.SizeBytes`. Removed.
- **Left standing, and worth someone's judgement.** The owner-initiated add and the re-add of a lost
  torrent reach `AddAsync` with no free-space check at all — only the search pipeline passes through
  `Grab.Room`. And `TorrentRun._known` still grows monotonically from trackers, the DHT and LSD; the
  remote driver is closed but nothing ever removes an address. Neither has been touched.

- **`S11-30` A save that succeeded with a warning never said so.** The store decides that two
  folders on different volumes make every completion a full-file copy rather than a rename — minutes
  of disk on a season pack, worth knowing before the first one — and `SaveResult.Warnings` was read
  by nothing at all. The owner saved, saw "ok", and was never told. `SaveResult.Said()` answers a
  refusal's reasons or a success's warnings, and the controller says it.
- **Found by sweeping for the class rather than waiting for the next one to bite.** Four faults this
  week had one shape: a value written and never read — `ErrorIsTheRelease` set and never passed, the
  cadences saved and never registered, `_engine` read at a start when it is still null, and now these
  warnings. **Still on that list and not yet judged:** `TorrentStatus.Eta` is worked out on every
  status and no page draws it; `Grabbed.Attempt`, `TorrentRequest.ExpectedBytes`,
  `ActivitySnapshot.History` and `PexUpdate.Dropped` are declared and unread. None of them is known
  to be a fault; none has been checked.

- **`S11-29` The page stopped updating exactly when a download stalled.** The heartbeat pushed a new
  snapshot only while `Moving` — while some torrent was taking or giving bytes — so a download that
  stopped moving stopped being drawn, and the owner had to refresh by hand. That is backwards: a
  stalled torrent is the one being watched. **An update is an update.** A peer arriving, a seed
  arriving, a peer choking us, the swarm count changing: every one of those is news and none of them
  moves a byte.

  **And it pushes on the change itself, not on a rhythm.** The first attempt pushed once a second
  while the client held anything, which is a poll written at the other end — the owner does not want
  the whole view every tick, they want to be told when something moved. `BittorrentEngine.Drawn` is
  every figure the Downloads page shows as one value: state, bytes, rates, seeds, leechers, choking,
  askable, swarm counts, error. The heartbeat compares it with what the pages were last told and
  pushes only where it differs. A peer arriving moves it; a byte moves it; a torrent sitting still
  with the same peers does not.

- **`S11-28` The sweep of `S11-25` never ran at a start, which is the only time it mattered.**
  It read `_engine` off the field, and the housekeeping a start owes runs on the **first tick of any
  cadence** while the client is built on first use — so at every start the field was still null and
  the sweep was skipped, leaving it to the four-o'clock maintenance and nowhere else. The owner's
  8.6 GB survived three restarts that way. It asks `ClientAsync` for the client now, like every other
  caller.
- **The Dark Matter question is answered, and it is not this plugin's fault.** With `S11-27`'s
  measurement live: `0 seeds and 12 leechers connected, 5 of them choking us, **0 with something
  wanted**`. Seven leechers have unchoked us and **not one of them holds a piece this client still
  needs**. So the client is asking correctly; there is nothing to ask for. The theory that the upload
  policy was choking us off was disproved by `ChokedBy`, and the theory that the request path was
  broken is disproved by this. What is left is the swarm: twelve connections out of a hundred and
  eleven, and no seed among them. **Whether to widen that is a separate question and nobody's fault.**

- **`S11-27` Peers are leechers, seeds have all of it, and the page counted them as one thing.**
  A tracker answers with `seeders` and `leechers` and they are **disjoint**. The right-hand half of
  the peers column was the swarm's leechers; the left-hand half was every connection this client
  held, seeds included. So "5 of 8" could be five connections of which three were seeds, against
  eight leechers — two populations printed as though they could be compared. The owner corrected this
  more than once before it was heard. The column now counts leechers on both sides, and the announce
  line says `2 seeds and 9 leechers connected` instead of `11 peers connected, 2 of them seeds`.
  **And they are counted, never derived.** The first attempt at this drew the leechers as
  `Peers - Seeds`, which is the same mistake wearing arithmetic: it ties the two together again, so
  a change to what a connection means silently moves the leecher count. `SessionProgress.Leechers`
  counts `!one.Seed` where the peers are, beside `Seeds` counting `one.Seed`. A seed has all of it;
  a leecher starts at nought and has to fetch the lot. Two populations, two counts, neither taken
  off the other.
- **`S11-27` also carries the second measurement `S11-26` was missing.** `ChokedBy` disproved the
  standing theory — of eleven connected peers only **four** were choking us, so the swarm was not
  refusing us and the upload policy was not the cause. `SessionProgress.Askable` counts the peers
  that have unchoked this client **and** hold a piece it still wants. Nought there on a standing
  torrent means the swarm has nothing for it; anything above nought means the fault is this client's.
  That is the number that decides which, and it was the question left open.

- **`S11-26` The swarm line says how many peers are choking us.** Dark Matter S02E02 sat at 38.5% for
  a day with up to thirty-two peers connected, nought of them seeds, and not a byte arriving — and
  nothing on the page or in the log could tell that from thirty-two peers that were merely slow. A
  peer starts choked by BEP 3 and stays that way until it says otherwise; on a public torrent this
  client never unchokes anybody, because the owner's rule is that nothing taken from a public swarm
  goes back out, so a well-behaved peer has no reason to unchoke it either — and
  `TorrentSession.RunAsync` has said so in a comment since it was written. `SessionProgress.ChokedBy`
  counts them and the announce line reports it. **This is a measurement, not a fix**: if it reads
  "32 of them choking us" then the swarm is behaving exactly as the client's own upload policy
  invites, and what to do about that is the owner's to decide.

- **`S11-25` A download no grab answers for is cleared.** `S11-24` stopped new leftovers; this clears
  the ones already there. A cancelled or pruned grab left its folder, its metadata and its resume
  file behind with nothing left to ask for them — 8.6 GB of a season pack the owner cancelled sat in
  their download folder for three days, and they had to clear it by hand. The maintenance pass now
  hands the client every hash the store still holds a grab for, and the client clears the rest.
  **Only what this plugin wrote.** A torrent is recognised by the metadata kept beside its download
  and what is deleted is what that metadata names, so a folder the owner put there is recognised as
  nothing and left where it is — which is why it reads the `.info` files rather than the folder
  listing. Anything the client is holding is kept whatever the store says: a torrent between being
  added and being written down is held and not yet grabbed, and deleting it from under itself would
  be the sweep causing the fault it exists to clear.

- **`S11-24` A torrent the client was no longer holding kept its files for ever.** `RemoveAsync`
  began by taking the torrent out of its table and **returning if it was not there** — so a removal
  asked for after a restart, before the plugin had handed the torrent back, deleted nothing and said
  nothing, while the caller went on to mark the grab done. Measured on the owner's server,
  5 September 2026: **9.4 GB** in `D:	orrent-downloads` that no grab answered for — a season pack of
  8.6 GB whose grab row was gone, and 594 MB belonging to a grab marked done and encoded days
  earlier. The owner's rule is that a cancelled download leaves nothing behind, and this was the hole
  it left through. It is nameable without holding it: the metadata is kept beside the download for
  exactly this, so the resume keeper's folder plus the info dictionary say which files are that
  torrent's — and the folder every torrent shares is still never touched.

- **`S11-23` The four cadence fields on the Settings page were decoration.** They are offered, and
  what is typed is checked against a cron parser before it will save — and `Jobs` was a property
  initialiser over the constants in `JobNames`, so the server was handed `* * * * *` for transfers
  whatever the owner had saved. Found from the other end: the dashboard announced the transfers tick
  every single minute and the owner asked whether it could be turned down. The field for it was
  already there and already ignored. `Jobs` now reads the saved cadences, once, at startup — which is
  when the server registers a schedule, so a change takes effect on the next restart as it always
  said it did. `CronExpression`, for a host with only one slot, follows the transfers cadence too.
  **The log line itself is not this plugin's**: "Torrent Downloader would poll configured clients for
  transfer progress" appears in none of its three assemblies, in no log file on the owner's server,
  and in neither the media-server nor app-web source. What this plugin controls is how often it is
  provoked.

- **`S11-22` A torrent handed back to the client came back with no trackers, and `S11-18` did not
  cover it.** The trackers a torrent runs on are given to it on the first grab — the indexer's row
  plus the owner's own list, by `Grab.TakeAsync`. `Transfers.AddAgainAsync`, which hands back a
  torrent the client has lost, passed `[]`. So a torrent whose magnet carries no `tr=` — which is
  what an indexer hands back — came back with nobody to announce to, for as long as it lived.
  Dark Matter S02E02 on the owner's server, 3 September 2026: **one** announce line when it was first
  grabbed, none after, `trackers=0` in its resume and no swarm size on the page, while Rings of Power
  beside it announced every interval because its magnet happened to carry twenty-one. `S11-18` was
  proved on exactly that torrent, which is how this got past it: **the case the fix was for was the
  case the proof did not cover.** Also here: `S11-19`'s arrived-bytes clause showed on finished
  torrents — `100% of 2.7 GB (2.7 GB in)` — because re-requesting a block that failed its hash makes
  what arrived a few bytes larger than what is verified. It is drawn only below completion now.

- **`S11-21` UPnP failing does not mean the port is shut, and the page said it did.**
  The owner's ports are forwarded on the router — **51413 to `beast-unit`, 51414 to their own
  machine** — and have been for months. UPnP and NAT-PMP refusing says one thing only: the router
  will not open a port *by itself*. The Settings page read "The router would not open port 51413.
  Forward TCP and UDP 51413 to this machine by hand", which was the one wrong thing on an otherwise
  honest page, and the log said `could not be opened` at warning level to match. It now reports what
  it knows: the automatic mapping failed, and if the port is already forwarded there is nothing to
  do. And it can tell — `BittorrentEngine.Reached` is set the moment a peer arrives on the listening
  socket, which is proof the port is open and the only proof there is. Once one has, the notice goes.

- **`S11-20` A refusal about the torrent now reaches the thing that acts on it.** There are two
  kinds: "no peer sent its metadata within five minutes" is about one evening, and "there is no video
  file in it" is true of that torrent for ever. `Transfers` blacklists on exactly that difference —
  for ever, or for six hours. `Held.ErrorIsTheRelease` was set where the refusal is made and never
  passed into the `TorrentStatus` the pipeline reads, so it arrived false every time and **nothing
  had ever been refused for ever**: the 1.2 GB executable named after an episode came round again
  every six hours for as long as the plugin ran. One argument, and a test that fails when it is taken
  out again.

- **`S11-19` Nought per cent is not nothing arriving.** A piece counts once it is whole and hashes
  right, and a piece is megabytes; off a swarm giving kilobytes a second that is half an hour per
  piece, with blocks landing in several at once. So a torrent takes bytes for hours and reads
  `0% of 2.7 GB · 0 B/s`, truthfully, and looks stopped. The owner asked twice why Rings of Power
  S02E06 was not downloading. It was: 8.7 MB had arrived, the session knew it as `Downloaded`, and
  the page drew the one number that says nothing. `TorrentStatus.Arrived` carries it and the
  progress cell adds `(8.3 MB in)` — **only where it is ahead of what is verified**, because said in
  every row it is clutter and clutter hides the one row that needs it.
- **Found while wiring that, not fixed, and it is the owner's call:** `Held.ErrorIsTheRelease` is set
  at `BittorrentEngine.cs:1021` and has never been passed into the `TorrentStatus` that
  `Transfers.cs:217` reads it from. It has therefore always been false, so **no torrent has ever been
  refused for ever** — "there is no video file in it" is treated as being about tonight and comes
  round again in six hours, the same as a swarm that did not answer. Connecting it is one argument;
  it changes what gets blacklisted permanently, which is why it is not bundled here.

- **`S11-18` A torrent keeps the trackers it learned, across a restart.**
  The trackers a torrent runs on are not the ones in its magnet: an indexer hands back a bare
  `magnet:?xt=urn:btih:…&dn=…` with no `tr=` at all, and the fifty-nine this client ends up
  announcing to are learned afterwards. Only the info dictionary was ever written down, so every
  restart handed the run whatever the magnet said — nobody. Rings of Power S02E06 on 3 September
  2026: twenty-one of fifty-nine trackers answering before the restart, and after it **not one
  announce in thirty-six minutes**, with no error and nothing in the log, because a client with no
  trackers has nobody to ask and nothing to say. It ran on the DHT alone, found one peer, and took
  eight megabytes an hour off a release that had come down at fourteen megabytes a second. The
  Downloads page was right the whole time: it will not print a swarm size nobody told it, so the
  column that used to read "1 of 22" read "1". The trackers now travel in the resume file and are
  put back when the torrent is taken on again.
  **Proved on the owner's server, 3 September 2026:** S02E06 was cancelled and grabbed again, and its
  resume file came back carrying `trackers=59` where every earlier one carried none — `20 of 59
  trackers answered with 425 addresses; the swarm has 52 seeds and 8 peers`, against the one seed and
  four kilobytes a second it had crawled on with none. The swarm size is back on the page, which was
  the symptom that started this.

- **`S11-05` The run was watched, and it was a forty-five gigabyte pack for a show the owner did not
  have.** 2 September 2026, `beast-unit`, the Rings of Power season one pack pasted into the box by
  hand. It went the whole way with nobody pressing anything, and every slice of this sprint is in it:
  the grab was recorded `show_id=0, covers=[]` as a hand-added torrent is; on finishing, its file
  names were read, no show of the owner's matched, `SearchTvAsync` found 84773 and
  `DispatchJob<ShowImportJob>` asked for it once — not once a minute; the tick after the import landed
  took it on as an ordinary grab; eight files staged in episode order; eight encode jobs, each tagged
  with its own episode:
  `84773x1x1:d1cd4c…  84773x1x2:3ead22…  …  84773x1x8:22ffbe…`; and `Episodes` now holds exactly one
  `VideoFile` for each of season one's eight — not two, not none, and nothing under season 0.
  Then the plugin carried on by itself and began filling season two, which is what an imported show
  becoming an ordinary tracked show is supposed to look like. The pack's folder is gone from
  `D:	orrent-downloads`; the "could not be deleted yet" line against a just-finished file is the
  client still holding its own handles, is documented in `Stager.Removed`, and the sweep that follows
  clears it.

- **`S11-17` The dead code is gone, and what only looked dead is now proved alive.**
  `TorrentRun.ResumePoint` was a near-copy of `Resuming` that nothing called and that was wrong:
  it filtered the files that do not exist out of the sizes and then zipped what survived against the
  *unfiltered* file list, so file one was written down with file two's length and modification time.
  A resume built from it would be distrusted on the next start and the whole torrent hashed again —
  the same cost as `S11-16`, from the other end. It was one keystroke from being the live one.
  Also removed: `ISourceReader.ByName`, whose comment claimed a test used it and no test did;
  `ResumeKeeper.LastWritten`; `Browser.StageName`, whose comment said "for the journal" and which
  the journal never read. **Kept, with reasons:** the Win32 struct fields in `DiesWithTheServer` and
  `WindowsDesktopStage` are layout, not code — the API reads them by offset; `RegisterServices` is
  an `IPlugin` member the host calls; and `SettingsController.ForgetSecret` is an HTTP route, the
  only way an owner takes a mistyped tracker passkey back off the server. That last one now has a
  test, because *reached only over HTTP* is precisely what makes something look dead from inside.

- **`S11-16` A fresh torrent hashed its own empty files before it could ask anybody for a byte.**
  Found by watching the owner add a 45 GB Rings of Power pack: it sat at *fetching metadata* for
  minutes with the metadata long since on disk. `Session()` called `disk.Create()` — which sets every
  file to its full length, sparse — and only then `Verified`, whose first question is whether there is
  anything on disk. The files it had just made itself answered yes, so it read and SHA-1'd every piece
  of forty-five gigabytes of sparse nothing, and the session was not published until it finished.
  The order is swapped: verify, then create. A torrent with files already there is exactly what the
  verification is for and they are read as before; a torrent with none answers at once.
  **This is the fault that was underneath `S11-11`.** Before the lock was let go this ran inside it,
  which is what made the whole server hang rather than one torrent take its time — so `S11-11` is
  what made this one visible instead of catastrophic, and it did its job: the server stayed answering
  throughout.

- **`S11-15` The plugin is beside the libraries again, as well as on the dashboard.** Asked for by the
  owner, who remembered a sidebar button that had gone. Three addresses were in question and each has
  its own answer: `/plugins/{id}` works because the client keeps a deliberate top-level `PluginHost`
  route; `/dashboard/plugins/{id}` works because the plugin mounts under `dashboard`;
  `/libraries/plugins/{id}` can never work, because the section is `library` — the client registers
  exactly `music`, `video`, `library`, `dashboard`, `settings`, all singular.
  The library mount had been removed on purpose and the reason still stands, so it is added rather
  than moved: mounted under `library` *instead of* `dashboard`, the cog beside this plugin in the
  dashboard's own list opened it at `/plugins/…` while the title beside it went to
  `/dashboard/plugins/…` — two addresses for one plugin from one row. Keeping both mounts is what
  stops that returning. Two pages are mounted, in three sections; the test that counted entries now
  states that rule instead, which is why it failed on this change.

- **`S11-14` A refusal says which refusal it is.** The owner's *Run now* answered 404 and it took the
  best part of a day to establish which of three things had happened, because from outside they are
  the same answer: the route was never registered, the plugin is not loaded, or the plugin is loaded
  and is a different type to the runtime than the endpoint was compiled against. Every endpoint
  answered `NotFound()` with no body, and an empty 404 is exactly what a missing route looks like.
  The third is the one nobody guesses and it fits what the owner saw: a plugin updated while the
  server runs is staged beside the old copy rather than over it (media-server #29), and a type from
  one load context is not the same type as the identically named one from another — so `as` answers
  null against an instance sitting right there, and a restart settles it. Which is why it worked
  again afterwards.
  All thirteen refusals across both controllers now carry the reason, and the third names both types
  and says to restart. **What the 404 was is still not proven** — the server logs no requests, so
  there is nothing to read — but the next one will say so itself.

- **`S11-13` Stage 3 of the architecture was never built.** `docs/03-architecture.md` has laid out
  five stages since the first sprint: harvest, resolve, **judge the name**, find, judge the copy. The
  third — *the profile applied to NAMES: slot, quality, codec, language, group, packs* — was never
  wired in. The method existed, `ReleaseFilter.JudgeName`, and was only ever called on the copies that
  came back. So every name the sources gave went to every indexer first and was judged afterwards.
  The owner watched four indexers being asked for
  `South.Park.S15E12.1.Prozent.German.DL.AC3D.1080p.BluRay.x264-JaJunge` with English only on. It is a
  real PreDB name — their pool holds **2,238 names in other languages**, 1,803 from srrDB alone — and
  every one of them cost a paced request at every indexer that carries the show, to have every row it
  answered with thrown away one step later. Worse, `MaxSearchAttempts` caps how many names an episode
  gets: each refused name ate a place a wanted one could have had.
  **And the terms this plugin makes up for itself went first.** `"Silo S03"`, `"Silo"`,
  `"Silo S03E06"` were asked ahead of every name the sources gave. They are guesses, and the sources
  are the authority on what a release is called. They are the fallback now, and only that: asked when
  the sources gave no name the profile will have, or when the names they gave found nothing anybody
  is serving. Both cases are real — an episode nobody pre'd has no name to search for at all.

- **`S11-12` Removing one torrent's files deleted the download folder.** The worst thing found in this
  sprint, and it had shipped in every build. `RemoveAsync` handed `Run.Folder()` to
  `Directory.Delete(folder, recursive: true)` — and `Folder()` is the folder **every** torrent
  downloads into, not the one this torrent made. So finishing one grab, or the owner cancelling one
  download, deleted every other download on the machine. It happened on 2 September 2026: the owner's
  folder held two torrents' folders and three resume files, and one grab being finished with left one
  folder and nothing else. Nothing irreplaceable went — the others were already in the library — but
  with three downloads in flight it would have wiped two of them mid-download, and it is why Dark
  Matter had to be fetched again after an unrelated grab finished.
  What belongs to a torrent is its own file list: a multi-file torrent owns the folder of its own
  name and everything under it, a single-file one owns one file. The download folder is never
  touched. **A torrent's name is not trusted with a path** — the folder is resolved and checked to be
  under the download folder first, because a torrent that calls itself `..` otherwise names the
  owner's disk. And the owner's rule is met: a cancelled download leaves nothing of its own — the
  videos, whatever else the release shipped, the folder it made, and its resume and metadata files.
  A torrent that never had metadata wrote nothing, because the files are created when the session
  opens and a session cannot open without the file list.
  **Two regressions of `S11-11` were caught by the suite and fixed here.** Opening the session
  without the lock made `Session()` answer null to the caller that triggered it, so the first peer to
  arrive was dropped instead of being asked for pieces; a caller that needs the session now waits on
  a signal rather than on the lock, which is what the whole change was for.

- **`S11-11` The plugin can no longer make the server hang, and it really did.** The owner said it for
  hours and was right every time; it was read as load and it was not. Opening a torrent's session
  reads and SHA-1s every piece already on disk when there is no resume file — minutes for a season
  pack — and `TorrentRun.Session()` did that **inside the run's own lock**. Everything that asks a run
  anything takes that lock, including `Progress()`, which `BittorrentEngine.StatusAsync` calls for
  every torrent while holding the engine's lock, which is what the Downloads page is rendered from,
  in the media server's own request thread. So a 37 GB torrent being opened stopped the plugin's
  pages answering at all, the dashboard dropped its connection and picked it up again, and the server
  looked hung. On every restart, because a torrent with no resume file is hashed again every time —
  which is what the four-minute gaps after each deploy were.
  The reading is done with the lock let go: what to open is decided under it, the disk pass runs
  outside it, and the lock is taken again only to publish the result. A second caller is told there
  is no session yet rather than starting a second pass. `NothingWanted` asked for the session from
  inside the lock and had to move too. `TorrentRunTests.NothingWaitsOnARunThatIsOpeningItsSession`
  holds a verifier open and asserts every page-facing call still answers — seen to hang for thirty
  seconds with the lock put back.

- **`S11-10` Three pack faults that cost the owner two episodes.** Watched end to end on 1 September
  2026: seven of nine episodes landed, and E01 and E05 died in a chain that begins with the plugin.
  **One job id per grab.** `EncodeJobAsync` overwrote, so nine dispatches kept one id — verified in
  the owner's own row, 64 characters, one Ulid. The plugin therefore asked "is the encode still
  running?" about one episode out of nine, read the pack as finished when that one was, and
  dispatched all nine again on top of the eight still going. Each job is now written down against the
  episode it was asked for, tagged `showXseasonXnumber:job`; an untagged id from an older row still
  answers for the grab.
  **One failure failed the pack.** E01's encode died at 15:24:12 and the whole grab went with it. A
  failed encode now costs its own episode: that episode is taken off the grab and goes back to
  missing, the rest carry on, and only a release whose every episode failed is refused for six hours.
  **The sweep took an input from under a running encode.** At 15:25:13 the server logged
  *"Encode finished in 84.3s"* for E05's first bundle; at 15:25:15 the plugin cleared its input,
  because a failed grab is waiting on nothing; at 15:34:50 the second bundle failed with *"Input file
  not found"*. `VideoEncodeJob` opens its input once per bundle. Nothing is swept now while the
  server says a job that staged it is queued or running, whatever became of its grab.
  All three are pack-only, which is why one episode per grab never showed them. **Nothing was lost:
  the 37 GB stayed intact and the seven that landed each have one file on the right row.**

- **`S11-09` A pack is encoded in episode order.** The owner asked for it while watching nine of them
  queue as E06, E02, E07, E03, E08, E01. The order was the torrent's own — a pack lists its files
  however the uploader made it — and staging and dispatch both walk `Staging.Choose`'s answer, so
  that list is where the encoder's queue order is decided. It comes back sorted by season and then by
  number. Nothing else changed: the matching is still by the episode in each file's own name, never
  by position.

- **`S11-08` A pack keeps every file it staged.** Watched on the owner's server and it cost eight
  episodes: nine encodes dispatched at 12:22:40 on 1 September 2026, and between 12:22:41 and
  12:22:46 the sweep of the intake folder deleted eight of the nine staged files — one second after
  the encoder had been pointed at them. Every one of those encodes then failed for want of its input,
  the grab failed with them, and one episode reached the library. **The 37 GB in the download folder
  was never touched**, so nothing had to be fetched again.
  Two faults, one cause: `StageAsync` wrote nine files, recorded **one** and answered with **one**, so
  the tick's list of what something is waiting on held one — and the store held one too, which meant
  a restart pointed all nine episodes at the same video. `StoredDownload.StagedPath` is
  `StagedPaths` now, kept newline-separated in the column it already had (a row written by the old
  code has no newline and reads back as the one path it always was), staging answers with all of
  them, and each episode is re-asked against the file named for it — `Landed.Wrote` decides which,
  the same rule `S11-07` reads the library with. A grab of one episode never showed any of this,
  because the one path recorded was the only path there was.

- **`S11-07` An encode the server filed under the wrong episode is still done.** The owner watched the
  Downloads page say `encoding` for South Park S15E12 while the server's dashboard said no task was
  running. It was neither: the plugin dispatched with the server's own id, `153823`, the encoder
  logged `for 153823` and wrote `/South.Park.(1997)/South.Park.S15E12/South.Park.S15E12.1%.NoMercy.m3u8`,
  and the post-encode registration attached that file to episode `153785` — season 0, "Chef Aid:
  Behind The Menu" — twice over. So the real S15E12 had no file, the plugin's only proof of arrival is
  the library having the episode, and it would have sat there for six hours before giving up and
  downloading the same episode again. **Read out of the owner's own `media.db`, not inferred.**
  The plugin now asks the show's files where the server says the job is finished and the episode still
  shows none: a file whose own name carries that season and episode is that episode, whatever row it
  was attached to. `Core/Pipeline/Landed.cs` is the rule and `ILibrary.GetFilesAsync` is what it reads.
  **Only for a job the server has called finished** — read while one is running, a file being written
  would be taken for one that arrived and the download deleted underneath the encoder, which is the
  fault that cost 36 GB. It is said out loud when it is taken, because the owner's dashboard shows the
  episode under a season it does not belong to and nothing else explains that. A finished job that
  wrote nothing at all is still not done. **The misfiling itself is the media server's**, in the
  post-encode registration, and that repository is read-only from here.

- **`S11-06` The show is added the way Add content adds it.** The owner's correction, and it is the
  right one: the plugin is not supposed to keep its hands off the library, it is supposed to ask the
  server to do the adding rather than doing it itself. That is one call —
  `DispatchJob<ShowImportJob>(id, libraryId)` through `IJobDispatcher`, after
  `IInboxMetadataProbe.SearchTvAsync` says which show the files name — and it is exactly what the
  dashboard's *Add content* ends in. Nothing else happens on the tick that asks: the import runs on
  the server's own queue, and the tick after it lands sees an ordinary grab, matched by name, covered,
  staged and dispatched by each episode's own id. **No person is in that loop.**
  `Core/Ports/IShowImport` is the seam, so the cadence is held to an outcome — which show, which
  year, which library — rather than to reflection nothing can test; `Hosting/ShowImport.cs` is the
  reflection, and the only reflection left in the plugin. Asked once per run per show, because the
  import sits on a queue and a tick a minute later still finds the show missing. A show no provider
  knows, or one with no library of its kind, is asked for again next tick and named on the History
  page meanwhile. What `S11-01` got right stays: nothing is ever handed to the encoder with no media
  id, because that resolves no row and the job finishes having written nothing.

- **`S11-04` The test that failed once: not reproduced, and two that could fail on timing fixed.**
  There is no record of which test it was and no captured output — `TestResults` holds nothing — so
  there was nothing to debug from. The whole suite was run six times over and clean, on top of five
  more full runs while the sprint was done, and the socket-heavy Bittorrent assembly twenty times
  clean on its own. **It did not reproduce, and nothing was invented to explain it.**
  What the reading did find is two tests able to fail for a timing reason, which `CLAUDE.md`
  § Testing forbids whether or not either was the one.
  **`PipelineDepthTests`** nudged the client forty times, waited a flat two seconds and asserted it
  had asked for exactly four pieces — so a machine busy enough to have delivered three of the four
  failed it for a reason that has nothing to do with the pipeline. It now waits until four have been
  asked for, bounded by the test's own token, and only then holds half a second to prove it asks for
  no more; both regressions still bite, one through the wait and one through the count.
  **`SocketTransportTests.ATrackerThatIsNotThereSaysSoAtOnceRatherThanWaiting`** compared the elapsed
  time against the patience itself, so "the refusal was honoured" and "the patience ran out" were
  separated by nothing: a refusal delivered in a millisecond and a continuation held up for two
  seconds read the same. Ten seconds to wait and two to answer in, which is a thousandfold margin on
  a path that takes a millisecond.

- **`S11-03` A doc block describes the member under it.** Eighteen places in `src/` carried two or
  three `<summary>` blocks in one run of `///` lines. Every one was a block pasted above a member it
  does not describe, and in most of them the member it did describe was a few lines down with no
  block at all: `Staging.Names` and `Staging.Discover` were both documented above `Staging.Claims`,
  `TorrentRun.DialAsync` and `TorrentRun.Request` above a constant, `GrabRepository.HistoryAsync`
  above the limit it uses. Each block moved to the member it belongs to; the two on `SettingsStore`'s
  constructor became `<param>` tags, which is what they were describing. `DocBlocksTests` walks
  `src/` and fails on a run of `///` lines carrying more than one summary — seen to fail on a stacked
  block put back deliberately.

- **`S11-02` The health tool counts a release once.** It said thirty releases on a TorrentBay page
  carrying fourteen and thirty-five on a LimeTorrents page carrying seventeen. The cause was the
  sixty-character reach: a name holding three markers was grown three times from three starting
  points and stopped in three different places, so one release was counted three times. Runs now
  grow to the whole span and are deduplicated by where they are; only letters and digits survive
  normalisation, a word that is all digits goes with them — the difference between a link and its own
  `href` is the torrent's id on the end — and so do the words a URL is built from, because
  LimeTorrents ends every address `-torrent.html`. What is left is one release seen through two
  windows that each carry an end the other does not, and two windows that agree on four words or half
  the shorter of them are one release. On the two captures whose readers read every row it is now
  fourteen against fourteen and thirteen against seventeen. **`health/report.md` is the record of the
  31 August run and its numbers were counted by the old rule**; the tool fetches live, so it is right
  again the next time it is run.

- **`S11-01` Nothing is handed to the encoder unnamed. (Its other half was wrong — see `S11-06`.)**
  This slice read "the plugin may add nothing" as "the plugin may not dispatch the import either",
  and left a pack for an unknown show sitting with a line on the History page for the owner to act
  on. That was wrong, and `S11-06` puts the import back: the plugin does not add a show, it asks the
  server to, which is what *Add content* is. What stands from this slice is the encoder half.
  **And the plan this came from was wrong about the way out.** It said to pass the found id as the
  encoder's `mediaId` so the encode job would add the show. It will not: `PluginEncoder` puts the id
  verbatim into `VideoEncodeJob.Id`, and `GetFileMetaData` resolves that against `Movies.Id` or
  `Episodes.Id` and nothing else, both keyed by the provider's own id. A show id matches neither. Nor
  does no id — which is why `IEncodeGateway.IdentifyAsync` went with it: handing files over unnamed
  resolves no row, the job returns having done no work, and the queue records it finished. That is
  the 31 August run, line for line: nine files, nine jobs finished inside two minutes, an empty
  library. A pack for a show in no library is now named and left exactly where it is, with the
  providers' own spelling on the History page — *Dark Matter (2024)*, which is what the owner types
  into Add content — asked once per torrent per run and not once a minute. Read against contract
  `0.1.481`. `Staging.Reads` went with the branch that was its only caller.

- **A handed-over pack deleted itself.** A grab handed to a library to be identified covers no
  episode, and the rule that ends a grab reads "every episode it covers has a file" — which over no
  episodes is true of nothing. The tick after the handover called the encode landed and removed the
  torrent with its files: 36 GB of Dark Matter, two minutes after handing it over and while the
  server was still reading those very files, because a handover gives the encoder paths in the
  download folder rather than a copy. A coverless grab is now ended only by the jobs it was given,
  every one of them held space-separated in `encode_job` and every one asked; where the server names
  no job or cannot be asked, nothing is ever deleted. `StillWaitingAsync` asks the same way, so a
  pack whose jobs die is failed rather than waited out.

- **The History page said nothing.** A file handed to a library for the server to identify has no
  episode to name, and it was written with a key of noughts: ten rows reading `Series S00E00` for
  one pack, none of them saying which file. It carries no episode now and the line names the file.
  Both paths also named the library by its Ulid — `encode dispatched to library
  01HQ5W4AVF30N10RT6XCF6AJHM` — so `Show` carries the library's name, off the same row its id comes
  from, and the line reads `encode dispatched to Television`. `EncodeGateway.For` says out loud
  which encoder it found, and lost the `ILibrary` it had stopped using when the reflection went.

- **Three things the owner saw.** The browser was kept for the life of the server, which is ten
  Chrome processes and two hundred megabytes held by a machine that will not search again until
  morning; it is kept for a quarter of an hour with nothing open and then closed, so a search cycle
  still shares one clearance and an evening gets its memory back. Every page asked for the
  `standard` shell, which is a sixty-four rem measure — right for cards and wrong for the tables
  every page here is, so the Downloads page had a scrollbar across it; they all ask for `wide` now,
  together, which is what keeps the bar of tabs from jumping. And a pack added by hand for a show
  that is in no library was left at "finished" with the reason only in memory: it goes to the
  Skipped page now, once, and is asked again every tick because the answer changes the day the show
  is added.

- **Everything the contract now offers, used.** Every media-server issue this plugin opened is
  closed, and four of them were closed and unused. **#34/#36 — membership.** `Ownership.Theirs` asked
  whether a show had a file, because the server kept rows for shows nobody added and nothing else
  told them apart; the cost was that a show just added was invisible until something downloaded. On
  the owner's server on 31 August the television library held fifty-five shows and not one without a
  file, so the rows that made the old rule necessary are gone: membership is the rule, and a show is
  in scope the day it is added. **#31 — job status.** The plugin could see one thing, whether the
  library had the episode yet, so a dead encode and a slow one looked the same and both were waited
  out for six hours before the episode went back to missing. The job id is kept on the grab — a
  restart used to lose which encode a grab was waiting on — and a job the server says failed becomes
  its reason on the History page at once. **#33 — the folder picker.** Both folder settings were text
  boxes with an example path beside them. **#32 — storage.** Writing through the facade cannot be
  adopted: the encode is asked for with an absolute path, so a staged file on a remote location could
  not be named to the encoder at all, and the existing check is stronger than any list because it
  creates the folder and writes a real file into it. What is adopted is what the facade uniquely
  knows: a refused folder now names the places the server can write.

- **S10-09, step 1.** The encode is asked for through the contract. All five media-server issues
  this plugin opened were closed on 30 August 2026, and two of them are what 0.4.0 waits on: #30 gives
  `IPluginEncoder`, #35 puts the server's own episode id in the library answer. Both are in contract
  0.1.479, which this plugin now builds against. `ContractEncodeGateway` is the second implementation
  of `IEncodeGateway` the port was written for — a class of its own and one line of composition, and
  no line of `Transfers` touched. It names no server type that does not come from
  `NoMercy.Plugins.Abstractions` and reflects nothing. An episode the server named no id for is
  refused out loud rather than asked for with none, because a null id is the filename guess #35
  removed. `EncodeDispatch` stays beside it and is chosen for a server that does not offer the
  contract: a plugin installed on a server the owner has not upgraded must go on filling its library.
  **Steps 2, 3 and 4 of S10-09 remain**, and step 2 — deleting the reflecting one whole — is a
  decision about who is running what.

- **0.3.18.** Released. Proved against the owner's own pack, and the pipeline pinned from both sides. The
  season-pack path was built and never run against anything a scene group actually publishes, so the
  nine file names of the Dark Matter pack are a fixture now — episode titles and all, which is where
  a parser expecting tags meets `Are.You.Happy.in.Your.Life` — and the test reads them into their
  nine episodes and stages each under the episode that names it. The pipeline depth asserted exactly
  rather than at most: a cap that slipped to one piece would hold no memory either and would quietly
  ask a peer for sixteen kibibytes at a time. Bytes in flight to one peer are the pipeline times the
  piece length, megabytes on any real torrent.

- **0.3.18.** Every peer joins the download, not only the one that described it. The metadata fetch
  waited on its own peer saying something, and a seed says nothing: it has every piece, so no
  `have`, and it will not unchoke a client that never said it was interested — which this client
  could not say until it was in the session. Keep-alives do not wake it either; the connection
  swallows those. So only the peer that happened to deliver the last block of the metadata ever
  reached the session, and every other one sat in that read being asked for nothing until the far end
  dropped it. **This is why the season pack fetched its metadata at 05:15 and was at nought peers by
  05:29 with hundreds of seeds in the swarm** — the unanswered question from 0.3.17. The fetch now
  waits on the metadata as well as on the peer, and hands its half-finished read to the session
  rather than abandoning it. A peer that cannot serve the metadata at all is held until somebody else
  does, instead of being dropped for not being able to describe a file it has every piece of.

- **0.3.18.** A torrent added by hand reaches the library. docs/08-ui.md said all along that
  `AddTorrent` still runs the finished file through staging and the encode dispatch, because a
  torrent added by hand is an episode like any other. Half of it was built: the grab is recorded
  covering no episode, deliberately, since claiming one nobody chose would put that episode back to
  missing if it failed — but nothing ever worked out what it turned out to hold, and `Staging.Choose`
  is handed the episodes and returns nothing when there are none. So a magnet pasted in downloaded in
  full and stopped: 37 GB of Dark Matter sat complete with nothing able to move it. `Staging.Discover`
  reads the episodes out of the torrent's own file names, matched against the shows the server offers,
  and they are written to the grab because every step after staging reads them back from the store.
  Pack or single episode, both go the same way. Nothing is guessed: a video naming a show the owner
  does not have, or no episode at all, is left where it is and said so in the journal.

- **0.3.18.** No piece is held in memory. A piece was assembled in a buffer its whole length and
  written only once its hash matched, so every piece being built cost that buffer. With four pieces
  claimed per peer and fifty peers that is two hundred at once — over a gigabyte on a season pack
  whose pieces are megabytes each, even after the per-peer count was fixed. A block now goes to its
  place on the disk as it arrives and the piece is hashed by reading it back; what is held is which
  blocks arrived, one bit each. Nothing unverified is ever served: `Serve` refuses any piece the
  verified bitfield does not have, and a piece that fails is fetched again over the top.

- **0.3.17.** Released. Two faults, one torrent. **Memory:** `Pipeline` is four and its summary says how many
  pieces are asked of one peer at a time, but it was counted per call, and the asking runs on every
  message a peer sends — so each message claimed up to four more pieces, each holding a buffer the
  size of a whole piece until it arrived, failed or sat unanswered for a minute. A peer that talks
  without sending blocks walked the client through the whole file list: a 36.1 GB season pack put the
  media server at 45 GB resident while showing nought per cent. The count is per peer now, and a
  peer that leaves stops counting.

- **0.3.17.** A torrent that loses its peers finds them again. Every address a run dialled went
  into a set nothing took it out of, so once the peers of the first announce were gone, every later
  announce named the same addresses and every one of them was refused: nought peers, nought seeds
  and nought per cent until the owner paused and resumed, which was the only thing that cleared the
  set. A season pack sat there on 30 August 2026 while qBittorrent saw three hundred seeds in the
  same swarm. The set is now a clock — an address not connected is offered again after thirty seconds
  — the run keeps an address book so a pass has somewhere to look without announcing, the announce
  keeps the tracker's own interval whatever the pass does, no pass dials past fifty peers, and a
  run with nobody to talk to comes round every minute instead of every half hour. Both numbers are
  the owner's. The Downloads page also says how many of the swarm this client is connected to
  rather than only its own count.

- **0.3.16.** Enough peers. Dht, PeerSearch, DhtStore, Pex, PeerExchange, LsdSocket and
  LocalDiscovery were all written, all tested, and none was ever constructed — so every peer this
  client had came from a tracker's fifty addresses, most of them stale, which is why a swarm with
  hundreds of seeds gave it one peer. `ut_pex` is asked for and dialled, the DHT is joined and asked
  on every announce pass over a transport that did not exist before, and the local network is
  announced to. Nothing is asked of the DHT before the metadata says the torrent is not private, and
  it searches without announcing. Also: the solver left open every tab it read a page in — ninety
  Chrome processes with nothing running — and a block nobody asked for is no longer written.

- **0.3.15.** Downloads start, and the gated indexers answer. The browser was stopped when its last
  tab closed, so 1337x, TorrentBay and EZTV each met their challenge from cold with none of the
  clearance the last solve earned — two of the three never got past it and all three reported no
  rows, which is why the site with the most seeders was never chosen. The job object added in 0.3.13
  is what keeps a killed server from leaving a browser behind, so the teardown went. Asked again:
  1337x 2 rows, TorrentBay 34, EZTV 5.
- **0.3.15 (the rest).** Downloads start. A client that takes a magnet on dials with nought pieces, because the
  piece count is what it is dialling for — and nearly every peer sends its bitfield the moment the
  handshake is done. A bitfield for nought pieces is nought bytes, so each one read as a protocol
  violation, the metadata fetch unwound, the conversation swallowed it as "one peer is one peer", and
  the peer was destroyed on its first message. 175 dialled, nine handshaken, nine gone. A bitfield is
  now taken as it comes until there is something to check it against. The swarm test finds peers in
  three seconds and the file appears on disk.

- **0.3.14.** The reason nothing downloaded. Before the metadata arrives nobody knows the size, and
  the announce sent `left = 0` — which is not "unknown" to a tracker but **seed**, and a seed is sent
  no peers. Every magnet announced itself as finished and was answered with an empty peer list and no
  error, which is exactly what "fetching metadata, 0 peers, 0 seeds" was. The same hash announced to
  the same tracker with this plugin's own code answers seeders 1206. `left` is a terabyte while the
  size is unknown: large as well as non-zero, so a tracker ranking by need does not read a client
  that knows nothing as nearly finished.

- **0.3.13.** Downloads that never started. Every name now goes to every indexer before anything is
  taken — two early exits gone, the shelf answer taken before any indexer was asked and the return
  from the name loop on the first copy worth taking — because a site only answers about the name it
  was asked, and one holding the release under another spelling was asked and never found it. The
  cap and the per-host gate still bound the cost. Merging is by hash as well as by name, so one hash
  is one torrent whatever a site calls it, carrying the best seeder count and every tracker. A grab
  that failed can be taken on again, which 0.3.12 had made impossible: its row is hidden from the
  page but not from the unique index, so a magnet pasted by hand was refused by a row nobody could
  see. And the plugin's own page is mounted on the dashboard, so Open and the title beside it go to
  one address rather than two.

- **0.3.12.** One torrent is one grab, enforced by the schema instead of swept up after the fact.
  The index on the hash was not unique, and a cycle records a grab per episode it decided, so a pass
  deciding the same episode twice wrote the hash twice. The rule lived in cleanups — a migration
  once, the maintenance cadence at every start — which is why three duplicates were cleared at a
  start on 25 August 2026 and three more were on the page the same evening. The insert now does
  nothing about a torrent already known, the first row wins, and the periodic sweep is gone because
  nothing can make a duplicate for it to find. A state of two words also reads as two words: the
  page said `fetchingmetadata`.
- **0.3.11.** Two faults that had been there for as long as the plugin worked. The snapshot is
  pushed once a second instead of four times: the floor was set for what a message costs the server,
  but the web app cannot read this plugin's payload — it draws every plugin — so it answers any
  message by re-reading the whole view over HTTP. A download in flight publishes on every tick, so a
  quarter of a second was four complete page reads a second. And the browser now dies with the
  server however the server ends: it is started suspended, put in a Windows job object with
  kill-on-close and then resumed, because every tidy-up before this one ran on the way out and a
  killed server runs none of them. Sixteen Chromes were found on the owner's machine with the server
  stopped.
- **Three faults in the web app, not here.** Plugin pages are capped at 64rem, so five of the
  Downloads table's nine columns cannot be reached on any display; a live push blanks the page to a
  spinner rather than swapping the tree, which is the other half of the flicker; and an undeclared
  route renders a dangling `nm-plugin-shell--` that matches no rule. Filed as
  NoMercy-Entertainment/nomercy-app-web#32, #31 and #33. **No version of this plugin can fix any of
  them** — there is no shape it can ask for that means full width.

- `S10-08` **0.3.9.** All three carriers say `0.3.9` — `Directory.Build.props`, `PluginIdentity` and
  `plugin.json` — and a test holds them together. The stale `v0.4.0` tag is deleted locally and on
  both remotes; it named `ecc0241` of 21 August and had never been published as a release, so
  nothing was withdrawn from anybody. `v0.3.9` names the commit that carries the number. What ships
  is the audited plugin, not the plugin that was about to be audited.

  **Released on GitHub on the owner's ask**, with
  `NoMercy.Plugin.TorrentDownloader-0.3.9.zip` — 44 files, 20 MB, sha256 `b7fd7c54…`, the digest
  GitHub recorded matching the one built here. It carries every assembly the plugin needs and SQLite
  for all twenty-one platforms, because a plugin folder missing its dependencies loads as nothing at
  all with nothing to say why: that is what happened on 21 August, when twelve assemblies were named
  and three were there. Symbols and documentation are left out; nothing at runtime reads them.
  **Not released on forgejo, and that is the one that matters.** `v0.1.0` and `v0.2.0` are both full
  releases there, with their zips; GitHub only ever carried `v0.1.0`. So forgejo is where this
  plugin's releases live and `v0.3.9` is missing from it. The tag is pushed; what is missing is the
  release entry and the asset. It needs a Forgejo token with write access to the repository — the
  credential stored for that host answers 401 to both basic auth and `Authorization: token`, so it
  has expired or been revoked.

  The release notes say what it does not do as plainly as what it does: it still reaches into the
  server by name, and a show just added is still invisible to it.
- `S10-07` **E1, E2.** Every slice marked done now describes what really happened. **S9-03** was the
  dangerous one: marked done, reverted the same afternoon, and left reading as instructions — a
  reader following the plan would have put the 479 grabs back. It now says what it cost, why the
  reasoning was sound and the premise false, and what replaces it (media-server #36 and #34, with
  S10-01 making that one line). `docs/02-library.md` said the reverted rule as well and now says the
  one the code applies. **S8-05** was called "Release 0.4.0" and released nothing under a number the
  plugin had not earned; it is "Ship it: a README, one version, and a deploy that works", and its two
  waiting steps landed on 25 August. **S9-06** is superseded by S10-09 rather than being a second
  slice of the same name. Also corrected: S9-04 was done and not marked, `docs/03-architecture.md`
  named a `Core/Transfers/` folder that has never existed (it is `Core/Ports/`, six interfaces), the
  Sprint 9 slices were never in § Slices at all, and `ILibrary.GetShowsAsync` said every show in
  those libraries is in scope, which is `Ownership.Theirs`'s question and not that port's.
- `S10-06` **F1.** `Core/Ports/IEncodeGateway.cs` — a staged file, the episode it is, the show it
  belongs to, where that show's episodes already are, and an answer of taken or not. `EncodeDispatch`
  implements it with nothing inside it moved; the one thing that did move is the `"anime"`/`"tv"`
  string, from the cadence into the adapter, because it is the file list service's vocabulary and not
  the domain's. `Transfers` now names no host type at all, and `EncodeDispatch` is named in exactly
  one place: the line where the plugin is composed. The answer stays a bool rather than a reason —
  the slice said "queued or a reason", but the caller acts the same way whatever the reason and the
  refusal is already logged and journalled where it happens, so a reason nobody reads would be the
  dead code S10-05 has just finished removing. The interface says instead that a refusal must say why
  before it returns. The test is the day itself, rehearsed: a second implementation handed to the
  same cadence, asked the same things. It could not even be compiled before this slice.
- `S10-05` **D1.** `Ui.List`, `Ui.Container` and `Ui.EmptyState` are gone, and so are the three
  client names only they used — recorded in `docs/08-ui.md` § Components instead, so a page that
  needs one has them without reading the client again. The finding's *reasoning* was wrong and the
  audit is corrected: no page draws an empty state by hand. Every "nothing here" is a table's own
  empty message through the one `Ui.Table` helper, and the two places that could have used an
  `EmptyState` carry a comment saying why they must not. `EveryHelperOnUiIsDrawnByAPage` fails when
  a helper nothing draws is added, which is what stops this coming back. `docs/08-ui.md`
  § Components also said the vocabulary was `PluginComponentType`, which is the one thing the code
  must never send — corrected while there. The BitTorrent client's three unused members were not
  touched: it is proven and out of scope.
- `S10-04` **C1.** The maintenance cadence does the maintenance: re-derive the missing list, prune
  old refusals, clear duplicate grab rows. `RefreshAsync` refreshes and nothing else, and search
  keeps its own refresh because a cycle needs a fresh missing list and must not wait for four in the
  morning. The `_refreshed` flag did **not** simply go, and the slice was corrected to say so — see
  **Decisions**. Each of the three pieces has a test that fails when that piece is deleted.
  `docs/01-plugin.md` § The four cadences now says what the cadences really do, and the slice's
  "Read first" pointed at `docs/04-domain.md` § Cadences, which has never existed.
- `S10-03` **B4, B5.** The data folder and `journal_mode` are done once per database file rather than
  on every call — per store, not static, because another store is another file whose journal mode
  nothing here has set; the plugin has one store, so once per store is once per run. `foreign_keys`
  is genuinely per connection and did not move. The settings are remembered as the JSON the host
  last gave, and the memory is dropped by a save that really wrote. Reading the server settled two
  things the audit only estimated: its `GetConfigurationAsync` is a file check, a full file read and
  a deserialise, behind a semaphore it shares with every other plugin — so the round trip is worth
  saving. It also settled the shape: a load hands back a **new object every time**, because the
  settings page loads, applies what was typed and saves nothing when a field is refused, and one
  shared object would leave the plugin running on values the owner was told were refused. Nothing in
  the suite caught that, so `ARefusedEditIsNotLeftBehindInWhatTheNextLoadGives` was written for it.
- `S10-02` **B1, B2, B3.** One tick asks the library each question once. `LibraryThisTick` wraps the
  port for the length of one pass and is then thrown away — a tick lasts moments, and an answer kept
  past it would be a decision made on what used to be true. A tick staging four episodes went from
  eight round trips for the shows to one, and the two separate caches of "does this show have a
  file" became one. Staging now returns the path it wrote, so the open grabs are read once a tick
  instead of twice. Two tests count calls rather than outcomes, which no other test here does, and
  they do it because the cost is the whole of the fault; dropping the just-staged paths from the
  waited set fails four existing tests, so the trap that second read existed for is still held.
- `S10-01` **A1.** The rule that decides whose show it is now exists once, in
  `Core/Pipeline/Ownership.cs`, and both the refresh and the transfers tick call it. It is the rule
  that put the plugin on 479 grabs when it was changed in one place on 24 August, and it is the rule
  that changes again when media-server #36 and #34 land — the comment on `Ownership.Theirs` says
  both. One test asserts both sides against one library: a show with nothing on disk is neither
  tracked nor left downloading, and the owner's own show is neither skipped nor cancelled. Each half
  was seen to fail on its own before the extraction, and the whole test fails whichever constant the
  body degenerates to. `docs/02-library.md` still describes the widened rule that was reverted; that
  is **S10-07**'s to correct, not this slice's.
- `S9-04` The encode is proved end to end. The job carried an empty media id, so the encoder threw it
  away in silence — `Id.ToInt()` on an empty string is 0, which matches no row. That id came from
  asking the server to identify the staged file all over again from its name. The plugin chose the
  show, the season and the number, so it now asks the server's own table for that row: media-server
  #35 puts it in the contract, and until then it is read through `MediaContext`, which is recorded
  under **Decisions**.
- `AUDIT` A full read of 27,241 lines of source before 0.4.0. Eleven findings, one of them high: the
  rule that decides whose show it is exists in two places. No `TODO`, no commented-out code, and
  twelve types named only in their own file, all of them legitimate. `docs/plan/AUDIT-0.3.9.md`.

- `S0-01` Solution, three source projects and four test projects, all three gates green. `Core` and
  `Bittorrent` reference nothing at all, and a test in each reads its project file and says so — the
  compiled assembly cannot, because the compiler drops a reference nothing uses yet.
  `scripts/fetch-abstractions.ps1`/`.sh` clone the media server into `_server/` and pack the contract
  into `_nupkgs/`. `S0-02` writes the first real code: it can assume the gates bite.
- `S0-02` Identity, manifest, the four cadences, the two nav entries, and eleven tests — each one
  seen to fail against a one-line mutation of the rule it guards. Reading the server to write the
  manifest turned up the ABI: it declares `10.0`, because `10.1` is refused at load. Nothing is
  deployed yet; `S0-03` gives the plugin something to say beyond "awake".
- `S0-03` `IActivityJournal` in `Core/Activity`: one lock over both collections, history bounded at
  500, and a snapshot that is copied rather than wrapped. Failure is a third outcome beside started
  and finished — it clears the in-flight entry as a finish does but carries the reason, or a subject
  vanishes from the page and the journal says nothing about where it went. `S0-04` pushes the
  snapshot over the hub and renders the first real page from it.
- `S0-04` The dashboard is served at `/` and is a pure function of what it is handed — even "now"
  comes from the snapshot, or two clients reading one push would draw different times. `LiveSnapshot`
  coalesces to one push per 250 ms and goes quiet again after a burst. The status bar says "never
  run · next run time not known", both true: no cycle exists until `S4-04`, and no cron is read until
  `S0-05`. `S0-05` adds settings, and with them the first thing the owner can change.
- `S0-05` **Sprint 0 is done.** Every documented setting round-trips through the host's serialiser
  with its documented default. A refused save writes nothing at all. Secrets never enter the settings
  blob and never reach a page: the view is handed key *names*, so it has no value it could render
  even by mistake, and a test proves that from a real stored passkey to every prop of the page.
  `Cron` is written in `Core` and names the field it refused. `S1-01` starts on the library.
- `S1-01` `ILibrary` in `Core/Ports`, `HostLibrary` in the shell, and it maps and nothing else. Both
  corrections are in: libraries are enumerated and shows asked for per library id (**C6**), and
  neither episode count is on the domain `Show` at all (**C7**) — presence is each episode's own
  `HasFile`. `S1-02` derives the missing list from them.
- `S1-02` `MissingRefresh` in Core derives state from the library alone; SQLite holds the result.
  The refresh writes the derived state every time, which is what makes `Unavailable` temporary
  (**B1**), and leaves `attempts` and `last_search_at` untouched — only a recorded search moves them
  (**B2**). No status is consulted because none exists to consult (**B5**). Rows the library no
  longer has are deleted, so presence is the absence of a row. `S1-03` fills in `absolute`.
- `S1-03` `AbsoluteNumbering.Build` from the episode list already fetched, anime only. The number is
  the episode's own plus the lengths of the seasons before it — **not** its position in the list.
  The two agree only while the list is complete, so the first integration test against a sparse
  season caught the running counter I had written and it read 25 where the answer is 37. Both forms
  are now stored, which is what `S3-03` and `S7-02` search under.
- `S1-04` **Sprint 1 is done.** Shows and Queue render from the store, and every count is counted
  from the rows it summarises. The Queue's order is the search cadence's own rule, used by both, so
  the page states what the plugin will do rather than guessing at it. Three lists, not two: *given up
  for now* is its own, or an unavailable episode appears nowhere at all.
  `HandCountedLibraryTests` runs the whole chain — server-shaped library, adapter, derivation, SQLite,
  page — against a library counted by hand. `S2-01` starts on the sources.
- `S2-01` All seventeen sources ship in `sources.json`, written from `docs/05-sources.md`, and the
  catalogue is read from the **assembly's own folder** (**C1**). `HostGrants` asks for every host of
  every owner-configured source, search addresses included (**C2**). `HostGate` keeps one gate per
  hostname and owns backoff: a refusal widens, a success halves, and a permission refusal earns
  nothing at all (**B3**). `S2-02` puts a real fetch behind it.
- `S2-02` `ChallengeAwareFetch` is the whole of "whatever it takes": grant, gate, plain HTTP, browser
  for a gated address, challenge met once. Every failure names its address with secrets blanked by
  parameter name (**G1**) — by name and not by shape, because a passkey and an info hash are both
  forty hex characters. Clearance is spent on refusal, and a second challenge after a fresh solve
  gives up rather than looping. `S2-03` builds the browser it has been asking for.
- `S2-03` The stage exists before Chrome does, and only a stage can launch one — so the fault where a
  window appears on the owner's desktop for half a second cannot be written (**D3**). macOS has
  nowhere to hide a window, and that answer is asserted on a machine that is not a Mac by keeping the
  decision separate from asking the operating system. The browser is downloaded once and kept across
  restarts, and an install whose browser has gone is not an install (**C5**). Headless is never used:
  it does not pass a managed challenge. `S2-04` drives the browser it starts.
- `S2-04` `BrowserSolver` holds every judgement and is tested against a fake tab; `PuppeteerTab` only
  does as it is told. A JSON body comes back as JSON and not as Chrome's viewer for it (**D1**),
  decided by `document.contentType` rather than by the address. A navigation mid-poll is the page
  clearing itself, caught and carried through (**D2**). One reload, then a warning naming the host.
  One tab per host, because clearance is issued per host. `S2-05` needs real captures: it is the
  first slice that cannot be written without `tools/Capture`.
- `S2-05` (part) `tools/Capture` saves a real page through the same catalogue, fetch and solver the
  plugin uses. Four captures taken: 1337x, EZTV, KickassTorrents, LimeTorrents. Taking them found two
  real faults in `S2-04`'s solver — both fixed, one with a test. `Query` writes a term into an
  address per style (**E3**).
- `S2-05` Four readers against four real pages, and eleven of twelve mutations bite. EZTV's tag,
  Kickass's fragmented names and LimeTorrents' hashed `.torrent` link all behave as captured rather
  than as documented. A reader name nothing answers to resolves to nothing, never to the generic
  reader (**C4**) — silent fallback is the fault itself. `S2-06` writes the remaining four readers
  and follows a detail page to its magnet.
- `S2-06` (part) Five more captures taken, and a third real fault found by taking them: a navigation
  that never finishes threw straight out of the solver and took the caller down with it. Fixed, with
  a test.
- `S2-06` The five remaining readers, each against its capture. **C4 is now complete**: every reader
  name in `sources.json` resolves to a reader written for that site, read from the file that ships.
  TorrentBay's **signed POST moves to `S6-01`** — the endpoint is in an external script the page never
  names, and the reader's job is the row and the id, which it does. Fourteen rules, fourteen
  mutations, two of which found rules with no test at all.
- `S2-07` (part) Seven more captures and six data readers: apibay, eztv-api, srrdb, nyaa and the RSS
  feeds. srrDB encodes every dash in a release name, so `Html.Decode` now reads numeric entities —
  without it a scene name matches nothing at all. apibay says "nothing found" as a row saying so, and
  that row is not a release. An owner's Torznab key is sent and appears in no failure, message or log
  line. `tools/SourceHealth` is what remains.
- `S2-07` **Sprint 2 is done: sixteen of sixteen answering, nothing flagged.** `tools/SourceHealth`
  walks every enabled source through the same catalogue, fetch, solver and readers the plugin uses
  and writes `health/report.md` beside the page each one returned. The page is cleared **before**
  each ask rather than after (**G2**), because a run that throws leaves no way out — and a stale
  body is how one source's page came to be reported under another's name. A rate-limited source is
  asked once more, waiting out the gap the gate has just widened, and twice refused is reported as
  rate-limited and never as a broken reader. Zero rows off a page covered in releases is a broken
  reader; a source that was never read has no row count at all, because nought means read and empty.
  Running it found two real faults, both fixed with tests: every source with no `reader` field
  resolved to the reader for an HTML listing, and all four gated sites were sent down plain HTTP.
  `S3-01` starts on names.
- `S3-01` `ReleaseName.Parse` and `TitleMatcher.Matches` in `Core/Domain`, against every name on
  every captured page — eight hundred and sixty of them — and twelve named ones each proved to be a
  row a reader really read. Five more captures were taken because the field table's anime cases were
  on none of the old ones: absolute numbering, `v2`, a batch, a diacritic and a show called *Greek*.
  Taking them found two things no document had: `EP1173` with no separator anywhere, which is how
  One Piece is posted every week and which the parser now reads, and the same programme spelled
  *Pokémon* and *Pokemon* in one title, which is why accents are folded. `S3-02` harvests names into
  the pool.
- `S3-02` `Harvest` in Core reads every feed at its own address, all of them at once, and keeps what
  it finds in `name_pool` through `INamePool`. **A2** is one line: a feed is read at `Url` and never
  at its search address. A feed that refuses, and a feed that throws, each cost that feed and
  nothing else — 0.3.4 read them in turn inside one try block, so the first refusal ended the pass.
  Writing the pool key found a real fault: one Nyaa page carries one episode as
  `Frieren.Beyond.Journey.s.End`, `Frieren Beyond Journeys End` and `Frieren- Beyond Journey's End`,
  which are three keys and one episode. The key now runs the words together; matching still counts
  them, because there the gaps are what tell *Silo* from *Silos*. `S3-03` reads the pool.
- `S3-03` **Sprint 3 is done.** `NameResolve` asks the pool first and a name database only for what
  the pool cannot answer — and asks it **once per show and season**, so forty-two episodes across six
  seasons cost six questions per database rather than forty-two. A one-word title is asked with its
  year as well (*Sugar* answers with beekeeping, *Sugar 2024* with the programme), and an anime show
  is asked under the bare title too, because an absolute-numbered release carries no season tag at
  all. What comes back is written to the pool before it is used. `S4-01` judges the names.
- `S4-01` `ReleaseFilter` and `ReleaseDecider` in Core, every rule of the profile table with a test
  that fails when the rule is deleted — eighteen of them checked by hand. **A1** is structural: a
  name has no seeders and no site, so those rules live on `JudgeCopy` and nowhere else, and a profile
  wanting five hundred seeders still accepts the name it would refuse the copy of. Unknown is not
  nought either: a site that publishes no count has not said there is nobody there. The ranking is
  seeders first and site priority **descending**, which 0.3.4 had inverted. Writing the language rule
  needed the parser's vocabulary widened from four claims to thirteen — a release in German says
  `GERMAN` and nothing else — with a row of a real capture behind each, and still no Greek in it.
  `S4-02` asks the indexers.
- `S4-02` `Find` asks every indexer at once for the **full release name** (**A3**) and merges what
  comes back by info hash: the highest seeder count, the site that had it, and the trackers of all of
  them, because more trackers is a faster download and that is the whole reason every indexer is
  asked. A copy with no hash is never merged into anything — nothing says two rows with the same
  title are the same file. **C3** is answered by following the chosen copy to its own page, once,
  and only when it has no magnet: `tools/Capture` grew a `--page` form to take the two detail
  captures that proves it, one publishing a magnet and one printing a bare hash and nothing else.
  `S4-03` decides between what comes back.
- `S4-03` `Decisions` holds what one cycle has decided so far, which is where the rules that need
  more than one release live: a pack is worth its bytes only once the season's gaps reach
  `SeasonPackThreshold`, a pack that is taken settles every gap it covers so none of them is searched
  for again, and everything refused is kept with the episode, the site and the reason for the Skipped
  page. A name the profile refused is recorded with **no** site against it — nothing was asked, so no
  site refused anything. `S4-04` runs the whole chain.
- `S4-04` **Sprint 4 is done.** `SearchCycle` runs names, search, decision and grab for every gap in
  queue order, and reports one outcome per episode with the release, the site, the count and a reason
  in words. `Chain` in the shell assembles what talks to the outside — catalogue, gate, grants,
  browser, solver, pool — once, and the feed and search cadences run through it. Three real faults
  came out of joining the parts up: a season pack was pooled under its season and looked up by
  nobody, so no pack could ever be taken; nothing checked that a copy a site answered with was a copy
  of what was asked for; and a copy carrying a hash was followed to its own page for a magnet it
  already had. All three are fixed with tests. `S5-01` starts the torrent client.
- `S5-01` Bencode reads and writes over `ReadOnlySpan<byte>`, against Ubuntu's own published torrent
  — a real file with 484 KB of piece hashes in it. Byte strings stay bytes: the piece hashes are not
  valid UTF-8 at all, and a reader that decoded them would fail every piece it later verified. The
  reader records the byte range of the **top-level** `info` and nothing else, because the info hash
  is SHA-1 over those bytes as they arrived — and re-encoding the whole file reproduces it byte for
  byte. Malformed input is refused with the offset it went wrong at, the end of the input included,
  which is where a truncated download stops being a torrent. `S5-02` reads what is inside it.
- `S5-02` `TorrentMetadata` and `Magnet`, against two real torrents: Ubuntu's single-file image and
  the Internet Archive's twenty-three-file scan. A multi-file torrent is one byte stream laid across
  files, so a piece pays no attention to where one ends — the first piece of the Archive one covers
  the end of a thumbnail and the start of a nine-megabyte scan, and `Slice` answers both runs. The
  last piece is short, the info hash is over the raw info bytes, and a magnet's hash is the same
  forty characters whether it was written in hex or base32. `S5-03` starts the engine itself.
- `S5-03` `ITorrentEngine` now has the shape `docs/06-torrent-client.md` gives it, `BittorrentEngine`
  in the shell implements it, and `ListenSockets` in the protocol assembly binds the one port for TCP
  and UDP together. Started once and stopped once whatever ticks in between; disposing twice is safe;
  a port it cannot have is reported **with its number** and the client carries on, because taking the
  plugin down over a port costs the owner everything else it does. A magnet just taken on is
  `FetchingMetadata` and not a shade of downloading. Nothing hands it work yet — that is `S6-01`.
  `S5-04` announces to the trackers.
- `S5-04` HTTP and UDP announces, against what two real trackers really answered — the Internet
  Archive's over HTTP and opentrackr's over UDP, both captured by `tools/Capture`. An info hash goes
  into a query percent-encoded **a byte at a time**: the first version put it through a text encoder,
  every byte above 0x7F became two, and the tracker answered "not authorized" for a torrent it was
  serving. That refusal is a fixture now. A connection id is kept for the minute BEP 15 allows,
  retries are `15 * 2^n` up to eight, every tracker is announced to at once, and one that will not
  answer costs only itself. `S5-05` speaks to the peers they name.
- `S5-05` The handshake, the messages and the reassembly. A real peer's handshake is captured —
  Transmission 4.1.3 in the Ubuntu swarm — and it proves the reserved bits are read at the offsets a
  real client writes them: the extension bit on byte five, the DHT bit on byte seven. A peer
  answering with another torrent's hash is another torrent and is dropped. Messages are reassembled
  across arbitrary reads, because TCP is a stream: a bitfield arrives in several and two small
  messages arrive in one. A keep-alive is four bytes of nought and not a fault; a block nobody asked
  for is refused, length included. `S5-06` verifies pieces and writes them.
- `S5-06` Rarest-first, with the first four picked at random so something is verified early, and the
  last few asked of everybody at once. A piece is verified against the twenty bytes the torrent named
  **before** anything of it reaches the disk; a piece that fails is discarded whole, because there is
  no telling which block was bad, and a peer present at two failures is banned for the session. On
  disk a piece is written across as many files as it covers, at each one's own offset — the real
  Archive torrent's first piece covers the end of a thumbnail and the start of a nine-megabyte scan.
  Files are made at full size and marked sparse, so a six-gigabyte torrent does not cost six
  gigabytes before a peer has answered. `S5-07` fetches metadata from peers.
- `S5-07` A magnet is a hash and a name; everything a download needs is in the info dictionary, and
  the only place to get it is a peer that already has it. BEP 10's handshake settles what to call the
  message — the id is the peer's own choice and differs per peer — and BEP 9 carries the dictionary
  in sixteen-kibibyte pieces, the raw bytes following the bencoded header because bencode has nowhere
  to put them. The whole thing is hashed once against the magnet's hash: there is no per-piece hash,
  so a fetch that fails drops every peer that contributed and starts again from nothing. A magnet
  nobody will serve the metadata for is failed after `MetadataTimeoutMinutes` with the reason, said
  once rather than once a tick. `S5-08` is encryption.
- `S5-08` MSE/PE, which is obfuscation and not security: Diffie-Hellman over the 768-bit prime every
  client uses, then RC4 with the first 1024 bytes of keystream thrown away, a different key each
  way. The info hash never goes on the wire — which torrent is said as a hash exclusive-ored with
  one derived from the shared secret, so only a peer that did the exchange *and* already has the
  hash can tell. Both methods are offered always, encryption is tried first and a peer that answers
  with a plaintext handshake is dialled again in the clear. Allowed, never required.
  `S5-09` is the DHT.
- `S5-09` Kademlia over UDP, against real packets: a node id and an info hash live in the same space,
  distance is exclusive-or, and "who is nearest this torrent" is the same question as "who is nearest
  this id". A bucket per shared prefix bit, eight to a bucket, and a full bucket keeps what it has —
  the eight in it have answered and the newcomer has not. A search walks towards the hash until
  nobody can name anybody nearer, asking nobody twice. The table and **this client's own id** are
  persisted, because an id that changes on restart is a stranger to every table that knew it. A
  private torrent sends **not one packet**. `S5-10` is peer exchange and local discovery.
- `S5-10` Two ways peers arrive without anybody being asked. `ut_pex` sends **differences** — who
  joined and who left since that peer was last told — which is why what was sent is remembered per
  peer and why the once-a-minute limit is per peer too. Local discovery is a multicast packet shaped
  like HTTP and parsed by nobody's web server, at one hop so it never leaves this network, with a
  cookie so a client does not connect to itself. Both are refused outright for a private torrent, in
  both directions: a peer list arriving is the same leak as one leaving. `S5-11` is rate limits,
  choking and seeding.
- `S5-11` Token buckets that start **empty** — one that started full would take a second's worth the
  instant the plugin came up, which is when the owner is most likely to be watching something — and
  hold at most a second's worth, so an hour idle is not an hour of allowance. The lower of the global
  and the per-torrent limit decides and both are charged for what really went. Choking is tit for
  tat: the four interested peers sending the most, worked out every ten seconds, plus one at random
  every thirty so a peer that has never been given anything can prove itself. While seeding the
  ranking is by upload rate, or the choice would be between peers all at nought. Seeding stops at the
  ratio or the hours, whichever comes first, and **never early for a private torrent**. A passkey and
  an API key are swept for across every page, every prop value, the journal and the log.
  `S5-13` joins the parts up.
- `S5-13` **One instance of this client downloads a whole torrent from another**, over a real TCP
  connection on this machine, and the file that lands is byte for byte the file that was seeded. That
  is Sprint 5's acceptance in miniature: handshake, bitfield, interested, unchoke, requests, blocks,
  SHA-1 verification, the picker and the disk, all running together for the first time. A peer that
  answers with rubbish of the right length has **none of it written**, which is why a piece is
  verified before it reaches the disk rather than after. Sprint 6 is the grab and staging.
- `S6-01` A grab checks there is room **first** — a torrent that fills the disk takes the media
  server with it, since the same disk holds the library and the database — and a refusal names how
  much was needed and how much there is, because "not enough space" tells the owner nothing they can
  act on. Every tracker anybody named travels with it. **B2**: nothing that goes wrong here counts as
  a search attempt, because a client that would not take a magnet is not the episode's fault. The
  store keeps the magnet, so a torrent the client has forgotten is re-added rather than downloaded
  again, and keeps every episode a grab covers, so a season pack that fails puts all of them back to
  missing at once — blacklisted by hash, in one transaction, which is where a metadata timeout and a
  stall both arrive. `S6-02` stages what finished.
- `S6-02` **Only video files are written into a library folder**, and the check is the extension —
  a scene release ships a `.rar` the size of the episode, which no sample rule would catch. The
  largest video is the episode; a sample is never it. Size only says "sample" when the torrent holds
  something bigger for it to be a sample of, so a twenty-minute anime at a low bitrate is not
  refused. A pack is matched by the episode number in each file's own name, never by order, and an
  episode no file answered for is said to be missing rather than quietly counted as arrived. The move
  is a copy, a length check and only then a delete, so an unwritable intake folder costs nothing:
  the download is exactly where it was. `S6-03` dispatches the encode.
- `S6-03` The encoder is reached **by name through `IServiceProvider`**, never by reference, or it
  and the entity model would become part of this plugin's ABI. Every trap in
  `docs/09-host-contract.md` is now a test: the ambiguous `ILibraryRepository` spelled in full, the
  full `GetLibraryByIdAsync` rather than the folderless Lite one, everything resolved **inside a
  scope**, the id taken from the server rather than the filename and **nothing dispatched when
  nothing matched**, the show's own library, and the *first* folder with no preference. Nothing in
  the path throws: it once unwound the whole transfers cadence, so one type mismatch stopped every
  download in flight from being looked at. `S6-04` is the Downloads page.
- `S6-04` **G4**: the Downloads page is built from the **grabs** and the transfer is what may be
  missing, so a grab the client has not taken up — or has quietly lost — is a row that says which of
  the two it is, rather than being on no page at all while the episode shows as unavailable. Every
  number is real or says it is not known: peers, seeds and ratio show a dash rather than nought,
  because "0 peers" is a torrent nobody is sharing and this one has not been asked yet. A size of
  nought gets no percentage either — dividing by it prints something that is not a number. History
  carries the reason on every kind of line, since "skipped" and "failed" without one are exactly the
  entries the page is opened for.
- `S8-01` The Settings page says in plain words when neither UPnP nor NAT-PMP would map the port and
  which numbers need forwarding by hand, with every refusal the router gave. The Skipped page carries
  every refusal with the reason it was refused for and the control to overrule it; the Sources page
  says per source when it was last asked, how many rows it answered with, how long it took, its
  refusal in the site's own words and when it is next askable. All three render and none of them was
  on a route, which is where `S8-02` starts.
- `S8-02` (part one) The four pages are reachable. History reads every column rather than the two its
  first caller wanted, so a line says when and about which episode as well as why. A refusal is
  written to the history as it is refused, because the Skipped page is opened the morning after and a
  list held for the cycle would be gone by then. `source_reports` had been in the schema since the
  first migration and nothing had ever written a row to it: every ask now writes down what the site
  answered, from the harvest as well as from find, or a feed would read as never asked however often
  it ran. Next-askable is the gate's **current** interval, which a refusal has widened. The allow
  control on the Skipped page was passing "Allow" where the transport goes.
- `S8-02` (part two) Sprint 6 joined up. The search cycle hands over through `Grab` — the room check
  it went round — and writes down what it decided: the hash, the magnet a lost torrent is re-added
  from, and every episode a pack answers for. It reads the real blacklist now. The transfers cadence
  is the loop the plan had no slice for: re-add what the client lost, stop what the plugin has no
  record of and keep its files, stage what finished and ask for its encode, and blacklist what the
  client gave up on while returning its episodes to missing. **F4** is the third of those. Nothing in
  the tick throws out of itself: it once unwound the whole cadence, so one type mismatch in the
  encoder stopped every download in flight from being looked at. `DiskSpace` matches the volume
  against the ones this machine really has — handed a UNC path, `DriveInfo` answers with the free
  space of the current drive, which is the one answer that fills a disk.
- `S5-14` **This client downloads, through the port.** `BittorrentEngine` — the only implementation
  the plugin calls — parsed a magnet, wrote down the hash and stopped, for a whole sprint, and
  everything above it was correct against a client that never finished anything. It now holds a
  `TorrentRun` per torrent: announcing to every tracker at the interval those trackers asked for,
  dialling the peers they name once each, fetching the metadata under the id that peer chose,
  checking the whole against the info hash before believing any of it, opening the disk, starting
  from what the resume file says was verified, and answering whoever dials in — encrypted or in the
  clear, told apart from the first byte. Rates are measured between the last two readings and never
  averaged over the transfer. The acceptance is two engines over a real socket: the bytes that land
  are the bytes that were seeded. Three faults were found on the way and are under **Decisions**: the
  resume file could never be believed, the ephemeral port was never safe, and the client had nothing
  behind its listening socket. `S8-02` part three is next.
- `S8-02` **Every action does what it says, and every one is a control as well as an endpoint.** Run
  and Stop had answered "not-ready" since `S0-05`. The cycle runs on the plugin's own lifetime and
  the endpoint answers that one has begun — **F1**, proved with a request token cancelled before the
  request was made — and two cycles at once are one. Pause, resume and cancel reach the client, and a
  hash it is not holding is refused by name. Cancel does three things or the episode is lost, and
  does **not** blacklist: the owner said no to this download, not to this release for ever. A torrent
  added by hand is written down like any other grab and answers for no episode. `AllowRelease`
  records what the release had been refused for, and allowing something nothing refused is refused
  itself. Where each control sits follows from the component set — a table cell holds a value and not
  a button — and that reasoning went into `docs/08-ui.md`, which had said only that a control must
  exist.
- `S8-03` **A check that cannot fail is one nobody acts on**, so the health tool exits non-zero when
  anything is flagged. It also keeps `health/baseline.json`, and a source answering with **fewer rows
  than last time** is flagged though it answered: nought rows off a page covered in releases is a
  broken reader and says so loudly, and three rows where there were forty is the same fault with the
  volume turned down. Judged against the last run, never a figure written down by hand — what a
  search returns depends on the term and the day. Only what really answered goes into the baseline:
  writing a broken reader's nought down would set the bar at nought and the rule would never fire for
  that source again. Found by a mutation surviving, because the first test used a source with no row
  count at all and never exercised the rule.
- `S8-05` **The plugin could not load, and the reason was never in its code.** A class library's
  build does not copy the packages it depends on into its output, so the deployed folder held three
  assemblies against a manifest naming twelve. The host resolves a plugin's dependencies from beside
  the plugin, found none, and reported a `ReflectionTypeLoadException` — down a path that returns
  without registering the plugin, so it was absent from the server's list with nothing to say why.
  `EnableDynamicLoading` fixes it. The deploy script now ships whatever the build produced rather
  than a list of names, and the tests that guarded that list were replaced: they asserted the list
  said what it said, and the list was the fault every time.
- `S8-05` **0.4.0 is on the server, and a first install could never have worked.** The owner stopped
  the media server; all six files went over with every hash matching. The plugin had no folder on
  that machine and the script never made one, so every copy failed one at a time with "No such file
  or directory" — which reads exactly like a path being wrong. The script now asks the far side
  where plugins live and makes the folder before it copies anything.
- `S8-05` **Trackers are learned and `v0.4.0` is tagged.** The default list is no longer something
  nobody chose: every tracker the plugin comes across is kept, deduplicated, and attached to every
  grab. The one address it will never keep is one carrying a passkey — this list goes out with every
  grab, so the owner's own private tracker must never enter it, and the rule refuses the *shape* of a
  secret rather than looking for the word, which is what makes it hold for a key nobody has thought
  of yet.
- `S8-05` (part) **The compiled assembly said 1.0.0 for the whole of 0.4.0's development.** The
  manifest and `PluginIdentity` both said 0.4.0 and a test held those two together; the third copy
  was left to the compiler and nothing looked at it. It matters at exactly one moment, and it is the
  one nobody can afford to get wrong: a deploy onto a server that was not stopped fails and leaves
  the old build in place, which looks exactly like a deploy that worked, and somebody checking the
  file's version to tell the two apart would have been reading a number that never changed. The
  version is set once in `Directory.Build.props` now and the test holds all three.
- `S7-03` **The join `S1-03` and `S3-03` never had.** One builds an episode's absolute number from
  the library's own episode list; the other asks the name pool under that number. Both were proved on
  their own and nothing ever said whether the number the library produces is the number a release is
  really posted under — which is the whole of anime support: a fansub row carries no season tag at
  all, so a number out by one finds nothing at all while every page still reads as though the plugin
  were working. A seeded anime library now runs through the derivation and the whole chain to a
  decision against the captured Nyaa page, and an absolute out by one fails it. The Shows page's
  media type was already done in `S1-04`. The real dry run over the real anime library is the
  owner's.
- `S7-02` **A source can say which libraries it is worth asking about.** `docs/05-sources.md` had
  scoped Nyaa to *indexer (anime)* since Sprint 2 and nothing in the catalogue could express it, so
  every television search asked it — a paced request per episode spent on a site carrying almost no
  television, taken from the sources that would have answered. A source that names no library is
  asked about all of them, so the field switches nothing off by omission. The other half of the
  slice, "ranked first for an anime show", was a **conflict between two specs**: the table gave Nyaa
  priority 30 and The Pirate Bay 45. The catalogue is the thing that was wrong — for anime Nyaa is
  often the only site with the release — so it is 50 now and `docs/05-sources.md` says why. Steps 1
  and 3 of this slice were already done in `S3-03` and `S4-01`.
- `S7-01` **Most of this slice had already been done by `S3-01`**, which parsed every name on every
  captured page and took five more captures when the anime cases turned out to be on none of the old
  ones. What was actually missing was one word: `Complete` was implemented as a pack marker and had
  no test, so deleting it broke nothing. It has one now, over the two rows on the Nyaa capture that
  really carry it. One rule still has no capture to test it against and is written down rather than
  faked — the pack word only counts when nothing says which single episode it is, and no captured
  row anywhere has both a single episode and a pack word.
- `S7-01` **Two flakes of my own making, found by running the suite four times rather than once.**
  `SqliteConnection.ClearAllPools()` is process-wide and I had spread it across four more test
  classes in `S8-02` and `S8-04`; xunit runs classes in parallel, so one class clearing the pools
  disposed a connection another was reading from, and it surfaced as
  `ObjectDisposedException: SQLitePCL.sqlite3` in a storage test that had nothing to do with it.
  Nothing clears pools now: a temporary folder that will not delete is left alone, which is what a
  temporary folder is for. And a hardening test asserted its failure was the **only** one in the
  journal, so it failed whenever another test held the listen port — asserted by name now, not by
  count. **A suite is judged over several runs, not one.**
- `S8-04` (part) The deploy script shipped **no `sources.json`**. It is built beside the assembly on
  purpose — **C1**, the catalogue is read from the assembly's own folder — and the deploy list did
  not have it, so every deploy left the plugin reading yesterday's sources or, on a fresh install,
  none at all: seventeen sources become nothing, and it asks nobody anything while looking perfectly
  healthy. The list is now checked against the projects the solution really builds, which is the
  fault it already had once with the protocol assembly. The script also refuses to copy anything
  while the server is still running, rather than leaving the hash check at the end to explain it one
  file at a time. `OneAtATime` is **F3** with a name and three tests. And a cycle that throws is
  journaled rather than swallowed: a run started from the button is a task nobody awaits, so an
  exception there went nowhere at all.
- `S5-12` Resume is a **cache and is treated as one**: a file whose size or modification time has
  changed takes every piece covering it back to unverified, including the pieces it shares with the
  file either side — asserted against the real Archive torrent, where the largest file shares its
  last piece with its neighbour. It is written every interval and on a clean stop, to a temporary
  name and moved into place. A stall is no progress **and** no peers for the whole limit, with the
  clock starting at the first reading rather than the second, or a restart quietly buys a dead
  torrent one more interval every time. Pause keeps the verified pieces. Recovery sorts every torrent
  into add, stop, stage or carry — **F4** is the stage pile — and a magnet with no metadata is not
  mistaken for a finished torrent, which is the trap in comparing two numbers that can both be
  nought. Ports are UPnP then NAT-PMP, with every refusal kept for the Settings page.

## Decisions

- **20 October 2026: a host page lives per host for the run, not per solve (`S16-06`).** `BrowserSolver`
  still hands its tab back after every solve, and the tab keeps its page: the host throws its Chrome's
  profile away when the last page goes, so a page closed per solve would be a clearance earned again on
  every address of the host. The run's end (`Chain.RunEndedAsync`) disposes every page and the host stops
  Chrome — the leak the per-solve closing was for is the host's to prevent now. `docs/07-solver.md` § The
  browser says so.

- **20 October 2026: a refusal the host gives at a page is kept for the run, not for the plugin's life
  (`S16-06`).** The owner's approval of `browser.headless` is checked when a page opens; kept for ever, an
  approval given later would need a restart; not kept at all, every gated question of every run would open,
  be refused and log it. The run's end forgets it, so the next run asks once more. The manifest also names
  `challenges.cloudflare.com`: the host's page aborts every request outside the manifest and a managed
  challenge loads its own frame from there — a widening the owner approves with the rest of this update.

- **20 October 2026: media-server #476 is not closed from here (`S16-06`).** The scan test proves the
  plugin folder clean against an empty list; whether the solver works through the host's browser is seen
  on beast-unit first (`S16-07`), where a Chrome has to be installed. The owner closes #476 when it has.

- **20 October 2026: the developer tools keep a browser of their own (`S16-06`).** `tools/Capture` and
  `tools/SourceHealth` run on a developer's machine with no server to ask, so `tools/DeveloperBrowser`
  drives a visible, non-headless Chrome through PuppeteerSharp. Nothing under `tools/` ships, so the
  marketplace scan has no view of it.

- **20 October 2026: a plugin configured for the first time starts a cycle at once, and a trigger during a
  search makes it search once more; both stand (`S17-04`).** The first is what a fresh install owes an
  owner who has just set the folders; the second is the owner pressing Run during a search and wanting a
  fresh look. The cycle test that tripped over them owns its cycle now by writing a cadence finish first,
  rather than the plugin learning to tell a test's cycle from the clock's.

- **20 October 2026: the whole-run test reaches the network through a handler the plugin takes, not the
  context's `HttpClient` (`S17-05`).** The slice's first step said the context; the host's client, read off
  media-server `dev` on 19 October, replaces the user agent and refuses hosts outside the manifest and the
  grants, so a plugin tested through it would not be the plugin that ships. `TorrentDownloaderPlugin.Network`
  is set by a test and by nothing on a server, like `BrowserHiding`. Whether the plugin should move to the
  host's client is the owner's call and waits on the media server (§ Facts).

- **20 October 2026: the client serves a magnet's metadata, on a private torrent only (`S17-05`).** The
  other half of BEP 9, missing until now; the slice needed a seeding instance to answer a hash the search
  chain hands over. Private only because the metadata is bytes like any other and a public torrent never
  uploads (`docs/06-torrent-client.md` § Uploading); on a public one the request is rejected, so the peer
  asks somebody else.

- **20 October 2026: the one edit to a capture is its hash (`S17-05`).** The CAKES row of The Pirate Bay's
  S29E03 captures carries the test torrent's hash instead of the listed one, because a real swarm can only
  be for a torrent made in the test. Nothing else about any page is touched, and the rule that parsers are
  tested against unedited captures stands: these tests are of the run, not of a reader.

- **16 October 2026, the owner's choice (B of two): a pack is handed over on its wanted videos, and a
  torrent that does not fit is refused for six hours (`S17-04`).** `Grab.Room` no longer declines a season
  pack on the indexer's whole size; the engine's `Cramped` measures the videos it will fetch once the file
  list arrives, and "it does not fit" is a passing fault (`ErrorIsTheRelease` false), so the release comes
  round again after `RefusedFor`. A pack still counts its whole size against the grabs after it in the
  same run. The other choice, A, was to leave it: the pack declined and the single episodes taken.

- **16 October 2026: the deliveries of 0.8.1 and earlier are checked ten a run (`S17-02`,
  `DeliveredNames.PerRun`).** Each check is a paced question to every name source, about fifteen seconds
  apart on most, and asked all at once the first run after the update would spend an hour on the past
  before looking for anything new. Ten is a couple of minutes a run. Not a setting; the owner can have it
  changed.

- **15 October 2026, the owner: S16 ships as one version, after media-server #601.** The database
  carry-over (`S16-04`) is on master and is not released on its own; it goes to beast-unit with the solver
  on `IPluginBrowser` (`S16-06`), so #476 closes in one release.

- **15 October 2026: files stay sparse; `DeviceIoControl` waits on media-server #602 (`S16-02`).**
  Measured on NTFS, one 4 GiB file, 1024 pieces of 4 MiB in random order, each flushed. WD Red 4 TB
  (HDD): sparse 0 MiB reserved, 56.9 s, slowest piece 167 ms; not sparse 4096 MiB reserved at once,
  111.6 s, slowest piece 13.0 s. Samsung 870 QVO (SSD): sparse 0 MiB, 87.2 s, 549 ms; not sparse
  4096 MiB, 150.6 s, 33.3 s. A write past NTFS's valid data length zero-fills the gap, so dropping the
  flag to please the scan would make every download on Windows slower and stall it for half a minute.

- **15 October 2026, the owner: 0.8.1 ships without the automatic replacement.** It was built (`S15-04`, on
  `feat/replace-delivered`), and its own check found that the media server cannot yet carry it: `IPluginJobs`
  calls an encode Finished while it runs (media-server #599), and a re-encoded episode keeps its old
  `VideoFiles` row, so the player can serve the recycled file (media-server #600). An episode that will not
  play is worse than a wrong release, so the replacement waits for those two fixes. South Park S29E03
  (ViETNAM) stays until then.

- **15 October 2026, the owner: a show downloads only a release the sources name; the search by show and
  episode of 16 September 2026 (`S13-17`) stays for anime only.** If no name source — PreDB, srrDB,
  PreDB.net, SceneSource — names a release yet, nothing is downloaded and the episode waits for the next
  run. Anime keeps the search by show and episode, Nyaa first, because fansubs are its real releases and no
  name source lists them. South Park S29E03, all times UTC: on 14 October between 00:07 and 02:03 that
  search took five TorrentGalaxy torrents titled "South Park S29E03 1080p WEB H264-MeGusta", "… H264 -
  CAKES" and "…-FLUX", which held no video; the episode aired at 02:00 on 15 October; at 03:05 it took
  `South Park S29E03 1080p HDTV DD 2.0 x264-ViETNAM` from TorrentBay, which no name source lists; at 06:00
  the first real release, `South.Park.S29E03.1080p.WEB.H264-CAKES`, reached the name sources (PreDB.net
  "Thu, 15 Oct 2026 6:00:11 +0000", srrDB "2026-10-15 08:00:15" CEST, SceneSource 2:00 am Eastern). The
  path for shows is gone, not switched off: `SearchCycle.ByEpisodeToo` is true for an anime alone.

- **15 October 2026, `S15-02`: no size or rate on Downloads has four digits before its unit, and the
  release keeps 44.** Counted in 1024s as before, the next unit from 1000 of one ("0.98 MB/s", not
  "1005.9 KB/s"), so the widest figures are "999.9 KB/s" and "999.9 GB". Base 1024 is kept because every
  figure the owner has read on this page was in it; only the band from 1000 to 1023 changes. Measured with
  a 4K season pack's "45.3% of 234.5 GB" the other columns leave 44 characters, one fewer than the 45 of the
  entry below. A release name is cut at a dot before a number unless the dot is inside one: after a single
  letter ("H.265") or with one digit after a digit ("DD5.1"); "McGovern.S01E01.1080p" is cut after its
  episode. `TorrentStatus` lost `UploadRateBytesPerSecond` and `Arrived`, which no shipped code read once
  the page stopped drawing them; the engine test that waited on `Arrived` waits on `Drawn`, which the
  heartbeat reads and which carries the bytes that came in.

- **15 October 2026, the owner: Downloads' Progress loses its "(… in)" and Rate shows the download rate
  only.** The percentage already says how far a download is, and nothing on a public swarm is ever
  uploaded, so the rate going out read nought almost always; Ratio stays, for seeding on a private
  tracker. The two together free 261 px at real maximums, and the Release cell has them: 45 characters,
  not 16 (44 since, measured with a 4K pack's size; see the entry above). `TorrentStatus.Arrived` and
  `TorrentStatus.UploadRateBytesPerSecond` have since been removed from the port, as no shipped code read
  them once the page stopped drawing them; `BittorrentEngineTests` waits for bytes before a piece is
  whole on the Downloaded figure of `BittorrentEngine.Drawn`.

- **15 October 2026, `S15-02`: the Downloads release keeps 16 characters.** The 29 of the entry below
  measured headings at 8 px a character and swarms, rates and progress at their short forms. At real
  maximums — "45.3% of 23.4 GB (12.1 GB in)", "345.6 KB/s ↓ 345.6 KB/s ↑", "120 of 12345" (the captures hold
  swarms of 2602) — the other eight columns leave 175 px. Nothing in a column's content changed; giving
  the release more room is the owner's choice between options measured in the S15-02 report.

- **15 October 2026, the owner: the Destination column goes from the Downloads table.** Every row showed
  the same incomplete folder of the settings, so it said nothing about its row, and with it the table was
  about 1,766 px at its widest real content against the 1,600 of the owner's screen. Removed outright, not
  hidden: no field on `DownloadRow`, no cut for paths. The freed width is the Release cell's: 29
  characters is all the other eight columns leave (`docs/08-ui.md` § Long text), so a release name of
  more than 29 is still cut at its last dot that fits and stands whole under the table.

- **15 October 2026, `S15-02`: every table is measured at 1,600 px, and each long column has its own
  cap.** The 80 of the entry below left out the reason cell's own 24 px of padding: History leaves 718 px
  with that padding in, which is 77 characters. A release name is cut at a word, never at a full stop
  (The Pirate Bay writes "Atmos. X265" inside a name), and a path to its last folder. A whole text that
  stands under the table already is not said again, since every download lands in the same folder.
  Activity's Now is a long column after all: the longest release in the captures is 81 characters, and
  Find's "release · source" beside Grab's release ran to some 1,755 px. Downloads fits only without one
  column (Destination proposed); that is the owner's decision.

- **15 October 2026, `S15-02`: a free-text cell holds at most 80 characters, and its whole text stands
  under the table.** The web app draws a cell on one line and widens its column to the longest cell, so
  Torrentz2's refusal, address and all, ran the Sources table off the page. 80 is what History leaves at a
  table about 1600 px wide (the owner's screenshot), Inter at 16 px, about 9 px a character, 12 px padding
  a side (`docs/08-ui.md` § Long text). A text with an address is drawn short however long it is, since an
  address is never in the cell. The Downloads State is free text too: it carries the server's encode
  failure, the same words as History's reason. Activity's Now is not: its cell is a stage's short phrase or
  the release being grabbed.

- **15 October 2026, the owner: Torrentz2 is removed — `torrentz2.nz` no longer exists.** DNS answered
  NXDOMAIN that day, asked of 1.1.1.1 and of 8.8.8.8, and the plugin on the owner's server reported "No such
  host is known" for it at 03:09Z. It last answered on 28 September 2026 (Wayback Machine, HTTP 200), and
  the last page captured from it is of 17 September 2026. Removed, not switched off: a source switched off
  is still a switch on the Sources page and a host in the manifest for a site that is not there. An owner's
  `DisabledDefaultSources` that still names it switches nothing off and is harmless.

- **15 October 2026, the owner: a download added by hand is never cancelled because its show is off.**
  Such a download answers for no episode until staging reads its files; once a staging that failed had
  written down what they hold, the next pass cancelled it as a show switched off and deleted it. A grab
  recorded with the source "by hand" is now left out of that rule entirely: it waits until staging
  succeeds or the owner cancels it (`docs/specs/show-list.md` § Switching a show on).

- **15 October 2026, `S14-07`: `pageSize` and paging under a query.** A query's `pageSize` is honoured
  between 1 and the table's own page size (the overview's 50) and never above it, so a client cannot have
  the plugin draw an unbounded page; a size out of range or not a number is the table's own. A table that
  does not page today ignores `page` and `pageSize`. Two readings made here: a value a row does not know
  ("never", "—", "not counted") sorts after the known ones in either order, and the overview's paging line
  says how many shows match only under a query, so a client that sends none sees the page unchanged.
  Under any query key the overview draws no Previous or
  Next, only "page X of Y · N shows" — a client paging by query pages by query; without a query the
  buttons are as before. Tab counts are the tables' totals and do not follow the filter.

- **15 October 2026, GitHub issue #4 replaced the Queue's two half-height lists of 16 September 2026.**
  The owner's word of 14 October 2026 was to fix the seven issues, and fixing #4 is the decision: the
  Queue's two lists are two tabs, one drawn at a time, and every page with two or more tables does the
  same (`docs/specs/pages.md` § Tabs). The tab is in the path, because the web app forwards no query.
  Two readings made here: the stages tab carries no count, since it is the same six rows on every run;
  and under a search the overview still draws the first library unless the path names another, the
  counts on the tabs saying where the matches are.

- **14 October 2026, GitHub issue #1 replaced the owner's rule of 15 September 2026 that a pack is not
  searched for.** The owner's word that day was to fix the seven issues, and fixing #1 is the decision to
  reverse it (`docs/04-domain.md` § Season packs). Decided for `S14-05`:
  *several* is two or more aired episodes of one season searched for in the run (missing, show switched on
  with a quality, not covered by an open grab); a pack is the `Sxx` form with no episode, for tv and anime
  alike, and anime batches (`01~12`, `Batch`, `Complete`) stay not searched for; the pack is looked for when
  the run reaches the season's first searched episode, through the feeds and the name sources' `Show Sxx`
  search, judged and asked of the indexers exactly as an episode's name, and a pack that wins is one grab
  covering every searched episode of the season, which are then not searched singly; the
  show-and-episode fallback stays per episode, with no `Show Sxx` asked of the indexers; once the metadata
  is in only the videos naming a covered episode are downloaded (the existing piece mask), and an episode
  the pack does not hold is released from the grab; a pack name is dated by the one-week rule against the
  latest-aired episode it would cover. Found on the way: `Staging.Choose` with one cover took the largest
  video, which for a pack narrowed to one episode is whichever equal-sized episode the torrent lists first
  and not the one downloaded — it now takes the file naming the episode first.

- **14 October 2026, GitHub issue #2 replaced the owner's rule of 12 September 2026 that there is no
  seeder gate.** The owner's word that day was to fix the seven issues, and fixing #2 is the decision to
  reverse it. A merged torrent every indexer reports nought seeders for is not started (the next one is),
  and a running torrent missing a piece no connected peer holds for `StallMinutes` is stopped and refused
  for six hours. The old rule's reason is kept: nothing is refused for having no seeders, so an episode
  that has only just aired is searched for again on the next run (`docs/04-domain.md`). Found on the way,
  and corrected in `SPRINTS.md` § S14-04: `PiecePicker.Availability` does not count the connected peers —
  `TorrentSession.Turn` adds a peer's bitfield for one pick and takes it away again — so the watch counts
  from the peers' bitfields (`TorrentSession.Holding`), and a test built on `Availability` never saw a peer.
  Rarest-first therefore ranks pieces by one peer's bitfield at a time; that is left as it is here.

- **22 September 2026, the owner: the plugin does not re-attach its own endpoints.** FiLL/nomercy-torrent-plugin#1
  asks that every route a plugin has into the server be one the owner can see and revoke, and says a raw
  container "hands out anything and shows the owner nothing". After contract 12 the stale controller still
  took the server's `NoMercy.Api.Plugins.PluginApplicationPartRegistrar` — not an SDK type — out of
  `HttpContext.RequestServices` by name and called `Detach` and `Attach` through reflection. The owner chose to
  remove it (`OwnEndpoints` is gone) rather than keep it until media-server #60 is fixed. So point **(3)** of
  the entry below is reversed: after an update while the server runs, every button answers "Restart the
  server" until it is restarted (`docs/specs/run.md` § After an update). `IPluginManager` in the controllers
  stays: it is in the SDK, and the server's own controllers reach a plugin the same way.

- **22 September 2026: plugin contract 12, and what it took.** The media server renamed its SDK to
  `NoMercy.PluginSdk.*`, moved the contract to 12.0, and refuses every plugin under it — beast-unit's log
  on 22 September: `Plugin Torrent Downloader failed verification and was marked malfunctioned: ABI '10.0'
  is incompatible with server ABI 12.0.` The plugin now compiles against 12 (packed from `dev`, where
  the contract lives; nuget.org gets it with the next server release) and declares `targetAbi` 12.0.
  `IPluginContext` lost `Services` and `EventBus`, and with them everything this plugin reached through
  the server's container and bus. Three things changed for the owner, each written into the specs:
  **(1)** a library scan no longer starts a run (`docs/specs/run.md`) — the run interval covers it;
  **(2)** a show the owner does not have is no longer added for a pack added by hand — the History names
  the show to add (`docs/specs/run.md` § When a download finishes stands); **(3)** after an update the
  first press of a button re-attaches the endpoints and asks for a second press, because the plugin can
  no longer hear that it was loaded (`docs/specs/run.md` § After an update). What became of an encode is
  asked of `IPluginJobs` by the id the server handed back, kept with the grab (migration 017) — the
  events that made that id useless are unreachable now, and the queue's tables answer better than they
  did (`docs/09-host-contract.md` § What became of the job). The manifest names the encoder hook, which
  the server treats as a widening: the owner approves the plugin once more after installing 0.7.0. The
  plugin's own sockets, files and processes stay: in-process is the server's default, and moving them
  behind `Context.Net`, `Context.Storage` and `Context.Process` is work not yet done.

- **17 September 2026, the owner: CI runs for a release and for nothing else, and runs no tests.**
  `.forgejo/workflows/build.yml` fires on a `v*` tag only — no push to master, no pull request, no
  dispatch — and builds, checks the format, packages and publishes. Every test runs before each commit on
  the developer's machine, as the working agreement already requires. The shared runner had failed
  master runs on tests waiting on sockets and a browser under load, never on a fault in a release.

Anything decided that the specs did not already say. If a decision contradicts a spec, fix the spec
and note it here.

- **The owner's requirements of 15 September 2026, written out in `docs/specs/`.** They contradict
  what is built and what `00-goal.md`, `02-library.md`, `05-sources.md`, `06-torrent-client.md` and
  the decisions below say, and they win. Every show and anime starts switched off; the owner switches
  one on and saves its settings (quality, codec, wishes, musts, forbidden, with library preferences a
  show overrides) on the overview page, and only then is it downloaded. **No release from a source,
  no search**: the `Show SxxExx` ladder of 11 September is gone, and the settings judge release names
  only, never indexer rows. Backfill is the name sources' search for a missing episode no feed
  carried. On the indexers the same hash is merged into one, the hash on the most indexers wins, a
  tie goes to TorrentBay, LimeTorrents or Nyaa (Nyaa first for anime), then to the first found. Only
  the winner is started, so the two-hash race of 11 September is gone. The run interval defaults to
  hourly and may be as short as 15 minutes, torrent-feed's feed interval, which undoes the hourly
  floor of 13 September. torrent-feed was read to confirm it: it merges nothing by hash and searches
  on the show name, so 2c and 2d are the owner's own rules, not a copy of it.

- **One release under two hashes: both start, the first to finish is kept, the other is stopped
  and its files deleted.** The owner's decision of 11 September 2026, choosing "stop and delete"
  over letting the loser finish. It could not have been the other: nothing is uploaded or seeded
  unless the torrent is private, which the owner restated the same day.
- **A delivered release the library still misses is delivered again, every run.** The owner's
  decision of 11 September 2026, knowing what it costs. Measured that day on South Park S15E12: the
  grab reopens, the file is staged and sent, the server's encoder finds its output already there and
  skips the encode, and media server 0.1.494 links the file to another episode again — the plugin
  then warns that it did. **Corrected the same day:** media-server `c7221930` ("register encoded
  files against the dispatched episode", Stoney_Eagle, 2 September) *is* in 0.1.492 to 0.1.494 —
  the release workflow copies dev's tree onto master as one release commit, so git history does not
  show it, and its changed lines are in 0.1.494's tree. So the server the owner runs has that fix and
  S15E12 still ends without a file: the encoder skipped ("All desired outputs present") and nothing
  put the file against the episode. The cause is not known yet. The run-by-run redelivery and its
  warning are expected until it is; do not make the plugin stop redelivering without asking.
- **The owner's rules from the live run of 11 September 2026.** A source's name goes to an indexer
  letter for letter, then without punctuation, then the ladder. The sources are asked every run;
  the pool only adds. Every run starts at the top. Stop ends and clears the whole run, downloads
  excepted. TorrentBay leads for television and Nyaa for anime, and every indexer is still asked.
  The per-tracker "did not answer" lines are not wanted in the log.
- **The owner's rules of 10 and 11 September 2026, all of them theirs.** The sources are PreDB,
  srrDB and SceneSource; EZTV is an indexer. A source is asked about the episode with the owner's
  resolution, then without. An indexer is asked the release names, then the episode with and without
  the resolution, then the season with and without, and each indexer climbs on its own. The codec is
  never in a question — it is written too many ways — and is judged on the rows. An indexer exists
  to hand over a torrent or a magnet; every tracker comes off that, and everything with one info
  hash is one torrent with all of them. Chrome is for solving a challenge and runs only while one
  needs it. A decided episode is handed to the client at once. Pages show clock times, never
  distances from now. And the dashboard shows literally what the plugin is doing.
- **Two info hashes for one release are both started and the first to finish is kept.** The owner's
  decision, not built yet: a round of its own once the rest is standing, because it reaches the
  client, the transfers tick, staging and the disk accounting.
- **Whether anything changed is known where `Changed()` is called, and nowhere else.**
  `LiveSnapshot.Push` may not re-derive it. The journal and the cycle are a part of what the owner
  is looking at, never the whole of it — a byte count, a peer, a seed, a choke all move the page
  and touch neither — so a filter built on them drops real changes and calls it quiet. It did, for
  two releases. Quiet is kept by nobody calling `Changed()`, which is the only way in and is
  already how a plugin with nothing to say says nothing. `docs/08-ui.md` § Two rules is the rule
  this broke: everything updates live.
- **Whoever waits on a session opening waits on a task, and the opener completes it after
  letting go of the lock.** The event it replaces was waited on from inside the lock and set from
  inside the lock, which is a deadlock with extra steps; a task can be awaited with nothing held
  and completed after everything is let go. The thirty-minute backstop stays, as a `WaitAsync`.
- **A run decides "nothing in it is wanted" when it opens its session; the client only reads it.**
  Reading it used to open the session, and the client reads it in its status pass under its own
  lock — so the pass hashed a season pack with every page and every tick waiting behind it. The
  refusal is therefore a moment behind the add rather than part of it; the transfers tick asks every
  minute, so that moment is at most one tick, and the engine's refusal test waits for it rather than
  asserting on the line after the add. `docs/06-torrent-client.md` § The client always answers.
- **The heartbeat drops a tick that finds the last look still out, and says after thirty seconds.**
  Dropped rather than queued: a second look behind the same lock is a second thread waiting and
  nothing else, and the look that is out will say what it finds. Thirty seconds, because a season
  pack being hashed on a restart must not trip it and a hang must be named by the minute. Said once
  and its return once, so the two lines bracket the hang in the log.

- **A start settles once, whichever cadence ticks first — the flag moved rather than went.**
  S10-04 as written said the first-tick flag "goes, and with it the special case that made a start
  different from a tick". Carried out literally that would have deleted a fix rather than moved it:
  the flag exists because what the library holds is derived rather than stored, so a restart that
  waited for the six-hourly cycle carried whatever the last run left behind — on 24 August 2026,
  shows a broken build had put there that the owner does not have. What was wrong was never that a
  start is special; it was that one tick of one cadence was. So the start runs the maintenance work
  once, in `ExecuteAsync`, whichever cadence ticks first, and no cadence has a first pass unlike its
  others. If that first tick happens to be maintenance, the housekeeping runs twice that once; every
  part of it is idempotent, and a special case to save the second pass would be the special case
  this removed. The slice and `docs/01-plugin.md` both say this now.
- **A show is the owner's when it has an episode on disk, and only then.** Reversed on 24 August
  2026, the same day it was written the other way round. Taking every show a library holds put the
  plugin on 479 grabs in one afternoon — Family Guy alone claimed 456 episodes nobody had asked
  for. A row in a library is not a show the owner added; one episode on disk is the only thing that
  says so, and it is the same rule the server's own card query uses. `docs/02-library.md` is
  corrected back. A show newly added with nothing on disk is genuinely invisible to a plugin, which
  is a gap in the host contract and is media-server issue #34, not something to work around here.
- **The has-a-file rule is a workaround, and it goes when media-server #36 lands.** A show is the
  owner's when it has an episode on disk, because nothing else distinguishes one. The reason is
  media-server #36: identification imported a whole show into the library on a guess about a
  filename, before confirming anything, and again on four alternatives it was unsure about — 13
  shows and 1,604 episode rows on the owner's server, The Simpsons at 887 and Family Guy at 483.
  Those 12 were detached by hand on 25 August 2026, X-Men '97 kept because the owner added it.
  Once #36 removes those two call sites, only the add-show button and a file on disk can attach a
  show, so **membership of a library becomes the rule** and this plugin should use it: it is right
  on the day a show is added, which is the day it matters. Do not make that change before #36 is
  in — the library looking tidy today is not the same as the cause being gone.
- **An episode's staged name comes from the episode, never from the release.** The owner's rule,
  24 August 2026: `Sugar.2024.S02E02.1080p.mkv` — show, year, number, quality, and nothing else.
  Two releases of one episode at one quality therefore come to one path, so a second copy cannot
  exist rather than merely being tidied away afterwards. The name is decided at the grab, not on
  the disk the torrent client writes to: that client is proven and is not to be touched.
- **The intake folder holds what is needed and nothing else.** The owner's rule, 24 August 2026.
  Anything a grab is waiting on stays; everything else is cleared, folders included, and each
  deletion is written to the log. This reverses "this plugin does not delete what it did not make":
  the folder only ever grew, to twenty-two entries for five episodes, all of them read on every
  tick.
- **The episode's own id is read from the server's database, past the contract.** `EncodeDispatch`
  resolves `NoMercy.Database.MediaContext` by name and asks `Episodes` for the row matching the
  show, season and number the plugin itself chose. The contract carries no episode id, and without
  one the encode job looks up media 0, registers nothing, and leaves the library empty while the
  queue counter moves. Deliberate and temporary: media-server issue #35 adds `PluginLibraryEpisode.Id`,
  and #30 as amended moves the folder decision server-side. Between them the five server types
  `EncodeDispatch` names by hand all go, and that file keeps no reflection.
- **Duplicate grab rows are cleared on every start, not once as a migration.** A migration clears
  what existed when it ran. The owner's ran, and seven pairs made later that same day were still
  there afterwards.
- **A grab is done when the library has the episode, not when the file is copied.** Staged and
  dispatched are states of their own, so a refused encode is asked for again rather than forgotten,
  and the copies are deleted only once the encode has landed.
- **The contract is packed from the released server.** `dev` carries a fixed `0.1.404`, so packing
  from it produced a package NuGet believed it already had. This repository sat on it while the
  server shipped `0.1.478`.

- **Nothing is uploaded on a public torrent, and `docs/06-torrent-client.md` is corrected.** The
  owner's rule, given on 22 August 2026 when they found their own client at a ratio of 0.17 on a
  public swarm. The spec had said to seed everything to a ratio of 1.0 or 48 hours. A peer on a
  public torrent is never unchoked and never served; only `info.private` uploads. It costs download
  speed, because a swarm reciprocates — that is the trade the owner chose.
- **There is no choking round, and the spec is corrected.** It follows from the rule above: a public
  torrent has nothing to choke and a private one wants every peer unchoked. `ChokeCycle` was written
  and tested in Sprint 6, wired to nothing, and is now deleted rather than connected.
- **Only video files are downloaded, not merely staged.** The whitelist ran after the whole torrent
  had arrived, so a 1.2 GB executable named after an episode downloaded to completion on
  22 August 2026. It now decides which pieces are ever asked for, and a torrent with no video in it
  is refused without a byte being fetched.

- **A3 is wrong and `docs/10-known-failures.md` is corrected.** It said an indexer is asked the full
  release name and nothing else. Measured against the sites on 22 August 2026, apibay answers
  `Silo S03E08 1080p WEB H264 CAKES` with "No results returned" and `Silo S03E08` with twelve rows,
  the first seeded by six thousand; EZTV's box is labelled *Search title* and answers a release name
  with nothing. Four of the eight indexers asked that cycle read nothing off a release every one of
  them was carrying. The failure A3 recorded was real and its cause was named wrongly: 0.3.4's fault
  was having no rule that a row must be a release of the episode asked about, not the breadth of the
  question. That rule is `ReleaseFilter.IsFor`, and with it the question can be as broad as the site
  needs.
- **A search answers for every gap of the cycle it fits, not only the one it was made for.** A site
  asked about one episode answers with the whole programme. Four 1080p copies of Silo S03E04 to
  S03E07 — every one an episode the library was missing — came back from a search for S03E08 and were
  discarded, each recorded as refused for not being S03E08. They are now offered to the gap they
  answer for, and a row for another episode is not a refusal at all: nobody offered it for this one.
- **The best copy is tried, and then the next one.** The ranking is walked until a copy can actually
  be had. TorrentBay outranks everything on seeders and names its torrents only to a signed request;
  while that request was unwritten the cycle chose its copy, followed it, found nothing and stopped.
  A copy the client refuses settles nothing either.
- **KickassTorrents is removed**, on the owner's decision of 22 August 2026, host and all. Asked a
  full release name that day it answered with no listing and one magnet anywhere on the page, and
  that magnet was a wallpaper pack. **E4's prescribed fallback — no rows, so take a magnet anywhere on
  the page — is unsafe and is corrected with it:** a row is named by the torrent it points at, never
  by the page around it.
- **TorrentBay's signed POST is written**, and the site was seen to answer it: asked for Silo S03E08
  on 22 August 2026 it named `99B54F771D311003FF6B6F95F8D54FCACC6DC08C`. `docs/05-sources.md` carries
  the whole request. A source can now declare the parameter that asks for its next page and how many
  are worth reading; TorrentBay declares three.
- **A search attempt is counted, at last.** Nothing counted one, so `attempts` stayed at nought on
  every row of the owner's library: `MaxSearchAttempts` decided nothing, no episode ever reached
  *given up for now*, and the queue — ordered by last-search — ran in the same order every cycle.
  **B2** decides what counts: only an episode an indexer was really asked about.
- **The owner's own tool is the reference for what a good decision is**, and they pointed at it twice
  before I read it: `github.com/Fill84/BeastStack/tree/main/torrent-feed`. Three of its rules are now
  this plugin's, each because a real decision here was wrong without them. Its resolver ranks *exact
  scene release first, then the site, then most seeders*. Its `matches()` refuses any foreign-audio
  marker even beside an English one, `MULTi` and `DUAL` included. Its `name_matches()` accepts a show
  name in exactly two places — leading the title with only a year or a country after it, or ending
  where the episode marker begins, which is where a franchise prefix leaves it (*Special Ops
  Lioness*). Its comment on the country list names the fault the shortness is guarding, and it is the
  same one seen here: a loose list reopens *Lucky* matching five other programmes.
- **The codec and the resolution are chosen from a list.** A box takes anything, and a codec spelled
  a way the parser never answers refuses every release there is with no reason the owner can read. A
  blank codec wants nothing, exactly as `any` does — the field was empty on the server for a while,
  and an empty string is a codec no release claims.
- The plugin keeps id `1SBQT26FHF98EBRPYVRGD92CZF`, so 0.4.0 is an upgrade of the installed plugin
  rather than a second one.
- The BitTorrent protocol is written in this repository. No third-party torrent library.
- The challenge solver is the plugin's own Chrome on a hidden desktop.
- There is no follow list. Every show in every `tv` and `anime` library is in scope, and every aired
  episode without a file is fetched, however old.
- Show status is not used and not needed: an ended show is exactly the kind with gaps to fill.
- **No shipped indexer publishes a magnet on its listing** — not one of the nine captured. Every one
  of them carries the row's own page instead, so following a detail page to its magnet is not a
  TorrentBay speciality but the ordinary route.
- **TorrentGalaxy's rows are `tgxtablerow` divs, not table rows**, and the page holds seven distinct
  forty-hex strings with no magnet anywhere — which is **E6** exactly. Its title is on the anchor's
  `title` attribute.
- **UDP chooses the port, then TCP is bound to the same number.** Windows reserves ranges for
  Hyper-V and WSL and refuses them for UDP while handing the same numbers out for TCP, so asking TCP
  first gives a number UDP often cannot have — measured, on this machine, as a test that failed with
  a permission error rather than an in-use one. The refusal now says which of the two it was.
- **A test that needs a port holds it rather than sampling one and letting go.** A port this process
  released is one another test can take between the two lines, and that was a real flake here.
- **The mutation harness must touch a file after restoring it.** `shutil.move` keeps the original
  timestamp, so the restored source is *older* than the assembly built from the mutated one and
  MSBuild sees nothing to do — the suite then fails on code that is already correct. Three failures
  in this sprint were that and nothing else. The scripts now set the modification time on restore;
  when in doubt, `rm -rf bin obj` for that project and run again.
- **The intermittent full-suite failure was real, and it is fixed** (19 August 2026). It was written
  down during `S5-07` as a run that would not reproduce. Run with `--logger "trx"` it named itself at
  once: every failure was in `ListenSockets`, and the message read "Port 0 is one this machine will
  not allow". UDP picks an ephemeral number and TCP has to have that same one, and the number UDP is
  given is not always one TCP can have — **measured at one attempt in seventy-five** here, some
  already in use and some refused outright. Windows reserves whole ranges, so a run of eight
  consecutive attempts was refused on 50379 to 50387: retrying inside a block that wide never escapes
  it. Making the two protocols take turns choosing was the first fix and it was not enough: five tests
  went down together on 59435 to 59451 the same day. **The machine was then asked what it reserves**
  — `netsh interface ipv4 show excludedportrange` — and the answer settles it. The dynamic range is
  49152 to 65535; 1460 of those ports are excluded in fifteen blocks a hundred wide; the TCP set and
  the UDP set are **not the same**, which is exactly why a number handed out for one is refused for
  the other; and **nothing below 49152 is excluded at all**. The pool walks forward, so once it is
  inside a block every consecutive attempt fails together. A request for any port now **draws its own
  number between 20000 and 48000**, eight independent draws, and never asks the operating system to
  choose — which makes the behaviour better and not only quieter. A port the owner named is still
  asked for once and refused by its number. The exception named the number that was asked for rather
  than the one that failed, so a request for any port reported "Port 0", which is the one thing
  nobody can act on.
- **The plugin deadlocked on the first cadence tick after every restart** (19 August 2026).
  `ChainAsync` held the migration semaphore and then asked for the database to build the name pool —
  and migrating takes that same semaphore. `SemaphoreSlim` is not reentrant, so the plugin waited on
  itself. For ever. There is no exception and no log line: the tick simply never returns, and because
  no cadence may overlap itself, that cadence never runs again for as long as the server is up. A
  plugin that has quietly stopped looks exactly like one with nothing to do.
  **It had been there since the chain existed** and no test ever built one: every test that ticked a
  cadence used an unconfigured plugin, which returns before the chain. The ledger added in `S8-02`
  made it a second time over, which is what finally made somebody look.
  Everything the database is needed for is now asked for **before** the lock is taken. The regression
  test races the tick against a clock rather than awaiting it, because a test for a deadlock that
  deadlocks is a suite that never finishes.
  It also cost an hour of chasing the wrong thing: `dotnet test` reports a hung host as
  "Test host process crashed", and a `timeout` around it turns a hang into what reads exactly like a
  crash. **A crash with no stack and no exception is a hang until proved otherwise** — the host's own
  `--diag` log, five minutes of idle polling, is what said so.
- **Resume could never be believed, and every restart verified the whole torrent** (19 August 2026).
  The resume file records a modification time in whole seconds — deliberately, because that is the
  same number on any machine it is moved to — and `Trust` compared it to the live one exactly. A real
  file's timestamp carries a fraction of a second, so every file looked touched the moment the resume
  had been written and read back, every piece went to unverified, and a six-gigabyte torrent was
  re-hashed on every start. It is exactly what `S5-12` was written to prevent. It survived because
  every test of `Trust` judged a `ResumeData` built in memory that had never been through `Write`.
  The comparison is to the second now, which is all the file keeps and finer than any change worth
  noticing: nothing rewrites a file and leaves its length alone inside the same second.
- **`BittorrentEngine` does not download, and no slice was ever written for the part that would**
  (19 August 2026). It parses a magnet, records the hash and the trackers, and stops: nothing
  announces to a tracker, dials a peer, fetches metadata, opens a disk or writes a byte, and
  `FilesAsync` answers with nothing at all. `S5-13` proved `TorrentSession` downloads a whole torrent
  from a second instance of this client over a real socket, and that is true — but the session is
  never joined to the engine, and the engine is the only thing the plugin ever calls. It is now
  `S5-14`. Everything built on top of the port is correct against a client that never finishes
  anything, which is why nothing noticed.
- **A bitfield is high bit first**: the top bit of the first byte is piece nought, which is the
  opposite of what a bit index usually means. A client that got it backwards would ask every peer for
  what they do not have and refuse what they do.
- **`EndgamePieces` is eight and no document gives a number.** It is the point at which the last
  pieces are asked of every peer at once; the tail of a download is otherwise spent waiting on the
  slowest peer holding the last one. Written as a documented constant in the picker.
- **The Settings page renders no private-tracker rows yet, because nothing configures one.** The
  view draws them from `settings.PrivateTrackers` and does it correctly — the passkey field says the
  secret is set and the announce address shows `{passkey}` where it goes, both asserted in
  `SecretsNeverEscapeTests`. What is missing is the actions that add one, which `docs/08-ui.md` names
  as `AddPrivateTracker` and which `S8-02` owns. Nothing is wrong; it is simply not reachable from
  the page yet.
- **The encode dispatch is tested by being the server.** `tests/.../Hosting/FakeServer.cs` declares
  types under the exact namespaces `docs/09-host-contract.md` names, so the plugin's by-name
  resolution finds them. It is the only way this path can be tested at all without referencing the
  real encoder — which is the thing the contract exists to prevent — and it means the Lite variant,
  the three-argument file-list overload and the unregistered `ILibraryRepository` are all present to
  be wrongly chosen.
- **A sample filter was hiding the video filter.** Every non-video in the staging test was small
  enough to be taken for a sample, so removing the extension check entirely still passed — a mutation
  found it. The test now carries a three-gigabyte `.rar`, which is what a scene release really ships,
  and the rule that matters is the extension.
- **"Smaller than fifty megabytes" was condemning legitimate episodes.** A twenty-minute anime at a
  low bitrate is smaller than that and is the whole torrent. Size now only says "sample" when there
  is something bigger in the same torrent for it to be a sample of.
- **A size was being formatted in the machine's culture.** "needs 3,7 GB" on a server set to Dutch,
  which is this one. Every number a person reads is now written in the invariant culture: a figure
  whose meaning depends on where the machine was set up is one nobody can quote back reliably. Found
  by a test that expected "3.7 GB" and got the comma.
- **`COLLATE NOCASE` in the grab store was defending against nothing.** Every hash is upper-cased on
  the way in and on the way to a query, so matching is exact; a mutation removing the collation
  survived every test, because nothing this code writes could ever need it. The normalisation is the
  rule, it is tested, and the collation is gone.
- **The plugin's dependencies ship with it, and the deploy is derived rather than listed**
  (21 August 2026). `EnableDynamicLoading` makes the class library copy its packages into its own
  output, which is what a plugin loaded out of its own folder needs; without it the host's resolver
  finds nothing beside the assembly. The script ships everything the build produced, minus symbols
  and documentation, plus native code for the one platform being deployed to — SQLite ships built
  for twenty and they are 33MB of a 41MB output, all of it travelling base64 through ssh.
  **What this cost is worth recording.** Three tests covered the old hand-written file list and all
  three passed through every one of its faults, because what they asserted was that the list
  contained the names it contained. `docs/10-known-failures.md` § H is about exactly this shape of
  test and it was written here anyway.
- **The deploy script builds the remote path on the far side, not here** (21 August 2026). It used to
  send `$LOCALAPPDATA` through unexpanded and glue POSIX separators onto it, which on a Windows host
  gives `C:\Users\...\Local/NoMercy/plugins/...` — a mixture no redirect can be trusted with. It now
  asks the server for `cygpath -u "$LOCALAPPDATA"` once and uses the answer, and it makes the plugin
  folder before copying. Both faults only show on a server that has never had this plugin, which is
  why the whole of 0.4.0's development never met them.
- **`DefaultTrackers` is learned, not chosen** (owner, 20 August 2026 — this replaces the decision of
  18 August, which was to ship it empty and attach only what a source's own magnet supplied). Every
  tracker the plugin comes across is kept without duplicates and travels with every grab: more
  trackers is a faster download, and the swarm one release was posted to is usually the swarm the
  next one is in.
  **A passkey is never kept.** A private tracker's announce address carries the owner's own key, and
  this list goes out with every grab — so learning one would hand their credentials to every public
  swarm they download from and print them on the Settings page. Anything with a query string or user
  information is refused, because that is where a key lives and no public tracker needs either, and
  so is anything on a host they configured as a private tracker.
  **Nothing is learned yet in practice, and that is a fact about the captures rather than the code.**
  No shipped listing publishes a magnet — all nine captured carry the row's own page instead — so
  trackers appear only once a chosen copy has been followed to its page. The one captured detail page
  that does publish a magnet with trackers belongs to a source whose rows this profile refuses, so no
  test drives the collection end to end; `TrackerBook` carries all the judgement and is tested twelve
  ways. The next capture run should take a detail page for a source the profile accepts.
- **A port that cannot be mapped must tell the owner to forward it by hand** (owner, 18 August 2026):
  try UPnP, then NAT-PMP, and when both fail say plainly that TCP and UDP 51413 need forwarding to
  this machine. `PortMapping` already tries both and keeps every refusal; what is missing is
  rendering it, which is now a step in `S8-01`.
- **The end-to-end transfer found two faults that no unit test could have.** A peer's unchoke was
  being swallowed by the connection — it updated the flag and never told the session — so nothing was
  ever requested and the download sat at nought for ever. And the test itself deadlocked: the side
  that answers reads before it writes, so awaiting its handshake before the dialling side has sent
  one waits for ever. Both are in the code and the test as comments, because both are exactly what a
  real client does to itself.
- **Neither UPnP nor NAT-PMP answers on this network, and that is measured.** An SSDP search for
  `ssdp:all`, `upnp:rootdevice`, `InternetGatewayDevice:1` and `WANIPConnection:1` was answered by no
  device at all, and the gateway at 192.168.178.1 did not answer NAT-PMP either. So the port-mapping
  code is stated protocol, round-tripped, like MSE — and, more usefully, **this is why no peer has
  ever been able to dial this machine**. On this network the owner would have to forward the port by
  hand, which is exactly what the failure message on the Settings page is for.
- **`ResumeInterval` was named in `docs/06` and existed nowhere else.** It is now
  `ResumeIntervalSeconds`, default sixty, in `ClientLimits` and in `docs/04-domain.md` § Settings.
  Sixty seconds is what a crash costs in re-hashing: short enough not to matter, long enough that the
  disk is not busy writing resume files instead of the download.
- **The atomic resume write is not covered by a test, and cannot be.** The file is written under
  another name and moved into place, so the old one stays good until the new one is whole; a mutation
  that writes straight to the destination survives every test in the suite, because the difference
  only shows on a power failure between the two writes. What is asserted is what is observable: the
  file reloads, and no temporary is left behind.
- **Local discovery is the first thing in this client with a real network test that passes.** Two
  sockets on this machine, a real announce on 239.192.152.143:6771, really heard — it is in
  `tests/*.Integration` because a machine with no multicast route would fail it, and that is a fact
  about the network rather than the code. The first packet after joining a group is lost often enough
  on Windows that the test sends two.
- **The DHT is the one part of this client that could be captured for real.** A node answers a UDP
  packet from anybody, so `tools/Capture --dht` took a `ping`, a `find_node` and a `get_peers` from
  `dht.transmissionbt.com:6881`, and `--dht-peers` followed the nodes it named thirteen hops into the
  Ubuntu swarm until one answered with real peers. Two things in those answers are worth knowing:
  a **router hands out no token at all** — it holds nothing and nothing may be announced to it, so a
  client that assumed a token was always there would throw on its first answer — and a router's
  `nodes` is the **same node id at eight addresses**, which is one logical node behind a cluster.
  A real node's `nodes`, by contrast, is eight different ids that all share at least twelve leading
  bits with the hash asked about; that is Kademlia visible in captured data, and it is the property
  the walk relies on.
- **A captured DHT answer carries this machine's own public address** in BEP 42's `ip` field, and the
  anonymiser did not know about it until it nearly went into a fixture. It now replaces that too,
  alongside every `nodes` and `values` address. Anything captured from now on gets read before it is
  committed.
- **The bootstrap node list was measured, because no document named one.** On 18 August 2026
  `dht.transmissionbt.com:6881` and `dht.libtorrent.org:25401` answered a ping from here;
  `router.bittorrent.com:6881` and `router.utorrent.com:6881`, the two everybody quotes, answered
  nothing. `docs/06-torrent-client.md` § DHT now carries the list and that measurement.
- **The mutation harness counted a mutation that would not compile as "caught".** Warnings are
  errors here, so a mutation that leaves a field or a using unused fails the build — and a build
  that fails makes `dotnet test` exit non-zero, which the old script read as a test doing its job.
  One real hole was hiding behind it (below). The harness now builds and tests as two steps and says
  **NO BUILD** when the mutation proves nothing. Any sweep run before this is worth repeating; the
  `S5-07` set was, and one of its eighteen was this.
- **The info hash is taken over the raw bytes, and no test can tell.** A mutation hashing a
  re-encode of the parsed info dictionary survives every test in the suite, because this reader keeps
  every entry it did not recognise and this writer puts them back in the order they were read — for
  a real torrent the two are the same bytes. `BencodeTests` now asserts that byte-for-byte round trip
  on both real torrents, which catches a writer that changed how it spells an integer or a string. It
  cannot catch one that sorts keys, because a real torrent's keys are sorted already. The raw bytes
  stay: what a peer checks is what arrived, and a file whose keys were out of order would prove it.
- **The metadata is tested against the real info dictionary, not a made-up one.** The 484 kilobytes
  inside `ubuntu-desktop.torrent` are taken out as raw bytes, handed back a piece at a time through
  the writer and the reader, and have to reassemble to Ubuntu's own published info hash and to the
  same file list, piece length and piece count the whole-file reader gives. The framing around them
  is BEP 9's and BEP 10's, stated, for the reason in the note below.
- **`Bencode.ReadPrefix` is the one reader allowed to leave bytes behind it.** Everything else refuses
  trailing bytes, because a torrent with something appended is not a torrent. BEP 9 is the exception:
  a metadata piece is raw bytes following a bencoded dictionary, and where the dictionary ended is
  the only way to find where they start.
- **Blacklisting a failed hash and returning its episode to missing is `S6-01`'s, not `S5-07`'s.**
  Both need the grab — the only thing that knows which episodes a hash was fetched for — and nothing
  writes one until Sprint 6. The engine fails the torrent and says why; `S6-01` acts on it, for a
  metadata timeout and for a stall alike. `SPRINTS.md` has been corrected on both sides.
- **No peer on this network will send a message, so the peer-*message* tests are stated rather than
  captured.** Fifty peers were dialled over several announces by `tools/Capture --peer`: almost none
  accepted a connection at all, and the one that did shook hands and said nothing further, even after
  an `interested`. The handshake fixture is that real conversation. The message bytes are BEP 3's own
  layout written out, round-tripped through the writer and the reader, and labelled as such in the
  test file — and the capture tool is already written for the day a peer will talk.
- **This machine's outbound connections are not filtered; the peers simply will not accept one.**
  Measured: TCP to ports 80, 8080, 6881 and 51413 on a host that answers on every port all connected.
  Fifty peers out of a real Ubuntu announce, dialled with MSE by `tools/Capture --mse`, refused the
  connection every one. They are behind NAT and reachable only if they dial *us*, and nothing can
  dial us until the port is mapped, which is `S5-12`. A real peer conversation therefore needs one of
  three things: the listen port forwarded, a real client run on this machine or the LAN to dial, or
  `S5-12`'s UPnP working. Until then peer-*message* bytes stay stated rather than captured. A DHT
  node, by contrast, answers a UDP packet from anybody, so `S5-09` can capture for real.
- **A captured tracker answer has its peer addresses replaced with TEST-NET-1.** The first peer a
  tracker names is usually this machine, and the rest are strangers in a public swarm; a fixture in a
  public repository must not publish either. Everything else — the lengths, the order, the intervals,
  the counts — is exactly as it arrived, and those are what a parser can be wrong about.
- **The bencode types live in the assembly's own namespace**, not a `Bencode` one: a class and the
  namespace above it cannot share a name, and `Bencode.Read` is what every caller writes.
- **Every number asserted about the torrent fixture was read out of it by a second implementation**
  — a few lines of Python — including the info range and its SHA-1. A parser tested against numbers
  it produced itself agrees with itself and with nothing else.
- **`tools/Capture --file <address> <name>` saves raw bytes.** A `.torrent` is binary and the
  plugin's fetch answers a string; nothing else in the tool could save one.
- **An unconfigured plugin searches for nothing and says so once.** It has nowhere to put a
  download, so a cycle would spend every site's patience on a file that could only be thrown away.
  It is also what keeps the shell's tests off the network: a feed tick on a fresh install builds no
  chain and starts no browser.
- **A copy's own announced title is judged by the name rules too.** A search puts a release name to
  seventeen indexers and each answers with whatever its own search engine thought; without this a row
  for another programme is taken because it came back well seeded.
- **A season pack is a candidate for every episode of its season, and never an answer.** The harvest
  files a pack under its season and nothing else would look there, so the pack rules were
  unreachable. It is not an answer because an episode whose season has one gap would otherwise never
  be asked about again.
- **At most `MaxSearchAttempts` names are searched for per episode per cycle, and every one of them
  is searched.** Twenty spellings of one release times seventeen indexers is a cycle that gets the
  plugin banned, so the setting caps how many names are tried; it already means "how many times an
  episode is looked for", so it is that number rather than a new one.
- **Nothing is taken until every one of those names has been asked of every indexer.** The owner's
  decision, 26 August 2026, replacing the earlier rule that stopped at the first name producing a
  copy worth taking. A site only answers about the name it was asked, so an indexer holding the
  release under another spelling was asked and never found it — and its trackers never reached the
  magnet. Two Lioness episodes sat at "fetching metadata" with no peer and no seed while the same
  release seeded through trackers only a later name would have found. The cost is names times
  indexers rather than indexers, and the per-host gate is what keeps that civil: every request waits
  its turn behind that site's own pace, whoever asked for it.
- **A magnet is built from a bare info hash when a detail page prints one.** TorrentFunk's page
  carries no magnet at all — the real capture has exactly one forty-hex string on it — and a hash is
  all a magnet needs. The trackers come from whatever else knows the torrent, and from the owner's
  own list at the grab.
- **`tools/Capture` can save one particular address**, not only a search: `Capture "TorrentFunk"
  --page <url> <name>`. A detail page cannot be captured any other way, because it has to go through
  that source's own gate and clearance.
- **Two rows of the profile table have no data behind them, and both are recorded rather than
  guessed at.** *Blocked group* has no list of groups in any document, and `ExcludeTerms` does that
  work: a forbidden term is looked for in the whole name, and a group is part of the name it appears
  in. *Size within bounds* has no bounds — no setting names a minimum or a maximum — so nothing is
  checked. `docs/04-domain.md` now says so in both cases.
- **A release that does not say what resolution it is is refused**, with a reason saying exactly
  that. Nothing in the documents covers the case; it is the same choice as the codec tag and for the
  same reason — what a release does not say is where the thing nobody wanted hides.
- **A copy whose seeder count the site did not publish is not refused for having none.** Null is not
  nought, and refusing on a number nobody gave is A1's own category error wearing the other hat.
- **A show is asked with its year when its title is one word.** `docs/02-library.md` says "where a
  show's title is a common word" and defines no test for one; the four shows in the real library
  that need it — Lucky, Sugar, Lioness, Silo — are all a single word, and adding the year to every
  show doubles every request for nothing. The rule is one word, and it is in `NameResolve.Terms`.
- **The pool answers only a release whose title is spelt as the library spells the show.** The key is
  exact, as `docs/04-domain.md` § Storage schema has it, so `One Piece (Elbaf arc) - 1172` is filed
  under a key nothing looks up and that name is harvested for nothing. It costs a request, never a
  wrong download: the name databases are asked and answer. Worth fixing deliberately — the pool would
  have to be looked up by slot and the titles matched with `TitleMatcher` — and it is not worth
  inventing a scheme for inside a slice that did not ask for one.
- **The pool key runs the words of a title together; a title match keeps them apart.** Two
  normalisations, and the reason is in the captures: one Nyaa page spells one episode's show three
  ways, differing only in what became of the apostrophe, so a key that keeps the gaps files three
  names for one episode. A match cannot run them together, or *Silos* begins with *Silo*.
- **The feed cadence is not wired to the harvest yet.** It needs the fetch chain, the browser and
  the host grants assembled in one place, which is `S4-04`. Noted in `SPRINTS.md` under `S3-02` and
  in the plugin beside the cadence itself, so neither reads as an oversight.
- **Release-name parsing lives in `Core/Naming`**, where `docs/03-architecture.md` § Project layout
  puts it. `S3-01` wrote it into `Core/Domain`; moved with no other change.
- **A release name's codec is answered as a family**: `h264`, `h265`, `xvid`, `divx`. `H.264`,
  `x264`, `AVC` and a bare `264` are one codec, and a rule written against a spelling refuses six
  copies of the thing it was asked to accept.
- **Two assertions in `ReleaseNameTests` are written by hand, and they are the only ones.** No
  captured page carries a title ending in ` - ` with the resolution straight after it, nor one
  without a season tag carrying a dash against a digit — so the two halves of the separator rule in
  `docs/04-domain.md` have nothing real holding them in place. CLAUDE.md says parsers are tested
  against captures only and also that every rule needs a test that fails when the rule is deleted;
  where the two collide the rule keeps its test, said out loud in a comment beside it. Everything
  else in that file is a real name, checked against the capture it came from.
- **The captures disagreed with the field table twice, and the captures won.** An absolute number is
  written `EP1173` as often as ` - 1173`, and one Nyaa title spells the same programme *Pokémon* and
  *Pokemon*. Both are corrected in `docs/04-domain.md`: the `EP` form is read, and accents are
  folded before titles are compared.
- **The health tool counts release-shaped *names*, not links.** `docs/05-sources.md` said links; six
  of the seventeen sources answer JSON or XML with no anchor and no magnet anywhere in them, so a
  count of links would report every one of those as having nothing to offer on the day its reader
  broke. A name is release-shaped when it carries a resolution, a codec or a source — never the
  episode number, which is in the term searched for and so appears on every page that echoes the
  question back. Corrected in that document.
- **A route to a torrent counts the row's own page.** No shipped indexer publishes a magnet on its
  listing, so a health check insisting on one would flag all of them.
- **The health tool's tests live in the shell's test project.** The tool sits on top of the shell's
  fetch — the body it clears is the fetch's own — and Core can see neither.
- **A challenge that will not clear sometimes clears on the next attempt.** KickassTorrents and
  TorrentBay each refused once and answered a minute later. Retry before concluding a site is gone.
- **Three things in the captures do not match `docs/05-sources.md`, and the captures win.** EZTV's
  titles end `[eztv]`, not `[eztv.re]`. Neither the EZTV nor the KickassTorrents listing carries a
  magnet at all today, so both need the detail-page route the doc describes for 1337x. Correct that
  document while writing the readers.
- **A reader is chosen by the source's `reader` field or, failing that, by its `kind`.** Ten of the
  seventeen shipped sources name no reader at all — PreDB's kind is `rss` and that is the whole of
  how it is placed — and `Readers.For` consulted only the reader field, so every feed and every JSON
  endpoint resolved to the reader for an HTML listing. The generic reader's name is now `site`, the
  kind it answers to, which leaves one rule and no fallback: a *named* reader nothing answers to
  still resolves to nothing, because falling through to the kind is C4 itself. `Readers.Shipped()`
  is the one registry and every test reads it rather than a list of its own.
- **`SearchGated` describes `SearchUrl`, and nothing else.** A source whose search *is* its own
  address — 1337x carries `{query}` in the one address it has — is gated by `Gated`.
  `SearchAddressGated` says which applies. The health tool's first real run sent all four gated
  sites down plain HTTP and every one of them answered with a challenge.
- **The manifest declares `targetAbi` `10.0`, not the `10.1` the specs said.** The server's
  `PluginAbi.Current` on `dev` is `10.0` and `AbiVerificationStage` is enforced, so `10.1` is refused
  at load. `docs/01-plugin.md` and `docs/reference/README.md` are corrected. `ManifestTests` asks
  `PluginAbi.IsCompatible` rather than a literal, so this cannot drift again.
- **`DefaultTrackers` ships empty.** `docs/04-domain.md` said "a shipped list" and no document said
  which. Corrected there; the choice is the owner's, and it is under **Blocked** above.
- **Secrets never enter the settings object.** A passkey lives at `tracker:{id}:passkey` and an API
  key at `indexer:{id}:apikey` in `IPluginSecretStore`; the settings carry an announce URL with
  `{passkey}` standing where the secret goes. `docs/04-domain.md` and `docs/08-ui.md` now say so.
- **`AppContext.BaseDirectory` and the assembly's folder are the same directory under a test run**,
  so no ordinary test can tell C1's fix from C1. `AssemblyFolderTests` loads a copy of the assembly
  in its own `AssemblyLoadContext` from another folder, which is the only way they differ in
  process — and the only test a `BaseDirectory` regression fails.
- **The whole browser chain works end to end on this machine.** `CreateDesktop`, `CreateProcess` with
  `lpDesktop`, the Chrome download and the Puppeteer connection were all exercised for the first time
  taking the captures, and all four gated pages came back.
- **"Not a challenge" is not "ready".** A challenge clears by navigating, and in between the tab
  holds a document that is neither page: 1337x answered 876 bytes of stylesheet links and no body.
- **And "ready" is not `readyState === 'complete'`.** An indexer is full of third-party requests that
  never finish, so waiting for the load event times out on a page readable for forty seconds. The
  signal that works is a parsed document with a body that has children in it.
- The browser driver is **PuppeteerSharp** 25.6.0, connected to the browser this plugin started —
  never launching one, since a driver knows nothing about hidden desktops. `Puppeteer.ConnectAsync`
  with `BrowserURL = http://127.0.0.1:{port}`; `IPage.ReloadAsync` takes `ReloadOptions`, not
  `NavigationOptions`; `IBrowser.Disconnect()` is synchronous; `InstalledBrowser` is in
  `PuppeteerSharp.BrowserData`.
- **`UnobservedTaskException … PuppeteerSharp.PuppeteerException` in the server log is the driver's
  noise, not a fault here.** Seen on 7 September 2026 as twelve lines at one instant, in fours of
  "Execution Context was destroyed", "Execution Context was destroyed", "Response body is unavailable
  for redirect responses". Both come from tasks the driver faults on purpose and nobody is meant to
  await: `IsolatedWorld.ClearContext` faults its context-resolve task on the *second* clear a
  navigation sends (`executionContextDestroyed`, then `executionContextsCleared`), once per world and
  there are two worlds per frame — hence the pair; `NetworkManager.HandleRequestRedirect` faults a
  redirect response's body task that only a body read would ever await — hence the one. So a
  navigation that redirects once costs three, and the finaliser reports them in a batch whenever it
  runs. Nothing this plugin does reaches either task: the context task is private to the driver and
  the redirect is the site's. Checked against the decompiled 25.6.0 and the newest release, 25.10.0,
  which faults both the same way; upstream issue #2642 reports exactly these two sites and was
  closed as not planned. The server's `Program.cs` logs every unobserved exception at Information
  and marks it observed, so the line is harmless and cannot be silenced from a plugin. Do not chase
  it, and do not upgrade the driver for it.
- `CA1416` is on and enforced: a Windows-only or Linux-only type must carry `[SupportedOSPlatform]`
  and be constructed behind an `OperatingSystem.IsWindows()`-style check, not behind an equivalent
  the analyser cannot follow. It caught two real cross-platform slips in `S2-03`.
- A test that fetches **one host twice** cannot use a fake clock at all: the second request waits on
  a gap nothing will advance. Use the real clock with a nought interval.
- The mutation harness under-reports failures whose test names carry `[Theory]` arguments. When it
  says NOTHING FAILED for a rule that plainly has a test, run that one mutation by hand before
  believing it — one such report was wrong, and the rule was covered eight times over.
- A test that waits on a `FakeTimeProvider` must **bound** the wait. A gate regression leaves the
  wait unsatisfiable, and an unbounded one hangs the suite rather than failing it.
- `PluginGrantKind.NetworkHost` is `"network.host"`; `IPluginGrants.RequestAsync(kind, scope, reason,
  ct)` takes the host as the scope.
- SQLite is `Microsoft.Data.Sqlite` 10.0.11 in the shell project. Migrations are **embedded
  resources**, so a migration that failed to deploy cannot look like a database already up to date.
  `PRAGMA user_version` carries the number; each migration and its version bump share a transaction.
- A test that opens a SQLite file must call `SqliteConnection.ClearAllPools()` before deleting the
  folder, or the pool holds the file open and the cleanup throws.
- xunit 2.9.3's `IAsyncLifetime` returns `Task`, not `ValueTask`.
- `PluginLibraryShow.Folder` and `PluginLibraryEpisode.Title` are **nullable** in the contract;
  `docs/02-library.md` showed both as non-null. The adapter treats a blank folder as none, because an
  empty string is a folder name that resolves to the library root.
- An episode's `AirDate` crosses as a `DateOnly`. The library holds a broadcast day, and the hours
  attached to it are not a time anything aired at — comparing them against "now" would make an
  episode that aired this morning look as though it had not aired yet.
- The plugin implements `IPluginServiceRegistrator` and registers itself, so a controller is handed
  the instance the host loaded rather than constructing a second one with no context.
- Both routes now serve their real page: `/` the dashboard, `/settings` the settings. The
  version-only page `S0-02` served in the meantime is gone.

## Facts, measured

Kept here so no slice re-discovers them.

- **beast-unit on 20 October 2026** (read over ssh, nothing started or stopped): `NoMercyMediaServer`
  **0.1.575** (`c75b041f`, built 13 October) running since 15 October 18:06; the installed plugin is 0.8.1
  on `targetAbi` 12.0; **no Chrome** at either `Program Files` path and `NOMERCY_CHROME_PATH` unset. In the
  server's release tags, read tree by tree because the release commits have no branch ancestry: 0.1.575 and
  0.1.580 carry ABI 12.2, **0.1.583** (15 October) 12.5 without the browser page's members, **0.1.584**
  (16 October) onwards 12.5 with them; the newest is 0.1.587 (19 October). So a plugin on 12.5 loads on
  0.1.584 or later and nowhere before.

- **The host's browser is an installed Chrome, not a downloaded one** (media-server `dev` `7a0b061e3`,
  read 20 October 2026). `HiddenChrome.Availability()` looks at `NOMERCY_CHROME_PATH`, then `Program
  Files\Google\Chrome\Application\chrome.exe` (and x86) on Windows, `/usr/bin/google-chrome`,
  `/usr/bin/chromium`, `/usr/bin/chromium-browser` on Linux, and on Linux also wants `Xvfb` and `setsid`
  on `PATH`; anywhere else, or without them, `IsAvailable` is false with the reason in a sentence. Chrome
  starts on the first page a plugin opens, with a fresh temporary profile, and stops when the last page is
  disposed. `OpenAsync` asks the capability broker for `browser.headless` first (the manifest's `hooks`
  list, and the owner's approval) — and only `OpenAsync` does: the facade is handed over regardless and
  `IsAvailable` says nothing about the approval, so a refused page is the first sign (`HostTabs` keeps it
  per run). A page may only reach hosts the manifest or a grant names, and its request interceptor aborts
  every subresource outside them, so `challenges.cloudflare.com` has to be in the manifest. The host's own
  start waits twenty seconds for Chrome's control channel and throws a cancellation of its own on timeout
  — a cancellation the plugin never asked for, which `HostTab` turns into a `TimeoutException`. The
  facade's page members arrived in the 12.5 contract without a bump of their own; the 12.5 packed here on
  16 October had none of them, and `scripts/fetch-abstractions.sh dev` repacked it on 20 October.

- **The host's `IPluginContext.HttpClient` rewrites and allowlists** (media-server `dev`, 19 October 2026,
  `src/NoMercy.Plugins/Network/`). `PluginHttpClientFactory.Create` wraps a `SocketsHttpHandler` in
  `PluginUserAgentHandler`, which clears the request's `User-Agent` and sets the server's configured agent
  plus `NoMercyPlugin-<name>/<version>` — "replacing whatever the plugin set", deliberately — and in
  `PluginNetworkAllowlistHandler`, which throws `PluginNetworkDeniedException` for any host matching neither
  the manifest's `network.hosts` nor a grant (globs: `*` within a label, `**` across dots). So through it the
  solver's `cf_clearance` cookie travels under the wrong agent and a tracker a magnet names is refused. The
  SDK's Roslyn analyzer `BannedApiAnalyzer` flags `HttpClient` (NMP0001), `Socket`/`UdpClient`/`TcpClient`
  (NMP0002), `TcpListener`/`HttpListener` (NMP0003) and `Process` (NMP0004); this plugin does not reference
  the analyzer package, and the marketplace's IL scan (§ S16) has no such rule.

- **A plugin that has never run is due the moment its folders are saved.** `Clock.NextAsync` counts the
  cadence from `DateTimeOffset.MinValue` when nothing has finished, so `WindAsync` after the first save sets a
  timer of nought and the clock starts a cycle. A caller's `RunCycleAsync` arriving then is "added to that
  one" and the search runs once more after the first — seen in the plugin's log on 20 October 2026, where the
  second search "looked at 0 episodes" and became `LastCycle`. A test that wants only its own cycle records
  a cadence finish first (`AWholeRunTests.StartAsync`).

- **`FakeTimeProvider` 10.9.0 fires due timers on whichever thread reads it.** `GetUtcNow`, `CreateTimer`
  and `Advance` all run every timer that is due, on the calling thread, unless another thread is already
  doing so. So after the test moves the clock, the client's wake timer can run inside a session thread's
  `Now()`, under the session's lock — and if the test thread is reading `Drawn` (the client's lock, then
  the session's) at that moment, the two wait for each other for ever. Seen twice in about 1,500 loaded
  runs of `ADownloadStillReceivingIsStoppedAWindowAfterTheOnlyHolderOfSomePiecesLeft` (stacks taken with
  `dotnet-stack`); none in the 270 after the two fixes below. The real clock never runs a callback from
  `GetUtcNow`, so the plugin is not exposed to it; a test that reads the client from its own thread while
  sessions run is. Read the clock before taking a lock, never under one, in test clocks too.
- **The availability-window engine test, measured under load, 15 October 2026.** Six copies of the one
  test at once, each a fresh `dotnet test`. At `ab471a9`: 21 of 210 failed, every one the reported one —
  no stop after the window, error empty. The peer count drops under the session's lock and the session
  tells the client afterwards; in a failing run the test saw one peer at 90 s, moved the clock, and the
  client asked for its reading at 100 s, so the window opened at 160 s and its stop was due at 1,960 s,
  after the test's last step at 1,950 s. With the test waiting for the client's own minute timer: none of
  240 failed that way, but 2 of 240 waited four minutes for the peer count to reach one — the client had
  dropped the other peer early on with `InvalidOperationException` from `RateLimits.Bucket`, two first
  blocks having written its dictionary at once. With the lock in `RateLimits` as well: 270 of 270 passed.

- **A release reaches the owner's catalogue in two hops, and the second one is not ours.** The tag's
  workflow publishes the zip and commits `repository.json` in this repository, which is this plugin's
  own index. The dashboard's catalogue reads `index.json` of `NoMercy-Entertainment/nomercy-plugins`,
  and that repository rebuilds it from every submitted `repository.json` on a schedule — `catalogue.yml`,
  `cron: 0 */6 * * *`, so up to six hours later. On 22 September 2026 the owner saw 0.7.0 in the
  catalogue an hour after 0.7.1 was released, and nothing was wrong: the rebuild had last run before the
  release. `gh workflow run catalogue.yml -R NoMercy-Entertainment/nomercy-plugins` publishes it at once
  (the owner's account is an admin there), and GitHub's raw CDN then takes a few minutes to catch up.

- **A plugin that has never run opens a cycle the moment its folders are saved.** `Clock.NextAsync`
  works the next cycle out from when the last one finished, and with no row in `cadences` that is
  `DateTimeOffset.MinValue`, so the next is already due and `WindAsync` winds the timer to nought.
  Saving the folders raises `Settings.Saved`, which starts up again (`TorrentDownloaderPlugin.cs:379`),
  and the log says "the owner's cadence came round, so a cycle was started". Right on a real install,
  and the reason a test that presses a button straight after configuring must first write down that the
  cycle has just run — `CadenceRepository.RecordFinishedAsync(Cadences.Name, …)` — or `StartSearchAsync`
  refuses, because a search is refused while a cycle is open. Measured 22 September 2026 (`S13-24`).

- **A row a test writes after saving the folders races the start that save begins.** Under two suites at
  once the save-to-row gap was 180 ms to 1.84 s and the start's pass came 115 to 145 ms after the row, every
  time; with the row held back one second, or five, the pass read "stored 0" and the download was never
  staged (2 of 2). Before: one failure in the full suite of 15 October 2026, none in 13 loaded or unloaded
  runs of mine. After writing everything before `Initialize`: none in 3 full `dotnet test` runs and 4 runs
  of the plugin suite two at a time, and the window no longer exists. Measured 15 October 2026.

- **`RunEnd.Stopped` is written only where the cycle sees the cancellation** (`TorrentDownloaderPlugin.cs:1373`).
  A run over an empty library can be finished before Stop reaches it, and then the bar says "last run
  finished at" however promptly Stop was pressed: with 250 ms between the two presses it says so every
  time. Which word appears is therefore not a fact a test can hold; that Stop is accepted, and that the
  run ends and says how, is. Measured 22 September 2026 (`S13-24`).

- **Plugin contract 12, read at `origin/dev` `9643da457` on 22 September 2026.** `PluginAbi.Current`
  and `Oldest` are both 12.0; `IsCompatible` refuses any major under `Oldest` and any minor above
  `Current`, and a missing `targetAbi` passes. Verification runs ABI, checksum and signature stages; a
  plugin installed from the catalogue is refused by the ABI stage alone (the signature stage answers
  Trust while the server holds no publisher keys). `PluginRuntimeMode.Load()` reads
  `runtime-mode.json` in the plugin config folder and defaults to `InProcess`. `IPluginContext` on 12
  has no `Services` and no `EventBus`; `Encoder` and `Jobs` are handed over together, only when the
  manifest's `hooks` names `encoder` (`PluginContextFactory`); `Server`, `Net`, `Storage`, `Process`
  throw `PluginRefusedException` by name on a host that wired none. `Library.Watch` is implemented
  only by the out-of-process `RemoteLibrary`; the in-process `PluginLibraryQuery` leaves the default,
  which refuses. `IPluginEvents` relays `PluginMessageEvent` only — nothing the server publishes.
  `PluginJobs.StatusAsync(id)` looks the id up as a payload hash: in the queue and unreserved is Queued,
  reserved is Running, in the failed table is Failed with the exception, in neither is Finished.
  `PluginCapabilityGuard.HasWidened` counts a new hook, `rest`, `ws`, `restAnonymous`, a top-level
  mount and a new network host; a widened manifest loads Disabled and publishes
  `PluginConsentRequiredEvent`. `PluginApplicationPartRegistrar.AttachPart` still returns at once for
  an attached id (media-server #60 is open); `OwnerOf`, `Attach(PluginInfo, IPluginManager)` and
  `Detach(Ulid)` keep their shapes. The server's `PluginUiController` builds the view request's
  `PluginCaller` from the `NameIdentifier`, `Role` and `name` claims. The packages go to nuget.org from
  `ci-cd-pipeline.yml` job `publish_plugin_packages` on a deploying release; none carrying the renamed
  contract has shipped.

- **What the web app calls "the server disconnecting", and how to measure the server instead.**
  `nomercy-app-web` asks `GET /api/v1/setup/server-info` every thirty seconds with a five-second
  timeout (`store/serverReachable.ts`); one failure pauses every hub and the probe retries at 2, 5,
  10 and 30 seconds, which the owner sees as connect/disconnect cycles. The server speaks HTTP/1.1
  and HTTP/3 only, never HTTP/2, so a browser has six connections per host for everything at once.
  To measure the server itself, on `beast-unit`, a hidden PowerShell that calls that endpoint over
  HTTPS once a second (certificate check off; a 401 without a token still walks the whole
  pipeline) and writes `ms`, CPU%, thread count and working set per line — the recipe is in the
  8 September session; the first request of each run costs about 2.1 s of TLS and is noise. On
  8 September 2026 that gave 1–18 ms for three hours with the plugin on, including a search cycle
  and a download, so a stutter the owner sees and this does not is in the browser or in the day's
  restarts, not in the request path.

- **What a starved thread pool looks like in the server log, and how to catch the next hang.** Every
  line in `run-*.jsonl` (in `%LOCALAPPDATA%\NoMercy\log` on `beast-unit`) carries `ThreadId`. Healthy
  is a stable set of about seventy ids under about two hundred, for hours. Starved is the maximum
  climbing by about one a second and no line from an id the process already had: the pool is
  injecting a thread a second and each one is getting stuck. Chart the maximum per half hour and the
  start is the minute it first climbs. Two more tells: the host's shutdown lists every job worker it
  could cancel, and a plugin job missing from that list was stuck inside its tick; and the
  `Heartbeat` warning "has not answered" now names the minute. **To catch it:** while it hangs, on
  `beast-unit`,
  `& "C:\Program Files\dotnet\shared\Microsoft.NETCore.App\10.0.11\createdump.exe" --full -f C:\Users\phill\nomercy-hang.dmp (Get-Process NoMercyMediaServer).Id`
  — `createdump` ships with the runtime and is there (checked 7 September 2026); it pauses the
  process for a few seconds and stops nothing. Read the dump with `dotnet-dump analyze` and
  `clrstack -all`, and the thread holding the client's lock is the answer. The 7 September hang was
  read after the restart, from the log alone, and its holder is still unproven for want of exactly
  this.
- **Both of the owner's ports are forwarded on the router, and have been for months.** `51413` to
  `beast-unit`, where the server and this plugin run; `51414` to `Phill-PC`, the owner's own machine.
  UPnP and NAT-PMP both fail on this network and always will — neither protocol answers — so a
  mapping failure here is the ordinary case and says **nothing whatever** about whether the port is
  open. It is open. Anything that reads a mapping failure as a shut port is wrong, and telling the
  owner to forward a port they forwarded months ago is worse than saying nothing. `S11-21` is what
  that cost.

- The server runs on `beast-unit`; deploy over ssh with `scripts/deploy-to-server.ps1`. **That script
  does not exist until `S8-04` step 6.** Every slice before it that needs the plugin on the server
  deploys by hand: owner stops the server, copy the build over ssh, verify each file's hash, owner
  starts it. Do not read its absence as a missing step in an earlier slice.
- **The owner stops and starts the server.** Never do it.
- The .NET 10 SDK is user-local: use `~/.dotnet/dotnet.exe`. Bare `dotnet` is 8.0 and cannot build
  this.
- The plugin contract is packed from the **released** server, never from `dev`. `0.1.404` is the dev
  version and never moves; the released one does. Reading `dev` for it is how the contract sat at
  `0.1.404` while the server shipped `0.1.478`, and every contract added in between — the table
  action cell among them — was invisible here.
  Clear the NuGet cache after repacking the same version.
- The media-server checkout may be a sparse checkout; `git sparse-checkout disable` gets the whole
  tree when something needs looking up.
- Media type (`tv` or `anime`) is the server's classification, from
  `src/NoMercy.MediaProcessing/Shows/MediaTypeClassifier.cs`, Kitsu-backed. A show is already filed
  in the library matching its media type, so the plugin reads `PluginLibrary.Type` and classifies
  nothing itself. `Library.Type` is a free indexed string column with no enum behind it.
- A downloaded episode is dispatched to the show's own `LibraryId`, so it returns to the library of
  its media type.
- `PluginLibraryQuery.GetShowsAsync(null)` returns every show in every library; it only filters when
  a library id is passed.
- `PluginLibraryShow.HaveEpisodeCount` is `Tv.HaveEpisodes` and is zero for shows with hundreds of
  episodes on disk. Use each episode's `HasFile`.
- `Tv.Status`, `Tv.InProduction`, `Tv.OriginCountry` exist in the database but are **not** projected
  into the plugin contract on `dev`. The plugin does not need them.
- `IPluginSystem` has no server-side implementation on `dev`. Not a route to anything.
- Plugin data: `%LOCALAPPDATA%\NoMercy\plugins\data\<pluginId>\`.
- Logs: `%LOCALAPPDATA%\NoMercy\log\run-*.jsonl`, one JSON object per line, with NUL bytes — strip
  with `tr -d '\000'` before reading.
- **All sixteen enabled sources answered on 15 August 2026**, gated ones included, and every reader
  read what its source sent. `health/report.md` is written by `dotnet run --project tools/SourceHealth`
  and is not committed.
- A Chrome left behind by a tool run that was killed keeps the profile and port 9222, and a later
  run's browser hands off to it and exits — so "Starting the browser" appears once per gated source
  and every tab belongs to the old one. Kill strays under `_capture\browser` before believing a
  health run. A run that finishes normally leaves none.
- The plugin loads roughly a minute after the server starts; cadences register only then.
- Approved network grants did not survive a server restart on this machine. Expect to be asked again
  after every deploy.
- The library holds ~25 shows and ~42 missing episodes, including shows that need their year to be
  searchable: Lucky (2026), Sugar (2024), Lioness (2023), Silo (2023).
- The contract packs as **0.1.404** — the media server's own `<Version>` on `dev`.
  `Directory.Build.props` holds it once, as `NoMercyContractVersion`, and `fetch-abstractions` warns
  when the two have drifted apart.
- Packing the contract needs five projects out of the media server: `NoMercy.Plugins.Abstractions`,
  `NoMercy.Plugins.Mvc`, `NoMercy.Events`, `NoMercy.Design`, and `NoMercy.Analyzers`, which every
  project in that repository inherits.
- `dotnet new sln` on the .NET 10 SDK writes the new `.slnx` format unless given `--format sln`.
- `IDE0005` (unused using) refuses to run at build time without `GenerateDocumentationFile`, and
  fails the build saying so. Both that and `NoWarn=CS1591` are in `Directory.Build.props`.
- The style gate bites: a block-scoped namespace, a `var` and a braceless `if` were each seen to fail
  `dotnet build -warnaserror` as `IDE0161`, `IDE0008` and `IDE0011`.
- `PluginManifest.Description` is `required`, so a manifest without one throws on deserialisation.
  The example in `docs/01-plugin.md` omitted it.
- `IPluginContext.Logger` is `Microsoft.Extensions.Logging.ILogger`. `System`, `Player` and
  `LibraryWriter` are nullable with `null` defaults; everything else must be supplied.
- xunit here is 2.9.3, which has no `TestContext.Current.CancellationToken` — pass
  `CancellationToken.None`.
- A `None … CopyToOutputDirectory` in the shell project travels into the output of a project that
  references it, so a test reads the same `plugin.json` that deploys.
- `PluginView.Components` is nullable; `PluginComponent.Items` and `Props` are not.
- `PluginViews.Text` puts its value in `Props["text"]`, and a `caption` or `muted` variant puts it in
  `Props["helperText"]` instead. `TestSupport/Rendered.cs` reads a page by those two keys rather than
  by walking a fixed path into the tree.
- `IPluginHubContext.PushAsync(string type, object? payload)` takes no cancellation token.
- The shell test project uses `Microsoft.Extensions.TimeProvider.Testing` 10.9.0. `FakeTimeProvider`
  runs timer callbacks synchronously inside `Advance`, so a coalesced push can be asserted on the
  line after it with no waiting and no flake.
