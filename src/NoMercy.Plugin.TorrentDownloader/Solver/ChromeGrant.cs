using Microsoft.Extensions.Logging;
using NoMercy.PluginSdk.Abstractions;

namespace NoMercy.Plugin.TorrentDownloader.Solver;

public sealed record ChromeLocations(Func<string, IEnumerable<string>> Candidates, bool CanShowAWindow)
{
    public static ChromeLocations OfThisMachine()
    {
        return new(_ => [], false);
    }
}

public enum ChromeStanding
{
    Unavailable,
    Usable,
    AwaitingApproval,
    NotFound,
}

public sealed record ChromeState(ChromeStanding Standing, string? Path = null);

public sealed class ChromeGrant
{
    public ChromeGrant(
        Func<IPluginProcess> process,
        Func<IPluginGrants> grants,
        string dataFolder,
        ILogger logger,
        ChromeLocations? locations = null)
    {
    }

    public static string Kind => PluginGrantKind.ForCapability(PluginCapabilityNames.ProcessSpawn);

    public Task<ChromeState> LookAsync(CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ChromeState> AskAsync(CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
