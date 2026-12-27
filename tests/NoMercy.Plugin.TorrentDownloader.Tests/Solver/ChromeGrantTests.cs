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
            $": {copy}. It is an old copy that gets no updates; a Google Chrome installed on the server is the better choice.",
            ChallengeBrowser.Verdict(alone, null, null).Sentence,
            StringComparison.Ordinal);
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
