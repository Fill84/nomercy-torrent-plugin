using NoMercy.Plugin.TorrentDownloader.Solver;
using NoMercy.Plugin.TorrentDownloader.Tests.TestSupport;
using Xunit;

namespace NoMercy.Plugin.TorrentDownloader.Tests.Solver;

/// <summary>Finding a Chrome and being granted it (<c>docs/07-solver.md</c> § Finding and being granted a Chrome).</summary>
public sealed class ChromeGrantTests : IDisposable
{
    private readonly string _folder =
        Path.Combine(Path.GetTempPath(), "nomercy-torrent-tests", Guid.NewGuid().ToString("n"));

    private string Installed(params string[] parts)
    {
        string path = Path.Combine([_folder, .. parts]);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, string.Empty);

        return path;
    }

    private ChromeGrant Grant(FakeChrome? process, FakeGrants grants, bool window = true, params string[] candidates)
    {
        return new(
            () => process ?? new FakePluginContext().Process,
            () => grants,
            _folder,
            new CapturingLogger(),
            new(_ => candidates, window));
    }

    [Fact]
    public async Task WithNoGrantTheFirstChromeOnDiskIsAskedForOnce()
    {
        string found = Installed("second", "chrome.exe");
        FakeGrants grants = new();
        ChromeGrant grant = Grant(new(), grants, true, Path.Combine(_folder, "absent", "chrome.exe"), found);

        ChromeState first = await grant.AskAsync(CancellationToken.None);
        await grant.AskAsync(CancellationToken.None);

        Assert.Equal(new(ChromeStanding.AwaitingApproval, found), first);
        (string kind, string scope, string reason) = Assert.Single(grants.Requested);
        Assert.Equal("capability.process.spawn", kind);
        Assert.Equal(found, scope);
        Assert.Contains("1337x, TorrentBay, EZTV", reason, StringComparison.Ordinal);
    }

    [Fact]
    public async Task LookingAsksForNothing()
    {
        FakeGrants grants = new();

        await Grant(new(), grants, true, Installed("chrome.exe")).LookAsync(CancellationToken.None);

        Assert.Empty(grants.Requested);
    }

    [Theory]
    [InlineData("chrome.exe")]
    [InlineData("google-chrome")]
    [InlineData("chromium")]
    [InlineData("chromium-browser")]
    public async Task AGrantedChromeThatExistsIsUsableAndNothingIsAsked(string name)
    {
        string held = Installed("held", name);
        FakeGrants grants = new();
        grants.Hold(ChromeGrant.Kind, held);

        ChromeState state = await Grant(new(), grants, true, Installed("other", "chrome.exe")).AskAsync(CancellationToken.None);

        Assert.Equal(new(ChromeStanding.Usable, held), state);
        Assert.Empty(grants.Requested);
    }

    [Fact]
    public async Task AGrantedPathThatNoLongerExistsOrIsNotAChromeIsNotUsable()
    {
        FakeGrants grants = new();
        grants.Hold(ChromeGrant.Kind, Path.Combine(_folder, "gone", "chrome.exe"));
        grants.Hold(ChromeGrant.Kind, Installed("ffmpeg.exe"));
        string found = Installed("here", "chrome.exe");

        ChromeState state = await Grant(new(), grants, true, found).LookAsync(CancellationToken.None);

        Assert.Equal(new(ChromeStanding.AwaitingApproval, found), state);
    }

    [Fact]
    public async Task WithNoChromeOnDiskNothingIsAsked()
    {
        FakeGrants grants = new();

        ChromeState state = await Grant(new(), grants, true, Path.Combine(_folder, "chrome.exe")).AskAsync(CancellationToken.None);

        Assert.Equal(new(ChromeStanding.NotFound), state);
        Assert.Empty(grants.Requested);
    }

    [Fact]
    public async Task WithNoProcessFacadeOrNowhereToShowAWindowThereIsNoOwnChromeAndNothingIsAsked()
    {
        FakeGrants grants = new();
        string found = Installed("chrome.exe");

        Assert.Equal(ChromeStanding.Unavailable, (await Grant(null, grants, true, found).AskAsync(CancellationToken.None)).Standing);
        Assert.Equal(ChromeStanding.Unavailable, (await Grant(new(), grants, false, found).AskAsync(CancellationToken.None)).Standing);
        Assert.Empty(grants.Requested);
    }

    /// <remarks>The old download gets no updates and browses sites laden with adverts.</remarks>
    [Fact]
    public async Task AnInstalledChromeThatIsGrantedWinsOverThePluginsOldCopy()
    {
        string copy = Installed("browser", "old", "chrome");
        string installed = Installed("installed", "google-chrome");
        FakeGrants grants = new();
        grants.Hold(ChromeGrant.Kind, copy);
        grants.Hold(ChromeGrant.Kind, installed);

        ChromeState state = await Grant(new(), grants, true, installed, copy).AskAsync(CancellationToken.None);

        Assert.Equal(new(ChromeStanding.Usable, installed), state);
        Assert.Empty(grants.Requested);
    }

    /// <remarks>
    /// The server starts the first approved file of a name. Both are <c>chrome.exe</c> on Windows, so an old
    /// copy approved first is still what runs, and only the owner can take that approval back.
    /// </remarks>
    [Fact]
    public async Task AnOldCopyApprovedFirstUnderTheSameNameIsStillStartedAndTheOwnerIsTold()
    {
        string copy = Installed("browser", "old", "chrome.exe");
        string installed = Installed("installed", "chrome.exe");
        FakeGrants grants = new();
        grants.Hold(ChromeGrant.Kind, copy);
        grants.Hold(ChromeGrant.Kind, installed);

        ChromeState state = await Grant(new(), grants, true, installed, copy).LookAsync(CancellationToken.None);

        Assert.Equal(new(ChromeStanding.Usable, installed, StartedInstead: copy), state);
        Assert.Equal(
            new(
                $"The server still starts the old copy at {copy}, which gets no updates. Take back its approval on "
                + $"the plugin's page in the server's dashboard, and {installed} is started instead.",
                false),
            ChallengeBrowser.Verdict(state, null, null));
    }

    [Fact]
    public async Task WhileTheOldCopyIsInUseTheInstalledChromeIsAskedForOnceAndNothingIsSwitchedOff()
    {
        string copy = Installed("browser", "old", "chrome.exe");
        string installed = Installed("installed", "chrome.exe");
        FakeGrants grants = new();
        grants.Hold(ChromeGrant.Kind, copy);
        ChromeGrant grant = Grant(new(), grants, true, copy, installed);

        ChromeState state = await grant.AskAsync(CancellationToken.None);
        await grant.AskAsync(CancellationToken.None);

        Assert.Equal(new(ChromeStanding.Usable, copy, OldCopy: true), state);
        Assert.Equal(installed, Assert.Single(grants.Requested).Host);
        Assert.Equal(new(null, false), ChallengeBrowser.Verdict(state, null, "No browser."));
    }

    [Fact]
    public async Task AnInstalledChromeIsAskedForBeforeTheOldCopyAndTheOldCopyIsSaidToBeOld()
    {
        string copy = Installed("browser", "old", "chrome.exe");
        string installed = Installed("installed", "chrome.exe");

        Assert.Equal(
            new(ChromeStanding.AwaitingApproval, installed),
            await Grant(new(), new(), true, copy, installed).LookAsync(CancellationToken.None));

        ChromeState alone = await Grant(new(), new(), true, copy).LookAsync(CancellationToken.None);

        Assert.Equal(new(ChromeStanding.AwaitingApproval, copy, OldCopy: true), alone);
        Assert.EndsWith(
            $": {copy}. It is an old copy that gets no updates; a browser installed on the server is the better choice.",
            ChallengeBrowser.Verdict(alone, null, null).Sentence,
            StringComparison.Ordinal);
    }

    /// <summary>A Windows machine whose program folders are under the test's folder.</summary>
    private ChromeGrant Windows(FakeGrants grants)
    {
        string? Variable(string name) => Path.Combine(_folder, name);

        return new(
            () => new FakeChrome(),
            () => grants,
            _folder,
            new CapturingLogger(),
            new(dataFolder => ChromeLocations.OnWindows(Variable, dataFolder), true));
    }

    private static readonly string[] ChromeAt = ["ProgramFiles", "Google", "Chrome", "Application", "chrome.exe"];
    private static readonly string[] EdgeAt = ["ProgramFiles(x86)", "Microsoft", "Edge", "Application", "msedge.exe"];
    private static readonly string[] BraveAt = ["ProgramFiles", "BraveSoftware", "Brave-Browser", "Application", "brave.exe"];

    [Theory]
    [InlineData("brave")]
    [InlineData("msedge")]
    public async Task AMachineWithOnlyBraveOrEdgeIsAskedForItAndStartsItByItsOwnName(string name)
    {
        string installed = Installed(name == "brave" ? BraveAt : EdgeAt);
        FakeGrants grants = new();
        ChromeGrant grant = Windows(grants);

        Assert.Equal(new(ChromeStanding.AwaitingApproval, installed), await grant.AskAsync(CancellationToken.None));
        Assert.Equal(installed, Assert.Single(grants.Requested).Host);

        grants.Hold(ChromeGrant.Kind, installed);
        FakeChrome process = new();
        await using OwnChromeTabs tabs = new(
            () => process, grant, _folder, new CapturingLogger(), connect: process.ConnectAsync, ask: process.AskAsync);

        IBrowserTab tab = (await tabs.ForAsync("www.1337x.to", CancellationToken.None))!;
        await tab.GoToAsync(new("https://www.1337x.to/"), CancellationToken.None);

        Assert.Equal(name, Assert.Single(process.Spawned).Binary);
    }

    [Fact]
    public async Task WithSeveralBrowsersAndNoneGrantedOnlyTheFirstIsAskedFor()
    {
        Installed(BraveAt);
        string chrome = Installed(ChromeAt);
        FakeGrants grants = new();
        ChromeGrant grant = Windows(grants);

        await grant.AskAsync(CancellationToken.None);
        await grant.AskAsync(CancellationToken.None);

        Assert.Equal(chrome, Assert.Single(grants.Requested).Host);
    }

    [Fact]
    public async Task AGrantedBrowserIsUsedAndAnotherInstalledOneIsNotAskedFor()
    {
        string brave = Installed(BraveAt);
        Installed(ChromeAt);
        FakeGrants grants = new();
        grants.Hold(ChromeGrant.Kind, brave);

        ChromeState state = await Windows(grants).AskAsync(CancellationToken.None);

        Assert.Equal(new(ChromeStanding.Usable, brave), state);
        Assert.Empty(grants.Requested);
    }

    /// <remarks>Chrome, Brave, Edge, Chromium, and the old download last: Edge is the one that needs a window.</remarks>
    [Fact]
    public async Task AmongSeveralGrantedTheOrderOfTheFamiliesDecides()
    {
        string[] granted =
        [
            Installed("browser", "old", "chrome.exe"),
            Installed("LOCALAPPDATA", "Chromium", "Application", "chrome.exe"),
            Installed(EdgeAt),
            Installed(BraveAt),
            Installed(ChromeAt),
        ];

        // Each in turn, the best left held, whatever order they were approved in.
        for (int left = granted.Length; left > 0; left--)
        {
            FakeGrants grants = new();

            foreach (string one in granted[..left])
            {
                grants.Hold(ChromeGrant.Kind, one);
            }

            ChromeState state = await Windows(grants).LookAsync(CancellationToken.None);

            Assert.Equal(granted[left - 1], state.Path);

            // Chrome and Chromium are both chrome.exe, as the old copy is: the server starts the first approved.
            Assert.Equal(left is 5 or 2 ? granted[0] : null, state.StartedInstead);
        }
    }

    /// <remarks>What the server starts is what is reported, where no old copy is involved.</remarks>
    [Fact]
    public async Task OfTwoInstalledFilesOfOneNameTheOneApprovedFirstIsTheOneInUse()
    {
        string chromium = Installed("LOCALAPPDATA", "Chromium", "Application", "chrome.exe");
        FakeGrants grants = new();
        grants.Hold(ChromeGrant.Kind, chromium);
        grants.Hold(ChromeGrant.Kind, Installed(ChromeAt));

        Assert.Equal(new(ChromeStanding.Usable, chromium), await Windows(grants).LookAsync(CancellationToken.None));
    }

    [Theory]
    [InlineData("chrome")]
    [InlineData("google-chrome")]
    [InlineData("google-chrome-stable")]
    [InlineData("chromium")]
    [InlineData("chromium-browser")]
    [InlineData("msedge.exe")]
    [InlineData("microsoft-edge")]
    [InlineData("microsoft-edge-stable")]
    [InlineData("BRAVE.EXE")]
    [InlineData("brave-browser")]
    [InlineData("brave-browser-stable")]
    [InlineData("Google Chrome")]
    [InlineData("Microsoft Edge")]
    [InlineData("Brave Browser")]
    [InlineData("Chromium")]
    public async Task AGrantUnderAnyNameOfTheChromeFamilyIsUsable(string name)
    {
        string held = Installed("held", name);
        FakeGrants grants = new();
        grants.Hold(ChromeGrant.Kind, held);

        Assert.Equal(new(ChromeStanding.Usable, held), await Windows(grants).LookAsync(CancellationToken.None));
    }

    [Theory]
    [InlineData("firefox.exe")]
    [InlineData("opera.exe")]
    [InlineData("chromedriver.exe")]
    public async Task AGrantUnderAnotherNameIsNotUsable(string name)
    {
        FakeGrants grants = new();
        grants.Hold(ChromeGrant.Kind, Installed("held", name));

        Assert.Equal(new(ChromeStanding.NotFound), await Windows(grants).LookAsync(CancellationToken.None));
    }

    [Fact]
    public void TheWindowsListIsChromeBraveEdgeChromium()
    {
        string At(params string[] parts) => Path.Combine([_folder, .. parts]);

        Assert.Equal(
            [
                At("ProgramFiles", "Google", "Chrome", "Application", "chrome.exe"),
                At("ProgramFiles(x86)", "Google", "Chrome", "Application", "chrome.exe"),
                At("LOCALAPPDATA", "Google", "Chrome", "Application", "chrome.exe"),
                At("ProgramFiles", "BraveSoftware", "Brave-Browser", "Application", "brave.exe"),
                At("ProgramFiles(x86)", "BraveSoftware", "Brave-Browser", "Application", "brave.exe"),
                At("LOCALAPPDATA", "BraveSoftware", "Brave-Browser", "Application", "brave.exe"),
                At("ProgramFiles(x86)", "Microsoft", "Edge", "Application", "msedge.exe"),
                At("ProgramFiles", "Microsoft", "Edge", "Application", "msedge.exe"),
                At("LOCALAPPDATA", "Chromium", "Application", "chrome.exe"),
            ],
            ChromeLocations.OnWindows(name => Path.Combine(_folder, name), _folder));
    }

    [Fact]
    public void TheLinuxAndMacListsAreTheOnesWrittenDown()
    {
        Assert.Equal(
            [
                "/usr/bin/google-chrome",
                "/usr/bin/google-chrome-stable",
                "/usr/bin/chromium",
                "/usr/bin/chromium-browser",
                "/usr/bin/brave-browser",
                "/usr/bin/brave-browser-stable",
                "/usr/bin/microsoft-edge",
                "/usr/bin/microsoft-edge-stable",
            ],
            ChromeLocations.OnLinux(_folder));
        Assert.Equal(
            [
                "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome",
                "/Applications/Brave Browser.app/Contents/MacOS/Brave Browser",
                "/Applications/Microsoft Edge.app/Contents/MacOS/Microsoft Edge",
                "/Applications/Chromium.app/Contents/MacOS/Chromium",
            ],
            ChromeLocations.OnMacOs());
    }

    /// <remarks>The plugin's own download from before October is still on a server that had it.</remarks>
    [Fact]
    public void AChromeUnderThePluginsDataFolderIsACandidate()
    {
        string name = OperatingSystem.IsWindows() ? "chrome.exe" : "chrome";
        string downloaded = Installed("browser", "browser", "Chrome", "Win64-151", "chrome-win64", name);

        Assert.Contains(downloaded, ChromeLocations.OfThisMachine().Candidates(_folder));
    }

    public void Dispose()
    {
        TemporaryFolder.Forget(_folder);
    }
}
