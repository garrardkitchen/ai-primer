#!/usr/bin/env -S dotnet --
// release-notes.cs: a .NET 10 file-based app (no .csproj needed).
//
// Groups Conventional Commits from `git log` into release-notes sections.
//
//   dotnet run --file release-notes.cs -- --from v1.0.0 --to HEAD
//   dotnet run --file release-notes.cs -- --format json
//   ./release-notes.cs --help            (macOS/Linux after `chmod +x release-notes.cs`)
//
// Exit codes: 0 = success, 1 = git error, 2 = invalid arguments.

using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

const string Usage = """
    Usage: release-notes [--from <ref>] [--to <ref>] [--format markdown|json]

      --from <ref>     Start of range, exclusive (default: latest tag reachable from --to)
      --to <ref>       End of range, inclusive (default: HEAD)
      --format <fmt>   markdown (default) or json
      --help           Show this help
    """;

// ---- 1. Parse arguments -------------------------------------------------------
string? from = null;
string to = "HEAD";
string format = "markdown";

for (var i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--help" or "-h":
            Console.WriteLine(Usage);
            return 0;
        case "--from" when i + 1 < args.Length:
            from = args[++i];
            break;
        case "--to" when i + 1 < args.Length:
            to = args[++i];
            break;
        case "--format" when i + 1 < args.Length && args[i + 1] is "markdown" or "json":
            format = args[++i];
            break;
        default:
            Console.Error.WriteLine($"error: unknown or incomplete argument '{args[i]}'");
            Console.Error.WriteLine(Usage);
            return 2;
    }
}

// ---- 2. Read git history --------------------------------------------------------
if (Git.Run("rev-parse", "--is-inside-work-tree").ExitCode != 0)
{
    Console.Error.WriteLine("error: not inside a git repository");
    return 1;
}

// Default --from to the latest tag reachable from --to (if there is one).
if (from is null)
{
    var tag = Git.Run("describe", "--tags", "--abbrev=0", to);
    if (tag.ExitCode == 0) from = tag.Output.Trim();
}

var range = from is null ? to : $"{from}..{to}";
// %x1f = unit separator between fields, %x1e = record separator between commits.
var log = Git.Run("log", "--no-merges", "--pretty=format:%h%x1f%s%x1f%b%x1e", range);
if (log.ExitCode != 0)
{
    Console.Error.WriteLine($"error: git log failed for range '{range}': {log.Error.Trim()}");
    return 1;
}

// ---- 3. Classify each commit ----------------------------------------------------
var header = new Regex(@"^(?<type>[a-zA-Z]+)(\((?<scope>[^)]+)\))?(?<bang>!)?:\s*(?<subject>.+)$");
var sections = Section.All.ToDictionary(s => s.Key, _ => new List<Commit>());
var commitCount = 0;

foreach (var record in log.Output.Split('\x1e', StringSplitOptions.RemoveEmptyEntries))
{
    var fields = record.Trim('\n', '\r').Split('\x1f');
    if (fields.Length < 2) continue;
    commitCount++;

    var (hash, subjectLine, body) = (fields[0], fields[1], fields.Length > 2 ? fields[2] : "");
    var match = header.Match(subjectLine);

    if (!match.Success)
    {
        sections["other"].Add(new Commit(hash, null, subjectLine));
        continue;
    }

    var type = match.Groups["type"].Value.ToLowerInvariant();
    var scope = match.Groups["scope"].Success ? match.Groups["scope"].Value : null;
    var isBreaking = match.Groups["bang"].Success || body.Contains("BREAKING CHANGE");
    var key = isBreaking ? "breaking" : sections.ContainsKey(type) ? type : "other";

    sections[key].Add(new Commit(hash, scope, match.Groups["subject"].Value.Trim()));
}

// ---- 4. Write the output ----------------------------------------------------------
var nonEmpty = Section.All
    .Where(s => sections[s.Key].Count > 0)
    .Select(s => new SectionResult(s.Key, s.Title, sections[s.Key]))
    .ToList();

if (format == "json")
{
    // File-based apps default to PublishAot=true, which disables reflection-based JSON.
    // A source-generated context (AppJson, below) keeps serialization AOT-safe.
    var result = new ReleaseNotes(range, commitCount, nonEmpty);
    Console.WriteLine(JsonSerializer.Serialize(result, AppJson.Default.ReleaseNotes));
    return 0;
}

var md = new StringBuilder();
md.AppendLine($"# Release notes: {range}");
md.AppendLine();
md.AppendLine($"_Generated from {commitCount} commit(s) on {DateTime.UtcNow:yyyy-MM-dd}._");

if (commitCount == 0)
{
    md.AppendLine();
    md.AppendLine("No commits found in this range.");
}

foreach (var section in nonEmpty)
{
    md.AppendLine();
    md.AppendLine($"## {section.Title}");
    md.AppendLine();
    foreach (var c in section.Items)
        md.AppendLine(c.Scope is null ? $"- {c.Subject} ({c.Hash})" : $"- **{c.Scope}:** {c.Subject} ({c.Hash})");
}

Console.Write(md.ToString());
return 0;

// ---- Types (must come after top-level statements) ----------------------------------

record Commit(string Hash, string? Scope, string Subject);
record SectionResult(string Key, string Title, List<Commit> Items);
record ReleaseNotes(string Range, int CommitCount, List<SectionResult> Sections);

record Section(string Key, string Title)
{
    // Output order. Anything unrecognised lands in "other".
    public static readonly Section[] All =
    [
        new("breaking", "⚠️ Breaking changes"),
        new("feat", "✨ Features"),
        new("fix", "🐛 Bug fixes"),
        new("perf", "⚡ Performance"),
        new("docs", "📚 Documentation"),
        new("other", "🧹 Other changes"),
    ];
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, WriteIndented = true)]
[JsonSerializable(typeof(ReleaseNotes))]
partial class AppJson : JsonSerializerContext;

static class Git
{
    public static (int ExitCode, string Output, string Error) Run(params string[] arguments)
    {
        var psi = new ProcessStartInfo("git")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
        };
        foreach (var a in arguments) psi.ArgumentList.Add(a); // ArgumentList avoids quoting bugs

        using var process = Process.Start(psi)!;
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        process.WaitForExit();
        return (process.ExitCode, stdout.Result, stderr.Result);
    }
}
