using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Channels;
using NoMercy.Plugin.TorrentDownloader.Solver;
using NoMercy.Plugin.TorrentDownloader.Solver.DevTools;
using NoMercy.PluginSdk.Abstractions;

namespace NoMercy.Plugin.TorrentDownloader.Tests.TestSupport;

/// <summary>
/// A Chrome that is not one: the server's process facade that "starts" it, and the answers its control
/// channel gives. Nothing is started and no socket is opened.
/// </summary>
public sealed class FakeChrome : IPluginProcess
{
    /// <summary>Every spawn asked for, in order.</summary>
    public List<(string Binary, IReadOnlyList<string> Arguments)> Spawned { get; } = [];

    public List<FakeHandle> Handles { get; } = [];

    public List<ScriptedSocket> Sockets { get; } = [];

    /// <summary>Every address a control channel was opened to.</summary>
    public List<Uri> Connected { get; } = [];

    /// <summary>Every port Chrome was asked on for the address of its control channel, in order.</summary>
    public List<int> Asked { get; } = [];

    /// <summary>How often Chrome is asked before it answers, as one still coming up does not.</summary>
    public int NotYet { get; init; }

    /// <summary>It runs and never answers.</summary>
    public bool NeverAnswers { get; init; }

    /// <summary>The question on the port is never answered, not even with "not yet".</summary>
    public bool AskHangs { get; init; }

    /// <summary>The line Chrome writes on its error output at the spawn, given the debugging port.</summary>
    public Func<int, string>? Announces { get; init; }

    /// <summary>An error output that stays open and says only what the test writes on it.</summary>
    public FakeStderr? Errors { get; init; }

    /// <summary>The address it answers instead of its own, given the port it was asked on.</summary>
    public Func<int, string>? AnswersWith { get; init; }

    /// <summary>Run at the spawn with the debugging port, for a test that listens on it.</summary>
    public Action<int>? Listens { get; init; }

    /// <summary>Where the page says it is.</summary>
    public string Address { get; set; } = "https://www.1337x.to/here";

    /// <summary>Chrome answers the rule against downloads with an error.</summary>
    public bool RefusesDownloadRule { get; init; }

    /// <summary>
    /// The pages the running Chrome has open: whether each is in a window, by its target. An ordinary window brings
    /// the pages of the last time back with it, as Brave's does.
    /// </summary>
    public Dictionary<string, bool> Pages { get; } = [];

    /// <summary>How many control channels fail to open before one does.</summary>
    public int ConnectFails { get; set; }

    /// <summary>No page can be opened in it at all.</summary>
    public bool RefusesPages { get; init; }

    /// <summary>Thrown by the spawn: the server refusing the capability.</summary>
    public PluginRefusedException? Refuses { get; set; }

    /// <summary>Set, Chrome writes this on stderr and exits before it opens its control channel.</summary>
    public string? DiesSaying { get; init; }

    /// <summary>The process that was started ends at once with code 0, and another one answers on its port, as Edge does.</summary>
    public bool StartsItselfAgain { get; init; }

    /// <summary>Whether <c>Browser.close</c> ends the process, as a healthy Chrome's does.</summary>
    public bool ExitsOnClose { get; init; } = true;

    /// <summary>Killing and disposing throw, as they may for a process already gone.</summary>
    public bool FailsToStop { get; init; }

    public string? NavigateError { get; set; }

    /// <summary>The expressions that answer with an evaluate error, as during a navigation.</summary>
    public bool EvaluateFails { get; set; }

    public string Content { get; set; } = "<html><body><p>a listing</p></body></html>";

    public string ContentType { get; set; } = "text/html";

    public string InPageBody { get; set; } = "[]";

    public List<(string Name, string Value)> Cookies { get; } = [("cf_clearance", "the-token")];

    public IReadOnlyList<IPluginProcessHandle> Running => [.. Handles.Where(handle => !handle.HasExited)];

    /// <summary>Every command sent on every channel, in order.</summary>
    public IReadOnlyList<JsonElement> Commands => [.. Sockets.SelectMany(socket => socket.Sent)];

    public Task<IPluginProcessHandle> SpawnAsync(
        string binary,
        IReadOnlyList<string> arguments,
        IReadOnlyDictionary<string, string>? environment = null,
        string? workingDirectory = null,
        CancellationToken ct = default)
    {
        Spawned.Add((binary, arguments));
        Pages.Clear();

        if (Refuses is not null)
        {
            throw Refuses;
        }

        int port = int.Parse(
            arguments.Single(one => one.StartsWith("--remote-debugging-port=", StringComparison.Ordinal))["--remote-debugging-port=".Length..],
            CultureInfo.InvariantCulture);

        FakeHandle handle = new(DiesSaying ?? Announces?.Invoke(port) ?? string.Empty) { FailsToStop = FailsToStop };

        if (Errors is not null)
        {
            handle.StandardError = Errors;
        }

        // A process that ends takes its control channel with it.
        int channel = Sockets.Count;
        handle.Ended = () => Sockets.ElementAtOrDefault(channel)?.Close();
        Handles.Add(handle);
        Listens?.Invoke(port);

        if (DiesSaying is not null)
        {
            handle.Exit(1);
        }

        if (StartsItselfAgain)
        {
            handle.Exit(0);
        }

        return Task.FromResult<IPluginProcessHandle>(handle);
    }

    /// <summary>Chrome's answer on its port: where its control channel is, or null while there is none yet.</summary>
    public Task<Uri?> AskAsync(int port, CancellationToken ct)
    {
        // A process that ended answers no more, unless another one took over from it.
        if (!StartsItselfAgain && DiesSaying is null && Handles[^1].HasExited)
        {
            return Task.FromResult<Uri?>(null);
        }

        Asked.Add(port);

        Uri? address = DiesSaying is not null || NeverAnswers || Asked.Count <= NotYet
            ? null
            : new Uri(AnswersWith?.Invoke(port) ?? $"ws://127.0.0.1:{port}/devtools/browser/the-browser");

        return AskHangs ? new TaskCompletionSource<Uri?>().Task : Task.FromResult(address);
    }

    public Task<IDevToolsSocket> ConnectAsync(Uri address, CancellationToken ct)
    {
        Connected.Add(address);

        if (ConnectFails-- > 0)
        {
            throw new IOException("The connection was reset.");
        }

        ScriptedSocket socket = new();
        socket.OnSent = command => Answer(socket, command);
        Sockets.Add(socket);

        return Task.FromResult<IDevToolsSocket>(socket);
    }

    private void Answer(ScriptedSocket socket, JsonElement command)
    {
        int id = command.GetProperty("id").GetInt32();
        string method = command.GetProperty("method").GetString()!;

        if (method == "Runtime.evaluate" && EvaluateFails)
        {
            socket.Push($$$"""{"id":{{{id}}},"error":{"code":-32000,"message":"Execution context was destroyed."}}""");

            return;
        }

        if (method == "Browser.setDownloadBehavior" && RefusesDownloadRule)
        {
            socket.Push($$$"""{"id":{{{id}}},"error":{"code":-32601,"message":"'Browser.setDownloadBehavior' wasn't found"}}""");

            return;
        }

        if (method == "Target.createTarget")
        {
            bool hidden = command.GetProperty("params").TryGetProperty("hidden", out JsonElement asked) && asked.GetBoolean();

            // As Chromium has it: a page no window shows is made only while there is a page already.
            if (RefusesPages || (hidden && Pages.Count == 0))
            {
                socket.Push($$$"""{"id":{{{id}}},"error":{"code":-32000,"message":"Hidden target can be created only when remote debugging is enabled"}}""");

                return;
            }

            Pages[$"target-{id}"] = !hidden;

            if (!hidden && !command.GetProperty("params").TryGetProperty("browserContextId", out _))
            {
                Pages["of the last time"] = true;
            }
        }

        if (method == "Target.disposeBrowserContext")
        {
            foreach (string inAWindow in Pages.Where(page => page.Value && page.Key != "of the last time").Select(page => page.Key).ToArray())
            {
                Pages.Remove(inAWindow);
            }
        }

        if (method == "Target.closeTarget")
        {
            Pages.Remove(command.GetProperty("params").GetProperty("targetId").GetString()!);
        }

        JsonObject result = method switch
        {
            "Target.createBrowserContext" => new() { ["browserContextId"] = "private" },
            "Target.createTarget" => new() { ["targetId"] = $"target-{id}" },
            "Target.attachToTarget" => new() { ["sessionId"] = $"session-{id}" },
            "Page.navigate" => NavigateError is null
                ? new() { ["frameId"] = "frame" }
                : new() { ["frameId"] = "frame", ["errorText"] = NavigateError },
            "Runtime.evaluate" => new() { ["result"] = new JsonObject { ["value"] = Value(command.GetProperty("params").GetProperty("expression").GetString()!) } },
            "Network.getCookies" => new()
            {
                ["cookies"] = new JsonArray([.. Cookies.Select(cookie => (JsonNode)new JsonObject { ["name"] = cookie.Name, ["value"] = cookie.Value })]),
            },
            _ => new(),
        };

        socket.Push(new JsonObject { ["id"] = id, ["result"] = result }.ToJsonString());

        if (method == "Browser.close" && ExitsOnClose)
        {
            Handles[^1].Exit(0);
            socket.Close();
        }
    }

    private JsonNode? Value(string expression)
    {
        return expression switch
        {
            OwnChromeTabs.ReadyExpression or OwnChromeTabs.LoadedExpression => JsonValue.Create(true),
            OwnChromeTabs.ContentExpression => JsonValue.Create(Content),
            OwnChromeTabs.ContentTypeExpression => JsonValue.Create(ContentType),
            OwnChromeTabs.UserAgentExpression => JsonValue.Create("Mozilla/5.0 (the own Chrome)"),
            OwnChromeTabs.AddressExpression => JsonValue.Create(Address),
            _ => JsonValue.Create(InPageBody),
        };
    }
}

/// <summary>The process as the server hands it over: it can exit, be killed and be disposed.</summary>
public sealed class FakeHandle(string stderr) : IPluginProcessHandle
{
    private readonly TaskCompletionSource<int> _exit = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public bool FailsToStop { get; init; }

    public bool Killed { get; private set; }

    public bool Disposed { get; private set; }

    public Action? Ended { get; set; }

    public int Id => 4321;

    public bool HasExited => _exit.Task.IsCompleted;

    public int ExitCode => _exit.Task.Result;

    public TextReader StandardOutput { get; } = new StringReader(string.Empty);

    public TextReader StandardError { get; set; } = new StringReader(stderr);

    public void Exit(int code)
    {
        if (_exit.TrySetResult(code))
        {
            Ended?.Invoke();
        }
    }

    public Task<int> WaitForExitAsync(CancellationToken ct = default)
    {
        return _exit.Task.WaitAsync(ct);
    }

    public void Kill()
    {
        Killed = true;

        if (FailsToStop)
        {
            throw new InvalidOperationException("Access is denied.");
        }

        Exit(-1);
    }

    public ValueTask DisposeAsync()
    {
        Disposed = true;

        if (FailsToStop)
        {
            throw new InvalidOperationException("Access is denied.");
        }

        return ValueTask.CompletedTask;
    }
}

/// <summary>An error output that is still open: it gives a line when the test writes one.</summary>
public sealed class FakeStderr : TextReader
{
    private readonly Channel<string> _lines = Channel.CreateUnbounded<string>();

    public void Write(string line)
    {
        _lines.Writer.TryWrite(line);
    }

    public override async Task<string?> ReadLineAsync()
    {
        return await _lines.Reader.ReadAsync();
    }
}
