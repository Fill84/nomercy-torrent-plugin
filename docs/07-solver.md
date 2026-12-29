# The challenge solver

The plugin starts a browser of the Chrome family (Chrome, Edge, Brave, Chromium) through the server's process facade (`IPluginContext.Process`)
and drives it over the DevTools protocol, since 27 December 2026. Where it may not, it uses the hidden
browser the media server provides (`IPluginContext.Browser`, media-server #601), as it did from `S16-06`
(20 October 2026). Before that it downloaded and hid a Chrome with code the marketplace scan refused
(media-server #476).

## What it must do

1. Fetch a page from a host that answers every plain request with a managed challenge.
2. Wait for the challenge to clear, and give up honestly if it does not.
3. Hand back the **body**, not a rendering of it.
4. Earn the clearance a signed form POST is sent with — the POST itself goes over HTTP (below).
5. Never put a window on anybody's screen.

## No window on the screen

**The plugin's own browser is started without a window** (`--no-startup-window`), and every page it is sent
anywhere with is made with `Target.createTarget` `hidden: true`: a page only the control channel knows, that no
window and no tab strip shows. Nothing stays on the screen, there is no button on the taskbar, and there is
nothing to close. It is not headless, and it clears challenges as a window does.

**One page has a window for a moment at each start.** Chromium makes a hidden page only while the browser has a
page of any kind (`content/browser/devtools/protocol/target_handler.cc`, read 29 December 2026; the refusal
reads "Hidden target can be created only when remote debugging is enabled"), and started without a window it has
none. So the plugin opens one empty page in a window at -32000,-32000, makes the first hidden page, and closes
the other. The browser goes on without a window, and the first hidden page stays for the next ones. The page in
the window is in a browser context of its own, a private window: in an ordinary one Brave puts the pages of the
last time back, and then the window stays.

Measured 29 December 2026 on Windows with the shipped code, each browser on a desktop of its own that was looked
at about sixty times a second, cookies emptied first, two runs one straight after the other, against TorrentBay,
EZTV, 1337x and TorrentDownloads:

| Browser | First run, all four cleared in | Second run | Its window was seen in |
| --- | --- | --- | --- |
| Brave 159, with seven old pages to bring back | 11.9 to 13.4 seconds | 2.6 to 4.0 seconds | 3 of 1082 looks |
| Chrome 159 | 13.2 to 14.5 seconds | 2.7 to 4.9 seconds | 3 of 1231 |
| Edge 159 | 11.2 to 12.9 seconds | 1.9 to 4.1 seconds | 2 of 1123 |

In an earlier run of that day two challenges in Brave needed the one reload, and cleared after 50 seconds.

Until that day every browser had a window off the screen for as long as it ran, with a button on the taskbar:
one click brought it into view (`docs/10-known-failures.md` D9).

The server's browser hides its window itself (media-server
`src/NoMercy.Plugins/Browser/HiddenChrome.cs`, read 20 October 2026): on Windows a desktop of its own,
on Linux an `Xvfb` display, and nothing anywhere else.

## Headless is not used

Measured: headless Chrome does not pass a managed challenge. Every gated source returns the
interstitial forever. Measured again on 27 December 2026 with `--headless=new`: TorrentBay had not
cleared after 50 seconds.

## The server's browser says it is automated, and no challenge clears in it

Stoney's word of 26 December 2026 was that the solver does not work, and it did not. Measured on
27 December 2026 with Chrome 159 on Windows, against the catalogue's own addresses, with the server's
start (`HiddenChrome.cs` of media-server `dev`, compiled as it stands into a probe) and the server's page
set-up:

| Chrome started with | Page | `navigator.webdriver` | What the challenge did |
| --- | --- | --- | --- |
| `--remote-debugging-port=0`, the server's | the server's set-up | `true` | 1337x still there after 45 seconds, a reload and 45 more; EZTV the same after 25 and 25 |
| `--remote-debugging-port=0`, the server's | nothing set | `true` | 1337x still there after 30 seconds, a reload and 30 more |
| `--remote-debugging-port=9347` | nothing set | `false` | 1337x cleared in 6 seconds, with a `cf_clearance` |
| `--remote-debugging-port=9347` | the server's set-up | `false` | 1337x cleared in 5 seconds, EZTV in 6, TorrentBay in 7, each with a `cf_clearance`; SceneSource put up no challenge that minute |
| named free port, started plainly as the server starts a granted program, `--headless=new` | nothing set | `false` | does **not** clear: TorrentBay still there after 50 seconds |
| named free port, started plainly, a real window placed off the screen | nothing set | `false` | clears: TorrentBay in 5.3 seconds, EZTV in 11.4, with a `cf_clearance` |
| the same, Brave 159 | nothing set | `false` | clears: TorrentBay's search in 9.4 seconds, with a `cf_clearance` |
| the same, Edge 159 | nothing set | `false` | clears: TorrentBay's search in 7.6 seconds, with a `cf_clearance` |

Started on port nought, Chrome sets `navigator.webdriver`; the challenge then does not clear by itself but
puts up a "Verify you are human" box and waits for a click nobody makes.

- **How the server starts its Chrome is the server's**, so the plugin starts its own. The owner's decision
  of 27 December 2026: it is solved from the plugin, not asked of the server. The last row of the table is
  what the plugin does.
- **On a server where the owner has not approved that Chrome**, the server's browser is used as before,
  and every source behind a challenge waits out its challenge and is reported as not cleared. The
  Sources page and the activity journal say what to approve.
- **Not measured:** Linux, for either browser.

**The shipped code against a real Chrome**, measured 27 December 2026 (Chrome 159 on Windows,
`OwnChromeTabs` and `BrowserSolver` as they ship, started through a process facade that starts a program
the way the server's does). One Chrome served every host of a run and closed when asked:

| Address | Challenge cleared in | The same address over a plain request with the clearance |
| --- | --- | --- |
| TorrentBay, `12 12 12 S01E08 1080p WEB h264 ETHEL` | 7.3 seconds | 200, and the release is on the page |
| EZTV, `silo-s02e10` | 5.5 seconds | 200 |
| 1337x, `Silo S02E10` | 6.1 seconds | 200 |
| TorrentDownloads, `Silo S02E10 1080p` | 5.3 seconds | 200 |
| PreDB's search feed, `Silo.S02E10` | 4.2 seconds | 200, the same 3,618 characters of RSS the page's own fetch gave |

The same code with the browser it was granted, the same day: **Brave 159** (started as `brave`) cleared
TorrentBay in 8.1 seconds, 1337x in 5.7 and PreDB's search feed in 4.2; **Edge 159** (started as `msedge`)
cleared TorrentBay in 10.8 seconds and EZTV in 5.2. Each clearance read its address over a plain request
(200). With downloads denied, the feed Chrome will not show still came back whole through the page's own
fetch.

The first run of it found what no scripted conversation could: the code waited for the port file, which a
Chrome on a named port never writes (§ The browser).

**Seen on the owner's server** (beast-unit, 27 December 2026, plugin 0.8.6, server 0.1.771, Brave
159.1.101.68). The plugin found Brave in `Program Files` and asked for it; the owner allowed it; the run
after that started Brave from the plugin's own profile folder. PreDB's feed, which answered that server's
plain request with a challenge, gave 40 names after the solve. TorrentBay, 1337x, EZTV and TorrentDownloads
were each asked with no refusal, where the run before had skipped all four. SceneSource was the one that
failed, as "did not clear": its JSON address challenged the plain request and showed the browser the page
with no challenge, so there was no cookie to replay. `docs/05-sources.md` § Fetching, points 6 and 7, are
what that took.

## The browser

The plugin's own browser, whichever of the family was granted (`Solver/OwnChrome.cs`, `Solver/OwnChromeTabs.cs`):

- **Nothing is downloaded.** Each started Chrome is told `Browser.setDownloadBehavior` `deny` before it opens
  a page. A hostile page or advert in a window nobody sees could otherwise drop a file into the server
  user's Downloads folder, and a feed Chrome will not show would be saved there on every run. The
  navigation still fails, which is what sends the solver to fetch the feed from inside the site. A Chrome
  that will not take the command still solves.
- **Started at a tab's first navigation**, never at the ask, by the name of the granted file. Arguments:
  `--remote-debugging-port=<a free loopback port, never 0>`, `--remote-debugging-address=127.0.0.1`,
  `--user-data-dir=<data folder>/chrome-profile`, `--no-first-run`, `--no-default-browser-check`,
  `--disable-background-mode`, `--window-position=-32000,-32000`, `--window-size=1280,1024`,
  `--disable-features=CalculateNativeWinOcclusion`, `--disable-backgrounding-occluded-windows`,
  `--disable-renderer-backgrounding`, `--disk-cache-size=52428800`, `--hide-crash-restore-bubble`,
  `--no-startup-window`. The three switches before the cache limit keep a page nobody can see from being slowed
  down, which matters on a locked server. The bubble is Chrome's "Restore pages?", a window of its own at the
  top left of the screen after Chrome was killed (measured 29 December 2026). No `--headless`, no
  `--enable-automation`.
- **The list of the last pages is removed before every start** (`Default/Sessions` in the profile; the cookies
  are elsewhere and stay). Brave's own default is to open them all again (`docs/10-known-failures.md` D10).
  Where it cannot be removed nothing comes back all the same, since no ordinary window is opened.
- **Edge starts itself again.** The process that was started ends with code 0 and another one, with the same
  arguments, answers on the same port: nine starts of nine on 29 December 2026, and none in the first runs of
  that day. So a browser that ended with code 0 is still asked for 10 seconds; any other code is a failure at
  once. It has no process here to kill, so it is ended by `Browser.close` and waited for until its channel
  closes. Where nothing here is connected to it, after a start that failed or was cancelled or a channel that
  was lost, it is found on its port and closed the same way: left running it would hold the profile, and every
  later start would hand over to it and fail (`docs/10-known-failures.md` D11).
- **The profile is kept between runs.** A kept profile keeps its cookies and needs no clearing up. Its disk
  cache is limited to 50 MB since 27 December 2026: the profile measured 161 MB on the owner's server after
  one run.
- **Asked where its control channel is** on the port the plugin chose:
  `GET http://127.0.0.1:<port>/json/version` names the WebSocket in `webSocketDebuggerUrl`. It is asked
  every 150 ms until it answers. No redirect is followed, and the only address accepted is
  `ws://127.0.0.1:<that port>/…`, written exactly so. No file can say
  this: Chrome writes its port file only when it was given port 0 (measured 27 December 2026: started on a
  named port it ran for 60 seconds, filled its profile and wrote none).
- **Confirmed by what the browser itself says, where it says it.** Between the plugin choosing a free port
  and the browser binding it, another local program could take the port and answer that question. Measured
  27 December 2026, started the plugin's way: Chrome 159 and Brave 159 write
  `DevTools listening on ws://127.0.0.1:<port>/devtools/browser/<id>` on their error output within a second;
  Edge 159 writes nothing there. So the error output is watched for that line. Once seen, its address is the
  one used, held to the same rule, and an answer from `/json/version` naming another address is refused:
  another program answered on the port. An answer that comes first waits 2 seconds for the line, then is used
  as before. With Edge, and with a browser slower than those 2 seconds, the answer is all there is.
- **Spoken to over the DevTools protocol** (`Solver/DevTools/`), on that WebSocket. A command unanswered for 30 seconds fails; a closed channel
  fails everything waiting. `Runtime.enable` is never sent: nothing needs it, and a site sees an automated
  browser by it. One message from the browser may hold 32 MB; beyond that the channel is closed and what
  waits fails saying so. A page's markup is the largest thing asked for, and EZTV's measured 680 KB
  (27 December 2026).
- **One Chrome, one page per host**, kept for the run. A second host opens a second page. The empty hidden page
  of the start is there besides them.
- **Closed once it has stood idle for 60 seconds** (since 27 December 2026): no tab in use and none asked
  for. Until then it stayed up, its control port open on the loopback address, from the first page until the
  run ended, which could be many minutes after the last page was read. The next page starts it again, and the
  kept profile still has its cookies. Nothing is closed while a tab is in use, however long a solve takes.
- **A browser that goes away in the middle of a solve is a solve that failed** (27 December 2026). Seen once
  with Edge: its control channel closed while a challenge was being watched, and the exception went through
  the solver to whoever had asked. The solve now ends with no clearance and the reason ("The browser went
  away while … was being cleared"), a page read ends with no page, both are logged, and the next page starts
  another browser. A cancellation the caller asked for still goes up.
- **It loads whatever the page it is sent to loads** (adverts, the challenge's own frames), which the
  server's browser did not: that one aborted every request to a host outside the manifest. The plugin only
  ever sends it to the catalogue's addresses.
- **At the run's end** `Browser.close`, up to 5 seconds for the exit, then the process tree is killed. The
  server kills it too when the plugin stops.
- **A Chrome that will not start** is not started again until the run ends, and the failure carries the
  last lines Chrome wrote. It has 60 seconds to name its control channel.
- **The cookie is asked of the network** (`Network.getCookies`): `cf_clearance` is HttpOnly. A page that
  was redirected to another host gives no cookie: the kept profile may hold that host's clearance, and it
  would be kept and sent under the name of the host that was asked.

The server's browser, when it is the one used (`Solver/HostTabs.cs`):

- One per plugin: started on the first page a plugin opens, stopped when the last page is disposed,
  killed with the plugin. Its profile is a fresh temporary folder per start.
- A page may only go to, and fetch from, a host the manifest's `network.hosts` or a grant names
  (`BrowserNavigationBlocked` otherwise). Every gated host is in the manifest, and
  `challenges.cloudflare.com` with them: a managed challenge loads its frame and script from there.
- Whether the owner approved `browser.headless` is checked when a page is **opened**, not when the server
  says whether it has a browser. `HostTabs` keeps that refusal for the rest of the run and forgets it at
  the run's end.

Both keep **one tab per host** (clearance is issued per host, and two tabs on one host solve the same gate
twice), and both close every page at the run's end (`Chain.RunEndedAsync`). Navigation waits until the
document is parsed, up to thirty seconds, and the poll below decides the rest: "load" waits on adverts
that never arrive, and "networkidle" waits out the whole timeout because a challenge page keeps talking to
its own endpoint.

## Finding and being granted a browser

Any browser of the Chrome family does: Chrome, Edge, Brave or Chromium. The owner's word of 27 December
2026 was to use whichever the server has. The server runs only the exact file the owner approved, so the
plugin finds one and asks for it (`Solver/ChromeGrant.cs`). All are started with the same arguments.

Looked for, in order, each only if the file is there. **Nothing is downloaded.**

| System | Looked for |
| --- | --- |
| Windows | `Google\Chrome\Application\chrome.exe` under `%ProgramFiles%`, `%ProgramFiles(x86)%`, `%LOCALAPPDATA%`; `Microsoft\Edge\Application\msedge.exe` under `%ProgramFiles(x86)%`, `%ProgramFiles%`; `BraveSoftware\Brave-Browser\Application\brave.exe` under `%ProgramFiles%`, `%ProgramFiles(x86)%`, `%LOCALAPPDATA%`; `%LOCALAPPDATA%\Chromium\Application\chrome.exe`; any `chrome.exe` under the data folder's `browser/` |
| Linux | `/usr/bin/` `google-chrome`, `google-chrome-stable`, `chromium`, `chromium-browser`, `microsoft-edge`, `microsoft-edge-stable`, `brave-browser`, `brave-browser-stable`; any `chrome` under `browser/` |
| macOS | under `/Applications`, the program inside `Google Chrome.app`, `Microsoft Edge.app`, `Brave Browser.app`, `Chromium.app` |

- The manifest names `process.spawn`, and the owner approves the capability and the file. The first one
  found is asked for, once per plugin lifetime, at the start of a run's clearance pass, with the reason:
  "Started out of sight to get past the challenge some sources put up. Without it 1337x, TorrentBay, EZTV
  and the other sources behind a challenge are not read."
- **A granted file counts** when its name without extension is one of `chrome`, `google-chrome`,
  `google-chrome-stable`, `Google Chrome`, `msedge`, `microsoft-edge`, `microsoft-edge-stable`,
  `Microsoft Edge`, `brave`, `brave-browser`, `brave-browser-stable`, `Brave Browser`, `chromium`,
  `chromium-browser`, `Chromium`. It is started by that name.
- **Among several granted**, Chrome comes first, then Edge, Brave, Chromium, and the old copy last. A
  granted browser is used: no other installed one is asked for.
- **An installed browser is preferred to the old copy** under `browser/`, the plugin's own download of
  before October 2026, which gets no updates and would browse sites laden with adverts. While only the old
  copy is approved, it is used and an installed one is asked for too; no source is switched off meanwhile.
  Where the old copy is the only one to approve, the owner's sentence says it is old.
- **The server picks the approved file by name.** Two files of the same name, `chrome.exe` twice, are one
  choice to it: the first one approved. So an old copy approved before an installed Chrome is still what
  the server starts, and the owner is told to take that approval back.
- **On Linux** the own browser is used only when the server's environment has a `DISPLAY`: it is a real
  window and nothing here starts an X display.
- **Linux and macOS were not measured**, with a window or without.
- A refusal to start it (the capability not approved) is kept for the rest of the run and forgotten at its
  end, so an approval takes effect on the next run without a restart.

## Which browser a run uses

The plugin's own when one is granted and on disk; otherwise the server's browser
(`Solver/ChallengeBrowser.cs`). The sources behind a challenge are off only when neither can hand out a
tab.

| Standing | What the owner is told |
| --- | --- |
| A browser was found and is not approved | "The sources behind a challenge are read in a browser this plugin starts out of sight. Approve it on the plugin's page in the server's dashboard: {path}." For the old copy, then: "It is an old copy that gets no updates; a browser installed on the server is the better choice." |
| The old copy and an installed Chrome are both approved, the old one first | "The server still starts the old copy at {old}, which gets no updates. Take back its approval on the plugin's page in the server's dashboard, and {path} is started instead." |
| No browser of the family found, and the server has none of its own | "The sources behind a challenge need Chrome, Edge, Brave or Chromium on this server, and none was found. Install one of them; the plugin then asks to use it." |
| The server refused to start it | the server's refusal, then "so sources behind a challenge are off." — or "so the server's browser is used instead." where it has one |
| No own browser possible here, and the server has none | the server's reason, then "so sources behind a challenge are off." |

The first is said even where the server has a browser, because no challenge clears in that one. It then
switches nothing off on the Sources page: it is a line above the table.

### Where the browser is off

- The server's reason is logged **once** per plugin lifetime, at Warning, by `HostTabs` when a tab is
  asked for all the same; every later ask is logged at Debug (GitHub issue 6, 14 October 2026).
- A source behind a challenge (`SourceDefinition.NeedsABrowser`) is skipped without a solve being tried,
  unless a clearance is already held, which needs no browser to be read. Its failure is `NoBrowser` and
  carries the sentence. Every source that is not behind a challenge answers as usual.
- The run's clearance pass starts no browser; it ends with the sentence in the activity journal.
- The Sources page names the sources that are off and the sentence, above the table, and the sentence
  stands in the refusal column of each of those rows. Drawing the page starts nothing and asks the owner
  for nothing.

The server's Docker images ship neither `Xvfb` nor the libraries Chrome needs.
NoMercy-Entertainment/nomercy-media-server#597 asks for them in the images.

## The body, not a picture of it

A browser asked for a JSON endpoint renders it in its own viewer, and reading the DOM returns that
viewer's markup. In 0.3.4 every JSON source silently returned an empty array this way, and an XML
feed reported `malformed feed XML: The 'meta' start tag on line 1` — the viewer, not the feed.

The body is re-fetched **inside the page** with `fetch()` and the text returned.

## Clearing a challenge

- Poll until cleared, up to `SolveTimeout` (default 45 seconds).
- A navigation during the poll is the page doing what it is supposed to do. Both browsers' pages answer a
  read made during one as a page not there yet (empty content, not loaded) rather than throwing; a
  driver that throws `Execution Context was destroyed` is caught and polled on. 0.3.4 logged it four
  times in one run as a source failure.
- One reload if it has not cleared, then give up with a sentence naming the host.
- A challenge still there after a solve is solved again and the question asked again — twice at most,
  `docs/specs/run.md`. Still there after the second solve, the site cannot be read this run, and the
  indexer round leaves it out of the rest of the run.

## Clearance

`cf_clearance` and the user agent it was issued to, kept per host and sent with plain HTTP requests
afterwards.

- Spent on refusal rather than trusted until expiry: clearance is invalidated for reasons no client
  can see coming.
- Some sites bind clearance to the TLS handshake, and replaying the cookie from `HttpClient` gets a
  403 anyway — measured. Where the solver can hand over the page itself, that is preferred.

## The signed POST

TorrentBay answers a signed request to its own endpoint, built from two values off the row and two
off the search page. **It is posted over plain HTTP, by `ChallengeAwareFetch`, in the session its
listing was read in** — through the host's gate, with the clearance cookie and the user agent it was
issued to. `ISessionPost.PostAsync(url, formBody, ct)` answers the body, or null for no grant, a
challenge, a refusal or a host that did not answer.

**It used to run in a browser tab, and that stopped working on 30 August 2026 without anybody seeing.**
The tabs were changed that day to open fresh for each task and close after it; the post was never
changed with them, so it ran `fetch` from a tab on no page of the site — another origin, none of its
cookies — and every TorrentBay row came back `Failed to fetch`. Found on 15 September 2026 by the
capture tool and confirmed live three ways: the fresh tab failed, a tab reloading the listing got no
rows, and the same request over HTTP in the listing's session named the torrent. The listing is read
over HTTP since the solver hands over a clearance, so its tokens belong to that session and not to any
browser's.

## The port

```csharp
public interface IChallengeSolver
{
    Task<Clearance?> SolveAsync(Uri url, CancellationToken ct);
}

public interface IPageSource
{
    Task<string?> GetPageAsync(Uri url, CancellationToken ct);
}

public interface ISessionPost // implemented by ChallengeAwareFetch, not the solver
{
    Task<string?> PostAsync(Uri url, string formBody, CancellationToken ct);
}
```

Three interfaces, because a chain that hides a capability makes the fetch ask "can you hand me the
page" of something that can and be told no.

## Gated hosts

Named in the catalogue, not discovered — discovering costs a guaranteed 403 before every fetch of
that host. Gating is a property of an **address**: PreDB answers its feed over plain HTTP and puts
its search behind a challenge, so a source that is not marked still reaches the solver when one of
its addresses needs it.

## What is visible

Which browser there is and why not, challenge met on which host, cleared or not and after how
long, clearance kept, clearance spent — all to the activity journal, so the dashboard can say "waiting
on eztvx.to, 45s". A page opened for a host goes to the log at Debug.

A solve that gives no clearance is one of two things, and the journal says which: the challenge cleared
and left no cookie, so the host's pages come from the browser; or it was not solved, with the reason — no
browser, the page did not load and why, the challenge still there after the reload
(`BrowserSolver.WhyUnsolved`). The run's clearance pass counts the second as not cleared and closes with
"3 cleared, 1 not cleared, and the browser closed". Until 27 December 2026 it wrote both down as cleared.
