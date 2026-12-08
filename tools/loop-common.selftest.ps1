$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'loop-common.ps1')
$root = Join-Path ([IO.Path]::GetTempPath()) ('loop-counts-' + [guid]::NewGuid().ToString('N'))
function Assert($condition, $message) { if (-not $condition) { throw $message } }
function Set-Rows([string[]]$rows) {
    @('## Plan', '| Item | Scope | Tier | Effort | State |', '|---|---|---|---|---|') + $rows | Set-Content (Join-Path $root '.coord/STATUS.md')
}
try {
    New-Item -ItemType Directory -Path (Join-Path $root '.coord/logs') -Force | Out-Null
    $directors = @{ directors = @(
        @{ role = 'Master'; number = 38; items = @('A', 'D') },
        @{ role = 'Loop Hub'; number = 37; items = @('Loop', 'T', 'L') },
        @{ role = 'Roadmap Hub'; number = 32; items = @() },
        @{ role = 'PStack Manager'; number = $null; items = @() }
    ) }
    $directorsPath = Join-Path $root '.coord/directors.json'
    $committedPath = Join-Path $root 'committed-directors.json'
    $directors | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $directorsPath -Encoding utf8
    $directors | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $committedPath -Encoding utf8
    $list = Get-Directors -ListRoot $root -CommittedListPath $committedPath
    Assert (-not $list.Degraded -and $list.Directors.Count -eq 4) 'working directors list'
    Assert ((Get-DirectorTitleMatch 'Loop Hub 37' $list).Current) 'current numbered role title'
    Assert (-not (Get-DirectorTitleMatch 'Loop Hub notes' $list).Matched) 'numbered role requires a number'
    Assert ((Get-DirectorTitleMatch 'PStack Manager' $list).Current) 'unnumbered role matches by name'
    Assert (-not (Get-DirectorTitleMatch 'PStack Manager 99' $list).Current) 'unnumbered role rejects a numbered title'
    Remove-Item -LiteralPath $directorsPath
    $degradedList = Get-Directors -ListRoot $root -CommittedListPath $committedPath
    Assert ($degradedList.Degraded -and -not (Get-DirectorTitleMatch 'Loop Hub notes' $degradedList).Matched) 'degraded list still requires numbered role title'
    Assert ((Get-DirectorTitleMatch 'Loop Hub 999' $degradedList).Allowed) 'degraded list accepts any numbered role title'
    $directors | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $directorsPath -Encoding utf8
    try {
        Test-Directors ([pscustomobject]@{ directors = @([pscustomobject]@{ role = 'Missing fields'; number = 1 }) }) | Out-Null
        throw 'director list validator accepted a missing items field'
    } catch { Assert ($_.Exception.Message -match 'needs role, number and items') 'director list schema validation' }
    $card = "## Request`nfilled`n## Plan`nfilled`n## Go`nfilled`n## Check`nfilled`n## Hand test`nfilled`n"
    Assert (@(Get-CardSectionProblems $card).Count -eq 0) 'filled card'
    Assert (@(Get-CardSectionProblems ($card -replace '## Plan\nfilled', '## Plan`n<missing>')).Count -eq 1) 'unfilled card'
    Assert (@(Get-CardSectionProblems ($card -replace '## Check\nfilled', "## Check`nask the user")).Count -eq 1) 'open question'
    $director = Get-ReadyDirector 'Director: Loop Hub 37 local_abc123' 'A1-test' $root $committedPath
    Assert ($director.Title -eq 'Loop Hub 37' -and $director.Id -eq 'local_abc123' -and -not $director.Fallback) 'current card director wins over prefix owner'
    $director = Get-ReadyDirector 'Director: Loop Hub 37' 'Loop1-test' $root $committedPath
    Assert ($director.Title -eq 'Loop Hub 37' -and $director.Id -eq '' -and $director.Fallback) 'title-only current director fallback'
    $director = Get-ReadyDirector 'Director: Loop Hub 6 local_abc123' 'A1-test' $root $committedPath
    Assert ($director.Title -eq 'Loop Hub 37' -and $director.Id -eq '' -and $director.Fallback) 'stale card director resolves its role and drops session id'
    $director = Get-ReadyDirector 'Parent: Example Parent' 'A1-test' $root $committedPath
    Assert ($director.Title -eq 'Master 38' -and $director.Fallback) 'parent falls back to prefix owner'
    Assert ((Get-ReadyDirector '' 'A1-test' $root $committedPath).Title -eq 'Master 38') 'director prefix fallback'
    Assert ((Get-ReadyDirector '' 'Other1-test' $root $committedPath).Missing) 'ownerless prefix is reported as missing'
    Write-HookError 'test.ps1' "failure`nline" $root
    Assert ((Get-Content (Join-Path $root 'build/hook-errors.log') -Raw) -match 'test\.ps1\tfailure line') 'hook error log'
    $blocked = Join-Path $root 'not-a-directory'; [IO.File]::WriteAllText($blocked, 'x')
    Write-HookError 'test.ps1' 'ignored' $blocked
    Set-Rows @('| A1-one | x | L | L | hand test |', '| A2-two | x | L | L | hand test |', '| A3-three | x | L | L | hand test |', '| A4-four | x | L | L | approved |')
    $c = Get-LoopCounts $root; Assert ($c.Active -eq 0 -and $c.Waiting -eq 4) 'waiting counted as active'
    Set-Rows @('| A1-one | x | L | L | building |', '| A2-two | x | L | L | building |', '| A3-three | x | L | L | building |', '| A4-four | Umbrella: x | L | L | building |')
    $c = Get-LoopCounts $root; Assert ($c.Active -eq 3 -and $c.Active -ge 3) 'cap or umbrella count'
    $c = Get-LoopCounts $root 'A1-one'; Assert ($c.Active -eq 2) 'task exclusion'
    $log = Join-Path $root '.coord/logs/A1-one.terra.log'; Set-Content $log 'running'
    Assert (Test-CodexRunning $root 'A1-one') 'fresh log'
    $stamp = (Get-Item $log).LastWriteTime.ToString('yyyy-MM-ddTHH:mm:ss')
    "tag`t$stamp`tterra`tmodel`tA1-one`texit=0`t1s" | Set-Content (Join-Path $root '.coord/logs/usage.tsv')
    Assert (-not (Test-CodexRunning $root 'A1-one')) 'completed log'
    Remove-Item (Join-Path $root '.coord/logs/usage.tsv'); (Get-Item $log).LastWriteTime = (Get-Date).AddMinutes(-16)
    Assert (-not (Test-CodexRunning $root 'A1-one')) 'stale log'
    Set-Content $log 'running'
    Set-Rows @('| &nbsp;&nbsp;A1-one | Child of A: x | L | L | approved |')
    $c = Get-LoopCounts $root; Assert ($c.Active -eq 1 -and $c.Waiting -eq 0) 'running waiting item'
    Remove-Item $log
    Set-Rows @((1..6 | ForEach-Object { "| A$_-item | x | L | L | hand test |" }))
    $c = Get-LoopCounts $root; Assert ($c.Waiting -eq 6 -and $c.Active -eq 0) 'waiting warning threshold'
    Assert ('feat/A1-x' -cmatch $loopBranchPattern -and 'fix/A1-x' -cmatch $loopBranchPattern -and 'D/D5-x' -cmatch $loopBranchPattern -and 'loop/Loop1-x' -cmatch $loopBranchPattern -and 'x/y' -cnotmatch $loopBranchPattern) 'branch format'
    $old = $env:ANTINOTEPAD_LOOP; $env:ANTINOTEPAD_LOOP = '1'
    try { $output = @(& pwsh -NoProfile -File (Join-Path $PSScriptRoot 'loop-card.ps1') -Root $root) } finally { $env:ANTINOTEPAD_LOOP = $old }
    Assert (($output -join "`n") -match 'WARNING: 6 items waiting on the user\.' -and ($output -join "`n") -notmatch 'items active') 'card waiting warning'
    Set-Rows @((1..4 | ForEach-Object { "| A$_-item | x | L | L | building |" }))
    $env:ANTINOTEPAD_LOOP = '1'
    try { $output = @(& pwsh -NoProfile -File (Join-Path $PSScriptRoot 'loop-card.ps1') -Root $root) } finally { $env:ANTINOTEPAD_LOOP = $old }
    Assert (($output -join "`n") -match 'WARNING: 4 items active \(cap 3\)\.') 'card active warning'
    'LOOP COMMON SELFTEST PASS'
} finally { Remove-Item -LiteralPath $root -Recurse -Force -ErrorAction SilentlyContinue }
