# The plan

Nine sprints, forty-seven slices. Every sprint ends with something that can be judged. Every slice
ends with a green suite and a local commit.

Slice ids are stable. `PROGRESS.md` points at one and nothing else decides what is next.
Every finished slice is committed and pushed; only a release waits for the owner.

**Read first**, always: `CLAUDE.md`, then the documents the slice names.

| Sprint | Ends with |
| --- | --- |
| 0 · Foundation and spine | the plugin loads, has a dashboard, and everything it will do is already visible |
| 1 · Library and the missing list | it knows what is missing, and the pages say so correctly |
| 2 · Sources and fetch | all seventeen sources answer, proven by the health tool |
| 3 · Names | it can name the release it wants for any missing episode |
| 4 · Find and decide | it can say which copy on which site it would take, for every episode |
| 5 · BitTorrent | the plugin's own client downloads a real torrent |
| 6 · Grab, staging, dispatch | a missing episode is downloaded and an encode is queued |
| 7 · Anime | anime works end to end, absolute numbering and all |
| 8 · Finish | the remaining pages and actions, health automation, hardening, 0.4.0 on the server |

---

# Sprint 0 — Foundation and spine

## S0-01 · Repository, build, gates

**Read first:** `docs/03-architecture.md` § Project layout.

**Files**
- `NoMercy.Plugin.TorrentDownloader.sln`
- `Directory.Build.props` — `net10.0`, `LangVersion 13`, `Nullable enable`,
  `TreatWarningsAsErrors true`, `EnforceCodeStyleInBuild true`
- `.editorconfig` — file-scoped namespaces, explicit types (`IDE0008` as error)
- `.gitattributes`
- `src/…Core/…csproj` — no package or project references
- `src/…Bittorrent/…csproj` — no references either
- `src/…TorrentDownloader/…csproj` — references Core, Bittorrent,
  `NoMercy.Plugins.Abstractions`, `NoMercy.Plugins.Mvc`
- `tests/…Core.Tests`, `tests/…Bittorrent.Tests`, `tests/…Tests`, `tests/…Integration`
- `scripts/fetch-abstractions.ps1` / `.sh`, `nuget.config`

**Steps**
1. Create the solution and seven projects; wire the references. `dotnet new sln` writes the new
   `.slnx` format unless told `--format sln`.
2. Write `Directory.Build.props` and `.editorconfig`; introduce one deliberate style violation, see
   the build fail, remove it. `IDE0005` needs `GenerateDocumentationFile`, and says so by failing the
   build; `CS1591` goes in `NoWarn` with it.
3. `fetch-abstractions`: sparse shallow clone of the media server on branch **`dev`**, pack the
   contract into `_nupkgs/`, clear its NuGet cache entry.
4. One real assertion per test project, so the runner is proven.
5. Document the `dotnet test` filter that excludes `*.Integration` in the README.

**Done when:** `dotnet build -c Release -warnaserror` and `dotnet test` are clean, and neither `Core`
nor `Bittorrent` references any NoMercy assembly.

## S0-02 · The plugin loads

**Read first:** `docs/01-plugin.md`.

**Files**
- `src/…/PluginIdentity.cs` — id `1SBQT26FHF98EBRPYVRGD92CZF`, version `0.4.0`
- `src/…/plugin.json` — per `docs/01-plugin.md` § Manifest, `network.hosts` empty for now.
  `description` is **required** by `PluginManifest`, and `targetAbi` is `10.0`, not `10.1`
- `src/…/JobNames.cs` — the four names and their default crons, as constants
- `src/…/TorrentDownloaderPlugin.cs` — `IPlugin`, `IScheduledTaskPlugin`, `IUiPlugin`; four jobs with
  the defaults from `docs/04-domain.md` § Settings
- `src/…/Views/Pages.cs`, `tests/…Tests/ManifestTests.cs`, `tests/…Tests/TorrentDownloaderPluginTests.cs`,
  `TestSupport/FakePluginContext.cs`, `TestSupport/CapturingLogger.cs`

**Steps**
1. Test: the manifest deserialises with `PluginManifest`, and its version equals
   `PluginIdentity.Version`.
2. Test: the manifest's id is exactly `1SBQT26FHF98EBRPYVRGD92CZF`.
3. Test: `NavEntries` and the manifest's UI mounts agree, entry for entry.
4. Implement. `Initialize` stores the context and does no I/O.
5. Test: `ExecuteAsync` throws `ArgumentOutOfRangeException` on an unknown job name.
6. Test: four ticks produce one "awake" line, naming the version.
7. `Dispose` cancels the lifetime token and is safe twice.

## S0-03 · The activity journal

**Read first:** `docs/03-architecture.md` § Observability.

**Files:** `Core/Activity/ActivityStage.cs` (`Harvest`, `Names`, `Find`, `Decide`, `Grab`,
`Download`, `Dispatch`), `ActivityEvent.cs` (which also holds `ActivityOutcome`:
`Started`, `Finished`, `Failed`), `IActivityJournal.cs`, `ActivityJournal.cs`, `ActivitySnapshot.cs`

**Steps**
1. Test: 1000 events from `Parallel.For` produce a snapshot with no torn state.
2. Test: a subject that starts and finishes is not in the in-flight list.
3. Test: history is bounded — 600 events leave 500, and the 500 kept are the newest.
4. Test: a snapshot already handed out does not change when the journal does.
5. Test: a failure clears the in-flight entry too, and carries its reason.
6. Test: every stage of the chain is in `ActivityStage`, in the chain's order.
7. Implement.

## S0-04 · Pushing the snapshot, and the dashboard

**Read first:** `docs/08-ui.md`.

**Files:** `src/…/Hosting/LiveSnapshot.cs`, `src/…/Views/DashboardView.cs`,
`Core/Activity/CycleStatus.cs` — the cadence timing the journal cannot answer,
`tests/…Tests/Views/DashboardViewTests.cs`, `tests/…Tests/Hosting/LiveSnapshotTests.cs`,
`TestSupport/FakeHub.cs`, `TestSupport/Rendered.cs`

**Steps**
1. Test: an idle snapshot renders a status bar saying when the last cycle ran and when the next is
   due — not a spinner, not an empty state.
2. Test: never having run says so, and is never drawn as nought.
3. Test: two in-flight episodes render two rows in **Now** with their stage and what each waits on.
4. Test: ten journal changes in 100 ms produce one push.
5. Test: after the burst it goes quiet again — the interval is a floor, not a heartbeat.
6. Test: a push that throws does not propagate, and does not stop the next one.
7. Implement, and serve the dashboard at `/`: a page nobody can reach is not a page.

**Done when:** the dashboard is a pure function of the snapshot, with no store access of its own.

## S0-05 · Settings

**Read first:** `docs/08-ui.md` § Settings, `docs/04-domain.md` § Settings.

**Files:** `Core/Domain/Profile.cs`, `Cadences.cs`, `ClientLimits.cs`, `Cron.cs` — five-field
validation, written here because `Core` references nothing,
`src/…/Configuration/Settings.cs`, `SettingsStore.cs`, `src/…/Views/SettingsView.cs`,
`src/…/Controllers/SettingsController.cs`, `TestSupport/FakeConfiguration.cs`,
`TestSupport/FakeSecretStore.cs`

**Steps**
1. Test: every setting in `docs/04-domain.md` § Settings round-trips with its documented default.
2. Test: an invalid cron is refused with the reason and the stored value is unchanged.
3. Test: an unwritable folder is refused with the reason.
4. Test: incomplete and intake on different volumes saves, with a warning on the page.
5. Test: a stored passkey and a stored API key render as *set*, never as their value — asserted the
   whole way through, from a real secret in the store to every prop of the rendered page.
6. Test: checking a folder leaves nothing in it. Finding out whether one can be written means
   writing to it, and only video files may live in a library folder.
7. Implement, including Run, Stop and the dry-run switch, which at this point do nothing and say so.

**Note:** `SettingsStore` probes a folder by writing to it, because existence is not permission. The
case that probe catches — a read-only share, a full disk — has **no automated test**: there is no
in-process way to make a folder that can be created and cannot be written. The test that exists
covers the folder that cannot be created at all.

---

# Sprint 1 — Library and the missing list

## S1-01 · Reading the library

**Read first:** `docs/02-library.md`.

**Files:** `Core/Domain/Show.cs`, `Episode.cs`, `EpisodeKey.cs`, `LibraryKind.cs`,
`Core/Ports/ILibrary.cs`, `src/…/Hosting/HostLibrary.cs`,
`tests/…Tests/TestSupport/FakeLibraryQuery.cs` — a fake `IPluginLibraryQuery`, which is what the
adapter's tests need; it returns every show in every library for a null id, exactly as the real one
does, so the film test is an outcome rather than an inspection.

`tests/…Core.Tests/TestSupport/FakeLibrary.cs` — a fake `ILibrary` — is deferred to `S1-02`, which is
the first slice with a Core test that needs one. A test double with nothing using it only rots.

**Steps**
1. Test (**C6**): libraries are enumerated and only media types `tv` and `anime` are read; a
   `movie` library's shows never appear.
2. Test: `GetShowsAsync` is called **per library id**, never with null.
3. Test: a show whose `Folder` is null is skipped.
4. Test (**C7**): presence is derived from each episode's `HasFile`; a show with
   `HaveEpisodeCount = 0` and episodes on disk is not treated as empty.
5. Test: the show's media type travels with it, taken from its library, so anime is known without
   guessing and the show's `LibraryId` is kept for the dispatch.
6. Test: `Year` comes through.
7. Test: an unknown library type is out of scope, and the type is matched without case — the column
   is a plain indexed string with no enum behind it.
8. Test: the air date crosses as a date, and its absence stays an absence.
9. Implement the adapter; it maps and nothing else.

**Note:** neither episode count is on the domain `Show` at all, and a test asserts that. The surest
way for a number that lies never to be read is for it not to be there to read.

## S1-02 · The missing list

**Read first:** `docs/02-library.md`, `docs/04-domain.md` § Episode states and § Storage schema,
`docs/10-known-failures.md` § B1, B2, B5.

**Files:** `src/…/Storage/Database.cs`, `Migrations/001-initial.sql`, `EpisodeRepository.cs`,
`Core/Pipeline/MissingRefresh.cs`, `Core/Domain/EpisodeState.cs`, `TrackedEpisode.cs`,
`tests/…Core.Tests/TestSupport/FakeLibrary.cs` — deferred here from `S1-01`, which had nothing to
use it

**Steps**
1. Test: an episode with a null or future air date is `NotAired` and never searched.
2. Test: an aired episode with no file is `Missing`, however old — an episode from two years ago
   counts the same as last night's.
3. Test (**B5**): a show that has ended is included, not skipped.
4. Test (**B1**): an `Unavailable` episode returns to `Missing` on a refresh.
5. Test (**B2**): a failed grab does not increment attempts.
6. Test: attempts and last-searched survive a refresh for rows that still exist; a row for an episode
   the library no longer has is deleted.
7. Test: the migration runner is idempotent, and the whole documented schema is what it creates.
8. Test: an episode the library already has a file for is not tracked at all — presence is the
   absence of a row.
9. Implement against a real temp-file SQLite database.

**Note on B2.** What this slice can prove is that nothing but a recorded search moves `attempts`:
a refresh does not, and giving up does not. The failed *grab* itself is `S6-01`, and the test that a
failed grab leaves the count alone belongs there, against a grab that can fail.

**Note on how `Unavailable` ends.** The refresh writes the derived state every time, so an
unavailable episode is missing again on the next maintenance pass and gets another turn. `attempts`
survives, so the count keeps climbing across passes; whatever `S4-04` does with it must therefore
count an attempt *after* trying, or an episode over the limit would be marked unavailable again
without ever being searched and the refresh would achieve nothing.

## S1-03 · Anime numbering

**Read first:** `docs/02-library.md` § Anime numbering.

**Files:** `Core/Domain/AbsoluteNumbering.cs`, and `Core/Pipeline/MissingRefresh.cs` fills in
`TrackedEpisode.Absolute`.

**Steps**
1. Test: absolute of S02E13 after a 24-episode season one is 37.
2. Test: season 0 never counts, and is never numbered either.
3. Test: a season with a gap still numbers from the episodes that exist.
4. Test: an episode whose earlier siblings are absent still gets its own number — the number is
   `episode + Σ earlier seasons`, **never** its position in the list. The two agree only while the
   list is complete, and part company exactly when episodes are missing, which is the case this
   plugin exists for.
5. Test: the map is built from the episode list already fetched — no extra library call.
6. Test: a show in a `tv` library has no absolute number.
7. Test: an episode already on disk still counts towards the offset, or the show renumbers itself
   every time something downloads.
8. Implement.

## S1-04 · Shows and Queue pages

**Read first:** `docs/08-ui.md`, `docs/10-known-failures.md` § G3.

**Files:** `Core/Domain/ShowSummary.cs`, `Core/Pipeline/QueueOrder.cs`, `ShowSummaries.cs`,
`src/…/Views/ShowsView.cs`, `QueueView.cs`, and `Views/Pages.cs` gains the route table

**Steps**
1. Test: the Shows page's missing count equals the rows for that show, from a seeded store.
2. Test: the media type is rendered per show.
3. Test: the Queue page separates *looking* from *waiting to air* and never counts an unaired episode
   as missing.
4. Test: the order is the order they will be asked in — the page uses the search cadence's own rule,
   not a second one.
5. Test: an episode never searched says so rather than showing a date or a nought.
6. Test: an anime episode is named by both its numbers.
7. Implement.

**Notes.** Shows and Queue are **not** navigation mounts — `docs/08-ui.md` § Navigation fixes those
at two, and a test asserts it. They are declared in `IUiPlugin.Routes` instead, which is what lets
the server list them, give each the shell it wants, and refuse a link to a page that does not exist.

There are **three** lists on Queue, not two: *given up for now* is its own, or an unavailable episode
appears in no count on any page and nobody can see it has stopped moving — B1's failure wearing a
different hat.

**Last arrival** on the Shows page waits for `S6-04`. It comes from `history`, nothing writes that
table yet, and a column reading "not recorded" on every row is noise rather than information.

**Sprint 1 done when** the Shows page matches a hand-counted library —
`tests/…Tests/HandCountedLibraryTests.cs` runs the whole chain against a library counted by hand in
its own comments. Confirming it against the **real** library on `beast-unit` needs a deploy, and a
deploy needs the owner to stop the server.

---

# Sprint 2 — Sources and fetch

## S2-01 · The catalogue and the host gate

**Read first:** `docs/05-sources.md`, `docs/10-known-failures.md` § C1, C2, B3.

**Files:** `src/…/sources.json`, `Core/Sources/SourceDefinition.cs`, `SourceCatalogue.cs`,
`SourceRole.cs`, `HostGate.cs`, `src/…/Configuration/CatalogueLoader.cs`,
`src/…/Hosting/HostGrants.cs`, `tests/…Tests/TestSupport/FakeGrants.cs`,
`tests/…Tests/Configuration/AssemblyFolderTests.cs`

**Steps**
1. Test (**C1**): the catalogue is read from the assembly's own folder and yields more than ten
   sources; a missing file logs and falls back.
2. Test: every host in `sources.json` is declared in `plugin.json`, and nothing extra is — both
   directions.
3. Test (**C2**): every owner-configured source's hosts are requested at runtime, search addresses
   included; shipped hosts are not requested because they are in the manifest.
4. Test: an owner source with the same name as a shipped one replaces it; a name in
   `DisabledDefaultSources` drops it.
5. Test: `HostGate` never lets two requests to one host be closer than its interval; ten requests to
   ten hosts run concurrently.
6. Test (**B3**): a 429 widens that host's interval and success narrows it; a permission refusal does
   neither. Success halves rather than resets, and the widening has a ceiling.
7. Test: a catalogue that will not parse is the same failure as a missing one, and gets the same
   answer — nothing, at error level.
8. Implement.

**Notes.** `SourceDefinition` carries **two** gating flags. Gating is a property of an address:
PreDB answers its feed over plain HTTP and puts its search behind a challenge, and one flag for both
would either send every feed read through the browser or walk the search into a challenge each cycle.

The manifest declares the hosts of **disabled** sources too. A manifest cannot change at runtime, so
a source the owner switches on next month must not need a release to become reachable.

**C1 needs a load-context test.** In-process, `AppContext.BaseDirectory` *is* the assembly's folder,
so every ordinary test passes either way and none of them can tell the fix from the fault. They
differ exactly where it matters — an assembly loaded from somewhere other than the process that
loaded it, which is what a plugin is — so `AssemblyFolderTests` copies the assembly elsewhere and
loads it there. It is the only test that fails when the folder is read from the process.

Both `HostGate` tests that wait on a fake clock are **bounded**. The failure they guard is not a
wrong answer but no answer: one gate shared between hosts leaves nine requests waiting on a clock
nothing will advance, and an unbounded wait hangs the suite instead of failing it.

## S2-02 · Fetching

**Read first:** `docs/05-sources.md` § Fetching, `docs/10-known-failures.md` § G1.

**Files:** `Core/Sources/IFetch.cs`, `FetchFailure.cs`, `IChallengeSolver.cs` — the solver ports and
`Clearance`, from `docs/07-solver.md` § The port, so the fetch can name what it needs;
`src/…/Hosting/ChallengeAwareFetch.cs`, `CloudflareChallenge.cs`, `ClearanceStore.cs`,
`tests/…Tests/TestSupport/FakeHttp.cs`, `FakeSolver.cs`

**Steps**
1. Test (**G1**): a refusal names the address and blanks anything matching
   `api_?key|apikey|passkey|token|secret|rss_?key` — the name stays, only the value goes.
2. Test: a value that merely looks secret is left alone. A passkey is forty hex characters and so is
   an info hash; blanking by shape makes every address useless for working out what went wrong.
3. Test: a gated host never makes an HTTP attempt, and one with no browser says *that* is what is
   missing rather than blaming the site.
4. Test: a challenge is solved once; a second after a fresh solve gives up with a clear sentence.
5. Test: clearance is spent on refusal, not trusted until expiry, and is sent under the user agent it
   was issued to.
6. Test: a host with no grant is never asked and earns no backoff.
7. Implement. `LastBody` is exposed for the health tool and cleared by the caller.

**Notes.** `IInPagePost` from `docs/07-solver.md` § The port is **not** here: nothing needs it until
TorrentBay's signed POST in `S2-06`, and a port with no caller cannot be judged.

`CloudflareChallenge` reads the **response** — the `cf-mitigated` header first, because that header
exists so a client need not read the page. Body markers are consulted only after the status has
narrowed it down, and they are deliberately the least a challenge can be identified by: there is no
capture of a challenge page in `tests/fixtures/` yet, so pinning more would be guessing at markup.
Take one when `tools/Capture` exists and tighten them against it.

Tests that fetch one host **twice** cannot use a fake clock: the second request waits on a gap that
nothing will advance, and the suite hangs instead of failing. They use the real clock with a nought
interval; what the gate does with intervals is `HostGateTests`' business.

## S2-03 · The hidden stage, and Chrome

**Read first:** `docs/07-solver.md` § No window and § The browser, `docs/10-known-failures.md` § D3, C5.

**Files:** `src/…/Solver/IHiddenStage.cs`, `WindowsDesktopStage.cs`, `XvfbStage.cs`,
`HiddenStages.cs`, `BrowserInstall.cs`, `Browser.cs` — the lifecycle the steps below describe, which
is neither the install nor a stage, `tests/…Tests/TestSupport/RecordingStages.cs`

**Steps**
1. Test (**C5**): across two starts the downloader is called once, and the second start is a
   different `Browser` because a server restart is what the fault happened across.
2. Test: an install whose browser has since gone is not an install. A half-deleted folder is a real
   state, and answering "installed" for it fails later and further away.
3. Test (**D3**): `CanHideABrowser` is false on macOS, and a stage that cannot hide reports the reason
   and starts nothing.
4. Test: the stage is created **before** the browser process starts, asserted on a recording stage.
5. Test: a second `StartAsync` reuses the running browser, and one that has died is started again.
6. Test: two `StartAsync` calls arriving together still produce one browser.
7. Implement. Headless is not used.

**Notes.** `HiddenStages.HidingFor(isWindows, isLinux)` is separate from asking the operating system
which it is, so the **macOS** answer can be asserted on a machine that is not a Mac. A rule about a
platform nobody runs the tests on is otherwise a rule nobody ever checks — and this one is the
difference between skipping gated sources and opening a window on somebody's screen.

**The ordering in step 4 is structural, not conditional.** Only an `IHiddenStage` can launch a
browser, so "browser before stage" cannot be written; no single-line mutation breaks it. The test
documents the rule and would catch a redesign that separated the two.

Windows launches through `CreateProcess` because the desktop is chosen through
`STARTUPINFO.lpDesktop`, which `Process.Start` cannot reach. Neither real stage can be tested here —
both are proven only on the server.

## S2-04 · The solver

**Read first:** `docs/07-solver.md`, `docs/10-known-failures.md` § D1, D2.

**Files:** `Core/Sources/IChallengeSolver.cs` — which already holds `IPageSource`, `Clearance` and
now `IInPagePost`, one file rather than four because they are one contract and are read together;
`src/…/Solver/BrowserSolver.cs`, `IBrowserTab.cs`, `PuppeteerTabs.cs`,
`tests/…Tests/TestSupport/FakeTabs.cs`

**Steps**
1. Test (**D1**): a JSON body fetched through the solver is raw JSON; the fixture is Chrome's viewer
   markup, so a DOM-scraping reader fails this test.
2. Test (**D2**): a navigation during the poll throws `Execution Context was destroyed`; the poll
   catches it and continues.
3. Test: one reload, then a sentence naming the host.
4. Test: two requests to one host share one tab; two hosts get two.
5. Test: clearance is kept per host with its user agent, and spent on refusal.
6. Test: `PostAsync` returns null when no solver can, and the caller says "this site needs a browser".
7. Test: an HTML page comes back from the **document** — that is where the site's own scripts have
   finished putting it, and re-fetching would get the markup from before any of them ran.
8. Implement.

**Notes.** The driver is **PuppeteerSharp**, which is what `docs/01-plugin.md` § Deploying already
meant by "the browser driver's assemblies". It *connects* to the browser on the port `S2-03` started
it on and never launches one: a driver knows nothing about hidden desktops, so letting it start
Chrome would put a window on the owner's screen.

Every judgement is in `BrowserSolver` and is tested against a fake tab — how long to wait, when a
navigation is the page working rather than failing, one reload then a sentence, and whether the
document is the answer or a picture of it. `PuppeteerTab` only does as it is told, because nothing
below that seam can be tested without a browser.

Whether the body is being viewed is decided by `document.contentType`, not by the address: a site can
serve JSON from a path that looks like anything.

## S2-05 · Readers, part one

Generic, 1337x, EZTV, KickassTorrents, LimeTorrents.

**Files:** `Core/Sources/Query.cs`, `Readers/SourceRow.cs` — which also holds `Html`,
`Readers/ISourceReader.cs` — and the `Readers` registry, `Readers/GenericReader.cs`,
`Readers/SiteReaders.cs`, `tools/Capture/`

**Steps**
1. Capture a real page per site into `tests/fixtures/` with `tools/Capture`.
2. One test per reader: non-zero row count, first row's title and detail address asserted.
3. Test (**E4**): a search for a full release name, against the page the site really answers.
4. Test: EZTV's own tag is stripped from every title.
5. Test (**C4**): a reader name nothing answers to resolves to **nothing**, never to the generic
   reader. The whole-catalogue version belongs to `S2-06`, where the last four readers land —
   asserting it here would only assert that they have not been written yet.

**Notes.** Readers are regular expressions and `Core` keeps its no-dependency rule. `static readonly
Regex` throughout: `[GeneratedRegex]` was measured returning zero matches on TorrentBay where the
identical inline expression returned fifty, and zero rows is what a site with nothing looks like.

**E4 no longer reproduces.** 0.3.4 measured Kickass answering a full release name with that release's
own page; on 14 August 2026 the same search answers a one-row listing, and
`kickasstorrents-full-name.html` is that page. The reader keeps the no-rows-take-a-magnet fallback
because a site that did this once may do it again, but **no capture demonstrates it and no test
covers it**. `docs/05-sources.md` says so.

Neither the EZTV nor the Kickass listing carries a magnet today, so both take 1337x's route: the row
carries its own page and the magnet is on it. Following it is `S2-06`'s work.

The 1337x size is read from its own cell rather than from the row. No capture distinguishes the two —
the first size-shaped string in that row *is* the size — so that scoping is defensive and unproven.

## S2-06 · Readers, part two

TorrentBay, TorrentGalaxy, Torrentz2, TorrentDownloads, TorrentFunk.

**Files:** `Core/Sources/Readers/SiteReaders2.cs`

**Steps**
1. Fixtures for all five.
2. Test (**D4**): TorrentBay's reader finds rows on the real capture — `static readonly Regex`.
3. Test (**E6**): several bare hashes yield none, exactly one yields it.
4. Test (**E1, E2**): TorrentFunk — bare attributes parse, and the title keeps its group.
5. Test: Torrentz2's foreign-site prefix is cut, anchored on ` - `.
6. Test: TorrentDownloads skips the advert row by matching the numeric id.
7. Test (**C4**): every reader name in `sources.json` resolves to a non-generic reader, read from the
   file that ships rather than from a list written in the test.

**TorrentBay's signed POST is not here.** The magnet is fetched by the site's own script from an
endpoint the page never names: each row carries only a `data-id`, and the page a `csrf-token`. Two of
the four values are therefore visible and the endpoint is not — it is in an external script that has
to be read. The reader produces the row and exposes the id; getting a magnet from it is the grab's
work in `S6-01`, and step 3 of this slice moves there with it.

**E6's rule lives in `Html.OnlyHash`, not in the TorrentGalaxy reader.** The reader takes no hash at
all, so a mutation there changes nothing — the test that bites is the one on `OnlyHash` itself.

**TorrentFunk answers thirteen real rows** behind a block of advertising that names the search term
and links to a third host. Its own rows use bare attributes on the cells, which is what E1 is about;
the hrefs are quoted, so the tolerance is proven by the cell regex rather than by the anchor.

## S2-07 · JSON and XML sources, owner sources, and the health tool

**Files:** `Core/Sources/Readers/DataReaders.cs`, `tools/SourceHealth/`

**Steps**
1. Fixtures and readers for apibay, eztv-api, srrdb, nyaa, predb, scnsrc.
2. Test: srrDB honestly answering zero is not a failure.
3. Test: an owner-configured torznab source is built, asked, and its API key never appears in a log
   line or an error message.
4. Build `tools/SourceHealth` per `docs/05-sources.md` § The health tool.
5. Test (**G2**): the captured body is cleared between sources; a rate-limited source is retried once
   and reported distinctly.
6. Test: a page with more than two release-shaped names and zero rows read is reported as a broken
   reader.

**Notes.** **Torznab is the one reader with no capture behind it.** This plugin has no Torznab server
to ask and one cannot be conjured, so its test uses the published shape written out in the test —
the only place in the repository that does. Everything about it that *can* be measured is: the
address is built, the key is really sent, and it appears in no failure, message or log line.

**srrDB writes every dash in a release name as `&#45;`**, so a name matches nothing at all until
numeric entities are decoded — and a scene name is mostly dashes. `Html.Decode` does it now.

**apibay says "nothing found" as a row saying so**, not as an empty array. Taking it would put a
release called *No results returned* into the name pool and search every indexer for it.

**Nyaa answers nothing for anything that is not anime**, which is an answer. Both captures are kept:
one asked for an anime, one for a live-action show.

**Sprint 2 done when** `dotnet run --project tools/SourceHealth` reports every enabled source
answering — sixteen of the seventeen shipped, YTS being switched off in the catalogue and so never
asked. Done on 15 August 2026: sixteen of sixteen, nothing flagged.

---

# Sprint 3 — Names

## S3-01 · Parsing release names

**Read first:** `docs/04-domain.md` § Release names, `docs/10-known-failures.md` § H3.

**Steps**
1. Fixture: the captured pages themselves, read through their own readers — no derived file of
   names, which is a second copy that drifts from the first. The anime cases the field table names
   were not on any capture, so five more were taken: `nyaa-absolute`, `nyaa-version`,
   `nyaa-subsplease`, `nyaa-diacritic` and `torrentdownloads-greek`.
2. A test per row of the field table, including `264`/`265` without a prefix, `H.265` with its dot, a
   show called *Greek*, a diacritic, `v2`, `137` versus `1080`, a season pack, an anime batch.
3. `TitleMatcher.Matches` — begins with, not contains. *Lucky* versus *A Bloody Lucky Day*.
4. Implement.

## S3-02 · Harvest

**Read first:** `docs/03-architecture.md` § Stages, `docs/10-known-failures.md` § A2.

**Steps**
1. Test (**A2**): a feed with no search address is read whole and never asked a query.
2. Test: all feed sources are read concurrently — a fake clock proves wall time is the slowest, not
   the sum.
3. Test: the pool is keyed by normalised show+slot and deduped by title.
4. Test: one failing feed does not take the harvest down.
5. Test: every harvest step publishes to the journal.
6. Implement, writing the pool to `name_pool` so a restart mid-cycle does not re-harvest.

**Notes.** The feed cadence is **not** wired to the harvest here. Running it needs the fetch chain,
the browser and the host grants assembled in one place, which is `S4-04`; half a chain would report
failures the owner cannot act on.

## S3-03 · Resolving a name for an episode

**Steps**
1. Test: an episode answered by the pool costs **zero** requests.
2. Test: a miss asks the name databases once per (show, season) — two episodes of one season cost one
   query, asserted on a recording fetch.
3. Test: a show needing its year is asked under both forms and the answers are pooled.
4. Test: a show from an `anime` library is asked under both the seasonal and the absolute form.
5. Test: forty-two episodes across six seasons cost six queries.
6. Implement.

**Notes.** `docs/02-library.md` says a show is asked with its year "where a show's title is a common
word" and defines no test for one. The rule here is **one word**: the four shows in the real library
that need it are all single words, and adding the year to every show doubles every request.

The pool key is exact, so a release whose title carries more than the show's — `One Piece (Elbaf
arc)` — is filed under a key nothing looks up. It costs a request and never a wrong download, and
fixing it means looking the pool up by slot and matching titles with `TitleMatcher`. Recorded under
**Decisions** rather than done here.

---

# Sprint 4 — Find and decide

## S4-01 · The profile

**Read first:** `docs/04-domain.md` § The profile, `docs/10-known-failures.md` § A1, H1.

**Steps**
1. Test (**A1**): a release carrying no torrent is **not** judged on seeders.
2. Test: a copy below the minimum is refused, with the site and the count in the history line.
3. Test: every other rule, one test each, each proven to fail when the rule is deleted.
4. Test: `x265` is refused when the profile says h264; an untagged release is refused when the codec
   tag is required.
5. Implement `ReleaseFilter` and `ReleaseDecider`.

## S4-02 · Find

**Read first:** `docs/05-sources.md` § Merging.

**Steps**
1. Test: all indexers are asked concurrently for one name.
2. Test: the same hash from five sources becomes one release with the union of trackers and the
   highest seeder count.
3. Test (**C3**): a row with no magnet is followed to its own page, once, only for the chosen release.
4. Test (**B4**): between two acceptable copies the higher-priority indexer wins.
5. Test: one failing indexer does not take the search down.
6. Implement.

## S4-03 · Deciding

**Steps**
1. Test: a season pack is taken only when the season's gaps reach `SeasonPackThreshold` and the
   profile allows it, and it answers for every gap it covers.
2. Test: a blacklisted title or hash is never chosen.
3. Test: an episode settled by a pack earlier in the same cycle is not asked about again.
4. Test: a refused release is recorded with its reason, so the Skipped page can show it.
5. Implement.

## S4-04 · The pipeline end to end

There is no torrent client yet — Sprint 5 builds it — so this runs against `FakeTorrentEngine`.

**Steps**
1. Test: over a seeded library and fake sources, one decision per episode is reported with the
   release, the site, the seeder count, and the reason for any refusal.
2. Test: every stage appears in the journal, so the dashboard's **Now** fills.
3. Test: forty-two episodes across six seasons cost the request count S3-03 asserts, end to end.
4. Test: with `DryRun` on, nothing is handed to the engine and the dashboard shows what it would take.
5. Implement.

**Sprint 4 done when** the dashboard, on a real library, shows what it would take for every missing
episode.

---

# Sprint 5 — BitTorrent

The protocol, written here, in `src/…Bittorrent/`, tested against captured wire bytes.
`docs/06-torrent-client.md` is the spec; read it once at the start.

## S5-01 · Bencode

1. Test: decode integers, byte strings, lists and dictionaries from a real `.torrent`'s bytes.
2. Test: a name that is not valid UTF-8 survives as bytes.
3. Test: encoding a decoded dictionary reproduces the input byte for byte.
4. Test: the reader reports the byte range of the `info` dictionary.
5. Test: malformed input is refused with the offset, never an exception from deep inside.
6. Implement over `ReadOnlySpan<byte>`.

**Notes.** The fixture is `tests/fixtures/ubuntu-desktop.torrent` — Ubuntu's own published torrent,
real and freely distributable, with 484 KB of piece hashes in it. `tools/Capture` grew a `--file`
form to save it: a `.torrent` is binary, and the plugin's fetch answers a string. Every number
asserted about it was read out of the file by a second implementation, so no test here is this
parser agreeing with itself.

## S5-02 · Torrent metadata and magnets

1. Test: the info hash of a real `.torrent` matches the known hash, computed over the raw `info`
   bytes.
2. Test: single-file and multi-file torrents both yield the right file list and total size.
3. Test: a magnet parses hex and base32 `xt`, `dn`, and every `tr`.
4. Test: `info.private` is read.
5. Test: piece boundaries across a multi-file torrent map to the right file and offset.
6. Implement.

## S5-03 · The engine shell and its port

1. Test: the engine starts on `Initialize` and stops on `Dispose`, once each across four cadence
   ticks.
2. Test: `Dispose` twice is safe.
3. Test: `ListenPort` is bound for TCP and UDP; a port in use is reported with the number.
4. Test: `TorrentState` distinguishes `FetchingMetadata`, `Stalled` and `Paused` from `Downloading`.
5. Implement `ITorrentEngine` and `FakeTorrentEngine`.

## S5-04 · Trackers

1. Test: an HTTP announce sends every required parameter and parses compact peers from a captured
   response.
2. Test: a UDP announce does connect then announce; the connection id is reused within a minute and
   renewed after.
3. Test: UDP retry backoff is `15 * 2^n`, up to eight tries.
4. Test: all trackers announce in parallel; one failing does not stop the others.
5. Test: `started`, `completed` and `stopped` are sent at the right moments.
6. Implement.

## S5-05 · Peer wire

1. Test: the handshake bytes are exact, and the extension and DHT bits are set.
2. Test: a peer with the wrong info hash is dropped.
3. Test: every message type round-trips against captured bytes.
4. Test: a block nobody requested drops the peer.
5. Test: messages split across TCP reads are reassembled.
6. Implement.

## S5-06 · Pieces, verification and disk

1. Test: rarest-first picks the piece the fewest peers have.
2. Test: the first four pieces are picked at random.
3. Test: endgame requests the outstanding blocks from every unchoked peer and cancels the losers.
4. Test: a piece failing SHA-1 is discarded and its contributors penalised; two failures ban a peer.
5. Test: a piece straddling a file boundary is written to both files at the right offsets.
6. Test: files are created sparse at full size.
7. Implement.

## S5-07 · Metadata from peers

1. Test: the extension handshake advertises `ut_metadata` and reads the peer's message id.
2. Test: metadata pieces are requested, assembled and verified against the info hash.
3. Test: a peer whose metadata does not hash correctly is dropped.
4. Test: metadata not arriving within `MetadataTimeoutMinutes` fails the torrent with the reason, once
   and not once a tick, and a paused torrent is not failed by the clock.
5. Implement.

**Blacklisting the hash and returning the episode to missing is not this slice's.** Both need the
grab — the only thing that knows which episodes a hash was fetched for — and that arrives in `S6-01`,
which has the step. This slice fails the torrent and says why; `S6-01` acts on it, for a metadata
timeout and for a stall (`S5-12`) alike.

## S5-08 · Encryption

1. Test: the MSE handshake — DH key agreement, the `req1`/`req2`/`req3` hashes, and the RC4 keystream
   discard of 1024 bytes. **A captured exchange was not possible**: no peer in a real swarm will
   accept a connection from this machine (see `PROGRESS.md` § Decisions, which has the measurements).
   The cipher is put to RFC 6229's published vectors instead, the prime to a primality test, and the
   exchange to this client's own other end — so the two constants that would make a client talk only
   to itself are checked against something outside this repository.
2. Test: both crypto methods are offered and plaintext is accepted when the peer chooses it.
3. Test: an outgoing connection tries encrypted first and falls back to plaintext.
4. Implement.

## S5-09 · DHT

1. Test: the routing table is Kademlia — buckets split, and the closest nodes come back in order.
2. Test: `ping`, `find_node`, `get_peers` and `announce_peer` encode and decode against captured
   packets.
3. Test: a `get_peers` walk converges on the closest nodes and collects peers.
4. Test: the table is persisted and reloaded, so a restart does not re-bootstrap from nothing.
5. Test: a private torrent never touches the DHT.
6. Implement.

## S5-10 · Peer exchange and local discovery

1. Test: `ut_pex` added and dropped peers are read and offered, at most once a minute per peer.
2. Test: LSD announces on the multicast group and reads another announce.
3. Test: a private torrent does neither.
4. Implement.

## S5-11 · Rate limits, choking and seeding

1. Test: a token bucket at 1 MB/s passes 1 MB in a second and no more, on a fake clock.
2. Test: global and per-torrent limits both apply, and the lower wins.
3. Test: changing a limit takes effect without a restart.
4. Test: choking unchokes the four best downloaders every ten seconds and one at random every thirty.
5. Test: seeding stops at `SeedRatio` or `SeedHours`, whichever comes first.
6. Test: a private torrent is never stopped early by that rule.
7. Test: a passkey never appears in any rendered string, log line or journal entry.
8. Implement.

## S5-12 · Resume, recovery, stalls, pause and ports

1. Test: resume is written on a clean stop and on the interval; a reload verifies nothing already
   verified.
2. Test: a file whose size or timestamp changed is re-verified.
3. Test: pause keeps the pieces and resume continues from them.
4. Test: a hash in the store but not the engine is re-added from its magnet.
5. Test: a hash in the engine but not the store is stopped, files kept, logged.

   **Steps 4, 5 and 6 decide and do not act.** `Recovery.Plan` sorts every torrent into add, stop,
   stage or carry, and is tested against all four; carrying the plan out needs the store of grabs,
   which `S6-01` writes. `S6-01` has the step.
6. Test (**F4**): a torrent that finished while the server was down is staged on the first transfers
   tick.
7. Test: no progress and no peers for `StallMinutes` is stalled; progress without peers is not, and
   peers without progress for a minute is not.
8. Test: UPnP is tried, NAT-PMP is the fallback, and a failure is reported on the Settings page while
   the client carries on.
9. Implement.

## S5-13 · The client, joined up

**Read first:** `docs/06-torrent-client.md` § Lifecycle and § Around the transfer.

Sprints 5's slices each built a part — trackers, peers, pieces, disk, metadata, encryption, DHT, peer
exchange, rate limits, resume — and **nothing drives them**. `BittorrentEngine.AddAsync` records a
torrent and answers its hash; no socket is opened for it, so no magnet has ever downloaded a byte.
That is a fault in the plan rather than in the code: no slice was ever written for the loop that
joins the parts, and Sprint 5 cannot be accepted without it.

1. Test: adding a magnet announces to its trackers and dials the peers they name.
2. Test: a peer that completes the handshake is asked for metadata, and the torrent moves from
   `FetchingMetadata` to `Downloading` when it arrives.
3. Test: blocks are requested from unchoked peers, verified pieces reach the disk, and the bitfield
   and the resume file follow.
4. Test: `StatusAsync` reports real progress, rates, peers and seeds while it runs.
5. Test: the whole of it against a peer on this machine — a second instance of this client seeding a
   fixture torrent, since no peer in a public swarm will accept a connection from here.
6. Implement.

**Sprint 5 done when** a real magnet downloads to completion, survives a restart mid-flight, and the
dashboard shows it the whole way. `S5-13` is what makes that possible; the twelve slices before it
are its parts.

`S5-13` transfers a whole torrent between two instances of this client over a real socket, which is
that criterion proved as far as it can be proved here. What is left of it needs the owner: a **real**
magnet needs a peer in a public swarm to accept a connection from this machine, and none will —
nothing on this network maps a port, so nobody can dial in. Deploying to `beast-unit`, where the
port may be reachable, is what settles the rest.

## S5-14 · The engine drives the session

**Read first:** `docs/06-torrent-client.md` § Lifecycle, and `TorrentSession` itself.

`S5-13` proved `TorrentSession` downloads a whole torrent from another instance of this client over a
real socket. What it did not do is join that session to `BittorrentEngine`, which is the class behind
`ITorrentEngine` and the only one the plugin ever calls. `AddAsync` parses the magnet, records the
hash and the trackers, and stops: nothing announces, nothing dials, no metadata is fetched, no disk
is opened and no byte is ever written. `StatusAsync` reports the bookkeeping, `FilesAsync` answers
with nothing at all, and `PauseAsync` and `ResumeAsync` move a field.

So the client cannot download, and every part built on top of it — the grab, the transfers cadence,
the Downloads page, the pause and cancel actions — is correct against a client that never finishes
anything. **This is the slice that makes the plugin work**, and no slice was ever written for it,
which is why `S5-13` reads as done.

1. **Done.** Test: adding a magnet announces to every tracker it carries and dials the peers they
   name, once each however many trackers name the same one, and a tracker that will not answer costs
   that tracker alone. `TorrentRun` in the Bittorrent assembly, with `IPeerDialler` as the seam the
   sockets sit behind.
2. **Done.** Test: a peer that completes the handshake is asked for the metadata under the id that
   peer chose, the whole is checked against the info hash before any of it is believed, and the
   torrent comes out with its file list and the magnet's trackers. A peer that offers no id to ask
   under is asked for nothing at all.
3. **Done.** Test: the disk is opened under the download folder as soon as anything knows what the
   torrent is, and a restart starts from what the resume file says was verified. Verifying a piece
   before it reaches the disk is `S5-06`'s and is proved there.
4. **Done.** The run reports rates measured between the last two readings, never averaged over the
   transfer, and a reading taken too soon after the last keeps the one before it rather than dividing
   by nought. `BittorrentEngine` answers `StatusAsync` and `FilesAsync` from a `TorrentRun` that is
   really announcing, and a magnet taken on is announced to its trackers.
5. **Done.** `PauseAsync` stops the peers and keeps the verified pieces and the disk; `ResumeAsync`
   picks up from them, and a paused run announces to nobody. The rule lives with the run, so the
   engine no longer carries two methods that existed only for a test to reach.
6. **Done.** A real `ITrackerTransport` and a real `IPeerDialler` over sockets, both judged over the
   loopback: a datagram goes out and the answer comes back, a tracker that takes it and says nothing
   times out naming itself, one that is not there says so at once rather than waiting out the
   patience, and a peer that is not there is a peer that will not talk rather than an exception.
   The dial is encrypted first and in the clear when the peer will not have it.
7. **Done.** An accept loop on the listening socket. Plaintext and encrypted arrive on the same port
   and are told apart from the first byte, a peer asking for a torrent this client is not holding is
   dropped, and each arrival is welcomed on its own so a peer that dials and then says nothing does
   not hold the door. Proved over the loopback, dialled by this client's own dialler.
8. **Done.** The whole of it through `ITorrentEngine`: one engine seeds a fixture torrent from
   finished files and a resume that says so, another is given the same torrent, an empty folder and a
   tracker that names the first, and it announces, dials, handshakes, asks and writes on its own. The
   bytes on disk are the bytes that were seeded. `AddAsync` takes a `.torrent` as well as a magnet
   now, which `docs/08-ui.md` requires for `AddTorrent` and which is what lets one instance seed to
   another.
9. **Done.** `BittorrentEngine` holds one `TorrentRun` per torrent rather than a record, announces
   for each at the interval its trackers asked for, and the plugin gives it the real sockets. What
   remains of this slice is the accept loop and the acceptance run.

---

# Sprint 6 — Grab, staging, dispatch

## S6-01 · The grab

1. Test: a grab records the release, hash, source and every episode it covers.
2. Test: a grab the engine refuses is recorded as failed in the engine's own words and does not burn a
   search attempt (**B2**).
3. Test: the merged trackers and `DefaultTrackers` both travel with the request.
4. Test: free space is checked first, and a refusal names how much was needed and how much there is.
5. Test: a torrent the engine has failed — a metadata timeout (`S5-07`), a stall (`S5-12`) — blacklists
   its hash with the engine's own reason and returns every episode that grab covered to missing.
6. Implement.

## S6-02 · Completion and staging

1. Test: only video files are moved.
2. Test: the largest video in a multi-file torrent is the episode.
3. Test: a season pack yields one staged file per episode it covers.
4. Test: staging into an unwritable folder fails loudly and leaves the download alone.
5. Test: staging across volumes works.
6. Implement.

## S6-03 · Encode dispatch

**Read first:** `docs/09-host-contract.md` § Dispatching an encode — every line.

1. Test, with a fake service provider: the four type names are asked for, inside a scope, and
   `GetLibraryByIdAsync` is used rather than the Lite variant.
2. Test: when the file list matches nothing, **nothing is dispatched** and a warning names the file.
3. Test: `Id` is the server's match id as a string; `InputFile` is a full path; `SourceDriverId` is
   unset.
4. Test: the library is the show's own `LibraryId`, so an anime episode is dispatched to the anime
   library and a television episode to the tv library.
5. Test: the first `FolderLibraries` entry is used, with no preference.
6. Test: nothing throws — a missing type logs and returns false.
7. Implement, and record `dispatched` in history.

## S6-04 · Downloads page and history

1. Test (**G4**): a grab with no transfer yet renders a row saying so.
2. Test: progress, rate, peers, seeds, ratio and destination render from a seeded store.
3. Test: history shows grabbed, skipped with the reason, failed with the reason, dispatched with the
   library.
4. Implement.

**Sprint 6 done when** one real missing episode is downloaded on the server and an encode job appears
in the queue.

---

# Sprint 7 — Anime

## S7-01 · Anime naming

**Most of this was done in `S3-01` and the plan never noticed.** That slice parsed every name on
every captured page, and when the field table's anime cases turned out to be on none of the old
captures it took five more — absolute numbering, `v2`, a batch, a diacritic and a show called
*Greek*. So the grammar, the fixtures and their tests already existed by Sprint 3. What was left is
below.

1. **Done in `S3-01`.** Five Nyaa captures with real fansub names.
2. **Done in `S3-01`.** `v2` superseding `v1`, `[Group]` from the leading bracket, a title with a
   dash in it (*Mairimashita! Iruma-kun*), `EP1173` with no separator, and absolute numbering.
3. **Done here.** `01 ~ 12` was tested; the other word a batch is written with, `Complete`, was
   implemented and had no test at all. It has one now, over the two rows that really carry it.
4. Nothing to implement: the parser already read all of it.

**One rule has no capture to test it against**, and it is written down rather than faked: the pack
word only counts when nothing says which single episode it is, or a programme called *The Complete
History of Anything* would be a pack of a season it never mentions. No captured row anywhere carries
a single episode **and** a pack word — every one that has both has a range, which is a pack for its
own reason. Deleting the guard breaks no test. The next capture run should look for such a row.

## S7-02 · Dual-form search

1. **Done in `S3-03`.** The pool is asked under the seasonal key and the absolute key, and the name
   databases are asked under the bare title as well — an absolute-numbered release carries no season
   tag at all, so `Show S01` finds none of them.
2. **Done here.** A source may name the libraries it is worth asking about; one that names none is
   asked about all of them, so the field switches nothing off by omission. Nyaa names `anime`, and a
   television search does not ask it. "Ranked first" is the priority column: it is 50, above every
   general indexer, and `docs/05-sources.md` now says why.
3. **Done in `S4-01`.** `ReleaseFilter` matches an absolute-numbered release against the episode's
   own absolute, a batch range included.
4. Nothing else to implement.

## S7-03 · Anime end to end

1. **Done.** A seeded anime library, through the derivation and the whole chain, to a decision for
   the one missing episode — against the captured Nyaa page. It is the join `S1-03` and `S3-03` never
   had: one builds the absolute number from the library's own episode list and the other asks the
   pool under it, and nothing said whether the number the library produces is the number a release is
   really posted under. An absolute out by one fails the test, which is what it is for: a fansub row
   carries no season tag at all, so a wrong number finds nothing while every page still reads as
   though the plugin were working.
2. **Done in `S1-04`.** The Shows page has a Type column and a test that reads *anime* off it.
3. **Waiting on the owner.** A real dry run over the real anime library needs 0.4.0 on `beast-unit`,
   and a deploy needs the server stopped. It is in `PROGRESS.md` § Blocked with the other acceptance
   runs.

---

# Sprint 8 — Finish

## S8-01 · The remaining pages

Downloads, History, Skipped, Sources per `docs/08-ui.md`, each with a test that renders from a seeded
store and asserts the numbers (**G3**, **G4**). Downloads and History are done in `S6-04`; Skipped and
Sources are what is left.

Also: **the Settings page says when the port could not be mapped, and what to do about it.** UPnP is
tried, then NAT-PMP, and when both fail the page tells the owner in plain words that TCP and UDP
`ListenPort` need forwarding to this machine by hand — with every refusal the router gave. The
owner asked for exactly this on 18 August 2026, and it is what makes an unreachable client something
they can fix rather than something they have to notice. `PortMapping` already collects the reasons;
nothing renders them yet.

## S8-02 · The remaining actions

**Read first:** `docs/08-ui.md` § Actions and § Detail pages.

The steps below were written as though the actions were all that was left, and they are not. Every
one of them is a control on a page the route table does not serve, reaching a torrent client the
plugin never constructs, against a grab store nothing has ever written a row into. Sprint 6 built
its parts and no slice ever wired them, so this slice is three things in order, each green and
pushed on its own.

**Part one — the pages are reachable.**

1. Test: the route table serves Downloads, History, Skipped and Sources, and every one of them
   renders from a seeded store.
2. Test: `source_reports` is written by a real ask and read by the Sources page, so the page states
   what each site last did rather than what it was configured to do.
3. Implement.

**Part two — the transfers cadence.**

4. Test: a grab records a row, and the transfers tick moves it along.
5. Test (**F4**): a torrent that finished while the server was down is staged on the first tick, and
   an encode is dispatched for it.
6. Test: a torrent the client has failed blacklists its hash and returns its episodes to missing.
7. Implement, and make the engine something the plugin owns and starts once.

**Part three — the actions.**

8. **Done.** `RunNow` starts a cycle on the plugin's own lifetime and answers at once — proved with a
   request token cancelled before the request was made (**F1**) — and two at once are one.
   `StopRun` cancels the running cycle and says so when there is none.
9. **Done.** `SearchNow` looks for one episode immediately, on the plugin's own lifetime, and refuses
   an episode this plugin is not tracking rather than claiming to search for one it has never heard
   of. The narrowing happens before the cycle, so a pack still settles what it settles.
10. **Done.** `PauseDownload` and `ResumeDownload` reach the engine and move the grab's state, and a
    hash this client is not holding is refused by name rather than answered "ok".
11. **Done.** `CancelDownload` stops it, deletes its files, forgets the grab and returns every
    episode it answered for to missing — and does **not** blacklist it: the owner said no to this
    download, not to this release for ever.
12. **Done.** `AddTorrent` takes a magnet or a `.torrent`, writes it down like any other grab so the
    transfers cadence stages it, and refuses anything else with the reason and the source named.
13. **Done.** `AllowRelease` records an `allowed` history entry naming what it had been refused for,
    and clears the episode's last-search time so the next cycle looks again. Allowing something
    nothing ever refused is refused itself.
14. **Done.** Every action is a control as well as an endpoint, and a test says so: the Queue's rows
    search, the Skipped page's rows allow, Downloads carries a pause-or-resume button and a
    confirmed Cancel per download and a form to add one by hand. Where each sits, and why, is now in
    `docs/08-ui.md`, which had said only that a control must exist.

## S8-03 · Health automation

1. **Done.** `health/baseline.json` records what each source answered with, and a source answering
   with fewer rows than last time is flagged though it answered. Only what really answered is written
   down: a broken reader's nought would set the bar at nought and the rule would never fire again.
2. **Done.** It exits non-zero when anything is flagged.
3. **Done.** The README says to hand the report and the page over together, why the page has a shelf
   life of about a day, and how to read a source flagged once against one flagged every run.

## S8-04 · Hardening

**Step 0, and it did not exist when this slice was written: the first cadence tick after a restart
deadlocked.** Found by writing step 5 and fixed; it is under **Decisions** in `PROGRESS.md`. The
regression test is `TheFirstCadenceTickAfterARestartFinishes`, and it races the tick against a clock
rather than awaiting it.

1. **Done** in `S8-02` (**F1, F2**): a run started with an already-cancelled token still runs and the
   endpoint answers at once.
2. **Done** (**F3**): `OneAtATime` is the guard, with tests for one at a time, for opening again
   afterwards, and for exactly one of many arriving together getting in.
3. **Done.** Stop cancels the cycle and leaves the transfers alone.
4. **Done.** A restart mid-cycle does not grab again what it has grabbed, and does not re-harvest
   what is already in the pool.
5. **Done.** A cycle stopped on purpose is not reported as a fault, and one that cannot even prepare
   says so rather than vanishing — it is started from a button and nobody awaits it, so an exception
   there went nowhere at all.
6. **Done.** `scripts/deploy-to-server.ps1` refuses while the server is running, still sends base64
   over ssh, verifies every file's hash, and now ships `sources.json` — which it never had. The file
   list is checked against the projects the solution really builds.

## S8-05 · Ship it: a README, one version, and a deploy that works

Called "Release 0.4.0" until 25 August 2026, which was wrong twice over. It released nothing — step 4
is still waiting — and 0.4.0 is not a number this plugin had earned. What it really did is above.

The `v0.4.0` tag step 5 left behind is on `ecc0241` of 21 August. **S10-08 deletes it**: it is 74
commits behind, it predates every fix of the week that followed, and it stands in the way of the real
0.4.0, which is **S10-09**.

1. **Done.** The README says what it does, how to build, how to deploy — including that the script
   now refuses while the server is running, and that it ships `sources.json` — and how to read the
   health report, which `S8-03` wrote.
2. **Done.** Three things carry the version: the manifest, `PluginIdentity`, and the compiled file.
   The third was the compiler's default of 1.0.0 for the whole of 0.4.0's development. It is set once
   in `Directory.Build.props` now, and a test holds all three together.
3. **Done.** The first install on 21 August 2026 went
   over with every hash matching and the plugin still could not load: a class library does not copy
   its packages into its output, so twelve assemblies were named and three were there. Three faults
   in all, none of which could show on a server that already had the plugin — the remote path built
   here out of an unexpanded `$LOCALAPPDATA`, the plugin folder never created, and the dependencies
   never built. All three are fixed and the script no longer keeps a list of filenames, and it has
   deployed cleanly on every stop since.
4. **Done, on 25 August 2026.** Sugar S02E04 was found, downloaded, staged, dispatched with its own
   episode id and encoded into the library at 22:33, with the log and the dashboard as evidence. That
   is **S9-04**, which is where it is written down.
5. **Done.** The owner asked on 20 August 2026 and `v0.4.0` is tagged and pushed. It names a commit
   that had not then run on a server; if the owner would rather it named the one that passes step 4,
   it moves.

# Sprint 9 · Finishing it

**The one thing that decides this sprint:** an episode the library is missing goes all the way to
being an episode the library has, without the owner doing anything but installing the plugin.

Everything up to staging is proved on the owner's own server. The step it exists for — asking the
encoder, and knowing what became of that — has never once succeeded there. Until it does, nothing
else is worth releasing.

## S9-01 · Build against the contract that ships — **done**

**Read first:** `Directory.Build.props`, `docs/09-host-contract.md`.

The plugin builds against `0.1.404`. That is the **dev** version and it never moves; the released
server is on **0.1.478**. So every contract added since — `PluginTableCellType.Actions` and
`PluginTableAction` among them — is invisible here.

1. Correct the fact in `PROGRESS.md`: the contract is packed from the **released** server, not from
   `dev`. It has said `dev` since S0 and that is why this was missed.
2. Move `NoMercyContractVersion` to the released version, clear the NuGet cache, build.
3. Refresh `docs/reference/plugin-abi-*.txt` from the package that is really referenced, so the next
   reader sees what exists rather than what existed in July.
4. Anything the compiler now objects to is a contract that moved. Fix it here, and write what moved
   into `docs/09-host-contract.md`.

**Done when** the build is clean against the released contract and the ABI dump matches it.

## S9-02 · The buttons live in the table — **done**

**Read first:** `src/.../Views/DownloadsView.cs`, the new `PluginTableAction` in the contract.

The Downloads page draws every row twice — once as a table, once as a strip of Pause and Cancel
buttons underneath — because a row could carry one action and no more. The contract now has an
`Actions` cell, and the web client renders it.

1. One column after **Destination**, of cell type `Actions`, carrying Pause or Resume and a
   destructive Cancel.
2. Delete `Ui.List("downloads-controls", …)` and everything that fed it.
3. The page test asserts one listing and both buttons in the row.

**Done when** the page has a single table and the two buttons sit in it.

## S9-03 · Every show in a library is in scope — **done, and reverted the same day**

**Do not do this slice.** It was carried out on 24 August 2026 and undone the same afternoon. It is
kept, rather than deleted, because a reader who worked out the same idea from first principles would
otherwise do it again — and it costs the owner their disk.

**What it said.** A show is skipped unless at least one of its episodes already has a file:

```csharp
if (!episodes.Any(episode => episode.HasFile)) continue;
```

and the owner's rule is simpler: a show in a television or anime library is in scope, whatever it has
on disk. A newly added show has nothing on disk, which is exactly when the plugin is most use, and it
was the one case that did nothing at all.

**What happened.** Within the hour the plugin was on **479 grabs**, and **456 of them were Family
Guy** — a show the owner has never watched. The reasoning was sound and the premise was false: a
library row is not a show the owner added. The server keeps rows for shows nobody asked for, in the
same table, against the same library id, with a folder and a full episode list. Nothing in such a row
tells it apart from a show they added. Having a file is the only thing that does.

`MaxSearchAttempts` does not save this. It bounds how long each episode is looked for; it does not
stop 456 of them being looked for at all.

**What replaces it, and when.** media-server **#36** stops identification importing shows on a guess,
so a library row means the owner asked for it; **#34** makes a newly added show visible. When both
land, library membership becomes the discriminator and this slice is right — the newly added show it
was written for is in scope on the day it is added. Neither is this repository's to close, and until
they do, the has-a-file rule stands.

**S10-01** is what makes that day one line: the rule is written once, in
`Core/Pipeline/Ownership.cs`, and both the refresh and the transfers tick ask it. Changing it in one
of the two places is how this went wrong.

**Done when** #36 and #34 have landed and `Ownership.Theirs` asks about membership. Until then this
slice is a warning, not work.

## S9-04 · Prove the encode end to end — **done**

Proved on the owner's server on 25 August 2026: Sugar S02E04 downloaded, staged, dispatched with its
own episode id and encoded into the library at 22:33 — the first episode this plugin has delivered
end to end.

**Read first:** `src/.../Hosting/Transfers.cs`, `src/.../Hosting/EncodeDispatch.cs`.

Everything here is written and none of it has ever run to the end on a real server. This slice is
not code first: it is evidence first, and code for whatever the evidence shows.

1. Deploy, let the cadence run on its own, and read three things: the grab reaching `dispatched`,
   the encoder taking the job, and the episode appearing in the library.
2. Whatever refuses it, the reason is already in the log by name — the folder, the file, the library,
   or the match. Fix that, with a test that fails first.
3. When the library has the episode, the staged copy and the download are deleted and the grab is
   `done`. Watch that happen once rather than trusting it.

**Done when** one episode has gone from missing to in the library with nothing done by hand, and the
folders it passed through are empty afterwards.

## S9-05 · What was left behind — **done**

Three episodes were staged before any of this bookkeeping existed. Their grabs said `done`, so
nothing would ever come back to them.

The plan was to ask the owner to import them by hand or delete them. That is not what this plugin is
for: **every tick reads the intake folder itself**, and anything no open grab is waiting on is
matched to the grab that put it there — by the release both carry — and asked for again. It then
joins the ordinary path: dispatched, then the library, then deleted.

A file no grab can be found for is left where it is and said once. It may be the owner's own, and
this plugin does not delete what it did not make.

**Done when** they are gone from the intake folder without anyone touching them. That is the deploy.

## S9-06 · Release 0.4.0 — **superseded by S10-09**

Not a slice any more, and not to be done. It is the same release as **S10-09**, written before the
audit and before it was known what 0.4.0 waits on.

What it asked for is in S10-09 and is more than it knew: 0.4.0 is not a date but the version where
this plugin stops reaching into the server by name, and it waits on five media-server issues, none of
them this repository's to close. What ships before then is **0.3.9**, which is **S10-08**.

# Sprint 10 — What the audit found

`docs/plan/AUDIT-0.3.9.md` is the report. Every slice here names the findings it closes.

**Nothing in this sprint changes what the plugin does.** Each one removes work, moves a rule to one
place, or puts a seam where the next change already lands. A slice that cannot be done without
changing behaviour is a slice that was wrong, and the plan gets fixed rather than the behaviour.

The gate for all of them is the same and it is stricter than usual: `dotnet test` must be green
**without a single test changing its expectation**. A test that has to be edited to accept the new
code is the proof that the behaviour moved. The only edits allowed are to a test's own construction
— a fake given one more constructor argument — never to what it asserts.

## S10-01 · One rule for whose show it is

Closes **A1**.

`MissingRefresh` decides which shows are searched for; `Transfers.NotOursAsync` decides which grabs
are cancelled for belonging to a show the owner does not have. They are one policy written twice,
and on 24 August 2026 changing one of them put the plugin on 479 grabs in an afternoon.

It is also the rule that changes when media-server #36 lands and library membership becomes the
discriminator. One place to change, not two.

1. A test that fails when the two disagree: give the fake library a show with no episode on disk,
   and assert that the refresh does not track it **and** that a grab for it is cancelled — one test,
   both sides.
2. `Core/Pipeline/Ownership.cs`: `public static bool Theirs(IReadOnlyList<Episode> episodes)`, with
   the comment that names the 479 grabs and says what replaces it when #36 lands.
3. `MissingRefresh` and `NotOursAsync` both call it. Neither holds the expression.

**Done when** deleting the body of `Ownership.Theirs` fails tests on both sides.
Read first: `docs/02-library.md`.

## S10-02 · One question, one answer, per tick

Closes **B1**, **B2**, **B3**.

The transfers cadence runs every minute. It asks the library for its shows once per staged file and
once per dispatch, asks for a show's episodes from two places with two caches, and reads the open
grabs twice.

None of it is wrong. All of it is the same question asked again inside one tick.

1. A test that counts: the fake library records how many times each method was called, and one tick
   over four staged episodes asks for the shows **once**.
2. `TickAsync` fetches the shows once and passes them to `StageAsync` and `DispatchAsync`.
3. One episode lookup per tick, shared by `NotOursAsync` and `FinishAsync`.
4. Staging returns what it wrote, so `LeftBehindAsync` does not re-read the open grabs to find out.

**Done when** the call counts in that test are what the tick actually needs, and every existing
test still passes untouched. Read first: nothing.

## S10-03 · A connection costs a connection

Closes **B4**, **B5**.

Every database call makes the data folder and sets `journal_mode`. The folder exists after the
first call and `journal_mode` is a property of the file, not of the connection: about 21,600
directory creations and 21,600 unnecessary round trips a day, for nothing.

`foreign_keys` is genuinely per-connection and stays exactly where it is.

1. A test that opens twice and asserts the second open issues no `journal_mode` statement.
2. `Store` makes the folder once and sets `journal_mode` once, on the first open of the process.
3. Settings are cached and the cache is dropped on save. A stale settings cache is worse than the
   round trip, so the invalidation gets its own test: save, then load, and see the new value.

**Done when** both tests fail if the caching is removed. Read first: nothing.

## S10-04 · Maintenance does maintenance

Closes **C1**.

The maintenance cadence runs at four in the morning and its whole body is a refresh that the search
cadence already does before each of its four daily cycles. The actual housekeeping is elsewhere:
history is pruned as a side effect of that refresh, and duplicate grab rows are cleared on the first
transfers tick behind a `_refreshed` flag.

Three pieces of periodic work, none of them in the cadence named for it.

1. Maintenance owns the housekeeping: prune the history, clear duplicate grab rows, and whatever
   else is periodic and not part of a search.
2. `RefreshAsync` refreshes and does nothing else.
3. The first-tick flag stops being about the transfers cadence. **Corrected on 25 August 2026 while
   doing this slice:** it read "the flag goes, and with it the special case that made a start
   different from a tick", and that would have thrown away a fix rather than moved it. The flag
   exists because a restart must settle within the minute instead of carrying whatever the last run
   left behind until the six-hourly cycle — the 24 August case, where a broken build had left shows
   the owner does not have. What is wrong is not that a start is special; it is that one tick of one
   cadence was. So the start settles once, whichever cadence ticks first, and no cadence has a first
   pass unlike its others.
4. Search keeps its own refresh: a cycle needs a fresh missing list and must not wait for four in
   the morning.

**Done when** no cadence has a first tick unlike its others, and the housekeeping is reached through
the maintenance cadence rather than through the first transfers tick. Read first: `docs/01-plugin.md`
§ The four cadences — **not** `docs/04-domain.md` § Cadences, which this slice named and which does
not exist.

## S10-05 · Nothing that nothing reaches

Closes **D1**.

`Ui.List`, `Ui.Container` and `Ui.EmptyState` have no caller.

1. Find every page that draws an empty state by hand and give it `Ui.EmptyState`. **Done on
   25 August 2026: there are none.** Every "nothing here" in the plugin is a table's own empty
   message through the one `Ui.Table` helper, and the two places that could have used an
   `EmptyState` carry a comment saying why they must not. The audit said otherwise and has been
   corrected.
2. `Ui.List` and `Ui.Container` go, unless step 1 finds a use for them. Step 1 found none, so
   `Ui.EmptyState` goes with them, and so do the three client names only they used — recorded in
   `docs/08-ui.md` § Components so nothing is lost.
3. A test that fails when a helper nothing draws is added to `Ui`, or this comes back.

The three unused members in the BitTorrent client — `Dht.BootstrapAsync`, `RequestLedger.Cancelled`,
`TorrentRun.ResumePoint` — are **not** touched. The client is proven and out of scope; they are
recorded in the audit so they are not lost.

**Done when** `Ui` holds only what a page draws and the pages look exactly as they do now.
Read first: `docs/08-ui.md`.

## S10-06 · A port for the encode

Closes **F1**.

Everything this plugin asks of the server sits behind an interface in `Core/Ports` — except the
encode, which is the concrete `EncodeDispatch` handed straight to `Transfers`. It is also the one
part that is already scheduled to change: media-server #30 gives plugins `IPluginEncoder` and #35
gives them the episode's id, and between them every line of reflection in `EncodeDispatch.cs` goes.

With a port that day is a new class beside the old one and one line of composition. Without it, it
is surgery on `Transfers` while it is the thing keeping the owner's library filling.

This is not a seam invented for testing. It is the pattern this codebase already uses in five other
places, missing from the one place a change is already dated.

1. `Core/Ports/IEncodeGateway.cs`, shaped by what `Transfers` actually needs: a staged file, the
   episode it is, the show it belongs to, where that show's episodes already are, and an answer.
   **Corrected on 25 August 2026 while doing this slice:** the answer is taken-or-not, not
   "queued or a reason". The caller acts the same way whatever the reason — leave the file staged,
   ask again next tick — and the refusal is already logged and journalled where it happens, so a
   reason handed back would be read by nobody. The interface requires the refusal to say why before
   it returns instead.
2. `EncodeDispatch` implements it. Nothing inside it moves.
3. `Transfers` takes the port.
4. The comment on the interface names #30 and #35 and says what the second implementation will be,
   so the next reader does not have to find this document.

**Done when** `Transfers` names no concrete host type and every test passes with only its
construction changed. Read first: `docs/09-host-contract.md`.

## S10-07 · The plan says what happened

Closes **E1**, **E2**.

**S9-03 "Every show in a library is in scope" is marked done and was reverted the same day.** A
reader following this plan would put the 479 grabs back. **S8-05 and S9-06 are both called "Release
0.4.0".**

1. S9-03 says it was reverted, why, and what replaces it — media-server #36, after which library
   membership becomes the rule and this slice can be done properly.
2. The release slices carry the numbers they really released.
3. `docs/02-library.md` matches the rule the code actually applies.

**Done when** every slice marked done describes code that exists. Read first: `docs/plan/PROGRESS.md`
§ Decisions.

## S10-08 · Release 0.3.9

Every slice above is done and the plugin does exactly what it did before, with less work behind it
and one place to change each rule.

`v0.4.0` is already a tag, on `ecc0241` of 21 August, which is 74 commits behind and predates every
fix of the last week — the upload policy, the video whitelist, the naming, the duplicate grabs, the
episode id. It was never published as a release; only `v0.1.0` ever was. It names a build nobody
should install and it stands in the way of the real 0.4.0.

1. Delete that tag, locally and on the remote.
2. `Directory.Build.props` and `plugin.json` say `0.3.9`. They say `0.4.0` today, which is a number
   this plugin has not earned.
3. `PROGRESS.md` says what 0.3.9 is: the chain closed, and the audit closed with it.
4. Tag `v0.3.9`.
5. Only when the owner asks.

**Done when** the owner says so. Read first: `docs/plan/AUDIT-0.3.9.md`.

## S10-09 · Release 0.4.0 — on the contract, with no reflection left

0.4.0 is not a date. It is the version where this plugin stops reaching into the server by name.

**All five media-server issues it waited on were closed on 30 August 2026**, and the contract that
carries them is `0.1.479`, which this repository builds against. Steps 1 to 4 are done. Step 5 is
the version and the tag, and step 6 says when: only when the owner asks.

| Issue | What it gives |
| --- | --- |
| #30 | `IPluginEncoder` — asking for an encode without `IJobDispatcher` or `VideoEncodeJob` |
| #35 | `PluginLibraryEpisode.Id` — naming the episode without `MediaContext` |
| #36 | identification stops importing shows on a guess |
| #34 | a newly added show is visible, so membership can be the rule |
| #37 | deleting a show stops leaving its subtree behind |

1. **Done.** `ContractEncodeGateway` uses `IPluginEncoder` and `PluginLibraryEpisode.Id`, and
   `EncodeGateway.For` chooses between it and the reflecting one per server. It cost a class and one
   line of composition, with no line of `Transfers` touched — which is what **S10-06** was for.
2. **Done, and the sentence that stood here was wrong by `S11-06`.** `EncodeDispatch.cs` is deleted
   — 588 lines, and every server type this plugin ever named by hand with it. A server that does not
   offer `IPluginEncoder` is told so, once, in the log and the journal, rather than guessed at: it
   needs contract `0.1.479` or newer.

   This said "there is no reflection anywhere in the plugin", and it stopped being true the moment
   `Hosting/ShowImport.cs` was written. That file reaches for `IInboxMetadataProbe.SearchTvAsync`
   and `IJobDispatcher.DispatchJob<ShowImportJob>` by name, and it is the **only** reflection left.
   It is deliberate and it is not a shortcut: the contract offers no way to ask a provider about a
   show or to queue one of the server's own jobs, and without it a pack for a show the owner does
   not have cannot be placed at all. `Ready()` names all three types at startup, so a server missing
   one says so an hour before it matters. The heading of this slice therefore promises more than the
   slice can deliver: **0.4.0 is the version where the encode path stops reaching into the server by
   name**, which is done. Adding a show waits on the contract offering it.
3. **Done.** `Ownership.Theirs` is library membership. Measured before it was changed: the owner's
   television library held fifty-five shows and not one without a file, so the rows that made the
   old rule necessary are gone. A show is in scope the day it is added.
4. **Done.** `docs/09-host-contract.md` describes what runs, and the ABI dump is taken from
   `0.1.479` — the dump before it was `0.1.478` and carried none of these contracts.
5. `Directory.Build.props` and `plugin.json` say `0.4.0`, and the tag names the commit that proved
   it on the owner's server.
6. Only when the owner asks.

**Done when** the plugin names no server type it does not get from
`NoMercy.Plugins.Abstractions` — and the owner says so. Read first: `docs/09-host-contract.md`.

# Sprint 11 — What the first watched run has to be run against

Five things stand between this build and the first end-to-end run watched on the owner's own
server. One is a policy the plugin breaks today; three are mess of this repository's own making; the
last is the run itself, and it is the owner's.

**Read before starting: the paragraph below. It corrects the plan this sprint was written from.**

## The correction this sprint is built on

The list this sprint comes from said: take the show id the metadata providers answer with, hand it
to the encoder as `mediaId`, **and the encode job will add the show**. It will not, and the server
says so in its own source.

`IPluginEncoder.EncodeAsync(file, libraryId, mediaId, presetId, ct)` is implemented by
`NoMercy.Data.Plugins.PluginEncoder`. It resolves the library, takes its first folder, and queues a
`VideoEncodeJob` whose `Id` is the `mediaId` verbatim. `VideoEncodeJob.GetFileMetaData` then reads
that id back exactly once, in one of two ways and no others:

```csharp
Movie?   movie   = ... context.Movies  .FirstOrDefaultAsync(x => x.Id == Id.ToInt())
Episode? episode = ... context.Episodes.FirstOrDefaultAsync(x => x.Id == Id.ToInt())

if (movie is null && episode is null)
    return new() { Success = false };
```

and every caller of it does `if (!fileMetadata.Success) return;`. Both tables are keyed by the
provider's own id with `DatabaseGeneratedOption.None`, so `Id` is a **movie id or an episode id** —
never a show id. Nothing on that path creates a `Tv` row, a season, an episode or a library entry.

Three things follow, and all three are load-bearing for this sprint.

- **A show id sent as `mediaId` adds nothing.** It matches no episode; against a movie library it
  could match an unrelated film, which is worse than doing nothing.
- **`mediaId: null` adds nothing either**, and never did. `PluginEncoder` writes
  `Id = mediaId ?? string.Empty`, `string.Empty.ToInt()` resolves no row, `Success` is false, and
  `Handle` returns having done no work — while the queue records the job as finished. That is,
  line for line, what the owner watched on 31 August 2026: nine files handed over, nine jobs
  reported finished within two minutes, nothing written to the library.
- **The only thing that adds a show is `ShowImportJob`**, dispatched by
  `InboxRoutingService.DispatchImportJob` after the server has moved the file into the library
  folder itself. That is the dashboard's *Add content*, and it is the server's to run.

So there is no id to pass and no job to pass it to. The policy stands unchanged and is the whole of
**S11-01**: the plugin looks a show up, says what it found, and adds nothing. Read against contract
`0.1.481`, which is what the owner runs; `IPluginEncoder`, `PluginEncoder` and `VideoEncodeJob` are
byte-identical to `0.1.479`.

## S11-01 · The plugin looks a show up. It never adds one.

`ShowAdmission` adds a show to a library. It searches the server's metadata providers, takes the
nearest candidate, and dispatches `ShowImportJob(tmdbId, libraryId)` by reflection — the same call
the dashboard makes when a person adds content. It is named for permission and it does not ask for
any: it decides, on a release name parsed out of a file, that a show belongs in the owner's library.

That is not this plugin's decision. **The plugin fills a library the owner has built. It does not
build it.**

What the lookup is still worth keeping for is the sentence it can write. "It holds episodes of
`Dark.Matter`, which is in no library" is parsed off a file name and may be a mangling of one;
"the providers know it as Dark Matter (2024)" is the name the owner will type into *Add content*.

1. `Hosting/ShowAdmission.cs` becomes `Hosting/ShowLookup.cs`. `AddAsync` becomes
   `FindAsync(string title, int? year, CancellationToken ct)` and answers a `FoundShow(string Title,
   int? Year, int ProviderId)` or null. `Dispatch`, `DispatcherType` and `ImportJobType` go with the
   old name; `SearchAsync` and the candidate-picking rule are untouched, because choosing the wrong
   show to *name* is the same fault as choosing the wrong one to add.
2. `Ready()` names one thing, the probe, and says what the plugin can and cannot do with it: it can
   say which show a torrent holds, and it cannot add it.
3. `Transfers.AdmittedAsync` goes. In its place the unplaceable report — which already exists, is
   already written once per run per torrent, and already goes to the Skipped page — carries the
   looked-up name where there is one.
4. `Transfers._admitted` goes with it. Nothing is asked of the server twice any more, and
   `_unplaceable` already holds the "say it once" rule for the report that replaces it.
5. **`IEncodeGateway.IdentifyAsync` goes, and `ContractEncodeGateway.IdentifyAsync` with it.** It
   exists to hand a file over with `mediaId: null` and let the server work it out; the correction
   above is the server's own source saying that does nothing at all, silently, and marks the grab
   `Done` on the way. A torrent nothing can be named for is reported and left where it is — which
   is what the branch below it already did, and the only branch that ever put files in the owner's
   library by guessing is gone.
6. `TransfersTests.APackForAShowTheServerDoesNotKnowIsHandedOverToBeIdentified` asserts the
   behaviour being deleted. It becomes `APackForAShowInNoLibraryIsNamedAndLeftWhereItIs`: nothing
   encoded, nothing staged, the download still on disk, the grab still open, and one line on the
   History page naming the show.

**Done when** no path in `src/` can cause a row to appear in the owner's library that the owner did
not ask for, and a pack for a show in no library says which show to add. Read first:
`docs/09-host-contract.md` § Dispatching an encode, and the correction above.

## S11-02 · The health tool counts a release once

`PageReleases.CountIn` answers "how many releases does this page appear to carry", read without the
reader, so that a reader seeing nothing can be told from a site having nothing. On the capture of
31 August 2026 it reported thirty releases on a TorrentBay page carrying fourteen and thirty-five on
a LimeTorrents page carrying seventeen. It no longer flags either as broken — that was fixed by
normalising the names — but the number in the report is still about twice the truth, and the report
is a page the owner reads.

Both over-counts have the same cause and it is not the normalisation. A name is grown outwards from
each marker it contains, up to `Reach` characters either side, and a name holding three markers —
`1080p`, `WEB-DL`, `H.264` — is grown three times from three different starting points. Where the
name is longer than the reach, the three growths stop in three different places and the set counts
three names. On top of that each row is written twice on the page in forms that survive
normalisation differently: TorrentBay's title link is `<b>South Park S15E12</b>.HDTV.XviD-FQM`, so
the run after the tag is `hdtv xvid fqm` while the `href` is the whole name with the torrent's id
on the end; LimeTorrents' `href` ends `-torrent.html`.

1. **Grow to the whole run.** `Reach` goes. A name is the maximal run of name characters around the
   marker, so every marker inside one name grows to the same span and the span is deduplicated by
   its position before it is ever read. The run is bounded by markup, quotes, slashes and commas —
   none of which is a name character — so this is still linear and still cannot backtrack, which is
   what `Reach` was there to guarantee.
2. **One spelling.** `Plain` keeps only ASCII letters and digits and makes every other character a
   separator, so `fqm[ettv]` and `fqm ettv` are one name. Tokens that are all digits go — a
   torrent's id on the end of an `href` is the difference between the link and the text of it — and
   so do the words a URL is made of and a release name is not: `html`, `torrent`, `magnet`,
   `download`, `php`.
3. **A name that is the tail of another name is that name.** `hdtv xvid fqm` is what is left of
   `south park s15e12 hdtv xvid fqm` when the run starts after a highlight tag. Only the tail, never
   the head: `south park s15e12 hdtv xvid fqm` is the head of `... fqm vtv avi` and those are two
   releases.
4. It under-counts and never over-counts, and the comment says so: two rows carrying the same
   release under different ids are one name, and one name is what it reports.
5. A test over `tests/fixtures/torrentbay.html` and `tests/fixtures/limetorrents.html` that runs the
   real check and asserts the count does not exceed the rows the reader read. Both fail on today's
   code. Not a test over every capture: a reader that caps its rows at a hundred reads fewer rows
   than the page carries, and rightly.

**Done when** neither captured page reports more releases than its reader reads. Read first:
`tools/SourceHealth/PageReleases.cs`.

## S11-03 · A doc block belongs to the member under it

Eighteen places in `src/` carry two or three `<summary>` blocks in one run of `///` lines. Every one
is a block that was pasted above a member it does not describe, and in most cases the member it does
describe is a few lines further down with no doc block at all — `Staging.Names` and
`Staging.Discover` are both documented above `Staging.Claims`.

Nothing here changes behaviour and nothing here is cosmetic either: a doc block over the wrong
member is a false statement in the place a reader looks first.

1. Each of the eighteen is read, and each stacked block either moves to the member it describes or
   goes, where the member below already says the same thing.
2. By hand. A script that moves doc blocks moves them to the wrong members.
3. The detector that found them runs clean afterwards: no run of `///` lines in `src/` holds more
   than one `<summary>`.

**Done when** no file in `src/` has two summaries in one doc comment, and no member that had a doc
block has lost it. Read first: nothing.

## S11-04 · The test that failed once

One test failed once, at the end of August, and every run since has been clean. There is no record
of which test it was and no captured output, so there is nothing to debug from — and a fix invented
for a failure nobody can name is a change that cannot be shown to fix anything.

What can be done is bounded, and it is worth doing:

1. Run the whole suite six times over and record it. Seventeen clean runs is not proof, and it is
   what there is.
2. Read the tests that are structurally able to fail once in a hundred runs — a real socket, a real
   clock, a real port — and judge each one. A test that can fail for a timing reason is a fault
   whether or not it is the fault, and `CLAUDE.md` § Testing already forbids it.
3. Fix what that reading finds, and write down what it did not find. **Invent nothing.** If no test
   is able to fail for a timing reason, that is the answer and it goes in `PROGRESS.md` § Facts.

**Done when** either a test able to fail on timing has been fixed, or it is written down that none
was found and over how many runs. Read first: `CLAUDE.md` § Testing.

## S11-05 · One run, watched — the owner's

This build has never been on the server. Nothing below is this repository's to do.

1. The owner stops the server; the build is deployed; the owner starts it.
2. Dark Matter is at `done` with 37 GB on disk. Put back to `grabbed` it gives a verification round
   rather than a fresh download, which is the cheapest way to watch the chain move.
3. Watch one episode go the whole way: looked up, dispatched, encoded, in the library — and only
   then cleared up.

**Done when** the owner has seen it. Read first: `docs/01-plugin.md` § Deploying.

## S11-06 · The show is added the way Add content adds it — corrects S11-01

**`S11-01` read the rule wrongly.** "The plugin may not add a show" is not "the plugin may not ask
for one to be added". The owner's rule is that the plugin does not build a library by hand; it
dispatches the server's own job with the right information and the server does the rest. That is
precisely what the dashboard's *Add content* is, and the plugin is allowed to make the same call.

So the encoder half of `S11-01` stands — a file handed over with no media id resolves no row and the
job finishes having written nothing — and the import half is put back.

1. `Core/Ports/IShowImport`: look a show up and ask for it to be imported, answering the title it
   asked for or null. A port so the cadence is held to an outcome — which show, which year, which
   library — instead of to reflection nothing can test.
2. `Hosting/ShowImport.cs` implements it: `IInboxMetadataProbe.SearchTvAsync` for the show, then
   `IJobDispatcher.DispatchJob<ShowImportJob>(id, libraryId)`. The only reflection in the plugin,
   because the contract offers no way to ask a provider anything or to queue one of the server's own
   jobs. `Ready()` names all three types at startup so a server missing one says so an hour before it
   matters rather than an hour after.
3. `Transfers` asks once per run per show. The import sits on the server's queue, so a tick a minute
   later still finds the show in no library; without this it dispatched the same import every minute
   for as long as the queue took.
4. Nothing else happens on that tick. The files stay where they are and the grab stays open, and the
   tick after the import lands takes it on like any other grab.
5. Where it cannot be done — no library of that kind, no provider that knows the show, a server
   without the parts — the pack is left alone and the History page names the show, once. The show is
   asked for again next tick, because nothing was dispatched and the answer can change.

**Done when** a pack for a show in no library ends with that show in the library and its episodes
dispatched by their own ids, with nobody pressing anything. Read first: `docs/09-host-contract.md`
§ Dispatching an encode.

## S11-07 · An encode the server filed under the wrong episode is still done

The Downloads page said `encoding` for South Park S15E12 while the server said no task was running.
Both were telling the truth about themselves, and neither described what had happened.

Read out of the owner's own `media.db`: the plugin dispatched with `153823`, the server's own id for
S15E12; the encoder logged `for 153823` and wrote
`/South.Park.(1997)/South.Park.S15E12/South.Park.S15E12.1%.NoMercy.m3u8`; and the post-encode
registration wrote its `VideoFiles` row against episode `153785` — season 0, "Chef Aid: Behind The
Menu" — twice. Episode `153823` has no file at all.

The plugin's only proof that an encode arrived is the library having the episode, so it waits. Six
hours later it gives the episode back to the missing list and the same gigabytes are fetched again,
for work that was finished the whole time and is sitting on disk under the right name.

1. `ILibrary.GetFilesAsync(showId)` — every file the library holds for one show, by path. The
   contract already answers it (`IPluginLibraryQuery.GetShowFilesAsync`), and it returns the misfiled
   row too, because that row still belongs to the show.
2. `Core/Pipeline/Landed.cs`: a file whose own name carries this season and this episode is this
   episode. The whole path, since the encoder names the folder for it as well. The two numbers are
   kept apart — `S12E15` is not `S15E12`.
3. `Transfers.FinishAsync` asks it **only where the server has said the job is finished** and the
   episode still shows no file. Read while a job is running, a file part-written would be taken for
   one that arrived and the download deleted underneath the encoder: that is the 36 GB fault, and the
   job status is what keeps this on the right side of it.
4. Said out loud when it is taken. The owner's dashboard shows the episode under a season it does not
   belong to, and nothing else on any page explains why.
5. A finished job that wrote nothing at all is still not done, and still not deleted.

**Done when** an encode the server finished and misfiled closes its grab instead of being waited out,
and a finished job that wrote nothing still is not. Read first: `docs/09-host-contract.md`
§ What became of the job.

## S11-08 · A pack keeps every file it staged

Watched on the owner's server, and it cost eight episodes.

Nine encodes were dispatched at 12:22:40 on 1 September 2026. Between 12:22:41 and 12:22:46 the sweep
of the intake folder deleted eight of the nine staged files — *"no grab of this plugin's is waiting on
it"* — one second after the encoder had been pointed at them. Every one of those encodes failed for
want of its input, the grab failed with them, and one episode reached the library. The download
folder was never touched: 37 GB, all nine files, intact.

`StageAsync` writes a file per episode, records **one** of them and answers with **one**. So the
tick's set of files something is waiting on held one path out of nine, and the sweep took the rest.
The store held one path too, which is the second half of the same fault: a restart re-asked all nine
episodes against the same video.

1. `StoredDownload.StagedPath` becomes `StagedPaths`. Newline-separated in the column it already has,
   because that is the one character neither platform allows in a path — and a row written by the old
   code carries no newline, so it reads back as the single path it always meant.
2. `StageAsync` answers with every file it wrote, and the tick spares all of them.
3. `FinishAsync` deletes all of them, rather than leaving eight for the sweep to puzzle over.
4. `AskAgainAsync` and `StillWaitingAsync` ask for each episode against **the file named for it**,
   never the first of them. `Landed.Wrote` decides which, which is the rule `S11-07` already reads
   the library with.

**Done when** a pack's staged files all survive the tick that staged them, and each episode asked for
again points at its own file. Read first: `Transfers.LeftBehindAsync`.

## S11-09 · A pack is encoded in episode order

Asked for by the owner while watching nine episodes queue as E06, E02, E07, E03, E08, E01. Nobody
watching a season wants that, and there was no reason for it: the order was simply the torrent's own,
because a pack lists its files however the uploader made it.

Staging and dispatch both walk what `Staging.Choose` answers, so that list is where the encoder's
queue order is decided.

1. `Choose` answers in episode order — season first, then the number, because a pack of two seasons
   is still one pack.
2. Nothing else moves. Each file is still matched to the episode named inside it and never by its
   position, which is the rule that keeps episode four out of episode one's slot.

**Done when** a pack listed in any order stages and dispatches from its first episode to its last.
Read first: `Core/Pipeline/Staging.cs`.

## S11-10 · Three pack faults, found by watching a pack go through

Nine episodes, seven landed, two died. The two are E01 and E05, and the chain that killed them starts
in this plugin three times over. All three are pack-only, which is why a grab of one episode has
never shown any of them.

**1. One job id for nine dispatches.** `EncodeJobAsync` was `UPDATE grabs SET encode_job = $job`, so a
pack kept the last id and threw eight away — verified in the owner's own row: 64 characters, one
Ulid. The plugin asks the server "is the encode still running?" through that column, so it was asking
about one episode out of nine. When that one finished it read the pack as finished and re-dispatched
all nine on top of the eight still running.

**2. One episode's failure failed the whole grab.** E01's encode died at 15:24:12 and the grab went
with it, which is what made the eight good ones stop counting as work in progress.

**3. The sweep took an input from under a running encode.** At 15:25:13 the server logged *"Encode
finished in 84.3s"* — E05's **first bundle**. At 15:25:15 the plugin cleared E05's input, because a
failed grab is waiting on nothing. At 15:34:50 the second bundle failed: *"Input file not found"*.
`VideoEncodeJob` opens its input once per bundle, and nothing in the plugin knew that.

1. Each dispatch writes its job against the episode it was for — `showXseasonXnumber:job`, space
   separated, added rather than replacing. An untagged id from a row written before this still
   answers for the whole grab, which is what it always meant.
2. A failed encode costs its own episode: `UncoverAsync` takes it off the grab so it goes back to
   missing and can be looked for again, the rest of the pack carries on, and only a release whose
   every episode failed is refused for six hours.
3. The sweep never takes a file while the server says a job that staged it is queued or running —
   whatever became of that file's grab. That is the belt to the braces of (2): even a grab that has
   properly finished cannot have its input pulled out from under an encode.

**Done when** one failed episode of a pack costs that episode and nothing else, and no file is ever
deleted while an encode is reading it. Read first: `docs/plan/PROGRESS.md` § Log, `S11-08`.

## S11-11 · The plugin cannot hold the server up

The owner said the plugin was hanging their server, repeatedly, from the first deploy onwards. It was
read as load — a verification pass and seven Chrome processes on a busy machine — and it was not that.

`TorrentRun.Session()` opened a torrent's session inside the run's own lock, and opening one calls
`Verified`, which falls back to `Hashed` when there is no resume file: a read and a SHA-1 of every
piece on disk. Thirty-seven gigabytes of that is minutes.

Everything that asks a run anything takes the same lock — `Progress`, `Torrent`, `Said`,
`SwarmSeeds`, `Paused`. `BittorrentEngine.StatusAsync` calls `Progress` for every torrent while
holding the engine's own lock. The Downloads page is rendered from `StatusAsync`, in the media
server's request thread. So the whole chain stopped, the dashboard's connection dropped and
reconnected, and the server looked hung — every restart, because a torrent with no resume file is
hashed again every time.

1. `Session()` decides what to open under the lock, reads the disk with the lock let go, and takes it
   again only to publish what it opened. A second caller arriving mid-pass is told there is no
   session yet, which every caller already handles, rather than starting a second pass over the same
   files.
2. `NothingWanted` asked for the session from inside the lock, which would have held it across the
   pass just as surely. It asks first and locks after.
3. The verifier is a seam so the rule can be stated: a test holds one open and asserts that every
   page-facing call still answers. It is a statement about locking, not about speed — with the lock
   put back the test cannot finish at all.

**Done when** every call a page makes answers while a torrent is being verified. Read first:
`src/NoMercy.Plugin.TorrentDownloader.Bittorrent/Engine/TorrentRun.cs`.

## S11-12 · A removed torrent takes its own files and nobody else's

The worst thing found in this sprint, and it had shipped in every build.

```csharp
Delete(held.Run.Folder(), infoHash);   //  Directory.Delete(folder, recursive: true)
```

`Folder()` is the folder **every** torrent downloads into. So finishing one grab, or the owner
cancelling one download, deleted every other download on the machine. On 2 September 2026 the owner's
download folder held two torrents' folders and three resume files; after one grab was finished with,
it held one folder and nothing else. Nothing irreplaceable went, because the others were already in
the library — with three downloads in flight it would have wiped two of them mid-download. It is also
why Dark Matter started downloading again after an unrelated grab finished: its files had been taken
by that grab's cleanup.

1. What belongs to a torrent is its own file list. A torrent of several files owns the folder of its
   own name and everything under it — including whatever the release shipped that was never
   downloaded, which is the owner's "no leftovers". A torrent of one file owns one file.
2. The download folder is never deleted, by anything, for any reason.
3. A torrent's name is not trusted with a path: the folder is resolved and checked to be under the
   download folder before a byte is removed, because a torrent that calls itself `..` otherwise names
   the owner's disk.
4. The resume and metadata files go with it, and the metadata is read before they do — it is what a
   torrent re-added from a magnet knows its own files by.
5. A torrent that never had metadata wrote nothing: the files are created when the session opens, and
   a session cannot open without the file list.

**Done when** removing one torrent with its files leaves every other download untouched and nothing
of its own behind. Read first: `BittorrentEngine.RemoveAsync`.

## S11-13 · The profile is applied to names before an indexer is asked

`docs/03-architecture.md` has described five stages since the first sprint:

```
  3 Judge the name    the profile applied to NAMES: slot, quality, codec, language, group, packs
  4 Find              every indexer in parallel
  5 Judge the copy    the profile applied to COPIES: seeders, size
```

Stage 3 was never wired in. `ReleaseFilter.JudgeName` exists and does exactly what stage 3 describes;
it was only ever called on the copies that came back from stage 4.

The owner watched four indexers being asked for
`South.Park.S15E12.1.Prozent.German.DL.AC3D.1080p.BluRay.x264-JaJunge` with English only on. It is a
correct scene release and a real PreDB name — a name database indexes every language — and their pool
holds 2,238 names in languages the profile refuses, 1,803 of them from srrDB. Each one cost a paced
request at every indexer carrying that show, and each one ate a place in `MaxSearchAttempts` that a
wanted name could have had.

1. Every name from the sources goes through `JudgeName` before an indexer is touched. The refusals
   are kept, so an episode where every name was refused says that rather than reading as a search
   that found nothing.
2. Only what survives is put to the indexers.
3. The terms this plugin makes up — the programme, the season, the episode as this plugin spells it —
   used to be asked first and always. They are the fallback now: asked when the sources gave no name
   the profile will have, or when the names they gave found nothing anybody is serving. Both happen —
   an episode nobody pre'd has no name to search for at all.

**Done when** no request carries a name the profile refuses, and the terms this plugin makes up are
asked only after the source's own names have had their turn and come to nothing. Read first:
`docs/03-architecture.md` § Stages.

## S11-14 · A refusal says which refusal it is

The owner's *Run now* button answered 404 on 1 September 2026 and worked again later with nothing
changed but restarts. Establishing which of three things it was took most of a day, because from
outside they are one answer:

1. the route was never registered — the server's business;
2. the plugin is not loaded at all;
3. the plugin is loaded, and it is a different type to the runtime than the endpoint was compiled
   against.

Every endpoint in both controllers answered `NotFound()` with no body, and an empty 404 is exactly
what a route that does not exist looks like.

The third is the one nobody guesses, and it fits what was seen. A plugin updated while the server
runs is staged beside the old copy rather than unpacked over it — media-server #29 — and a type from
one load context is not the same type as the identically named one from another. So
`GetPluginInstance(id) as TorrentDownloaderPlugin` answers null against an instance that is sitting
right there, and only a restart makes them one type again.

1. `Controllers/LivePlugin.cs` answers with the plugin or with the reason there is none.
2. All thirteen refusals carry it. The third names both types and says that a restart settles it.
3. The status code does not change: what changes is that the answer says which of the three happened.

**Done when** no endpoint here can answer 404 without saying why. Read first: nothing.

**Still not proven:** which of the three the owner's 404 was. The server logs no requests, so there is
nothing left to read. The next one will say so itself.

## S11-16 · A fresh torrent does not hash its own empty files

Watched live: a 45 GB Rings of Power season pack added by hand sat at *fetching metadata* for minutes
after its metadata had arrived and its folder had been written.

`Session()` did this:

```csharp
TorrentDisk disk = new(torrent, _folder);
disk.Create();                                   // every file set to its full length, sparse
Bitfield have = Verified(torrent, disk);         // "is there anything on disk?"
```

`Verified` falls back to `Hashed` when there is no resume file, and `Hashed` begins by asking whether
any of the torrent's files exist with a length above zero. After `Create` they all do. So a torrent
that had never downloaded a byte read and SHA-1'd every piece of its own sparse, empty files, and the
session — which is what makes the torrent report anything but *fetching metadata* — was not published
until that finished.

1. Verify first, create second. Nothing else moves.
2. A torrent with files already on disk is precisely what the verification is for; they are still
   read, exactly as before.
3. A torrent with none is answered in no time, and `Create` then makes the files for the first block
   to go into.

**This is the fault that was underneath `S11-11`.** It ran inside the run's lock until yesterday,
which is why the whole server appeared to hang rather than one torrent taking its time. `S11-11` is
what turned it from a hang into a slow start — and is what made it possible to see.

**Done when** a torrent with nothing on disk opens its session without reading a byte of its own
files. Read first: `docs/plan/PROGRESS.md` § Log, `S11-11`.

## S11-17 · No dead code, and no dead lookalike of a live method

Found while reading `TorrentRun` for `S11-16`. Two near-identical methods sit next to each other:

```csharp
public ResumeData? Resuming()    // called twice from BittorrentEngine. Correct.
public ResumeData? ResumePoint() // called by nothing. Wrong.
```

`ResumePoint` filters the files that are not on disk out of the `FileInfo` sequence and then zips
what is left against the **unfiltered** `_torrent.Files`, so with file one missing, file one is
written down carrying file two's length and modification time. `Trust` compares those against the
files as they are, finds they do not match and takes every piece covering them back to unverified —
a whole torrent hashed again on the next start. That is `S11-16`'s cost arriving by another road,
and the only thing keeping it away was that nobody called it.

A sweep for anything else in the same state, over every member and every type in `src/`:

1. Removed: `ResumePoint`; `ISourceReader.ByName`, documented as being "for the test that keeps the
   catalogue honest" when no test named it; `ResumeKeeper.LastWritten`; `Browser.StageName`,
   documented as "for the journal" and never read by it. A comment claiming a caller is not a
   caller.
2. Kept as layout: the fields of `JOBOBJECT_*` in `DiesWithTheServer` and `STARTUPINFO` in
   `WindowsDesktopStage`. Win32 reads them by offset; removing an unreferenced one moves every field
   after it and corrupts the call. They are declarations of a shape, not code.
3. Kept as the host's: `RegisterServices` is on `IPlugin` — `docs/reference/plugin-abi-0.1.479.txt`
   line 122 — and the server calls it.
4. Kept and now tested: `SettingsController.ForgetSecret`, `[HttpDelete("settings/secrets/{key}")]`.
   No page in this repository calls it, which is what puts it on the list, and it is the only way an
   owner takes a mistyped tracker passkey back off the server without opening the store by hand.
   Something reached only over HTTP looks dead from inside; a test is what tells the two apart.

No unreferenced types anywhere. Private dead members cannot survive the build: it runs
`-warnaserror`.

**Done when** every member in `src/` is either reached, or is a shape something outside this
repository reads. Read first: `docs/plan/PROGRESS.md` § Log, `S11-16`.

## S11-18 · A torrent keeps the trackers it learned, across a restart

Watched live. Rings of Power S02E06, before the restart:

```
21 of 59 trackers answered with 32 addresses; the swarm has 1 seeds and 2 peers
```

After it, in thirty-six minutes: no such line at all, no `Announcing failed`, no warning. The
Downloads page stopped showing a swarm size and the download fell to a few kilobytes a second.

The trackers a torrent announces to are **not** the ones in its magnet. That grab came off Torrentz2
as `magnet:?xt=urn:btih:…&dn=…` with zero `tr=` parameters; the fifty-nine came afterwards. What is
written down for a restart is the info dictionary alone — deliberately, because the info hash is
taken over it and a tampered file must fail to hash — so `Remembered(infoHash, trackers)` rebuilt the
metadata with whatever trackers the *caller* had, which on a re-add is the magnet's: none. A run with
no trackers announces to nothing, which is why nothing failed and nothing was logged.

1. `ResumeData` gains `Trackers`, written and read with the rest of the resume file. Not in the
   `.info`: putting them there would stop it hashing to its own hash.
2. `TorrentRun.Resuming` fills it from `_trackers` — what the run has come to know, not what it
   started with.
3. `BittorrentEngine.Take` reads them back and unions them into the run's list, alongside the
   magnet's and the request's.

**Done when** a torrent whose magnet names no tracker announces, after a restart, to a tracker it
learned before it. Read first: `docs/06-torrent-client.md` § Announcing.

## S11-19 · The Downloads page says what has arrived, not only what is verified

A piece counts when it is whole and hashes right. Rings of Power S02E06 has 8 MiB pieces; the swarm
was giving four kilobytes a second, which is half an hour per piece, and blocks arrive spread across
several pieces at once. So the page read

```
downloading   0% of 2.7 GB   0 B/s ↓
```

and it was true — nought of three hundred and forty-three pieces verified — while 8.7 MB had come in
and the session held it as `Downloaded`. The owner asked twice why it was not downloading.

1. `TorrentStatus` gains `Arrived`, filled from `RunProgress.Downloaded`.
2. The progress cell appends `(8.3 MB in)` **only where `Arrived` is ahead of `BytesDone`**. A
   torrent verifying as fast as it takes has nothing to add, and a second figure in every row is
   clutter that hides the one row that needs it.

Nothing else in that call was touched: `ErrorIsTheRelease` is passed by name so this carries only
what it was asked to carry. See the Log for what that revealed.

**Done when** a torrent with nothing verified and megabytes on disk says so on the page. Read first:
`docs/08-ui.md` § Downloads.

## S11-20 · A refusal about the torrent reaches the thing that acts on it

Found while wiring `S11-19`, and reported rather than bundled into it.

`Transfers.cs:217` decides between a blacklist for ever and one for six hours by reading
`status.ErrorIsTheRelease`. `BittorrentEngine.Refuse` sets that on the `Held` — it is the one refusal
that is about the torrent and not about tonight, because nothing will ever put a video file into a
torrent that has none. `Status()` never passed it on, so it arrived false every time.

So the permanent blacklist has never once been reached. A fake release — a 1.2 GB executable named
after an episode, 22 August 2026 — was treated exactly like a swarm that did not answer, and came
round again every six hours for as long as the plugin ran.

One argument. The test adds a torrent of a scanned book, eight files and not one of them video,
which is what a fake release looks like from the inside, and asserts the status says the refusal is
about the release.

**Done when** a torrent refused for its own contents says so to the pipeline. Read first:
`docs/06-torrent-client.md` § Refusing a release.

## S11-22 · A torrent handed back to the client keeps its trackers

`S11-18` made the trackers survive in the resume file, and was proved on Rings of Power S02E06 —
whose magnet carries twenty-one `tr=` of its own. Dark Matter S02E02, grabbed the same minute, came
back with none:

```
Rings S02E06   trackers=59      announced every interval
Dark Matter    trackers=0       one announce, ever
```

Its magnet carries no `tr=` at all, which is what an indexer hands back. The trackers such a torrent
runs on are given to it on the first grab, by `Grab.TakeAsync`, from the indexer's row and the
owner's own list. `Transfers.AddAgainAsync` — the path that hands a torrent back to the client after
it has been lost — passed an empty list, so the torrent came back with nobody to announce to.

1. `TickAsync` takes the owner's tracker list and hands it to `AddAgainAsync`.
2. `TorrentDownloaderPlugin` passes `settings.Client.DefaultTrackers`, the same list the first grab
   uses.

**The lesson is about the proof, not the code.** `S11-18` was demonstrated on the one torrent that
did not need it. A fix proved on a case that would have worked anyway is not proved.

Also here: `S11-19`'s arrived-bytes clause showed on finished torrents, because a re-requested block
makes what arrived a few bytes larger than what is verified. It is drawn only below completion now.

**Done when** a torrent whose magnet names no tracker announces after being handed back. Read first:
`docs/plan/PROGRESS.md` § Log, `S11-18`.

## S11-23 · The cadence settings are the cadences the server registers

The Settings page offers four — transfers, feed, search, maintenance — and refuses to save one that
is not a cron. `Jobs` was this:

```csharp
public IReadOnlyList<PluginScheduledJob> Jobs { get; } =
[
    new(JobNames.Transfers, JobNames.TransfersCron),   // "* * * * *", always
    ...
];
```

A property initialiser over the constants. So the server registered `* * * * *` for transfers
however the owner had it set, and all four fields were decoration.

The owner found it from the other end: the dashboard announced the transfers tick every minute and
they asked whether it could be turned down. The field for it existed and was ignored.

1. `Jobs` reads the saved cadences, once, at startup. Not in `Initialize`, which touches no disk, and
   not per read: the host asks while it is registering schedules and a cadence cannot change without
   a restart anyway.
2. Settings that cannot be read register the defaults and say so in the log, rather than registering
   nothing and ticking nothing for ever.
3. `CronExpression` — what a host with a single slot uses — follows the transfers cadence too.

**The log line is not this plugin's.** "Torrent Downloader would poll configured clients for transfer
progress" is in none of its three assemblies, in no log file on the owner's server, and in neither
the media-server nor the app-web source. What this plugin controls is how often it is provoked.

**Done when** the cadence the owner saved is the cadence the server is handed. Read first:
`docs/04-domain.md` § Settings.

## S11-24 · A torrent the client no longer holds still has its files deleted

Measured on the owner's server: 9.4 GB in `D:	orrent-downloads` that no grab answered for.

```
8779 MB   Youkoso ... (Classroom of the Elite)   grab row gone
 594 MB   South Park S15E12 ... CtrlHD[TGx]      grab done, encoded days earlier
```

`RemoveAsync` opened with:

```csharp
if (!_torrents.Remove(infoHash, out held))
{
    return Task.CompletedTask;   // deleted nothing, said nothing
}
```

So a removal asked for when the client was not holding the torrent — after a restart, before the
plugin had handed it back — did nothing at all, and the caller went on to mark the grab done. The
owner's rule since 24 August 2026 is that a cancelled download leaves nothing behind.

1. Not held is no longer a reason to return. The files are deleted from what is known: the resume
   keeper's folder is the download folder, and the remembered info dictionary says which files under
   it are this torrent's — which is why the metadata is kept beside the download in the first place.
2. The `Inside` guard stands: the folder every torrent shares is never this one's to delete, and a
   torrent that never had metadata has written nothing.

**Done when** a torrent the client has never been told about has its files deleted on request. Read
first: `docs/06-torrent-client.md` § Removing.

## S11-25 · A download no grab answers for is cleared

`S11-24` stopped new leftovers being made. This clears the ones already on the disk.

A grab that is cancelled or pruned takes its row with it, and its download stays: the folder, the
`.info` beside it and the `.resume` beside that. Nothing ever asks for them again. The owner's rule
since 24 August 2026 is that a download that is over leaves nothing behind.

1. `BittorrentEngine.ForgetAbandoned(keep)` reads the `.info` files in the download folder, skips
   every hash the store still has a grab for and every torrent the client is holding, and deletes
   what is left — the torrent's own files, its metadata, its resume file.
2. The maintenance pass calls it with every hash in the store. Maintenance runs daily and once at
   every start, so a cancelled download is gone by the next restart at the latest.

**Only what this plugin wrote.** A torrent is recognised by the metadata kept beside its download,
and what is deleted is what that metadata names — so a folder the owner put in there is not a
torrent, is recognised as nothing, and is left exactly where it is. That is why this reads `.info`
files rather than the folder listing.

**Held beats the store.** A torrent between being added and being written down is held by the client
and has no grab yet; deleting it would be this sweep causing the fault it exists to clear.

**Done when** a download whose grab is gone is cleared, and a folder the owner put there is not.
Read first: `docs/plan/PROGRESS.md` § Log, `S11-24`.

## S11-26 · The swarm line says how many peers are choking us

Dark Matter S02E02, on the owner's server, for a day:

```
38.5% of 8 GB   0 B/s   32 peers connected, 0 of them seeds
```

Thirty-two peers and not a byte. Nothing on the page or in the log could tell that from thirty-two
peers that were merely slow, and those two want opposite responses.

A peer starts choked by BEP 3 and stays that way until it says otherwise. On a public torrent this
client never unchokes anybody — the owner's rule is that nothing taken from a public swarm goes back
out — so a well-behaved peer has no reason to unchoke it either. `TorrentSession.RunAsync` has said
exactly that in a comment since it was written; what was missing was the number.

1. `SessionProgress.ChokedBy` counts the connected peers that have this client choked. Choked until
   told otherwise, so it counts the ones that said nothing as well as the ones that said no — both
   mean nothing will come.
2. It travels on `RunProgress` and is reported in the announce line: `… 32 peers connected, 0 of them
   seeds, 32 of them choking us; …`.

**This is a measurement, not a fix.** If it reads that every peer is choking us, the swarm is doing
exactly what the client's own upload policy invites, and what to do about that is the owner's to
decide — it is their rule.

**Done when** a session talking to a peer that never unchokes it says so. Read first:
`docs/06-torrent-client.md` § Choking.

## S11-27 · Peers are leechers, and how many of them have anything for us

Two things, both from watching Dark Matter S02E02 stand still.

### The columns counted two populations as one

A tracker answers with `seeders` and `leechers`, and they are disjoint — nobody is both. The peers
column's right-hand half was the swarm's leechers and its left-hand half was **every connection this
client held, seeds included**. "5 of 8" could be five connections of which three were seeds, against
eight leechers: two numbers that cannot be compared, printed as though they could.

The connected count stays what it is for the stall detector, which wants connections. The page and
the announce line report the leechers: `2 seeds and 9 leechers connected`.

**Counted, not derived.** The first attempt drew the leechers as `Peers - Seeds`, which is the same
mistake wearing arithmetic — it ties the two together again, so a change to what a connection means
silently moves the leecher count. `SessionProgress.Leechers` counts `!one.Seed` where the peers are,
beside `Seeds` counting `one.Seed`. A seed has all of it; a leecher starts at nought and has to fetch
the lot. Two populations, two counts, neither taken off the other.

### And the measurement that was still missing

`S11-26` added `ChokedBy` and it **disproved the standing theory**. Of eleven connected peers, four
were choking us and seven were not — so the swarm was not refusing this client, and the upload
policy was not why the torrent stood still.

That leaves two possibilities and no way to tell them apart: those seven hold nothing this client
wants, or this client is not asking. `SessionProgress.Askable` counts the peers that have unchoked
it **and** hold a piece it still wants.

- Nought, on a torrent standing still: the swarm has nothing for it, and waiting is right.
- Above nought, on a torrent standing still: **the fault is this client's**, and the request path is
  where to look next.

**Done when** the announce line says both, and the peers column counts leechers. Read first:
`docs/plan/PROGRESS.md` § Log, `S11-26`.

## S11-36 · The client answers while a session opens, and a stuck client is said so

From the owner's server hanging for ninety minutes on 7 September 2026. The full reading is in
`docs/plan/PROGRESS.md` § Log and § Facts; this is what the slice changes.

**Files:** `Hosting/BittorrentEngine.cs`, `Hosting/Heartbeat.cs` (new), `TorrentDownloaderPlugin.cs`,
`Bittorrent/Engine/TorrentRun.cs`, `docs/06-torrent-client.md` § The client always answers.

**Steps**

1. Test (red): `BittorrentEngineTests.NothingWaitsOnATorrentWhoseSessionIsOpening` — an engine
   whose disk pass is held open; `AddAsync` returns within five seconds, and `StatusAsync`, `Drawn`
   and `Moving` answer within five seconds while it is held. It fails on the add: the announce loop
   is started from inside the client's lock and opens the session before its first `await`.
2. `AnnouncingAsync` yields before anything else. `TorrentRun.NothingWanted` is a read of what the
   run decided when it opened its session, never a call that opens one. The refusal test and the
   two run tests that opened a session through `NothingWanted` open it through `OnceAsync` and wait
   for the decision.
3. Test (red): `HeartbeatTests` — a tick that finds the last look still out is dropped, so five
   ticks behind one blocked look are one look; a look out for thirty seconds is said once as a
   warning naming the wait, and its return once.
4. `Heartbeat`: the timer only triggers; the look runs on its own thread; `Patience` is thirty
   seconds. The plugin's inline timer becomes one of these.

**Done when** the four tests pass, the whole suite is green, and a torrent added with gigabytes
already on disk leaves the Downloads page answering while it is hashed. Read first:
`docs/plan/PROGRESS.md` § Log `S11-11`, then § Facts on what a starved pool looks like in the log.

## S11-37 · A peer that dials in while the session opens holds nothing up

Found by the test that was meant to show a bounded wait: it hung for ten minutes. Taking a peer
starts its conversation from inside the run's lock; the conversation's first act asks for the
session; while somebody else is reading the disk that wait was a `ManualResetEventSlim` waited on
with the lock still held — and the pass that sets it needs the lock to finish. A deadlock, on every
verification that a peer dials into, which with a forwarded port and a swarm that remembers this
client is every restart with gigabytes on disk.

**Files:** `Bittorrent/Engine/TorrentRun.cs`, `docs/06-torrent-client.md` § The client always answers.

**Steps**

1. Test (red): `TorrentRunTests.APeerThatDialsInWhileTheSessionIsOpeningHoldsNothingUp` — a
   verifier held open, a peer taken on from another thread; `Take` returns within five seconds and
   `Progress` answers within five seconds. It hangs today.
2. `Session()` becomes `SessionAsync`; the wait on somebody else's opening is a
   `TaskCompletionSource` awaited with the lock let go; the opener completes it after the lock is
   let go, never inside it. `ConverseAsync` yields before anything else, so whoever took the peer
   is answered at once.

**Done when** that test and the two other session-opening tests pass and the whole suite is green.
Read first: `docs/plan/PROGRESS.md` § Log `S11-36`.

## S11-38 · A push that was asked for is sent

The owner reported it plainly: nothing on the Downloads page moves. A torrent sat on "waiting for
metadata" and only a refresh by hand showed it had been downloading at twelve per cent for minutes.

`LiveSnapshot.Push` decided for itself whether anything had changed, from the journal's in-flight
list, the newest history event and the cycle status — and a download's progress is in none of the
three. The heartbeat, which is the one thing that does see it, compares what the pages draw and
calls `Changed()`; the push was then scheduled and dropped a second later for having nothing to
say. So for as long as something downloaded and nothing else happened, no message left the plugin
at all. `S11-34` added that filter, and the test it added asserted the silence.

**Files:** `Hosting/LiveSnapshot.cs`, `tests/…/Hosting/LiveSnapshotTests.cs`.

**Steps**

1. Test (red): `LiveSnapshotTests.AByteCountMovingIsPushedThoughItTouchesNeitherJournalNorCycle` —
   a download started in the journal, one push; then `Changed()` again with the journal and the
   cycle standing still, as the heartbeat asks it. A second push goes out, carrying a null
   `InFlight`, a null `Cycle` and a different `At`. It does not today. Replaces
   `NothingChangedIsNotPushed`, which asserted the fault.
2. Drop the filter and the `_newest` it needed. Whether anything changed is known where `Changed()`
   is called and nowhere else, and quiet is kept by nobody calling it.

**Done when** that test passes, the whole suite is green, and `NothingChangingPushesNothing` still
holds — nobody asking is still nothing sent, which is what stops this being a poll.
Read first: `docs/plan/PROGRESS.md` § Log `S11-34`.

## S12-01 · The attempt limit leaves the plugin

`MaxSearchAttempts` never held. An episode was marked `Unavailable` after its search and the refresh
at the top of the next run derived it as `Missing` again, keeping the count — so the owner's Freak
Brothers episodes stood at 67 to 69 attempts on 11 September 2026 while the setting read 3. Asked
whether it should hold for a time, the owner chose to drop it outright: every gap is searched on
every run, for ever. The cost is accepted and measured — six episodes nobody serves, about two
minutes each, every run.

**Files:** `Core/Domain/EpisodeState.cs`, `Core/Domain/Profile.cs`, `Core/Pipeline/ShowSummaries.cs`,
`Core/Pipeline/MissingRefresh.cs` (comment), `Storage/EpisodeRepository.cs`,
`Storage/Migrations/009-no-giving-up.sql` (new), `Hosting/CycleRecord.cs`, `Views/QueueView.cs`,
`Configuration/SettingsEdit.cs`, `Views/SettingsView.cs`, `TorrentDownloaderPlugin.cs:505`,
`docs/04-domain.md` § Episode states and § Settings, `docs/08-ui.md` § Pages.

**Steps**

1. Test (red): `StoreTests.AnEpisodeGivenUpOnComesBackAsMissing` — a store seeded with a row holding
   `'unavailable'`, migrated; the row reads `missing` and its attempt count is untouched. It fails
   because migration 009 does not exist.
2. `009-no-giving-up.sql`: `UPDATE episodes SET state = 'missing' WHERE state = 'unavailable';`
   with the reason above in its comment. Without it `EpisodeStates.FromStored` throws on the rows
   already on the owner's disk.
3. Test (red): `ShowSummariesTests` — a show with an episode at seventy attempts counts it as
   missing and reports no given-up count. `ShowSummary` loses that member.
4. Test (red): `ShowsAndQueueViewTests` — the Queue page draws two lists, not three, and a row
   carries its attempts and when it was last tried.
5. Remove `EpisodeState.Unavailable`, `EpisodeStates.Unavailable`, both switch arms,
   `EpisodeRepository.MarkUnavailableAsync`, the `maxAttempts` argument of
   `CycleRecord.WriteAsync` and its call at `CycleRecord.cs:189`, `Profile.MaxSearchAttempts`, its
   editor at `SettingsEdit.cs:131`, its field at `SettingsView.cs:256`, and the argument at
   `TorrentDownloaderPlugin.cs:505`. `RecordSearchAsync` stays: attempts are still counted and still
   drawn.
6. Correct the state table in `docs/04-domain.md`, its § Settings row, and the Queue line in
   `docs/08-ui.md`.

**Done when** the four tests pass, the suite is green, and an episode at seventy attempts is asked
about on the next run. Read first: `docs/plan/DESIGN-2026-09-12-settings-and-pages.md`,
`docs/04-domain.md` § Episode states.

## S12-02 · No copy is refused for its seeder count

The owner, 12 September 2026: there is no threshold, download what you find; an episode taken when
it airs has seeds. The count is still read, still shown and still decides which of two copies wins —
it never refuses one. A copy nobody is serving starts, and the stall rule ends it after
`StallMinutes` with no progress **and** no peers, which is the rule that already existed for it.

**Files:** `Core/Pipeline/ReleaseFilter.cs:251-254`, `Core/Domain/Profile.cs:56`,
`Configuration/SettingsEdit.cs:122`, `Views/SettingsView.cs:221`, `docs/04-domain.md` § The profile
and § Settings.

**Steps**

1. Test (red): `ReleaseFilterTests.ACopyNobodyIsServingIsStillTaken` — a real captured row whose
   only copy reports nought seeders is accepted. It fails on the gate at `ReleaseFilter.cs:251`.
2. Delete the gate and `Profile.MinimumSeeders` with its editor and its field.
3. Test (green, unchanged): `ReleaseDeciderTests.TheCopyWithTheMostSeedersIsTaken` and
   `LevelOnSeedersTheHigherRatedSiteWins` still pass — ranking is not what changed.
4. `ReleaseFilterTests.ANameIsNeverJudgedOnSeeders` and
   `ACopyWhoseSeedersAreUnknownIsNotRefusedForHavingNone` are re-read: the first still holds, the
   second becomes the ordinary case rather than an exception.

**Done when** those tests pass, the suite is green, and no refusal in the history can name a seeder
count. Read first: `docs/plan/DESIGN-2026-09-12-settings-and-pages.md`, `docs/04-domain.md` § The
profile.

## S12-03 · A pack is an ordinary copy

The threshold goes with the seeder gate, and for the same reason. A pack is taken when it is the
best copy of the gap being looked at, however many gaps that season has.

**Files:** `Core/Pipeline/Decisions.cs:121,128,174,264`, `Core/Pipeline/ReleaseFilter.cs:136`,
`Core/Domain/Profile.cs:58,61`, `Configuration/SettingsEdit.cs:125,128`,
`Views/SettingsView.cs:228,235`, `docs/04-domain.md` § Settings.

**Steps**

1. Test (red): `DecisionsTests.APackIsTakenForASeasonWithOneGap` — one gap, a pack and a single
   episode in the same answer; the pack is acceptable rather than refused for the season having too
   few gaps. It fails at `Decisions.cs:264`.
2. Remove `Profile.SeasonPackThreshold` and `Profile.AllowSeasonPacks`, the four reads in
   `Decisions.cs`, the check at `ReleaseFilter.cs:136`, both editors and both fields. The refusal
   sentences that named the threshold go with them.
3. Test (green, unchanged): `SearchCycleTests.APackTakenForOneGapSettlesTheRestOfItsSeason` still
   passes — what a pack settles has not changed.

**Done when** those tests pass and the suite is green. Read first:
`docs/plan/DESIGN-2026-09-12-settings-and-pages.md`.

## S12-04 · Dry run leaves the page and the settings

A testing switch on an owner's page. `CycleOptions.DryRun` stays, because the tests decide a whole
cycle with no client behind it; nothing written by an owner reaches it.

**Files:** `Configuration/Settings.cs:81`, `Configuration/SettingsEdit.cs:90`,
`Views/SettingsView.cs:60,347,425`, `TorrentDownloaderPlugin.cs:515`, `docs/08-ui.md` § Settings,
`docs/04-domain.md` § Settings.

**Steps**

1. Test (red): `SettingsViewTests.NothingOnThePageOffersADryRun` — the rendered page holds no field
   named `dryRun` and no sentence about one.
2. Remove `Settings.DryRun`, its editor, its field, the sentence in `Running`, and pass `false` at
   `TorrentDownloaderPlugin.cs:515`.
3. Test (green, unchanged): `SearchCycleTests.WithDryRunOnNothingIsHandedOverAndTheReportSaysWhatItWouldTake`
   still passes through `CycleOptions`.
4. Test (red): `SettingsStoreTests.ASettingsFileFromAnOlderVersionStillLoads` — a file carrying
   `dryRun`, `maxSearchAttempts`, `minimumSeeders`, `seasonPackThreshold`, `allowSeasonPacks` and
   `portMapping` loads, every key that remains keeps its value, and the removed ones are ignored
   rather than refused. This is the one test that proves the owner's own `config.json` survives
   sprint 12; it is written here because this is the slice that empties the last of those keys.
   Its second half asserts what follows: the settings are re-serialised on the next save, so those
   keys leave the file rather than lingering.

**Done when** those tests pass and the suite is green. Read first:
`docs/plan/DESIGN-2026-09-12-settings-and-pages.md`.

## S12-05 · The plugin keeps its own clock

A saved cadence takes effect on the next server restart and nowhere else. The host reads
`IScheduledTaskPlugin.Jobs` when a plugin is installed, hot-swapped or enabled and at no other time —
`PluginCronRegistrar.RegisterPlugin` re-reads them, but only those three call it — and
`IPluginSystem`, where a `tasks` command would live, has no implementation in the server at all
(media-server #53). So the plugin declares one job, ticking every minute, and decides for itself
what is due.

**Files:** `TorrentDownloaderPlugin.cs` (`Jobs`, `Scheduled`, `ExecuteAsync`, `CurrentCycle`),
`Hosting/Clock.cs` (new), `Storage/CadenceRepository.cs` (new),
`Storage/Migrations/009-no-giving-up.sql` (the `cadences` table, added in `S12-01`'s migration),
`JobNames.cs`, `Core/Domain/Cadences.cs`, `docs/01-plugin.md` § Cadences, `docs/08-ui.md` § Settings.

**Steps**

1. Test (red): `ClockTests.ACadenceIsDueWhenItsIntervalHasPassedSinceItLastFinished` — a
   `FakeTimeProvider`, a `cadences` table holding when each last finished; `Due(now)` answers the
   names that are due. A cadence with no row is due at once.
2. Test (red): `ClockTests.ASavedCadenceIsDueByTheNewIntervalWithoutARestart` — the clock is asked,
   the settings are saved with a shorter interval, and the next ask uses the new one.
3. `Clock` reads the four expressions through `Cron.NextAfter` from the last finish, and
   `CadenceRepository` reads and writes `cadences (name, last_finished_at)`.
4. Test (red): `TorrentDownloaderPluginTests.OneJobTicksAndTheWorkIsChosenByTheClock` — `Jobs` holds
   exactly one job, `* * * * *`; a tick runs transfers every time and the others only when the clock
   says so. Replaces `TheCadencesTheOwnerSavedAreTheCadencesTheServerIsGiven`, which asserted the
   four-job shape.
5. Drop the `_jobs` cache. `CurrentCycle`'s next-run time is read from the clock rather than from a
   cron string on a job.
6. `plugin.json` declares the one job; `docs/01-plugin.md` § Cadences says why, and names #53 as
   what would let the timing go back to the host.

**Done when** those four tests pass, the suite is green, and a cadence saved on a running server is
used by the next tick. Read first: `docs/plan/DESIGN-2026-09-12-settings-and-pages.md`,
`docs/plan/PROGRESS.md` § Log `S11-23`.

## S12-06 · The listen port says what is known, and warns only when it is shut

The page reported every failed UPnP and NAT-PMP attempt. On the owner's network neither protocol
ever answers and the port is forwarded by hand, so that line was wrong every time it appeared — and
a line that is always wrong is one nobody reads. The port is 6881 by default on a fresh install
(6881 to 6889 is the BitTorrent default; 51413 was Transmission's and is what this plugin shipped
with). An existing install keeps what it has.

**Files:** `Core/Domain/ClientLimits.cs:27`, `Configuration/SettingsEdit.cs:141`,
`Views/SettingsView.cs:273-286`, `Hosting/BittorrentEngine.cs`, `Hosting/PortState.cs` (new),
`TorrentDownloaderPlugin.cs:1197`, `docs/06-torrent-client.md` § Ports, `docs/08-ui.md` § Settings.

**Steps**

1. Test (red): `SettingsViewTests.ThePortSaysOpenShutOrNotKnownYet` — the three states render, and
   only *shut* carries a warning. A mapping refusal renders *not known yet*.
2. `PortState` is `Open`, `Shut` or `Unknown`, decided from one fact: a peer has dialled in from
   outside. `BittorrentEngine` already knows it (`Reached`); nothing else may set `Open`.
3. Test (red): `PortStateTests.ADialInFromOutsideProvesThePortIsOpen` and
   `BittorrentEngineTests.APeerDiallingInFromThisMachineProvesNothing`. **Corrected 12 September
   2026:** this step said "a peer accepted on the listening socket moves the state to `Open`" and
   that `Reached` already meant "from outside". It did not — any accepted socket set it, and this
   client announces itself on the local network, so an LSD neighbour would prove a forwarded port
   that may be shut. `DialIn.ProvesThePortIsOpen` decides it and the engine consults it; a mapping
   failure never moves the state either way. A loopback dial-in is the only kind a test can make,
   so the engine test is the negative one and the positive case is the pure function's.
4. Remove `ClientLimits.PortMapping`, its editor and its field; the router is always asked for the
   configured port, and a refusal is logged at debug rather than drawn.
5. Default `ListenPort` becomes 6881 for a settings file that names none; a file that names one is
   untouched.
6. `docs/06-torrent-client.md` § Ports is rewritten to the three states, and says that the live
   check waits on media-server #52 — `INetworkDiscovery.IsPortOpenAsync()` is wired to the server's
   own external port, and the plugin reaches server services through `IPluginContext.Services`, the
   path `Hosting/ShowImport.cs` already uses.

**Done when** those tests pass, the suite is green, and the owner's server shows *not known yet*
rather than a warning while nothing is downloading. Read first:
`docs/plan/DESIGN-2026-09-12-settings-and-pages.md`, `docs/06-torrent-client.md` § Ports.

## S12-07 · Settings, rebuilt into sections, with one Show advanced

What is left after `S12-01` to `S12-06` is laid out as the owner asked: one page, sections that save
on their own, and a single **Show advanced** switch per page that is remembered and writes nothing.

**Files:** `Views/SettingsView.cs`, `Views/Ui.cs`, `Configuration/SettingsEdit.cs`,
`Controllers/SettingsController.cs`, `docs/08-ui.md` § Settings.

**Steps**

1. Test (red): `SettingsViewTests.EverySectionSavesOnItsOwn` — folders, quality, client, private
   trackers and advanced each render their own Save, and saving one leaves the others' values alone.
2. Test (red): `SettingsViewTests.SeedingIsDrawnOnlyWhenAPrivateTrackerExists` — rendered with none,
   the three seeding fields are absent and a line says why; with one, they are there.
3. Test (red): `SettingsViewTests.AdvancedHoldsTheExpertFields` — stall minutes, metadata timeout,
   encryption, resume interval and the cron boxes are in the advanced block; everything else is not.
4. Test (red): `SettingsEditTests.ASpeedIsTypedInMegabytesAndStoredInBytes` — the presets and the
   custom box write `MaxDownloadRate` and `MaxUploadRate` in bytes per second, nought meaning
   unlimited.
5. Test (red): `SettingsViewTests.ACadenceIsChosenFromAList` — the four cadences render as intervals,
   with the cron box under advanced; an invalid expression is refused with its reason.
6. Test (red): `SettingsEditTests.EveryAdvancedFieldRoundTripsThroughSave` — each advanced field is
   typed, saved and read back unchanged. **Show advanced** is a display state: it writes nothing to
   `config.json`, and a field hidden behind it still applies. A switch that quietly changed
   behaviour would be the worst kind of setting.
7. Rebuild the view against those tests. `ControlsOnPagesTests`, `ControlsReachTheirEndpointsTests`,
   `EveryComponentIsOneTheClientDrawsTests` and `UiHoldsOnlyWhatThePagesDrawTests` must stay green:
   nothing new may be sent under a design-system name.

**Done when** those five tests pass, the four page-wide tests still pass, and the suite is green.
Read first: `docs/plan/DESIGN-2026-09-12-settings-and-pages.md`, `docs/08-ui.md` § Components.

## S12-08 · The Sources page owns every source, and a private tracker is not editable

Every shipped source and every own indexer is on by default and can be switched off — under **Show
advanced**, because an owner should not meet seventeen switches to change a folder. A source or
indexer in use is not editable and its address is not shown.

**Files:** `Views/SourcesView.cs`, `Views/SettingsView.cs` (the indexer block leaves it),
`Configuration/Settings.cs` (`DisabledDefaultSources` is unchanged in shape),
`Controllers/SettingsController.cs`, `docs/08-ui.md` § Pages and § Actions, `docs/05-sources.md`.

**Steps**

1. Test (red): `SourcesViewTests.EverySourceHasASwitchAndTheyAreAllOnByDefault` — a catalogue with
   nothing in `DisabledDefaultSources` renders every row switched on, under the advanced block.
2. Test (red): `SourcesViewTests.ASourceSwitchedOffIsWrittenToDisabledDefaultSources` — the control
   reaches `SaveSettings` and the name lands in the list.
3. Test (red): `SourcesViewTests.ASourceInUseIsNotEditableAndItsAddressIsNotShown` — a shipped
   source renders no address field and no editor.
4. Move the own-indexer block from Settings to Sources, keeping the API key write-only:
   `SecretsNeverEscapeTests` must stay green.

**Done when** those tests pass, the suite is green, and `PagesReachableTests` still answers for
every page. Read first: `docs/plan/DESIGN-2026-09-12-settings-and-pages.md`, `docs/05-sources.md`.

## S12-09 · One Save, and a list that keeps what is stored

The owner looked at the page `S12-07` built and asked for two things: one Save button for every
setting, and a page that is easier to read. The first reverses their own decision of the same week —
`docs/plan/DESIGN-2026-09-12-settings-and-pages.md` is corrected rather than contradicted.

Found in the same screenshot, on the live server: **Transfers drew an empty "Select..."**. The
stored expression was not one of the seven intervals the list offered, so the list had nothing to
select — the page said a cadence was unset while it was running perfectly well, and saving from
there would have written whatever the empty box fell back to.

**Files:** `Views/SettingsView.cs`, `tests/…/Views/SettingsViewTests.cs`,
`docs/plan/DESIGN-2026-09-12-settings-and-pages.md`, `docs/08-ui.md` § Settings.

**Steps**

1. Test (red): `SettingsViewTests.OneSaveSavesEveryRenderedField` — one form on the page, one Save,
   and every field the page draws inside it. A field outside it is a control the Save cannot reach.
2. Test (red): `SettingsViewTests.ACadenceKeepsAStoredExpressionTheListDoesNotOffer` — a stored cron
   the list does not offer is added to it and stays selected.
3. The five section forms become one, assembled in reading order: folders, quality, the cadences,
   the client, seeding where a private tracker exists, and the advanced block where it is open.
   `EverySectionSavesOnItsOwn` and `EverySectionIsAFormTheOwnerCanChange` are replaced;
   `AdvancedHoldsTheExpertFields` asserts presence rather than which form holds a field, because
   with one form membership says nothing.

**Done when** those tests pass, the suite is green, and the owner sees one Save and a Transfers
cadence that shows what it is set to. Read first: `docs/plan/PROGRESS.md` § Log `S12-07`.

## S12-10 · A finished download says so, instead of being found by a sweep

> **Superseded on 13 September 2026, and kept for its reasoning.** The steps below were written
> before the owner described what should replace the polling, and two of them are wrong: step 2
> hangs the completion on `Seeded`, which is where a completion is *noticed*, not where it happens;
> and step 5 keeps a transfers cadence as a backstop, which the owner ruled out. The heartbeat half
> (steps 6 and 7) was done as written. What was built instead is `S12-11` to `S12-17` below, and the
> design behind them is `DESIGN-2026-09-13-one-cycle-driven-by-events.md`.

The owner, 13 September 2026, looking at Transfers set to every minute: "why such stupid pulling —
download finished, move to finish, dispatch encode job". They are right, and the cause is not the
cadence.

**`Seeded` is called from `StatusAsync` and from nowhere else.** That is the only place a run is
judged complete and `Held.Finished` is set. So the client does not notice a finished download at
all; it notices when somebody asks. The transfers tick is what asks, and the cadence had to be
`* * * * *` — `JobNames.TransfersCron` — to make "finished" become "staged" feel prompt. The poll is
compensating for a missing event.

**And nothing records the finish either.** The engine journals five failures and no success, so a
completed download is not on the History page as an event at all; the only line is the one staging
writes later.

**The sweep still has a job.** Known failure **F4** — a download that finished while the server was
down was never noticed — is why a sweep exists, and it stays. It becomes the backstop it was meant
to be rather than the only mechanism, and can then run far less often.

**And the page heartbeat runs for ever, for nobody.** `Heartbeat` samples
`BittorrentEngine.Drawn` every second from the moment the client starts, on every server, whether
anything is downloading or not and whether or not a page is open. `Drawn` takes the client's lock
and builds a string over every torrent each time. **`BittorrentEngine.Watching` was written to gate
exactly this** — "whether there is any torrent at all to draw", with a remark explaining the
stalled-download case it has to allow — **and it is wired to nothing.** It is dead code, and the
work it was meant to stop has been running since it was written.

**Everything else that waits was looked at on 13 September 2026 and is not this fault.** Written
down so it is not removed by somebody reading "no timers" too literally:

| Waits | Verdict |
| --- | --- |
| `LiveSnapshot`'s timer | **Already an event.** It is a debounce: armed only by `Changed()`, one-shot, quiet afterwards. A quiet plugin sends nothing. |
| `PuppeteerTabs`' idle timer | **Keep.** Nothing calls in while a browser is idle, so being woken is the only way to notice — which is the case it documents: ten Chrome processes at midnight after searching stopped at nine. |
| `TorrentRun` announce waits, `TorrentSession` heartbeat, DHT refresh, LSD multicast, UDP announce backoff | **Keep.** These are the BitTorrent protocol's own intervals. A client that stops announcing stops being found. |
| `HostGate` | **Keep.** Deliberate pacing per host. It is what stops an indexer banning this plugin. |
| `BrowserSolver`'s poll | **Keep.** It waits for a challenge page to clear and there is no event to subscribe to; the page navigates when it is satisfied. |
| Feed, search and maintenance cadences | **Keep.** Genuinely scheduled work: nothing on the internet raises an event when a release is posted. |

Only transfers and the heartbeat are polls standing in for something that could say so itself.

**Files:** `Hosting/BittorrentEngine.cs`, `Hosting/Heartbeat.cs`, `TorrentDownloaderPlugin.cs`,
`JobNames.cs`, `docs/06-torrent-client.md` § Seeding, `docs/03-architecture.md`,
`docs/10-known-failures.md` § F4.

**Steps**

1. Test (red): `BittorrentEngineTests.AFinishedDownloadSaysSoWithoutBeingAsked` — a torrent whose
   `verify` reports every piece present raises the completion once and journals a finished Download,
   without `StatusAsync` being called by the test. The engine's own once-a-second pass is what
   notices it.
2. `Seeded` raises the completion where `Finished` is first set — **and the event is raised outside
   `_lock`**. `S11-37` was a deadlock built exactly this way: a wait taken inside the run's lock that
   only something holding the same lock could satisfy. Collect what fired, let the lock go, then
   raise.
3. Test (red): `TorrentDownloaderPluginTests.AFinishedDownloadIsStagedWithoutWaitingForATick` — the
   completion drives a transfers pass through the same `TransfersAsync` the cadence uses, so there
   is one path and not two.
4. The pass is guarded by `OneAtATime`: a completion arriving while a pass runs is **dropped, not
   queued**, and the sweep catches it. Two passes at once would dispatch one encode twice.
5. `JobNames.TransfersCron` becomes `*/15 * * * *`. It is a backstop now, and a settings page the
   owner can change it on.
6. Test (red): `HeartbeatTests.NothingIsSampledWhileThereIsNothingToWatch` — with no torrent held,
   a tick asks the client nothing at all. The gate is `BittorrentEngine.Watching`, which already
   exists and already says what it has to: a torrent standing still with the same peers is still
   watched, because nought bytes a second is news about a stalled download.
7. Wire `Watching` to the heartbeat and delete nothing else: the sampling itself is right, it is
   the sampling of an empty client for ever that is not.

**Done when** those tests pass, the suite is green, a download on the owner's server is staged and
dispatched within seconds of finishing rather than within a minute of it, and an idle server with no
torrents is asking its client nothing at all. Read first:
`docs/plan/PROGRESS.md` § Log `S11-37` — the deadlock step 2 must not repeat.

## S12-11 to S12-17 · One cycle, driven by events

The design, every ruling the owner made and the evidence for each is
`DESIGN-2026-09-13-one-cycle-driven-by-events.md`; what each slice found is in `PROGRESS.md`. These
entries say what each is and what proves it, so the next reader can find the test.

| Slice | What | Proved by |
| --- | --- | --- |
| `S12-11` | `TorrentSession.Finished`, raised once where the last wanted piece verifies, **outside every lock**; `AnnounceIfFinished` for a torrent whole on disk when it is opened | `TorrentSessionTests.ASessionSaysSoItselfWhenTheLastPieceIsVerified` (fails with the raise moved inside the lock), `ASessionThatIsWholeBeforeItStartsSaysSoAsWell` |
| `S12-12` | `TorrentRun.Finished`, `BittorrentEngine.Completed(infoHash)` | `BittorrentEngineTests.TheClientSaysWhichTorrentFinishedWithoutBeingAsked` — it never calls `StatusAsync` |
| `S12-13` | `StatusAsync` is a read; the five pieces of housekeeping it hid run at their own moments; one deadline per torrent that a running download never lets go off | `AskingWhatTheClientHoldsChangesNothing`, `AMagnetNobodyServesIsGivenUpOnWithoutAnythingAsking`, `AStalledTorrentIsGivenUpOnWithoutAnythingAsking`, `AFinishedTorrentStopsSeedingWithoutAnythingAsking`, `ClientAcceptanceTests.WhatIsAlreadyOnDiskIsFoundWithoutAResumeFile` |
| `S12-14` | The encoder is heard: `EncoderSays`, on the media id, listening from load. `IEncodeJobs`, the stored job id and its column (migration 011) removed | `EncoderSaysTests`, `TorrentDownloaderPluginTests.TheServerSayingAnEncodeIsDoneReachesThePlugin` |
| `S12-15` | One cycle: Run, `LibraryScanCompletedEvent` and the owner's cadence through one door; an addition, not a second cycle; maintenance when nothing is in hand; four cadences become one (migration 012); the host's tick only winds the clock; the four retired job names answered to | `OneCycleRunsEveryStepAndSaysWhenItFinished`, `TheServerFinishingALibraryScanStartsACycle`, `ACycleStaysOpenWhileAnEncodeItAskedForIsStillGoing`, `ATickUnderAnOldJobNameIsStillAccepted`, `ClockTests` |
| `S12-16` | The pages are told only while somebody is looking: `Onlookers`, a heartbeat that exists only while it is, and compared with what the page was drawn with | `OnlookersTests`, `HeartbeatTests.AHeartbeatBeatsOnlyBetweenStartAndStop`, `APageDrawnWithAStaleRateIsPutRightByTheFirstBeat`, `TorrentDownloaderPluginTests.APageBeingFetchedIsWhatSaysSomebodyIsLooking` |
| `S12-17` | One cadence field, never more often than hourly, typed or chosen; the owner's settings saved with four cadences load as one hourly cycle; every living document says one cycle. **And the chain joined**: `Completed` had no listener, nothing restarted the client after a restart, a pass requested during a pass was dropped, a held guard was let go twice, and a stale rate was never corrected | `CadencesTests.ACycleMoreOftenThanHourlyIsRefusedWithTheReason`, `SettingsStoreTests.SettingsSavedWithFourCadencesLoadAsOneHourlyCycle`, `SettingsViewTests.TheCycleIsOfferedNoMoreOftenThanHourly`, `TheChainIsJoinedTests` (six, each seen to fail with its join removed), `HeartbeatTests.APageDrawnWithAStaleRateIsPutRightByTheFirstBeat` |

**Done when** all of it is seen working on beast-unit, which none of it has been yet: a download
staged within seconds of finishing, an encode that ends closing its grab, a library scan starting a
cycle, the Settings page showing one hourly cadence over the owner's saved four, and no push arriving
at a Downloads page nobody has open.

## S13 · The show list and the release search

The owner's requirements of 15 September 2026 are `docs/specs/`; the design, approved in five parts,
is `DESIGN-2026-09-15-show-list-and-release-search.md`. **Read first for every slice: the spec pages
it names, and that design.** Each slice leaves the plugin building and green. Nothing of `S13` goes to
beast-unit before `S13-11`, and nothing is released before `S13-12`.

## S13-01 · Settings per show and per library

**Files:** `Storage/Migrations/013-show-settings.sql`, a `ShowSettingsRepository` and a
`LibraryPreferencesRepository` in `Storage/`, `Core/Domain/ShowSettings.cs`,
`Core/Domain/LibraryPreferences.cs`, `Core/Domain/EffectiveSettings.cs`, `tests/…/Storage/`,
`tests/…Core.Tests/Domain/`.

**Steps**

1. Test (red): `EffectiveSettingsTests.AShowFollowsItsLibraryUntilItSetsItsOwn` — quality, codec and
   specials come from the library when the show leaves them empty, and from the show when it sets them.
2. Test (red): `EffectiveSettingsTests.TheTagListsAreTheLibrarysAndTheShowsTogether` — and a tag the
   two put in different lists counts only in the show's list.
3. Test (red): `EffectiveSettingsTests.AShowWithNoQualityAnywhereSearchesNothing`.
4. Test (red): `ShowSettingsRepositoryTests.ASavedShowReadsBackAsItWasSaved` — on/off, saved, every
   field; and `AShowNobodyTouchedIsOffAndNotSaved`.
5. Test (red): `LibraryPreferencesRepositoryTests.PreferencesReadBackAsTheyWereSaved`.
6. Migration 013 creates both tables. `StoreTests` rolls forward and back over it.

**Done when** those tests pass and the suite is green. Spec: `show-list.md`.

## S13-02 · The overview page and the settings forms

**Files:** `Views/OverviewView.cs`, `Views/ShowSettingsView.cs`, `Views/LibraryPreferencesView.cs`,
`Views/ActivityView.cs` (what `DashboardView` draws during a run), `Views/Pages.cs`,
`TorrentDownloaderPlugin.cs` (`PageAsync`), a controller for the switch and the two saves,
`plugin.json` mounts, `docs/08-ui.md`.

**Steps**

1. Read how a route with an id reaches the plugin (`PluginViewRequest`, `PluginRoute` in the contract)
   before drawing `/shows/{id}`. If the contract cannot carry one, the page takes the id as a query
   value and `docs/08-ui.md` says so.
2. Test (red): `OverviewViewTests.EveryShowOfEveryTvAndAnimeLibraryIsListedPerLibrary`.
3. Test (red): `OverviewViewTests.ARowSaysOnOffOrOnAndNotSaved`, and
   `SwitchedOnShowsComeFirstAndEachGroupIsAlphabetical`, and `ATablePagesAtFiftyRows`.
4. Test (red): `OverviewViewTests.EveryRowCarriesASwitchAndASettingsButton` — both reach their
   endpoints (`ControlsReachTheirEndpointsTests` stays green).
5. Test (red): `ShowSettingsViewTests.OneFormOneSaveWithFollowTheLibraryForQualityCodecAndSpecials`.
6. Test (red): `ShowSettingsEditTests.ATagTypedInTheOneTagFieldIsAppendedToTheEndOfItsList`, and
   `ACommaListIsSplitIntoTags`.
7. Test (red): `ShowSettingsViewTests.BelowTheFormIsWhatAppliesWithTheLibraryCountedIn`.
8. Test (red): `LibraryPreferencesViewTests.TheSameFormWithoutFollowTheLibrary`.
9. Test (red): `ActivityViewTests.TheStageCountsInFlightAndNotesAreOnTheActivityPage`, and the
   overview opens with the status line, Run and Stop.
10. `EveryPageIsTheSameShellTests`, `NoButtonOnAnyPageIsStretchedAcrossIt`, `PagesReachableTests` and
    `SecretsNeverEscapeTests` stay green.

**Done when** those tests pass and the suite is green. Specs: `show-list.md`, `pages.md`.

## S13-03 · The Settings page without quality, codec and tags

**Files:** `Views/SettingsView.cs`, `Configuration/SettingsEdit.cs`, `Configuration/SettingsStore.cs`,
`Core/Domain/Cron.cs`, `docs/08-ui.md`.

**Steps**

1. Test (red): `SettingsViewTests.ThePageHoldsNoQualityCodecTagOrLanguageSetting`.
2. Test (red): `SettingsViewTests.TheRunIntervalIsChosenFromFifteenMinutesToDaily` — 15 min, 30 min,
   1 h, 6 h, 12 h, daily.
3. Test (red): `SettingsStoreTests.AnIntervalShorterThanFifteenMinutesIsRefusedAndChangesNothing`,
   `FifteenMinutesIsAccepted`, and `CadencesTests` on `Cron.AtLeastFifteenMinutesApart`.
   `ACycleMoreOftenThanHourlyIsRefusedAndChangesNothing` and `TheCycleIsOfferedNoMoreOftenThanHourly`
   are replaced.
4. Test (red): `SettingsEditTests.AQualityCodecTagOrLanguageFieldIsNoLongerASetting` — a posted
   `profile.*` field is refused by name.

The stored `Profile` itself and `SettingsSavedWithAProfileLoadWithoutIt` are not here: the pipeline
still reads the profile until `S13-04` to `S13-07` move each reader to `EffectiveSettings`, so both
belong to `S13-09`.

**Done when** those tests pass and the suite is green. Specs: `show-list.md`, `pages.md`.

## S13-04 · The episodes searched for

**Files:** `Core/Pipeline/MissingRefresh.cs`, `Core/Pipeline/Ownership.cs` (removed),
`Core/Ports/IAppliedSettings.cs`, `Storage/AppliedSettings.cs`, `Hosting/Transfers.cs`,
`Views/QueueView.cs`, `docs/02-library.md`, `docs/08-ui.md`, `tests/…`.

**Steps**

1. Test (red): `MissingRefreshTests.OnlyShowsSwitchedOnSavedAndWithAQualityAreSearchedFor`.
2. Test (red): `MissingRefreshTests.AShowSwitchedOnButNeverSavedHasNothingSearched`, and
   `ASwitchedOffShowKeepsItsSettings`.
3. Test (red): `MissingRefreshTests.SeasonZeroIsSearchedOnlyWithSpecialsOnForThatShow`.
4. Test (red): `QueueViewTests.TheQueueListsTheEpisodesSearchedForWithSearchNow`.
5. `Ownership` no longer decides which shows are searched; the tests pinning it go
   (`AShowWithNotOneEpisodeOnDiskIsNotOneTheOwnerHas`, `OneRuleForWhoseShowItIsTests`) or are rewritten
   against the switch.
6. A transfers pass cancels a download whose show is not searched for and deletes its bytes, unless
   the episode is staged — the owner's answer of 15 September 2026, in `show-list.md`. Test (red):
   `TheSwitchDecidesTests.ADownloadCarriesOnOnlyForAShowThatIsSearched`,
   `AStagedEpisodeOfAShowSwitchedOffIsLeftToTheEncoder`. `QueueOrder` needed no change.

**Done when** those tests pass and the suite is green. Specs: `show-list.md`, `run.md`.

## S13-05 · Release names: the feeds and backfill

**Files:** `Core/Pipeline/NameSources.cs` (in place of `Harvest.cs` and `NameResolve.cs`, both removed),
`Core/Naming/EpisodeNaming.cs` (in place of `PoolKey.cs`), `Core/Pipeline/SearchCycle.cs`,
`Hosting/Chain.cs`, `TorrentDownloaderPlugin.cs` (the harvest step before a cycle goes),
`Storage/NamePoolRepository.cs` and `Core/Ports/INamePool.cs` (removed), migration
`014-no-name-pool.sql`, `tests/fixtures/names-*` (fresh captures of the four feeds and the four searches),
`docs/05-sources.md`, `docs/04-domain.md`. `SourceRole.cs` and `sources.json` needed no change: the
catalogue already made the four the feeds and name databases, and Nyaa an indexer.

**Steps**

1. Take fresh captures of PreDB, srrDB, PreDB.net and SceneSource: each feed and each search for an
   episode. Correct `docs/05-sources.md` wherever a capture disagrees.
2. Test (red): `FeedNamesTests.AFeedNameIsTakenForTheEpisodeItsShowAndNumberName` — against the
   captures; a name for a show not switched on, or an episode not searched for, is left.
3. Test (red): `FeedNamesTests.ANameWithNoEpisodeNumberIsNeverTaken` — a season pack from a capture.
4. Test (red): `BackfillTests.AnEpisodeNoFeedNamedIsLookedUpInEverySourcesSearch`, and
   `AnEpisodeAFeedNamedIsNotLookedUp`.
5. Test (red): `BackfillTests.TheSearchAsksShowAndEpisodeAndNothingElse` — no quality in the query.
6. Test (red): `NameSourcesTests.NyaaIsNotANameSourceForAnAnime`.
7. Test (red): `NameSourcesTests.ASourceWhoseFeedFailsGivesNothingAndTheRunCarriesOn`.
8. The name pool and its table go.
9. The rules of the old tests that still hold move with them: `HarvestTests` into `FeedNamesTests`
   (read whole, all at once, journal, ledger), `PoolKeyTests` into `EpisodeNamingTests` (every spelling,
   a year after the title, no pack, no absolute, no run of episodes). The search cycle's tests that
   seeded the pool hand their names over through `FixedNames`.

**Done when** those tests pass and the suite is green. Spec: `release-names.md`, `run.md`.

## S13-06 · Judging the names

**Files:** `Core/Pipeline/NameJudge.cs` (in place of `ReleaseFilter.cs`, a judge of names against
`EffectiveSettings`), `Core/Pipeline/WishGroups.cs`, `Core/Domain/SettingsByShow.cs`,
`Core/Pipeline/Decisions.cs`, `Core/Pipeline/ReleaseDecider.cs`, `Core/Pipeline/SearchCycle.cs`
(`CycleOptions` carries the settings of every show of the run instead of the profile),
`Storage/AppliedSettings.cs` (`ForShowsAsync`), `Views/SkippedView.cs`, `Storage/GrabRepository.cs`
(skipped history reads the show back; the allow-anyway queries go), `Controllers/DownloadsController.cs`
and `TorrentDownloaderPlugin.cs` (the allow endpoint goes). `ReleaseName.cs` needed no change.

**Steps**

1. Test (red): `NameJudgeTests.ANameIsTakenOnlyWithTheShowsQualityAndCodec`.
2. Test (red): `NameJudgeTests.ANameMissingOneMustIsRefused`, and
   `ANameCarryingOneForbiddenIsRefusedWhateverElseItCarries`.
3. Test (red): `NameJudgeTests.ATagIsAWordOfTheNameAndNotPartOfAWord` — `DUAL` in a name, not inside
   another word.
4. Test (red): `WishGroupsTests.NamesAreGroupedByHowManyWishesTheyCarryMostFirst`, and
   `AWishNoNameCarriesLeavesTheShowDownloadable`.
5. Test (red): `SkippedViewTests.ARefusedNameIsListedWithShowEpisodeAndReasonAndNoAllowButton`.
6. The English-only list, `RequireCodecTag` and `ExcludeTerms` go with their tests; the stored `Profile`
   itself stays until `S13-09`, read by nothing in the pipeline any more.
7. Until `S13-07` the indexers are asked down the names in wish-group order, and rows are held to the
   same show settings as the names they were asked for, so a 720p show does not have its 720p rows
   refused by a global 1080p. Test: `AppliedSettingsTests.EveryShowOfARunGetsItsOwnSettingsWithItsLibrarysCountedIn`.

**Done when** those tests pass and the suite is green. Specs: `show-list.md`, `release-names.md`.

## S13-07 · The indexer round and the winner

**Files:** `Core/Pipeline/IndexerRound.cs` (the round, `Merging`, `Winner`), `Core/Pipeline/Find.cs`
(`IndexersFor`, `HashOfAsync`, `AskAsync` made public), `Core/Pipeline/SearchCycle.cs`,
`Core/Sources/SourceDefinition.cs` and `Configuration/CatalogueLoader.cs` (`FirstChoice`), `sources.json`
(`firstChoice`), `tests/fixtures/round-*` (each indexer answering an exact release name, the same name as
words, and the pages of the rows that carry no hash), `docs/05-sources.md`. `TitleMatcher.cs`,
`Decisions.cs`, `ReleaseDecider.cs` and `AskedThisCycle.cs` needed no change; the ladder, the race, the
seeder ranking and `Decisions.Rank` are no longer called and go in `S13-09`, and the cycle tests pinning
them went here, with `TheRightReleaseTests`.

**Steps**

1. Take captures of TorrentBay, LimeTorrents, Nyaa and the other indexers answering one exact release
   name, and the same name without punctuation.
2. Test (red): `IndexerRoundTests.FirstChoiceIndexersAreAskedOneAfterAnotherThenTheRestTogether` —
   tv: TorrentBay then LimeTorrents; anime: Nyaa, TorrentBay, LimeTorrents.
3. Test (red): `IndexerRoundTests.EachNameIsAskedExactlyThenWithoutPunctuation`.
4. Test (red): `IndexerRoundTests.ARowCountsOnlyWhenItsTitleIsTheName` — with a site tag on the title.
5. Test (red): `IndexerRoundTests.ARowIsNotJudgedAgainstTheShowsSettings`.
6. Test (red): `MergeTests.RowsOfOneHashFromAnyIndexersAreOneTorrentWithEveryTracker`.
7. Test (red): `WinnerTests.TheTorrentOnTheMostIndexersWins`, `ATieGoesToAFirstChoiceIndexer`,
   `ForAnAnimeATieGoesToNyaa`, `StillLevelTheOneFoundFirstWins`.
8. Test (red): `WinnerTests.ARefusedReleaseOrHashTakesNoPart`, and
   `AnUnreadableWinnerYieldsToTheNext`.
9. Test (red): `IndexerRoundTests.AnEmptyWishGroupHandsOverToTheGroupWithOneWishFewer`.
10. Test (red): `IndexerRoundTests.AQuestionAlreadyAskedThisRunIsNotAskedAgain`.
11. Test (red): `SearchCycleTests.OnlyTheWinnerIsOfferedToTheClient`, and
    `AnEpisodeWithNoTorrentIsShownWithItsReasonAndComesBackNextRun`.
12. Test (red): `SearchCycleTests.EachEpisodesWinnerIsOfferedBeforeTheNextEpisodeIsWorkedOn`.
13. A counting row with no hash has its own page read for one, or it cannot be merged or counted;
    `AnUnreadableWinnerYieldsToTheNext` is the release listed most and readable nowhere.

**Done when** those tests pass and the suite is green. Specs: `indexer-search.md`, `run.md`.

## S13-08 · A challenge is solved again, twice at most

**Files:** `Hosting/ChallengeAwareFetch.cs` (the retries, and the signed POST over HTTP),
`Hosting/Chain.cs`, `Core/Sources/IChallengeSolver.cs` (`ISessionPost` in place of `IInPagePost`),
`Solver/BrowserSolver.cs`, `Solver/IBrowserTab.cs`, `Solver/PuppeteerTabs.cs` (the browser no longer
posts), `Core/Pipeline/AskedThisCycle.cs`, `Core/Pipeline/Find.cs`, `Core/Pipeline/IndexerRound.cs`,
`Core/Pipeline/NameSources.cs` (sitting out), `docs/05-sources.md`, `docs/07-solver.md`. `SourcesView.cs`
needed no change: the refusal it shows carries the reason.

**Steps**

0. First find out why TorrentBay's signed request failed (`Failed to fetch`) when the capture tool sent
   it on 15 September 2026, after the tab that loaded the page had been closed — and whether the plugin
   sends it from the same kind of fresh tab after clearing the way. TorrentBay is a first-choice indexer.
1. Test (red): `ChallengeAwareFetchTests.AChallengeStillThereAfterASolveIsSolvedAgainOnce` — two
   attempts, each after a solve; no third.
2. Test (red): `ChallengeAwareFetchTests.ASiteThatDoesNotAnswerIsAskedASecondTime`.
3. Test (red): `SearchCycleTests.ASiteThatFailsTwiceSitsOutTheRestOfTheRun` — and the Sources page says
   why.
4. Step 0's answer: the browser posted from a fresh tab since 30 August; the signed request goes over
   HTTP in the listing's session. Tests: `ChallengeAwareFetchTests.ASignedRequestIsPostedOverHttpWithTheClearanceThePageWasReadWith`,
   `APostTheSiteRefusesOrAHostNotGrantedAnswersNothing`, `TheSignedRequestTests.TorrentBayIsAskedForItsTorrentOverHttpWithNoBrowser`.
5. A name source that fails, feed or search, gives no names for the rest of the run (`run.md`):
   `NameSourcesTests.ASearchThatDoesNotAnswerIsNotAskedAgainThisRun`, and
   `ASourceWhoseFeedFailsGivesNothingAndTheRunCarriesOn` now holds that a failed feed's source is not
   searched either.

**Done when** those tests pass and the suite is green. Spec: `run.md`.

## S13-09 · What goes, goes

**Files:** every file `S13-05` to `S13-08` left holding the ladder (`SearchTerm`, `Query` rungs), the
race (`SearchCycle.RacingAsync`, `Transfers.Beaten`, `LoseAsync` for new grabs), ranking on seeders
and priority, merging by name, packs (`Decisions` covering a season), the Shows page, and the tests
listed in the design as pinning them.

**Steps**

1. Remove each, with the tests that pin it. A test whose rule only changed shape is rewritten, never
   deleted.
2. `Profile` goes from `Settings` and Core, now that nothing reads it. Test (red):
   `SettingsStoreTests.SettingsSavedWithAProfileLoadWithoutIt` — the owner's `config.json` loads, and
   the profile is not written back. Moved here from `S13-03`.
3. A download already in a folder of its own is still staged from it: `grabs.folder` stays read.
4. Every living document in `docs/` (`00-goal`, `01`, `02`, `03`, `04`, `05`, `06`, `08`, `10`) says
   what `docs/specs/` says. History stays as it was written.
5. Skipped pages by route, `/skipped/:page`, as the overview does: the web app sends a plugin no query
   string, so `?page=2` never arrived (found in `S13-02`). The prefetch endpoint answers the new address.
6. A feed read is part of the run (`run.md`), so it ends with it: `ActivityStage.Harvest` is a run stage.

**As done.** Removed: `Profile`, `ReleaseDecider` (seeder and priority ranking), `Find.SearchAsync`,
`ClimbAsync` and `Merge` (the ladder and the merge by name), `SearchTerm.Ladder`, `Decisions.Rank` and a
season settled by a pack, `NameJudge.JudgeCopy`, `EpisodeOutcome.Racing` and `Folder`, the racing grabs in
`CycleRecord`, `Transfers`' beaten grab and `GrabRepository.LostAsync`. The Shows page had already gone in
`S13-02`. Deleted with them: `ProfileTests`, `ReleaseDeciderTests`, `EachSiteClimbsItsOwnLadderTests`, the
merge-by-name and rating tests in `FindTests`, the pack tests in `DecisionsTests`, the copy tests in
`NameJudgeTests`, the second-copy test in `CycleRecordTests` and the two race tests in `TransfersTests`.
Rewritten because their rule only changed shape: `FindTests` (one indexer asked through `AskAsync`, the
library scope through `IndexersFor`), `DecisionsTests`, `NameJudgeTests.AnAbsoluteNumberedNameIsRefusedEvenForItsOwnEpisode`,
`AnimeEndToEndTests` (an absolute-numbered post is refused), `ActivityJournalTests.WhenARunEndsNothingOfItStaysInFlight`
and `TransfersTests.AGrabWithAFolderOfItsOwnIsAddedBackIntoThatFolder`. New: `SettingsStoreTests.SettingsSavedWithAProfileLoadWithoutIt`,
`TransfersTests.AGrabWithAFolderOfItsOwnIsStagedFromIt`, `PagesReachableTests.ThePagesOfSkippedPastTheFirstHaveAnAddressOfTheirOwn`.

**Done when** nothing in `src/` builds a search term, races two hashes, ranks on seeders or takes a
pack; the suite is green; and `docs/` agrees with `docs/specs/`.

## S13-10 · The library's quality from its encoding profile

**Files:** `docs/issues/` (the write-up), media-server issue.

**Steps**

1. Read in the media server where a library folder's encoding presets live and what resolution a
   preset carries.
2. File an issue on the media server, written so it can be picked up directly: `PluginLibrary` (or a
   sibling call) gives the resolution of the encoding profile of the library's folders.
3. Once the contract carries it, the plugin reads it and draws it as a fixed value (spec
   `show-list.md`); until then the owner sets a library's quality.

**Done when** the issue is filed and linked from `PROGRESS.md`.

**As done.** Filed as media-server
[#56](https://github.com/NoMercy-Entertainment/nomercy-media-server/issues/56), written up in
`docs/issues/media-server-library-encoding-resolution.md`. Step 1 found that "the resolution of the
encoding profile" is not one number on the server: a folder can link several presets and encodes to all of
them, `Library.EncodePresetId` narrows auto-encode to one, and the default preset
(`H.264 Streaming (Universal)`) is an auto ladder from 144p to 2160p that never upscales — so what a preset
says before a file is seen is its ceiling. The issue asks for facts, not a choice: each preset that would
auto-encode the library, with its tallest output (`MaxHeight`, null for the source's own size), as an
`init` member on `PluginLibrary` so older plugins still load. Step 3 waits on it, and when it lands the
owner decides how presets become a quality — which preset when several disagree, and whether a ladder's
2160p ceiling makes the library 2160p — and the answer goes into `docs/specs/show-list.md`.

## S13-11 · Seen working on beast-unit

**Steps**

1. Deploy when the owner has stopped the server; ask them to start it.
2. The owner switches a show and an anime on, sets and saves them. Seen: a feed name taken, an
   episode backfilled, a name refused with its reason on Skipped, the indexer round in Activity, the
   winner on the most indexers offered to the client, and the chain after it as before.
3. `docs/releases/0.6.0.md`, `README.md` and `PROGRESS.md` say what landed.

**Done when** the owner has seen it and approves.

## S13-13 · The overview counts what is missing, and lists only the owner's shows

**Found on `beast-unit`, 16 September 2026**, by the owner, in the order they raised it. Every slice from
here to `S13-16` comes before `S13-12`, which stays the last one.

**Steps**

1. The missing column says a number for every show listed, switched on or off. It counts the aired
   episodes with no video file, specials only where the show's settings take them. `HaveEpisodes` on the
   server is **not** the source: on the owner's own library every one of the 69 shows reads nought there
   while 57 of them have files, so the count comes from the episodes themselves.
2. A show the library holds no video file of at all is not listed, unless it is switched on. Twelve rows
   on the owner's library are shows nobody added — Brilliant Minds, Family Guy, GINTAMA, The Simpsons and
   eight more — imported on a guess (media-server #36) and read as "recommended".
3. `docs/specs/show-list.md` says both, as the owner's answer of 16 September 2026.

**Done when** the overview shows a count for every row and the twelve rows are gone.

**As done** (`ffea51e`). The owner asked for shows with a folder on disk in the library folders, or a
flag for shows added by hand. Neither can be read: `Tv` carries no such flag, and `PluginLibrary` gives no
library folder paths. One video file anywhere in the show is what the plugin can see, and on the owner's
library it removes exactly the twelve rows they named. `ShowFacts`, `TheShowListTests`.

## S13-14 · English only, back as a setting

**Steps**

1. A language setting per show and per library, beside quality and codec, with "follow the library": the
   owner's answer of 16 September 2026 is the toggle back and everything else as it is.
2. A name claiming another language is refused; a name claiming none is taken.
3. `docs/specs/show-list.md` and `release-names.md` say so.

**Done when** a show set to English only refuses a GERMAN release and takes an untagged one.

**As done** (`3196b3d`). Migration 015; the claims are the ones `ReleaseName` already reads off real
captures, and a plain `DUAL` now counts as a dual audio. The tag examples of `S13-15` step 1 landed in the
same commit.

## S13-15 · The forms read like forms

**Steps**

1. Examples in the wishes, musts and forbidden fields, on the show form and the library form.
2. The fields of a form stand under each other rather than waterfalling across the width. The grid is
   `PluginForm.vue`'s in `nomercy-app-web`, so the fix is there and the owner deploys it.
3. The two folder fields open the folder picker through the storage facade. The plugin already declares
   them as `PluginFormFieldType.Folder`; the deployed web app draws them as plain text boxes, so this is
   `nomercy-app-web` as well.

**Done when** the owner sees examples, one field per line, and a picker on both folder fields.

**As done.** Examples in the plugin (`3196b3d`). In `nomercy-app-web`: the form stacks its fields and a
switch is named once (`b2d86bbf2`, which also carries the double-label fix left uncommitted since
12 September); a table takes its share of the page and scrolls inside it, which makes Queue's two lists
half and half and keeps the Downloads magnet field in place, and the empty message sits where a first cell
would be (`f85c19b76`). The folder picker was already in the web app (`a8c0beb99`, through
`dashboard/drivers` and `dashboard/filesystem/ls`). Rebased onto the owner's own toggle change of the same
night, which stopped `NMToggle` drawing its label, so the form's label had to stay (`5f0a2a212`); pushed as
`479bac615`, `9d6b630bc`, `5f0a2a212`, deployed, and seen by the owner: "dit is perfect zo". The owner's word
for next time: a plugin page is fixed in the plugin, and the web app is not changed unasked.

## S13-16 · Skipped and History keep what is worth keeping

**Steps**

1. Far less is written down. The owner's history holds 5,851 refusals and every one of them is a name the
   settings refused before anything was asked — noise they already understand.
2. What a refusal is worth keeping for, and what both pages show instead, is the owner's to settle.
3. `docs/specs/pages.md` says what each page holds.

**Done when** the owner reads both pages without wading.

**As done** (`a8b5bee`). The owner's answer: store nothing. The Skipped page, its routes, its store and the
refusal pruning are gone; a refusal is said on Activity while the run is going; migration 016 deletes the
refusals already written. `StoreTests.TheRefusalsAnOlderVersionWroteAreGone`,
`PagesReachableTests.ARefusedNameIsNotWrittenDownAnywhere`, `SearchCycleTests.EveryRefusalIsSaidWhileTheRunIsGoing`.

## S13-17 · When no release name gives a torrent, the episode is asked for

**The owner's rule of 16 September 2026**, after South Park S15E12 could not be found: PreDB.net names
`South.Park.S15E12.1080p.BluRay.x264-FilmHD`, the one scene name meeting 1080p, h264 and English only, and
no indexer has a torrent for it; the indexers do have `CtrlHD`'s 1080p WEB-DL, which no scene database
knows.

**As done.** `IndexerRound.AskForEpisodeAsync` puts `Show SxxEyy` to the indexers in the round's order; a
row counts when its title names that episode and meets the show's settings (`Decisions.JudgeName`), goes by
its own title, and is merged, grouped by wishes and won exactly as a release name's. `SearchCycle` falls
back to it once no wish group gave a torrent, or no name met the settings. Specs: `release-names.md`
§ Release names first, `indexer-search.md` § When no release name gives a torrent, `run.md`. Tests on pages
captured that day: `ByShowAndEpisodeTests` (four), and five cycle tests rewritten from "no name, no
indexer". Three sabotages caught. On the way: LimeTorrents moved to `limetorrents.fun` (`7f8fc91`), and a
Bittorrent test that cancelled before the rubbish it tests had arrived — one run in twenty-four under load —
now waits for it (32 of 32 under load).

## S13-18 · A finished download is moved, and a skipped encode does not hang

**The owner's report of 16 September 2026**: "er wordt dan helemaal niks verplaatst" — South Park S15E12
CtrlHD finished at 16:14, the Downloads page said finished, and the release stayed whole in
`D:\torrent-downloads`.

**What the evidence showed.** Staging copied 1.3 GB byte by byte between two folders on D: and the episode
appeared in the intake folder at 16:49. The download could not be deleted afterwards, because the client
keeps every file of a torrent open for as long as it holds it, finished or not. The server's
`VideoEncodeJob` skipped the encode — every output already existed, filed under S00E12 (media-server #38)
— and publishes no event for a skip, so the grab waited for ever and kept its torrent. And the episode was
only searched for because its own row shows no file.

**As done.** `Transfers.StageAsync` lets go of a torrent that is not seeding before staging, and clears
what is left of the release once every video is staged. `Stager` moves the download to the part name and
renames it into place, copying only where the move is refused (a seeding torrent), refuses a download of
the wrong length before anything happens to it, and puts a moved file back if the rename fails.
`FinishAsync` reads a file named for the episode when the server has said the encode finished or has said
nothing. `MissingRefresh` and `ShowFacts` count an episode whose file is in the library under its own name
as present. Specs: `run.md` § When a download finishes, `show-list.md`. Tests:
`AFinishedDownloadIsMovedOutOfTheDownloadFolderWhole` (the client holds the files as `TorrentDisk` does),
`ADownloadStillSeedingIsCopiedAndLeftWithTheClient` (sabotaged: caught),
`AnEncodeTheServerSkippedWithoutAWordIsDoneOnceTheLibraryHasItUnderItsName`,
`OnOneDiskAStagedFileIsMovedRatherThanCopied`, `AnEpisodeWhoseFileTheServerFiledUnderAnotherIsNotMissing`,
`AnEpisodeWhoseFileIsFiledUnderAnotherIsNotCountedMissing`.

## S13-19 · What S13-18 left open, found by reading it again

**The owner's question of 17 September 2026** — "Zeker ben je ervan dat alles wat je gemaakt hebt
klopt?" — and the six things reading `S13-18` again turned up, fixed on the owner's word ("1 tot en met 6").

**As done.**

1. A moved download that could not be put back was discarded as a part-copy: the only copy. `Stager` now
   never discards a part that is the download.
2. Staging let go of a torrent before knowing whether anything would move, by removing it, which forgets
   its metadata. `ITorrentEngine.ReleaseAsync` lets go and keeps what the client knows; `Transfers` lets
   go only when a video was chosen, holds the torrent again when nothing moved, and leaves a pack of
   which part moved let go of (held again, the client would download the moved files a second time).
3. A partly moved pack's leftovers could not be named when its grab was done; with the metadata kept,
   `RemoveAsync` deletes them.
4. A dispatched grab whose staged file had gone waited for ever. It now fails once every episode not yet
   in the library has lost its file and no encode is said to be running — not on the first gone file of a
   pack, which would sweep the files its other encodes still need (1 September 2026).
5. "had written nothing to delete" was logged for a torrent whose files had already been moved; it came
   from the forgotten metadata and is gone with (2).
6. The overview read every show's files; it reads them only for a show with an aired gap.

Tests: `ATorrentLetGoOfIsStillKnownAndItsFilesAreDeletedLater`, `AMoveThatCannotFinishPutsTheDownloadBack`,
`AMovedDownloadThatCannotBePutBackIsNeverThrownAway` (Windows: a deny-create rule shuts the way back),
`ATorrentWithNothingToStageIsNotLetGoOf`, `ATorrentWhoseFilesCouldNotBeMovedIsHeldAgain`,
`APackOfWhichOnlyPartMovedIsNotHeldAgain`, `AFileThatGoesAfterItsEncodeWasAskedForIsLookedForAgain`,
`AFileThatGoesWhileTheServerSaysItsEncodeIsRunningIsStillWaitedOn`,
`APackWithOneFileGoneIsStillWaitedOnWhileAnotherIsThere`, `AShowWithNoAiredGapHasItsFilesLeftUnread`.
Six seen red before the fix; the guards, and the seeding rule again, sabotaged and caught.
`OneTickAsksForAShowsEpisodesOnceHoweverManyGrabsMentionIt` now puts its dispatched grab's file on disk.

## S13-12 · Released as v0.6.0

**Steps**

1. Only when everything is correct and the owner has approved it: the version goes to 0.6.0 in
   `Directory.Build.props`, `plugin.json` and `PluginIdentity`; the tag `v0.6.0` is pushed; the
   release workflow is watched to the end; the release is checked on Forgejo and GitHub with the same
   package, and `repository.json` names 0.6.0.

**Done when** v0.6.0 is on both forges and in the index.

## S13-24 · The two tests that end on a clock end on a fact

**Read first:** `tests/NoMercy.Plugin.TorrentDownloader.Tests/Hosting/ARunSaysItIsRunningTests.cs`,
`tests/NoMercy.Plugin.TorrentDownloader.Tests/Controllers/DownloadsControllerTests.cs`,
`src/NoMercy.Plugin.TorrentDownloader/Hosting/Clock.cs`.

**What was measured.** Over five full runs on 22 September 2026 two tests each failed once and passed
in every other run. Neither is about what it failed on, and the plugin is right in both:

1. `StopPressedTheMomentRunWasPressedStopsThatRun` ends on the status bar saying "stopped at".
   `RunEnd.Stopped` is written only where the cycle sees the cancellation
   (`TorrentDownloaderPlugin.cs:1373`); over the empty test library a run can be over before Stop
   reaches it, and then it ended "Finished". Proven by putting 250 ms between Run and Stop: the bar
   says "last run finished at". The sister test twelve lines above already accepts either word.
2. `SearchingAnEpisodeItIsTrackingStartsAndDoesNotBelongToTheCaller` ends on `StartSearchAsync`
   answering "started", which it does not while a cycle is open. `Clock.NextAsync` reads when the
   cycle last finished; with no row it is `MinValue`, so the next cycle is already due and saving the
   folders winds the timer to nought. Proven: after `Settings.SaveAsync` the log says "the owner's
   cadence came round, so a cycle was started", `Running` is true and the search answers "unknown".
   Its neighbour `SearchingAnEpisodeThisPluginIsNotTrackingSaysSo` expects "unknown", which is also
   what an open cycle answers, so it can pass for the wrong reason.

**Steps**

1. `ARunSaysItIsRunningTests.StopPressedTheMomentRunWasPressedStopsThatRun` keeps what the product
   really promises and what the fault of 11 September 2026 was: Stop pressed the instant after Run is
   accepted rather than refused, the run ends, and the bar then says how it ended — never "never run".
   Which of the two words it is belongs to the race, so both are accepted, as the sister test does.
   The wording of a stopped run stays covered by `ActivityViewTests`, which draws one.
2. `DownloadsControllerTests` writes down one fact before it configures the plugin: the cycle finished
   a moment ago, through `CadenceRepository.RecordFinishedAsync` over its own `Store`. Then nothing is
   due, no cycle starts, and the search test measures the search. The same precondition goes to
   `SearchingAnEpisodeThisPluginIsNotTrackingSaysSo`, which must answer "unknown" because the episode
   is unknown, not because a cycle happened to be open.
3. Nothing in `src/` changes. Both faults are in what the tests lean on.

**Tests.** The three changed tests, each seen to fail with its guard taken out of the plugin: Stop
refused on a run that has not reached its search; `_running.Busy` gone from `StartSearchAsync`; the
refusal of an untracked episode gone.

**Done when** the three are green with the guards back, `dotnet build -c Release -warnaserror`,
`dotnet test` and `dotnet format --verify-no-changes` are clean, and the whole suite has been run five
times over without a failure — these two fail only under load, so one green run proves nothing.

**As done.** The three tests changed and nothing in `src/`. Four sabotages, each seen to fail the test
it belongs to: Stop knowing a run only once its search holds a token (the fault of 11 September 2026),
the search never started for a tracked episode, the refusal of an untracked episode deleted, and the end
of a run never written down. The build, the format check and five full runs of the suite are clean:
1,374 tests a run, 22 September 2026.

## S14 · The seven GitHub issues of 13 October 2026

Fill84/nomercy-torrent-plugin#1 to #7, filed by Stoney on 13 October 2026. The owner's word of
14 October 2026: fix them. The owner's choices that day: Debug and Trace lines go to a log file of the
plugin's own, a media-server issue asks for `xvfb` in the server's Docker images, and each GitHub issue
is closed with a comment naming its commit once its slice is pushed. Two of the issues reverse earlier
decisions of the owner's — #1 the 15 September 2026 rule that a pack is not searched for, #2 the
12 September 2026 rule that there is no seeder gate — and the owner's word to fix them is the decision
to reverse them.

**Facts read off the media server's `dev` on 14 October 2026**, so they are not looked for again:

- `PluginViewRequest.Query` carries the page request's query (`PluginUiController.cs:272`, everything
  but `route` and `surface`). The web app's `PluginScreen.vue` asks for a view with only `route`,
  `surface` and `input`, so a query on the page's own address never reaches the plugin today. **A page
  state that has to survive reload and back goes in the path.**
- The SDK has no tab component and no sort, filter or paging field on a table (media-server #593 asks
  for them, open).
- The server's minimum log level is Information for every category, plugins included
  (`WebHostFactory.cs:37`), and a plugin cannot change it. Out of process the plugin's logger is a plain
  console logger at Information (`RemotePluginContext.cs:75`). Plugins run in-process by default.
- The server stopped code-scanning plugins at load and install on 8 October 2026 (`d9afd5bd3`);
  `System.Diagnostics.Process` is an analyzer warning (`NMP0004`) and `IPluginProcess.SpawnAsync` exists.
  `IPluginBrowser` exists only as an interface that every host refuses.
- No server Dockerfile installs `xvfb` or a browser. The runtime images work in `/app`.

Order: the two faults first (#3, #6), then the log level, which every later slice uses (#7), then #2,
#1, and the pages last — tabs (#4) before sort and filter (#5), so that a page shows one table at a time
and an unscoped `sort` has one table to mean.

## S14-01 · A finished download always reaches the intake folder (#3)

**Read first:** `docs/specs/run.md` § When a download finishes, `docs/06-torrent-client.md` § around
line 370, `TorrentDownloaderPlugin.cs` `TransfersGuardedAsync` / `StartTransfers` /
`ArmEncodeCheckAsync`, `Hosting/Transfers.cs` `TickAsync` and `StageAsync`, `Hosting/Stager.cs`.

**What reading the code found.** Two ways a finished download stays in the incomplete folder:

1. **A lost wake-up.** `TransfersGuardedAsync` sets `_transfersAgain` only *after* `TryEnter` failed.
   If the running pass reads the flag in its `while`, leaves the guard and reads it again before the
   refused caller writes it, the flag is set with nobody left to act on it. The `Completed` event that
   lost the race is never repeated.
2. **No second look.** A pass runs only on an event: a completion, a give-up, a grab, a start, or the
   one-minute timer that exists only while a grab waits on an encode. A finished download whose staging
   did not happen on the pass its completion started — a file still held, a refused move, an exception
   swallowed per torrent — is never looked at again until something unrelated happens.

**Steps**

1. Tests (red first) for both: a completion that arrives while a pass is finishing is staged; a finished
   download whose first staging attempt fails is staged by a later pass without any new event.
2. Mark the wish for another pass before trying the guard, so the holder's last read after leaving
   always sees it.
3. A transfers pass runs at the start of every cycle as well (the cadence is the safety net), and the
   one-minute timer is armed while any grab is waiting on an encode **or** a finished download is still
   not staged.
4. Every failed move or copy logs a Warning naming the path and the reason. A pass that fails logs it
   the same way.
5. Cross-volume: a test proves a finished download reaches the intake folder on the same volume (a move)
   and on another volume (a copy). On Linux a second file system is at hand (`/dev/shm` is `tmpfs`); on
   Windows the copy path is reached the way the existing seeding-copy test reaches it. Whatever proves
   the second volume for real is what is used; a test that only proves a branch is taken is not enough.
6. `docs/specs/run.md` says a pass runs at every cycle's start and every minute while a finished
   download waits to be staged.

**Done when** the tests are green and were red, the gates are clean, and #3 is closed with a comment.

## S14-02 · No Xvfb, no browser, one warning (#6)

**Read first:** `docs/07-solver.md`, `Solver/HiddenStages.cs`, `Solver/XvfbStage.cs`,
`Solver/Browser.cs`, `Hosting/ChallengeAwareFetch.cs`, `Views/SourcesView.cs`.

**The fault.** On a Linux host without `Xvfb` (the server's Docker images) `HiddenStages` still picks
the Xvfb stage, `XvfbStage` calls `Process.Start("Xvfb")`, and every search that needs the browser
fails with ".NET could not start 'Xvfb' with working directory /app".

**Steps**

1. Tests (red first): on Linux with no `Xvfb` on `PATH` the plugin cannot hide a browser and says why
   in plain words — "Xvfb is not installed, so sources behind a challenge are off."; the warning is
   logged once per plugin lifetime, not per search; a source that needs the browser is skipped and
   every other source still answers; the Sources page says which sources are off and why.
2. `HiddenStages` decides from the operating system **and** whether `Xvfb` is found on `PATH` (an
   executable file named `Xvfb` in one of `PATH`'s folders). The decision stays a pure function of its
   inputs so it is testable on Windows.
3. The macOS path that exists already is the model: no browser, gated sources skipped, a reason.
4. `docs/07-solver.md` gains the Linux-without-Xvfb row.
5. The process stays `System.Diagnostics.Process`. Moving to `IPluginProcess.SpawnAsync` needs a
   manifest capability the owner approves and binaries named in the manifest; it is not this slice.

**Outside this repository** (the owner's word of 14 October 2026): an issue on
NoMercy-Entertainment/nomercy-media-server asking for `xvfb` — and the libraries Chrome needs to run —
in the Docker images, saying why headless is not an answer (`docs/07-solver.md` § Headless is not used).

**Done when** the tests are green and were red, the gates are clean, the media-server issue is filed,
and #6 is closed with a comment.

## S14-03 · A log level the owner sets, and a log file that holds it (#7)

**Read first:** every `Log*` call in `src/` (count them by level first), `Configuration/Settings*.cs`,
`Views/SettingsView.cs`, `TorrentDownloaderPlugin.cs` where `Context.Logger` is handed out, and the
secrets rule in `CLAUDE.md`.

**What the owner chose** (14 October 2026): Debug and Trace go to a log file of the plugin's own,
because the server lets no plugin line below Information through.

**Steps**

1. Tests (red first): the level setting defaults to Information and offers Error, Warning, Information,
   Debug and Trace; a line below the chosen level is written nowhere; a line at or above it is written
   to the plugin's log file; a line at Information or above still goes to the server's logger as well; a
   change on the Settings page applies to the next line written, with no restart; a passkey or API key
   handed to a line never reaches the file.
2. One logger of the plugin's own wraps the server's: it filters by the setting, writes every line it
   lets through to `logs/torrent-downloader-<yyyy-MM-dd>.log` under the plugin's data folder (UTC date,
   one file a day, the newest seven kept), and passes Information and above on to the server. Every
   class that logs gets this logger instead of `Context.Logger`.
3. The setting sits under **Advanced** on the Settings page, with the log file's folder written under
   it so the owner knows where to look.
4. Every existing line gets the level that matches it — Error: the plugin cannot do its job; Warning:
   one item failed and the plugin goes on; Information: one line per step the owner sees (search, grab,
   complete, move); Debug: the decision behind each step; Trace: wire detail.
5. Debug lines where the issue names silence: DHT, peers, trackers, piece picking, the browser solver,
   the completion transfer. The BitTorrent project gets a logger where it has none.
6. `docs/04-domain.md` § Settings gains `LogLevel`; `docs/08-ui.md` § Settings names it.

**Done when** the tests are green and were red, the gates are clean, and #7 is closed with a comment.

## S14-04 · A copy nobody seeds is not started, and one that cannot finish is stopped (#2)

**Read first:** `docs/04-domain.md` § the seeder gate, `docs/specs/indexer-search.md` § The winner,
`docs/06-torrent-client.md` § the stall rule, `Core/Pipeline/IndexerRound.cs`,
`Bittorrent/Pieces/PiecePicker.cs` (`Availability`), `Bittorrent/Engine/TorrentRun.cs`,
`Hosting/BittorrentEngine.cs` (`GaveUp`), `Views/ActivityView.cs`, `Views/DownloadsView.cs`.

*Corrected while doing it, 14 October 2026:* `PiecePicker.Availability` does not count the connected
peers — the session adds a peer's pieces for one pick and takes them away again — so the count is
`TorrentSession.Holding`, read off the peers' own bitfields, at most once a minute while the session runs
(`docs/06-torrent-client.md` § Stalls). The seeder gate sits where the winner is
offered (`SearchCycle.TakeAsync`), not in `Winner.Order`, so its reason can be said.

**The rule, replacing the owner's of 12 September 2026:**

1. A merged torrent whose every result reports nought seeders is not offered to the client. A result
   with no seeder count is not nought. The next merged torrent in the same order is the winner instead,
   as when a winner's magnet cannot be read. When none is left, the episode is not grabbed, the
   Activity and History pages say "no seeders", and the episode is searched for again on the next run —
   which is how an episode that has only just aired gets its second chance.
2. A running torrent that is still missing a wanted piece no connected peer holds — swarm availability
   below one — for `StallMinutes` on end is stopped, its hash is refused like any failed download, the
   page says "cannot complete", and its episode is searched for again. The window is `StallMinutes`
   because a peer holding the missing piece may still turn up; with no peers at all the stall rule that
   exists already applies.

**Steps**

1. Tests (red first): nought seeders on every indexer is not started and the next copy is; a merged
   torrent with one indexer reporting seeders is started; nothing seeded at all leaves the episode for
   the next run with "no seeders"; a session whose wanted piece no peer holds for `StallMinutes` is
   stopped and refused with "cannot complete"; one where a peer with the piece arrives inside the window
   carries on. Rows from real captures; the swarm from the session tests' own peers.
2. The gate in the winner's choice, the availability watch in the client, the reasons on the pages.
3. `docs/04-domain.md`, `docs/specs/indexer-search.md` and `docs/06-torrent-client.md` state the new
   rule and the date it replaced the old one.

**Done when** the tests are green and were red, the gates are clean, and #2 is closed with a comment.

## S14-05 · A season with several gaps takes a pack (#1)

**Read first:** `docs/04-domain.md` § Season packs and the name table, `docs/specs/release-names.md`,
`docs/specs/indexer-search.md`, `docs/specs/run.md`, `Core/Pipeline/SearchCycle.cs`,
`Core/Pipeline/NameSources.cs`, `Core/Pipeline/IndexerRound.cs`, `Core/Naming/ReleaseName.cs`,
`Core/Pipeline/Recovery.cs` (`StoredDownload.Covers`), `Hosting/Transfers.cs` (`StageAsync`),
`Bittorrent/Metadata/TorrentMetadata.cs` (`PiecesOf`), and the staging of a torrent added by hand
(which already reads the episode from each file's name).

**The rule, replacing the owner's of 15 September 2026:**

1. When two or more aired episodes of one season of a show are being searched for, a pack of that
   season is looked for first: pack release names (`Show.S03.…`, no episode) from the feeds and from the
   name sources' search for `Show S03`, judged against the show's settings exactly as an episode's name
   is, and searched on the indexers exactly as an episode's name is.
2. A pack that gives a torrent wins over the season's single episodes, and its grab covers every
   episode of the season being searched for.
3. Once its metadata is in, the client downloads only the video files that name an episode being
   searched for; an episode with a file in the library is not downloaded again. An episode the pack
   turns out not to hold stays missing and is searched for singly.
4. No pack found, or only one episode of the season missing: the single episodes, as today.
5. A pack name is dated by the same rule as an episode name, against the latest episode of the season it
   would cover.

**Steps**

1. Tests (red first), on real captured feeds and indexer pages (capture new ones where none holds a
   pack; `tests/fixtures/dark-matter-s01-pack.txt` and the Classroom of the Elite batch exist): a season
   with several gaps takes the pack; a season with one gap takes the single episode; no pack found falls
   back to the singles; the pack's files already in the library are not downloaded; an episode the pack
   does not hold is searched for singly afterwards.
2. The pack search in the cycle, the pack's grab with all its episodes, the file selection after
   metadata, staging per file (it exists for batches added by hand).
3. `docs/04-domain.md` § Season packs and the name table, and `docs/specs/release-names.md`, state the
   new rule.

**Done when** the tests are green and were red, the gates are clean, and #1 is closed with a comment.

## S14-06 · A page with two or more tables shows them as tabs (#4)

**Read first:** `docs/08-ui.md`, `docs/specs/pages.md`, `Views/Pages.cs` (the navigation is already a
row of buttons that navigate), `Views/Ui.cs`, `Views/ActivityView.cs`, `Views/DownloadsView.cs`,
`Views/QueueView.cs`, `Views/OverviewView.cs`, `Controllers/PagesController.cs`, and
`EveryPageIsTheSameShellTests`.

**The pages.** Activity while a run is going (stages, now, notes — corrected on 15 October 2026: the
page has no sources or downloads table, which are `docs/08-ui.md`'s sketch and not the page), Queue
(looking, waiting to air) and the overview (one table per library). Downloads has one table and no
tabs (corrected the same day: it was listed here with two).

**Steps**

1. Tests (red first): each of those pages draws a row of tab buttons, one per table, labelled with the
   table's name and its row count where the count is known ("Looked for (12)"); only the chosen tab's
   table is drawn; the chosen tab is marked as the navigation marks its page; the tab is read from the
   path, so the same address draws the same tab; the first tab is drawn when the path names none or one
   that does not exist.
2. The tab goes in the path, not the query: the web app forwards only the path (see § S14 facts). Each
   page gains a route with the tab in it (for example `/queue/waiting`), declared in `Pages.Routes`, and
   the plugin's own navigation still marks the page. The overview's tabs are its libraries and use the
   library routes that exist.
3. Tabs are buttons in a row, as the navigation is, so they are focusable on TV and the D-pad moves along
   them the way it moves along the navigation.
4. `docs/specs/pages.md` (the Queue's two half-height lists become two tabs) and `docs/08-ui.md` state it.

**Done when** the tests are green and were red, the gates are clean, and #4 is closed with a comment.

## S14-07 · Every table answers sort, filter and paging (#5)

**Read first:** media-server #593, the views of every table, `PluginViewRequest` in the SDK the plugin
builds against (it carries `Query`), `Controllers/PagesController.cs`.

**The plugin side of #593.** The contract has no fields yet; the query reaches the plugin already.

**Steps**

1. Tests per table (red first): `sort=<column key>&order=asc|desc` sorts; `filter=<text>` keeps the rows
   whose shown text contains it, case set aside; `page` and `pageSize` give that page, after sorting and
   filtering, with the total of matching rows said; page 2 after a sort continues page 1's order; an
   unknown sort key, an order that is neither, or a page past the end falls back to the default order or
   the last page and never fails.
2. The keys are #593's words: `sort`, `order`, `filter`, `page`, `pageSize`. A page shows one table at a
   time after S14-06, so the keys apply to the table shown. The plugin's own paging in the path (the
   overview's library pages) keeps working; a query page wins over it when both are given.
3. Once #593 lands the contract fields are used; until then nothing on the page changes for a client
   that sends no query.
4. `docs/specs/pages.md` states it.

**Done when** the tests are green and were red, the gates are clean, and #5 is closed with a comment
that says the client side waits on #593.

## S15 · 0.8.1: only real releases, and nothing that scrolls sideways

What the owner saw on beast-unit on 15 October 2026, the day 0.8.0 was released: the Sources table
scrolled sideways, Torrentz2's domain no longer exists, and South Park S29E03 was downloaded as
`South Park S29E03 1080p HDTV DD 2.0 x264-ViETNAM` — a non-scene capture with the intro missing — when
PreDB and srrDB knew no release of it at all. The owner's word that day: **nothing is downloaded that is
not a release on the sources, except anime**, and a wrong episode the plugin already delivered is put
right **automatically**, with nothing for the owner to do. **Nothing of S15 is tagged before the owner
has seen it on beast-unit (`S15-05`).**

Facts read that day, so they are not looked for again:

- The five TorrentGalaxy "WEB" torrents grabbed for S29E03 on 14 October 2026 (MeGusta, CAKES, FLUX) held
  no video and were refused; the ViETNAM one came from TorrentBay through the "When no release name
  gives a torrent" search that `S13-17` added on 16 September 2026.
- `IPluginLibraryWriter` (SDK 12.1, implemented by the server in process and out of process) has
  `RecycleAsync`, documented as what "a quality upgrade that replaces an episode should call". It is an
  elevated capability, jailed to the libraries the owner grants: after the update the plugin loads
  disabled until the owner approves it once more.
- `IPluginEncoder.EncodeAsync` has no overwrite option, and the server skips an encode whose outputs
  exist (media-server #38), so the old episode has to be gone before the new encode is asked for.

## S15-01 · Torrentz2 is gone

**As done** (`b54ef94`): its catalogue entry, manifest host, reader, captures and reader tests are
removed; ten indexers ship; the date-rule test uses 1337x's Silo page; a `config.json` naming Torrentz2
as switched off still loads.

## S15-02 · No table scrolls sideways

**Read first:** `docs/08-ui.md`, `docs/specs/pages.md`, `Views/TableRows.cs`, `Views/SourcesView.cs`,
`Views/DownloadsView.cs` (History), `Views/ActivityView.cs` (notes); read `../nomercy-app-web`'s
`PluginTable` only to confirm that a cell does not wrap.

**Steps**

1. Tests (red first): a free-text cell longer than the cap shows its first sentence cut at a word with
   "…", and the whole text stands under the table as a line of its own, in table order; a short text is
   unchanged and has no line under the table; `filter` still finds a row by a word only in the whole
   text. For Sources `refusal`, History `detail` and Activity notes, with texts the plugin really
   produces.
2. One helper for every such cell. The URL in a refusal is never in the cell.
3. `docs/08-ui.md` and `docs/specs/pages.md` say it.

## S15-03 · A show downloads only a release the sources name

**Read first:** `docs/specs/release-names.md`, `docs/specs/indexer-search.md` § When no release name gives
a torrent, `docs/specs/run.md`, `Core/Pipeline/SearchCycle.cs`, `Core/Pipeline/IndexerRound.cs`
(`AskForEpisodeAsync`), `SPRINTS.md` § S13-17.

**The rule, replacing `S13-17` (16 September 2026):** for a show, the indexers are asked only for release
names a name source gave. When none gives a torrent, nothing is downloaded and the episode is searched
for again on the next run. For an anime the search by show and episode stays, because fansubs are the
real releases and no name source lists them.

**Steps**

1. Tests (red first), on the captures `ByShowAndEpisodeTests` uses: a show whose names give no torrent
   downloads nothing and says why on the Activity page; an anime in the same position is still asked of
   the indexers by show and episode.
2. Remove the path for shows; keep it for anime. Nothing dormant.
3. Specs and `docs/04-domain.md` state the rule; **Decisions** records the reversal.

**As done.** `SearchCycle.ByEpisodeToo` is true for an anime alone: a show with no name that meets its
settings is asked of no indexer and says "no name source gave a release name for it, so nothing is
downloaded until one does"; a show whose names give no torrent says "no indexer listed a torrent for any of
its release names". `IndexerRound.AskForEpisodeAsync` is reached for an anime only. Tests on pages captured
on 15 October 2026 between 11:17 and 11:32 UTC: `OnlyANamedReleaseTests` (South Park S29E03 before 06:00,
red on the old code, which took ViETNAM's torrent; after 06:00, CAKES's `70AFDB53…` taken; Solo Leveling by
show and episode on Nyaa), `ByShowAndEpisodeTests` rewritten on its own captures and the new Solo Leveling
ones (the date rules held on the round), four `SearchCycleTests` back to "no name, no indexer", and
`NoSeedersTests` reaching the seeder gate through the release names. The cycle's red test for anime alone
could not be red first: the anime path was already there; it was shown to fail with the path taken out.

## S15-04 · A wrong episode the plugin delivered is replaced on its own

**Not in 0.8.1** (the owner, 15 October 2026). It is built on `feat/replace-delivered`, and it waits for
media-server #599 and #600. `PROGRESS.md` § Current lists what is still to fix on that branch.

**Read first:** `Hosting/Transfers.cs`, `Hosting/Stager.cs`, `Storage/GrabRepository.cs`,
`Core/Pipeline/MissingRefresh.cs`, `Core/Pipeline/SearchCycle.cs`, `IPluginLibraryWriter` and the
capability that grants it in the SDK the plugin builds against, `plugin.json`, `docs/specs/run.md` § What
the plugin deletes.

**The rule (the owner, 15 October 2026):**

1. A grab records whether its release is a name a name source gave. A done grab for a show whose release
   is not such a name marks its episode **to be replaced**. Grabs from before this version are checked
   once against the name sources' search; a release they do not name marks its episode the same way.
   Anime is never marked.
2. An episode to be replaced is searched for by release name like a missing one, and only by name.
3. Once its new release has downloaded whole and its video is staged, the files of the old episode that
   the plugin's own grab caused — the encoded episode in the library — go to the server's recycle area
   through `IPluginLibraryWriter.RecycleAsync`, and then the encode is asked for. Nothing the plugin did
   not deliver is touched, and nothing is deleted outright.
4. Where the library is not granted, or recycling is refused, the new video waits in the intake folder and
   the page says why, once; nothing is encoded over the old.
5. `plugin.json` asks for the capability; the release notes say the plugin must be approved once more.

**Steps**

1. Tests (red first) for each numbered rule, including: an episode the owner put in the library is never
   recycled; a failed download leaves the old episode in place; anime is never marked.
2. Build it; `docs/specs/run.md` § What the plugin deletes and § When a download finishes state it.

## S15-05 · Seen on beast-unit, then 0.8.1

**Steps**

1. Build the package, ask the owner to stop the server, put it on beast-unit, ask the owner to start it
   and approve the plugin once more, and walk through Sources, History, Activity and South Park S29E03
   with the owner. Fix what they find.
2. Only on the owner's approval: the version goes to 0.8.1, the tag is pushed, the release workflow is
   watched, both forges carry the same package, `repository.json` names 0.8.1, and the
   `nomercy-plugins` catalogue workflow is started so the catalogue shows it at once.

## S16 · Through the SDK: what the marketplace scan refuses (media-server #476)

Stoney filed media-server #476 on our name: the marketplace's code scan (`PluginCodeScanner`, media-server
`dev`) refuses this plugin for P/Invoke, `Process`, reflection and the libraries it ships. The server
stopped scanning at load and install on 8 October 2026 (media-server #504, `d9afd5bd3`), so the plugin
loads; the marketplace refuses it. Before 1.0 the rule is security over compatibility: no allowlist, the
plugin changes. **The owner's word, 15 October 2026:** solve all of it; the challenge solver stays; what
the media server must provide is asked for as an issue there, never changed there by us.

**Facts read off media-server `dev` on 15 October 2026**, so they are not looked for again:

- The rule list is `src/NoMercy.Plugins/Verification/PluginCodeScanner.cs`: banned namespaces
  `System.Reflection.` (but `*Attribute` and `AssemblyName`), `System.Runtime.InteropServices.` (but
  `*Attribute` and the compiler-emitted `MemoryMarshal`/`CollectionsMarshal` span helpers),
  `System.Runtime.Loader`, `Microsoft.CSharp.RuntimeBinder`; banned types `System.AppDomain`,
  `System.Activator`, `System.Diagnostics.Process`, `System.Diagnostics.ProcessStartInfo`; banned members
  `Type::GetType`, `Environment::Exit`, `Environment::FailFast`, `Delegate::DynamicInvoke`,
  `LambdaExpression::Compile`, ``Expression`1::Compile``; `MemberInfo` only for `get_Name`; any P/Invoke
  or native method; pointers in fields, signatures or locals; `calli`; an image that is not IL only. Every
  file in the plugin folder that is a PE image is scanned, except a shared assembly under its own name.
- `IPluginContext.Storage.OpenDatabaseAsync(name)` is wired in process (`PluginContextFactory.HostStorage`)
  since server 0.1.526; beast-unit runs 0.1.575. It opens `plugins/data/<plugin id>/<name>.sqlite` on one
  `SqliteConnection` with no lock, keeps its count of applied migrations in `__nomercy_plugin_schema
  (applied INTEGER)` — `MigrateAsync(statements)` runs `statements[MAX(applied)..]`, one transaction each,
  and inserts `index + 1` — and offers no transaction to the plugin. Out of process
  (`RemoteStorage.OpenDatabaseAsync`) it refuses "not yet".
- `IPluginContext.Browser` is refused by every host. `IPluginBrowserPage` has `GotoAsync`, `WaitForAsync`,
  `ContentAsync`, `CookiesAsync`; `PluginBrowserOptions` has `Timeout`, `UserAgent`, `Referer`, `Locale`.
- `PuppeteerSharp` brings `WebDriverBiDi` and `Microsoft.IO.RecyclableMemoryStream`.

Order: the check first, so every later slice proves what it removed; then what is ours alone; then the
database, which carries the owner's data; the browser last, because it waits on the media server.

## S16-01 · The marketplace scan, run on every build

**Read first:** this sprint's facts, `PluginCodeScanner.cs` and `CodeScanVerificationStage.cs` on
media-server `dev` (read only), `.forgejo/workflows/build.yml` for the folder that is packed.

**Steps**

1. A test helper `MarketplaceScan` in `tests/NoMercy.Plugin.TorrentDownloader.Tests/Scan/`, written here
   with `System.Reflection.Metadata` from the rule list above, answers one finding per line in the
   server's words (`<file>: references banned type System.Diagnostics.Process`).
2. Tests (red first), each on a small assembly compiled in the test from source: a P/Invoke is found;
   `Process` is found; `ex.GetType().Name` is not; a collection expression into a span is not.
3. `TheMarketplaceScanTests`: the plugin's build output gives exactly the findings in
   `Scan/expected-findings.txt`. A new finding fails it; a finding that went away fails it too, so the list
   can only shrink by being edited. Red first with an empty list.

**Done when** the tests are green and were red, and the list holds what #476 lists.

**As done** (15 October 2026): `Scan/MarketplaceScan.cs`, seven rule tests on assemblies compiled with
Roslyn (`Scan/CompiledAssembly.cs`; the two "is not a finding" tests were seen to fail with their
exemption taken out), and `TheMarketplaceScanTests` over `src/…/bin/<configuration>/net10.0`, red on an
empty list. The 330 findings it lists hold, file by file, the counts #476 gives (21, 1, 11, 12, 246, 1,
1, 1, 1, 24, 11). A pointer local is only kept by the optimiser when it is used in a loop, so the sample
walks a fixed array.

## S16-02 · Files without `DeviceIoControl`

**Read first:** `docs/06-torrent-client.md` § around line 172, `Bittorrent/Pieces/TorrentDisk.cs`.

**Steps**

1. Measure on Windows (NTFS) with a throwaway program, not a test (a timing that asserts nothing is not
   a test): a 4 GiB file written in random piece order, sparse and not sparse — what is reserved at
   once, wall time, the slowest piece. On NTFS a write past the valid data length zero-fills the gap.
2. The numbers go under **Decisions**. When the run without the flag is no slower in a way a download
   would notice: remove `DeviceIoControl`, and the spec says files are created at full size. When it is:
   the flag becomes an SDK capability request on the media server, and the call stays until it ships.
3. `expected-findings.txt` loses `Sparse.DeviceIoControl`.

**As done** (15 October 2026): without the flag a 4 GiB download reserves all 4 GiB at once, takes about
twice as long, and stalls single writes for 13 s (HDD) and 33 s (SSD); numbers under **Decisions**. The
call stays; media-server #602 asks for it in the SDK, and its line stays in `expected-findings.txt` until
that ships. #602 shipped it on `IPluginStorageScope` only (ABI 12.3), which cannot reach the incomplete
folder — a real local path, not a scope — so #609 asks for it on a local path.

## S16-03 · Migrations and sources read without reflection

**Read first:** `Storage/Store.cs`, `Configuration/CatalogueLoader.cs`, `docs/01-plugin.md` § the folders.

`sources.json` and `Storage/Migrations/*.sql` stay the files people edit and tools read. The build turns
them into code: an MSBuild step writes `ShippedSources.g.cs` (the catalogue as a raw string) and
`ShippedMigrations.g.cs` (the migrations in number order) into `obj/`, so nothing looks for its own folder.

**Steps**

1. Tests (red first): the catalogue loads with no `sources.json` beside the assembly and has at least
   `CatalogueLoader.Fewest` sources; the migrations come out in number order, seventeen of them, each the
   text of its file; a migration file whose name does not start with a number fails the build.
2. `CatalogueLoader` and `Store` read the generated code; `sources.json` no longer travels;
   `docs/01-plugin.md` says so (§ the folders, § files that travel).
3. `typeof(...).Assembly` is gone from `Store` and `CatalogueLoader` (`UnobservedContexts` keeps one until
   S16-06).

**As done** (15 October 2026): the `WriteShippedFiles` step in the plugin's project file writes
`obj/…/ShippedFiles.g.cs` (`ShippedFiles.Catalogue`, `ShippedFiles.Migrations`), escaped so MSBuild does
not split the SQL at its semicolons. `CatalogueLoader.Load()` reads it and `Read(json)` parses any
catalogue (the tools read the repository's file through it); `AssemblyFolder` is gone. Tests:
`TheCatalogueTravelsInsideTheAssemblyTests` (a copy of the DLL alone in an empty folder, red at "knows 0
sources"), `TheShippedFilesTests` (`MarketplaceScan.ReachedFrom`, red on `GetManifestResourceNames`,
`GetManifestResourceStream` and `get_Location`). The plan's two other tests were not written: a
migration without a number still throws at run time (`Store.NumberOf`), as before, rather than failing
the build, and the existing `StoreTests` already run all seventeen migrations against the documented
schema. `AssemblyFolderTests` and the missing-catalogue test are gone with the folder they tested;
`build.yml` no longer looks for `sources.json` in the package.

## S16-04 · The database is the SDK's, and every row comes along

**Read first:** this sprint's facts, `Storage/*.cs`, `TorrentDownloaderPlugin.cs` (`DatabaseAsync`),
`docs/09-host-contract.md`.

**Steps**

1. A test double `HostShapedDatabase` implements `IPluginDatabase` over one `SqliteConnection` exactly as
   the host's `PluginDatabase` does (the facts above); `docs/09-host-contract.md` names those facts with
   the server file they were read from.
2. Tests (red first), on a database written by the 0.8.1 migrations with rows in every table: the carry-over
   renames `torrent-downloader.db` (and its `-wal`; `-shm` is deleted) to `torrent-downloader.sqlite`, sets
   `__nomercy_plugin_schema` to the old `user_version`, and every row reads back the same; `MigrateAsync`
   then applies nothing twice and a new eighteenth migration once; a fresh install gets all seventeen; a
   file that cannot be moved (held open) leaves both files untouched, the plugin says "restart the server
   to finish the update", and no new empty database is made; two writers at once do not interleave; a
   write that throws half way leaves nothing of itself.
3. `Store` holds one `IPluginDatabase` behind one gate. A write that needs several statements runs
   `BEGIN IMMEDIATE` … `COMMIT` (or `ROLLBACK`) inside the gate. `PRAGMA foreign_keys=ON` and
   `journal_mode=WAL` are set once on open.
4. Every repository reads rows as `IReadOnlyDictionary<string, object?>`; `Microsoft.Data.Sqlite` leaves
   the plugin's references (the tests keep it for the double and the 0.8.1 fixture).
5. `expected-findings.txt` loses `Microsoft.Data.Sqlite.dll`, `SQLitePCLRaw.*` and the three `e_sqlite3.dll`.

**As done** (15 October 2026): `Store` over the host's `IPluginDatabase` (gate, `TransactionAsync`,
carry-over, the other-file refusal, the host's count started at `user_version`, the 1 … N check),
`StoredRow`, every repository on it, `Microsoft.Data.Sqlite` out of the plugin. `TheDatabaseIsTheSdksTests`
on `OldDatabase` (a database written by the repository's own migration files the way 0.8.1 wrote it, one
known row per table, and a second shape with the rows only in `-wal`): eight red on a naive store, green
after; each rule — the `-wal` move, the count, the gate, the rollback, the other-file refusal — was taken
out once and its test went red. `StoreTests` now go back in the host's count rather than in
`user_version`; "prepared once" became "opened once". 272 lines left `expected-findings.txt` (58 remain).
The held-open test runs on Windows only: Linux moves an open file, so there is nothing to refuse there.
Docs: `docs/09-host-contract.md` § The database.

## S16-05 · The browser the solver needs, asked of the media server

An issue on NoMercy-Entertainment/nomercy-media-server, linking #476 and #597, asking for
`IPluginContext.Browser` on the in-process host with what `docs/07-solver.md` measured and `IBrowserTab`
uses: a real browser in a window nobody sees (headless does not pass a managed challenge); reload; the
document's content type; whether the body is there yet; a fetch from inside the page that answers the
body; the user agent the page presents; the cookies; the page surviving its own navigation; one browser
per plugin, killed with the plugin; and a way to ask whether a browser is available here, with the reason
when it is not. Also asked: `OpenDatabaseAsync` out of process.

**Done when** the issue is filed and linked from #476 and from **Blocked**.

**As done** (15 October 2026): media-server #601; #476 carries the plan in a comment.

## S16-08 · Files made sparse by the host

**Read first:** `S16-02`, `IPluginStorage.MarkSparseAsync(localPath)` on media-server `dev` (#609, ABI
12.4), `Pieces/TorrentDisk.cs`, `Hosting/BittorrentEngine.cs`.

**As done** (16 October 2026): `TorrentDisk` takes a `Func<string, bool>` and calls it on each new file
before its length is set; `TorrentRun` and `BittorrentEngine` hand it down; the shell's `HostSparse` makes
it from `Context.Storage.MarkSparseAsync` and answers false where the host refuses. `Sparse` and its
`DeviceIoControl` are gone, so the BitTorrent assembly has no finding left. `plugin.json` asks for 12.4,
because the SDK assembly is the host's: an older server would load the plugin and throw
`MissingMethodException` at the first download. Tests: `PieceTests` (sparse through a marker, marked
while still empty — red with the mark after the length —, full size when it cannot be marked),
`HostSparseTests`, `ClientAcceptanceTests` (a real download's files are sparse, red when `TorrentRun` drops
the marker), `ManifestTests.TheManifestAsksForEveryContractMemberThePluginCalls` (red at 12.0). The one
plugin line that hands `HostSparse` to the engine has no test of its own: no test drives a whole plugin
download (the same gap as **Known** item 3 under `S14`). The contract is packed at 12.5 from `dev`.

## S16-06 · The solver on `IPluginBrowser`

**Waited on** the S16-05 issue: media-server #601 closed on 16 October 2026 with PR #610 (`7a0b061e3`,
"browser host for plugins") merged on `dev`; the contract is repacked at 12.5 from `dev` on 20 October,
because the 12.5 packed on 16 October predated the merge and had none of the page's members.

**Read first:** `docs/07-solver.md`; on media-server `dev` (read only) `src/NoMercy.PluginSdk.Abstractions/
Facades/IPluginBrowser.cs`, `IPluginBrowserPage.cs`, `PluginBrowserOptions.cs`, `PluginBrowserCookie.cs`,
`src/NoMercy.Plugins/Browser/PluginBrowser.cs`, `PluginBrowserPage.cs`, `HiddenChrome.cs`,
`src/NoMercy.Plugins/Capabilities/PluginCapabilityBroker.cs`; `Solver/IBrowserTab.cs`, `Solver/BrowserSolver.cs`,
`Hosting/Chain.cs`, `Views/SourcesView.cs`.

**Facts read off `dev` on 20 October 2026**, so they are not looked for again:

- `IPluginContext.Browser` is on the interface since 12.0 and throws `FacadeNotOnThisHost` by default; the
  in-process host wires it through `PluginBrowserRegistry` (one `PluginBrowser` per plugin). The page's
  members this solver needs — `ReloadAsync`, `ContentTypeAsync`, `IsReadableAsync`, `FetchTextAsync`,
  `UserAgentAsync`, `CookiesAsync` — arrived with `7a0b061e3` under 12.5 without an ABI bump of their own
  (`PluginAbi.Current` went to 12.5 the same day for the port check). `targetAbi` 12.5 is the nearest the
  manifest can say.
- `OpenAsync(url, options)` first asks the capability broker for `browser.headless`: the manifest must
  carry it in `capabilities.hooks` (`PluginCapabilityGuard.DeclaresHook` reads that list, case-insensitive)
  and the owner must have approved it, or the call throws `PluginRefusedException`. **Only there**: the
  facade is handed over regardless, and `IsAvailable` says nothing about the approval. Adding a hook widens
  the manifest (`HasWidened`), so the update loads disabled until the owner approves again — as
  `libraryWrite` did — and the broker approves per capability, so an owner can approve the update and still
  refuse the browser.
- A page may only go to, and fetch from, a host matching the manifest's `network.hosts` or a grant
  (`PluginBrowser.Allows`; `BrowserNavigationBlocked` otherwise), and the page's request interceptor aborts
  every subresource outside them too. The five gated hosts are in the manifest, and so is
  `challenges.cloudflare.com`, which the captured interstitial's CSP names for the challenge's own frame and
  script. `IsAvailable`/`UnavailableReason` come from `HiddenChrome.Availability()`: Windows or Linux,
  a Chrome at `NOMERCY_CHROME_PATH` or an installed one (`Program Files\Google\Chrome`, `/usr/bin/
  google-chrome`, `chromium`, `chromium-browser`), and on Linux `Xvfb` and `setsid` on `PATH`. **The host
  does not download a Chrome**; the plugin used to. The owner's server needs one installed.
- The host starts Chrome on the first page and stops it when the last page is disposed; the profile is a
  fresh temporary folder per start, so cookies live only as long as a page of the run does. Navigation is
  `DOMContentLoaded` with `options.Timeout` (30 s default); a read during a navigation answers empty or
  false rather than throwing.

**Steps**

1. `FakePluginContext` takes an `IPluginBrowser` (`Hidden`), refusing as a host without one when none is
   given; `FakeBrowser`/`FakePage` in `TestSupport` answer `IsAvailable`, open pages and record what was
   asked. `HostTabsTests`, red first: a host's tab opens one page at its first navigation and reuses it for
   the next; two hosts open two pages; `CloseAllAsync` disposes every page; an unavailable browser answers
   no tab and `WhyNot` carries the host's reason followed by "so sources behind a challenge are off"; a
   refused facade does the same with the refusal's message; the clearance comes from the page's cookies
   and user agent.
2. `Solver/HostTabs` implements `IBrowserTabs` and `IBrowserTab` over `IPluginBrowser`: one page per host,
   kept for the run (`docs/07-solver.md` § The browser), opened lazily at `GoToAsync` with
   `PluginBrowserOptions`, disposed by `CloseAllAsync` — which is what lets the host stop Chrome between
   runs. `BrowserSolver` and `ChallengeAwareFetch` do not change.
3. `Chain` builds `HostTabs` over `context.Browser` and takes no `hiding`; `WhyNot` is the tabs'. The
   plugin loses `BrowserHiding`; the Sources page's "off" reason reads `Context.Browser` without starting
   one. The plugin-level tests of the browser being off (`TheBrowserIsOffWithoutXvfbTests`: the pass says
   why, the Sources page names the sources and the reason, the warning once) are rewritten against the fake
   browser as `TheBrowserIsOffWhenTheHostHasNoneTests`.
4. `Browser`, `BrowserInstall`, `DiesWithTheServer`, `HiddenStages`, `IHiddenStage`, `IdleBrowser`,
   `PuppeteerTabs`, `UnobservedContexts`, `WindowsDesktopStage`, `XvfbLookup`, `XvfbStage`, the
   `PuppeteerSharp` reference and their tests (`BrowserTests`, `DiesWithTheServerTests`,
   `PuppeteerSharpInternalsTests`, `TheBrowserIsClosedWhenItHasNothingToDoTests`,
   `TheBrowserOutlivesItsTabsTests`, `RecordingStages`) are removed.
5. `plugin.json`: `browser.headless` in `hooks`, `targetAbi` 12.5; `ManifestTests` names both (red first).
   `expected-findings.txt` keeps only its two comment lines; `TheMarketplaceScanTests` is red until step 4
   is whole.
6. `docs/07-solver.md` (the browser is the host's: § No window and § The browser), `docs/01-plugin.md`
   (§ What the server gives it, § Deploying: no driver travels), `docs/03-architecture.md`.
7. #476 is not closed here: the scan test proves the folder clean, and whether #476 is done is seen on
   beast-unit first (`S16-07`), where Chrome has to be installed for the solver to have a browser at all.

**As done** (20 October 2026): steps 1 to 6 as written; `HostTabsTests` (15), `TheBrowserIsOffWhenTheHost
HasNoneTests` (5), three `ManifestTests` red first. A fresh review of the whole change found what the
facade's source alone had not said, and each finding got its test before its fix: the host checks the
owner's approval at `OpenAsync`, not at `IsAvailable`, so a refusal is kept per run and forgotten at its
end (`ARefusedPageIsRememberedForTheRunAndForgottenWithIt`); the host's own twenty-second start timeout
throws a cancellation the caller never asked for, which would have ended the cycle as a Stop, so a tab
turns it into a `TimeoutException` (`ACancellationTheCallerDidNotAskForIsAPageThatDidNotLoad`); one page
that will not close no longer keeps the others open (`OnePageThatWillNotCloseDoesNotKeepTheOthersOpen`); a
tab from before the run's end opens nothing after it (`ATabFromBeforeTheCloseOpensNothingAfterIt`); and
the page's request interceptor would have aborted the challenge's own frame, so
`challenges.cloudflare.com` is in `network.hosts` (`TheManifestNamesTheHostAChallengeIsClearedThrough`).
The developer tools (`tools/DeveloperBrowser`, written by a second agent) launch a visible Chrome from
`_capture/browser` without the automation flag. Not verified here and left to `S16-07` on beast-unit:
whether a managed challenge clears through the host's interceptor at all, and whether Chrome is installed
there.

## S16-07 · Seen on beast-unit, then a version

Built as S15-05: the owner sees what changes, the carry-over is watched on beast-unit's own database,
and a version is released only on the owner's word.

**Read first:** `docs/releases/0.9.0.md` (the draft, 20 October 2026), `PROGRESS.md` § Facts "beast-unit
on 20 October 2026", the memory note on showing before release (no hand-copied build, no developer mode:
the server refuses both).

**Before anything here can be seen**, two things on beast-unit that are the owner's: the server to
0.1.584 or later (0.1.575 runs there; the browser's page and ABI 12.5 are in 0.1.584 onwards), and a
Chrome installed or `NOMERCY_CHROME_PATH` set, or the solver has no browser and every gated source is off.

**Steps**

1. The owner reads `docs/releases/0.9.0.md` and says the word, or says what is missing. The number is a
   proposal.
2. On the word: the version goes to 0.9.0 in `Directory.Build.props`, `PluginIdentity.cs` and
   `plugin.json` (one commit, as `85970f2` did for 0.8.1), the tag is pushed, the release workflow is
   watched, both forges carry the same package, `repository.json` names 0.9.0, and the `nomercy-plugins`
   catalogue workflow is started so the catalogue shows it at once.
3. The owner installs through the catalogue, approves the plugin once more (`browser.headless`,
   `libraryWrite`, the challenge host), grants the library, and walks through Sources (which sources are
   off and why, if Chrome is missing), the carry-over of 0.8.1's settings and downloads, History, Activity,
   and South Park S29E03's replacement. What they find is fixed in a slice of its own.
4. Only once a managed challenge has been seen to clear through the server's browser on beast-unit is
   media-server #476 closed, with a comment naming the version.

## S17 · The plugin finished: the replacement, and what is known to be wrong

The owner's word, 16 October 2026: carry on making the plugin finished and better. Media-server #599 and
#600 are closed (#599 released in 0.1.583), so `S15-04` is no longer blocked. It ships with S16, in the
one release that waits on media-server #601.

Order: the replacement first — it is the owner's open wish and the only thing that leaves a wrong episode
in the library — then the fault seen on beast-unit, then the known list of `S14`, in its own order.

## S17-01 · The replacement branch on today's master

**Read first:** `SPRINTS.md` § S15-04, `git log master..feat/replace-delivered`, `Storage/Store.cs`.

**Steps**

1. Rebase `feat/replace-delivered` onto master. Its storage writes move to the `Store` API (`QueryAsync`,
   `ExecuteAsync`, `TransactionAsync`, `StoredRow`); its tests to `TestStore.In` and the store's own calls;
   its migration is `018`, which the host's count runs after the seventeen.
2. Every test on the branch and on master is green, and `expected-findings.txt` gains nothing.

## S17-02 · The replacement, finished from its own check

**Read first:** `PROGRESS.md` § Current (the list under `S15-04`), the branch's `Replacement.cs`,
`Recycler.cs`, `Transfers.cs`, `DeliveredNames.cs`, `IPluginJobs` and `IPluginLibraryWriter` on
media-server `dev` (read only), media-server #599 and #600.

**Steps**, each with its test red first:

1. The `IPluginLibraryWriter` test double refuses an existing destination, as the server does.
2. A replacement closes only on proof — a new root playlist written after the recycling, or a new library
   file — never on "Finished" alone.
3. Only what the encoder writes is recycled (the root master, `.nomercy.json`, `chapters.vtt`, the sprite,
   `video_*`, `audio_*`, `subtitles`, `fonts`, `thumbs`, `metadata`); anything else in the folder stays.
4. Only a single-episode delivery or a real season pack is marked.
5. The check of old deliveries is capped per run, runs after the search, and is skipped on a hand-run.
6. A second replacement is refused while one for the same episode is open or done.
7. The failed-download test is seen red.

**Done when** all seven hold, the branch is merged into master, and `S15-04` is ticked.

**As done** (16 October 2026), each red first:

1. `RecordingLibraryWriter` moves a file to `.recycled/` beside it with `File.Move(…, overwrite: false)`, as
   the server's `PluginLibraryWriter` and `LocalStorageDriver` do. That showed the replacement stalling half
   way when a copy of the same name was already there (the fixture had one, of the master playlist), so the
   `Recycler` now checks every file first and moves none or all (`ASecondCopyInTheRecycleAreaMovesNothingAndSaysWhy`).
2. Closed only when the playlist the library names was written after `recycled_at`
   (`AReplacementIsDoneOnlyOnTheNewEncodeItself`); "finished" alone keeps it open.
3. Only the encoder's own files, read off its source: the master, `.nomercy.json`, `manifest.json`,
   `chapters.vtt`, `fonts.json`, `thumbs_*.webp`/`.vtt`, `video_*`, `audio_*`, `subtitles`, `fonts`. The plan's
   `metadata` and `thumbs` folders are not the encoder's; `manifest.json` and `fonts.json` were missing from it
   (`OnlyWhatTheEncoderWroteIsRecycled`).
4. One episode or `ReleaseName.IsSeasonPack` (`ADoubleEpisodeIsNeverToBeReplaced`,
   `ASeasonPackNoSourceNamesIsToBeReplacedEpisodeByEpisode`).
5. `DeliveredNames.PerRun` = 10, after the search inside the run (challenges still cleared), never on a
   hand-run (`AtMostSoManyDeliveriesAreCheckedInOneRun`; the wiring is on the `S17-04` list).
6. A delivery whose replacement is open or done marks nothing (`AnEpisodeWhoseReplacementIsUnderwayIsNotMarkedAgain`,
   `AReplacementThatFailedLetsTheEpisodeBeReplacedAgain`).
7. Seen red by staging an unfinished replacement (`Recovery.Plan`) and by letting an errored torrent past
   `Transfers.FailedAsync`.

A review of the whole branch before the merge found three more, each fixed red first: a run looked for a
season's pack at the season's first queued episode, which could be one to be replaced — the pack became
its outcome, carried its old delivery and never encoded, and the episode was not searched
(`ASeasonWhoseFirstEpisodeIsToBeReplacedTakesThePackForTheMissingOnes`, `AGrabThatCoversOtherEpisodesReplacesNothing`);
`recycled_at` is one per grab, so only a one-episode grab may replace; and the time window alone took an
encode the owner made by hand meanwhile, so a delivery is now done with its master playlist's write time
and length (`grabs.encoded`, in 018 since it never shipped) and recycled only while it still matches
(`AnEncodeMadeAfterThePluginsDeliveryIsNeverRecycled`).

## S17-03 · A plugin unloaded mid-cycle leaves nothing unobserved

**Read first:** `PROGRESS.md` § Current (Known, for the next version), `TorrentDownloaderPlugin.cs`
(`Dispose`, `CycleThroughAsync`).

A test that disposes the plugin while a cycle runs and sees no unobserved task exception, red first; then
the fix.

**As done** (16 October 2026): the stack on beast-unit was `CycleThroughAsync` reading `Lifetime`
(`_lifetime.Token`, which throws once the source is disposed) for `SettledAsync` after the run.
`APluginDisposedInTheMiddleOfARunEndsItWithoutAFault` holds the run on the library's episodes
(`FakeLibraryQuery.HoldEpisodes`, which only a run's refresh asks), disposes, then answers — red every time
with that same stack. Held on shows instead it held the transfers pass, and the run reached `SettledAsync`
while `Dispose` was still running: a cancelled task, which the server does not report — the fault was
timing. Fixed three ways: `Lifetime` is taken once in the constructor; closing a cycle after `Dispose`
ends quietly on a cancellation or a disposed object; and a run that meets something already disposed after
`Dispose` ends as stopped, not failed — the browser's tabs' semaphore logged "The search cycle stopped" at
Error on every such unload. The test fails only with both of the first two taken out; the third alone
turns it red through the Error line.

## S17-04 · The `S14` known list

**Read first:** `PROGRESS.md` § Current, the five items under `S14`.

One slice each, in that list's order — except the whole-run test, which is `S17-05`: rarest-first over every
peer's bitfield; `SettleTheLogAsync` checks and sets `_levelsChosen` in one step; (moved to `S17-05`) a test
that drives a whole plugin cycle through `OpenHashes` and the
`handedOver` pass (and the `HostSparse` hand-over of `S16-08`, and the old-delivery check of `S17-02`
running after the search and not on a hand-run); `PeerWelcomeTests` under parallel suites;
the disk-space check counts only the videos a pack fetches (done on the owner's choice B of 16 October
2026: the engine judges a pack on its wanted videos and refuses one that does not fit for six hours, not
for good — `PROGRESS.md` § Decisions); the overview builds
only the tab it draws (done, `bcd0f2d`); tab counts following the filter is dropped, since
`docs/specs/pages.md` says they are the tables' totals; and
`TorrentDownloaderPluginTests.OneCycleRunsEveryStepAndSaysWhenItFinished`, which failed once in four full
runs on 16 October 2026 ("the cycle stayed open with nothing in hand") and passed alone five times.
The mechanism, seen in the plugin's log on 20 October 2026 (`S17-05`): a plugin that has never run is due
the moment its folders are saved (`Clock.NextAsync` counts from `DateTimeOffset.MinValue`), so saving them
starts a cycle at once; the test's `RunCycleAsync` then arrives on an open cycle, is "added to that one",
and the search runs once more when the first finishes — two searches in one open cycle, the second over
nothing. `AWholeRunTests` records a cadence finish before saving the folders so only the test's own cycle
runs.

**As done** (20 October 2026): traced to its end in the code. `Saved` runs `StartUpAsync` on a thread-pool
thread, whose `WindAsync` reads the cadence table and, finding no finish, arms a timer of nought; the
timer's `Trigger` is one more hop. Against the test's own cycle that read and that hop can land in three
places: during the search, where the trigger is "added to that one" and the search runs once more inside
the task the test awaits (harmless); between the search and the close, where it opens a second search that
closes in its turn (harmless); or after the close has written its finish, where it starts a second cycle
and the test's last assertion finds the plugin running. The third is the failure seen, and it needs a loaded
machine to stretch the hops. The plugin is right to start a cycle when a never-run plugin is configured,
and a trigger during a search is right to search again — the owner pressing Run during a search wants a
fresh look — so the plugin is unchanged. The test now writes a cadence finish before saving the folders and
waits for a finish later than it; green five times running. `S17-04` is done.

## S17-05 · A whole plugin run, driven by a test

Split out of `S17-04` (its third item) on 16 October 2026: no test drives the plugin from its name sources
to a grab to the torrent client, because `FakePluginContext` gives no `HttpClient` and the plugin always
builds its real client. So these lines are wired and untested: `OpenHashes = openHashes`, the `handedOver`
pass, `markSparse: HostSparse.Through(...)` (`S16-08`), and the old-delivery check running after the search
and not on a hand-run (`S17-02`).

**Steps**

1. The plugin takes one `HttpMessageHandler` for the sites' client and the trackers' client
   (`TorrentDownloaderPlugin.Network`, set by a test and by nothing on a server), over a `FakeHttp` that
   answers by address: the captures of one name source and one indexer for one episode, and a tracker whose
   answer names a seeding engine (`RealSwarm`) on this machine, or nobody. Not the context's `HttpClient`,
   which the step first said: on the server that client rewrites the user agent and refuses hosts outside the
   manifest and the grants (`docs/01-plugin.md` § What the server gives it), so a plugin driven through it
   would not be the one that ships.
2. One test per line above, each red with that line taken out: a run grabs, the download is handed over and
   lands sparse; a second run does not take the open hash again; a delivery from before `named` was kept is
   asked about after the search and not on a run for one episode.

**As done** (20 October 2026): `AWholeRunTests`, five tests, PreDB.net and The Pirate Bay answering the
S29E03 captures of 15 October with the CAKES row's hash replaced by the test torrent's — the one edit, because
a swarm can only be for a torrent made here. Each was run with its line taken out: `handedOver` null, the
grab was never read as downloading; `markSparse` null, the file was not sparse; `OpenHashes` gone, the run took
the hand-added torrent again; the check moved before the search, the order flipped; the `only is null` guard
gone, the hand-run asked about the delivery. Three things the slice did not foresee. The client never
*answered* a `ut_metadata` request, so a magnet from the search chain could not be served by a seeding
instance of this client: `MetadataFromThisClientTests` was red at `FetchingMetadata` for the whole bound,
and `TorrentSession` now greets a peer that speaks BEP 10 and serves the info dictionary on a private
torrent (`docs/06-torrent-client.md` § Metadata). A never-run plugin is due the moment its folders are saved,
so the clock started a cycle that the test's own call joined and ran once more — the tests record a cadence
finish before saving (and this is `S17-04`'s cycle-test mechanism, below). The "second run" that must not
take the open hash is a torrent the owner added by hand, which is the shortest whole run through the same
line; the pack of `CycleOptions.OpenHashes`' remark needs a multi-file swarm the engine narrows, which
`RealSwarm` does not make.

## S18 · The challenge solved from the plugin, and the sources that had gone quiet

**The owner's word, 27 December 2026:** it is solved from the plugin, not asked of the server; the plugin
works again on every server, the owner's included; a release follows once it does.

**Facts read on 27 December 2026**, so they are not looked for again:

- beast-unit's own record (`torrent-downloader.sqlite`, `source_reports`): 1337x, EZTV, TorrentBay and
  SceneSource skipped for want of a Chrome; PreDB's feed and TorrentDownloads answering a challenge though
  the catalogue called them plain; TorrentGalaxy, LimeTorrents and The Pirate Bay answering nought rows.
  Names came from srrDB and PreDB.net only.
- The server's browser starts Chrome with `--remote-debugging-port=0`; `navigator.webdriver` is then true
  and no challenge clears. On a named port it clears. A Chrome on a named port writes no port file, and
  answers `GET /json/version` on that port with its WebSocket address.
- `--headless=new` does not clear a challenge. A real window placed off the screen does, and the taskbar
  shows a button for it.
- `IPluginContext.Process` is in the server since 21 September 2026: the manifest names `process.spawn`,
  the owner approves the capability, and a grant of kind `capability.process.spawn` holds the exact path of
  the file; `SpawnAsync` finds it by its file name. The server starts it with no shell, output redirected,
  and nothing around it. `IPluginGrants.RequestAsync` takes any kind.
- `https://www.scnsrc.me/wp-json/wp/v2/posts` answers a plain request, six times of six; with `_fields=`
  it was challenged three times of three. TorrentGalaxy's search answers a 374-byte page that sets
  `tgok=1` and reloads; sent that cookie it answers the listing.
- The contract floats on `12.*` and resolved 12.15.0, which put `HandleWithAccess` on the hub; the test
  project did not compile until `FakeHub` carried it.

## S18-01 · A Chrome of the plugin's own

**As done** (27 December 2026): `Solver/OwnChrome.cs`, `OwnChromeTabs.cs`, `DevTools/`, `ChromeGrant.cs`,
`ChallengeBrowser.cs`; `Chain` holds the composite; `plugin.json` names `process.spawn`. `BrowserSolver` is
unchanged. Tests against a scripted socket and a fake process, and then the shipped code against a real
Chrome (`docs/07-solver.md` § The shipped code against a real Chrome), which is what found the port file
the first build waited for. After the security read: no downloads, no clearance kept under another host,
the control channel only at `ws://127.0.0.1` on the port asked, an installed browser before the old copy.
On the owner's word the same day, any browser of the Chrome family: Chrome, Edge, Brave, Chromium, on
Windows, Linux and macOS; Chrome, Edge and Brave measured clearing. Not measured: Linux and macOS.

## S18-02 · Three sources read without a browser

**As done** (27 December 2026): kind `wp-posts` and `WpPostsReader` for SceneSource; a `cookie` on a
catalogue entry, sent by `ChallengeAwareFetch` in one header with a clearance; TorrentGalaxy's cookie page
is an `UnreadableAnswerException` with a sentence; TorrentDownloads is gated. Five captures of that day in
`tests/fixtures/`. `docs/05-sources.md`, `docs/10-known-failures.md` C8.

## S18-03 · The version, and seen on beast-unit

0.8.6. The update loads disabled until the owner approves it again (`process.spawn`), and the owner
approves one browser file (on beast-unit: Brave). **Done when** a run on beast-unit clears a challenge in
the plugin's own browser and a source behind one gives rows.

## S18-07 · Everything known closed, then 0.8.8

**The owner's rule, 27 December 2026:** every known issue is fixed before a release is made, not after
it. 0.8.6 and 0.8.7 each went out with points left open; this card closes all of them in one version.

**As done** (27 December 2026): a quiet peer is asked for one piece at a time and a choke gives its pieces
back (`TorrentSession`, F5, F6); the browser is
closed when idle, its message size and disk cache are bounded and its control channel is confirmed (D6); a
browser that goes away mid-solve is a failed solve (D7); the fetch follows redirects itself, host by host
(C10); a keyed address stays out of the browser; a user name and password stay out of addresses and log
lines (G8); an own indexer's stored API key is written into the request and nothing else, and only to
that indexer's own host (C12, `Hosting/IndexerKeys.cs`); a bad character reference no longer costs a source
its answer (C11). Each has its tests, named in `docs/10-known-failures.md`. The changes were read twice
before the version was set, for security and for logic, and what the reads found is in it.

**Done when** the whole suite passes, the shipped code clears challenges in Chrome, Brave and Edge, the
plain addresses of the catalogue answer through the plugin's own fetch, 0.8.8 is installed on beast-unit
through the catalogue page with nothing to approve, and a run there shows no new refusal.

## What is not this repository's, and is written down so it is not looked for here again

None of these has a fix that belongs in this plugin.

- **A toggle field on a plugin form draws no switch at all**, in `nomercy-app-web`, since
  `bfc06ac79` of 18 September 2026. `.nm-plugin-shell form.grid label span { width: fit-content }`
  in `FormLabel/formLabel.css` is meant for the label's own text, but `NMToggle` draws its track and
  its knob as `<span>`s inside that label, so both collapse to 0 px; a switch that is on shows only
  the 8 × 32 px hover halo. Measured against a production build of app-web's `master` on
  22 September 2026 and filed with the fix (child combinators) as
  NoMercy-Entertainment/nomercy-app-web#36. The owner's rule stands — the app is not this plugin's to
  change — so it is written down and filed rather than fixed here.

- **A toggle's label is drawn twice** on every plugin form, in `nomercy-app-web`. `PluginForm.vue`
  passes `:label-text="field.label"` to `NMToggle` and then draws `<span>{{ field.label }}</span>`
  after it, so "Refuse a release that does not say which codec it is" appears twice on the settings
  page, once bold and once grey. Seen on the owner's server on 12 September 2026. It is one line too
  many in that component and it affects every plugin that draws a form, not only this one. The
  owner's decision that day: the plugin side first, this written down.
- **A plugin form's fields waterfall across the full width** of the page in the same component, so a
  long form reads as an uneven grid rather than a column. Same file, same repository, same decision.

- **South Park S15E12 is attached to the wrong episode.** Filed as **media-server #38**, and written
  up in full as `docs/issues/media-server-post-encode-registration.md`: the two lines that cause it,
  the duplicate that comes with it, and three fixes in order with the files each may touch. Confirmed in the owner's own `media.db`:
  the `VideoFiles` row for `/South.Park.(1997)/South.Park.S15E12/South.Park.S15E12.1%.NoMercy.m3u8`
  names episode `153785` — season 0, "Chef Aid: Behind The Menu" — and there are two of it. Episode
  `153823`, the real S15E12, has none. The plugin dispatched the right id and the encoder wrote the
  right file; the post-encode registration is what put it on the wrong row. `S11-07` stops the plugin
  waiting six hours and re-downloading over it, and says so on the page — but the row is still wrong,
  and correcting it is the media server's.
- **A magnet pasted into the Downloads page is cut at 1024 characters.** Not here: the field is a
  `PluginFormFieldType.Text` with no length on it, `PluginFormField` in the contract carries no
  length, and the dashboard's `PluginForm.vue` renders a bare `<input>` with no `maxlength`. It is
  somewhere between the browser and the action payload, and it is outside this plugin either way.
