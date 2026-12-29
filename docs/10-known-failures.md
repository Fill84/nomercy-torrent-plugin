# Known failures, and the test each one demands

Every one of these shipped in 0.3.x and was invisible. Grouped by what made them invisible, because
that is the property to design against.

**No slice is done until the tests in its rows exist and have been seen to fail first.**

## A. Category errors — asking a thing a question it cannot answer

| # | What happened | Why it was invisible | Test |
| --- | --- | --- | --- |
| A1 | **The profile asked a release *name* how many seeders it has.** Every announcement was refused for having nought, the resolver was never reached, and **not one indexer was ever asked**. `MinSeeders` is floored at 1, so no configuration worked. | Names were found for every episode. The log said "searched 24 episodes, found nothing worth taking". | A name with no torrent is not judged on seeders; ~~the resolved copy is, and a copy below the minimum is refused with a history line naming the site and the count.~~ **Superseded 12 and 15 September 2026.** There is no seeder minimum, and seeders decide nothing: the winner is the torrent the most indexers list (`docs/specs/indexer-search.md`). |
| A2 | **An RSS feed was put in the search set** and asked a question per episode — forty identical requests per cycle, each answering with the newest twenty posts. | Every request succeeded. | A feed with no search address is read whole and never asked a query. |
| A3 | **Indexers were searched with `Silo S03E06`** instead of the full release name. | It sometimes worked, which is worse. | ~~The find stage is asked the full release name; a query that is not a full name is a bug.~~ **Corrected 22 August 2026 — see below.** ~~An episode is asked for by its own number first, then by its programme, then by the release names the pool has; every row that comes back is judged against the profile, and a row that is not a release of the episode asked about is not a candidate for it.~~ **Superseded 15 September 2026.** An indexer is asked only for a release name a name source gave, letter for letter and then without its punctuation; a row counts only when its title is that name, and is not judged against the show's settings (`docs/specs/indexer-search.md`). |
| A4 | **Backfill used the indexers' search** instead of the feeds' and name databases'. | Results came back. | Backfill resolves names through feeds and name databases only. |

**A3 was wrong, and the fix it prescribed is what stopped the plugin working.** The failure was real:
0.3.4 searched broadly and took whatever came back well seeded, because it had no rule saying a row
had to be a release of the episode it was asked about. The fix named the wrong cause. It was not the
breadth of the question — it was the absence of that rule.

Written to the letter, it asks a search engine something a search engine cannot answer. Measured on
22 August 2026, against the owner's own library:

```
apibay  q=Silo S03E08 1080p WEB H264 CAKES   →  "No results returned"
apibay  q=Silo S03E08                        →  12 rows, the first seeded by 6,372
apibay  q=Silo                               →  100 rows, S01E01 to S03E08, hashes and counts on all
EZTV    search box is labelled "Search title" →  a release name answers nothing; "silo" answers 200 rows
```

Four of the eight indexers asked that cycle read **nothing at all** off a release every one of them
was carrying, and five episodes of one season went undownloaded while every site had them. Both
apibay captures are in `tests/fixtures/`.

The rule the failure really wanted is `ReleaseFilter.IsFor`: a row is a candidate for an episode only
if its title is a release of that show and its slot is that episode. With that in place the question
can be as broad as the site needs, because breadth costs nothing but rows to refuse — and a broad
answer carries the other gaps of the same programme, which are then had for no further request.

Since 15 September 2026 the question is not broad. The plugin builds no search term of its own: an
indexer is asked only for release names a name source gave, exactly and then without punctuation, and
an episode no name source gave a name for is not searched on any indexer
(`docs/specs/release-names.md`, `docs/specs/indexer-search.md`).

## B. A rule applied where it cannot be true

| # | What happened | Why it was invisible | Test |
| --- | --- | --- | --- |
| B1 | **`Unavailable` was permanent.** The query filtered it out and the refresh preserved it. | The queue just got shorter. | ~~A maintenance pass re-derives state from the library; an unavailable episode with a new release becomes missing again.~~ **Superseded 12 September 2026 — `S12-01`.** The re-derivation was the fault, not the fix: every maintenance pass rebuilt the list from the library and put the episode back to `Missing` while counting another attempt, so the state never held and the count ran to 67–69 against a setting of 3. The owner's decision was to drop the state and the limit outright — every gap is searched on every run, for ever. There is no `Unavailable` to test, and `EpisodeStates.FromStored` throws on a row that still carries it; migration `009` rewrites those rows. See `docs/04-domain.md` § Episode states. |
| B2 | **A failed download burned a search attempt.** Three failed grabs exhausted the episode. | Attempts went up, which looked like work. | A grab that fails does not count as a search attempt. |
| B3 | **A permission refusal counted as the site failing.** Three attempts parked the source fifteen minutes, and it stayed parked after the owner approved the host. | The message said "parked after repeated failures". | A refusal naming the host gate earns no failure, no backoff, no parking; a site that genuinely keeps failing still parks. Since 15 September 2026 a site that still gives no answer after the second attempt sits out the rest of the run, and the Sources page says why (`docs/specs/run.md`). |
| B4 | **Ranking was inverted** — `.ThenBy` on indexer priority picked the worst-rated site, and a test enshrined it. | It always returned something. | ~~Between two acceptable copies the higher-priority indexer wins, asserted with distinct priorities.~~ **Superseded 15 September 2026.** Priority decides nothing: the torrent the most indexers list wins, a tie goes to a first-choice indexer and then to the one found first (`docs/specs/indexer-search.md`). |
| B5 | **Ended shows were skipped.** 0.3.4 refused to search a show whose status was not "still going". | It looked like a sensible saving. | Every show in a tv or anime library is searched, whatever its status. Backfill is the point. Since 15 September 2026, every show switched on with saved settings and a quality, whatever its status (`docs/specs/show-list.md`). |

## C. Plumbing that silently went nowhere

| # | What happened | Why it was invisible | Test |
| --- | --- | --- | --- |
| C1 | **`sources.json` read from `AppContext.BaseDirectory`** — the server's folder. Never found; silently fell back to three compiled-in sources. | Seventeen became three and nothing said so. | Read from the assembly's own folder; a missing file is logged; a test asserts more than ten sources load. |
| C2 | **Network grants requested only for the owner's own indexers** while the pipeline searched the shipped catalogue too. On a default install **no host was ever requested**. | The refusal reads like the site refusing us. | The runtime request covers **every source the pipeline will ask** — the shipped catalogue and the owner's own — search addresses included. See the note below: this shipped a second time. |
| C3 | **`DetailUrl` was written and read nowhere.** TorrentBay produced rows for weeks and zero downloads. | Rows appeared on the sources page. | A row with no magnet is followed to its own page and produces one. |
| C4 | **Two readers missing from the registry**; both fell through to the generic reader. | The generic reader returns rows on some pages. | Every reader name the catalogue uses resolves to a non-generic reader. |
| C5 | **Chrome re-downloaded on every server start** — 150 MB and a minute, because the check looked in the wrong place. | It logged it as news. | A second start finds the browser and does not fetch again. |
| C6 | **`GetShowsAsync(null)` returns every show in every library.** It only filters when a library id is passed. | Shows from libraries this plugin has no business in would be searched. | Libraries are enumerated and only `tv` and `anime` are read; a `movie` library's shows never appear. |
| C7 | **`HaveEpisodeCount` is zero for shows with hundreds of episodes on disk.** | A show with everything looks like a show with nothing. | Presence is derived from each episode's own `HasFile`, never from the show's count. |
| C8 | **TorrentGalaxy answered every search with a page that sets a cookie and reloads** (374 bytes, measured 27 December 2026). The reader saw nought rows in it, so the indexer was dead on every server: it gave 18 grabs in September and October and nothing from mid December. | Nought rows with no failure is what a site with nothing looks like. | The capture of that page is a failure with its own sentence, written where the Sources page reads it, and never nought rows (`TorrentGalaxysCookiePageIsAFailureAndNotNothingFound`, `ACookiePageIsWrittenDownAsTheIndexersRefusal`); the request carries the catalogue's cookie (`TheChainAsksTorrentGalaxyWithItsCookie`). |
| C9 | **What a request calls itself was a constant, Chrome 131, for two years.** SceneSource's JSON address and PreDB's feed came to answer it with a challenge while answering a current Chrome plainly (measured 27 December 2026: 147 and older challenged, 153 and newer plain). | It read as the site being behind a challenge, and with a browser at hand it cost a solve nobody needed. | The Chrome version in the user agent follows the date and is set on every request (`BrowserAgentTests`, `ChallengeAwareFetchTests.ARequestWithNoClearanceCallsItselfAChromeOfItsDay`). |
| C10 | **A redirect took one host's cookie and clearance to another.** The `Cookie` header was set by hand and the client followed redirects by itself, so a source answering 302 handed the next host both, and that host was asked without the question of whether it was permitted. Found by reading, 27 December 2026. | The page came back, so the source looked healthy. | A hop is dressed for the host it goes to (`ChallengeAwareFetchTests.ARedirectToAnotherHostIsDressedForThatHostAndNotForTheOneItCameFrom`), a host not permitted is not asked (`ARedirectToAHostThatIsNotPermittedIsNotFollowedAndNamesBothHosts`), and the chain's own client follows none (`TheChainFollowsNoRedirectByItselfTests`). |
| C11 | **One title with a reference that names no character cost a source its whole answer.** `&#xD800;`, a number too long and `&#abc;` each threw while being decoded. Found by reading, 27 December 2026. | The source failed with a sentence about a number format, which names neither the title nor the cause. | Such a reference is left as written and every row still comes back (`DataReaderTests.OneTitleWithABadReferenceDoesNotCostAListingItsOtherRows`). |
| C12 | **An own indexer's API key was stored and never used.** `{apikey}` was documented as the place the key goes, the secret store held the key and the Sources page said "set", and nothing wrote the key into an address: the request went out with the placeholder in it. Found by reading for it, 27 December 2026. | An own indexer that needs a key answered 401 or nothing, which reads as the indexer refusing, and no test asked what a request to one carried. | The key is in the request that is sent, from the owner's settings to the wire (`IndexerKeysTests.TheChainSendsAnOwnIndexersKeyAndNeverThePlaceholder`), and in nothing else: a refusal never names it wherever its place is, a redirect or a link that repeats it is spoken of without it, and its address is not opened in a browser (`ARefusalNeverNamesAKeyWhereverInTheAddressItsPlaceIs` and the tests beside it). It goes to its own indexer's host and to no other: a stand-in that a name source or a site writes into an address for another host is sent as written (`AStandInWrittenIntoASearchIsNotGivenTheKeyAtAnotherHost`, `ARedirectToAnotherHostDoesNotTakeTheKeyWithIt`). |

**C2 shipped twice, and the second time it was this row that allowed it.** The fix column read
"shipped hosts are in the manifest", and the plugin was written to that: it declared seventeen hosts
in `plugin.json` and asked at runtime only for `settings.Indexers`. A manifest declares what a plugin
*may* ask for. It is not a grant, and the owner cannot say yes to a question nobody put to them — so
on 22 August 2026, on a default install with no indexers of the owner's own, not one request was
made, the dashboard had nothing to show, and all seventeen sources refused themselves. The plugin ran
its cadence and reported that the sites had refused it.

Anything that reaches the network is asked for at runtime, every source, or it is not asked for at
all.

## D. The browser and the wire

| # | What happened | Why it was invisible | Test |
| --- | --- | --- | --- |
| D1 | **JSON and XML through the browser came back as Chrome's viewer.** Every JSON source returned `[]`; an XML feed reported "malformed feed XML: The 'meta' start tag on line 1". | An empty array is a valid answer. | A JSON endpoint fetched through the solver returns the raw body; the fixture is the viewer markup. |
| D2 | **Polling for a cleared challenge threw `Execution Context was destroyed`** four times in one run. | Logged far away as a source failure. | A navigation during the poll is not a failure; the poll continues. |
| D3 | **A browser window opened on the owner's desktop.** | Only visible to somebody at the machine. | ~~The hidden stage is created before the browser starts; where none can be hidden, gated sources are skipped and logged.~~ **Changed 27 December 2026.** The plugin's own browser was a window placed off the screen, and has none since 29 December 2026 (D9); the server's browser hides its own. Where neither can run, gated sources are skipped and logged (`docs/07-solver.md`). |
| D4 | **`[GeneratedRegex]` returned zero matches** where the identical inline `Regex` returned fifty. | Zero rows is what a site with nothing looks like. | The TorrentBay reader is tested against the real capture with a non-zero row count. Prefer `static readonly Regex` in readers. |
| D5 | **The debugging port was 0.** Chrome announced automation, and no challenge cleared for five weeks. | Nothing said so: each source was reported as not cleared, which is what a site that got harder looks like. | The port argument of the plugin's Chrome is never 0, and it is neither headless nor marked automated (`OwnChromeTests`). |
| D6 | **The plugin's own browser stood idle with its control port open** on the loopback address until the run ended, which could be many minutes after the last page was read (found by a security read, closed 27 December 2026). | Every page was read and the run ended well; an idle browser off the screen does nothing anybody sees. | A browser with no tab in use or asked for during 60 seconds is closed, the next page starts another, and a tab in use keeps it open (`OwnChromeTests.ABrowserIdleForSixtySecondsIsClosedAndTheNextPageStartsAnother`, `ATabInUseKeepsTheBrowserOpenHoweverLongItTakes`). |
| D7 | **A browser that went away in the middle of a solve took down whoever had asked.** Edge's control channel closed once while a challenge was being watched (27 December 2026), and the `IOException` went straight through the solver. | It did not happen again in five more runs, and a page that will not load was already an ordinary outcome: only the channel closing was not. | A browser that goes away is a solve that failed with its reason, and a page read that gives no page (`BrowserSolverTests.ABrowserThatGoesAwayMidSolveIsASolveThatFailedAndNotAThrow`, `ABrowserThatGoesAwayWhileAPageIsReadGivesNoPageAndDoesNotThrow`). |
| D9 | **The plugin's own browser stood on the owner's screen, and could be closed there.** It was a window placed off the screen; a window has a button on the taskbar, and its profile on beast-unit had it down as maximized (29 December 2026). | Only visible to somebody at the machine, and `docs/07-solver.md` had written the button off as the price. | It is started without a window and its pages are hidden ones (`OwnChromeTests.NoPageThatIsSentAnywhereIsInAWindow`). |
| D10 | **Every start of Brave opened all pages of the last time again**, and the plugin added its own: hundreds of tabs on beast-unit, whose lists had grown to 18 MB. From 28 December 2026, 16:00 UTC the browser stopped answering and TorrentBay, TorrentDownloads and 1337x were hardly read. | One start or two look healthy, and it was measured with one or two; the log said "did not answer within 30 seconds", which is what a slow site looks like. Chrome and Edge do not do it. | No ordinary window is opened, which is what brings them back, and the list is removed before every start (`OwnChromeTests.TheFirstPageStandsOffTheScreen`, `ThePagesOfTheLastTimeAreForgottenBeforeAStartAndTheCookiesAreNot`). |
| D11 | **Edge was taken for gone while it ran.** It starts itself again as another process, and the one that was started ends with code 0; the plugin read that as a browser that would not start, and left the other running with its control port open (29 December 2026). | It worked whenever the plugin had its answer before the first process ended, so it looked like chance. | Code 0 is given 10 seconds to answer on the port, and such a browser is asked to close (`OwnChromeTests.ABrowserThatStartsItselfAgainIsUsedAndIsAskedToClose`). |

## E. Reader-versus-page mismatches

| # | What happened | Test |
| --- | --- | --- |
| E1 | **A site writes bare attributes** (`class=tv3`); the reader asked for quoted ones. Zero rows from a page whose heading said "We have 1 for you". The source it was written for — TorrentFunk — was removed on 22 August 2026. | Read against the real capture; assert the row and its detail address. |
| E2 | **A title is split by a span** colouring the group, so the group was lost. Its source is gone, but the rule is not: a run of tags leaves a space only where it was all that separated two words, which 1337x still proves. | The parsed title from the capture includes the group. |
| E3 | **A plus in a path is a plus.** TorrentGalaxy answered nothing for a release it has sixteen copies of. 1337x searches from its path too and wants the plus. | `spaced` sends `%20`, the default sends `+`, both asserted on the URL. |
| E4 | **A site answers a full release name with that release's own page**, not a listing — and the fallback written for it, "no rows, so take a magnet anywhere on the page", is unsafe. The capture of 22 August 2026 has no listing and one magnet, and that magnet is a wallpaper pack: the page's title would have gone out in front of a stranger's torrent. The source it was written for is gone. | A row is named by the torrent it points at, never by the page around it. |
| E5 | **Sites were declared dead too fast.** TorrentGalaxy, Torrentz2 and TorrentDownloads each worked once the right address and shape were found. | Every source has a fixture and a reader test with a non-zero row count. |
| E6 | **A dozen forty-hex strings on TorrentGalaxy are element ids**, not info hashes. | A bare hash is read only when the page has exactly one. |

## F. Time, cancellation and overlap

| # | What happened | Test |
| --- | --- | --- |
| F1 | **The Run button awaited the cycle inside the HTTP request**, so it held the caller's cancellation token. Twenty-nine minutes of work thrown away. | A run started with an already-cancelled token still runs; the endpoint answers before the work is done. |
| F2 | **The run lock was taken with the caller's token.** A zero wait cannot block, so it bought nothing and killed the run on the way in. | Covered by F1's test, which fails at exactly this line without the fix. |
| F3 | **No overlap protection.** A thirty-minute cycle against a five-minute cron is six concurrent searches. | ~~A tick arriving while its own cadence runs is dropped and logged.~~ **Superseded 13 September 2026.** A start that arrives while a run is going is added to that run, never run beside it (`docs/specs/run.md`, `docs/01-plugin.md` § One cycle, driven by events). |
| F4 | **A download that finished while the server was down was never noticed.** Completion was only seen while watching. | A torrent whole on disk when it is re-added says so as it opens (`TorrentSession.AnnounceIfFinished`), and is staged and dispatched from that — no sweep, no tick. |
| F5 | **A peer that stayed connected and said nothing was asked for four more pieces every time its four were given back.** The beat that gives a rotten piece back asks the peer it beats for first, which was the peer that let it rot: twenty-four requests in six seconds to each of three silent peers (27 December 2026). A dead peer that had not hung up kept a pipeline of pieces from everybody else for as long as it stayed. The test for the sweep did not see it, because the peers it played were let go of and a garbage collection hung up for them. | A peer whose piece was given back is asked for one piece in a patience, and for a pipeline again once it sends a block or unchokes (`AbandonedRequestTests.APeerThatLetItsRequestsRotIsAskedForOnePieceAtATime`, `AQuietPeerThatSendsABlockIsAskedForAPipelineAgain`, `AQuietPeerThatChokesAndUnchokesIsAskedForAPipelineAgain`), and the quiet peers of the sweep's own test are held to its end. |
| F6 | **The first repair of F5 could leave a peer out for good.** It asked a quiet peer for nothing until it sent a block, and a peer asked for nothing has none to send. A choke and unchoke inside the patience was enough: the peer's claims stayed, the unchoke asked nothing, and when the claims ran out it was marked quiet. With one seed the download stood still. Found by a read on 27 December 2026, before any version carried it. | Its own tests choked the peer only after it was already quiet, and none played a peer that answers what it is asked later. | A quiet peer is asked for one piece and not none, and a choke gives the peer's pieces back at once (`AbandonedRequestTests.ADownloadFromOnePeerThatLostItsFirstRequestsStillFinishes`, `APeerThatChokesAndUnchokesBeforeAnythingRotsIsAskedAfreshAtOnce`, `TheOnlyPeerIsAskedAgainAfterAChokeLongerThanThePatience`). |

## G. Reporting that was wrong about itself

| # | What happened | Test |
| --- | --- | --- |
| G1 | **An error said "search returned HTTP 429" without the address.** When the address was added it leaked the API key. | A refusal names the address, with key-ish parameters blanked out. |
| G2 | **The health check attributed one source's page to another** and **reported its own rate-limiting as a broken parser**. | The captured body is cleared between sources; a rate-limited source is retried once and reported distinctly. |
| G3 | **The UI showed raw parser output instead of profile-filtered results.** | Any page listing candidates renders what the profile accepted; a rejected codec never appears. Since 15 September 2026 there is no profile: what a show's settings accepted (`docs/specs/show-list.md`). |
| G4 | **The Downloads page showed nothing while grabs existed.** | A grab with no transfer yet renders a row saying so. |
| G5 | **A seed met while the torrent was still a magnet was counted as a leecher, and a peer that had said nothing as a seed.** A bitfield that arrived before the metadata was kept at the length of its bytes and never read against the piece count: 379 pieces out of 384 is not all of them, and nought out of nought is. "0 of 7" seeds beside "5 of 1" peers on the Downloads page, 19 November 2026. A `have` that came that early was dropped unless its number was below how many pieces the peer already had. | A connection made with nought pieces is read against the count when the metadata arrives, early `have`s included, and one that cannot be this torrent's is refused (`PeerConnectionSizedTests`). Two seeds met before the metadata are counted as two seeds, and the peer that said nothing as a leecher (`TorrentRunTests`). The page never draws a swarm smaller than what is connected (`DownloadsViewTests`). |
| G6 | **The Sources page said the same three lines under every source that had been skipped**, the instruction to approve a browser among them, and went on saying it after the browser was approved. An unmarked address the browser read without a challenge was reported as "did not clear". | A skipped source says so in a few words and the instruction stands once, above the table, only while it is true (`SourcesViewTests.ASourceSkippedForWantOfABrowserSaysSoInAFewWords`); such an address is read through the browser (`ChallengeAwareFetchTests.AnUnmarkedAddressTheBrowserReadsWithoutACookieIsReadThroughTheBrowser`). |
| G7 | **The run's clearance pass wrote "cleared without a cookie" of a host whose challenge was never solved**: no browser, a page that would not load, a challenge still there after the reload. The solver answered nothing for all of them as it does for a challenge that clears and leaves no cookie, so a browser that would not start read as every host cleared, counted and all. | The solver says why a solve failed, or that it did not (`BrowserSolverTests.APageThatWillNotLoadIsASolveThatFailedAndSaysWhy` and the three beside it), and the pass writes a failed host down as not cleared with that reason and counts it so (`ChallengeBrowserTests.AHostWhoseSolveFailedIsJournalledAsNotClearedWithItsReason`). |
| G8 | **A user name and password in front of a host went into the log as written.** An address in a failure had them left out; a line of text was cleaned by a rule that only knew `name=value`. Found by reading, 27 December 2026. | Nothing the plugin ships has an address like that, so only an owner's own indexer or tracker would have shown it, in their own log. | A line of text loses what stands before the `@` in front of a host, whatever characters the password holds, and an at sign anywhere else is left alone (`AddressesTests.AUserNameAndPasswordInALineOfTextAreLeftOut`, `AnAtSignThatIsNotInFrontOfAHostIsLeftAlone`). |

## H. Tests that were worse than none

| # | What happened | Rule |
| --- | --- | --- |
| H1 | Every test covering the seeder fault **stubbed the profile out with a fake chooser** and passed throughout. | Chain tests use the real profile — since 15 September 2026, the real show settings (`EffectiveSettings`). A fake chooser is only for tests about plumbing, never about a decision. |
| H2 | **A test enshrined the inverted ranking.** | Every rule test must fail when the rule is deleted. Check it. |
| H3 | Parsers tested against hand-written samples avoided every real case: a show called *Greek* read as a Greek-language release, a diacritic tokenised into fragments, `[eztv.re]` appended to every title. | Parsers are tested against real captures only. |
| H4 | **A test left a peer it played by hand to the garbage collector.** `RarestFirstTests` stopped using its first peer after that peer's bitfield; a collection then finalized the connection and closed its socket, the session let the peer go, and the test failed now and then in a full run and never alone — once as four pieces asked for at random, once as a wait that never ended. Proven by forcing a collection in the middle: no peer left, and 5, 16, 35 and 37 asked for (27 December 2026). It read as a race in the client for a day. | The test holds both peers to its end and collects on purpose in the middle, so the peer being let go fails it every time rather than now and then. A test that only fails in a full run is not left as "flaky": the cause is found before the next release. |

## The standing check

Before finishing any slice: **if this stage silently did nothing, what would say so?** If the answer
is "the owner would eventually notice fewer downloads", it is not instrumented and the slice is not
done.
