#!/usr/bin/env -S dotnet --
// acp-probe.cs: talk to an Agent Client Protocol (ACP) agent and report what it supports.
// .NET 10 file-based app, no NuGet packages.
//
// ACP is JSON-RPC 2.0 over stdio: the client (usually an editor) starts the agent as a child
// process, writes one JSON message per line to its stdin and reads one per line from its stdout.
//
// This probe plays the client role. It:
//   1. spawns the agent command (default: `kiro-cli acp`),
//   2. sends `initialize` and prints the protocol version, agent info, capabilities and auth methods,
//   3. optionally (--new-session) sends `session/new` and prints the session ID,
//   4. closes stdin and stops the agent.
//
// It never sends `session/prompt`, so no model is called and no credits are used.
//
//   dotnet run --file acp-probe.cs
//   dotnet run --file acp-probe.cs -- --new-session
//   dotnet run --file acp-probe.cs -- --agent-cmd "copilot --acp" --new-session --verbose
//
// Exit codes: 0 = success, 1 = protocol or agent error, 2 = invalid arguments.
// Output matches acp_probe.py.

using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Channels;

const int ProtocolVersion = 1; // the ACP major version this client speaks

Options options;
try
{
    options = Options.Parse(args);
}
catch (UsageException e)
{
    Console.Error.WriteLine(Options.Usage.Split('\n')[0]); // like argparse: the usage line, then the error
    Console.Error.WriteLine($"acp-probe: error: {e.Message}");
    return 2;
}
if (options.Help)
{
    Console.WriteLine(Options.Usage);
    return 0;
}

Console.WriteLine($"Agent command    : {options.AgentCmd}");
AcpConnection? conn = null;
try
{
    conn = AcpConnection.Start(options.Argv, options.Verbose);
    var init = await conn.RequestAsync("initialize", new JsonObject
    {
        ["protocolVersion"] = ProtocolVersion,
        // Advertise nothing, so the agent must not call fs/* or terminal/* on us.
        ["clientCapabilities"] = new JsonObject
        {
            ["fs"] = new JsonObject { ["readTextFile"] = false, ["writeTextFile"] = false },
            ["terminal"] = false,
        },
        ["clientInfo"] = new JsonObject { ["name"] = "acp-probe", ["title"] = "ACP Probe (AI Primer)", ["version"] = "1.0.0" },
    }, options.Timeout);
    Report.Initialize(init, ProtocolVersion);

    var chosen = init["protocolVersion"];
    if (chosen is not JsonValue v || !v.TryGetValue(out int n) || n != ProtocolVersion)
    {
        // Spec: a client that doesn't support the agent's chosen version SHOULD close the connection.
        throw new ProbeException($"agent chose protocol version {Json.Compact(chosen)}, this probe speaks {ProtocolVersion}");
    }

    if (options.NewSession)
    {
        var session = await conn.RequestAsync("session/new", new JsonObject
        {
            ["cwd"] = Directory.GetCurrentDirectory(),
            ["mcpServers"] = new JsonArray(),
        }, options.Timeout);
        Report.Session(session);
    }
    Report.Notifications(conn.Notifications);
    return 0;
}
catch (ProbeException e)
{
    if (conn is not null) Report.Notifications(conn.Notifications);
    Console.Error.WriteLine($"error: {e.Message}");
    return 1;
}
finally
{
    if (conn is not null) await conn.CloseAsync();
}

/// <summary>A protocol or agent failure. Maps to exit code 1.</summary>
sealed class ProbeException(string message) : Exception(message);

sealed class UsageException(string message) : Exception(message);

sealed record Options(string AgentCmd, string[] Argv, bool NewSession, double Timeout, bool Verbose, bool Help)
{
    public const string Usage = """
        usage: acp-probe [-h] [--agent-cmd AGENT_CMD] [--new-session] [--timeout TIMEOUT] [--verbose]

        Probe an Agent Client Protocol (ACP) agent without prompting it.

        options:
          -h, --help             show this help message and exit
          --agent-cmd AGENT_CMD  agent command line (default: "kiro-cli acp")
          --new-session          also call session/new (cwd = current directory)
          --timeout TIMEOUT      seconds to wait for each response (default: 30)
          --verbose              log JSON-RPC traffic and agent stderr to stderr
        """;

    public static Options Parse(string[] args)
    {
        string agentCmd = "kiro-cli acp";
        bool newSession = false, verbose = false, help = false;
        double timeout = 30;
        for (int i = 0; i < args.Length; i++)
        {
            string Value() => i + 1 < args.Length ? args[++i] : throw new UsageException($"argument {args[i]}: expected one argument");
            switch (args[i])
            {
                case "--agent-cmd": agentCmd = Value(); break;
                case "--new-session": newSession = true; break;
                case "--verbose": verbose = true; break;
                case "-h" or "--help": help = true; break;
                case "--timeout":
                    var raw = Value();
                    if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out timeout))
                        throw new UsageException($"argument --timeout: invalid float value: '{raw}'");
                    break;
                default: throw new UsageException($"unrecognized arguments: {args[i]}");
            }
        }
        if (!(timeout > 0)) throw new UsageException("--timeout must be a number greater than 0");
        var argv = CommandLine.Split(agentCmd);
        if (argv.Length == 0) throw new UsageException("--agent-cmd must not be empty");
        return new Options(agentCmd, argv, newSession, timeout, verbose, help);
    }
}

static class CommandLine
{
    /// <summary>POSIX-shell-style split (quotes and backslashes), like Python's shlex.split.</summary>
    public static string[] Split(string commandLine)
    {
        var parts = new List<string>();
        var current = new StringBuilder();
        bool inToken = false;
        char quote = '\0';
        for (int i = 0; i < commandLine.Length; i++)
        {
            char c = commandLine[i];
            if (quote == '\'')
            {
                if (c == '\'') quote = '\0'; else current.Append(c);
            }
            else if (quote == '"')
            {
                if (c == '"') quote = '\0';
                else if (c == '\\' && i + 1 < commandLine.Length && commandLine[i + 1] is '"' or '\\' or '$' or '`') current.Append(commandLine[++i]);
                else current.Append(c);
            }
            else if (char.IsWhiteSpace(c))
            {
                if (inToken) { parts.Add(current.ToString()); current.Clear(); inToken = false; }
            }
            else
            {
                inToken = true;
                if (c is '\'' or '"') quote = c;
                else if (c == '\\' && i + 1 < commandLine.Length) current.Append(commandLine[++i]);
                else current.Append(c);
            }
        }
        if (quote != '\0') throw new UsageException("--agent-cmd: No closing quotation");
        if (inToken) parts.Add(current.ToString());
        return [.. parts];
    }
}

static class Json
{
    // Compact, non-ASCII left as-is: the same text Python's json.dumps(separators=(",", ":"), ensure_ascii=False) gives.
    static readonly JsonSerializerOptions Options = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public static string Compact(JsonNode? node) => node is null ? "null" : node.ToJsonString(Options);

    /// <summary>Display form: strings as-is, missing values as empty, everything else as JSON.</summary>
    public static string Text(JsonNode? node) =>
        node is null ? "" : node is JsonValue v && v.TryGetValue(out string? s) ? s : Compact(node);

    /// <summary>Python-style truthiness, so optional fields are shown or hidden the same way in both versions.</summary>
    public static bool Truthy(JsonNode? node) => node switch
    {
        null => false,
        JsonObject o => o.Count > 0,
        JsonArray a => a.Count > 0,
        JsonValue v when v.TryGetValue(out string? s) => s.Length > 0,
        JsonValue v when v.TryGetValue(out bool b) => b,
        JsonValue v when v.TryGetValue(out double d) => d != 0,
        _ => true,
    };
}

/// <summary>A minimal JSON-RPC 2.0 client over a child process's stdin/stdout.</summary>
sealed class AcpConnection
{
    const double ShutdownGraceSeconds = 3;

    readonly Process _process;
    readonly bool _verbose;
    readonly Channel<string?> _inbox = Channel.CreateUnbounded<string?>();
    int _nextId;

    public List<(string Method, string Kind)> Notifications { get; } = [];

    AcpConnection(Process process, bool verbose) => (_process, _verbose) = (process, verbose);

    public static AcpConnection Start(string[] argv, bool verbose)
    {
        var psi = new ProcessStartInfo(argv[0])
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            // ACP messages MUST be UTF-8. Never write a byte-order mark to the agent's stdin.
            StandardInputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
        foreach (var arg in argv.Skip(1)) psi.ArgumentList.Add(arg);

        Process process;
        try
        {
            process = Process.Start(psi) ?? throw new ProbeException($"could not start agent {Json.Compact(argv[0])}");
        }
        catch (Win32Exception e)
        {
            throw new ProbeException($"could not start agent {Json.Compact(argv[0])}: {e.Message.Split(". ").Last().TrimEnd('.')}");
        }

        var conn = new AcpConnection(process, verbose);
        _ = Task.Run(conn.ReadStdoutAsync);
        // Always drain stderr so the agent can't block on a full pipe; show it only with --verbose.
        process.ErrorDataReceived += (_, e) => { if (e.Data is not null) conn.Log("[agent stderr] " + e.Data.TrimEnd()); };
        process.BeginErrorReadLine();
        return conn;
    }

    void Log(string line)
    {
        if (_verbose) Console.Error.WriteLine(line);
    }

    async Task ReadStdoutAsync()
    {
        try
        {
            while (await _process.StandardOutput.ReadLineAsync() is { } raw) // one JSON-RPC message per line
            {
                var line = raw.Trim();
                if (line.Length > 0) _inbox.Writer.TryWrite(line);
            }
        }
        catch (Exception) { /* pipe closed */ }
        _inbox.Writer.TryWrite(null); // EOF: the agent closed stdout or exited
    }

    void Send(JsonObject message)
    {
        var line = Json.Compact(message);
        Log("--> " + line);
        try
        {
            _process.StandardInput.Write(line + "\n"); // "\n" even on Windows: messages are newline-delimited
            _process.StandardInput.Flush();
        }
        catch (IOException e)
        {
            // The agent is gone. Keep reading: its last output (or EOF) explains why.
            Log($"[probe] could not write to agent: {e.Message}");
        }
    }

    /// <summary>Send a request and wait for its response, handling anything that arrives first.</summary>
    public async Task<JsonObject> RequestAsync(string method, JsonObject parameters, double timeoutSeconds)
    {
        int requestId = _nextId++;
        Send(new JsonObject { ["jsonrpc"] = "2.0", ["id"] = requestId, ["method"] = method, ["params"] = parameters });

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));
        while (true)
        {
            string? line;
            try
            {
                line = await _inbox.Reader.ReadAsync(cts.Token);
            }
            catch (OperationCanceledException)
            {
                throw new ProbeException($"timed out after {timeoutSeconds.ToString(CultureInfo.InvariantCulture)}s waiting for the {method} response");
            }
            if (line is null) throw new ProbeException($"agent exited before answering {method}");
            Log("<-- " + line);

            JsonNode? node;
            try
            {
                node = JsonNode.Parse(line);
            }
            catch (JsonException)
            {
                throw new ProbeException($"agent wrote a line that is not JSON: {line[..Math.Min(200, line.Length)]}");
            }
            if (node is not JsonObject message)
                throw new ProbeException($"agent wrote a JSON value that is not a message: {line[..Math.Min(200, line.Length)]}");

            if (message.ContainsKey("method") && message.ContainsKey("id"))
            {
                AnswerAgentRequest(message); // the agent is calling us
            }
            else if (message.ContainsKey("method"))
            {
                RecordNotification(message); // one-way message, e.g. session/update
            }
            else if (message["id"] is JsonValue id && id.TryGetValue(out int got) && got == requestId)
            {
                if (message.ContainsKey("error"))
                {
                    var err = message["error"] as JsonObject ?? [];
                    var detail = err.ContainsKey("data") ? $" data={Json.Compact(err["data"])}" : "";
                    throw new ProbeException($"{method} failed: code={Json.Text(err["code"])} message={Json.Compact(err["message"])}{detail}");
                }
                return message["result"] as JsonObject ?? [];
            }
            else
            {
                Log($"[probe] ignoring response for unknown id {Json.Compact(message["id"])}");
            }
        }
    }

    void RecordNotification(JsonObject message)
    {
        var kind = (message["params"] as JsonObject)?["update"] is JsonObject update ? update["sessionUpdate"] : null;
        Notifications.Add((Json.Text(message["method"]), Json.Text(kind)));
    }

    void AnswerAgentRequest(JsonObject message)
    {
        // We advertise no fs/terminal capabilities and never prompt, so requests are unexpected.
        // Answer anyway: a JSON-RPC peer must reply to every request, or the agent may wait forever.
        var method = Json.Text(message["method"]);
        var reply = new JsonObject { ["jsonrpc"] = "2.0", ["id"] = message["id"]?.DeepClone() };
        if (method == "session/request_permission")
            reply["result"] = new JsonObject { ["outcome"] = new JsonObject { ["outcome"] = "cancelled" } };
        else
            reply["error"] = new JsonObject { ["code"] = -32601, ["message"] = $"Method not found: {method}" };
        Send(reply);
    }

    /// <summary>Close stdin (the stdio way to say goodbye), then stop the agent if it lingers.</summary>
    public async Task CloseAsync()
    {
        try { _process.StandardInput.Close(); } catch (IOException) { }
        if (await WaitForExitAsync(ShutdownGraceSeconds))
        {
            Log($"[probe] agent exited with code {_process.ExitCode}");
            return;
        }
        Log($"[probe] agent still running after {ShutdownGraceSeconds.ToString(CultureInfo.InvariantCulture)}s; stopping it");
        try { _process.Kill(entireProcessTree: true); } catch (InvalidOperationException) { }
        await WaitForExitAsync(2);
    }

    async Task<bool> WaitForExitAsync(double seconds)
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(seconds));
        try
        {
            await _process.WaitForExitAsync(cts.Token);
            return true;
        }
        catch (OperationCanceledException) { return false; }
    }
}

static class Report
{
    public static void Initialize(JsonObject result, int askedFor)
    {
        var info = result["agentInfo"] as JsonObject ?? [];
        var title = Json.Truthy(info["title"]) ? $" \"{Json.Text(info["title"])}\"" : "";
        var version = Json.Truthy(info["version"]) ? $" {Json.Text(info["version"])}" : "";
        var name = Json.Text(info["name"]);
        Console.WriteLine($"Protocol version : {Json.Compact(result["protocolVersion"])} (client asked for {askedFor})");
        Console.WriteLine($"Agent            : {(name.Length > 0 ? name : "(no agentInfo)")}{title}{version}");

        Console.WriteLine("Agent capabilities:");
        if (result["agentCapabilities"] is JsonObject { Count: > 0 } caps)
        {
            foreach (var (key, value) in Flatten(caps, "")) Console.WriteLine($"  {key} = {value}");
        }
        else
        {
            Console.WriteLine("  (none advertised)");
        }

        var methods = result["authMethods"] as JsonArray ?? [];
        Console.WriteLine($"Auth methods     : {methods.Count}");
        foreach (var m in methods.OfType<JsonObject>())
        {
            var kind = Json.Text(m["type"]) is { Length: > 0 } t ? t : "agent"; // no type means "agent" (the agent runs the login)
            var desc = Json.Truthy(m["description"]) ? $" - {Json.Text(m["description"])}" : "";
            Console.WriteLine($"  [{kind}] {Json.Text(m["id"])}: {Json.Text(m["name"])}{desc}");
        }

        string[] known = ["protocolVersion", "agentInfo", "agentCapabilities", "authMethods"];
        var extra = result.Select(p => p.Key).Where(k => !known.Contains(k)).ToList();
        if (extra.Count > 0) Console.WriteLine($"Other fields     : {string.Join(", ", extra)}");
    }

    public static void Session(JsonObject result)
    {
        Console.WriteLine($"Session ID       : {Json.Text(result["sessionId"])}");
        var shown = new HashSet<string> { "sessionId" };

        if (result["modes"] is JsonObject modes) // stable v1: Session Modes
        {
            var ids = (modes["availableModes"] as JsonArray ?? []).OfType<JsonObject>().Select(m => Json.Text(m["id"]));
            Console.WriteLine($"Modes            : current={Json.Text(modes["currentModeId"])}; available={string.Join(", ", ids)}");
            shown.Add("modes");
        }

        if (result["models"] is JsonObject models) // sent by Kiro; not part of the stable v1 schema
        {
            var count = (models["availableModels"] as JsonArray ?? []).Count;
            Console.WriteLine($"Models           : current={Json.Text(models["currentModelId"])}; available={count}");
            shown.Add("models");
        }

        if (result["configOptions"] is JsonArray configOptions) // stable v1: Session Config Options
        {
            Console.WriteLine($"Config options   : {configOptions.Count}");
            foreach (var opt in configOptions.OfType<JsonObject>())
                Console.WriteLine($"  {Json.Text(opt["id"])} = {Json.Compact(opt["currentValue"])}");
            shown.Add("configOptions");
        }

        var extra = result.Select(p => p.Key).Where(k => !shown.Contains(k)).ToList();
        if (extra.Count > 0) Console.WriteLine($"Other fields     : {string.Join(", ", extra)}");
    }

    public static void Notifications(List<(string Method, string Kind)> notes)
    {
        var counts = new List<(string Label, int Count)>(); // keeps first-seen order, like a Python dict
        foreach (var (method, kind) in notes)
        {
            var label = kind.Length > 0 ? $"{method} ({kind})" : method;
            int i = counts.FindIndex(c => c.Label == label);
            if (i >= 0) counts[i] = (label, counts[i].Count + 1); else counts.Add((label, 1));
        }
        Console.WriteLine($"Notifications    : {notes.Count}");
        foreach (var (label, count) in counts) Console.WriteLine($"  {label} x{count}");
    }

    /// <summary>{"a": {"b": true}} -> ("a.b", "true"). Empty objects stay as {} (in ACP, {} means "supported").</summary>
    static IEnumerable<(string Key, string Value)> Flatten(JsonNode? node, string prefix)
    {
        if (node is JsonObject { Count: > 0 } obj)
        {
            foreach (var (key, child) in obj)
                foreach (var row in Flatten(child, prefix.Length > 0 ? $"{prefix}.{key}" : key))
                    yield return row;
        }
        else
        {
            yield return (prefix, Json.Compact(node));
        }
    }
}
