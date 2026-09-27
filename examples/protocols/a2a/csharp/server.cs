// Upgrade Advisor: a deterministic A2A agent (no LLM, no API keys).
// Run:  dotnet run --file server.cs              (listens on http://localhost:5100)
//       dotnet run --file server.cs -- --port 5200   or   A2A_PORT=5200 dotnet run --file server.cs
#:sdk Microsoft.NET.Sdk.Web
#:package A2A.AspNetCore@1.0.0-preview2

using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using A2A;
using A2A.AspNetCore;

var port = GetPort(args);
var baseUrl = $"http://localhost:{port}";

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls(baseUrl);
builder.Logging.SetMinimumLevel(LogLevel.Warning);
// File-based apps default to PublishAot=true, which turns off reflection-based JSON.
// Let ASP.NET Core use the SDK's source-generated serializers for A2A types (e.g. the Agent Card).
builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.TypeInfoResolverChain.Insert(0, A2AJsonUtilities.DefaultOptions.TypeInfoResolver!);
    o.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull; // omit unset card fields
});

// The Agent Card is the agent's public "business card": who it is, where to call it, what it can do.
var card = new AgentCard
{
    Name = "Upgrade Advisor",
    Description = "Classifies a dependency upgrade as High (major), Medium (minor) or Low (patch) risk. Deterministic: no LLM, no API keys.",
    Version = "1.0.0",
    SupportedInterfaces =
    [
        new AgentInterface { Url = $"{baseUrl}/a2a", ProtocolBinding = ProtocolBindingNames.JsonRpc, ProtocolVersion = "1.0" }
    ],
    DefaultInputModes = ["text/plain"],
    DefaultOutputModes = ["text/plain"],
    Capabilities = new AgentCapabilities { Streaming = true, PushNotifications = false },
    Skills =
    [
        new AgentSkill
        {
            Id = "classify-upgrade",
            Name = "Classify upgrade",
            Description = "Send '<package> <current> -> <target>' and get the upgrade risk: major = High, minor = Medium, patch = Low.",
            Tags = ["dependencies", "semver", "upgrades"],
            Examples = ["Newtonsoft.Json 12.0.3 -> 13.0.4", "requests 2.31.0 -> 2.32.3"],
        }
    ],
};

// AddA2AAgent registers our handler plus an in-memory task store; MapA2A exposes JSON-RPC at /a2a.
builder.Services.AddA2AAgent<UpgradeAdvisorAgent>(card);
var app = builder.Build();
app.MapA2A("/a2a");
app.MapWellKnownAgentCard(card); // GET /.well-known/agent-card.json

Console.WriteLine($"Upgrade Advisor (C#) listening on {baseUrl}");
Console.WriteLine($"  Agent Card: {baseUrl}/.well-known/agent-card.json");
Console.WriteLine($"  JSON-RPC:   {baseUrl}/a2a");
app.Run();

static int GetPort(string[] args)
{
    var i = Array.IndexOf(args, "--port");
    var value = i >= 0 && i + 1 < args.Length ? args[i + 1] : Environment.GetEnvironmentVariable("A2A_PORT");
    return int.TryParse(value, out var p) && p is > 0 and < 65536 ? p : 5100;
}

/// <summary>The agent itself: read the user's text, classify it, reply with a single message.</summary>
sealed class UpgradeAdvisorAgent : IAgentHandler
{
    public async Task ExecuteAsync(RequestContext context, AgentEventQueue eventQueue, CancellationToken cancellationToken)
    {
        var reply = UpgradeClassifier.Classify(context.UserText);
        // A stateless reply: a Message, not a Task (the job finishes instantly, so there is nothing to track).
        await new MessageResponder(eventQueue, context.ContextId).ReplyAsync(reply, cancellationToken);
    }
}

/// <summary>Pure function: "Newtonsoft.Json 12.0.3 -> 13.0.4" in, risk sentence out. Mirrors python/server.py.</summary>
static partial class UpgradeClassifier
{
    const string Usage = "❓ Sorry, I couldn't read that. Send one upgrade like: Newtonsoft.Json 12.0.3 -> 13.0.4";

    // Optional package name, then "<from> -> <to>" (or →). Versions: 1-4 numeric parts plus optional -prerelease/+build.
    [GeneratedRegex(@"^\s*(?:\S+\s+)?v?(?<from>[0-9]{1,9}(?:\.[0-9]{1,9}){0,3}(?:[-+][0-9A-Za-z.+-]*)?)\s*(?:->|→)\s*v?(?<to>[0-9]{1,9}(?:\.[0-9]{1,9}){0,3}(?:[-+][0-9A-Za-z.+-]*)?)\s*$")]
    private static partial Regex UpgradePattern();

    public static string Classify(string? text)
    {
        var m = UpgradePattern().Match(text ?? "");
        if (!m.Success) return Usage;

        string from = m.Groups["from"].Value, to = m.Groups["to"].Value;
        int[] a = Core(from), b = Core(to);

        var cmp = Compare(a, b);
        if (cmp > 0) return $"⚠️ Downgrade ({from} → {to}). Did you swap the versions?";
        if (cmp == 0)
            return from == to
                ? $"✅ Already current ({to}). Nothing to do."
                : $"🟡 Low: pre-release/build change ({from} → {to}). Check the release notes.";
        if (a[0] != b[0]) return $"🔴 High: major upgrade ({a[0]} → {b[0]}). Read the migration guide before upgrading.";
        if (a[1] != b[1]) return $"🟠 Medium: minor upgrade ({a[0]}.{a[1]} → {b[0]}.{b[1]}). New features; should be backward compatible.";
        return $"🟡 Low: patch upgrade ({from} → {to}). Bug fixes only; usually safe.";
    }

    // "12.0.3-beta" -> [12, 0, 3, 0] (missing parts are 0, pre-release/build suffix ignored).
    static int[] Core(string version)
    {
        var parts = version.Split('-', '+')[0].Split('.').Select(int.Parse).ToList();
        while (parts.Count < 4) parts.Add(0);
        return [.. parts];
    }

    static int Compare(int[] a, int[] b)
    {
        for (var i = 0; i < 4; i++)
            if (a[i] != b[i]) return a[i].CompareTo(b[i]);
        return 0;
    }
}
