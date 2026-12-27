# The torrent client

The plugin has its own. The BitTorrent protocol is written in this repository — no third-party
torrent library. Only the .NET base library: sockets, files, SHA-1, cryptography.

It lives in `NoMercy.Plugin.TorrentDownloader.Bittorrent`, which references nothing else in the
solution and is tested against captured wire bytes.

0.3.4 already had bencode, torrent metadata, magnets, HTTP and UDP trackers, the peer handshake and
messages, metadata exchange, the bitfield, a piece store, a verifier, resume data, a swarm
coordinator and a piece server. It had **no** DHT, peer exchange, local discovery, rate limits,
seeding policy, port mapping, choking, rarest-first or endgame. 0.4.0 has all of it.

## Specs implemented

| Part | Spec |
| --- | --- |
| Bencode | BEP 3 |
| `.torrent`, info hash | BEP 3 |
| Magnet links | BEP 9 |
| Metadata from peers | BEP 9 (`ut_metadata`) |
| Peer wire protocol | BEP 3 |
| Extension protocol | BEP 10 |
| HTTP tracker announce and scrape | BEP 3, compact peers BEP 23 |
| UDP tracker announce and scrape | BEP 15 |
| DHT | BEP 5 |
| Peer exchange | BEP 11 (`ut_pex`) |
| Local peer discovery | BEP 14 |
| Private torrents | BEP 27 |
| Message stream encryption | MSE/PE |
| Port mapping | UPnP IGD, NAT-PMP — always asked, never drawn |
| Fast resume | own format |

## The port

`Core` never sees the implementation:

```csharp
public interface ITorrentEngine
{
    Task<TorrentHandle> AddAsync(TorrentRequest request, CancellationToken ct);
    Task<IReadOnlyList<TorrentStatus>> StatusAsync(CancellationToken ct);
    Task PauseAsync(string infoHash, CancellationToken ct);
    Task ResumeAsync(string infoHash, CancellationToken ct);
    Task RemoveAsync(string infoHash, bool deleteFiles, CancellationToken ct);
    Task<IReadOnlyList<TorrentFile>> FilesAsync(string infoHash, CancellationToken ct);
}

public sealed record TorrentRequest(
    string Source,                    // magnet URI or a .torrent URL
    IReadOnlyList<string> Trackers,   // merged from every indexer that had it
    string DownloadFolder,
    long? ExpectedBytes);

public sealed record TorrentStatus(
    string InfoHash, string Name, TorrentState State,
    long BytesDone, long BytesTotal,
    double DownloadRateBytesPerSecond, double UploadRateBytesPerSecond,
    int Peers, int Seeds, double Ratio, TimeSpan? Eta, string? Error);

public enum TorrentState
{
    FetchingMetadata, Checking, Downloading, Seeding, Stalled, Paused, Stopped, Error
}
```

`FetchingMetadata` and `Stalled` are their own states. A magnet has no file list until metadata
arrives, and reporting that as "0% downloading" makes a torrent that will never resolve look like
one about to start.

## Bencode

Reader and writer over `ReadOnlySpan<byte>`. Bencode is byte-oriented: a name can be non-UTF-8, and
the info hash is SHA-1 over the **raw bytes of the `info` dictionary as they arrived**. Decoding to
a string and re-encoding gives a different hash and every peer refuses the handshake. The reader
records the byte range of `info` while parsing.

## Metadata

`.torrent`: `info.name`, `info.piece length`, `info.pieces` (20 bytes each), `info.length` or
`info.files`, `announce`, `announce-list`, `info.private`.

Magnet: `xt=urn:btih:` in hex (40 chars) or base32 (32 chars), `dn`, every `tr`.

A magnet has no `info`. It is fetched over BEP 9: handshake, extension handshake advertising
`ut_metadata`, request the metadata pieces, verify SHA-1 against the info hash. A peer whose
metadata does not hash correctly is dropped.

Metadata that has not arrived within `MetadataTimeoutMinutes` fails the torrent, blacklists the hash
with the reason, and returns the episode to missing.

The other half of BEP 9 is answered too. A peer whose handshake advertises the extension protocol is
sent our extension handshake, with `metadata_size` when the torrent is private; a `ut_metadata` request
from it is answered with that piece of the info dictionary, byte for byte as it was read, under the id
the peer's own handshake named. On a public torrent the size is not claimed and a request is rejected,
because the metadata is bytes like any other (§ Uploading). Until 20 October 2026 the client only ever
asked: a client holding a magnet for a torrent this one had whole sat at `FetchingMetadata` for as long
as this one was its only seed, so one instance could not seed a magnet to another.

## Trackers

**HTTP** — GET with `info_hash`, `peer_id`, `port`, `uploaded`, `downloaded`, `left`, `compact=1`,
`event`. Bencode response with `interval` and `peers`; peers are usually compact — six bytes each,
four for the address and two big-endian for the port.

**UDP** — connect (magic `0x41727101980`, transaction id), then announce. A connection id lives one
minute. Retry backoff is `15 * 2^n` seconds, up to eight tries.

Announce at `interval`, and on `started`, `completed`, `stopped`. Every tracker in the merged list is
announced to in parallel; one failing does not stop the others.

## Peer wire

Handshake: `19` `BitTorrent protocol` `8 reserved` `info_hash` `peer_id`. Reserved bit `0x100000` on
byte 5 advertises the extension protocol; bit `0x01` on byte 7 advertises DHT.

Messages: `choke`, `unchoke`, `interested`, `not interested`, `have`, `bitfield`, `request`, `piece`,
`cancel`, `port`, `extended`. Blocks are 16 KiB, with up to `PipelineDepth` requests in flight per
peer, adjusted to that peer's rate.

A peer sending a block nobody requested is dropped. A piece failing its SHA-1 is discarded and the
peers that contributed are penalised; two failed pieces bans a peer for the session.

## Encryption

MSE/PE: Diffie-Hellman key exchange, RC4 stream, both `1` (plaintext) and `2` (RC4) crypto methods
offered. Allowed, never required — a peer that refuses it is still used in plaintext. Outgoing
connections try encrypted first and fall back.

## Piece picking

- **Rarest first**, from bitfields and `have` messages.
- **Random among the first four pieces** at the start, so something can be verified early.
- **Endgame**: below `EndgamePieces` remaining, request outstanding blocks from every unchoked peer
  and cancel the losers.
- Blocks within a piece are requested in order so the piece completes and can be verified.

## Choking

**There is none, and that follows from the upload rule.** On a public torrent nothing is ever
uploaded, so every peer is left choked and there is nothing to decide. On a private one the owner
wants to give back as much as the tracker will credit, so every peer is unchoked — a round that
picked four would spread the owner's upload over fewer peers, which is the opposite of what they
want from it. `MaxUploadRate` is what caps the total.

This replaces tit-for-tat, which was written and tested in Sprint 6 and never wired to anything.
Decided 22 August 2026, when the owner found their client uploading to a public swarm.

## DHT

Kademlia over UDP on the same port. Routing table of 160 buckets, split on insert, `k = 8`.
`ping`, `find_node`, `get_peers`, `announce_peer`. Bootstrapped from the shipped node list on first
run, then persisted to the data folder and reloaded, so a restart does not start from nothing.

**The shipped node list**, which nothing said before `S5-09` and which was measured rather than
copied. On 18 August 2026 these answered a `ping` from a machine here:

- `dht.transmissionbt.com:6881`
- `dht.libtorrent.org:25401`

`router.bittorrent.com:6881` and `router.utorrent.com:6881` — the two everybody quotes — answered
nothing at all. The captured packets in `tests/fixtures/dht-*.bin` came from the first of the two
that did.

What is persisted is the node list **and this client's own node id**. An id that changes on every
restart is a client every other table has to learn again, and every `announce_peer` it ever made is
thrown away with it.

A torrent whose metadata says `private` never touches the DHT.

## Peer exchange and local discovery

`ut_pex` over the extension protocol: added and dropped peers read and offered, at most once a
minute per peer. Local peer discovery announces on the multicast group and reads other announces.

Both disabled for a private torrent.

## Disk

- Files created sparse at full size; the host marks them sparse (`IPluginStorage.MarkSparseAsync`, media-server #609), so the plugin makes no native call.
- The free space is checked against what will be fetched, the moment the file list is known. A torrent that
  does not fit is stopped, and its release is refused for six hours, not for ever: the room is about the disk
  that evening, not about the torrent (the owner's choice, 16 October 2026).
- Writes through a bounded buffer, flushed per completed piece.
- SHA-1 verification before a piece counts as done.
- Reads for uploading from a small LRU cache.
- A multi-file torrent is one byte stream across files; a piece can straddle a boundary.

## Fast resume

Written on a clean stop and every `ResumeInterval`: info hash, the bitfield of verified pieces,
bytes up and down, and each file's size and modification time.

On load, a file whose size or timestamp does not match is re-verified. A crash costs one interval of
verification, not the whole torrent.

## Rate limits

Token buckets: one global pair, one pair per torrent, refilled on a timer and drained by every read
and write. `MaxDownloadRate` and `MaxUploadRate` from settings, live-adjustable, zero meaning
unlimited. The limit is on the line and not on a torrent, so one bucket for each direction is shared
between every torrent. It holds one second's worth, so a burst of blocks goes through unharmed while
the average comes out at the number the owner typed.

## What is downloaded

**Video files, and nothing else.** The list of what counts is a whitelist in
`Staging.VideoExtensions`; a type that is not on it is not downloaded, whatever it is. Samples are
not downloaded either — a video under 50 MB beside something bigger, or any file with `sample` in
its path.

The choice is made when the metadata arrives, before a byte is asked for. The wanted files become a
mask of pieces and the picker offers nothing outside it. A piece straddling a wanted file and an
unwanted one is fetched, because a piece is the smallest thing a swarm hands over; the fragment of
the neighbour that comes with it is never staged.

A torrent with no video file in it is **refused**: it is paused, the reason is recorded against the
grab, and nothing of it is downloaded. That is the shape a fake release takes — on 22 August 2026
one was a 1.2 GB executable named after an episode, and it downloaded to completion because the only
thing that knew what a video file was ran afterwards rather than before.

Progress is measured against what is being downloaded, not against what the torrent weighs.

## Requests

Four pieces are asked of a peer at a time. One at a time leaves it idle for a round trip between
finishing one piece and being asked for the next.

A piece is marked as on its way when it is requested, and the picker offers nobody a piece already
on its way. **A piece that has not been answered for a minute is given back**, along with whatever
was assembled of it. Without that the mark is only ever cleared by the piece arriving or failing its
hash, so a peer that took a request and went quiet kept that piece for the rest of the run — and
with peers joining and leaving the marked pieces pile up until the picker has nothing to offer
anybody. That is a download sitting at nought bytes a second with seeds on it, which is what
happened on 22 August 2026.

Every request this client makes is made in answer to a message, so nothing is given back, and nobody
is asked for what came back, while no message arrives. Each connection therefore has a beat — a quarter
of the patience above — on which the sweep runs and the peer is asked for what it can be asked for.

**A peer that let a request rot is asked for one piece at a time until it shows it is there.** The
beat asks the peer it beats for, and that was the very peer that had just let its pieces rot. Measured on
27 December 2026 with three peers that stayed connected, unchoked and silent: each was asked for four
fresh pieces every time its four were given back — twenty-four requests in six seconds on a patience of
one. A peer that is gone but has not hung up so kept a pipeline of pieces out of everybody else's reach
for as long as it stayed, and at the end of a download the last pieces went round between such peers.
Now such a peer is marked quiet when a piece asked of it is given back. A quiet peer is asked for one
piece, and for that one only once a patience has gone by since it went quiet or was last asked: one
request in a patience where there were four at every beat. It gets its pipeline back once it sends a
block, late or not, or unchokes again. It is not hung up on: a block may be on its way, and what it has
still counts for which pieces are rare. A peer that is only slow loses the mark with its next block.

**One piece, and not none.** The first form of the rule asked a quiet peer for nothing until it sent a
block, and a peer that is asked for nothing has no block to send. A peer that had only lost what it was
asked — a full request queue, a choke — was left out for good, and with one seed the download stood still
with a peer connected (found by a read on 27 December 2026, before any version carried it;
`AbandonedRequestTests.ADownloadFromOnePeerThatLostItsFirstRequestsStillFinishes`).

**A choke gives the peer's pieces back there and then.** A peer that chokes drops what it was asked.
Its pieces stayed claimed until they rotted, so a peer that unchoked again inside the patience found its
pipeline full and was asked nothing, and the claims it could no longer answer were then counted against
it. Now the choke frees them, what was assembled of them goes with them, and the unchoke asks afresh.
At the end of a download only the claim is freed: every piece is then asked of every peer that has it,
so what is assembled may be another peer's work and stays for it to finish
(`AbandonedRequestTests.AtTheEndAChokeDoesNotThrowAwayWhatAnotherPeerIsSendingOfThatPiece`).

## Uploading

**A public torrent never uploads.** Not while it is downloading, not once it is finished. A peer on
a public torrent is never unchoked and a request from one is never answered, so its ratio stays at
nought.

This is the owner's rule, decided on 22 August 2026 after the Downloads page showed a public torrent
at 0.2% downloaded with a ratio of 0.17. It costs download speed: a swarm reciprocates, and a client
that gives nothing back is choked by the peers that notice. That is the trade the owner chose.

Only a torrent whose metadata says `private` uploads, because there the tracker keeps an account of
what the owner has given back and a client that took without giving would cost them it. The metadata
a peer asks for over BEP 9 is uploading too, and follows the same rule (§ Metadata).

## Seeding

A private torrent seeds until `SeedRatio` **or** `SeedHours`, whichever comes first. A public one is
finished the moment it is complete: nothing is ever uploaded on a public swarm, so staying in one
gives nothing to anybody while costing a connection. It is stopped, not removed — the files stay
where they are and staging takes them from there.

## One release under two hashes

The same release name under two info hashes is one file cut into two torrents. **Only the winning
torrent is offered to the client, and no other hash of the same release is started**
(`docs/specs/indexer-search.md`): results of one hash are merged into one torrent, and of two hashes
the one the most indexers list wins.

From the owner's decision of 11 September 2026 until 15 September 2026, **both started together, and
the first to finish was kept**, because which swarm delivers first cannot be told from a listing:

- The cycle took the best copy, then every other copy with the same release name and an info hash
  of its own, for the same episodes. Only a copy whose row named its hash was taken this way.
- A second copy downloaded into `<incomplete folder>/<INFO HASH>`, written down with its grab. Two
  torrents of one release carry one name, and a torrent writes under its own name in the folder it
  is given, so in one folder they would write one path.
- The first copy to finish was staged and dispatched. Every other copy of that release for those
  episodes was stopped, its files deleted, and its grab written **lost**, with a line in the
  history. Lost is not failed: the copy was not refused, and its episodes were not put back to
  missing, because the winner was delivering them.
- A copy was never left to finish and seed. Nothing is uploaded on a public swarm (see
  **Uploading**), so a loser left running gave nothing to anybody and cost the disk twice.

No new grab is given a folder of its own. `grabs.folder` is still read: a download an earlier version
put in a folder of its own is staged from that folder and added back into it after a restart.

## Stalls

No progress **and** no peers for `StallMinutes`: the torrent is stopped, the reason is recorded
against the grab and the episode returns to missing. Progress with no peers is not a stall; peers with no
progress for a minute is not either.

**A torrent that cannot complete is stopped too** — GitHub issue #2, since 14 October 2026. A wanted
piece still missing that no connected peer holds — swarm availability below one — for `StallMinutes` on
end: the torrent is stopped with a reason that says it cannot complete, the client gives up on it
(`GaveUp`), and a transfers pass refuses its hash for six hours like any failed download and returns the
episode to missing.

*On end* is measured by readings of what the connected peers hold (`TorrentSession.Holding`: how many
peers, and how many still-wanted pieces none of them has), taken while the session runs:

- A peer joining or leaving the session asks for a reading a minute later — late enough that a new peer
  has said what it has — and while a window is open there is a reading every minute. Never more than one
  reading a minute per torrent: a reading walks every piece against every peer under the session's lock.
- A reading with no peer connected neither opens a window nor closes one. No peer at all is the stall
  rule's case, under its own reason.
- A reading with a peer connected and a needed piece none of them holds opens a window, if none is open.
- A reading where every needed piece is held by some connected peer closes the window.
- At the window's end (its start plus `StallMinutes`) the torrent is stopped only if a reading at that
  moment, with a peer connected, still finds a needed piece nobody holds — and no reading in between
  closed the window. Otherwise nothing is stopped; a window whose end found nobody connected is decided
  by its next reading.

Progress on other pieces does not move the window's end: a piece arriving from one peer says nothing about
the pieces only a departed peer had. Before 14 October 2026 was out the window was read once, at its
end, and opened the moment the session did — so a seed connected for the first twenty-nine minutes was
invisible and a healthy download could be stopped; that is what the readings replaced.
`PiecePicker.Availability` cannot answer any of this: the session adds a peer's pieces to the picker for
one pick and takes them away again, so between picks it counts nobody.

## Nothing is done on asking

`StatusAsync` reads and changes nothing. It used to be the client's whole housekeeping — expiring a
magnet, noticing a stall, noticing a completion, the concurrency limit and the resume write all ran
inside it and nowhere else — so a page being drawn did the client's work, and the transfers job ran
every minute to make sure something drew. Each now runs when its own moment comes:

| Work | When |
| --- | --- |
| No video file in it, not enough disk | the run settles what it holds (`TorrentRun.Opened`) |
| Completion and the seeding policy | the last piece verifies (`Finished`), and the session saying the ratio has been given back |
| The concurrency limit | add, settle, finish, pause, resume, remove |
| Resume files | a piece verifies, a run settles, a torrent finishes, the owner pauses one |
| Metadata timeout, stall, cannot complete, seed hours | the torrent's one deadline |

**One deadline per torrent.** Three things cannot be told by an event, because they are about
something not happening: nobody serves a magnet's metadata, nothing arrives for `StallMinutes`, and
`SeedHours` passes. Each torrent holds one timer set to the earliest of what it owes, and a verified
piece pushes the stall deadline back. Since 14 October 2026 (issue #2) it also owes the readings of what
its peers hold (§ Stalls): one a minute after a peer joins or leaves, one every minute while a window is
open, and the window's end — none of which a verified piece pushes back. So a running download's timer
goes off only for those readings; with peers coming and going and every needed piece held, that is
once a minute at most and decides nothing. A client holding nothing has no timer at all.

## The client always answers

Everything the pages and a transfers pass ask the client — status, what the pages draw — is
answered under the client's own lock, and so is everything a run is asked.
**Nothing that reads the disk runs under either lock.** Opening a session reads and hashes every
byte already on disk, minutes for a season pack: it runs on the run's own thread, started by its
announce loop after that loop has left the client's lock, and a run decides "nothing in it is
wanted" at that moment rather than when it is asked. A client asked about a torrent whose session is
opening answers what it knows so far. A peer that dials in while the session is opening is taken
on at once and its conversation waits for the session as a task, holding no thread and no lock:
waited for as an event from inside the run's lock, it and the pass that would wake it waited on
each other for ever, and everything behind the run's lock with them.

The page heartbeat looks at the client once a second and says "moved" where what the pages draw has
changed. One look at a time: a tick that finds the last look still out is dropped rather than queued
behind the same lock, and the look runs on a thread of its own, never the timer's. A client that has
not answered for thirty seconds is said so once in the log, and its return is said once, so a hang
has a first line and a last line. On 7 September 2026 it had neither: every tick sat down behind a
held lock on a new thread, the server made a thread a second for ninety minutes, and nothing in the
log said so.

## Ports

`ListenPort` from settings, TCP and UDP. **6881 by default** — 6881 to 6889 is the BitTorrent
default; 51413 is Transmission's and is only what this plugin happened to ship with. A settings file
that names a port keeps it, so no existing install moves.

The router is asked to open that port with **UPnP IGD**, falling back to **NAT-PMP**, on every
start. There is no setting for it any more and its answer is never drawn: it is logged at debug and
nothing else.

**Because a mapping refusal says nothing about whether the port is open.** It says the router would
not open it *by itself*. On the owner's network neither protocol has ever answered while 51413 has
been forwarded by hand since August — so the Settings page's one notice, "the router would not open
port 51413, forward TCP and UDP 51413 by hand", was the only thing on that page that was untrue.
A notice that is always wrong is how an owner learns to read past every notice.

So the page says one of three things, and only one of them is a warning:

| State | Shown | When |
| --- | --- | --- |
| Open | the port, plainly | something outside has got through |
| Not known yet | the port, plainly | nothing has proved it either way |
| Shut | the port, with a warning | a live check asked and it did not answer |

`PortState` holds those three and `BittorrentEngine.PortCondition` derives them from one fact:
whether any peer has ever arrived on the listening socket. Nothing else may set `Open`, and
`Mapped` is deliberately not consulted.

**An idle server reads *not known yet*, and that is the honest answer.** `Shut` is built and set by
nobody: `INetworkDiscovery.IsPortOpenAsync()` exists on the host but is wired to the server's own
external web port. **media-server #52** asks for an overload taking a port and **#53** for the seam
a plugin reaches it through. #53 is the one that matters now: contract 12 hands a plugin no container,
so the check has to arrive as a facade on `IPluginContext` — the plugin no longer has, and must not
take, a way to resolve the server's own services. Until both land the port says "not known yet", which
is the honest answer.

## Private torrents

When `info.private` is 1: no DHT, no peer exchange, no local peer discovery, announce only to the
torrent's own trackers, and it is the only kind of torrent this client uploads on — see
**Uploading**. The passkey is read through `IPluginSecretStore` and never appears in a log
line, an error message, a page, or the activity journal.

## Around the transfer

| Concern | Rule |
| --- | --- |
| Where files land | the incomplete folder while downloading, then staged to the intake folder |
| Which file is the episode | the largest video; samples, subtitles and NFOs ignored |
| How many at once | `MaxConcurrentDownloads`, default 5. The rest wait and report as **queued**, oldest first. A finished torrent does not hold a slot: it is seeding, not downloading. |
| Trackers | `DefaultTrackers` plus every tracker the find stage merged |

## Lifecycle

```
Initialize  → sockets bound, port mapped, DHT bootstrapped, resume loaded
Grab        → AddAsync(...) → info hash
Transfers   → StatusAsync() → one row per torrent
Complete    → the largest video staged, the encode dispatched
Encoded     → the library has the episode, so every copy of it is deleted
Dispose     → announce stopped, resume written, sockets closed, mapping removed
```

Started once when the plugin initialises, stopped once on dispose. Not per cadence.

## Resume

The resume file is written every `ResumeIntervalSeconds` and on a clean stop. Nothing called for it
at all until 23 August 2026: it was read on every add and written by nothing, so no resume file ever
existed outside a test.

**A torrent with no resume file is hashed off the disk**, not taken to have nothing. Believing there
is nothing there costs the whole download — the owner restarted with twenty-three finished episodes
on disk and watched them go back to 54.8%, 15.2% and 14.5%, fetching gigabytes they already had, and
none of them could ever be staged because none of them was ever complete again. A folder with
nothing in it is not read, so a fresh torrent pays nothing for this.

## Metadata is written down

A torrent's info dictionary is kept beside its resume file as `<HASH>.info`, the moment it is known.
On the next start it is read from there and the swarm is never asked again — the file is refused if
it does not hash to the hash it is filed under.

Without it every magnet asks the swarm for its file list after every restart, and a swarm that has
gone quiet cannot answer: on 23 August 2026 thirty-three grabs were failed for want of a file list
for files that were already complete on disk.

## Recovery

| Situation | What happens |
| --- | --- |
| in the store, in the engine | carry on |
| in the store, not in the engine | re-added from its magnet, resume intact |
| in the engine, not in the store | stopped, files kept, logged |
| finished while the server was down | whole on disk when it is re-added, so `Completed` is raised as it opens, and it is staged and dispatched from there |
| given up on by the client | `GaveUp` is raised where the deadline or the refusal decides it, and the pass it starts fails the grab and removes the torrent |

## What is visible

Metadata fetch started and from how many peers, metadata timed out, verification progress, download
progress with rate, peers and seeds, ratio while seeding, stall detected, paused, resumed,
completed, staged, port mapping succeeded or failed, error in its own words — all to the activity
journal.
