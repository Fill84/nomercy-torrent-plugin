# The challenge solver

The plugin starts a Chrome of its own through the server's process facade (`IPluginContext.Process`)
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

**The plugin's own Chrome is a real window placed off the screen** (`--window-position=-32000,-32000`).
The server starts a program with no shell and its output redirected, and nothing else: it can put no
desktop of its own around a program a plugin starts. So the window is Chrome's own, and it is moved
where nobody sees it. Not checked: whether the Windows taskbar shows a button for it.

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

Started on port nought, Chrome sets `navigator.webdriver`; the challenge then does not clear by itself but
puts up a "Verify you are human" box and waits for a click nobody makes.

- **How the server starts its Chrome is the server's**, so the plugin starts its own. The owner's decision
  of 27 December 2026: it is solved from the plugin, not asked of the server. The last row of the table is
  what the plugin does.
- **On a server where the owner has not approved that Chrome**, the server's browser is used as before,
  and every source behind a challenge waits out its challenge and is reported as not cleared. The
  Sources page and the activity journal say what to approve.
- **Not measured:** Linux, for either browser.

## The browser

The plugin's own Chrome (`Solver/OwnChrome.cs`, `Solver/OwnChromeTabs.cs`):

- **Started at a tab's first navigation**, never at the ask, by the name of the granted file. Arguments:
  `--remote-debugging-port=<a free loopback port, never 0>`, `--remote-debugging-address=127.0.0.1`,
  `--user-data-dir=<data folder>/chrome-profile`, `--no-first-run`, `--no-default-browser-check`,
  `--disable-background-mode`, `--window-position=-32000,-32000`, `--window-size=1280,1024`,
  `--disable-features=CalculateNativeWinOcclusion`, `--disable-backgrounding-occluded-windows`,
  `--disable-renderer-backgrounding`, `about:blank`. The last three switches keep a window nobody can see
  from being slowed down, which matters on a locked server. No `--headless`, no `--enable-automation`.
- **The profile is kept between runs.** A kept profile keeps its cookies and needs no clearing up.
- **Asked where its control channel is** on the port the plugin chose:
  `GET http://127.0.0.1:<port>/json/version` names the WebSocket in `webSocketDebuggerUrl`. It is asked
  every 150 ms until it answers, and an address that is not on this machine is refused. No file can say
  this: Chrome writes its port file only when it was given port 0 (measured 27 December 2026: started on a
  named port it ran for 60 seconds, filled its profile and wrote none).
- **Spoken to over the DevTools protocol** (`Solver/DevTools/`), on that WebSocket. A command unanswered for 30 seconds fails; a closed channel
  fails everything waiting. `Runtime.enable` is never sent: nothing needs it, and a site sees an automated
  browser by it.
- **One Chrome, one page per host**, kept for the run. A second host opens a second page.
- **At the run's end** `Browser.close`, up to 5 seconds for the exit, then the process tree is killed. The
  server kills it too when the plugin stops.
- **A Chrome that will not start** is not started again until the run ends, and the failure carries the
  last lines Chrome wrote. It has 60 seconds to name its control channel.
- **The cookie is asked of the network** (`Network.getCookies`): `cf_clearance` is HttpOnly.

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

## Finding and being granted a Chrome

The server runs only the exact file the owner approved. So the plugin finds a Chrome and asks for it
(`Solver/ChromeGrant.cs`).

- Looked for, in order, each only if the file is there. On Windows `Google\Chrome\Application\chrome.exe`
  under `%ProgramFiles%`, `%ProgramFiles(x86)%` and `%LOCALAPPDATA%`, then any `chrome.exe` under the data
  folder's `browser/` (the plugin's own download of before October 2026). On Linux
  `/usr/bin/google-chrome`, `/usr/bin/chromium`, `/usr/bin/chromium-browser`, then any `chrome` under
  `browser/`. **Nothing is downloaded.**
- The manifest names `process.spawn`, and the owner approves the capability and the file. The plugin asks
  for the file once per plugin lifetime, at the start of a run's clearance pass, with the reason: "Started
  out of sight to get past the challenge some sources put up. Without it 1337x, TorrentBay, EZTV and the
  other sources behind a challenge are not read."
- **On Linux** the own Chrome is used only when the server's environment has a `DISPLAY`: it is a real
  window and nothing here starts an X display. **Linux was not measured.**
- A refusal to start it (the capability not approved) is kept for the rest of the run and forgotten at its
  end, so an approval takes effect on the next run without a restart.

## Which browser a run uses

The plugin's own Chrome when one is granted and on disk; otherwise the server's browser
(`Solver/ChallengeBrowser.cs`). The sources behind a challenge are off only when neither can hand out a
tab.

| Standing | What the owner is told |
| --- | --- |
| A Chrome was found and is not approved | "The sources behind a challenge are read in a Chrome this plugin starts out of sight. Approve it on the plugin's page in the server's dashboard: {path}." |
| No Chrome found, and the server has no browser | "The sources behind a challenge need a Chrome on this server, and none was found. Install Google Chrome; the plugin then asks to use it." |
| The server refused to start it | the server's refusal, then "so sources behind a challenge are off." — or "so the server's browser is used instead." where it has one |
| No own Chrome possible here, and the server has no browser | the server's reason, then "so sources behind a challenge are off." |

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
