using Microsoft.Extensions.Logging;
using NoMercy.Plugin.TorrentDownloader.Solver.DevTools;
using NoMercy.PluginSdk.Abstractions;

namespace NoMercy.Plugin.TorrentDownloader.Solver;

public sealed class OwnChromeTabs : IBrowserTabs
{
    public const string ReadyExpression = "document.readyState !== 'loading'";
    public const string ContentExpression = "document.documentElement ? document.documentElement.outerHTML : ''";
    public const string ContentTypeExpression = "document.contentType";
    public const string LoadedExpression = "document.readyState !== 'loading' && !!document.body && document.body.children.length > 0";
    public const string UserAgentExpression = "navigator.userAgent";
    public const string AddressExpression = "location.href";

    public OwnChromeTabs(
        Func<IPluginProcess> process,
        ChromeGrant grant,
        string dataFolder,
        ILogger logger,
        TimeProvider? time = null,
        Func<Uri, CancellationToken, Task<IDevToolsSocket>>? connect = null,
        TimeSpan? startTimeout = null,
        TimeSpan? stopTimeout = null)
    {
    }

    public string? Refused => throw new NotImplementedException();

    public string? LastRefusal => throw new NotImplementedException();

    public Task<IBrowserTab?> ForAsync(string host, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task CloseAllAsync(CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }
}
