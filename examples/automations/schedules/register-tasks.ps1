<#
.SYNOPSIS
  Registers the three AI automation jobs in Windows Task Scheduler (under the \AI Primer\ folder).

.NOTES
  Run in a normal (non-admin) PowerShell. Tasks run as you, only while you're logged on.
  Remove with: Unregister-ScheduledTask -TaskPath '\AI Primer\' -TaskName <name> -Confirm:$false
  Secrets: tasks inherit your *user* environment variables, so store the key once with
  [Environment]::SetEnvironmentVariable('KIRO_API_KEY', '<key>', 'User')
#>
$ai   = Join-Path $HOME 'ai-automations'
$repo = Join-Path $HOME 'src\todo-api'
$pwsh = 'powershell.exe'
if (Get-Command pwsh -ErrorAction SilentlyContinue) { $pwsh = (Get-Command pwsh).Source }  # prefer PowerShell 7

function Register-AiJob([string] $Name, [string] $Arguments, $Trigger) {
    $action = New-ScheduledTaskAction -Execute $pwsh -Argument "-NoProfile -File $Arguments" -WorkingDirectory $repo
    Register-ScheduledTask -TaskPath '\AI Primer\' -TaskName $Name -Action $action -Trigger $Trigger -Force | Out-Null
    Write-Host "Registered \AI Primer\$Name"
}

# Nightly security scan at 02:00
Register-AiJob 'Security scan' "`"$ai\run-agent.ps1`" -Agent kiro -PromptFile `"$ai\prompts\security-scan.md`" -Repo `"$repo`"" `
    (New-ScheduledTaskTrigger -Daily -At 2am)

# Weekly evergreening, Monday 03:00
Register-AiJob 'Evergreening' "`"$ai\run-agent.ps1`" -Agent kiro -PromptFile `"$ai\prompts\evergreening.md`" -Repo `"$repo`"" `
    (New-ScheduledTaskTrigger -Weekly -DaysOfWeek Monday -At 3am)

# Implement one 'ai-ready' GitLab story every weekday at 10:00.
# The C# file-based app runs through dotnet directly rather than through PowerShell.
$storyAction = New-ScheduledTaskAction -Execute 'dotnet' -WorkingDirectory $repo `
    -Argument "run --file `"$ai\implement-story.cs`" -- --prompt `"$ai\prompts\implement-story.md`" --label ai-ready"
Register-ScheduledTask -TaskPath '\AI Primer\' -TaskName 'Implement story' -Action $storyAction `
    -Trigger (New-ScheduledTaskTrigger -Weekly -DaysOfWeek Monday, Tuesday, Wednesday, Thursday, Friday -At 10am) -Force | Out-Null
Write-Host 'Registered \AI Primer\Implement story'
