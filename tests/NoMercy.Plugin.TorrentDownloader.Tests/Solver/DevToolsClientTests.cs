using System.Text.Json;
using NoMercy.Plugin.TorrentDownloader.Solver.DevTools;
using NoMercy.Plugin.TorrentDownloader.Tests.TestSupport;
using Xunit;

namespace NoMercy.Plugin.TorrentDownloader.Tests.Solver;

/// <summary>
/// The plugin's own client of the DevTools protocol (<c>docs/07-solver.md</c> § The browser), over a
/// scripted channel.
/// </summary>
public sealed class DevToolsClientTests
{
    [Fact]
    public async Task AnAnswerIsMatchedToItsCommandByIdWhenAnswersComeOutOfOrder()
    {
        ScriptedSocket socket = new();
        await using DevToolsClient client = new(socket);

        Task<JsonElement> first = client.SendAsync("One.first", new() { ["a"] = 1 }, null, CancellationToken.None);
        Task<JsonElement> second = client.SendAsync("Two.second", null, "a-session", CancellationToken.None);

        socket.Push("""{"id":2,"result":{"who":"second"}}""");
        socket.Push("""{"id":1,"result":{"who":"first"}}""");

        Assert.Equal("first", (await first).GetProperty("who").GetString());
        Assert.Equal("second", (await second).GetProperty("who").GetString());

        Assert.Equal(1, socket.Sent[0].GetProperty("params").GetProperty("a").GetInt32());
        Assert.False(socket.Sent[0].TryGetProperty("sessionId", out _));
        Assert.Equal("a-session", socket.Sent[1].GetProperty("sessionId").GetString());
    }

    [Fact]
    public async Task AnEventBetweenACommandAndItsAnswerIsIgnored()
    {
        ScriptedSocket socket = new();
        await using DevToolsClient client = new(socket);

        Task<JsonElement> asked = client.SendAsync("Page.navigate", null, "s", CancellationToken.None);

        socket.Push("""{"method":"Page.frameStartedLoading","params":{},"sessionId":"s"}""");
        socket.Push("""{"id":1,"result":{"frameId":"f"}}""");

        Assert.Equal("f", (await asked).GetProperty("frameId").GetString());
    }

    [Fact]
    public async Task AMessageInThreeFramesIsOneMessage()
    {
        ScriptedSocket socket = new();
        await using DevToolsClient client = new(socket);

        Task<JsonElement> asked = client.SendAsync("Runtime.evaluate", null, "s", CancellationToken.None);

        socket.PushFrames("""{"id":1,"res""", """ult":{"value":"a long """, """page"}}""");

        Assert.Equal("a long page", (await asked).GetProperty("value").GetString());
    }

    [Fact]
    public async Task AnErrorAnswerFailsItsCommandWithTheBrowsersWords()
    {
        ScriptedSocket socket = new();
        await using DevToolsClient client = new(socket);

        Task<JsonElement> asked = client.SendAsync("Target.attachToTarget", null, null, CancellationToken.None);

        socket.Push("""{"id":1,"error":{"code":-32602,"message":"No target with given id found"}}""");

        DevToolsException refused = await Assert.ThrowsAsync<DevToolsException>(() => asked);

        Assert.Contains("No target with given id found", refused.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AClosedChannelFailsWhatIsWaitingAndWhatIsAskedAfterwards()
    {
        ScriptedSocket socket = new();
        await using DevToolsClient client = new(socket);

        Task<JsonElement> asked = client.SendAsync("Page.reload", null, "s", CancellationToken.None);

        socket.Close();

        await Assert.ThrowsAsync<IOException>(() => asked.WaitAsync(TimeSpan.FromSeconds(10)));
        Assert.True(client.IsClosed);
        await Assert.ThrowsAsync<IOException>(() => client.SendAsync("Page.reload", null, "s", CancellationToken.None));
    }

    /// <remarks>A page's markup is the largest thing asked for. Without a limit the buffer grows as long as frames come.</remarks>
    [Fact]
    public async Task AMessageOverTheLimitFailsTheWaitingCommandAndClosesTheChannel()
    {
        const string Answer = """{"id":1,"result":{"value":"0123456789012345678901234567890123456789"}}""";

        ScriptedSocket socket = new();
        await using DevToolsClient client = new(socket, maxMessageBytes: Answer.Length - 1);

        Task<JsonElement> asked = client.SendAsync("Runtime.evaluate", null, "s", CancellationToken.None);

        socket.Push(Answer);

        IOException refused = await Assert.ThrowsAsync<IOException>(() => asked.WaitAsync(TimeSpan.FromSeconds(10)));

        Assert.Contains($"sent more than the limit of {Answer.Length - 1} bytes", refused.Message, StringComparison.Ordinal);
        Assert.True(client.IsClosed);
        Assert.True(socket.Disposed);

        IOException later = await Assert.ThrowsAsync<IOException>(
            () => client.SendAsync("Page.reload", null, "s", CancellationToken.None));

        Assert.Equal(refused.Message, later.Message);
    }

    /// <remarks>Waiting for the end of the message first would let one without an end fill the memory.</remarks>
    [Fact]
    public async Task AMessageOverTheLimitIsRefusedBeforeItsEndArrives()
    {
        ScriptedSocket socket = new();
        await using DevToolsClient client = new(socket, maxMessageBytes: 20);

        Task<JsonElement> asked = client.SendAsync("Runtime.evaluate", null, "s", CancellationToken.None);

        socket.PushUnfinished("""{"id":1,"result":{"value":""");

        IOException refused = await Assert.ThrowsAsync<IOException>(() => asked.WaitAsync(TimeSpan.FromSeconds(10)));

        Assert.Contains("sent more than the limit", refused.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AMessageOfTheLimitItselfIsDelivered()
    {
        const string Answer = """{"id":1,"result":{"value":"0123456789012345678901234567890123456789"}}""";

        ScriptedSocket socket = new();
        await using DevToolsClient client = new(socket, maxMessageBytes: Answer.Length);

        Task<JsonElement> asked = client.SendAsync("Runtime.evaluate", null, "s", CancellationToken.None);

        socket.Push(Answer);

        Assert.Equal(40, (await asked.WaitAsync(TimeSpan.FromSeconds(10))).GetProperty("value").GetString()!.Length);
        Assert.False(client.IsClosed);
    }

    [Fact]
    public async Task ACommandWithNoAnswerTimesOut()
    {
        ScriptedSocket socket = new();
        await using DevToolsClient client = new(socket, timeout: TimeSpan.FromMilliseconds(50));

        TimeoutException late = await Assert.ThrowsAsync<TimeoutException>(() => client
            .SendAsync("Page.navigate", null, "s", CancellationToken.None)
            .WaitAsync(TimeSpan.FromSeconds(10)));

        Assert.Contains("Page.navigate", late.Message, StringComparison.Ordinal);
    }
}
