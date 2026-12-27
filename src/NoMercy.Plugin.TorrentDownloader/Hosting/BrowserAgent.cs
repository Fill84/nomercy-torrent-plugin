using System.Globalization;

namespace NoMercy.Plugin.TorrentDownloader.Hosting;

/// <summary>
/// What a plain request calls itself: a Chrome of about today's version.
/// </summary>
/// <remarks>
/// <para>
/// A real browser's, because half these sites answer a client that names itself as a robot with a challenge
/// — and the plugin then spends a browser solving a challenge it caused.
/// </para>
/// <para>
/// <strong>And a current one, because an old one is answered the same way.</strong> This was a constant,
/// Chrome 131, from late 2024. Measured on 27 December 2026 with this plugin's own client: SceneSource's JSON
/// address and PreDB's feed answered Chrome 147 and older with a challenge, and Chrome 153 and newer plainly;
/// the Chrome of that day was 159. Nothing said so: it read as the site being behind a challenge.
/// </para>
/// <para>
/// So the version follows the date. Chrome 131 reached everybody on 12 November 2024 and a new version
/// follows every four weeks; counted that way the figure trails the real one by a version at most (158 for
/// 159 on the day it was measured), which is the safe side to be on.
/// </para>
/// </remarks>
public static class BrowserAgent
{
    private const int FirstVersion = 131;

    private const int DaysAVersion = 28;

    /// <summary>The day Chrome 131 reached everybody.</summary>
    private static readonly DateTimeOffset FirstDay = new(2024, 11, 12, 0, 0, 0, TimeSpan.Zero);

    /// <summary>The Chrome version a request names on this day. Never older than Chrome 131.</summary>
    public static int Major(DateTimeOffset now)
    {
        int days = (int)Math.Floor((now - FirstDay).TotalDays);

        return days <= 0 ? FirstVersion : FirstVersion + (days / DaysAVersion);
    }

    /// <summary>The whole user agent for this day.</summary>
    public static string For(DateTimeOffset now)
    {
        string version = Major(now).ToString(CultureInfo.InvariantCulture);

        return $"Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/{version}.0.0.0 Safari/537.36";
    }
}
