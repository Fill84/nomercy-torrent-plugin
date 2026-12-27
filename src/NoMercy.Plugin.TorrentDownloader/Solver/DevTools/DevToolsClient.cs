using System.Text.Json;
using System.Text.Json.Nodes;

namespace NoMercy.Plugin.TorrentDownloader.Solver.DevTools;

public sealed class DevToolsException(string message) : Exception(message);

public sealed class DevToolsClient : IAsyncDisposable
{
    public DevToolsClient(IDevToolsSocket socket, TimeProvider? time = null, TimeSpan? timeout = null)
    {
    }

    public bool IsClosed => throw new NotImplementedException();

    public Task<JsonElement> SendAsync(string method, JsonObject? parameters, string? sessionId, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }
}
