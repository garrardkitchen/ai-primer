#!/usr/bin/env bash
# run-agent.sh: run a headless AI agent job on a fresh branch and open a draft merge request.
#
#   run-agent.sh <kiro|copilot> <prompt-file> <repo-dir>
#   run-agent.sh kiro ~/ai-automations/prompts/evergreening.md ~/src/todo-api
#
# Environment: AI_VERIFY  (default "dotnet test") must pass before anything is pushed.
#              AI_BASE    (default "main") branch to start from and target.
#              AI_LOG_DIR (default ~/.ai-automations/logs).
# Secrets:     if ~/.ai-automations/env exists (chmod 600, lines like `export KIRO_API_KEY=...`),
#              it is sourced first, so cron, launchd and systemd all get the key the same way.
#
# Needs: git, glab (authenticated via GITLAB_TOKEN or `glab auth login`), and kiro-cli
# (KIRO_API_KEY for unattended runs) or copilot (logged in, or GH_TOKEN/COPILOT_GITHUB_TOKEN).
set -euo pipefail

env_file="$HOME/.ai-automations/env"
# shellcheck source=/dev/null
[ -f "$env_file" ] && . "$env_file"

agent="${1:?usage: run-agent.sh <kiro|copilot> <prompt-file> <repo-dir>}"
prompt_file="$(cd "$(dirname "$2")" && pwd)/$(basename "$2")"
repo="${3:?repo-dir is required}"
base="${AI_BASE:-main}"
log_dir="${AI_LOG_DIR:-$HOME/.ai-automations/logs}"
job="$(basename "$prompt_file" .md)"
stamp="$(date +%Y%m%d-%H%M%S)"
log="$log_dir/$(basename "$repo")-$job-$stamp.log"

mkdir -p "$log_dir"
cd "$repo"

# Always start from an up-to-date base branch.
git fetch --quiet origin
git switch --quiet "$base"
git pull --quiet --ff-only
branch="ai/$job-$stamp"
git switch --quiet -c "$branch"

echo "▶ $agent: $job in $repo (log: $log)"
prompt="$(cat "$prompt_file")"
case "$agent" in
  kiro)    kiro-cli chat --no-interactive --trust-tools=fs_read,fs_write,execute_bash,grep,glob "$prompt" ;;
  copilot) copilot -p "$prompt" --allow-all-tools --deny-tool='shell(git push)' --no-ask-user -s ;;
  *)       echo "unknown agent: $agent" >&2; exit 2 ;;
esac </dev/null >"$log" 2>&1   # </dev/null: an unattended agent must never wait for input

if [ -z "$(git status --porcelain)" ]; then
  echo "Nothing changed; cleaning up."
  git switch --quiet "$base" && git branch --quiet -D "$branch"
  exit 0
fi

# Never trust the agent's word that tests pass: verify before anything leaves the machine.
verify="${AI_VERIFY:-dotnet test}"
if ! sh -c "$verify" >>"$log" 2>&1; then
  echo "❌ '$verify' failed; leaving branch $branch for a human to inspect (see $log)" >&2
  exit 1
fi

git add --all
git commit --quiet -m "chore(ai): $job ($stamp)"
git push --quiet -u origin "$branch"
glab mr create --source-branch "$branch" --target-branch "$base" \
  --title "Draft: AI $job ($stamp)" --description "$(tail -c 3000 "$log")" \
  --label ai-generated --draft --remove-source-branch --yes
echo "✅ Draft merge request opened from $branch"
