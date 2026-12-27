namespace NoMercy.Plugin.TorrentDownloader.Bittorrent;

/// <summary>One reading of what the connected peers hold.</summary>
/// <param name="Peers">How many peers are connected.</param>
/// <param name="Unheld">How many of the pieces still wanted none of them holds.</param>
public readonly record struct PeerHolding(int Peers, int Unheld);

/// <summary>What one torrent is doing, from the inside.</summary>
/// <param name="Verified">How many pieces are on disk and hashed.</param>
/// <param name="Pieces">How many there are.</param>
/// <param name="BytesDone">How much of it is verified.</param>
/// <param name="Leechers">
/// How many of the connections are leechers — a peer that does not have all of
/// it. Counted, never worked out from the others: seeds and leechers are two
/// populations and subtracting one from the other ties them together again.
/// </param>
/// <param name="Peers">How many connections are up.</param>
/// <param name="Seeds">How many of those have the lot.</param>
/// <param name="Askable">
/// How many of the connected peers have unchoked this client <em>and</em> hold at
/// least one piece it still wants. It is the number that says whether a torrent
/// standing still is the swarm's doing or this client's: peers that will not talk
/// and peers with nothing to offer both leave it at nought, and so does a client
/// that is not asking, and only this tells them apart.
/// </param>
/// <param name="ChokedBy">
/// How many of those will not send anything. A peer starts choked by BEP 3 and
/// stays that way until it says otherwise; on a public torrent this client never
/// unchokes anybody, so a well-behaved peer has no reason to unchoke it either.
/// Thirty peers none of which will talk and thirty that are merely slow look the
/// same without this.
/// </param>
/// <param name="Downloaded">Bytes of pieces that have arrived, good and bad.</param>
/// <param name="Uploaded">Bytes of pieces that have gone out.</param>
/// <param name="WantedBytes">
/// How much of the torrent is being downloaded. Only the video files are, so on
/// a torrent that carries anything else this is smaller than the torrent —
/// and it is the number a percentage has to be taken against, or a download
/// that has everything it wants shows as nine tenths done for ever.
/// </param>
public sealed record SessionProgress(
    int Verified,
    int Pieces,
    long BytesDone,
    int Peers,
    int Seeds,
    int Leechers,
    int ChokedBy,
    int Askable,
    long Downloaded,
    long Uploaded,
    long WantedBytes)
{
    /// <summary>Whether every wanted piece is verified.</summary>
    public bool Complete => BytesDone >= WantedBytes;
}

/// <summary>
/// One torrent, running: the parts of this client joined up.
/// </summary>
/// <remarks>
/// <para>
/// The picker says which piece, the assembly verifies it, the disk takes it,
/// the bitfield and the resume file follow, and the peers are told. Every one
/// of those was built and tested on its own in Sprint 5; this is the loop that
/// drives them, and without it none of them ever runs.
/// </para>
/// <para>
/// It owns no sockets. A connection arrives already introduced, from whatever
/// dialled or accepted it, so the same session serves a peer on this machine
/// and a peer across the world — and a test can put two of them together over a
/// pipe.
/// </para>
/// </remarks>
/// <param name="torrent">What the <c>.torrent</c> says.</param>
/// <param name="disk">Where the pieces are written and read.</param>
/// <param name="verified">What is already on disk and hashed.</param>
/// <param name="wanted">
/// Which pieces to download, or null for all of them. The owner's rule is that
/// only video files are downloaded, and the caller is the only thing that knows
/// what a video file is — the engine deals in pieces.
/// </param>
/// <param name="patience">
/// How long a piece may sit unanswered before it is offered to somebody else.
/// </param>
/// <param name="time">Where now comes from, so a test can hand in its own.</param>
/// <param name="limits">
/// The owner's rate limits, shared with every other torrent, or null for none.
/// </param>
/// <param name="met">
/// Told about peers this session was offered by the ones it is talking to, or
/// null to ignore them. It is handed up rather than acted on here, because
/// this session owns no sockets.
/// </param>
/// <param name="log">
/// Where the decisions about pieces are said — a piece that failed its hash, the endgame — or null for
/// nowhere. GitHub issue #7: a download stuck at nought per cent had not one line about its pieces.
/// </param>
public sealed class TorrentSession(
    TorrentMetadata torrent,
    TorrentDisk disk,
    Bitfield verified,
    Bitfield? wanted = null,
    TimeSpan? patience = null,
    TimeProvider? time = null,
    RateLimits? limits = null,
    Action<IReadOnlyList<PeerAddress>>? met = null,
    IEngineLog? log = null) : IDisposable
{
    /// <summary>Where this session says what it decided about pieces.</summary>
    private readonly IEngineLog _log = log ?? EngineLog.Silent;

    /// <summary>Whether the endgame has been said, so it is said once.</summary>
    private bool _endgameSaid;

    private readonly PiecePicker _picker = new(torrent.PieceCount, PiecePicker.DefaultEndgamePieces, wanted);
    private readonly Dictionary<int, PieceAssembly> _building = [];

    /// <summary>Which peer each piece being built was claimed for.</summary>
    /// <remarks>
    /// <see cref="Pipeline"/> says how many pieces are asked of one peer at a
    /// time, and it was counted per call rather than per peer. The asking runs
    /// on every message a peer sends, and each run claimed up to four more
    /// pieces — a buffer the size of a whole piece each, held until the piece
    /// arrived, failed its hash, or sat unanswered for the abandon patience of
    /// a minute. A peer that talks without sending blocks therefore walked this
    /// client through the entire file list: on 30 August 2026 a 36.1 GB season
    /// pack put the media server at 45 GB of memory while showing nought per
    /// cent, because it had claimed a buffer for very nearly every piece of
    /// itself.
    ///
    /// So the count is per peer now, and this is what it is counted from.
    /// </remarks>
    private readonly Dictionary<int, PeerConnection> _claimedFor = [];

    /// <summary>When each piece being built last heard anything.</summary>
    private readonly Dictionary<int, DateTimeOffset> _asked = [];
    private readonly PeerTrust _trust = new();

    /// <summary>
    /// What each peer has been asked for, and may therefore send.
    /// </summary>
    /// <remarks>
    /// A block nobody asked for is not a gift: it is memory this process did
    /// not plan to spend, written at an offset nothing is expecting, and the
    /// peer sending it is either broken or trying something. One ledger per
    /// peer, because two peers may hold a request for the same block — the
    /// endgame asks several on purpose.
    /// </remarks>
    private readonly Dictionary<PeerConnection, RequestLedger> _ledgers = [];

    /// <summary>The id each peer asked to be sent <c>ut_metadata</c> messages under, from its extension handshake.</summary>
    private readonly Dictionary<PeerConnection, int> _metadataIds = [];

    private readonly List<PeerConnection> _peers = [];
    private readonly Lock _lock = new();
    private readonly Random _random = new();
    private long _downloaded;
    private long _uploaded;

    /// <summary>
    /// How long a piece may sit unanswered before it is given back.
    /// </summary>
    /// <remarks>
    /// A minute. No document gives a number, so this is the one this client
    /// uses: long enough that a peer feeding blocks slowly over a poor line is
    /// never given up on, short enough that a peer which has gone silent costs
    /// one piece of delay and not the whole download.
    /// </remarks>
    public static TimeSpan DefaultPatience { get; } = TimeSpan.FromMinutes(1);

    /// <summary>
    /// How many pieces are asked of one peer at a time.
    /// </summary>
    /// <remarks>
    /// One piece at a time leaves a peer idle for a whole round trip between
    /// finishing one and being asked for the next, which on a link to another
    /// continent is most of the time. Four is enough to keep it busy without
    /// claiming pieces this client cannot get to.
    /// </remarks>
    public const int Pipeline = 4;

    /// <summary>The torrent this is for.</summary>
    public TorrentMetadata Torrent => torrent;

    /// <summary>What is verified on disk.</summary>
    public Bitfield Verified => verified;

    /// <summary>Whether every piece that is wanted is there.</summary>
    /// <remarks>
    /// Wanted, not every piece. A torrent holding an episode and something else
    /// is finished when the episode is, and a client that waited for the rest
    /// would never stage the file it downloaded.
    /// </remarks>
    public bool Complete => _picker.Missing(verified) == 0;

    /// <summary>Raised once, when the last wanted piece has verified.</summary>
    /// <remarks>
    /// <para>
    /// <strong>This is where a download becomes news.</strong> Until it existed
    /// a completion was only ever <em>noticed</em> — <c>Complete</c> is derived
    /// on demand and <c>BittorrentEngine.Seeded</c> is reached from
    /// <c>StatusAsync</c> and nowhere else — so nothing was staged, no encode
    /// was asked for and no page moved until something happened to ask. The
    /// transfers cadence was set to every minute to hide that.
    /// </para>
    /// <para>
    /// <strong>Raised outside every lock, and that is not a detail.</strong>
    /// `S11-37` was a wait taken under this class's lock that only something
    /// holding the same lock could satisfy, and it stopped the client dead. A
    /// handler here does real work — staging a file, asking the server for an
    /// encode — so raising it under the lock would hand that fault to every
    /// completion.
    /// </para>
    /// <para>
    /// Once. Both ends go on seeding after they are complete, so anything
    /// raised per verified piece would be raised for as long as the session
    /// ran.
    /// </para>
    /// </remarks>
    public event Action? Finished;

    /// <summary>Nought until it has been said, one afterwards.</summary>
    private int _said;

    /// <summary>Raised when a piece has verified, so something really arrived.</summary>
    /// <remarks>
    /// <para>
    /// <strong>What this is for is the stall watch.</strong> There is no event
    /// for "nothing is happening", so a torrent that has died can only be found
    /// by a deadline — and a deadline that a live torrent keeps resetting never
    /// fires at all. This is what resets it, so the client's one timer goes off
    /// only when a download has genuinely stopped.
    /// </para>
    /// <para>
    /// Per verified piece and not per block. A block is sixteen kilobytes and
    /// they arrive in their thousands a second; a piece is the unit this
    /// client's own progress is counted in, and it is what <c>StallWatch</c>
    /// measures. Raised outside the lock, like everything else here.
    /// </para>
    /// </remarks>
    public event Action? Progressed;

    /// <summary>How much given back before the owner's ratio is met, or nought for no limit.</summary>
    private long _enough;

    /// <summary>Told once, when that much has gone out.</summary>
    private Action? _repaid;

    /// <summary>
    /// Says when this torrent has given back what the owner asked of it.
    /// </summary>
    /// <remarks>
    /// A ratio is a number of bytes, and the divisor stops moving the moment a
    /// download is complete — so the moment it finishes, "ratio 1.0" is a known
    /// count of uploaded bytes and nothing has to watch for it. Without this,
    /// the only way to obey a seeding ratio was to keep asking what the ratio
    /// was.
    /// </remarks>
    /// <param name="bytes">How many uploaded bytes meet it.</param>
    /// <param name="said">Told once, outside the lock, when they have gone.</param>
    public void TellMeWhenGivenBack(long bytes, Action said)
    {
        lock (_lock)
        {
            _enough = bytes;
            _repaid = said;
        }

        // A torrent whose ratio was already met before this was asked - one
        // that seeded through a restart - is told at once rather than waiting
        // for an upload that may never come.
        Repaid();
    }

    /// <summary>How many bytes this session is downloading.</summary>
    public long WantedBytes
    {
        get
        {
            long bytes = 0;

            for (int piece = 0; piece < torrent.PieceCount; piece++)
            {
                if (_picker.Wants(piece))
                {
                    bytes += torrent.LengthOfPiece(piece);
                }
            }

            return bytes;
        }
    }

    /// <summary>Where it stands, as a page would say it.</summary>
    public SessionProgress Progress()
    {
        lock (_lock)
        {
            return new(
                verified.Count,
                torrent.PieceCount,
                Bytes(),
                _peers.Count,
                _peers.Count(one => one.Seed),
                _peers.Count(one => !one.Seed),

                // Choked until told otherwise, which is BEP 3 — so this counts
                // the peers that have said nothing as well as the ones that
                // said no, and both mean the same thing: nothing will come.
                _peers.Count(one => one.Choked),

                // Unchoked and holding something still wanted. Counted here
                // rather than worked out on a page, because what is wanted is
                // the verified bitfield and nothing outside this class has it.
                _peers.Count(one => !one.Choked && Wanted(one)),
                _downloaded,
                _uploaded,
                WantedBytes);
        }
    }

    /// <summary>How many peers are connected, and how many of the pieces still wanted none of them holds.</summary>
    /// <remarks>
    /// <para>
    /// Unheld above nought with a peer connected is a swarm availability below one: with the peers there are,
    /// this download cannot finish. GitHub issue #2 — a torrent like that ran until somebody noticed, because
    /// it had peers and the stall rule wants none. The client stops it once this has stayed above nought for
    /// <c>StallMinutes</c>. The peers are counted in the same breath, because a reading with nobody connected
    /// is the stall rule's case and says nothing about this one.
    /// </para>
    /// <para>
    /// Counted from the peers' own bitfields and not from <see cref="PiecePicker.Availability"/>: a peer's
    /// pieces are added to the picker for the length of one pick and taken away again, so between picks the
    /// picker counts nobody at all. Asked at most about once a minute by the client, never per message — it
    /// walks every piece against every peer.
    /// </para>
    /// </remarks>
    public PeerHolding Holding()
    {
        lock (_lock)
        {
            int unheld = 0;

            for (int piece = 0; piece < torrent.PieceCount; piece++)
            {
                if (!verified.Has(piece) && _picker.Wants(piece) && !_peers.Any(peer => peer.Has.Has(piece)))
                {
                    unheld++;
                }
            }

            return new(_peers.Count, unheld);
        }
    }

    /// <summary>Raised when a peer joins the session or leaves it, outside the lock.</summary>
    /// <remarks>
    /// A peer going is the only thing that can leave a wanted piece held by nobody, and a peer arriving the
    /// only thing besides a verified piece that can end that — so these are the moments the client reads
    /// <see cref="Holding"/> again. GitHub issue #2.
    /// </remarks>
    public event Action? PeersChanged;

    /// <summary>Whether this peer holds a piece this client still wants.</summary>
    /// <remarks>
    /// Only the wanted pieces: a torrent whose sample files are skipped is
    /// never complete against its own piece count, and a peer holding nothing
    /// but those has nothing for this client.
    /// </remarks>
    private bool Wanted(PeerConnection peer)
    {
        for (int piece = 0; piece < torrent.PieceCount; piece++)
        {
            if (!verified.Has(piece) && peer.Has.Has(piece) && (wanted is null || wanted.Has(piece)))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Talks to one peer until the torrent is finished or the peer goes.
    /// </summary>
    /// <remarks>
    /// Both halves at once: it asks for what it is missing and answers what it
    /// is asked for. A client that only downloaded would be choked by every
    /// well-behaved peer in the swarm within a minute.
    /// </remarks>
    /// <param name="peer">The peer to talk to.</param>
    /// <param name="ct">Stops the conversation.</param>
    /// <param name="pending">
    /// A read of this peer already under way, from whoever held the connection
    /// before. Awaited as the first message rather than started again: two
    /// reads on one connection take each other's bytes.
    /// </param>
    public async Task RunAsync(PeerConnection peer, CancellationToken ct, Task<PeerMessage?>? pending = null)
    {
        lock (_lock)
        {
            _peers.Add(peer);
        }

        PeersChanged?.Invoke();

        Task? beating = null;

        try
        {
            await peer.SendAsync(new(PeerMessageId.Bitfield, verified.Write()), ct).ConfigureAwait(false);

            if (peer.Introduction.Extensions)
            {
                // Our extension handshake, to a peer whose own handshake said it
                // speaks BEP 10. Without it a peer holding only a magnet never
                // learns the id to ask us for the metadata under, and this
                // client — which fetched metadata from the day it could — never
                // served a byte of it: one instance of it could not seed a
                // magnet to another. Sent again for a peer the run already
                // greeted while fetching, which BEP 10 allows; the size is
                // claimed only where a request for it is answered (Uploading).
                await peer
                    .SendAsync(Extensions.Handshake(TorrentRun.Client, torrent.Private ? torrent.Info.Length : null), ct)
                    .ConfigureAwait(false);
            }

            if (torrent.Private)
            {
                // Unchoked from the start. Choking properly is a decision
                // across every peer at once and belongs to the choking round;
                // refusing everybody until it has run would leave a two-peer
                // swarm silent.
                //
                // A public torrent is never unchoked at all: the owner's rule
                // is that nothing taken from a public swarm goes back out, so
                // there is nobody to promise anything to. A peer starts choked
                // by BEP 3, so saying nothing is the whole of saying no.
                await peer.SendAsync(PeerMessage.Of(PeerMessageId.Unchoke), ct).ConfigureAwait(false);
            }

            if (!Complete)
            {
                await peer.SendAsync(PeerMessage.Of(PeerMessageId.Interested), ct).ConfigureAwait(false);
            }

            await Turn(peer, ct).ConfigureAwait(false);

            beating = BeatAsync(peer, ct);

            // Until the peer goes or the caller stops it. A session that hung
            // up on its own once it was complete would stop seeding the moment
            // it finished, which is the one thing a swarm cannot forgive.
            while (!ct.IsCancellationRequested)
            {
                PeerMessage? message = pending is not null
                    ? await pending.ConfigureAwait(false)
                    : await peer.NextAsync(ct).ConfigureAwait(false);

                pending = null;

                if (message is null)
                {
                    break;
                }

                await Handle(peer, message, ct).ConfigureAwait(false);
            }
        }
        finally
        {
            lock (_lock)
            {
                _peers.Remove(peer);

                // Exactly what was counted for it, which is not what it last
                // said it has if a bitfield arrived since.
                if (_counted.Remove(peer, out Bitfield? counted))
                {
                    _picker.Left(counted);
                }

                // Its ledger goes with it. What it was asked for is not owed by
                // whoever dials in next.
                _ledgers.Remove(peer);
                _metadataIds.Remove(peer);
                _quiet.Remove(peer);

                // And its claims stop counting against it, so the peer that
                // takes its place is not held to a pipeline full of pieces
                // nobody is going to send. The half-built pieces themselves
                // stay where they are: the abandon sweep is what gives those
                // back, and it knows to throw away what was assembled.
                foreach (int piece in _claimedFor.Where(one => one.Value == peer).Select(one => one.Key).ToArray())
                {
                    _claimedFor.Remove(piece);
                }
            }

            PeersChanged?.Invoke();

            if (beating is not null)
            {
                // Waited for rather than dropped: it holds this peer, and a
                // beat still running after the connection is gone asks a
                // disposed socket for a piece.
                await beating.ConfigureAwait(false);
            }
        }
    }

    /// <summary>What this peer has been asked for. Under the lock.</summary>
    private RequestLedger Ledger(PeerConnection peer)
    {
        if (!_ledgers.TryGetValue(peer, out RequestLedger? ledger))
        {
            ledger = new();
            _ledgers[peer] = ledger;
        }

        return ledger;
    }

    /// <summary>What to do with one message from one peer.</summary>
    private async Task Handle(PeerConnection peer, PeerMessage message, CancellationToken ct)
    {
        if (message.Id == PeerMessageId.Extended && message.Payload.Length > 0)
        {
            if (message.Payload[0] == Extensions.HandshakeId)
            {
                // The id this peer wants ut_metadata messages under is whatever
                // it chose, and is in here. Kept per peer: the one that asks is
                // the one that is answered, under its own number.
                if (Extensions.Read(message).MetadataId is int theirs)
                {
                    lock (_lock)
                    {
                        _metadataIds[peer] = theirs;
                    }
                }

                return;
            }

            if (message.Payload[0] == Extensions.OurMetadataId)
            {
                await ServeMetadataAsync(peer, message, ct).ConfigureAwait(false);

                return;
            }
        }

        // Peer exchange, before anything this session itself wants. A swarm is
        // learned from the peers already in it: a tracker's fifty addresses are
        // mostly stale, and without this a download runs on the one or two that
        // answered. Handed up rather than acted on here, because the sockets
        // belong to the run.
        if (message.Id == PeerMessageId.Extended
            && message.Payload.Length > 0
            && message.Payload[0] == Extensions.OurExchangeId
            && met is not null)
        {
            // BEP 27: a private torrent looks for peers on its own tracker and
            // nowhere else, and that holds for peers offered to it as much as
            // for peers it goes looking for. PeerExchange.Read has this guard;
            // this called the static Pex.Read, which has none — so the outgoing
            // half was refused and the incoming half was taken and dialled. A
            // private tracker that catches that bans the account.
            if (torrent.Private)
            {
                return;
            }

            PexUpdate offered = Pex.Read(message);

            if (offered.Added.Count > 0)
            {
                met(offered.Added);
            }

            return;
        }

        lock (_lock)
        {
            Count(peer, message);

            // A block, or an unchoke after a choke: a peer that is there. Whatever it let rot before, it is
            // asked again from here.
            if (message.Id is PeerMessageId.Piece or PeerMessageId.Unchoke)
            {
                _quiet.Remove(peer);
            }

            // A peer that chokes drops what it was asked, so its pieces are free from this moment and not
            // from when they would have rotted. Kept, they filled its pipeline when it unchoked again, it was
            // asked nothing, and what it could no longer answer then counted against it.
            if (message.Id == PeerMessageId.Choke)
            {
                GiveBack(peer);
            }
        }

        switch (message.Id)
        {
            case PeerMessageId.Piece:
                await Took(peer, message, ct).ConfigureAwait(false);
                break;

            case PeerMessageId.Request:
                await Serve(peer, message, ct).ConfigureAwait(false);
                break;

            default:
                // Something this client has no use for. Dropping the peer over
                // it would cost a connection for no reason.
                break;
        }

        await Turn(peer, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// What each connected peer's pieces are counted as in the picker, so a peer is taken out exactly as it was
    /// put in.
    /// </summary>
    /// <remarks>
    /// Availability is every connected peer's at once. It used to be added for the one peer a message came from,
    /// picked from and taken out again, so every piece that peer had was as rare as every other, a peer still
    /// choking was never counted, and rarest-first picked at random (<c>S14-04</c>, <c>RarestFirstTests</c>).
    /// </remarks>
    private readonly Dictionary<PeerConnection, Bitfield> _counted = [];

    /// <summary>
    /// The peers that let a request rot, and when each last did or was last asked. Under <c>_lock</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A piece that sat unanswered is given back (<see cref="Abandoned"/>), and the beat that gives it back
    /// asks the peer it is beating for. That was the very peer that let it rot: measured on 27 December 2026,
    /// three peers that stayed connected, unchoked and silent were each asked for four fresh pieces every
    /// time their four came back — twenty-four requests in six seconds on a patience of one. A peer that is
    /// gone but has not hung up so kept a pipeline of pieces out of everybody else's reach for as long as it
    /// stayed, and at the end of a download the last pieces went round between such peers.
    /// </para>
    /// <para>
    /// So such a peer is asked for one piece at a time and not for four, and for that one only once a
    /// patience has gone by since it went quiet or was last asked. It gets its pipeline back when it does
    /// something only a peer that is there does: it sends a block, late or not, or it unchokes again. It is
    /// not hung up on. It may have a block on its way, and what it has still counts for which pieces are
    /// rare.
    /// </para>
    /// <para>
    /// One piece, and not none. The first form of this rule asked a quiet peer for nothing until it sent a
    /// block — and a peer that is asked for nothing has no block to send. A peer that had only lost what it
    /// was asked (a full request queue, a choke) was left out for good, and with one seed the download stood
    /// still with a peer connected. Found by a read on 27 December 2026, before any version carried it.
    /// </para>
    /// </remarks>
    private readonly Dictionary<PeerConnection, DateTimeOffset> _quiet = [];

    /// <summary>
    /// Gives back every piece claimed for <paramref name="peer"/>, with what was assembled of it. Under
    /// <c>_lock</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The peer is not marked quiet by this: nothing was left unanswered, it said it would not answer.
    /// </para>
    /// <para>
    /// At the end of a download only the claim goes. Every piece is then asked of every peer that has it
    /// and the first of them holds the claim, so what is assembled may be another peer's work and stays
    /// for it to finish. A piece nobody finishes is given back by the sweep, as it is for a peer that left.
    /// </para>
    /// </remarks>
    private void GiveBack(PeerConnection peer)
    {
        bool askedOfEverybody = _picker.Endgame(verified);

        foreach (int piece in _claimedFor.Where(one => one.Value == peer).Select(one => one.Key).ToArray())
        {
            _claimedFor.Remove(piece);

            if (askedOfEverybody)
            {
                continue;
            }

            _building.Remove(piece);
            _asked.Remove(piece);
        }
    }

    /// <summary>
    /// Answers a peer's <c>ut_metadata</c> request with a piece of the info dictionary, or refuses it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The other half of BEP 9. This client fetched metadata from peers from the start and never served it,
    /// so a client holding only a magnet for a torrent this one had whole sat at "fetching metadata" for as
    /// long as this one was its only seed.
    /// </para>
    /// <para>
    /// Only on a private torrent, which is the rule for every byte this client sends (Uploading): a public
    /// torrent never uploads, and the metadata is bytes like any other. A request on one is refused rather
    /// than ignored, so the peer asks somebody else instead of waiting on us.
    /// </para>
    /// </remarks>
    private async Task ServeMetadataAsync(PeerConnection peer, PeerMessage message, CancellationToken ct)
    {
        MetadataPart part = MetadataTransfer.Read(message);

        if (part.Kind != MetadataMessage.Request)
        {
            // Data this session did not ask for, or a reject for nothing: the
            // run fetched the metadata before this session existed.
            return;
        }

        int theirs;

        lock (_lock)
        {
            if (!_metadataIds.TryGetValue(peer, out theirs))
            {
                // Asked under our id by a peer that never said what its own is,
                // so there is no number to answer under.
                return;
            }
        }

        int pieces = MetadataTransfer.Pieces(torrent.Info.Length);

        if (!torrent.Private || part.Piece < 0 || part.Piece >= pieces)
        {
            await peer.SendAsync(MetadataTransfer.Reject(theirs, part.Piece), ct).ConfigureAwait(false);

            return;
        }

        int at = part.Piece * MetadataTransfer.PieceLength;
        int length = Math.Min(MetadataTransfer.PieceLength, torrent.Info.Length - at);

        await peer
            .SendAsync(MetadataTransfer.Data(theirs, part.Piece, torrent.Info.Length, torrent.Info.AsSpan(at, length)), ct)
            .ConfigureAwait(false);
    }

    /// <summary>Brings the picker's count of one peer up to what it says it has. Under <c>_lock</c>.</summary>
    /// <remarks>
    /// The whole bitfield once, when the peer is first seen or sends a bitfield; a piece at a time after that,
    /// on its <c>have</c>s. Never on every message: a download is hundreds of thousands of block messages, and
    /// walking every piece for each one would be the client's whole cost.
    /// </remarks>
    private void Count(PeerConnection peer, PeerMessage? message)
    {
        if (!_counted.TryGetValue(peer, out Bitfield? counted) || message?.Id == PeerMessageId.Bitfield)
        {
            if (counted is not null)
            {
                _picker.Left(counted);
            }

            Bitfield now = Bitfield.Read(peer.Has.Write(), peer.Has.Pieces);
            _picker.Saw(now);
            _counted[peer] = now;

            return;
        }

        if (message?.Id == PeerMessageId.Have
            && message.AsHave() is int piece
            && piece >= 0
            && piece < counted.Pieces
            && peer.Has.Has(piece)
            && !counted.Has(piece))
        {
            _picker.Saw(piece);
            counted.Set(piece);
        }
    }

    /// <summary>Asks this peer for whatever it has that is wanted.</summary>
    private async Task Turn(PeerConnection peer, CancellationToken ct)
    {
        if (Complete || peer.Choked)
        {
            return;
        }

        List<int> asking = [];

        lock (_lock)
        {
            Abandoned();

            // A peer seen for the first time, before any message of its own.
            Count(peer, null);

            // What this peer is already on the hook for. Pieces claimed for
            // somebody else do not count against it, and its own do — however
            // many messages ago they were claimed.
            int held = 0;

            foreach (PeerConnection one in _claimedFor.Values)
            {
                if (one == peer)
                {
                    held++;
                }
            }

            // The sweep above has run, so what a quiet peer let rot is back for the others. Such a peer is
            // asked for one piece at a time, and for that one only a patience after it went quiet or was
            // last asked (_quiet).
            int room = Pipeline;
            bool quiet = _quiet.TryGetValue(peer, out DateTimeOffset since);

            if (quiet)
            {
                room = Now() - since >= (patience ?? DefaultPatience) ? 1 : 0;
            }

            while (held + asking.Count < room)
            {
                int? next = _picker.Next(verified, peer.Has, _building.Keys.ToHashSet(), _random);

                if (next is not int piece)
                {
                    break;
                }

                asking.Add(piece);

                if (_building.ContainsKey(piece))
                {
                    // The endgame, which hands the same piece to everybody. It
                    // is asked for but not claimed again, and asking a second
                    // peer for a piece already claimed is the point of it.
                    break;
                }

                _building[piece] = new(piece, torrent.LengthOfPiece(piece), torrent.Pieces[piece], disk);
                _claimedFor[piece] = peer;
                _asked[piece] = Now();
            }

            if (quiet && asking.Count > 0)
            {
                // Counted from this ask, claimed or not: in the endgame a piece is asked for without being
                // claimed, and a quiet peer would otherwise be asked for one on every beat.
                _quiet[peer] = Now();
            }

            // Once: the endgame is the moment the picker starts asking several
            // peers for the same piece, which changes what the traffic means.
            if (!_endgameSaid && _log.Debugging && _picker.Endgame(verified))
            {
                _endgameSaid = true;
                _log.Debug($"{torrent.Name}: {_picker.Missing(verified)} pieces left, so each is asked of every peer that has it.");
            }
        }

        if (asking.Count > 0 && _log.Tracing)
        {
            _log.Trace($"{torrent.Name}: asked {peer.Introduction.Client} for pieces {string.Join(", ", asking)}.");
        }

        foreach (int piece in asking)
        {
            foreach (BlockRequest block in PiecePicker.Blocks(piece, torrent.LengthOfPiece(piece)))
            {
                lock (_lock)
                {
                    // Written down before it is sent. A block that arrived
                    // between the send and the note would be refused as
                    // unasked-for, which is the one way this guard could cost a
                    // real download a block.
                    Ledger(peer).Asked(block.Piece, block.Offset, block.Length);
                }

                await peer.SendAsync(PeerMessage.Request(block.Piece, block.Offset, block.Length), ct).ConfigureAwait(false);
            }
        }
    }

    /// <summary>
    /// Keeps asking a peer that has gone quiet without hanging up on it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Every request this client makes is made in answer to a message. A peer
    /// that stops sending messages therefore stops being asked for anything,
    /// and so does the peer next to it — because the pieces the quiet one was
    /// asked for stay claimed until something runs
    /// <see cref="Abandoned"/>, and nothing runs it unless a message arrives.
    /// </para>
    /// <para>
    /// So a download with peers on it can sit at nought bytes a second for
    /// ever, which is what the owner's did. This is the beat that gets it out
    /// of that: it costs one pass over a dictionary and, when there is nothing
    /// to ask for, nothing at all.
    /// </para>
    /// </remarks>
    private async Task BeatAsync(PeerConnection peer, CancellationToken ct)
    {
        TimeSpan every = Heartbeat(patience ?? DefaultPatience);

        try
        {
            while (!ct.IsCancellationRequested && !Complete)
            {
                await Task.Delay(every, (time ?? TimeProvider.System), ct).ConfigureAwait(false);
                await Turn(peer, ct).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            // The caller stopping, which is not a fault.
        }
        catch (IOException)
        {
            // The peer has gone. Its own loop notices and tidies up.
        }
        catch (ObjectDisposedException)
        {
            // The same, one layer down.
        }
    }

    /// <summary>How often a quiet peer is asked again.</summary>
    /// <remarks>
    /// Often enough that a piece given back is asked for again promptly, and
    /// never so often that it is asked before it could possibly have arrived.
    /// </remarks>
    private static TimeSpan Heartbeat(TimeSpan waited)
    {
        TimeSpan quarter = waited / 4;

        return quarter < TimeSpan.FromMilliseconds(100) ? TimeSpan.FromMilliseconds(100) : quarter;
    }

    /// <summary>
    /// Gives back every piece that was asked for and never answered.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A piece is marked as on its way the moment it is requested, and the
    /// picker offers nobody a piece already on its way. Without this the mark
    /// is only ever cleared by the piece arriving whole or failing its hash —
    /// so a peer that took a request and then went quiet kept that piece for
    /// the rest of the run.
    /// </para>
    /// <para>
    /// It is not rare. With a hundred peers joining and leaving, the marked
    /// pieces pile up until every piece still missing is marked and the picker
    /// has nothing to offer anybody: peers connected, seeds available, nought
    /// bytes a second. That is exactly what the owner's server did on
    /// 22 August 2026, at 24.5% of a 3.6 GB episode with 95 seeds on it.
    /// </para>
    /// <para>
    /// What has been assembled so far goes with it. Half a piece from a peer
    /// that has gone cannot be finished by anybody else — the blocks it is
    /// missing were never asked of them — so keeping it would leave the piece
    /// marked all over again.
    /// </para>
    /// </remarks>
    private void Abandoned()
    {
        DateTimeOffset now = Now();
        TimeSpan waited = patience ?? DefaultPatience;

        foreach (int piece in _asked.Where(one => now - one.Value >= waited).Select(one => one.Key).ToArray())
        {
            if (_log.Debugging)
            {
                _log.Debug(
                    $"{torrent.Name}: piece {piece} sat unanswered for {waited.TotalSeconds:0} seconds with "
                    + $"{(_claimedFor.TryGetValue(piece, out PeerConnection? quiet) ? quiet.Introduction.Client : "a peer")}, so it is offered to somebody else.");
            }

            // Whoever it was asked of said nothing in all that time, and is asked for one piece at a time
            // from here until it does (_quiet).
            if (_claimedFor.TryGetValue(piece, out PeerConnection? rotted))
            {
                _quiet[rotted] = now;
            }

            _building.Remove(piece);
            _claimedFor.Remove(piece);
            _asked.Remove(piece);
        }
    }

    private DateTimeOffset Now()
    {
        return (time ?? TimeProvider.System).GetUtcNow();
    }

    /// <summary>A block arrived.</summary>
    private async Task Took(PeerConnection peer, PeerMessage message, CancellationToken ct)
    {
        (int piece, int offset, byte[] data) = message.AsBlock();

        string who = peer.Introduction.Client;
        PieceOutcome outcome;
        PieceAssembly? assembly;

        // Read under the lock and acted on outside it. Asking Complete again
        // afterwards would be asking about a session another peer may have
        // moved on in between.
        bool whole = false;

        lock (_lock)
        {
            if (!Ledger(peer).Accept(piece, offset, data.Length))
            {
                // Nobody asked this peer for this. Dropped rather than
                // accommodated, and not counted: a block written at an offset
                // nothing is expecting is how a peer that is broken — or
                // trying something — spends this process's memory.
                return;
            }

            _downloaded += data.Length;

            if (!_building.TryGetValue(piece, out assembly))
            {
                // A block for a piece nobody is building: a leftover from a
                // request cancelled by the endgame, and not worth a fault.
                return;
            }

            outcome = assembly.Add(offset, data, who);

            // It is still moving, so it keeps its place. The clock is on the
            // piece and not on the request: a peer sending it a block at a time
            // is slow and not gone.
            _asked[piece] = Now();

            if (outcome == PieceOutcome.Verified)
            {
                // On the disk already, block by block as they arrived, and the
                // hash that says Verified was taken by reading it back — so by
                // here the bytes are down and this only records that they are.
                // A bitfield claiming a piece that never reached the disk is
                // one this client would go on to serve as rubbish.
                verified.Set(piece);
                _building.Remove(piece);
                _claimedFor.Remove(piece);
                _asked.Remove(piece);

                whole = Complete;

                if (_log.Tracing)
                {
                    _log.Trace($"{torrent.Name}: piece {piece} verified, from {who}.");
                }
            }
            else if (outcome == PieceOutcome.Failed)
            {
                _trust.Failed(assembly.Contributors);

                // The decision this forces — trusting these peers less, asking for the
                // piece again — is the one behind a download that will not move.
                if (_log.Debugging)
                {
                    _log.Debug($"{torrent.Name}: piece {piece} failed its hash, so it is asked for again; it came from {string.Join(", ", assembly.Contributors)}.");
                }
                _building.Remove(piece);
                _claimedFor.Remove(piece);
                _asked.Remove(piece);
            }
        }

        if (limits is not null)
        {
            // After it has arrived, because a block cannot be un-received. What
            // it buys is the pause before this peer is asked for the next one,
            // which is what a peer reads as "slow down".
            await limits.PassAsync(downloading: true, torrent.InfoHash, data.Length, ct).ConfigureAwait(false);
        }

        if (outcome == PieceOutcome.Verified)
        {
            await Told(piece, ct).ConfigureAwait(false);

            // Both outside the lock this method released above. Progressed
            // first: it is what keeps the stall deadline from ever firing on a
            // torrent that is alive, and a completion is the most alive a
            // torrent ever is.
            Progressed?.Invoke();

            Announce(whole);
        }
    }

    /// <summary>Tells whoever asked, once, that the ratio has been met.</summary>
    private void Repaid()
    {
        Action? said;

        lock (_lock)
        {
            if (_repaid is null || _enough <= 0 || _uploaded < _enough)
            {
                return;
            }

            // Taken rather than read, so it is said once however many peers
            // are being served at the moment it is met.
            said = _repaid;
            _repaid = null;
        }

        said();
    }

    /// <summary>
    /// Says it has finished, for a torrent that was already whole when it was
    /// opened.
    /// </summary>
    /// <remarks>
    /// This is what a restart finds. The plugin re-adds every grab that is not
    /// done, failed or lost — staged and dispatched included — and their files
    /// are on disk already, so no piece will ever verify again and the event
    /// above can never fire for them. Without this a download that finished
    /// while the server was down would sit in the incomplete folder for ever,
    /// which is the gap the sweep every minute was filling.
    /// </remarks>
    public void AnnounceIfFinished()
    {
        bool whole;

        lock (_lock)
        {
            whole = Complete;
        }

        Announce(whole);
    }

    /// <summary>Raises <see cref="Finished"/>, at most once, and never under the lock.</summary>
    private void Announce(bool whole)
    {
        // Interlocked rather than the lock: this is reached from several peers'
        // loops at once, and taking the lock to decide whether to raise an
        // event that must not be raised under it would be an odd way to start.
        if (!whole || Interlocked.Exchange(ref _said, 1) != 0)
        {
            return;
        }

        Finished?.Invoke();
    }

    /// <summary>Everybody hears about a piece that is now here.</summary>
    private async Task Told(int piece, CancellationToken ct)
    {
        PeerConnection[] everybody;

        lock (_lock)
        {
            everybody = [.. _peers];
        }

        foreach (PeerConnection peer in everybody)
        {
            try
            {
                await peer.SendAsync(PeerMessage.Have(piece), ct).ConfigureAwait(false);
            }
            catch (Exception gone) when (gone is IOException or ObjectDisposedException)
            {
                // A peer that has gone between one message and the next. Its
                // own loop will notice and tidy up.
                //
                // Closed as well as broken: a connection its own loop has just
                // disposed answers with ObjectDisposedException, and that went
                // straight through here — out of the loop of the peer that
                // delivered the piece, dropping it, and past the announcement,
                // so a last piece never said the download was finished.
            }
        }
    }

    /// <summary>A peer asked for a block, and it is there to give.</summary>
    /// <remarks>
    /// Only on a private torrent. The owner's rule is that this client uploads
    /// to their own trackers and to nowhere else, and a public swarm contains
    /// peers that ask whether or not they were unchoked — so the refusal is
    /// here as well as in the unchoke, and it is here that it counts.
    /// </remarks>
    private async Task Serve(PeerConnection peer, PeerMessage message, CancellationToken ct)
    {
        if (!torrent.Private)
        {
            return;
        }

        (int piece, int offset, int length) = message.AsRequest();

        if (piece < 0 || piece >= torrent.PieceCount || !verified.Has(piece) || length > PeerMessage.BlockLength)
        {
            // Asked for something this client has not got, or for more than a
            // block. Neither is worth answering and neither is worth a fault.
            return;
        }

        byte[] block;

        lock (_lock)
        {
            block = disk.Read((piece * torrent.PieceLength) + offset, length);
            _uploaded += block.Length;
        }

        // Outside the lock, and it costs one comparison for a block that is
        // going out anyway. Nothing has to ask what the ratio is.
        Repaid();

        if (limits is not null)
        {
            // Before it goes, not after: a limit applied afterwards has already
            // let the bytes out.
            await limits.PassAsync(downloading: false, torrent.InfoHash, block.Length, ct).ConfigureAwait(false);
        }

        await peer.SendAsync(PeerMessage.Block(piece, offset, block), ct).ConfigureAwait(false);
    }

    /// <summary>
    /// How much is verified, in bytes.
    /// </summary>
    /// <remarks>
    /// Added up piece by piece rather than multiplied out, because the last
    /// piece is short: a client that multiplied would report a torrent as
    /// bigger than it is, and would say a finished one was still going.
    /// </remarks>
    private long Bytes()
    {
        long bytes = 0;

        for (int piece = 0; piece < torrent.PieceCount; piece++)
        {
            if (verified.Has(piece))
            {
                bytes += torrent.LengthOfPiece(piece);
            }
        }

        return bytes;
    }

    public void Dispose()
    {
        disk.Dispose();
    }
}
