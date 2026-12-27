namespace NoMercy.Plugin.TorrentDownloader.Solver;

public sealed record BrowserVerdict(string? Sentence, bool Off);

public sealed class ChallengeBrowser : IBrowserTabs
{
    public const string NoChrome =
        "The sources behind a challenge need a Chrome on this server, and none was found. Install Google Chrome; the plugin then asks to use it.";

    public ChallengeBrowser(HostTabs server, OwnChromeTabs own, ChromeGrant grant)
    {
    }

    public static string Approve(string path)
    {
        return $"The sources behind a challenge are read in a Chrome this plugin starts out of sight. Approve it on the plugin's page in the server's dashboard: {path}.";
    }

    public static BrowserVerdict Verdict(ChromeState state, string? refusal, string? serverWhy)
    {
        throw new NotImplementedException();
    }

    public string? WhyNot => throw new NotImplementedException();

    public string? Notice => throw new NotImplementedException();

    public Task LookAsync(CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task AskAsync(CancellationToken ct)
    {
        throw new NotImplementedException();
    }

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
