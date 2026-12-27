using Microsoft.Extensions.Logging;
using NoMercy.PluginSdk.Abstractions;

namespace NoMercy.Plugin.TorrentDownloader.Solver;

/// <summary>Where a Chrome may be on a machine, and whether a window can be opened there at all.</summary>
/// <param name="Candidates">Given the plugin's data folder, the paths to try, best first. They need not exist.</param>
/// <param name="CanShowAWindow">Whether the plugin's own Chrome, which is a real window, can run here.</param>
public sealed record ChromeLocations(Func<string, IEnumerable<string>> Candidates, bool CanShowAWindow)
{
    /// <summary>The folder under the data folder where the plugin's own download of before October 2026 sits.</summary>
    internal const string Downloaded = "browser";

    /// <summary>The places a Chrome is installed on this machine's system.</summary>
    /// <remarks>
    /// On Linux a window needs a display, and nothing here starts one, so without <c>DISPLAY</c> there is no
    /// own Chrome.
    /// </remarks>
    public static ChromeLocations OfThisMachine()
    {
        if (OperatingSystem.IsWindows())
        {
            return new(OnWindows, true);
        }

        return new(OnLinux, OperatingSystem.IsLinux() && !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DISPLAY")));
    }

    private static IEnumerable<string> OnWindows(string dataFolder)
    {
        foreach (string variable in (string[])["ProgramFiles", "ProgramFiles(x86)", "LOCALAPPDATA"])
        {
            if (Environment.GetEnvironmentVariable(variable) is { Length: > 0 } root)
            {
                yield return Path.Combine(root, "Google", "Chrome", "Application", "chrome.exe");
            }
        }

        foreach (string own in Under(dataFolder, "chrome.exe"))
        {
            yield return own;
        }
    }

    private static IEnumerable<string> OnLinux(string dataFolder)
    {
        yield return "/usr/bin/google-chrome";
        yield return "/usr/bin/chromium";
        yield return "/usr/bin/chromium-browser";

        foreach (string own in Under(dataFolder, "chrome"))
        {
            yield return own;
        }
    }

    /// <summary>Every file of this name under the plugin's own download, the highest version first.</summary>
    private static IEnumerable<string> Under(string dataFolder, string name)
    {
        string folder = Path.Combine(dataFolder, Downloaded);

        if (!Directory.Exists(folder))
        {
            return [];
        }

        EnumerationOptions everywhere = new() { RecurseSubdirectories = true, IgnoreInaccessible = true };

        return Directory.EnumerateFiles(folder, name, everywhere).OrderDescending(StringComparer.OrdinalIgnoreCase);
    }
}

/// <summary>How the plugin stands with a Chrome of its own.</summary>
public enum ChromeStanding
{
    /// <summary>The server starts no programs for this plugin, or this machine has nowhere to open a window.</summary>
    Unavailable,

    /// <summary>A Chrome is granted and on disk.</summary>
    Usable,

    /// <summary>A Chrome is on disk and the owner has not said yes to it.</summary>
    AwaitingApproval,

    /// <summary>No Chrome was found.</summary>
    NotFound,
}

/// <summary>The standing, and the Chrome it is about.</summary>
/// <param name="Standing">How it stands.</param>
/// <param name="Path">The granted Chrome, or the one waiting for a yes; null otherwise.</param>
/// <param name="OldCopy">Whether <paramref name="Path"/> is the plugin's own download of before October 2026.</param>
/// <param name="StartedInstead">The old copy the server starts although <paramref name="Path"/> is granted too.</param>
public sealed record ChromeState(
    ChromeStanding Standing,
    string? Path = null,
    bool OldCopy = false,
    string? StartedInstead = null);

/// <summary>
/// Finds a Chrome and asks the owner for it.
/// </summary>
/// <remarks>
/// The server runs only the exact file the owner approved for <c>process.spawn</c>, so the plugin finds the
/// file and asks for its path (<c>docs/07-solver.md</c> § Finding and being granted a Chrome). One of these
/// lives as long as the plugin, so each path is asked for once.
/// </remarks>
public sealed class ChromeGrant(
    Func<IPluginProcess> process,
    Func<IPluginGrants> grants,
    string dataFolder,
    ILogger logger,
    ChromeLocations? locations = null)
{
    /// <summary>What the owner reads when deciding.</summary>
    public const string Reason =
        "Started out of sight to get past the challenge some sources put up. Without it 1337x, TorrentBay, EZTV "
        + "and the other sources behind a challenge are not read.";

    private static readonly string[] Names = ["chrome", "google-chrome", "chromium", "chromium-browser"];

    private readonly ChromeLocations _locations = locations ?? ChromeLocations.OfThisMachine();
    private readonly HashSet<string> _asked = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The kind of grant that lets a plugin start a program.</summary>
    public static string Kind => PluginGrantKind.ForCapability(PluginCapabilityNames.ProcessSpawn);

    /// <summary>How it stands now. Asks the owner for nothing and starts nothing.</summary>
    public async Task<ChromeState> LookAsync(CancellationToken ct)
    {
        if (!_locations.CanShowAWindow || !CanStartPrograms())
        {
            return new(ChromeStanding.Unavailable);
        }

        string[] held = [.. (await HeldAsync(ct)).Where(File.Exists)];

        // Installed before the old copy, and otherwise in the order given: the order is stable.
        string? granted = held.Where(IsAChrome).OrderBy(IsOldCopy).FirstOrDefault();

        if (granted is not null)
        {
            string started = StartedFor(held, granted);

            return new(ChromeStanding.Usable, granted, IsOldCopy(granted), started == granted ? null : started);
        }

        return _locations.Candidates(dataFolder).Where(File.Exists).OrderBy(IsOldCopy).FirstOrDefault() is string found
            ? new(ChromeStanding.AwaitingApproval, found, IsOldCopy(found))
            : new(ChromeStanding.NotFound);
    }

    /// <summary>
    /// The same look, and the owner is asked for a Chrome that waits for a yes: the one found, or an
    /// installed one while only the old copy is granted.
    /// </summary>
    public async Task<ChromeState> AskAsync(CancellationToken ct)
    {
        ChromeState state = await LookAsync(ct);

        string? found = state switch
        {
            { Standing: ChromeStanding.AwaitingApproval } => state.Path,
            { Standing: ChromeStanding.Usable, OldCopy: true } =>
                _locations.Candidates(dataFolder).FirstOrDefault(path => File.Exists(path) && !IsOldCopy(path)),
            _ => null,
        };

        if (found is null || !FirstTime(found))
        {
            return state;
        }

        try
        {
            await grants().RequestAsync(Kind, found, Reason, ct);

            logger.LogWarning(
                "Waiting for permission to start {Chrome}. Approve it on the plugin's page in the server's dashboard.",
                found);
        }
        catch (PluginRefusedException refused)
        {
            logger.LogWarning("The server would not take the request to start {Chrome}: {Reason}", found, refused.Message);
        }

        return state;
    }

    private static bool IsAChrome(string path)
    {
        return Names.Contains(Path.GetFileNameWithoutExtension(path), StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// The file the server starts when it is asked for <paramref name="chosen"/> by name: the first one
    /// approved under that name, which need not be the one chosen.
    /// </summary>
    private static string StartedFor(IEnumerable<string> held, string chosen)
    {
        string name = Path.GetFileNameWithoutExtension(chosen);

        return held.First(path =>
            string.Equals(Path.GetFileNameWithoutExtension(path), name, StringComparison.OrdinalIgnoreCase)
            || string.Equals(Path.GetFileName(path), name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Whether this is the plugin's own download, which gets no updates.</summary>
    private bool IsOldCopy(string path)
    {
        string copies = Path.Combine(Path.GetFullPath(dataFolder), ChromeLocations.Downloaded) + Path.DirectorySeparatorChar;

        return Path.GetFullPath(path).StartsWith(
            copies,
            OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
    }

    private bool FirstTime(string path)
    {
        lock (_asked)
        {
            return _asked.Add(path);
        }
    }

    private bool CanStartPrograms()
    {
        try
        {
            return process() is not null;
        }
        catch (PluginRefusedException)
        {
            // A server that wires no process facade: an ordinary server, not a fault.
            return false;
        }
    }

    private async Task<IReadOnlyList<string>> HeldAsync(CancellationToken ct)
    {
        try
        {
            return await grants().GetAsync(Kind, ct);
        }
        catch (PluginRefusedException refused)
        {
            logger.LogDebug("The server would not say what may be started: {Reason}", refused.Message);

            return [];
        }
    }
}
