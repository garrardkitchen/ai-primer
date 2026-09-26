#!/usr/bin/env -S dotnet --
// guard.cs: a "PreToolUse" hook that blocks destructive shell commands.
// .NET 10 file-based app. Works with GitHub Copilot, VS Code and Kiro hooks.
//
// How it works:
//   1. The agent runtime pipes a JSON description of the tool call to stdin.
//   2. We collect every string in that JSON (the payload shapes differ per tool)
//      and check them against a list of dangerous patterns.
//   3. On a match: print a deny decision to stdout, a reason to stderr, and exit 2.
//      Exit code 2 means "block" in Copilot and Kiro; VS Code reads the JSON decision.
//
// Try it:
//   echo '{"toolName":"bash","toolArgs":"{\"command\":\"rm -rf /\"}"}' | dotnet run --file guard.cs; echo $?

using System.Text.Json;
using System.Text.RegularExpressions;

(string Pattern, string Reason)[] rules =
[
    (@"\brm\s+-[a-z]*(rf|fr)[a-z]*\b", "recursive force delete (rm -rf)"),
    (@"\bRemove-Item\b.*-Recurse\b.*-Force\b", "recursive force delete (Remove-Item -Recurse -Force)"),
    (@"\bgit\s+push\b.*(--force\b|\s-f\b)", "force push"),
    (@"\bgit\s+reset\s+--hard\b", "git reset --hard discards work"),
    (@"\bgit\s+clean\s+-[a-z]*f", "git clean deletes untracked files"),
    (@"\bdrop\s+(table|database)\b", "dropping a database object"),
    (@"\bmkfs(\.|\s)", "formatting a disk"),
    (@"\bchmod\s+-R\s+777\b", "making everything world-writable"),
    (@"\b(curl|wget)\b[^|]*\|\s*(sudo\s+)?(ba|z)?sh\b", "piping a download straight into a shell"),
];

var input = Console.In.ReadToEnd();
var texts = new List<string>();
Collect(input, texts);

foreach (var (pattern, reason) in rules)
{
    var hit = texts.FirstOrDefault(t => Regex.IsMatch(t, pattern, RegexOptions.IgnoreCase));
    if (hit is null) continue;

    var message = $"Blocked by guard hook: {reason}. If this is really needed, ask the user to run it themselves.";

    // Copilot reads permissionDecision; VS Code reads hookSpecificOutput. Kiro uses the exit code + stderr.
    // Utf8JsonWriter needs no reflection, so it stays AOT-safe (the file-based app default).
    using (var json = new Utf8JsonWriter(Console.OpenStandardOutput()))
    {
        json.WriteStartObject();
        json.WriteString("permissionDecision", "deny");
        json.WriteString("permissionDecisionReason", message);
        json.WriteStartObject("hookSpecificOutput");
        json.WriteString("hookEventName", "PreToolUse");
        json.WriteString("permissionDecision", "deny");
        json.WriteString("permissionDecisionReason", message);
        json.WriteEndObject();
        json.WriteEndObject();
    }
    Console.WriteLine();
    Console.Error.WriteLine(message);
    return 2;
}

return 0; // allow: print nothing

// Recursively gather every string value. Some runtimes send tool arguments as a JSON *string*,
// so strings that look like JSON are parsed too. Invalid JSON is scanned as plain text.
static void Collect(string text, List<string> into)
{
    var trimmed = text.TrimStart();
    if (trimmed.StartsWith('{') || trimmed.StartsWith('['))
    {
        try
        {
            using var doc = JsonDocument.Parse(text);
            Walk(doc.RootElement, into);
            return;
        }
        catch (JsonException) { /* fall through and scan as plain text */ }
    }
    into.Add(text);
}

static void Walk(JsonElement element, List<string> into)
{
    switch (element.ValueKind)
    {
        case JsonValueKind.Object:
            foreach (var p in element.EnumerateObject()) Walk(p.Value, into);
            break;
        case JsonValueKind.Array:
            foreach (var item in element.EnumerateArray()) Walk(item, into);
            break;
        case JsonValueKind.String:
            Collect(element.GetString() ?? "", into);
            break;
    }
}
