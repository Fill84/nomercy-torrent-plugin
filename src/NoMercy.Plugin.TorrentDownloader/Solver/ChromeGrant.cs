using Microsoft.Extensions.Logging;
using NoMercy.PluginSdk.Abstractions;

namespace NoMercy.Plugin.TorrentDownloader.Solver;

/// <summary>Where a browser of the Chrome family may be on a machine, and whether a window can be opened there at all.</summary>
/// <param name="Candidates">Given the plugin's data folder, the paths to try, best first. They need not exist.</param>
/// <param name="CanShowAWindow">Whether the plugin's own browser, which is a real window, can run here.</param>
public sealed record ChromeLocations(Func<string, IEnumerable<string>> Candidates, bool CanShowAWindow)
{
    /// <summary>The folder under the data folder where the plugin's own download of before October 2026 sits.</summary>
    internal const string Downloaded = "browser";

    /// <summary>The places a browser of the Chrome family is installed on this machine's system.</summary>
    /// <remarks>
    /// On Linux a window needs a display, and nothing here starts one, so without <c>DISPLAY</c> there is no
    /// own browser.
    /// </remarks>
    public static ChromeLocations OfThisMachine()
    {
        if (OperatingSystem.IsWindows())
        {
            return new(dataFolder => OnWindows(Environment.GetEnvironmentVariable, dataFolder), true);
        }

        if (OperatingSystem.IsMacOS())
        {
            return new(_ => OnMacOs(), true);
        }

        return new(OnLinux, OperatingSystem.IsLinux() && !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DISPLAY")));
    }

    /// <summary>Chrome, Brave, Edge, Chromium, and the plugin's old download last.</summary>
    /// <remarks>Edge after Brave: it is the one that needs a window (<see cref="OwnChrome"/>).</remarks>
    /// <param name="variable">The system's environment, for its program folders.</param>
    /// <param name="dataFolder">The plugin's data folder.</param>
    public static IEnumerable<string> OnWindows(Func<string, string?> variable, string dataFolder)
    {
        (string[] Under, string[] File)[] installed =
        [
            (["ProgramFiles", "ProgramFiles(x86)", "LOCALAPPDATA"], ["Google", "Chrome", "Application", "chrome.exe"]),
            (["ProgramFiles", "ProgramFiles(x86)", "LOCALAPPDATA"], ["BraveSoftware", "Brave-Browser", "Application", "brave.exe"]),
            (["ProgramFiles(x86)", "ProgramFiles"], ["Microsoft", "Edge", "Application", "msedge.exe"]),
            (["LOCALAPPDATA"], ["Chromium", "Application", "chrome.exe"]),
        ];

        foreach ((string[] under, string[] file) in installed)
        {
            foreach (string name in under)
            {
                if (variable(name) is { Length: > 0 } root)
                {
                    yield return Path.Combine([root, .. file]);
                }
            }
        }

        foreach (string own in Under(dataFolder, "chrome.exe"))
        {
            yield return own;
        }
    }

    /// <summary>The same families where macOS puts them. Not measured.</summary>
    public static IEnumerable<string> OnMacOs()
    {
        return
        [
            "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome",
            "/Applications/Brave Browser.app/Contents/MacOS/Brave Browser",
            "/Applications/Microsoft Edge.app/Contents/MacOS/Microsoft Edge",
            "/Applications/Chromium.app/Contents/MacOS/Chromium",
        ];
    }

    /// <summary>The same families where Linux packages put them, then the old download. Not measured.</summary>
    public static IEnumerable<string> OnLinux(string dataFolder)
    {
        return
        [
            "/usr/bin/google-chrome",
            "/usr/bin/google-chrome-stable",
            "/usr/bin/chromium",
            "/usr/bin/chromium-browser",
            "/usr/bin/brave-browser",
            "/usr/bin/brave-browser-stable",
            "/usr/bin/microsoft-edge",
            "/usr/bin/microsoft-edge-stable",
            .. Under(dataFolder, "chrome"),
        ];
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

/// <summary>How the plugin stands with a browser of its own.</summary>
public enum ChromeStanding
{
    /// <summary>The server starts no programs for this plugin, or this machine has nowhere to open a window.</summary>
    Unavailable,

    /// <summary>A browser is granted and on disk.</summary>
    Usable,

    /// <summary>A browser is on disk and the owner has not said yes to it.</summary>
    AwaitingApproval,

    /// <summary>No browser was found.</summary>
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
/// Finds a browser of the Chrome family and asks the owner for it.
/// </summary>
/// <remarks>
/// The server runs only the exact file the owner approved for <c>process.spawn</c>, so the plugin finds the
/// file and asks for its path (<c>docs/07-solver.md</c> § Finding and being granted a browser). One of these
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

    /// <summary>
    /// The names a granted file may have, a row to a family, the preferred family first: Chrome, Brave, Edge,
    /// Chromium. All are started with the same arguments.
    /// </summary>
    private static readonly string[][] Families =
    [
        ["chrome", "google-chrome", "google-chrome-stable", "Google Chrome"],
        ["brave", "brave-browser", "brave-browser-stable", "Brave Browser"],
        ["msedge", "microsoft-edge", "microsoft-edge-stable", "Microsoft Edge"],
        ["chromium", "chromium-browser", "Chromium"],
    ];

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

        // By family, the old copy last, and within a family in the order given: the order is stable.
        string? granted = held.Where(path => Family(path) is not null).OrderBy(Rank).FirstOrDefault();

        if (granted is not null)
        {
            string started = StartedFor(held, granted);

            // Another installed file of the same name: what the server starts is what is in use.
            if (!IsOldCopy(started))
            {
                granted = started;
            }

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

    /// <summary>Which row of <see cref="Families"/> the file's name is in, or null.</summary>
    private static int? Family(string path)
    {
        string name = Path.GetFileNameWithoutExtension(path);
        int row = Array.FindIndex(Families, family => family.Contains(name, StringComparer.OrdinalIgnoreCase));

        return row < 0 ? null : row;
    }

    /// <summary>The order among granted browsers.</summary>
    private int Rank(string path)
    {
        if (IsOldCopy(path))
        {
            return Families.Length;
        }

        // Chromium on Windows is a chrome.exe too, told apart by the folder it is installed in.
        string? installedIn = Path.GetFileName(Path.GetDirectoryName(Path.GetDirectoryName(path)));

        return string.Equals(installedIn, "Chromium", StringComparison.OrdinalIgnoreCase)
            ? Families.Length - 1
            : Family(path)!.Value;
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
