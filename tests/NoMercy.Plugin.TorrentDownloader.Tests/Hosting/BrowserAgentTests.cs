using NoMercy.Plugin.TorrentDownloader.Hosting;
using Xunit;

namespace NoMercy.Plugin.TorrentDownloader.Tests.Hosting;

/// <remarks>
/// <strong>C9.</strong> What a plain request calls itself was a constant, Chrome 131, from late 2024. Two
/// years on, SceneSource's JSON address and PreDB's feed answered it with a challenge and answered a current
/// Chrome plainly (measured 27 December 2026: 147 and older challenged, 153 and newer plain, the Chrome of the
/// day 159). Nothing said so: it read as the site being behind a challenge.
/// </remarks>
public class BrowserAgentTests
{
    private static readonly DateTimeOffset Chrome131 = new(2024, 11, 12, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void OnTheDayItWasMeasuredTheAgentIsOneTheSitesAnswerPlainly()
    {
        DateTimeOffset measured = new(2026, 12, 27, 0, 0, 0, TimeSpan.Zero);

        // 153 and newer were answered plainly, and the Chrome of that day was 159.
        Assert.InRange(BrowserAgent.Major(measured), 153, 159);
        Assert.Equal(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/158.0.0.0 Safari/537.36",
            BrowserAgent.For(measured));
    }

    [Fact]
    public void TheVersionGoesUpByOneEveryFourWeeks()
    {
        Assert.Equal(131, BrowserAgent.Major(Chrome131));
        Assert.Equal(131, BrowserAgent.Major(Chrome131.AddDays(27)));
        Assert.Equal(132, BrowserAgent.Major(Chrome131.AddDays(28)));
        Assert.Equal(144, BrowserAgent.Major(Chrome131.AddDays(28 * 13)));
    }

    [Fact]
    public void AClockSetBeforeChrome131NamesChrome131()
    {
        Assert.Equal(131, BrowserAgent.Major(new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero)));
    }

    [Fact]
    public void TwoYearsAfterTheMeasurementItHasNotStoodStill()
    {
        Assert.Equal(184, BrowserAgent.Major(new DateTimeOffset(2028, 12, 27, 0, 0, 0, TimeSpan.Zero)));
    }
}
