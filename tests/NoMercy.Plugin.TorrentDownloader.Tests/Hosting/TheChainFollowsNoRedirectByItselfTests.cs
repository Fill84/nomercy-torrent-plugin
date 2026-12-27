using System.Net;
using System.Net.Sockets;
using System.Text;
using NoMercy.Plugin.TorrentDownloader.Configuration;
using NoMercy.Plugin.TorrentDownloader.Core.Activity;
using NoMercy.Plugin.TorrentDownloader.Core.Pipeline;
using NoMercy.Plugin.TorrentDownloader.Core.Sources;
using NoMercy.Plugin.TorrentDownloader.Hosting;
using NoMercy.Plugin.TorrentDownloader.Tests.TestSupport;

using Xunit;

namespace NoMercy.Plugin.TorrentDownloader.Tests.Hosting;

/// <summary>The client the chain makes for itself leaves every redirect to the fetch.</summary>
public sealed class TheChainFollowsNoRedirectByItselfTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "nomercy-redirect-" + Guid.NewGuid().ToString("n")[..8]);

    /// <remarks>
    /// A handler a test hands over cannot show this, so the chain makes its own client and asks a real
    /// server on this machine. It answers with a redirect to a name the owner has not permitted. A client
    /// that follows by itself asks that name before the fetch hears of it.
    /// </remarks>
    [Fact]
    public async Task ARedirectToAHostNotPermittedSendsNothingThere()
    {
        using TcpListener server = new(IPAddress.Loopback, 0);
        server.Start();

        int port = ((IPEndPoint)server.LocalEndpoint).Port;
        List<string> asked = [];
        using CancellationTokenSource stop = new();
        Task serving = Serve(server, port, asked, stop.Token);

        FakeGrants grants = new();
        grants.Grant("127.0.0.1");

        FakePluginContext context = new() { DataFolderPath = _folder, Permits = grants };
        SourceDefinition source = new("Mine", "site", $"http://127.0.0.1:{port}/search?q={{query}}");

        await using (Chain chain = new(context, new ActivityJournal(), [source]))
        {
            await chain.Find(new Settings()).AskAsync(
                source,
                new SearchTerm("Silo S02E01", Exact: false),
                about: null,
                CancellationToken.None);
        }

        await stop.CancelAsync();
        await serving;

        Assert.StartsWith("GET /search", Assert.Single(asked), StringComparison.Ordinal);
    }

    public void Dispose()
    {
        TemporaryFolder.Forget(_folder);
    }

    /// <summary>Answers every request with a redirect to <c>localhost</c>, and writes down its first line.</summary>
    private static async Task Serve(TcpListener server, int port, List<string> asked, CancellationToken ct)
    {
        try
        {
            while (true)
            {
                using TcpClient client = await server.AcceptTcpClientAsync(ct);
                NetworkStream stream = client.GetStream();
                using StreamReader reader = new(stream, Encoding.ASCII, leaveOpen: true);

                string? first = await reader.ReadLineAsync(ct);

                while (!string.IsNullOrEmpty(await reader.ReadLineAsync(ct)))
                {
                }

                asked.Add(first ?? string.Empty);

                byte[] answer = Encoding.ASCII.GetBytes(
                    $"HTTP/1.1 302 Found\r\nLocation: http://localhost:{port}/moved\r\nContent-Length: 0\r\nConnection: close\r\n\r\n");

                await stream.WriteAsync(answer, ct);
            }
        }
        catch (OperationCanceledException)
        {
            // The test is done with the server.
        }
    }
}
