namespace NoMercy.Plugin.TorrentDownloader.Solver.DevTools;

/// <summary>One read off the control channel: how much arrived, and whether it finished a message.</summary>
/// <param name="Count">How many bytes were written into the buffer.</param>
/// <param name="EndOfMessage">Whether these were the last bytes of a message.</param>
/// <param name="Closed">Whether the channel is closed, in which case nothing more will arrive.</param>
public readonly record struct DevToolsRead(int Count, bool EndOfMessage, bool Closed);

/// <summary>
/// The wire under the DevTools protocol.
/// </summary>
/// <remarks>
/// A seam as thin as a WebSocket, so a test can script the whole conversation without a browser. Frames
/// are handed up as they arrive; putting a message together is the client's, and is tested there.
/// </remarks>
public interface IDevToolsSocket : IAsyncDisposable
{
    /// <summary>Sends one whole text message.</summary>
    Task SendAsync(ReadOnlyMemory<byte> message, CancellationToken ct);

    /// <summary>Waits for the next bytes and writes them into <paramref name="into"/>.</summary>
    Task<DevToolsRead> ReceiveAsync(Memory<byte> into, CancellationToken ct);
}
