using NoMercy.Plugin.TorrentDownloader.Core.Sources;
using Xunit;

namespace NoMercy.Plugin.TorrentDownloader.Core.Tests.Sources;

public class AddressesTests
{
    /// <remarks>
    /// <strong>G1.</strong> Every name in
    /// <c>api_?key|apikey|passkey|token|secret|rss_?key</c>, because an error
    /// message reaches a page, a log and the journal, and a secret in any of
    /// them is a secret published.
    /// </remarks>
    [Theory]
    [InlineData("https://x.example/?apikey=hunter2", "apikey")]
    [InlineData("https://x.example/?api_key=hunter2", "api_key")]
    [InlineData("https://x.example/?APIKEY=hunter2", "APIKEY")]
    [InlineData("https://x.example/?passkey=hunter2", "passkey")]
    [InlineData("https://x.example/?token=hunter2", "token")]
    [InlineData("https://x.example/?secret=hunter2", "secret")]
    [InlineData("https://x.example/?rss_key=hunter2", "rss_key")]
    [InlineData("https://x.example/?rsskey=hunter2", "rsskey")]
    public void ASecretParameterIsBlanked(string address, string name)
    {
        string redacted = Addresses.Redact(new(address));

        Assert.DoesNotContain("hunter2", redacted, StringComparison.Ordinal);
        Assert.Contains($"{name}={Addresses.Blanked}", redacted, StringComparison.Ordinal);
    }

    /// <remarks>
    /// The name stays and only the value goes. Which parameter it had is worth
    /// knowing when working out what went wrong; what was in it is exactly what
    /// must not be.
    /// </remarks>
    [Fact]
    public void EverythingThatIsNotASecretSurvives()
    {
        string redacted = Addresses.Redact(new("https://x.example/api?t=search&q=Silo+S03E06&apikey=hunter2&limit=100"));

        Assert.Contains("t=search", redacted, StringComparison.Ordinal);
        Assert.Contains("q=Silo+S03E06", redacted, StringComparison.Ordinal);
        Assert.Contains("limit=100", redacted, StringComparison.Ordinal);
        Assert.Contains("x.example/api", redacted, StringComparison.Ordinal);
    }

    /// <remarks>
    /// A parameter that merely looks like a secret is not one. A passkey is
    /// forty hex characters and so is an info hash: blanking by shape would
    /// make every address useless for working out what went wrong.
    /// </remarks>
    [Fact]
    public void AValueThatMerelyLooksSecretIsLeftAlone()
    {
        string redacted = Addresses.Redact(
            new("https://x.example/?hash=0123456789abcdef0123456789abcdef01234567"));

        Assert.Contains("0123456789abcdef0123456789abcdef01234567", redacted, StringComparison.Ordinal);
    }

    [Fact]
    public void AnAddressWithNoQueryIsUnchanged()
    {
        Assert.Equal("https://x.example/search/silo", Addresses.Redact(new("https://x.example/search/silo")));
    }

    /// <remarks>
    /// An address may carry a user name and a password in front of its host. Both go, and the host and
    /// everything after it stay.
    /// </remarks>
    [Theory]
    [InlineData("https://someone:hunter2@x.example/api?q=silo", "https://x.example/api?q=silo")]
    [InlineData("https://someone:hunter2@x.example:8443/api", "https://x.example:8443/api")]
    [InlineData("https://someone@x.example/api?apikey=hunter2", "https://x.example/api?apikey=***")]
    public void AUserNameAndPasswordInAnAddressAreLeftOut(string address, string said)
    {
        Assert.Equal(said, Addresses.Redact(new(address)));

        string failure = FetchFailure.For(FetchOutcome.Refused, new(address), "x.example answered 401.").ToString();

        Assert.DoesNotContain("someone", failure, StringComparison.Ordinal);
        Assert.DoesNotContain("hunter2", failure, StringComparison.Ordinal);
    }

    /// <remarks>
    /// The same rule for a line that is not an address. A log line names an address inside a sentence, an
    /// exception's message does too, and a user name and password in front of the host went into the owner's
    /// log file and the server's log as written.
    /// </remarks>
    [Theory]
    [InlineData(
        "Asking https://someone:hunter2@x.example/api?q=silo for Silo S03E06.",
        "Asking https://x.example/api?q=silo for Silo S03E06.")]
    [InlineData(
        "The tracker udp://someone@tracker.example:6969/announce did not answer.",
        "The tracker udp://tracker.example:6969/announce did not answer.")]
    [InlineData(
        "https://someone:hunter2@x.example/api?apikey=abc and http://other:pass@y.example/",
        "https://x.example/api?apikey=*** and http://y.example/")]
    [InlineData(
        "Asking http://someone:hun'ter\"2<3>@x.example/api for Silo.",
        "Asking http://x.example/api for Silo.")]
    [InlineData(
        "Asking http://someone:p@ss@x.example/api for Silo.",
        "Asking http://x.example/api for Silo.")]
    public void AUserNameAndPasswordInALineOfTextAreLeftOut(string line, string said)
    {
        Assert.Equal(said, Addresses.RedactText(line));
    }

    /// <remarks>
    /// Only what stands between the scheme and the host goes. An at sign anywhere else is not a password.
    /// </remarks>
    [Theory]
    [InlineData("Read https://x.example/users/@someone/feed and found 40 names.")]
    [InlineData("https://x.example/search?q=someone@mail.example answered 200.")]
    [InlineData("The owner is someone@mail.example, said the page.")]
    [InlineData("magnet:?xt=urn:btih:0123456789abcdef0123456789abcdef01234567&dn=Silo@Home")]
    public void AnAtSignThatIsNotInFrontOfAHostIsLeftAlone(string line)
    {
        Assert.Equal(line, Addresses.RedactText(line));
    }

    /// <remarks>
    /// Not being able to read an address is not a reason to publish it.
    /// </remarks>
    [Fact]
    public void NoAddressSaysSoRatherThanNothing()
    {
        Assert.Equal("(no address)", Addresses.Redact(null));
    }
}
