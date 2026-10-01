# Chapter 12: Automations (scheduled agents)

> **Level:** 🔴 Advanced · **Time:** ~60 min · **Applies to:** Kiro CLI · Kiro Web · GitHub Copilot CLI · GitHub Actions · GitLab CI
>
> **Prerequisites:** [Chapter 04](04-agent-skills.md), [Chapter 07](07-hooks.md), [Chapter 11](11-where-files-live-and-sharing.md)
>
> **Stage:** 🔴 Master ([stage guide](../stages/master/README.md)) — optional behind Practitioner **core complete** (Ch 02–05).

Until now you have always been in the chair, typing a prompt and watching the agent work. In this chapter the agent works while you sleep, and in the morning you get a draft merge request to review.

## 🎯 What you will learn

- You will be able to explain what an automation is and the three layers it's built from: scheduler, wrapper script and headless agent.
- You will be able to run Kiro CLI and Copilot CLI headless, with the right flags, authentication and least-privilege tool settings.
- You will be able to schedule a job with cron, launchd, systemd, Windows Task Scheduler, GitLab CI or GitHub Actions.
- You will be able to set up three real jobs: a nightly security scan, weekly evergreening, and implementing a GitLab user story end to end.
- You will be able to pick between self-hosted scheduling and hosted options such as Kiro Web Automations and the Copilot cloud agent.
- You will be able to add the guardrails that make unattended agents safe: draft MRs, human review, hooks, token scopes and "do nothing if there's nothing to do".

## 💡 Why it's important

Some work is valuable, boring and never urgent: checking for vulnerable packages, bumping patch versions, picking up small, well-described stories. Without automation it waits until someone remembers, which usually means "after the incident". With a scheduled agent, the scan runs every night, the dependency bumps arrive every Monday as a draft MR with green tests, and a story labelled `ai-ready` becomes a reviewable branch within the hour. You stay in control because the agent never merges anything. It only proposes.

## 📖 Content

### What it is

An [automation](../appendices/b-glossary.md#automation) is an [agent](../appendices/b-glossary.md#agent) that runs without you, started by a schedule or a trigger. It is always built from the same three layers:

```mermaid
flowchart LR
    S["Scheduler<br/>cron · launchd · systemd<br/>Task Scheduler · CI schedule"] --> W["Wrapper script<br/>run-agent.sh / implement-story.cs"]
    W --> A["Headless agent<br/>kiro-cli / copilot"]
    A --> W
    W --> V{"Verify<br/>dotnet test"}
    V -- pass --> MR["Draft MR / PR<br/>for human review"]
    V -- fail --> L["Log + leave branch<br/>for a human"]
```

1. **The scheduler** decides *when*. It knows nothing about AI.
2. **The wrapper script** decides *how safely*: fresh branch, closed stdin, verification, commit, push and a draft merge request. It holds the credentials for git and GitLab, not the agent.
3. **The [headless](../appendices/b-glossary.md#headless) agent** does the *thinking*: it reads the repo, follows your steering and instructions, uses [skills](../appendices/b-glossary.md#skill), and edits files.

> 💡 **Tip:** Keep the risky, irreversible steps (commit, push, open MR) in the wrapper script, not in the agent. A script is deterministic and reviewable; an agent is neither.

#### Headless CLI usage, side by side

| | Kiro CLI | Copilot CLI |
|---|---|---|
| One-shot prompt | `kiro-cli chat --no-interactive "prompt"` (or pipe the prompt on stdin) | `copilot -p "prompt"` |
| Allow tools | `--trust-tools=read,grep` (a list) or `--trust-all-tools` | `--allow-tool='shell(git:*)'` or `--allow-all-tools` ("required for non-interactive mode") |
| Deny tools | Permission rules (see [Chapter 06](06-custom-agents.md)) or a PreToolUse hook | `--deny-tool='shell(git push)'` |
| Never ask the user | implied by `--no-interactive` | `--no-ask-user` |
| Quiet / machine output | `--output-format stream-json` (JSON Lines) | `-s` (silent), `--output-format json` (JSONL) |
| Pick a custom agent | `--agent <name>` | `--agent NAME` |
| Fail if MCP is down | `--require-mcp-startup` (exit code 3) | not covered in the course's research |
| Unattended auth | `KIRO_API_KEY` (Pro, Pro+, Pro Max and Power plans) | see the note below |

> ⚠️ **Watch out:** For Copilot CLI, the course's research didn't confirm which token environment variable an unattended run should use. The example scripts' comments mention `GH_TOKEN`/`COPILOT_GITHUB_TOKEN`; check `copilot help environment` on your machine before relying on either.

Two habits apply to both tools:

- **Close stdin.** In a non-interactive shell a script can think input is redirected and block forever waiting for it. Run agents with `</dev/null` (bash) or `$null |` (PowerShell).
- **Trust the minimum.** Trust only the tools the job needs. A read-only scan should not be allowed to push.

### Where it lives

| Scheduler / service | Windows | macOS / Linux |
|---|---|---|
| cron | not available | `crontab -e` (per-user table) |
| launchd (macOS) | not available | `~/Library/LaunchAgents/<label>.plist` |
| systemd user timer (Linux) | not available | `~/.config/systemd/user/<name>.service` + `.timer` |
| Task Scheduler | Task Scheduler library, e.g. folder `\AI Primer\` | not available |
| GitLab CI | `.gitlab-ci.yml` in the repo + schedules in **Build > Pipeline schedules** | same |
| GitHub Actions | `.github/workflows/*.yml` in the repo | same |
| Kiro Web Automations | app.kiro.dev → **Automations** (hosted, no local files) | same |
| Kiro Crew cron | `%USERPROFILE%\.kiro\crew\crons.json` (inferred from `~`; unverified) | `~/.kiro/crew/crons.json` |

The course ships everything under [examples/automations](../examples/automations):

| File | Purpose |
|---|---|
| [run-agent.sh](../examples/automations/run-agent.sh) / [run-agent.ps1](../examples/automations/run-agent.ps1) | Generic wrapper: fresh branch → headless agent → verify (`AI_VERIFY`, default `dotnet test`; exit 1 on failure) → commit → push → draft MR |
| [implement-story.cs](../examples/automations/implement-story.cs) / [implement_story.py](../examples/automations/implement_story.py) | GitLab story → branch from `origin/<base>` → agent → verify → draft MR (or post the agent's questions) |
| [prompts/](../examples/automations/prompts) | `security-scan.md`, `evergreening.md`, `implement-story.md` |
| [schedules/](../examples/automations/schedules) | crontab, launchd plist, systemd service + timer, Task Scheduler script |
| [ci/](../examples/automations/ci) | `.gitlab-ci.yml` (three jobs) and `github-evergreen.yml` |

### Using it in a single repo

For a laptop setup, copy `examples/automations` to `~/ai-automations` and point the schedules at your repo (the samples use `~/src/todo-api`). For CI, copy it into the repo as `automations/`, because the CI files reference `automations/prompts/...` and `automations/implement-story.cs`.

Commit the prompts. They are the job's specification, and reviewing a prompt change in an MR is just as important as reviewing code. The agent still reads your `AGENTS.md`, steering and instruction files, so the scheduled job follows the same rules you do.

### Using it in a VS Code workspace

VS Code has its own **Automations**: you save a prompt together with a schedule in the Agents window. Agent plugins can also ship automation templates (`automations/*.automation.md`, with `schedule.kind: manual|hourly|cron` and `timeZone: local`). The course's research didn't confirm whether they fire while VS Code is closed, so for jobs that must run reliably, use one of the schedulers below.

### Sharing it across repos

- **One wrapper, many repos:** `run-agent.sh <agent> <prompt-file> <repo-dir>` takes the repo as an argument, so add one crontab line (or timer) per repo.
- **Kiro Web Automations** take a list of repos and open a pull request in each affected repo.
- **CI templates:** keep the prompts and scripts in a shared "ai-config" repo and distribute them with the sync script from [Chapter 11](11-where-files-live-and-sharing.md).

### Worked examples

#### Job 1: nightly security scan

The prompt ([security-scan.md](../examples/automations/prompts/security-scan.md)) is deliberately read-only apart from one report file:

```markdown
1. Run `dotnet package list --vulnerable --include-transitive --format json` (and `pip-audit` / `npm audit --json` if Python or Node projects exist).
2. Review the code for: secrets in code or config, unvalidated input reaching business logic, string-built shell commands, and missing authorization.
3. Write your findings to `security-report.md` as a table with Severity (Critical/High/Medium/Low), Location, Issue and Recommended fix.
4. If you find nothing, write "No findings" plus the list of checks you ran.

Do not modify any other file. Do not commit, push or open merge requests.
```

The agent drives these scanners:

| Ecosystem | Command | Exit code |
|---|---|---|
| .NET 10 | `dotnet package list --vulnerable --include-transitive --format json` | not confirmed as non-zero on findings, so parse the JSON |
| Python | `pip-audit -r requirements.txt --format=json` | 0 = none, 1 = found |
| Node | `npm audit --json` / `npm audit --audit-level=high` | non-zero when vulns ≥ audit level; needs a lockfile |
| Any | `osv-scanner scan -r ./repo` | not captured in the research |

> 💡 **Tip:** NuGetAudit already runs during `dotnet restore` (it defaults to `all`, including transitive packages, for net10.0+). The scheduled scan adds the code review and the written report.

#### Job 2: weekly evergreening

[evergreening.md](../examples/automations/prompts/evergreening.md) uses the `dependency-age-check` skill from [Chapter 04](04-agent-skills.md) and splits the work by risk:

```markdown
1. Use the `dependency-age-check` skill to produce the dependency age report.
2. Apply **only** the 🟡 Low (patch) and 🟠 Medium (minor) upgrades. Update one package at a time and run `dotnet test` after each; revert any upgrade that breaks the tests.
3. For each 🔴 High (major) item, do **not** upgrade it. Follow the skill's upgrade-assessment guide and write the assessment to `UPGRADE_PLAN.md`.
4. If nothing is outdated, do nothing and reply "Nothing to update".
```

Here's the GitHub Actions version ([github-evergreen.yml](../examples/automations/ci/github-evergreen.yml)), trimmed:

```yaml
on:
  schedule:
    - cron: '17 3 * * 1'          # Mondays 03:17 (avoid minute 0: busy time, runs may be delayed)
      timezone: 'Europe/London'   # optional; default is UTC
  workflow_dispatch: {}           # "Run workflow" button for manual runs

defaults:
  run:
    shell: bash   # explicit bash adds -o pipefail, so `| tee` can't hide a failing agent
# ...
      - name: Run the evergreening agent
        env:
          KIRO_API_KEY: ${{ secrets.KIRO_API_KEY }}
        run: |
          git switch -c "ai/evergreen-${{ github.run_id }}"
          kiro-cli chat --no-interactive --trust-tools=fs_read,fs_write,execute_bash,grep,glob \
            "$(cat automations/prompts/evergreening.md)" </dev/null | tee "$RUNNER_TEMP/agent.log"
      - name: Verify
        run: dotnet test
```

The GitLab job does the same with an explicit `set -o pipefail;` in front of the `kiro-cli ... </dev/null | tee /tmp/agent.log` line.

> 💡 **Tip:** The log goes to a temp folder (`$RUNNER_TEMP` or `/tmp`), not the repo. Otherwise `git status` would never be empty, and every run would commit `agent.log` even when nothing was upgraded.

**Should you use a bot instead?** For plain version bumps, a dedicated dependency bot is cheaper and deterministic. The agent earns its keep on the parts a bot can't do: reverting upgrades that break tests and writing an upgrade assessment for major versions.

| | Dependabot | Renovate |
|---|---|---|
| Platforms | GitHub only | GitHub, **GitLab (.com and CE/EE)**, Azure DevOps, Bitbucket, Gitea/Forgejo |
| How it runs | Built into GitHub, configured in `.github/dependabot.yml` (`version: 2`, `updates[]`, `schedule.interval`) | Open source (AGPL-3.0); runs as an npm package or Docker image (e.g. in a GitLab scheduled pipeline), or as the hosted Mend app |
| Limits | 5 open version-update PRs by default; security PRs unlimited | Not covered here; see the Renovate docs |
| Best fit | GitHub repos | GitLab repos (Dependabot doesn't target GitLab) |

#### Job 3: implement a GitLab user story end to end

[implement-story.cs](../examples/automations/implement-story.cs) (C#) and [implement_story.py](../examples/automations/implement_story.py) (Python) behave identically:

```mermaid
sequenceDiagram
    participant S as Scheduler
    participant W as implement-story.cs
    participant G as GitLab (glab)
    participant A as Headless agent
    S->>W: every 30 min, --label ai-ready
    W->>G: glab issue list --label ai-ready --output json
    G-->>W: oldest issue (lowest iid)
    W->>G: relabel ai-ready → ai-in-progress (claim it)
    W->>W: git fetch, then git switch -c ai/<iid>-<slug> origin/main
    W->>A: prompt with {{iid}} {{title}} {{description}} {{url}}
    A-->>W: edits files (never commits)
    alt AI_QUESTIONS.md exists
        W->>G: post questions, relabel to ai-needs-info, stop
    else changes made
        W->>W: dotnet test
        W->>G: commit, push, glab mr create --draft
    end
```

The heart of the script is the headless call. Note the arguments are an array, so there's no shell and no quoting bugs:

```csharp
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
```

The Python version builds the same list:

```python
agent_command = (
    ["kiro-cli", "chat", "--no-interactive", "--trust-tools=fs_read,fs_write,execute_bash,grep,glob", prompt]
    if args.agent == "kiro"
    else ["copilot", "-p", prompt, "--allow-all-tools", "--deny-tool=shell(git push)", "--no-ask-user", "-s"])
```

Three design choices make this safe to run unattended:

1. **Claim before work.** Relabelling the issue to `ai-in-progress` means the next run doesn't pick the same story.
2. **Ask, don't guess.** The prompt ([implement-story.md](../examples/automations/prompts/implement-story.md)) tells the agent to write `AI_QUESTIONS.md` and stop when a story is ambiguous. The script posts the questions as an issue note, relabels the issue `ai-needs-info` and deletes the file, so the next run doesn't post the same questions again.
3. **Verify before commit.** `--verify` (default `dotnet test`) must pass, or the branch is left for a human.

Try it offline first: `--dry-run` prints every command that would change something, and `--issue-json` reads the issue from a file instead of calling `glab`.

#### Scheduling it on your machine

**cron** (macOS/Linux). Five fields, then the command. From [crontab.txt](../examples/automations/schedules/crontab.txt):

```text
# First:  mkdir -p ~/.ai-automations/logs && chmod +x ~/ai-automations/run-agent.sh
# Unattended Kiro runs need KIRO_API_KEY. Don't paste the key here: keep it in a file only you can
# read (chmod 600 ~/.ai-automations/env) containing `export KIRO_API_KEY=...`, and source it per job.
PATH=/usr/local/bin:/opt/homebrew/bin:/usr/bin:/bin:/usr/local/share/dotnet

# ┌ minute  ┌ hour  ┌ day-of-month  ┌ month  ┌ day-of-week (0 = Sunday)
  0         2       *               *        *    . $HOME/.ai-automations/env && $HOME/ai-automations/run-agent.sh kiro $HOME/ai-automations/prompts/security-scan.md $HOME/src/todo-api >> $HOME/.ai-automations/logs/cron.log 2>&1
  0         3       *               *        1    . $HOME/.ai-automations/env && $HOME/ai-automations/run-agent.sh kiro $HOME/ai-automations/prompts/evergreening.md $HOME/src/todo-api >> $HOME/.ai-automations/logs/cron.log 2>&1
```

Create the logs folder before the first run: the jobs append to `~/.ai-automations/logs/`, and the shell redirection fails if the folder doesn't exist yet. `run-agent.sh` also sources `~/.ai-automations/env` itself, so launchd and systemd jobs get the key the same way. cron's PATH is minimal (it sets `SHELL=/bin/sh`, `HOME` and `LOGNAME`, not your shell profile), so set `PATH=` at the top or use absolute paths. Shortcuts like `@daily` and `@weekly` also work. cron also **skips jobs while the machine sleeps**.

**launchd** (macOS) is the better choice on a laptop: it runs a missed job when the Mac wakes up, and coalesces several misses into one run. Install [com.aiprimer.evergreen.plist](../examples/automations/schedules/com.aiprimer.evergreen.plist):

```bash
cp com.aiprimer.evergreen.plist ~/Library/LaunchAgents/
launchctl bootstrap gui/$(id -u) ~/Library/LaunchAgents/com.aiprimer.evergreen.plist   # load
launchctl kickstart gui/$(id -u)/com.aiprimer.evergreen                               # run now
launchctl bootout gui/$(id -u)/com.aiprimer.evergreen                                 # remove
```

The plist uses `StartCalendarInterval` with `Weekday`, `Hour` and `Minute` (missing keys are wildcards). launchd doesn't expand `~` or `$HOME`, so the sample uses `/Users/YOU`. `bootstrap`/`bootout` replace the legacy `load`/`unload`.

**systemd user timer** (Linux): [ai-evergreen.timer](../examples/automations/schedules/ai-evergreen.timer) fires the same-named [ai-evergreen.service](../examples/automations/schedules/ai-evergreen.service):

```ini
[Timer]
OnCalendar=Mon *-*-* 03:00:00
Persistent=true          # catch up on runs missed while the machine was off
RandomizedDelaySec=15min
```

```bash
systemctl --user daemon-reload && systemctl --user enable --now ai-evergreen.timer
systemctl --user list-timers; journalctl --user -u ai-evergreen.service
loginctl enable-linger "$USER"   # keep user timers running while you're logged out
```

**Windows Task Scheduler**: [register-tasks.ps1](../examples/automations/schedules/register-tasks.ps1) registers all three jobs under `\AI Primer\` with `Register-ScheduledTask` (the exact `New-ScheduledTaskTrigger -Weekly -DaysOfWeek` syntax wasn't checked against the docs for this course, so run `Get-Help New-ScheduledTaskTrigger` if it complains). The one-liner alternative is `schtasks`:

```powershell
$storyAction = New-ScheduledTaskAction -Execute 'dotnet' -WorkingDirectory $repo `
    -Argument "run --file `"$ai\implement-story.cs`" -- --prompt `"$ai\prompts\implement-story.md`" --label ai-ready"
Register-ScheduledTask -TaskPath '\AI Primer\' -TaskName 'Implement story' -Action $storyAction `
    -Trigger (New-ScheduledTaskTrigger -Weekly -DaysOfWeek Monday, Tuesday, Wednesday, Thursday, Friday -At 10am) -Force | Out-Null

# Or with schtasks (/sc MINUTE|HOURLY|DAILY|WEEKLY|MONTHLY|..., /st HH:mm, /f = overwrite)
schtasks /create /tn "AI Primer\Evergreening" /tr "powershell -NoProfile -File C:\ai-automations\run-agent.ps1 ..." /sc weekly /d MON /st 03:00 /f
```

`schtasks /tr` is limited to 262 characters, which is one more reason to put the logic in a script.

#### Scheduling it in CI

**GitLab CI** is the natural home for GitLab stories. [.gitlab-ci.yml](../examples/automations/ci/.gitlab-ci.yml) holds three jobs; each schedule sets an `AI_JOB` variable that selects one:

```yaml
implement-story:
  extends: .ai-agent
  rules:
    - if: $CI_PIPELINE_SOURCE == "schedule" && $AI_JOB == "story"
  script:
    - dotnet run --file automations/implement-story.cs -- --prompt automations/prompts/implement-story.md --label ai-ready --agent kiro
```

```bash
glab schedule create --cron "0 2 * * *" --ref main --description "AI security scan" --variable AI_JOB:security
glab schedule create --cron "0 3 * * 1" --ref main --description "AI evergreening"  --variable AI_JOB:evergreen
```

- A schedule runs with its **owner's** permissions (Developer role or higher; merge rights for protected branches). Create schedules from a dedicated bot account.
- If the owner leaves the project, the schedule becomes inactive until someone uses **Take ownership**.
- Store `KIRO_API_KEY` and `GITLAB_TOKEN` as masked, protected CI/CD variables. `glab` picks up `GITLAB_TOKEN` automatically.
- Stagger cron minutes so all your jobs don't start at once. GitLab also recommends `spec:inputs` over variables for new pipelines.

**GitHub Actions** `schedule` uses POSIX five-field cron with an optional IANA `timezone` (default UTC). The shortest interval is five minutes. Scheduled workflows only run from the **default branch**, can be delayed or dropped under load (avoid minute 0), and in public repos are disabled after 60 days without activity.

#### Hosted options (no machine of your own)

| Option | Tool | Schedule | Delivers | Notes |
|---|---|---|---|---|
| **Kiro Web Automations** | Kiro | Hourly, Daily or CRON, evaluated in UTC, at most hourly, up to 5 schedules | A PR in each affected repo; each run is a session | Prompt ≤ 10,000 characters; runs in autonomous mode; Web only; Pro and higher plans |
| **Kiro Crew cron** | Kiro | `kirocrew cron add "briefing" "..." --cron "0 9 * * 1-5"` or `--every 300` | A Crew agent run on your own machine | `--timezone`, `--timeout-secs` (default 1800), `--agent`; jobs stored in `~/.kiro/crew/crons.json`; cron runs never get per-run auto-approve trust |
| **Copilot CLI `/every`, `/after`** | Copilot | `/every 1h PROMPT`, `/after 30m PROMPT` | Output in the CLI session | Experimental; the research didn't confirm they outlive the session |
| **VS Code Automations** | Copilot | Saved prompt + schedule in the Agents window | Not covered in the course's research | Check the VS Code docs for when they run |
| **Copilot cloud agent** | Copilot | Triggered by assigning an issue to **Copilot**, or `/delegate` from the CLI | Always a PR | Sees the issue text and comments only at assignment time |

Kiro Web shows its CRON schedules in AWS style, for example `cron(0 */1 * * ? *)`, and its own docs recommend telling the prompt to "do nothing" when there's no work.

### When to use it (and when not to)

| Use an automation when… | Don't, when… |
|---|---|
| The job is recurring, well-defined and verifiable (tests, scanners) | The task needs judgement calls you haven't written down |
| The output can be a draft MR or a report that a human reviews | The job would need to merge, deploy or delete things to be useful |
| A deterministic tool can check the result (`dotnet test`, `pip-audit`) | There's no way to tell "done" from "broken" |
| A plain bot (Renovate, Dependabot) can't do the whole job | A bot already does it cheaper and deterministically |

Start with the read-only security scan. Once you trust the reports, move to evergreening, and only then to stories.

#### Guardrails checklist

- **Draft MRs only**, always labelled (`ai-generated`), never auto-merged. Protect `main` so only reviewed MRs land.
- **The agent never commits or pushes.** The Copilot path adds `--deny-tool='shell(git push)'`. For Kiro, add a deny permission rule or a PreToolUse hook; the course's [guard.cs](../examples/starter-repo/scripts/hooks/guard.cs) already blocks force pushes and `reset --hard`.
- **Least-privilege tokens:** the CI sample's `GITLAB_TOKEN` is a project access token with the Developer role and `api` + `write_repository` scopes, nothing more.
- **Do nothing if there's nothing to do:** every prompt has an explicit "nothing to update" exit. When `git status --porcelain` is empty, run-agent deletes its branch and implement-story exits without committing.
- **Cost caps:** schedule sensibly (the story job runs only on weekdays, 9–17), set CI `timeout-minutes`, and see [Chapter 15](15-goals.md) for credit caps on goal loops.
- **Logs:** run-agent writes a log per run (`~/.ai-automations/logs/`), and its last 3,000 characters go into the MR description. implement-story uses the agent's summary instead.

### Common pitfalls

| Symptom | Cause | Fix |
|---|---|---|
| Works in the terminal, fails from cron | cron's minimal PATH can't find `dotnet`, `kiro-cli` or `glab` | Set `PATH=` at the top of the crontab, or use absolute paths |
| The Monday job never ran | The laptop was asleep; cron skips missed jobs | Use launchd (macOS) or `Persistent=true` (systemd) |
| The job hangs until it times out | The agent or a script is waiting on stdin | Add `</dev/null` / `$null \|`; never prompt in scripts |
| `401` from `glab` or `git push` in CI | Token missing, expired or under-scoped | Check the masked variable and its scopes |
| The schedule silently stopped | The GitLab schedule owner left, or a public GitHub repo was inactive for 60 days | Take ownership / push a commit |
| Two runs implemented the same story | The job didn't claim the issue first | Relabel to `ai-in-progress` before starting, as implement-story.cs does |
| A failing agent still produced an MR | Without `pipefail`, `kiro-cli ... \| tee agent.log` reports `tee`'s exit code, not the agent's | Use `set -o pipefail` (GitLab) or `shell: bash` (GitHub Actions), as the samples do, and keep a separate verify step |
| Secrets in a crontab | `KIRO_API_KEY=...` pasted into a world-readable file | Keep it in `~/.ai-automations/env` (`chmod 600`) and source it per job, as crontab.txt does, or use your OS keychain |

## 🛠️ Try it yourself

1. **Dry-run a story.** Save this as `issue.json` in your copy of the starter repo:

   ```json
   { "iid": 42, "title": "Add a health endpoint", "description": "GET /health returns 200 with {\"status\":\"ok\"}.", "web_url": "https://gitlab.com/example/todo-api/-/issues/42" }
   ```

   Then run it (C# first, then Python):

   ```bash
   dotnet run --file ~/ai-automations/implement-story.cs -- --prompt ~/ai-automations/prompts/implement-story.md --issue-json issue.json --dry-run
   python3 ~/ai-automations/implement_story.py --prompt ~/ai-automations/prompts/implement-story.md --issue-json issue.json --dry-run
   ```

   **Expected:** `📋 Issue #42: Add a health endpoint`, a series of `[dry run] ...` lines for `git fetch origin main`, the branch (`git switch -c ai/42-add-a-health-endpoint origin/main`), the agent, verify, commit, push and MR, and finally `[dry run] complete: nothing was changed for #42`.

2. **Run the security scan once by hand.** `run-agent.sh kiro ~/ai-automations/prompts/security-scan.md ~/src/todo-api`. **Expected:** a `security-report.md` table (or "No findings"), a log in `~/.ai-automations/logs/`, a `dotnet test` run (set `AI_VERIFY` to change it; the script exits `1` if it fails), and a draft MR if your repo has a GitLab remote.

3. **Schedule it.** Install the launchd plist (macOS), the systemd timer (Linux) or run `register-tasks.ps1` (Windows), then trigger it immediately (`launchctl kickstart`, `systemctl --user start ai-evergreen.service`, or `schtasks /run`). **Expected:** a new log file with today's timestamp.

4. **Stretch:** add a `security` schedule in GitLab with `glab schedule create ... --variable AI_JOB:security` and download the `security-report.md` artifact.

## 🧠 Quiz

**1. What are the three layers of every automation, and which layer should run `git push`?**

<details><summary>Show answer</summary>

Scheduler, wrapper script and headless agent. The wrapper script pushes, and only after verification passes, because a script is deterministic and reviewable.

</details>

**2. Your Mac is usually asleep at 03:00 on Mondays. Which scheduler do you pick for weekly evergreening, and why?**

<details><summary>Show answer</summary>

launchd. Unlike cron, it runs a missed job when the Mac wakes up (and coalesces multiple misses into one run).

</details>

**3. Which environment variable authenticates an unattended Kiro CLI run, and which Kiro CLI flag makes the run exit with code 3 if an MCP server fails to start?**

<details><summary>Show answer</summary>

`KIRO_API_KEY` (Pro, Pro+, Pro Max and Power plans) and `--require-mcp-startup`.

</details>

**4. Your team uses GitLab and wants automatic patch/minor dependency bumps. Dependabot or Renovate? And what does an AI evergreening job add on top?**

<details><summary>Show answer</summary>

Renovate: it supports GitLab, and Dependabot doesn't target GitLab. The AI job adds what a bot can't: reverting upgrades that break the tests and writing an upgrade assessment for major versions.

</details>

**5. A GitLab pipeline schedule suddenly stops running after a colleague leaves. What happened, and what's the fix?**

<details><summary>Show answer</summary>

Schedules run with their owner's permissions and become inactive when the owner is removed. Someone uses **Take ownership** (ideally a dedicated bot account).

</details>

## ✅ What you've learned

- An automation is a scheduler plus a wrapper script plus a headless agent, and the script, not the agent, does the irreversible steps.
- Kiro CLI runs headless with `--no-interactive`, `--trust-tools` and `KIRO_API_KEY`; Copilot CLI with `-p`, `--allow-all-tools`, `--deny-tool` and `--no-ask-user`. Both need closed stdin.
- cron, launchd, systemd timers, Task Scheduler, GitLab pipeline schedules and GitHub Actions `schedule` each have their own quirks: PATH, sleep, persistence, owners and default branches.
- The three course jobs are a read-only nightly security scan, weekly evergreening driven by the `dependency-age-check` skill, and a GitLab story → draft MR pipeline.
- Hosted options (Kiro Web Automations, Kiro Crew cron, Copilot cloud agent, VS Code Automations) trade control for convenience.
- Draft MRs, human review, deny rules, hooks, scoped tokens, cost caps and a "nothing to do" exit keep unattended agents safe.

## 🔗 References

- [Kiro CLI headless mode](https://kiro.dev/docs/cli/headless/): `--no-interactive`, `--trust-tools`, `KIRO_API_KEY`, `--output-format stream-json`, `--require-mcp-startup`
- [Kiro Web Automations](https://kiro.dev/docs/web/automations/): hosted schedules, limits and PR delivery
- [Kiro Crew cron](https://kiro.dev/docs/crew/features/cron/): `kirocrew cron add` and its options
- [Copilot CLI command reference](https://docs.github.com/en/copilot/reference/copilot-cli-reference/cli-command-reference): `-p`, `--allow-tool`, `--deny-tool`, `/every`, `/after`, `/delegate`
- [Kick off a task with the Copilot cloud agent](https://docs.github.com/en/copilot/how-tos/copilot-on-github/use-copilot-agents/kick-off-a-task): assigning issues to Copilot
- [VS Code AI features cheat sheet](https://code.visualstudio.com/docs/agents/reference/ai-features-cheat-sheet): VS Code Automations
- [GitLab pipeline schedules](https://docs.gitlab.com/ci/pipelines/schedules/): owners, permissions and `glab schedule`
- [GitLab job rules](https://docs.gitlab.com/ci/jobs/job_rules/): `CI_PIPELINE_SOURCE == "schedule"`
- [GitHub Actions events that trigger workflows](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows): `schedule`, `timezone`, limits
- [Dependabot options reference](https://docs.github.com/en/code-security/dependabot/working-with-dependabot/dependabot-options-reference): `dependabot.yml` keys
- [Renovate docs](https://docs.renovatebot.com/): multi-platform dependency updates, including GitLab
- [systemd.timer](https://www.freedesktop.org/software/systemd/man/latest/systemd.timer.html): `OnCalendar`, `Persistent`, `RandomizedDelaySec`
- [schtasks create](https://learn.microsoft.com/en-us/windows-server/administration/windows-commands/schtasks-create): Windows Task Scheduler from the command line
- [Register-ScheduledTask](https://learn.microsoft.com/en-us/powershell/module/scheduledtasks/register-scheduledtask): the PowerShell equivalent
- [dotnet package list](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-package-list): `--vulnerable`, `--outdated`, `--format json`
- [NuGet auditing](https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages): NuGetAudit during restore
- [npm audit](https://docs.npmjs.com/cli/v11/commands/npm-audit): Node vulnerability checks

## 🌟 The takeaway

> An agent you schedule is a teammate who never forgets the boring work, as long as it can only ever hand you a draft to review.

---

[⬅️ Previous](11-where-files-live-and-sharing.md) · [🏠 Contents](../README.md) · [Next ➡️](13-loops.md)
