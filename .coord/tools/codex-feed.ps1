param(
    [Parameter(Position=0)][ValidateSet('status','result','watch')][string]$Mode,
    [Parameter(Position=1)][string]$Task,
    [Parameter(Position=2)][string]$Role,
    [int]$ExitCode = -1,
    [int]$Failovers = 0,
    [switch]$Timeout,
    [switch]$Sample,
    [int]$SampleSeconds = 30,
    [double]$SilenceMinutes = 10,
    [int]$PollSeconds = 15,
    [int]$MaxPolls = 0,
    [string]$BeforeFile,
    [switch]$SelfTest
)
$ErrorActionPreference = 'Stop'
$script:RepoRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))

function Get-MainRoot {
    param([string]$Root = $script:RepoRoot)
    $common = git -C $Root rev-parse --path-format=absolute --git-common-dir 2>$null
    if ($LASTEXITCODE -eq 0 -and $common) { return [IO.Path]::GetFullPath((Join-Path ([string]$common) '..')) }
    return $Root
}
function Get-LogRoot { Join-Path (Get-MainRoot) '.coord/logs' }
function SharedLines([string]$Path) {
    $stream = $null; $reader = $null; $lines = [Collections.Generic.List[string]]::new()
    try {
        $stream = [IO.File]::Open($Path,[IO.FileMode]::Open,[IO.FileAccess]::Read,[IO.FileShare]::ReadWrite)
        $reader = [IO.StreamReader]::new($stream)
        while (($line = $reader.ReadLine()) -ne $null) { $lines.Add($line) }
    } catch { return @() } finally { if ($reader) { $reader.Dispose() } elseif ($stream) { $stream.Dispose() } }
    return ,$lines.ToArray()
}
function Get-TaskLogs {
    param([string]$TaskName, [string]$RoleName)
    $logs = Get-LogRoot
    if ($RoleName) { $candidate = Join-Path $logs "$TaskName.$RoleName.log"; if (Test-Path -LiteralPath $candidate) { return @($candidate) } }
    return @(Get-ChildItem -LiteralPath $logs -File -Filter "$TaskName.*.log" -ErrorAction SilentlyContinue | Sort-Object LastWriteTimeUtc -Descending | ForEach-Object FullName)
}
function Get-TaskLog {
    param([string]$TaskName, [string]$RoleName)
    $found = @(Get-TaskLogs $TaskName $RoleName)
    if ($found.Count) { return $found[0] }
    return Join-Path (Get-LogRoot) "$TaskName.$(if ($RoleName) { $RoleName } else { 'unknown' }).log"
}
function Get-BriefSteps([string]$Path) {
    $steps = [Collections.Generic.List[object]]::new()
    if ($Path -and (Test-Path -LiteralPath $Path -PathType Leaf)) {
        $text = [IO.File]::ReadAllText($Path)
        $section = [regex]::Match($text, '(?ms)^## Steps\s*\r?\n(.*?)(?=^## |\z)').Groups[1].Value
        foreach ($line in ($section -split '\r?\n')) {
            if ($line -match '^\s*\|\s*[^|]+\|\s*[^|]+\|\s*(\d+)\s*\|\s*([^|]+)\|\s*([^|]+)\|') {
                $n = [int]$Matches[1]
                if ($n -gt 0 -and @($steps | Where-Object number -eq $n).Count -eq 0) {
                    $steps.Add([pscustomobject]@{ number=$n; who=$Matches[2].Trim(); what=$Matches[3].Trim() })
                }
            }
        }
    }
    if (!$steps.Count) { $steps.Add([pscustomobject]@{ number=1; who='main'; what='whole brief' }) }
    return @($steps | Sort-Object number)
}
function Get-EventData {
    param([string]$LogPath)
    $meta = [ordered]@{ task=$Task; role=$Role; brief=''; workdir=''; started=''; run_id=''; ended=''; exit_code=$null; thread_id=''; last_event=$null; current_command=''; command_since=$null; failures=@(); turn_errors=@(); messages=@(); tokens=$null; completed=$false }
    $steps = @(); $stepState = @{}
    if (!(Test-Path -LiteralPath $LogPath -PathType Leaf)) { return [pscustomobject]@{ Meta=$meta; Steps=$steps; StepState=$stepState; Log=$LogPath; LastEvent=$null } }
    foreach ($line in (SharedLines $LogPath)) {
        $event = $null
        try { $event = $line | ConvertFrom-Json -DateKind String -Depth 100 -ErrorAction Stop } catch { continue }
        $kind = [string]$event.type
        if ($kind -eq 'codex_wrapper.start') {
            $meta.run_id = [string]$event.run_id; $meta.brief = [string]$event.brief; $meta.workdir = [string]$event.workdir; $meta.started = [string]$event.started
            if ($event.task) { $meta.task = [string]$event.task }; if ($event.role) { $meta.role = [string]$event.role }
            if ($meta.brief) { $steps = Get-BriefSteps $meta.brief; foreach ($s in $steps) { $stepState[[int]$s.number] = 'todo' } }
            $meta.last_event = [string]$event.started
        } elseif ($kind -eq 'codex_wrapper.exit') {
            $meta.ended = [string]$event.ended; $meta.exit_code = [int]$event.exit_code; $meta.completed = $true
            $meta.last_event = [string]$event.ended
        } else {
            if ($event.timestamp) { $meta.last_event = [string]$event.timestamp } else { $meta.last_event = (Get-Item -LiteralPath $LogPath).LastWriteTimeUtc.ToString('o') }
            if ($kind -eq 'thread.started' -and $event.thread_id) { $meta.thread_id = [string]$event.thread_id }
            if ($kind -eq 'turn.completed') {
                $usage = $event.usage; if (!$usage) { $usage = $event.total_token_usage }; if ($usage) { $meta.tokens = $usage }
            }
            if ($kind -eq 'turn.failed' -or $kind -eq 'turn.error') {
                $err = $event.error; $message = if ($err.message) { [string]$err.message } elseif ($event.message) { [string]$event.message } else { ConvertTo-Json -InputObject $err -Compress -Depth 10 }
                if ($message) { $meta.turn_errors += $message }
            }
            $item = $event.item
            if ($kind -eq 'item.started' -or $kind -eq 'item.updated') {
                if ($item.type -eq 'command_execution') {
                    $meta.current_command = [string]$item.command
                    if (!$meta.current_command) { $meta.current_command = [string]$item.input }
                    $meta.command_since = if ($event.timestamp) { [string]$event.timestamp } else { $null }
                }
            }
            if ($kind -eq 'item.completed' -and $item.type -eq 'command_execution') {
                $cmd = [string]$item.command; if (!$cmd) { $cmd = [string]$item.input }
                $code = [int]$item.exit_code
                if ($code -ne 0) { $meta.failures += [pscustomobject]@{ command=$cmd; exit_code=$code } }
                if (!$meta.current_command -or $meta.current_command -ceq $cmd) { $meta.current_command = ''; $meta.command_since = $null }
            }
            # Progress is trusted only in completed agent_message events, never in raw output text.
            if (($kind -eq 'item.completed' -and $item.type -eq 'agent_message') -or $kind -eq 'agent_message') {
                $message = if ($item.text) { [string]$item.text } else { [string]$event.text }
                if ($message) {
                    $meta.messages += $message
                    if (!$steps.Count) { $steps = Get-BriefSteps $meta.brief; foreach ($s in $steps) { $stepState[[int]$s.number] = 'todo' } }
                    foreach ($marker in [regex]::Matches($message, '\[STEP\s+(\d+)\s+(START|DONE)\]', 'IgnoreCase')) {
                        $num = [int]$marker.Groups[1].Value
                        if ($stepState.ContainsKey($num)) { if ($marker.Groups[2].Value -ieq 'DONE') { $stepState[$num] = 'done' } elseif ($stepState[$num] -ne 'done') { $stepState[$num] = 'started' } }
                    }
                }
            }
        }
    }
    if (!$steps.Count) { $steps = Get-BriefSteps $meta.brief; foreach ($s in $steps) { if (!$stepState.ContainsKey([int]$s.number)) { $stepState[[int]$s.number] = 'todo' } } }
    return [pscustomobject]@{ Meta=$meta; Steps=$steps; StepState=$stepState; Log=$LogPath; LastEvent=$meta.last_event }
}
function Get-UsageLeft([string]$ThreadId) {
    if (!$ThreadId) { return 'unknown' }
    $codexHome = if ($env:CODEX_HOME) { $env:CODEX_HOME } elseif ($env:USERPROFILE) { Join-Path $env:USERPROFILE '.codex' } else { Join-Path $HOME '.codex' }
    $sessions = Join-Path $codexHome 'sessions'
    if (!(Test-Path -LiteralPath $sessions)) { return 'unknown' }
    $files = @(Get-ChildItem -LiteralPath $sessions -File -Filter "rollout-*-$ThreadId.jsonl" -Recurse -ErrorAction SilentlyContinue)
    if (!$files.Count) { return 'unknown' }
    $state = $null
    foreach ($line in (SharedLines ($files | Sort-Object LastWriteTimeUtc -Descending | Select-Object -First 1).FullName)) {
        try { $row = $line | ConvertFrom-Json -DateKind String -Depth 80 -ErrorAction Stop } catch { continue }
        if ($row.type -eq 'event_msg' -and $row.payload.type -eq 'token_count' -and $row.payload.rate_limits) { $state = $row.payload.rate_limits }
        elseif ($row.type -eq 'token_count' -and $row.rate_limits) { $state = $row.rate_limits }
    }
    if (!$state) { return 'unknown' }
    $parts = @()
    foreach ($name in @('primary','secondary')) {
        $window = $state.$name
        if ($window -and $null -ne $window.used_percent) {
            $remaining = [math]::Max(0, [math]::Min(100, 100 - [double]$window.used_percent))
            $label = if ($name -eq 'primary') { '5h' } else { 'weekly' }
            $reset = if ($window.resets_at) { [DateTimeOffset]::FromUnixTimeSeconds([long]$window.resets_at).ToLocalTime().ToString('yyyy-MM-dd HH:mm zzz') } else { 'reset unknown' }
            $parts += ('{0} {1:N0}% left (resets {2})' -f $label,$remaining,$reset)
        }
    }
    if (!$parts.Count) { return 'unknown' }
    return ($parts -join '; ')
}
function Get-ChangedFiles([string]$Workdir, [string]$Snapshot) {
    if (!$Workdir -or !(Test-Path -LiteralPath $Workdir -PathType Container)) { return @() }
    $before = @{}
    if ($Snapshot -and (Test-Path -LiteralPath $Snapshot)) {
        foreach ($row in [IO.File]::ReadAllLines($Snapshot)) {
            if (!$row) { continue }
            $parts = $row -split "`t",2
            $before[$parts[0]] = if ($parts.Count -gt 1) { $parts[1] } else { '' }
        }
    }
    $raw = git -C $Workdir status --porcelain=v1 -uall 2>$null
    if ($LASTEXITCODE -ne 0) { return @() }
    $changed = @()
    foreach ($line in $raw) {
        if ($line.Length -lt 4) { continue }
        $path = $line.Substring(3).Trim('"')
        if ($path -match ' -> ') { $path = ($path -split ' -> ')[-1] }
        $hash = git -C $Workdir hash-object -- $path 2>$null
        if ($LASTEXITCODE -ne 0) { $hash = 'missing' }
        if (!$before.ContainsKey($path) -or $before[$path] -cne [string]$hash) { $changed += $path }
    }
    foreach ($path in $before.Keys) {
        $hash = git -C $Workdir hash-object -- $path 2>$null
        if ($LASTEXITCODE -ne 0) { $hash = 'missing' }
        if ($before[$path] -cne [string]$hash) { $changed += $path }
    }
    return @($changed | Sort-Object -Unique)
}
function One-Line([string]$value, [int]$limit = 160) {
    $value = [regex]::Replace($value, '\s+', ' ').Trim()
    if ($value.Length -gt $limit) { return $value.Substring(0, $limit - 3) + '...' }
    return $value
}
function Write-Status($data) {
    $when = if ($data.LastEvent) { try { [DateTimeOffset]::Parse($data.LastEvent) } catch { (Get-Item -LiteralPath $data.Log -ErrorAction SilentlyContinue).LastWriteTimeUtc } } else { (Get-Item -LiteralPath $data.Log -ErrorAction SilentlyContinue).LastWriteTimeUtc }
    $age = if ($when) { [math]::Max(0, (([DateTimeOffset]::Now - [DateTimeOffset]$when).TotalMinutes)) } else { 0 }
    Write-Output "Status: $($data.Meta.task) / $($data.Meta.role); thread $($data.Meta.thread_id)"
    Write-Output "| Step | Who | Work | State |`n|---:|---|---|---|"
    foreach ($step in $data.Steps) {
        $state = $data.StepState[[int]$step.number]; $mark = switch ($state) { 'done' { 'x' } 'started' { '>' } default { ' ' } }
        Write-Output "| $mark $($step.number) | $($step.who) | $($step.what) | $state |"
    }
    $command = if ($data.Meta.current_command) { One-Line $data.Meta.current_command } else { 'none' }
    Write-Output ('Current command: {0}; last event: {1:N1} min ago' -f $command,$age)
    # Without this an ended run reads as halted, because its last event only gets older.
    if ($data.Meta.completed) { Write-Output ('Run: ended {0:N1} min ago, exit {1} (the result has the verdict)' -f $age,$data.Meta.exit_code) }
    else { Write-Output 'Run: no end recorded yet (still running, or killed without writing one)' }
}
function Write-ResultCore([string]$LogPath) {
    $data = Get-EventData $LogPath
    if ($ExitCode -ge 0) { $data.Meta.exit_code = $ExitCode; $data.Meta.completed = $true }
    $rc = $data.Meta.exit_code
    $feedKnown = [bool]$data.Meta.started
    $unticked = @($data.Steps | Where-Object { $data.StepState[[int]$_.number] -ne 'done' })
    if ($Timeout -or $rc -eq 124) { $verdict = 'timeout' } elseif ($null -ne $rc -and $rc -ne 0) { $verdict = 'failed' } elseif ($rc -eq 0 -and $feedKnown -and !$unticked.Count) { $verdict = 'finished' } else { $verdict = 'incomplete' }
    $start = $null; $end = [DateTimeOffset]::Now
    try { if ($data.Meta.started) { $start = [DateTimeOffset]::Parse($data.Meta.started) } } catch {}
    try { if ($data.Meta.ended) { $end = [DateTimeOffset]::Parse($data.Meta.ended) } } catch {}
    $duration = if ($start) { '{0:N1} min' -f ($end - $start).TotalMinutes } else { 'unknown' }
    Write-Output "Verdict: $verdict (exit $(if ($null -eq $rc) { 'unknown' } else { $rc }))"
    if (!$feedKnown) { Write-Output 'Unticked steps: unknown (no feed)' } elseif ($unticked.Count) { Write-Output ('Unticked steps: ' + (($unticked | ForEach-Object { "$($_.number) $($_.what)" }) -join '; ')) } else { Write-Output 'Unticked steps: none' }
    $failures = @($data.Meta.failures | Group-Object { "$($_.command) [exit $($_.exit_code)]" } | ForEach-Object { "$($_.Name) x$($_.Count)" })
    Write-Output ('Failed commands: ' + $(if ($failures.Count) { $failures -join '; ' } else { 'none' }))
    $files = @(Get-ChangedFiles $data.Meta.workdir $BeforeFile)
    Write-Output ('Files changed: ' + $(if ($files.Count) { $files -join ', ' } else { 'none detected' }))
    $last = if ($data.Meta.messages.Count) { [string]$data.Meta.messages[-1] } else { '' }
    $questions = @([regex]::Matches($last, '(?m)^.*\?\s*$') | ForEach-Object { $_.Value.Trim() } | Select-Object -Last 5)
    Write-Output ('Open questions: ' + $(if ($questions.Count) { $questions -join ' | ' } else { 'none detected' }))
    Write-Output "Time: $duration; failovers: $Failovers; tokens: $(if ($data.Meta.tokens) { ConvertTo-Json -InputObject $data.Meta.tokens -Compress -Depth 8 } else { 'unknown' })"
    Write-Output ('Codex usage left: ' + (Get-UsageLeft ([string]$data.Meta.thread_id)))
}
function Write-Result([string]$LogPath) {
    $data = Get-EventData $LogPath
    if ($data.Meta.completed) { Remove-WatchState $data }
    @(Write-ResultCore $LogPath) | Select-Object -First 39 | ForEach-Object { One-Line ([string]$_) 2000 }
}
function Get-WatchStatePath($data) {
    $identity = "$($data.Log)|$($data.Meta.started)|$($data.Meta.run_id)"
    $key = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($identity)))
    return Join-Path (Get-LogRoot) ".watch-$key.json"
}
function Remove-WatchState($data) {
    Remove-Item -LiteralPath (Get-WatchStatePath $data) -Force -ErrorAction SilentlyContinue
}
function Watch-Run([string]$LogPath) {
    $poll = 0; $selected = $null; $initial = @{}; $graceUntil = [DateTimeOffset]::UtcNow.AddSeconds(5)
    # A completed log present at startup belongs to a previous launch. Wait for a rewrite.
    foreach ($path in @(Get-TaskLogs $Task $Role)) {
        $d = Get-EventData $path
        if ($d.Meta.completed) { Remove-WatchState $d; $initial[$path] = (Get-Item -LiteralPath $path).LastWriteTimeUtc.Ticks }
    }
    while ($true) {
        $poll++
        $active = $false
        $candidates = @(Get-TaskLogs $Task $Role)
        foreach ($path in $candidates) {
            $stamp = (Get-Item -LiteralPath $path).LastWriteTimeUtc.Ticks
            if ($initial.ContainsKey($path) -and $initial[$path] -eq $stamp) { continue }
            $candidate = Get-EventData $path
            if (!$candidate.Meta.started) { continue }
            $selected = $candidate; break
        }
        if ($selected) {
            $data = $selected
            if ($data.Meta.completed) {
                Remove-WatchState $data
                $initial[$data.Log] = (Get-Item -LiteralPath $data.Log).LastWriteTimeUtc.Ticks
                $graceUntil = [DateTimeOffset]::UtcNow.AddSeconds(5)
                $selected = $null
                continue
            }
            $active = $true
            $statePath = Get-WatchStatePath $data
            $seen = @{}
            if (Test-Path -LiteralPath $statePath) {
                try { $saved = Get-Content -LiteralPath $statePath -Raw | ConvertFrom-Json; foreach ($v in $saved.seen) { $seen[[string]$v] = $true } } catch {}
            }
            $alert = $null; $alertKey = $null
            foreach ($group in @($data.Meta.failures | Group-Object { "$($_.command)`n$($_.exit_code)" } | Where-Object Count -ge 2)) {
                $f = $group.Group[0]; $id = 'command:' + $group.Name
                if (!$seen.ContainsKey($id)) { $alertKey=$id; $alert="ALERT: repeated command failure: $(One-Line $f.command) (exit $($f.exit_code)); run continues."; break }
            }
            if (!$alert) {
                foreach ($group in @($data.Meta.turn_errors | Group-Object | Where-Object Count -ge 2)) {
                    $id = 'turn:' + $group.Name
                    if (!$seen.ContainsKey($id)) { $alertKey=$id; $alert="ALERT: repeated turn error: $(One-Line $group.Name); run continues."; break }
                }
            }
            if (!$alert -and $data.Meta.last_event) {
                try { $age = ([DateTimeOffset]::UtcNow - [DateTimeOffset]::Parse($data.Meta.last_event)).TotalMinutes } catch { $age = 0 }
                $id = 'silence:' + (Get-Item -LiteralPath $data.Log).LastWriteTimeUtc.Ticks
                if ($age -gt $SilenceMinutes -and !$seen.ContainsKey($id)) {
                    $cmd = if ($data.Meta.current_command) { One-Line $data.Meta.current_command } else { 'no command reported' }
                    $alertKey=$id; $alert=('ALERT: silent for {0:N1} min; current command: {1}; run continues.' -f $age,$cmd)
                }
            }
            if ($alert) {
                $seen[$alertKey] = $true
                @{ seen=@($seen.Keys) } | ConvertTo-Json -Depth 5 -Compress | Set-Content -LiteralPath $statePath -Encoding utf8
                Write-Output (One-Line $alert 400); return
            }
            $selected = $null
        }
        if (!$active -and $initial.Count -gt 0 -and [DateTimeOffset]::UtcNow -ge $graceUntil) { return }
        if ($MaxPolls -gt 0 -and $poll -ge $MaxPolls) { return }
        $delay = [math]::Max(1, $PollSeconds)
        if (!$active -and $initial.Count -gt 0) { $delay = [math]::Min($delay, 1) }
        Start-Sleep -Seconds $delay
    }
}

if ($SelfTest) {
    $oldRoot = $script:RepoRoot; $oldTask = $Task; $oldRole = $Role; $oldHome = $env:CODEX_HOME
    $oldExitCode = $ExitCode
    $test = Join-Path ([IO.Path]::GetTempPath()) ('codex-feed-' + [guid]::NewGuid().ToString('N'))
    try {
        $script:RepoRoot = $test; $Task = 'Loop44b-feed-fixture'; $Role = 'quick'
        $logDir = Join-Path $test '.coord/logs'; $fixtureDir = Join-Path $test '.coord/fixtures'; $sessionDir=Join-Path $test '.codex/sessions'; New-Item -ItemType Directory -Force $logDir,$fixtureDir,$sessionDir | Out-Null
        git -C $test init -q
        if ($LASTEXITCODE -ne 0) { throw 'Could not initialize the isolated fixture repository.' }
        $changedPath = Join-Path $test 'already-dirty.txt'; [IO.File]::WriteAllText($changedPath,'before run')
        $changedHash = [string](git -C $test hash-object -- $changedPath)
        $snapshot = Join-Path $fixtureDir 'before.tsv'; [IO.File]::WriteAllText($snapshot,"already-dirty.txt`t$changedHash")
        [IO.File]::WriteAllText($changedPath,'changed during run')
        if (@(Get-ChangedFiles $test $snapshot) -notcontains 'already-dirty.txt') { throw 'Changed-file result missed a file that was already dirty.' }
        git -C $test -c user.name=Fixture -c user.email=fixture@example.test add already-dirty.txt
        git -C $test -c user.name=Fixture -c user.email=fixture@example.test commit -qm fixture
        [IO.File]::WriteAllText($changedPath,'dirty before run')
        $changedHash = [string](git -C $test hash-object -- $changedPath)
        [IO.File]::WriteAllText($snapshot,"already-dirty.txt`t$changedHash")
        [IO.File]::WriteAllText($changedPath,'changed during run')
        if (@(Get-ChangedFiles $test $snapshot) -notcontains 'already-dirty.txt') { throw 'Restored tracked file was missed.' }
        $session = @{ type='event_msg'; timestamp=[DateTimeOffset]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ssZ'); payload=@{ type='token_count'; rate_limits=@{ primary=@{ used_percent=20; resets_at=[DateTimeOffset]::Now.AddHours(2).ToUnixTimeSeconds() }; secondary=@{ used_percent=35; resets_at=[DateTimeOffset]::Now.AddDays(3).ToUnixTimeSeconds() } } } }
        [IO.File]::WriteAllText((Join-Path $sessionDir 'rollout-2026-01-01T00-00-00-fixture-thread.jsonl'),(ConvertTo-Json -InputObject $session -Compress -Depth 20))
        $env:CODEX_HOME = Join-Path $test '.codex'
        $brief = Join-Path $fixtureDir 'brief.md'
        [IO.File]::WriteAllText($brief, "## Steps`n| Set | Part | Step | Who | What | Done when |`n|---|---|---|---|---|---|`n| 1 | A | 1 | main | alpha | first |`n| 1 | A | 2 | main | beta | second |`n")
        $log = Join-Path $logDir "$Task.$Role.log"
        $now = [DateTimeOffset]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ssZ')
        $rows = @(
            @{type='codex_wrapper.start';task=$Task;role=$Role;brief=$brief;workdir=$test;started=$now},
            @{type='thread.started';thread_id='fixture-thread'},
            @{type='item.started';item=@{type='command_execution';command='dotnet test'}},
            @{type='item.completed';item=@{type='agent_message';text='[STEP 1 START] alpha [STEP 1 DONE] [STEP 2 START]'}},
            @{type='item.completed';item=@{type='command_execution';command='dotnet test';exit_code=1}},
            @{type='item.completed';item=@{type='command_execution';command='dotnet test';exit_code=1}},
            @{type='item.completed';item=@{type='error';message='Warning only; not a turn error'}},
            @{type='item.completed';item=@{type='agent_message';text='Should I continue?'}},
            @{type='codex_wrapper.exit';ended=$now;exit_code=1}
        )
        [IO.File]::WriteAllLines($log, @($rows | ForEach-Object { ConvertTo-Json -InputObject $_ -Compress -Depth 20 }))
        $parsed = Get-EventData $log
        if ($parsed.StepState[1] -ne 'done' -or $parsed.StepState[2] -ne 'started' -or $parsed.Meta.failures.Count -ne 2 -or $parsed.Meta.thread_id -ne 'fixture-thread') { throw 'Feed parsing, marker trust, or status state failed.' }
        $status = @(Write-Status $parsed) -join "`n"
        if ($status -notmatch 'alpha' -or $status -notmatch 'Current command') { throw 'Status table/current command missing.' }
        if ($status -notmatch '\| x 1 \|' -or $status -notmatch '\| > 2 \|' -or $status -match '[^\x00-\x7f]') { throw 'Status marks must survive ASCII output.' }
        if ($status -notmatch '(?m)^Run: ended \d+\.\d min ago, exit 1\b') { throw 'Status of an ended run does not say it ended.' }
        $parsed.Meta.completed = $false
        if ((@(Write-Status $parsed) -join "`n") -notmatch '(?m)^Run: no end recorded yet') { throw 'Status of an open run claims an end.' }
        $result = @(Write-Result $log) -join "`n"
        if ($result -notmatch 'Verdict: failed' -or $result -notmatch 'Unticked steps: 2 beta' -or $result -notmatch 'Should I continue\?' -or $result -notmatch 'Codex usage left: 5h 80% left' -or $result -notmatch 'weekly 65% left') { throw 'Result fields or remaining-usage conversion missing.' }
        $ExitCode = 0; $incomplete = @(Write-Result $log) -join "`n"
        if ($incomplete -notmatch 'Verdict: incomplete' -or $incomplete -notmatch 'Unticked steps: 2 beta') { throw 'Exit zero with unticked steps was not reported as incomplete.' }
        $missing = @(Write-Result (Join-Path $logDir 'missing.log')) -join "`n"
        if ($missing -notmatch 'Verdict: incomplete' -or $missing -notmatch 'Unticked steps: unknown') { throw 'Missing feed reported as finished or known.' }
        $watchLog = Join-Path $logDir 'Loop44b-feed-watch.quick.log'
        $watchRows = @($rows | Select-Object -First 8 | ForEach-Object { ConvertTo-Json -InputObject $_ -Compress -Depth 20 })
        [IO.File]::WriteAllLines($watchLog, $watchRows)
        $Task='Loop44b-feed-watch'; $alert = @(Watch-Run $watchLog) -join "`n"
        if ($alert -notmatch '^ALERT: repeated command failure:' -or $alert -notmatch 'run continues') { throw 'Repeated command alert failed.' }
        $turnErrorLog = Join-Path $logDir 'Loop44b-feed-turn-error.quick.log'
        $turnErrorRows = @(
            @{type='codex_wrapper.start';task='Loop44b-feed-turn-error';role='quick';brief=$brief;workdir=$test;started=$now},
            @{type='turn.failed';error=@{message='same turn failure'}},
            @{type='turn.failed';error=@{message='same turn failure'}}
        ) | ForEach-Object { ConvertTo-Json -InputObject $_ -Compress -Depth 20 }
        [IO.File]::WriteAllLines($turnErrorLog, @($turnErrorRows)); $Task='Loop44b-feed-turn-error'
        $turnAlert = @(Watch-Run $turnErrorLog) -join "`n"
        if ($turnAlert -notmatch '^ALERT: repeated turn error: same turn failure; run continues\.') { throw 'Repeated turn-error alert failed.' }
        $warningLog = Join-Path $logDir 'Loop44b-feed-warning.quick.log'
        $warningRows = @(
            @{type='codex_wrapper.start';task='Loop44b-feed-warning';role='quick';brief=$brief;workdir=$test;started=$now},
            @{type='item.completed';item=@{type='error';message='sandbox warning'}},
            @{type='agent_message';text='The output says sandbox warning twice: sandbox warning'}
        ) | ForEach-Object { ConvertTo-Json -InputObject $_ -Compress -Depth 20 }
        [IO.File]::WriteAllLines($warningLog, @($warningRows)); $Task='Loop44b-feed-warning'; $Role='quick'
        $MaxPolls = 1; $PollSeconds = 1
        $quiet = @(Watch-Run $warningLog) -join "`n"
        if ($quiet -match 'ALERT:') { throw 'Warnings/output text caused a false alert.' }
        $stale = Join-Path $logDir 'Loop44b-feed-silence.quick.log'
        $old = [DateTimeOffset]::UtcNow.AddMinutes(-12).ToString('yyyy-MM-ddTHH:mm:ssZ')
        [IO.File]::WriteAllLines($stale, @(
            (ConvertTo-Json -InputObject @{type='codex_wrapper.start';task='Loop44b-feed-silence';role='quick';brief=$brief;workdir=$test;started=$old} -Compress),
            (ConvertTo-Json -InputObject @{type='item.started';item=@{type='command_execution';command='sleep 20'}} -Compress -Depth 10)
        ))
        (Get-Item $stale).LastWriteTimeUtc = [datetime]::UtcNow.AddMinutes(-12)
        $Task='Loop44b-feed-silence'; $silence = @(Watch-Run $stale)
        if (($silence -join "`n") -notmatch '^ALERT: silent .*current command: sleep 20; run continues\.') { throw 'Silence alert/current command failed.' }
        # Regression checks use timestamp-free feed events and real rollout names.
        if ($parsed.Meta.command_since) { throw 'A timestamp-free command was given an invented start time.' }
        $durationStart = [DateTimeOffset]::UtcNow.AddMinutes(-20).ToString('yyyy-MM-ddTHH:mm:ssZ')
        $durationEnd = [DateTimeOffset]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ssZ')
        $durationLog = Join-Path $logDir 'duration.log'
        [IO.File]::WriteAllLines($durationLog, @(
            (ConvertTo-Json -Compress @{type='codex_wrapper.start';started=$durationStart}),
            (ConvertTo-Json -Compress @{type='codex_wrapper.exit';ended=$durationEnd;exit_code=0})
        ))
        if ((@(Write-Result $durationLog) -join "`n") -notmatch 'Time: 20[.,]0 min') { throw 'UTC duration is wrong.' }
        [IO.File]::WriteAllText($durationLog, (ConvertTo-Json -Compress @{type='codex_wrapper.start';started=$durationStart}))
        $ExitCode = -1
        if ((@(Write-Result $durationLog) -join "`n") -notmatch 'Time: 20[.,][01] min') { throw 'UTC running duration is wrong.' }
        $Task='Loop44b-feed-silence'; $Role='quick'
        if (@(Watch-Run $stale).Count) { throw 'Restart repeated an already reported silence.' }
        Add-Content -LiteralPath $stale -Value '{"type":"thread.started","thread_id":"new"}'
        (Get-Item $stale).LastWriteTimeUtc = [datetime]::UtcNow.AddMinutes(-11)
        if ((@(Watch-Run $stale) -join '') -notmatch '^ALERT: silent') { throw 'A later silent stretch was missed.' }
        $Task='Loop44b-feed-watch'
        if (@(Watch-Run $watchLog).Count) { throw 'Restart repeated an already reported failure.' }
        Add-Content -LiteralPath $watchLog -Value @(
            (ConvertTo-Json -Compress -Depth 10 @{type='item.completed';item=@{type='command_execution';command="other`ncommand";exit_code=2}}),
            (ConvertTo-Json -Compress -Depth 10 @{type='item.completed';item=@{type='command_execution';command="other`ncommand";exit_code=2}})
        )
        $nextAlert = @(Watch-Run $watchLog) -join "`n"
        if ($nextAlert -notmatch '^ALERT: repeated command failure: other command' -or $nextAlert.Contains("`n")) { throw 'New distinct failure or single-line alert failed.' }
        $Task='Loop44b-feed-current'; $oldLog=Join-Path $logDir "$Task.terra.log"; $newLog=Join-Path $logDir "$Task.worker.log"
        [IO.File]::WriteAllLines($oldLog, @((ConvertTo-Json -Compress @{type='codex_wrapper.start';started=$durationStart}), (ConvertTo-Json -Compress @{type='codex_wrapper.exit';ended=$durationEnd;exit_code=0})))
        [IO.File]::WriteAllLines($newLog, @((ConvertTo-Json -Compress @{type='codex_wrapper.start';started=$durationEnd}), (ConvertTo-Json -Compress -Depth 10 @{type='item.started';item=@{type='command_execution';command=('x' * 200 + "`nline")}})))
        (Get-Item $newLog).LastWriteTimeUtc=[datetime]::UtcNow.AddMinutes(-12)
        $Role=''; $current = @(Watch-Run $newLog) -join "`n"
        if ($current -notmatch '^ALERT: silent' -or $current.Contains("`n") -or $current.Length -gt 250) { throw 'Old completed role hid the current run or command was not shortened.' }
        $currentStatus = @(Write-Status (Get-EventData $newLog)) -join "`n"
        if ($currentStatus -notmatch 'Current command: x+\.\.\.; last event: 12[.,]0 min ago') { throw 'Timestamp-free status or command shortening failed.' }
        # Watch starts with an old completed log, then the wrapper rewrites that same path.
        $Task='Loop44b-feed-rewrite'; $Role='quick'; $rewrite=Join-Path $logDir "$Task.quick.log"
        [IO.File]::WriteAllLines($rewrite, @((ConvertTo-Json -Compress @{type='codex_wrapper.start';started=$durationStart}), (ConvertTo-Json -Compress @{type='codex_wrapper.exit';ended=$durationEnd;exit_code=0})))
        $newRows = @((ConvertTo-Json -Compress @{type='codex_wrapper.start';started=$durationEnd;run_id='new-run'}), (ConvertTo-Json -Compress -Depth 10 @{type='item.completed';item=@{type='command_execution';command='new failure';exit_code=1}}), (ConvertTo-Json -Compress -Depth 10 @{type='item.completed';item=@{type='command_execution';command='new failure';exit_code=1}}))
        $job = Start-Job -ArgumentList $rewrite,([string[]]$newRows) -ScriptBlock { param($path,$lines) Start-Sleep -Seconds 2; [IO.File]::WriteAllLines($path,[string[]]$lines) }
        try { $MaxPolls=6; $rewritten=@(Watch-Run $rewrite) -join ''; if ($rewritten -notmatch '^ALERT: repeated command failure: new failure') { throw 'Watcher did not wait for the new log rewrite.' } } finally { Remove-Job $job -Force -ErrorAction SilentlyContinue }
        $done = Get-EventData $rewrite
        $state = Get-WatchStatePath $done
        Add-Content $rewrite (ConvertTo-Json -Compress @{type='codex_wrapper.exit';ended=$durationEnd;exit_code=0})
        $MaxPolls=0
        $clock = [Diagnostics.Stopwatch]::StartNew()
        if (@(Watch-Run $rewrite).Count -or $clock.Elapsed.TotalSeconds -gt 9 -or (Test-Path $state)) { throw 'Completed watcher did not exit quietly or clean state.' }
        $Task='Loop44b-feed-fallback'; $Role=''; $first=Join-Path $logDir "$Task.terra.log"; $fallback=Join-Path $logDir "$Task.worker.log"
        [IO.File]::WriteAllLines($first, @((ConvertTo-Json -Compress @{type='codex_wrapper.start';started=$durationStart}), (ConvertTo-Json -Compress @{type='codex_wrapper.exit';ended=$durationEnd;exit_code=4})))
        $job = Start-Job -ArgumentList $fallback,([string[]]$newRows) -ScriptBlock { param($path,$lines) Start-Sleep -Seconds 2; [IO.File]::WriteAllLines($path,[string[]]$lines) }
        try { $MaxPolls=7; if ((@(Watch-Run $first) -join '') -notmatch '^ALERT: repeated command failure: new failure') { throw 'Watcher missed fallback after completed tier.' } } finally { Remove-Job $job -Force -ErrorAction SilentlyContinue }
        $wrapper = [IO.File]::ReadAllText((Join-Path $PSScriptRoot 'codex-run.sh'))
        if ($wrapper -notmatch '(?s)4\) n=.*?finish_run "\$r" "\$rc".*?FAILOVER:') { throw 'Failover does not record the attempt exit.' }
        if ($wrapper -notmatch 'grep -v ''\^\{"type":"codex_wrapper\\\.'' "\$log" \| grep -qiE "usage limit') { throw 'Limit search reads the wrapper''s own records.' }
        if ((@(Write-Result $log)).Count -ge 40) { throw 'Result exceeded line limit.' }
        Write-Output 'PASS: fixture status, trusted step markers, result, repeat and silence alerts, warning suppression'
    } finally {
        $script:RepoRoot=$oldRoot; $Task=$oldTask; $Role=$oldRole; $ExitCode=$oldExitCode; $env:CODEX_HOME=$oldHome
        if (Test-Path -LiteralPath $test) { Remove-Item -LiteralPath $test -Recurse -Force }
    }
    exit 0
}

if (!$Task -or $Task -cnotmatch '^[A-Z][A-Za-z0-9]*(-[a-z0-9]+)+$') { [Console]::Error.WriteLine('Supply a valid task name.'); exit 2 }
try {
    $logPath = Get-TaskLog $Task $Role
    switch ($Mode) {
        'status' { if ($Sample) { Write-Output 'Sample 1:'; Write-Status (Get-EventData $logPath); Start-Sleep -Seconds ([math]::Max(0,$SampleSeconds)); $logPath=Get-TaskLog $Task $Role; Write-Output 'Sample 2:'; Write-Status (Get-EventData $logPath) } else { Write-Status (Get-EventData $logPath) } }
        'result' { Write-Result $logPath }
        'watch' { Watch-Run $logPath }
    }
} catch { [Console]::Error.WriteLine($_.Exception.Message); exit 3 }
