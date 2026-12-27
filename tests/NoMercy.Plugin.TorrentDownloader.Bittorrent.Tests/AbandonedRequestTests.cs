using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using NoMercy.Plugin.TorrentDownloader.Bittorrent.Tests.TestSupport;
using Xunit;

namespace NoMercy.Plugin.TorrentDownloader.Bittorrent.Tests;

/// <summary>
/// A piece asked of a peer that never answers is asked of somebody else.
/// </summary>
/// <remarks>
/// <para>
/// <strong>This is the fault that stopped downloads dead.</strong> A piece was
/// noted as being on its way the moment it was requested, and was only ever
/// forgotten when it arrived whole or failed its hash. A peer that took the
/// request and then went quiet — hung up, choked, throttled, simply gone — left
/// that piece marked as on its way for the rest of the run, and the picker
/// skips anything already on its way.
/// </para>
/// <para>
/// With a hundred peers coming and going the marked pieces pile up until every
/// piece still missing is marked, and then the picker has nothing to offer
/// anybody. On 22 August 2026 that is what the owner saw: <c>Silo S03E04</c> at
/// 24.5% of 3.6 GB, 111 peers, 95 of them seeds, and nought bytes a second
/// coming in while the client went on uploading to them.
/// </para>
/// <para>
/// The endgame hides it at the very end of a download — with a handful of
/// pieces left everything is asked of everybody — which is why this test leaves
/// more than that many stranded. One quiet peer cannot do that on its own: a
/// peer is asked for <see cref="TorrentSession.Pipeline"/> pieces at a time, and
/// four stranded pieces are inside the endgame's eight. So there are as many
/// quiet peers as it takes to strand more than the endgame covers.
/// </para>
/// </remarks>
public class AbandonedRequestTests : IDisposable
{
    private const int PieceLength = 1024;

    private const int Pieces = 40;

    /// <summary>
    /// How long a piece may sit unanswered here.
    /// </summary>
    /// <remarks>
    /// Short, because the test waits it out in real time. What is being proved
    /// is that it is given back at all, not the length of the wait. A second
    /// rather than a quarter of one: the real seeder's blocks count against it
    /// too, and on a loaded runner a quarter of a second was often not enough
    /// for one to cross, so its pieces were given up and asked again over and
    /// over while the test's bound ran down.
    /// </remarks>
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(1);

    private readonly string _folder = Path.Combine(
        Path.GetTempPath(),
        "nomercy-abandoned-" + Guid.NewGuid().ToString("n")[..8]);

    [Fact]
    public async Task APieceAskedOfAPeerThatGoesQuietIsAskedOfSomebodyElse()
    {
        byte[] content = RandomNumberGenerator.GetBytes(PieceLength * Pieces);
        TorrentMetadata torrent = Torrent(content);

        using CancellationTokenSource stopping = new(Hang.Limit);

        using TorrentSession leecher = Fresh(torrent);

        // More pieces stranded than the endgame rescues. Without the sweep, the
        // real seeder below takes every other piece, the download stops with
        // these still missing and too many of them for the endgame to ask of
        // anybody else, and nothing moves again.
        int quiet = (PiecePicker.DefaultEndgamePieces / TorrentSession.Pipeline) + 1;

        List<Task> talking = [];
        List<PeerConnection> held = [];

        for (int one = 0; one < quiet; one++)
        {
            // A peer with everything, that unchokes and then answers nothing at
            // all. What it is asked for is a piece the picker will not offer
            // anybody else again until it is given back.
            (Stream quietEnd, Stream ours) = await LoopbackAsync(stopping.Token);

            PeerConnection?[] introduced = await Task.WhenAll(
                PeerConnection.IntroduceAsync(quietEnd, Hash(torrent), Id("QUIET" + one), Pieces, dialling: false, stopping.Token),
                PeerConnection.IntroduceAsync(ours, Hash(torrent), Id("LEECH" + one), Pieces, dialling: true, stopping.Token));

            PeerConnection silent = introduced[0]!;

            // Held to the end. Let go of, a collection closes its socket and the peer leaves, which is not
            // the peer this test is about: that one stays connected and says nothing.
            held.Add(silent);

            talking.Add(leecher.RunAsync(introduced[1]!, stopping.Token));

            await silent.SendAsync(new(PeerMessageId.Bitfield, Everything(torrent).Write()), stopping.Token);
            await silent.SendAsync(PeerMessage.Of(PeerMessageId.Unchoke), stopping.Token);

            // Read until it has been asked for a whole pipeline, and answer none
            // of it, which is the whole behaviour being modelled. Counted rather
            // than timed, so the pieces are certainly claimed before the seeder
            // arrives however slowly this machine is running.
            HashSet<int> asked = [];

            while (asked.Count < TorrentSession.Pipeline)
            {
                PeerMessage? message = await silent.NextAsync(stopping.Token);

                Assert.NotNull(message);

                if (message.Id == PeerMessageId.Request)
                {
                    asked.Add(message.AsRequest().Piece);
                }
            }
        }

        // A real seeder, arriving after the damage.
        (Stream seeding, Stream asking) = await LoopbackAsync(stopping.Token);

        using TorrentSession seeder = Seeding(torrent, content);

        PeerConnection?[] second = await Task.WhenAll(
            PeerConnection.IntroduceAsync(seeding, Hash(torrent), Id("SEED"), Pieces, dialling: false, stopping.Token),
            PeerConnection.IntroduceAsync(asking, Hash(torrent), Id("LEECH2"), Pieces, dialling: true, stopping.Token));

        Task serves = seeder.RunAsync(second[0]!, stopping.Token);
        Task asks = leecher.RunAsync(second[1]!, stopping.Token);

        await Task.WhenAny(Task.WhenAll(serves, asks), Finished(leecher, stopping.Token));

        await stopping.CancelAsync();

        await Task.WhenAll(
            Task.WhenAll(talking).ContinueWith(_ => { }, TaskScheduler.Default),
            serves.ContinueWith(_ => { }, TaskScheduler.Default),
            asks.ContinueWith(_ => { }, TaskScheduler.Default));

        Assert.True(leecher.Complete, $"it stopped at {leecher.Progress().Verified} of {Pieces} pieces");

        GC.KeepAlive(held);
    }

    /// <remarks>
    /// <para>
    /// <strong>A peer that is gone but has not hung up kept four pieces out of everybody's reach for as long
    /// as it stayed.</strong> Measured on 27 December 2026 with three peers that stayed connected, unchoked
    /// and silent: each was asked for four fresh pieces the moment its four were given back — twenty-four
    /// requests in six seconds on a patience of one. The beat that gives a rotten piece back asked the very
    /// peer that let it rot, before anybody else.
    /// </para>
    /// <para>
    /// Nothing had shown it. The test above passed because the peers it plays were let go of after their
    /// last message, so a garbage collection closed their sockets and they left; held to the end, as a real
    /// quiet peer holds on, it hung once in thirty runs.
    /// </para>
    /// </remarks>
    [Fact]
    public async Task APeerThatLetItsRequestsRotIsNotAskedForMore()
    {
        byte[] content = RandomNumberGenerator.GetBytes(PieceLength * Pieces);
        TorrentMetadata torrent = Torrent(content);

        using CancellationTokenSource stopping = new(Hang.Limit);
        using TorrentSession leecher = Fresh(torrent);

        List<Task> talking = [];
        List<QuietPeer> quiet = [];

        for (int one = 0; one < 3; one++)
        {
            quiet.Add(await QuietAsync(leecher, torrent, one, talking, stopping.Token));
        }

        foreach (QuietPeer peer in quiet)
        {
            await UntilAsync(() => peer.Count >= TorrentSession.Pipeline, stopping.Token);
        }

        // Three times over: on the old rule each would have been asked for a pipeline three times more.
        await Task.Delay(Patience * 3.5, stopping.Token);

        foreach (QuietPeer peer in quiet)
        {
            Assert.Equal(TorrentSession.Pipeline, peer.Count);
        }

        GC.KeepAlive(quiet);
        await stopping.CancelAsync();
        await Task.WhenAll(talking).ContinueWith(_ => { }, TaskScheduler.Default);
    }

    /// <remarks>
    /// Quiet is not gone. A peer that sends a block after all — late, for a piece long given back — is one
    /// that is uploading, and is asked again.
    /// </remarks>
    [Fact]
    public async Task AQuietPeerThatSendsABlockIsAskedAgain()
    {
        byte[] content = RandomNumberGenerator.GetBytes(PieceLength * Pieces);
        TorrentMetadata torrent = Torrent(content);

        using CancellationTokenSource stopping = new(Hang.Limit);
        using TorrentSession leecher = Fresh(torrent);

        List<Task> talking = [];
        QuietPeer peer = await QuietAsync(leecher, torrent, 0, talking, stopping.Token);

        await UntilAsync(() => peer.Count >= TorrentSession.Pipeline, stopping.Token);
        await Task.Delay(Patience * 2.5, stopping.Token);

        Assert.Equal(TorrentSession.Pipeline, peer.Count);

        (int piece, int offset, int length) = peer.First;

        await peer.Connection.SendAsync(
            PeerMessage.Block(piece, offset, content.AsSpan((piece * PieceLength) + offset, length)),
            stopping.Token);

        await UntilAsync(() => peer.Count > TorrentSession.Pipeline, stopping.Token);

        GC.KeepAlive(peer);
        await stopping.CancelAsync();
        await Task.WhenAll(talking).ContinueWith(_ => { }, TaskScheduler.Default);
    }

    /// <remarks>
    /// A peer that chokes drops what it was asked for, and one that unchokes again is saying it will serve:
    /// that is a new start, whatever it let rot before.
    /// </remarks>
    [Fact]
    public async Task AQuietPeerThatChokesAndUnchokesIsAskedAgain()
    {
        byte[] content = RandomNumberGenerator.GetBytes(PieceLength * Pieces);
        TorrentMetadata torrent = Torrent(content);

        using CancellationTokenSource stopping = new(Hang.Limit);
        using TorrentSession leecher = Fresh(torrent);

        List<Task> talking = [];
        QuietPeer peer = await QuietAsync(leecher, torrent, 0, talking, stopping.Token);

        await UntilAsync(() => peer.Count >= TorrentSession.Pipeline, stopping.Token);
        await Task.Delay(Patience * 2.5, stopping.Token);

        Assert.Equal(TorrentSession.Pipeline, peer.Count);

        await peer.Connection.SendAsync(PeerMessage.Of(PeerMessageId.Choke), stopping.Token);
        await peer.Connection.SendAsync(PeerMessage.Of(PeerMessageId.Unchoke), stopping.Token);

        await UntilAsync(() => peer.Count > TorrentSession.Pipeline, stopping.Token);

        GC.KeepAlive(peer);
        await stopping.CancelAsync();
        await Task.WhenAll(talking).ContinueWith(_ => { }, TaskScheduler.Default);
    }

    /// <summary>A peer with everything that unchokes and then answers nothing, and what it was asked for.</summary>
    private sealed class QuietPeer(PeerConnection connection)
    {
        private readonly List<(int Piece, int Offset, int Length)> _asked = [];

        public PeerConnection Connection => connection;

        public int Count
        {
            get
            {
                lock (_asked)
                {
                    return _asked.Count;
                }
            }
        }

        public (int Piece, int Offset, int Length) First
        {
            get
            {
                lock (_asked)
                {
                    return _asked[0];
                }
            }
        }

        public void Asked((int Piece, int Offset, int Length) request)
        {
            lock (_asked)
            {
                _asked.Add(request);
            }
        }
    }

    /// <summary>
    /// Connects such a peer and writes down every request it is sent, for as long as the test runs.
    /// </summary>
    private static async Task<QuietPeer> QuietAsync(
        TorrentSession leecher,
        TorrentMetadata torrent,
        int number,
        List<Task> talking,
        CancellationToken ct)
    {
        (Stream quietEnd, Stream ours) = await LoopbackAsync(ct);

        PeerConnection?[] introduced = await Task.WhenAll(
            PeerConnection.IntroduceAsync(quietEnd, Hash(torrent), Id("QUIET" + number), Pieces, dialling: false, ct),
            PeerConnection.IntroduceAsync(ours, Hash(torrent), Id("LEECH" + number), Pieces, dialling: true, ct));

        QuietPeer peer = new(introduced[0]!);

        talking.Add(leecher.RunAsync(introduced[1]!, ct));

        await peer.Connection.SendAsync(new(PeerMessageId.Bitfield, Everything(torrent).Write()), ct);
        await peer.Connection.SendAsync(PeerMessage.Of(PeerMessageId.Unchoke), ct);

        _ = Task.Run(
            async () =>
            {
                try
                {
                    while (await peer.Connection.NextAsync(ct) is PeerMessage message)
                    {
                        if (message.Id == PeerMessageId.Request)
                        {
                            peer.Asked(message.AsRequest());
                        }
                    }
                }
                catch (Exception stopped) when (stopped is OperationCanceledException or IOException)
                {
                    // The test is over.
                }
            },
            ct);

        return peer;
    }

    private static async Task UntilAsync(Func<bool> ready, CancellationToken ct)
    {
        while (!ready())
        {
            await Task.Delay(10, ct);
        }
    }

    public void Dispose()
    {
        TempFolder.Clear(_folder);

        GC.SuppressFinalize(this);
    }

    private TorrentSession Fresh(TorrentMetadata torrent)
    {
        string folder = Path.Combine(_folder, "leech");

        Directory.CreateDirectory(folder);

        TorrentDisk disk = new(torrent, folder);

        disk.Create();

        return new(torrent, disk, new(torrent.PieceCount), patience: Patience);
    }

    private TorrentSession Seeding(TorrentMetadata torrent, byte[] content)
    {
        string folder = Path.Combine(_folder, "seed");

        Directory.CreateDirectory(folder);

        TorrentDisk disk = new(torrent, folder);

        disk.Create();

        for (int piece = 0; piece < torrent.PieceCount; piece++)
        {
            disk.Write(piece, content.AsSpan(piece * PieceLength, (int)torrent.LengthOfPiece(piece)));
        }

        return new(torrent, disk, Everything(torrent));
    }

    private static Bitfield Everything(TorrentMetadata torrent)
    {
        Bitfield all = new(torrent.PieceCount);

        for (int piece = 0; piece < torrent.PieceCount; piece++)
        {
            all.Set(piece);
        }

        return all;
    }

    private static async Task Finished(TorrentSession session, CancellationToken ct)
    {
        while (!session.Complete && !ct.IsCancellationRequested)
        {
            await Task.Delay(25, ct);
        }
    }

    private static TorrentMetadata Torrent(byte[] content)
    {
        List<byte> hashes = [];

        for (int at = 0; at < content.Length; at += PieceLength)
        {
            hashes.AddRange(SHA1.HashData(content.AsSpan(at, Math.Min(PieceLength, content.Length - at))));
        }

        return TorrentMetadata.FromInfo(
            Bencode.Write(new BencodeDictionary(
            [
                new("length"u8.ToArray(), new BencodeInteger(content.Length)),
                new("name"u8.ToArray(), new BencodeBytes("stranded.bin"u8.ToArray())),
                new("piece length"u8.ToArray(), new BencodeInteger(PieceLength)),
                new("pieces"u8.ToArray(), new BencodeBytes([.. hashes])),

                // Private, because this client only uploads on a private
                // torrent — see docs/06-torrent-client.md § Uploading, and the
                // seeding side here is this client too.
                new("private"u8.ToArray(), new BencodeInteger(1)),
            ])),
            []);
    }

    private static byte[] Hash(TorrentMetadata torrent)
    {
        return Convert.FromHexString(torrent.InfoHash);
    }

    private static byte[] Id(string what)
    {
        return Encoding.ASCII.GetBytes(("-NM0400-" + what).PadRight(20, '0')[..20]);
    }

    private static async Task<(Stream Server, Stream Client)> LoopbackAsync(CancellationToken ct)
    {
        TcpListener listener = new(IPAddress.Loopback, 0);

        listener.Start();

        try
        {
            TcpClient dialling = new();

            Task connecting = dialling
                .ConnectAsync(IPAddress.Loopback, ((IPEndPoint)listener.LocalEndpoint).Port, ct)
                .AsTask();

            TcpClient accepted = await listener.AcceptTcpClientAsync(ct);

            await connecting;

            return (accepted.GetStream(), dialling.GetStream());
        }
        finally
        {
            listener.Stop();
        }
    }
}
