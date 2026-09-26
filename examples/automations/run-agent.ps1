<#
.SYNOPSIS
  Run a headless AI agent job on a fresh branch and open a draft merge request (Windows version of run-agent.sh).

.DESCRIPTION
  Environment: AI_VERIFY (default "dotnet test") must pass before anything is pushed.
               AI_BASE   (default "main") branch to start from and target.
  Secrets:     store KIRO_API_KEY as a *user* environment variable so Task Scheduler jobs inherit it:
               [Environment]::SetEnvironmentVariable('KIRO_API_KEY', '<key>', 'User')

.EXAMPLE
  ./run-agent.ps1 -Agent kiro -PromptFile C:\ai-automations\prompts\evergreening.md -Repo C:\src\todo-api
#>
param(
    [Parameter(Mandatory)] [ValidateSet('kiro', 'copilot')] [string] $Agent,
    [Parameter(Mandatory)] [string] $PromptFile,
    [Parameter(Mandatory)] [string] $Repo,
    [string] $LogDir = (Join-Path $HOME '.ai-automations\logs')
)
$ErrorActionPreference = 'Stop'

# Native commands (git, glab, dotnet) don't throw on failure, so check every exit code.
function Invoke-Checked([scriptblock] $Command, [string] $What) {
    & $Command
    if ($LASTEXITCODE -ne 0) { Write-Host "❌ $What failed (exit $LASTEXITCODE)"; exit 1 }
}

$base = if ($env:AI_BASE) { $env:AI_BASE } else { 'main' }
$promptPath = (Resolve-Path $PromptFile).Path
$job = [IO.Path]::GetFileNameWithoutExtension($promptPath)
$stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
New-Item -ItemType Directory -Force -Path $LogDir | Out-Null
$log = Join-Path $LogDir "$(Split-Path $Repo -Leaf)-$job-$stamp.log"

Set-Location $Repo
Invoke-Checked { git fetch --quiet origin } 'git fetch'
Invoke-Checked { git switch --quiet $base } 'git switch'
Invoke-Checked { git pull --quiet --ff-only } 'git pull'
$branch = "ai/$job-$stamp"
Invoke-Checked { git switch --quiet -c $branch } 'create branch'

Write-Host "▶ ${Agent}: $job in $Repo (log: $log)"
$prompt = Get-Content -Raw $promptPath
# $null | ... : an unattended agent must never wait for input.
if ($Agent -eq 'kiro') {
    $null | kiro-cli chat --no-interactive --trust-tools=fs_read,fs_write,execute_bash,grep,glob $prompt *> $log
} else {
    $null | copilot -p $prompt --allow-all-tools --deny-tool='shell(git push)' --no-ask-user -s *> $log
}
if ($LASTEXITCODE -ne 0) { Write-Host "❌ $Agent exited with $LASTEXITCODE (see $log)"; exit 1 }

if (-not (git status --porcelain)) {
    Write-Host 'Nothing changed; cleaning up.'
    git switch --quiet $base; git branch --quiet -D $branch
    exit 0
}

# Never trust the agent's word that tests pass: verify before anything leaves the machine.
$verify = if ($env:AI_VERIFY) { $env:AI_VERIFY } else { 'dotnet test' }
cmd /c $verify *>> $log
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ '$verify' failed; leaving branch $branch for a human to inspect (see $log)"
    exit 1
}

Invoke-Checked { git add --all } 'git add'
Invoke-Checked { git commit --quiet -m "chore(ai): $job ($stamp)" } 'git commit'
Invoke-Checked { git push --quiet -u origin $branch } 'git push'
$description = (Get-Content -Raw $log)
if ($description.Length -gt 3000) { $description = $description.Substring($description.Length - 3000) }
Invoke-Checked {
    glab mr create --source-branch $branch --target-branch $base --title "Draft: AI $job ($stamp)" `
        --description $description --label ai-generated --draft --remove-source-branch --yes
} 'open merge request'
Write-Host "✅ Draft merge request opened from $branch"
