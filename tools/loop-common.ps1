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

# Read the primary checkout's working list first. The committed copy is the recovery source.
function Get-Directors([string]$ListRoot, [string]$CommittedListPath) {
    if ([string]::IsNullOrWhiteSpace($ListRoot)) {
        $root = Split-Path -Parent $PSScriptRoot
        $common = & git -C $root rev-parse --path-format=absolute --git-common-dir 2>$null
        if ($LASTEXITCODE -ne 0 -or -not $common) { throw 'Cannot locate main checkout directors list.' }
        $ListRoot = Split-Path -Parent $common.Trim()
    }
    $path = Join-Path $ListRoot '.coord/directors.json'
    try {
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw 'Working directors list is missing.' }
        $data = ConvertFrom-Json -InputObject ([IO.File]::ReadAllText($path)) -ErrorAction Stop
        [void](Test-Directors $data)
        return [pscustomobject]@{ Directors = @($data.directors); Degraded = $false; Root = $ListRoot }
    } catch {
        if ($CommittedListPath) {
            if (-not (Test-Path -LiteralPath $CommittedListPath -PathType Leaf)) { throw 'Cannot read committed directors list; fix .coord/directors.json.' }
            $raw = [IO.File]::ReadAllText($CommittedListPath)
        } else {
            $raw = & git -C $ListRoot show 'HEAD:.coord/directors.json' 2>$null
            if ($LASTEXITCODE -ne 0) { throw 'Cannot read committed directors list; fix .coord/directors.json.' }
            $raw = $raw -join "`n"
        }
        $data = ConvertFrom-Json -InputObject $raw -ErrorAction Stop
        [void](Test-Directors $data)
        return [pscustomobject]@{ Directors = @($data.directors); Degraded = $true; Root = $ListRoot }
    }
}

function Test-Directors($Data) {
    if ($null -eq $Data -or $Data.directors -isnot [array]) { throw 'Directors list must contain a directors array.' }
    $rows = @($Data.directors)
    if (-not $rows.Count) { throw 'Empty directors list.' }
    $roles = @{}; $items = @{}
    foreach ($row in $rows) {
        if ($null -eq $row -or -not $row.PSObject.Properties['role'] -or -not $row.PSObject.Properties['number'] -or -not $row.PSObject.Properties['items']) { throw 'Each director needs role, number and items fields.' }
        if ([string]::IsNullOrWhiteSpace([string]$row.role) -or $roles.ContainsKey([string]$row.role)) { throw 'Invalid or duplicate director role.' }
        $roles[[string]$row.role] = $true
        if ($null -ne $row.number -and (($row.number -isnot [int] -and $row.number -isnot [long]) -or $row.number -lt 1)) { throw 'Invalid director number.' }
        if ($null -eq $row.items -or $row.items -isnot [array]) { throw 'Director items must be an array.' }
        foreach ($item in $row.items) {
            if ($item -cnotin @('A', 'D', 'Loop', 'T', 'L') -or $items.ContainsKey([string]$item)) { throw 'Invalid or duplicate director ownership.' }
            $items[[string]$item] = $true
        }
    }
    return $true
}

function Get-DirectorTitle($Row) {
    if ($null -eq $Row.number) { return [string]$Row.role }
    return "$($Row.role) $($Row.number)"
}

function Get-DirectorTitleMatch([string]$Title, $List) {
    foreach ($row in $List.Directors) {
        $role = [regex]::Escape([string]$row.role)
        $pattern = if ($null -eq $row.number) { '^' + $role + '(?:\s+(?<number>\d+))?(?=$|\s|[·])' } else { '^' + $role + '\s+(?<number>\d+)\b' }
        $match = [regex]::Match($Title, $pattern, 'IgnoreCase')
        if (-not $match.Success) { continue }
        $current = if ($null -eq $row.number) { -not $match.Groups['number'].Success } else { $match.Groups['number'].Value -ceq [string]$row.number }
        return [pscustomobject]@{ Row = $row; Matched = $true; Current = $current; Allowed = ($current -or $List.Degraded) }
    }
    [pscustomobject]@{ Row = $null; Matched = $false; Current = $false; Allowed = $false }
}

# Keep a card's session link only when its named director is still current.
function Get-ReadyDirector([string]$Text, [string]$Task, [string]$ListRoot, [string]$CommittedListPath) {
    $director = [regex]::Match($Text, '(?im)^Director:[^\S\r\n]*(.+?)[^\S\r\n]*\r?$')
    try { $list = Get-Directors -ListRoot $ListRoot -CommittedListPath $CommittedListPath }
    catch {
        $raw = if ($director.Success) { $director.Groups[1].Value.Trim() } else { '' }
        $title = $raw; $id = ''
        $idMatch = [regex]::Match($raw, '^(?<title>.*?)\s+(?<id>local_[0-9a-f-]+)$')
        if ($idMatch.Success) { $title = $idMatch.Groups['title'].Value.Trim(); $id = $idMatch.Groups['id'].Value }
        return [pscustomobject]@{ Title = $title; Id = $id; Raw = $raw; Fallback = $true; Missing = -not [bool]$raw; Unverified = $true }
    }
    if ($director.Success -and $director.Groups[1].Value -notmatch '<') {
        $value = $director.Groups[1].Value.Trim()
        $id = ''
        $idMatch = [regex]::Match($value, '^(?<title>.*?)\s+(?<id>local_[0-9a-f-]+)$')
        if ($idMatch.Success) { $value = $idMatch.Groups['title'].Value.Trim(); $id = $idMatch.Groups['id'].Value }
        $match = Get-DirectorTitleMatch $value $list
        if ($match.Matched) {
            if ($match.Current) {
                return [pscustomobject]@{ Title = (Get-DirectorTitle $match.Row); Id = $id; Raw = $director.Groups[1].Value.Trim(); Fallback = -not [bool]$id; Missing = $false; Unverified = $false }
            }
            return [pscustomobject]@{ Title = (Get-DirectorTitle $match.Row); Id = ''; Raw = $director.Groups[1].Value.Trim(); Fallback = $true; Missing = $false; Unverified = $false }
        }
    }
    $prefix = if ($Task -match '^(Loop|T|L|A|D)\d') { $Matches[1] } else { '' }
    $owner = @($list.Directors | Where-Object { $_.items -ccontains $prefix } | Select-Object -First 1)
    if ($owner.Count) { return [pscustomobject]@{ Title = (Get-DirectorTitle $owner[0]); Id = ''; Raw = ''; Fallback = $true; Missing = $false; Unverified = $false } }
    [pscustomobject]@{ Title = ''; Id = ''; Raw = ''; Fallback = $true; Missing = $true; Unverified = $false }
}
