# Checks approval in the main checkout, then creates the item branch and commits its untracked planning files.
# A worktree is the default; use NoWorktree only when the user says so. DryRun only prints the commands.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Task,
    [string]$Prefix,
    [switch]$Check,
    # Use the main checkout only when the user says so.
    [switch]$NoWorktree,
    [ValidateRange(1, 2147483647)][int]$Cap = 3,
    [switch]$DryRun,
    [switch]$ParserSelfTest,
    [switch]$Launch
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
function Get-UncoveredAfter([string]$Text, [switch]$RequireNumbered) {
    $planPattern = if ($RequireNumbered) { '(?ms)^## Plan[^\S\r\n]*\r?\n(.*?)(?=^## |\z)' } else { '(?ms)^## Plan[^\S\r\n]*\r?\n(.*?)(?=^##\s|\z)' }
    $plan = [regex]::Match($Text, $planPattern).Groups[1].Value
    $afterPattern = if ($RequireNumbered) { '(?ms)^(?<indent>[^\S\r\n]*)-\s*\*\*After:?\*\*[^\r\n]*\r?\n(.*?)(?=^- \*\*(?:[^*:\r\n]+:\*\*|[^*:\r\n]+\*\*:)|^## |\z)' } else { '(?ms)^\s*-\s*\*\*After:?\*\*[^\r\n]*\r?\n(.*?)(?=^\s*-\s*\*\*|\z)' }
    $match = [regex]::Match($plan, $afterPattern)
    $after = $match.Groups[1].Value
    if ($RequireNumbered) {
        foreach ($line in ($after -split '\r?\n')) {
            if ([string]::IsNullOrWhiteSpace($line)) { continue }
            if ($line -notmatch '^[^\S\r\n]*- [0-9]+(?:\.[a-z]+)?\. \S[^\r\n]*$') { "Invalid After line: $line" }
        }
    }
    $linePattern = if ($RequireNumbered) { '(?m)^[^\S\r\n]*- ([0-9]+(?:\.[a-z]+)?)\. \S[^\r\n]*' } else { '(?m)^\s*-\s*(\d+(?:\.[a-z]+)?)\.\s+\S[^\r\n]*' }
    $lines = @([regex]::Matches($after, $linePattern))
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

function Get-FileErrors([string]$Text) {
    $section = [regex]::Match($Text, '(?ms)^## Files[^\S\r\n]*\r?\n(.*?)(?=^##\s|\z)')
    if (-not $section.Success) { return 'Missing Files section' }
    $claude = $false
    foreach ($line in ($section.Groups[1].Value -split '\r?\n')) {
        if ([string]::IsNullOrWhiteSpace($line)) { continue }
        if ($line -match '^[^\S\r\n]*Codex:[^\S\r\n]*$') { $claude = $false; continue }
        if ($line -match '^[^\S\r\n]*Claude before launch[^\r\n]*:[^\S\r\n]*$') { $claude = $true; continue }
        if ($line -notmatch '^[^\S\r\n]*- `([A-Za-z0-9._-]+(?:/[A-Za-z0-9._-]+)*)`[^\S\r\n]*$') { "Invalid Files line: $line"; continue }
        $path = $Matches[1]
        if ($path -match '(^|/)\.{1,2}(/|$)') { "Invalid Files line: $line"; continue }
        if (-not $claude -and $path -match '(?i)(^|/)\.(?:claude|codex|agents)(/|$)') { "restricted path outside Claude before launch: $line" }

    }
}
function Test-PlannedOn([string]$Revision, [string]$Root) {
    if ($Revision -cnotmatch '^[0-9a-f]{40}$') { return $false }
    & git --no-optional-locks -C $Root merge-base --is-ancestor $Revision dev 2>$null
    return $LASTEXITCODE -eq 0
}
function Test-StepsRows([string]$Text) {
    $section = [regex]::Match($Text, '(?ms)^## Steps[^\S\r\n]*\r?\n(.*?)(?=^##\s|\z)').Groups[1].Value
    return $section -match '(?m)^\s*\|[^|]*\|[^|]*\|\s*\d+\s*\|[^|]*\|[^|]*\|[^|]*\|'
}

# Extract only the card sections used by the launch check.
function Get-LaunchSection([string]$Text, [string]$Name) {
    return [regex]::Match($Text, "(?ms)^## $([regex]::Escape($Name))[^\S\r\n]*\r?\n(.*?)(?=^##\s|\z)")
}
function Get-LaunchSources([string]$Text, [string[]]$Tracked, [string[]]$Edits) {
    $known = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
    foreach ($path in $Tracked) { [void]$known.Add($path) }
    $found = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
    foreach ($name in @('Request', 'Findings', 'Plan')) {
        $section = Get-LaunchSection $Text $name
        foreach ($token in [regex]::Matches($section.Groups[1].Value, '(?<!`)`([A-Za-z0-9._-]+(?:/[A-Za-z0-9._-]+)*)(?::[0-9]+(?:-[0-9]+)?)?`(?!`)')) {
            $path = $token.Groups[1].Value
            if ($path -match '(^|/)\.{1,2}(/|$)' -or -not $known.Contains($path)) { continue }
            if ($path -cmatch '^\.coord/' -and $path -cnotmatch '^\.coord/(templates|tools)/') { continue }
            if (@($Edits | Where-Object { $path -ceq $_ -or $path.StartsWith("$_/", [StringComparison]::Ordinal) }).Count) { continue }
            [void]$found.Add($path)
        }
    }
    return @($found | Sort-Object)
}
function Get-LaunchAfter([string]$Text, [string]$Path) {
    $plan = (Get-LaunchSection $Text 'Plan').Groups[1].Value
    $after = [regex]::Match($plan, '(?ms)^[^\S\r\n]*-\s*\*\*After:?\*\*[^\r\n]*\r?\n(.*?)(?=^- \*\*(?:[^*:\r\n]+:\*\*|[^*:\r\n]+\*\*:)|^## |\z)').Groups[1].Value
    foreach ($line in [regex]::Matches($after, '(?m)^[^\S\r\n]*- ([0-9]+(?:\.[a-z]+)?)\. [^\r\n]*')) {
        if ($line.Value.Contains($Path)) { $line.Groups[1].Value }
    }
}
function Get-GitNullRecords([string]$Root, [string[]]$Arguments) {
    $output = @(Invoke-Git $Root $Arguments) -join "`n"
    return @($output -split "`0" | Where-Object { $_ -ne '' })
}
function Invoke-LaunchCheck([string]$Name) {
    $trees = @(Invoke-Git $PSScriptRoot @('worktree', 'list', '--porcelain'))
    if (-not $trees.Count -or $trees[0] -notmatch '^worktree (.+)$') { throw 'cannot locate main checkout' }
    $root = $Matches[1]
    if (((Invoke-Git $root @('branch', '--show-current')) -join '') -cne 'dev') { throw 'main checkout must be on dev' }
    $card = Join-Path $root ".coord/tasks/$Name.md"
    if (-not (Test-Path -LiteralPath $card -PathType Leaf)) { throw 'card not found' }
    $text = [IO.File]::ReadAllText($card)
    if (-not (Get-LaunchSection $text 'Plan').Success) { throw 'missing Plan section' }
    $errors = @(Get-FileErrors $text)
    if ($errors.Count) { throw ($errors -join '; ') }
    $filesSection = Get-LaunchSection $text 'Files'
    $edits = @([regex]::Matches($filesSection.Groups[1].Value, '(?m)^[^\S\r\n]*- `([^`]+)`[^\S\r\n]*$') | ForEach-Object { $_.Groups[1].Value })
    if (-not $edits.Count) { throw 'invalid Files: no paths' }
    $planned = [regex]::Match($text, '(?m)^Planned on:[^\S\r\n]*`?([0-9a-f]{40})`?[^\S\r\n]*$').Groups[1].Value
    if (-not $planned) { throw 'Planned on missing or not an ancestor of dev; redo Findings' }
    & git --no-optional-locks -C $root merge-base --is-ancestor $planned dev 2>$null
    if ($LASTEXITCODE -eq 1) { throw 'Planned on missing or not an ancestor of dev; redo Findings' }
    if ($LASTEXITCODE -ne 0) { throw 'git merge-base failed; redo Findings' }
    $tracked = @(Get-GitNullRecords $root @('ls-tree', '-r', '--name-only', '-z', $planned)) + @(Get-GitNullRecords $root @('ls-tree', '-r', '--name-only', '-z', 'dev'))
    $sources = @(Get-LaunchSources $text $tracked $edits)
    Write-Host 'relies on:'
    foreach ($source in $sources) { Write-Host "  $source" }
    Write-Host 'not watched: sources named in words, folders, logs and reports'
    $watched = @($edits) + @($sources)
    $paths = @{}
    $diff = @(Get-GitNullRecords $root (@('-c', 'core.quotePath=false', 'diff', '--no-renames', '--name-status', '-z', $planned, 'dev', '--') + $watched))
    for ($i = 0; $i -lt $diff.Count; $i += 2) {
        if ($i + 1 -ge $diff.Count) { throw 'invalid git diff output' }
        $paths[$diff[$i + 1]] = @{ Dev = $diff[$i]; Work = '' }
    }
    $status = @(Get-GitNullRecords $root (@('-c', 'core.quotePath=false', 'status', '--porcelain=v1', '-z', '--no-renames', '--untracked-files=all', '--ignored=matching', '--') + $watched))
    foreach ($entry in $status) {
        if ($entry.Length -lt 4) { throw 'invalid git status output' }
        $path = $entry.Substring(3).TrimEnd('/')
        if (-not $paths.ContainsKey($path)) { $paths[$path] = @{ Dev = ''; Work = '' } }
        $paths[$path].Work = $entry.Substring(0, 2)
    }
    foreach ($path in @($paths.Keys | Sort-Object)) {
        $kind = if (@($edits | Where-Object { $path -ceq $_ -or $path.StartsWith("$_/", [StringComparison]::Ordinal) }).Count) { 'edits' } else { 'relies on' }
        $change = $paths[$path]
        Write-Host "${path} (${kind}):"
        if ($change.Dev) {
            Write-Host "  dev: $($change.Dev)"
            $subjects = @(Invoke-Git $root @('log', '--first-parent', '--diff-merges=first-parent', '--format=%s', "$planned..dev", '--', $path))
            foreach ($subject in $subjects) { Write-Host "  commit: $subject" }
        }
        if ($change.Work) { Write-Host "  working tree: $($change.Work) (not committed)" }
        $numbers = @(Get-LaunchAfter $text $path)
        if ($numbers.Count) { Write-Host "  After: $($numbers -join ', ')" }
        else { Write-Host '  no After line names it: reread the whole plan' }
    }
    if ($paths.Count) { Write-Host "LAUNCH CHECK: $($paths.Count) changed" }
    else { Write-Host 'LAUNCH CHECK: nothing changed' }
}

if ($Launch -and @($PSBoundParameters.Keys | Where-Object { $_ -notin @('Task', 'Launch') }).Count) {
    Write-Host 'APPROVE: FAIL (-Launch can only be used with -Task)'
    exit 1
}
if ($ParserSelfTest) {
    $launchFixture = "## Request`n``docs/planning.md:12-15`` ``docs/loop.md:bad`` ``docs/planning.md extra`` ``.coord/reports/ignored.md```n## Findings`n``docs/decisions.md`` `n## Plan`n- **After:** example`n  - 1. Edit docs/planning.md`n- **Next:** x`n  - 2. docs/decisions.md`n## Check`n``docs/glossary.md```n"
    $fixtureSources = @(Get-LaunchSources $launchFixture @('docs/planning.md','docs/loop.md','docs/decisions.md','docs/glossary.md','.coord/reports/ignored.md') @())
    if (($fixtureSources -join ',') -cne 'docs/decisions.md,docs/planning.md') { throw 'launch sources fixture failed' }
    if ((@(Get-LaunchAfter $launchFixture 'docs/planning.md') -join ',') -cne '1' -or @(Get-LaunchAfter $launchFixture 'docs/decisions.md').Count) { throw 'launch After section fixture failed' }
    # Allow-list regressions: each malformed line must be refused.
    foreach ($path in @('C:/.claude/settings.json', '/.claude/settings.json', './.claude/settings.json', '../.claude/settings.json', 'foo/.claude/settings.json', 'foo//bar', 'foo/*.ps1', 'foo bar')) {
        if (-not @(Get-FileErrors "## Files`nCodex:`n- ``$path```n").Count) { throw "invalid path allowed: $path" }
    }
    foreach ($bad in @('  - **Unnumbered**', '- **Unnumbered**', '  2. uncited', '  * x', '  - x', '  continuation', '  - 2. uncited')) {
        $case = "## Plan`n- **After:** example`n  - 1. covered`n$bad`n- **Next:** x`n## Steps`n| 1 | A | 1 | terra:medium | After 1: work | PASS |`n"
        if (-not @(Get-UncoveredAfter $case -RequireNumbered).Count) { throw "invalid After allowed: $bad" }
    }
    foreach ($label in @('- **Next:** x', '- **Next**: x')) {
        $case = "## Plan`n- **After:** example`n  - 1. covered`n$label`n  unnumbered content outside After`n## Steps`n| 1 | A | 1 | terra:medium | After 1: work | PASS |`n"
        if (@(Get-UncoveredAfter $case -RequireNumbered).Count) { throw "real label did not end After: $label" }
    }
    $regressions = @()
    foreach ($path in @('.\.claude\settings.json', 'foo/../.claude/settings.json')) {
        $case = "## Files`nCodex:`n- ``$path```n## Steps`n"
        if (-not @(Get-FileErrors $case).Count) { $regressions += "noncanonical path allowed: $path" }
    }
    $unnumbered = @'
## Plan
- **After:** example
  - 1. Covered
  - Unnumbered uncovered
## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 1: work | PASS |
'@
    if (-not @(Get-UncoveredAfter $unnumbered -RequireNumbered).Count) { $regressions += 'unnumbered After allowed' }
    if (-not (@(Get-UncoveredAfter ($unnumbered -replace '- Unnumbered uncovered', '* 2. Uncited') -RequireNumbered) -match 'Invalid After line')) { $regressions += 'uncited star After allowed' }
    if (@(Get-UncoveredAfter $unnumbered).Count) { $regressions += 'normal approval rejects unnumbered After' }
    if ($regressions.Count) { throw ($regressions -join '; ') }
    if (Test-ReservedRoundId 'Loop1-demo') { throw 'ordinary item ID refused' }
    if (-not (Test-ReservedRoundId 'Loop1-demo-r4')) { throw 'reserved round ending allowed as an item ID' }
    $goodFiles = "## Files`nCodex:`n- ``tools/approve.ps1```nClaude before launch:`n- ``.claude/skills/next-task/SKILL.md```n## Steps`n"
    if (@(Get-FileErrors $goodFiles).Count) { throw 'valid Files refused' }
    if (@(Get-FileErrors ($goodFiles -replace 'Claude before launch:', 'Claude before launch (sandbox cannot write `.claude/`):')).Count) { throw 'historical header refused' }
    if (-not (@(Get-FileErrors ($goodFiles -replace 'Claude before launch:', 'Codex:' -replace '\.claude/skills', './.claude/skills')) -match 'Invalid Files line')) { throw 'noncanonical restricted path allowed' }
    if (-not (@(Get-FileErrors ($goodFiles -replace 'Codex:', "Codex:`npath in prose: ``tools/gate.ps1``")) -match 'path in prose')) { throw 'mixed Files not identified' }
    if (-not (@(Get-FileErrors ($goodFiles -replace 'Claude before launch:', 'Other:')) -match 'Invalid Files line|restricted')) { throw 'restricted path allowed' }
    if (Test-PlannedOn '' $PSScriptRoot) { throw 'missing Planned on allowed' }
    if (Test-PlannedOn '0000000000000000000000000000000000000000' $PSScriptRoot) { throw 'invalid Planned on allowed' }
    $head = (& git --no-optional-locks -C $PSScriptRoot rev-parse HEAD)
    & git --no-optional-locks -C $PSScriptRoot merge-base --is-ancestor $head dev 2>$null
    if ($LASTEXITCODE -eq 1 -and (Test-PlannedOn $head $PSScriptRoot)) { throw 'non-ancestor Planned on allowed' }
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
    $template = [IO.File]::ReadAllText((Join-Path $PSScriptRoot '../.coord/templates/item.md')) -replace '<checkable change for 2(?:\.a)?>', 'example change'
    if (@(Get-FileErrors $template).Count -or @(Get-UncoveredAfter $template -RequireNumbered).Count) { throw 'item template example refused' }
    'APPROVE PARSER SELFTEST PASS'
    exit 0
}

try {
    if ($Task -cnotmatch '^[A-Z][A-Za-z0-9]*(-[a-z0-9]+)+$') { throw 'invalid task name' }
    $itemNameOutput = & pwsh -NoProfile -File (Join-Path $PSScriptRoot 'item-id.ps1') check $Task 2>&1
    if ($LASTEXITCODE -ne 0) { throw "item name refused: $(($itemNameOutput -join "`n").Trim())" }
    if ($Launch) { Invoke-LaunchCheck $Task; exit 0 }
    if ($Check) {
        $root = (Invoke-Git $PSScriptRoot @('rev-parse', '--show-toplevel')) -join ''
        $cardPath = Join-Path $root ".coord/tasks/$Task.md"
        if (-not (Test-Path -LiteralPath $cardPath -PathType Leaf)) { throw 'card not found' }
        $text = [IO.File]::ReadAllText($cardPath)
        $errors = @(Get-FileErrors $text) + @(Get-UncoveredAfter $text -RequireNumbered)
        if (-not (Test-StepsRows $text)) { $errors += 'No Steps rows' }
        $planned = [regex]::Match($text, '(?m)^Planned on:\s*`?([0-9a-f]{40})`?\s*$').Groups[1].Value
        if (-not (Test-PlannedOn $planned $root)) { $errors += 'Planned on missing or not an ancestor of dev' }
        if ($errors.Count) { throw ($errors -join '; ') }
        $role = [regex]::Match($text, '(?im)^Role:\s*(quick|terra|worker|director)\b').Groups[1].Value
        $branchPath = [regex]::Match($text, '(?im)^Branch:.*?`(\.claude/worktrees/[^`]+)`').Groups[1].Value
        if (-not $role -or -not $branchPath) { throw 'Missing role or planned worktree' }
        $common = (Invoke-Git $root @('rev-parse', '--path-format=absolute', '--git-common-dir')) -join ''
        $oldWork = $env:CODEX_WORKDIR
        try {
            $env:CODEX_WORKDIR = Join-Path (Split-Path $common -Parent) $branchPath
            & pwsh -NoProfile -File (Join-Path $root '.coord/tools/codex-preview.ps1') preview $role $Task $cardPath
            if ($LASTEXITCODE -ne 0) { throw 'launch preview refused' }
        } finally { $env:CODEX_WORKDIR = $oldWork }
        Write-Host 'APPROVE CHECK: PASS'
        exit 0
    }
    if (-not $Prefix) { throw 'Prefix is required for normal approval' }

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
