# Checks approval in the main checkout, then creates the item branch and commits its untracked planning files.
# A worktree is the default; use NoWorktree only when the user says so. DryRun only prints the commands.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Task,
    [Parameter(Mandatory)][string]$Prefix,
    # Use the main checkout only when the user says so.
    [switch]$NoWorktree,
    [ValidateRange(1, 2147483647)][int]$Cap = 3,
    [switch]$DryRun,
    [switch]$ParserSelfTest
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'loop-common.ps1')

# Git errors stop the preflight before any dependent operation can run.
function Invoke-Git([string]$Path, [string[]]$Arguments) {
    $result = @(& git --no-optional-locks -C $Path @Arguments)
    if ($LASTEXITCODE -ne 0) { throw "git $($Arguments -join ' ') failed" }
    $result
}

# Reject empty sections and template values after an optional bullet and bold field label.
function Test-UnfilledSection([string]$Text) {
    [string]::IsNullOrWhiteSpace($Text) -or
        $Text -match '(?m)^[^\S\r\n]*(?:[-*][^\S\r\n]+)?(?:\*\*[^*\r\n]+:\*\*[^\S\r\n]*)?<[^>\r\n]+>(?=\s|$)'
}

function Test-ReservedRoundId([string]$Name) { return $Name -cmatch '-r[0-9]+$' }

# Return numbered After lines not cited by a Steps table row.
function Get-UncoveredAfter([string]$Text) {
    $plan = [regex]::Match($Text, '(?ms)^## Plan[^\S\r\n]*\r?\n(.*?)(?=^##\s|\z)').Groups[1].Value
    $after = [regex]::Match($plan, '(?ms)^\s*-\s*\*\*After:?\*\*[^\r\n]*\r?\n(.*?)(?=^\s*-\s*\*\*|\z)').Groups[1].Value
    $lines = @([regex]::Matches($after, '(?m)^\s*-\s*(\d+(?:\.[a-z]+)?)\.\s+\S[^\r\n]*'))
    if ($lines.Count -eq 0) { return 'After has no numbered lines; add numbered After lines and cite each in Steps.' }
    $steps = [regex]::Match($Text, '(?ms)^## Steps[^\S\r\n]*\r?\n(.*?)(?=^##\s|\z)').Groups[1].Value
    $cited = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach ($row in ($steps -split '\r?\n')) {
        $cells = $row -split '\|'
        if ($cells.Count -lt 8 -or $cells[3].Trim() -notmatch '^\d+$') { continue }
        foreach ($group in [regex]::Matches($cells[5], '(?i)\bAfter\s+\d+(?:\.[a-z]+)?(?:\s*,\s*\d+(?:\.[a-z]+)?)*')) {
            foreach ($number in [regex]::Matches($group.Value, '\d+(?:\.[a-z]+)?')) { [void]$cited.Add($number.Value) }
        }
    }
    foreach ($line in $lines) { if (-not $cited.Contains($line.Groups[1].Value)) { "Uncited After $($line.Groups[1].Value): $($line.Value.Trim()); add it to a Steps row." } }
}

if ($ParserSelfTest) {
    if (Test-ReservedRoundId 'Loop1-demo') { throw 'ordinary item ID refused' }
    if (-not (Test-ReservedRoundId 'Loop1-demo-r4')) { throw 'reserved round ending allowed as an item ID' }
    $fixture = @'
## Plan
- **After:** example
  - 1. Take over
  - 1.a. Recover state
## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 1: work | PASS |
'@
    $missing = @(Get-UncoveredAfter $fixture)
    if ($missing.Count -ne 1 -or $missing[0] -notmatch 'Uncited After 1\.a:') { throw 'S3 missing After was not identified' }
    $missing
    if (@(Get-UncoveredAfter ($fixture -replace 'After 1: work', 'After 1, 1.a: work')).Count) { throw 'S3 cited After refused' }
    if (@(Get-UncoveredAfter ([IO.File]::ReadAllText((Join-Path $PSScriptRoot '../.coord/templates/item.md')))).Count) { throw 'item template example refused' }
    'APPROVE PARSER SELFTEST PASS'
    exit 0
}

try {
    if ($Task -cnotmatch '^[A-Z][A-Za-z0-9]*(-[a-z0-9]+)+$') { throw 'invalid task name' }
    if (Test-ReservedRoundId $Task) { throw 'Item IDs cannot end in -r<N>; rename the item to use a different ending (reserved for rounds).' }
    if ("$Prefix/$Task" -cnotmatch $loopBranchPattern) { throw 'invalid branch name' }
    $root = (Invoke-Git $PSScriptRoot @('rev-parse', '--show-toplevel')) -join ''
    $trees = @(Invoke-Git $root @('worktree', 'list', '--porcelain'))
    if ($trees[0].Substring(9) -ne $root.Replace('\', '/')) { throw 'run from the main checkout' }
    $branch = (Invoke-Git $root @('branch', '--show-current')) -join ''
    if ($branch -cne 'dev') { throw 'main checkout must be on dev' }
    Write-Host 'CHECK: main checkout on dev'
    $changes = @(Invoke-Git $root @('status', '--porcelain', '--untracked-files=no'))
    if (@($changes | Where-Object { $_ -cnotmatch '^.. (\.coord/(STATUS|pending|lessons|status-archive)\.md|\.claude/settings\.json|\.coord/directors\.json)$' }).Count) { throw 'dirty checkout' }
    & git -C $root diff --cached --quiet
    if ($LASTEXITCODE -ne 0) { throw 'staged changes in main checkout' }
    foreach ($marker in @('SQUASH_MSG', 'MERGE_HEAD')) {
        $path = (Invoke-Git $root @('rev-parse', '--path-format=absolute', '--git-path', $marker)) -join ''
        if (Test-Path -LiteralPath $path) { throw "merge in progress: $marker" }
    }
    Write-Host 'CHECK: tracked changes limited to unstaged STATUS and settings.json drift; no merge in progress'

    $card = ".coord/tasks/$Task.md"
    $untracked = @(Invoke-Git $root @('-c', 'core.quotePath=false', 'ls-files', '--others', '--exclude-standard'))
    if ($untracked -cnotcontains $card) { throw 'card must exist untracked' }
    $text = [IO.File]::ReadAllText((Join-Path $root $card))
    $approve = [regex]::Match($text, '(?ms)^## Approve[^\S\r\n]*\r?\n(.*?)(?=^##\s|\z)')
    if (-not $approve.Success -or (Test-UnfilledSection $approve.Groups[1].Value)) {
        throw 'Approve section missing or unfilled'
    }
    Write-Host 'CHECK: untracked card has a filled Approve section'
    $missingAfter = @(Get-UncoveredAfter $text)
    if ($missingAfter.Count) { throw ($missingAfter -join ' ') }
    Write-Host 'CHECK: every numbered After line is cited in Steps'

    $counts = Get-LoopCounts $root $Task
    Write-Host "CHECK: $($counts.Active) other items active; cap $Cap"
    if ($counts.Waiting -ge 6) { Write-Host "WARNING: $($counts.Waiting) items waiting on the user." }
    if ($counts.Active -ge $Cap) { throw 'cap' }
    Write-Host "CHECK: tools/files-overlap.ps1 -Task $Task"
    & pwsh -NoProfile -File (Join-Path $root 'tools/files-overlap.ps1') -Task $Task
    if ($LASTEXITCODE -ne 0) { throw 'overlap' }

    $branch = "$Prefix/$Task"
    $destination = if ($NoWorktree) { $root } else { Join-Path $root ".claude/worktrees/$branch" }
    $research = ".coord/research/$($Task.Substring($Task.IndexOf('-') + 1)).md"
    if ((Test-Path -LiteralPath (Join-Path $root $research)) -and $untracked -cnotcontains $research) {
        throw 'research file must be untracked'
    }
    $files = @($untracked | Where-Object {
        $_ -ceq $card -or $_ -ceq $research -or $_ -cmatch "^\.coord/tasks/$([regex]::Escape($Task))[.-]" -or
        $_ -cmatch "^\.coord/reports/$([regex]::Escape($Task))-"
    })
    if ($NoWorktree) { Write-Host "COMMAND: git switch -c $branch dev" }
    else { Write-Host "COMMAND: git worktree add `"$destination`" -b $branch dev" }
    foreach ($file in $files) {
        if (-not $NoWorktree) { Write-Host "COMMAND: Move-Item -LiteralPath `"$(Join-Path $root $file)`" -Destination `"$(Join-Path $destination $file)`"" }
        Write-Host "COMMAND: git -C `"$destination`" add -- `"$file`""
    }
    Write-Host "COMMAND: git -C `"$destination`" commit -m `"${Task}: card`""
    if (-not $DryRun) {
        if ($NoWorktree) { Invoke-Git $root @('switch', '-c', $branch, 'dev') | Out-Host }
        else {
            Invoke-Git $root @('worktree', 'add', $destination, '-b', $branch, 'dev') | Out-Host
            foreach ($file in $files) {
                $target = Join-Path $destination $file
                New-Item -ItemType Directory -Path (Split-Path $target -Parent) -Force | Out-Null
                Move-Item -LiteralPath (Join-Path $root $file) -Destination $target
            }
        }
        Invoke-Git $destination (@('add', '--') + $files) | Out-Host
        Invoke-Git $destination @('commit', '-m', "${Task}: card") | Out-Host
    }
    $reason = if ($DryRun) { 'dry run' } else { 'card committed' }
    Write-Host "NEXT: move the $Task row from .coord/pending.md to STATUS Pending work (state approved)"
    Write-Host "APPROVE: PASS ($reason)"
    exit 0
} catch {
    Write-Host "APPROVE: FAIL ($($_.Exception.Message))"
    exit 1
}
