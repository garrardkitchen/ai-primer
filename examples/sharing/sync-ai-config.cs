#!/usr/bin/env -S dotnet --
// sync-ai-config.cs: copy a shared "ai-config" repo into one or more target repos.
// .NET 10 file-based app.
//
// Source layout (your shared ai-config repo)       Copied into each target repo as
//   AGENTS.md                                      AGENTS.md
//   .github/**   (instructions, agents, hooks)     .github/**
//   .kiro/**     (steering, agents, hooks)         .kiro/**
//   skills/<name>/**                               .github/skills/<name>/** (copilot)
//                                                  .kiro/skills/<name>/**   (kiro)
//                                                  .claude/skills/<name>/** (claude)
//
// Safe by design: a lock file (.ai-config.lock.json) in each target records what was synced.
// Files you changed locally, or files the sync didn't create, are never overwritten; they are
// reported as conflicts instead.
//
//   dotnet run --file sync-ai-config.cs -- --source ../ai-config --target ../repo-a --target ../repo-b --dry-run
//
// Exit codes: 0 = success, 1 = completed with conflicts, 2 = invalid arguments.

using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

const string Usage = """
    Usage: sync-ai-config --source <dir> --target <dir> [--target <dir> ...] [--tools copilot,kiro,claude] [--dry-run]

      --source <dir>    Your shared ai-config repo (checked out locally)
      --target <dir>    A repo to update (repeatable)
      --tools <list>    Where to copy skills/: any of copilot,kiro,claude (default: copilot,kiro)
      --dry-run         Show what would change without writing anything
      --help            Show this help
    """;

const string LockFile = ".ai-config.lock.json";

// ---- 1. Parse arguments -------------------------------------------------------
string? source = null;
var targets = new List<string>();
var tools = new List<string> { "copilot", "kiro" };
var dryRun = false;

for (var i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--help" or "-h": Console.WriteLine(Usage); return 0;
        case "--source" when i + 1 < args.Length: source = args[++i]; break;
        case "--target" when i + 1 < args.Length: targets.Add(args[++i]); break;
        case "--tools" when i + 1 < args.Length: tools = [.. args[++i].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)]; break;
        case "--dry-run": dryRun = true; break;
        default:
            Console.Error.WriteLine($"error: unknown or incomplete argument '{args[i]}'\n{Usage}");
            return 2;
    }
}

var skillFolders = new Dictionary<string, string> { ["copilot"] = ".github/skills", ["kiro"] = ".kiro/skills", ["claude"] = ".claude/skills" };
if (source is null || targets.Count == 0 || !Directory.Exists(source) || targets.Any(t => !Directory.Exists(t)) || tools.Any(t => !skillFolders.ContainsKey(t)))
{
    Console.Error.WriteLine($"error: --source and every --target must be existing folders; --tools must be copilot, kiro and/or claude\n{Usage}");
    return 2;
}

// ---- 2. Work out which source file goes where ------------------------------------------
var plan = new SortedDictionary<string, string>(StringComparer.Ordinal); // target-relative path -> source file
foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
{
    var rel = Path.GetRelativePath(source, file).Replace('\\', '/');
    if (rel == "AGENTS.md" || rel.StartsWith(".github/") || rel.StartsWith(".kiro/"))
        plan[rel] = file;
    else if (rel.StartsWith("skills/"))
        foreach (var tool in tools)
            plan[$"{skillFolders[tool]}/{rel["skills/".Length..]}"] = file;
}

// ---- 3. Sync each target ---------------------------------------------------------------
var totalConflicts = 0;
foreach (var target in targets)
{
    Console.WriteLine($"{(dryRun ? "[dry run] " : "")}Syncing {target}");
    var lockPath = Path.Combine(target, LockFile);
    var previous = File.Exists(lockPath)
        ? JsonSerializer.Deserialize(File.ReadAllText(lockPath), LockJson.Default.SyncLock)!.Files
        : new SortedDictionary<string, string>(StringComparer.Ordinal);
    var next = new SortedDictionary<string, string>(StringComparer.Ordinal);
    var counts = new Dictionary<string, int> { ["added"] = 0, ["updated"] = 0, ["unchanged"] = 0, ["removed"] = 0, ["conflict"] = 0 };

    void Report(string action, string path, string? note = null)
    {
        counts[action]++;
        if (action != "unchanged") Console.WriteLine($"  {action,-9} {path}{(note is null ? "" : $"  ({note})")}");
    }

    foreach (var (rel, sourceFile) in plan)
    {
        var dest = Path.Combine(target, rel);
        var newHash = Hash(sourceFile);

        if (!File.Exists(dest))
        {
            Copy(sourceFile, dest); next[rel] = newHash; Report("added", rel);
            continue;
        }

        var currentHash = Hash(dest);
        var managed = previous.TryGetValue(rel, out var lockedHash);

        if (currentHash == newHash) { next[rel] = newHash; Report("unchanged", rel); }
        else if (managed && currentHash == lockedHash) { Copy(sourceFile, dest); next[rel] = newHash; Report("updated", rel); }
        else
        {
            if (managed) next[rel] = lockedHash!; // keep tracking it so the conflict is reported again next time
            Report("conflict", rel, managed ? "changed locally" : "not created by sync");
        }
    }

    // Files synced last time that are no longer in the source.
    foreach (var (rel, lockedHash) in previous.Where(p => !plan.ContainsKey(p.Key)))
    {
        var dest = Path.Combine(target, rel);
        if (!File.Exists(dest)) continue;
        if (Hash(dest) == lockedHash) { if (!dryRun) File.Delete(dest); Report("removed", rel); }
        else { next[rel] = lockedHash; Report("conflict", rel, "removed from source but changed locally"); }
    }

    if (!dryRun)
        File.WriteAllText(lockPath, JsonSerializer.Serialize(new SyncLock(next), LockJson.Default.SyncLock) + "\n");

    Console.WriteLine($"  summary: {counts["added"]} added, {counts["updated"]} updated, {counts["unchanged"]} unchanged, " +
                      $"{counts["removed"]} removed, {counts["conflict"]} conflict(s)");
    totalConflicts += counts["conflict"];
}

return totalConflicts > 0 ? 1 : 0;

void Copy(string from, string to)
{
    if (dryRun) return;
    Directory.CreateDirectory(Path.GetDirectoryName(to)!);
    File.Copy(from, to, overwrite: true);
}

static string Hash(string path) => Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));

// ---- Types ---------------------------------------------------------------------------

record SyncLock(SortedDictionary<string, string> Files);

// Source-generated JSON keeps this AOT-safe (file-based apps default to PublishAot=true).
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, WriteIndented = true)]
[JsonSerializable(typeof(SyncLock))]
partial class LockJson : JsonSerializerContext;
