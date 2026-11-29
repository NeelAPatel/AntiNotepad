# Shared item branch format and activity counts for loop checks.
$loopBranchPattern = '^[A-Za-z][A-Za-z0-9]*/(?<slug>[A-Z][A-Za-z0-9]*(-[a-z0-9]+)+)$'

function Write-HookError([string]$Script, [string]$Message, [string]$Root = (Split-Path -Parent $PSScriptRoot)) {
    try {
        $folder = Join-Path $Root 'build'
        [void](New-Item -ItemType Directory -Path $folder -Force)
        [IO.File]::AppendAllText((Join-Path $folder 'hook-errors.log'), "$(Get-Date -Format o)`t$Script`t$($Message -replace '[\r\n\t]+', ' ')`n")
    } catch { }
}

function Test-UnfilledSection([string]$Text) {
    [string]::IsNullOrWhiteSpace($Text) -or
        $Text -match '(?m)^[^\S\r\n]*(?:[-*][^\S\r\n]+)?(?:\*\*[^*\r\n]+:\*\*[^\S\r\n]*)?<[^>\r\n]+>(?=\s|$)'
}

function Get-CardSectionProblems([string]$Text) {
    foreach ($phase in @('Request', 'Plan', 'Approve', 'Check', 'Hand test')) {
        $name = if ($phase -eq 'Approve') { '(?:Approve|Go)' } else { [regex]::Escape($phase) }
        $section = [regex]::Match($Text, "(?ms)^## $name[^\S\r\n]*\r?\n(.*?)(?=^##\s|\z)")
        if (-not $section.Success -or (Test-UnfilledSection $section.Groups[1].Value)) {
            "$phase section missing or unfilled"
        } elseif ($phase -eq 'Check') {
            foreach ($line in $section.Groups[1].Value -split '\r?\n') {
                if ($line -match 'ask the user' -and $line -notmatch 'answered') { 'open ask the user line' }
            }
        }
    }
}

function Test-CodexRunning([string]$Root, [string]$Task) {
    $folder = Join-Path $Root '.coord/logs'
    if (-not (Test-Path -LiteralPath $folder -PathType Container)) { return $false }
    $ledger = Join-Path $folder 'usage.tsv'
    $rows = if (Test-Path -LiteralPath $ledger -PathType Leaf) { @(Get-Content -LiteralPath $ledger) } else { @() }
    foreach ($log in @(Get-ChildItem -LiteralPath $folder -File -Filter "$Task.*.log")) {
        if ($log.Name -cnotmatch ('^' + [regex]::Escape($Task) + '\.([A-Za-z0-9]+)\.log$')) { continue }
        $role = $Matches[1]
        $written = $log.LastWriteTime.AddTicks(-($log.LastWriteTime.Ticks % [TimeSpan]::TicksPerSecond))
        if ($written -lt (Get-Date).AddMinutes(-15)) { continue }
        $finished = $false
        foreach ($row in $rows) {
            $fields = $row -split "`t"
            if ($fields.Count -lt 5 -or $fields[2] -cne $role -or $fields[4] -cne $Task) { continue }
            $time = [datetime]::MinValue
            if ([datetime]::TryParse($fields[1], [ref]$time) -and $time -ge $written) { $finished = $true; break }
        }
        if (-not $finished) { return $true }
    }
    return $false
}

function Get-LoopCounts([string]$Root, [string]$Task = '') {
    $active = 0; $waiting = 0; $inPlan = $false
    $status = Join-Path $Root '.coord/STATUS.md'
    if (Test-Path -LiteralPath $status -PathType Leaf) {
        foreach ($line in Get-Content -LiteralPath $status -Encoding utf8) {
            if ($line -match '^## Plan') { $inPlan = $true; continue }
            if ($inPlan -and $line -match '^## ') { break }
            if (-not $inPlan -or $line -notmatch '^\|' -or $line -match '^\|[\s|:-]+\|\s*$') { continue }
            $c = @($line.Trim().Trim('|').Split('|') | ForEach-Object { $_.Trim() })
            if ($c.Count -lt 5 -or $c[0] -eq 'Item' -or $c[0] -match '^\*\*|^Release marker' -or $c[1] -match '^Umbrella:') { continue }
            $slug = $c[0] -replace '^(?:&nbsp;|\s)+', ''
            if ($slug -cnotmatch '^[A-Z][A-Za-z0-9]*(-[a-z0-9]+)+$' -or $slug -ceq $Task) { continue }
            if ($c[4] -match '^(building|rework r[0-9]+|checking)$' -or (Test-CodexRunning $Root $slug)) { $active++ }
            elseif ($c[4] -match '^(approved|accepted|ask-user|hand test|hand-tested)$') { $waiting++ }
        }
    }
    [pscustomobject]@{ Active = $active; Waiting = $waiting }
}

# Resolve the director named on the card, with a predictable fallback.
function Get-ReadyDirector([string]$Text, [string]$Task) {
    $m = [regex]::Match($Text, '(?m)^Director:[^\S\r\n]*(.+?)[^\S\r\n]+(local_[0-9a-f-]+)[^\S\r\n]*\r?$')
    if ($m.Success -and $m.Groups[1].Value -notmatch '<') {
        return [pscustomobject]@{ Title = $m.Groups[1].Value; Id = $m.Groups[2].Value; Fallback = $false }
    }
    $director = [regex]::Match($Text, '(?im)^Director:[^\S\r\n]*(.+?)[^\S\r\n]*\r?$')
    if ($director.Success -and $director.Groups[1].Value -notmatch '<') {
        return [pscustomobject]@{ Title = $director.Groups[1].Value; Id = ''; Fallback = $true }
    }
    $parent = [regex]::Match($Text, '(?im)^Parent:\s*(.+?)\s*$')
    if ($parent.Success -and $parent.Groups[1].Value -notmatch '<') {
        return [pscustomobject]@{ Title = $parent.Groups[1].Value; Id = ''; Fallback = $true }
    }
    $title = if ($Task -match '^(?:Loop|T|L)\d') { 'Loop Hub 5' } elseif ($Task -match '^(?:A|D)\d') { 'Master 8' } else { 'Roadmap Hub 2' }
    [pscustomobject]@{ Title = $title; Id = ''; Fallback = $true }
}
