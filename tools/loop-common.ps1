# Shared item branch format and activity counts for loop checks.
$loopBranchPattern = '^[A-Za-z][A-Za-z0-9]*/(?<slug>[A-Z][A-Za-z0-9]*(-[a-z0-9]+)+)$'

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
