#!/usr/bin/env -S dotnet --
// implement-story.cs: pick up a GitLab user story, let an AI agent implement it, open a draft MR.
// .NET 10 file-based app. Designed to run on a schedule (cron, launchd, Task Scheduler, GitLab CI).
//
//   dotnet run --file implement-story.cs -- --prompt prompts/implement-story.md --label ai-ready --agent kiro
//   dotnet run --file implement-story.cs -- --prompt prompts/implement-story.md --issue 42 --dry-run
//
// Flow: fetch issue (glab) → new branch → run agent headless → verify (dotnet test) → commit → push → draft MR.
// The agent never commits or pushes; this script does, but only after verification passes.
//
// Exit codes: 0 = done (MR opened, questions posted, or nothing to do), 1 = a step failed, 2 = invalid arguments.

using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

const string Usage = """
    Usage: implement-story --prompt <file> (--issue <iid> | --label <label>) [options]

      --prompt <file>       Prompt template with {{iid}} {{title}} {{description}} {{url}} placeholders
      --issue <iid>         GitLab issue number to implement
      --label <label>       Or: take the oldest open issue with this label (e.g. ai-ready)
      --agent kiro|copilot  Which CLI agent to run headless (default: kiro)
      --base <branch>       Target branch for the merge request (default: main)
      --verify <command>    Command that must pass before committing (default: "dotnet test")
      --issue-json <file>   Read the issue from a JSON file instead of calling glab (for testing)
      --dry-run             Print the commands that would change anything instead of running them
      --help                Show this help
    """;

// ---- 1. Parse arguments -------------------------------------------------------
string? promptFile = null, issueId = null, label = null, issueJson = null;
string agent = "kiro", baseBranch = "main", verify = "dotnet test";
var dryRun = false;

for (var i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--help" or "-h": Console.WriteLine(Usage); return 0;
        case "--prompt" when i + 1 < args.Length: promptFile = args[++i]; break;
        case "--issue" when i + 1 < args.Length: issueId = args[++i]; break;
        case "--label" when i + 1 < args.Length: label = args[++i]; break;
        case "--agent" when i + 1 < args.Length && args[i + 1] is "kiro" or "copilot": agent = args[++i]; break;
        case "--base" when i + 1 < args.Length: baseBranch = args[++i]; break;
        case "--verify" when i + 1 < args.Length: verify = args[++i]; break;
        case "--issue-json" when i + 1 < args.Length: issueJson = args[++i]; break;
        case "--dry-run": dryRun = true; break;
        default: return Fail($"unknown or incomplete argument '{args[i]}'", 2);
    }
}

if (promptFile is null || !File.Exists(promptFile)) return Fail("--prompt must point to an existing file", 2);
if (issueJson is null && (issueId is null) == (label is null)) return Fail("give exactly one of --issue or --label", 2);
if (issueId is not null && !Regex.IsMatch(issueId, @"^\d+$")) return Fail("--issue must be a number", 2);

// ---- 2. Fetch the issue (read-only, so it runs even in --dry-run) ---------------------
string issueText;
if (issueJson is not null)
{
    issueText = File.ReadAllText(issueJson);
}
else
{
    var fetch = issueId is not null
        ? Cmd.Run(["glab", "issue", "view", issueId, "--output", "json"])
        : Cmd.Run(["glab", "issue", "list", "--label", label!, "--output", "json"]);
    if (fetch.ExitCode != 0) return Fail($"glab failed: {fetch.Error.Trim()}", 1);
    issueText = fetch.Output;
}

// `glab issue list` returns an array; pick the oldest (lowest iid). `view` returns one object.
using var doc = JsonDocument.Parse(issueText);
var issue = doc.RootElement.ValueKind == JsonValueKind.Array
    ? doc.RootElement.EnumerateArray().OrderBy(e => e.GetProperty("iid").GetInt32()).Select(e => (JsonElement?)e).FirstOrDefault()
    : doc.RootElement;
if (issue is null) { Console.WriteLine("No matching issues. Nothing to do."); return 0; }

var iid = issue.Value.GetProperty("iid").GetInt32().ToString();
var title = issue.Value.GetProperty("title").GetString() ?? "";
var description = issue.Value.TryGetProperty("description", out var d) ? d.GetString() ?? "" : "";
var url = issue.Value.TryGetProperty("web_url", out var u) ? u.GetString() ?? "" : "";
Console.WriteLine($"📋 Issue #{iid}: {title}");

// ---- 3. Build the prompt and branch name ------------------------------------------------
var prompt = File.ReadAllText(promptFile)
    .Replace("{{iid}}", iid).Replace("{{title}}", title)
    .Replace("{{description}}", description).Replace("{{url}}", url);
var slug = Regex.Replace(title.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
var branch = $"ai/{iid}-{(slug.Length > 40 ? slug[..40].TrimEnd('-') : slug)}";

// ---- 4. Run the pipeline ------------------------------------------------------------------
// Claim the story first so the next scheduled run doesn't pick it up again.
if (label is not null && !Step(["glab", "issue", "update", iid, "--unlabel", label, "--label", "ai-in-progress"], "claim issue")) return 1;
// Always branch from the latest remote base, never from a stale local copy.
if (!Step(["git", "fetch", "origin", baseBranch], "fetch base branch")) return 1;
if (!Step(["git", "switch", "-c", branch, $"origin/{baseBranch}"], "create branch")) return 1;

string[] agentCommand = agent == "kiro"
    ? ["kiro-cli", "chat", "--no-interactive", "--trust-tools=fs_read,fs_write,execute_bash,grep,glob", prompt]
    : ["copilot", "-p", prompt, "--allow-all-tools", "--deny-tool=shell(git push)", "--no-ask-user", "-s"];
var agentRun = dryRun ? Preview(agentCommand) : Cmd.Run(agentCommand, echo: true);
if (agentRun.ExitCode != 0) return Fail($"{agent} exited with {agentRun.ExitCode}", 1);

// The agent was told to write questions instead of guessing. Post them, hand the issue back to a human, and stop.
if (File.Exists("AI_QUESTIONS.md"))
{
    Step(["glab", "issue", "note", iid, "-m", "**The AI agent has questions before it can start** (posted by automation):\n\n" + File.ReadAllText("AI_QUESTIONS.md")], "post questions");
    Step(["glab", "issue", "update", iid, "--unlabel", "ai-in-progress", "--label", "ai-needs-info"], "relabel issue");
    if (!dryRun) File.Delete("AI_QUESTIONS.md"); // so the next run doesn't re-post stale questions
    return 0;
}

if (!dryRun && Cmd.Run(["git", "status", "--porcelain"]).Output.Trim().Length == 0)
{
    Console.WriteLine("The agent made no changes. Nothing to commit.");
    return 0;
}

string[] shell = OperatingSystem.IsWindows() ? ["cmd", "/c", verify] : ["sh", "-c", verify];
if (!Step(shell, "verify")) return Fail("verification failed; leaving the branch for a human to inspect", 1);

var summary = dryRun ? "(agent summary)" : agentRun.Output.Trim();
if (!Step(["git", "add", "--all"], "stage")) return 1;
if (!Step(["git", "commit", "-m", $"feat: {title} (#{iid})"], "commit")) return 1;
if (!Step(["git", "push", "-u", "origin", branch], "push")) return 1;
if (!Step(["glab", "mr", "create", "--source-branch", branch, "--target-branch", baseBranch,
           "--title", $"Draft: {title} (#{iid})", "--description", $"{summary}\n\nCloses #{iid}",
           "--label", "ai-generated", "--draft", "--remove-source-branch", "--yes"], "open merge request")) return 1;

Console.WriteLine(dryRun
    ? $"[dry run] complete: nothing was changed for #{iid}"
    : $"✅ Draft merge request opened for #{iid} from {branch}");
return 0;

// ---- Helpers -------------------------------------------------------------------------------

// Runs a command that changes something, or just prints it in --dry-run mode.
bool Step(string[] command, string what)
{
    var result = dryRun ? Preview(command) : Cmd.Run(command, echo: true);
    if (result.ExitCode == 0) return true;
    Console.Error.WriteLine($"❌ {what} failed: {result.Error.Trim()}");
    return false;
}

static (int ExitCode, string Output, string Error) Preview(string[] command)
{
    Console.WriteLine($"[dry run] {string.Join(' ', command.Select(a => a.Contains(' ') || a.Contains('\n') ? $"\"{Shorten(a)}\"" : a))}");
    return (0, "", "");
}

static string Shorten(string s) => (s.Length > 60 ? s[..57] + "..." : s).ReplaceLineEndings(" ");

static int Fail(string message, int code)
{
    Console.Error.WriteLine($"error: {message}");
    if (code == 2) Console.Error.WriteLine(Usage);
    return code;
}

static class Cmd
{
    public static (int ExitCode, string Output, string Error) Run(string[] command, bool echo = false)
    {
        if (echo) Console.WriteLine($"▶ {command[0]} {(command.Length > 1 ? command[1] : "")} ...");
        var psi = new ProcessStartInfo(command[0])
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = true, // agents must never wait for keyboard input
            StandardOutputEncoding = Encoding.UTF8,
        };
        foreach (var a in command.Skip(1)) psi.ArgumentList.Add(a); // no shell, no quoting bugs

        try
        {
            using var p = Process.Start(psi)!;
            p.StandardInput.Close();
            var stdout = p.StandardOutput.ReadToEndAsync();
            var stderr = p.StandardError.ReadToEndAsync();
            p.WaitForExit();
            return (p.ExitCode, stdout.Result, stderr.Result);
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return (127, "", $"'{command[0]}' is not installed or not on PATH");
        }
    }
}
