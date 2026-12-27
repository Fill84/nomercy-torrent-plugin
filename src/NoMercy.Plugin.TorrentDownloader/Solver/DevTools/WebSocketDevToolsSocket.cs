using System.Net.WebSockets;

namespace NoMercy.Plugin.TorrentDownloader.Solver.DevTools;

/// <summary>The control channel as it really is: a WebSocket to the Chrome on this machine.</summary>
public sealed class WebSocketDevToolsSocket : IDevToolsSocket
{
    private readonly ClientWebSocket _socket;

    private WebSocketDevToolsSocket(ClientWebSocket socket)
    {
        _socket = socket;
    }

    /// <summary>Connects to <paramref name="address"/>, past any proxy the machine names: the address is its own.</summary>
    public static async Task<IDevToolsSocket> ConnectAsync(Uri address, CancellationToken ct)
    {
        ClientWebSocket socket = new();
        socket.Options.Proxy = null;

        try
        {
            await socket.ConnectAsync(address, ct);
        }
        catch
        {
            socket.Dispose();

            throw;
        }

        return new WebSocketDevToolsSocket(socket);
    }

    public Task SendAsync(ReadOnlyMemory<byte> message, CancellationToken ct)
    {
        return _socket.SendAsync(message, WebSocketMessageType.Text, endOfMessage: true, ct).AsTask();
    }

    public async Task<DevToolsRead> ReceiveAsync(Memory<byte> into, CancellationToken ct)
    {
        ValueWebSocketReceiveResult read = await _socket.ReceiveAsync(into, ct);

        return new(read.Count, read.EndOfMessage, read.MessageType == WebSocketMessageType.Close);
    }

    public ValueTask DisposeAsync()
    {
        _socket.Dispose();

        return ValueTask.CompletedTask;
    }
}
