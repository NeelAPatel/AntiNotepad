param(
    [Parameter(Position=0)][ValidateSet('status','result','watch','limit','resume','wait','clear','resume-failed','retire')][string]$Mode,
    [Parameter(Position=1)][string]$Task,
    [Parameter(Position=2)][string]$Role,
    [int]$ExitCode = -1,
    [switch]$Timeout,
    [switch]$Sample,
    [int]$SampleSeconds = 30,
    [double]$SilenceMinutes = 10,
    [int]$PollSeconds = 15,
    [int]$MaxPolls = 0,
    [string]$BeforeFile,
    [string]$BriefFile,
    [string]$PromptBriefFile,
    [string]$Workdir,
    [string]$EncodedArgs = 'x',
    [string]$Model,
    [string]$Effort,
    [ValidateSet('workspace-write','read-only')][string]$Sandbox = 'workspace-write',
    [string]$Network = '0',
    [switch]$Resuming,
    [switch]$ExtraArgsUsed,
    [switch]$SimulateWait,
    [string]$OutputPlan,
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
function Get-LimitStatePath([string]$TaskName, [string]$RoleName) {
    return Join-Path (Get-LogRoot) "$TaskName.$RoleName.limit.json"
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
    $meta = [ordered]@{ task=$Task; role=$Role; brief=''; workdir=''; started=''; attempt_started=''; run_id=''; ended=''; exit_code=$null; thread_id=''; last_event=$null; current_command=''; command_since=$null; failures=@(); turn_errors=@(); messages=@(); tokens=$null; completed=$false }
    $steps = @(); $stepState = @{}
    if (!(Test-Path -LiteralPath $LogPath -PathType Leaf)) { return [pscustomobject]@{ Meta=$meta; Steps=$steps; StepState=$stepState; Log=$LogPath; LastEvent=$null } }
    foreach ($line in (SharedLines $LogPath)) {
        $event = $null
        try { $event = $line | ConvertFrom-Json -DateKind String -Depth 100 -ErrorAction Stop } catch { continue }
        $kind = [string]$event.type
        if ($kind -eq 'codex_wrapper.start') {
            $meta.run_id = [string]$event.run_id; $meta.brief = [string]$event.brief; $meta.workdir = [string]$event.workdir; $meta.started = [string]$event.started
            $meta.attempt_started = [string]$event.started; $meta.completed = $false; $meta.ended = ''; $meta.exit_code = $null
            if ($event.task) { $meta.task = [string]$event.task }; if ($event.role) { $meta.role = [string]$event.role }
            if ($meta.brief) { $steps = Get-BriefSteps $meta.brief; foreach ($s in $steps) { $stepState[[int]$s.number] = 'todo' } }
            $meta.last_event = [string]$event.started
        } elseif ($kind -eq 'codex_wrapper.resume') {
            $meta.run_id = [string]$event.run_id; $meta.attempt_started = [string]$event.started
            $meta.completed = $false; $meta.ended = ''; $meta.exit_code = $null
            if ($event.thread_id) { $meta.thread_id = [string]$event.thread_id }
            if ($event.task) { $meta.task = [string]$event.task }; if ($event.role) { $meta.role = [string]$event.role }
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
function Get-CodexHome {
    if ($env:CODEX_HOME) { return $env:CODEX_HOME }
    if ($env:USERPROFILE) { return Join-Path $env:USERPROFILE '.codex' }
    return Join-Path $HOME '.codex'
}
function Get-RowTime($row) {
    foreach ($value in @($row.timestamp,$row.created_at,$row.time,$row.payload.timestamp,$row.payload.created_at)) {
        if ($value) { try { return [DateTimeOffset]::Parse([string]$value) } catch {} }
    }
    return $null
}
function Get-RateReading($row) {
    if ($row.type -eq 'event_msg' -and $row.payload.type -eq 'token_count') { return $row.payload.rate_limits }
    if ($row.type -eq 'token_count') { return $row.rate_limits }
    return $null
}
function Read-SessionRows([string]$Path) {
    $rows = [Collections.Generic.List[object]]::new()
    foreach ($line in (SharedLines $Path)) {
        try { $rows.Add(($line | ConvertFrom-Json -DateKind String -Depth 100 -ErrorAction Stop)) } catch {}
    }
    return ,$rows.ToArray()
}
function Get-ThreadSessionFiles([string]$ThreadId) {
    if (!$ThreadId) { return @() }
    $sessions = Join-Path (Get-CodexHome) 'sessions'
    if (!(Test-Path -LiteralPath $sessions)) { return @() }
    return @(Get-ChildItem -LiteralPath $sessions -File -Filter "rollout-*-$ThreadId.jsonl" -Recurse -ErrorAction SilentlyContinue)
}
function Get-LimitSignal($data) {
    $attemptStart = $null
    try { if ($data.Meta.attempt_started) { $attemptStart = [DateTimeOffset]::Parse([string]$data.Meta.attempt_started) } } catch {}
    if (!$attemptStart) { return [pscustomobject]@{ IsLimit=$false; Error=''; Readings=@(); Rows=@() } }
    $errors = [Collections.Generic.List[string]]::new(); $readings = [Collections.Generic.List[object]]::new(); $sessionRows = [Collections.Generic.List[object]]::new()
    foreach ($file in (Get-ThreadSessionFiles ([string]$data.Meta.thread_id))) {
        foreach ($row in (Read-SessionRows $file.FullName)) {
            $at = Get-RowTime $row
            if (!$at -or $at -lt $attemptStart) { continue }
            $sessionRows.Add($row)
            $kind = [string]$row.payload.type
            $payloadError = $row.payload.error
            if (($kind -eq 'task_complete' -or $row.type -eq 'task_complete') -and [string]$payloadError.codex_error_info -ceq 'usage_limit_exceeded') {
                $msg = if ($payloadError.message) { [string]$payloadError.message } elseif ($row.payload.message) { [string]$row.payload.message } elseif ($row.message) { [string]$row.message } else { '' }
                if ($msg) { $errors.Add($msg) } else { $errors.Add('usage_limit_exceeded') }
            }
            $reading = Get-RateReading $row
            if ($reading) { $readings.Add([pscustomobject]@{ At=$at; Value=$reading }) }
        }
    }
    $currentFeed = $false
    foreach ($line in (SharedLines $data.Log)) {
        $row = $null
        try { $row = $line | ConvertFrom-Json -DateKind String -Depth 100 -ErrorAction Stop } catch { continue }
        if ($row.type -in @('codex_wrapper.start','codex_wrapper.resume')) { $currentFeed = $true; $errorsFromFeed = [Collections.Generic.List[string]]::new(); continue }
        if (!$currentFeed -or $row.type -like 'codex_wrapper.*') { continue }
        $kind = [string]$row.type
        if ($kind -in @('turn.failed','turn.error','error')) {
            $message = if ($row.error.message) { [string]$row.error.message } elseif ($row.payload.error.message) { [string]$row.payload.error.message } elseif ($row.message) { [string]$row.message } elseif ($row.payload.message) { [string]$row.payload.message } else { '' }
            if ($message -match '(?i)usage limit') { $errorsFromFeed.Add($message) }
        }
    }
    if ($errorsFromFeed) { foreach ($message in $errorsFromFeed) { $errors.Add($message) } }
    return [pscustomobject]@{ IsLimit=($errors.Count -gt 0); Error=$(if ($errors.Count) { $errors[-1] } else { '' }); Readings=@($readings); Rows=@($sessionRows) }
}
function Has-RateValues($reading) {
    return [bool](($reading.primary -and $null -ne $reading.primary.used_percent) -or ($reading.secondary -and $null -ne $reading.secondary.used_percent))
}
function Get-ExhaustedReset($readings) {
    $latest = @{}
    foreach ($entry in @($readings | Sort-Object At)) {
        foreach ($name in @('primary','secondary')) {
            $window = $entry.Value.$name
            if ($window -and $null -ne $window.used_percent) { $latest[$name] = $window }
        }
    }
    $resets = [Collections.Generic.List[DateTimeOffset]]::new()
    foreach ($name in @('primary','secondary')) {
        $window = $latest[$name]
        if ($window -and [double]$window.used_percent -ge 100 -and $window.resets_at) {
            try { $candidate = [DateTimeOffset]::FromUnixTimeSeconds([long]$window.resets_at); if ($candidate -gt [DateTimeOffset]::Now) { $resets.Add($candidate) } } catch {}
        }
    }
    if ($resets.Count) { return ($resets | Sort-Object -Descending | Select-Object -First 1) }
    return $null
}
function Resolve-LimitReset($signal) {
    $reset = Get-ExhaustedReset $signal.Readings
    $usableReadings = @($signal.Readings | Where-Object { Has-RateValues $_.Value } | Sort-Object At)
    $reading = if ($usableReadings.Count) { $usableReadings[-1].Value } else { $null }
    if (!$reset -and $signal.Error -match '(?i)try again at\s+(\d{1,2}:\d{2}\s*[AP]M)') {
        $clockText = $Matches[1]
        try {
            $today = [DateTime]::Now.Date
            $clock = [DateTime]::ParseExact(($clockText -replace '\s+',' ').Trim(), 'h:mm tt', [Globalization.CultureInfo]::InvariantCulture)
            $candidate = $today.AddHours($clock.Hour).AddMinutes($clock.Minute)
            if ($candidate -le [DateTime]::Now) { $candidate = $candidate.AddDays(1) }
            $reset = [DateTimeOffset]$candidate
        } catch {}
    }
    return [pscustomobject]@{ Reset=$reset; Reading=$reading }
}
function Format-LocalTime([DateTimeOffset]$value) {
    $local = $value.ToLocalTime()
    if ($local.Date -eq [DateTime]::Now.Date) { return $local.ToString('h:mm tt') }
    return $local.ToString('MMM d h:mm tt', [Globalization.CultureInfo]::InvariantCulture)
}
function Get-WorktreeSnapshot([string]$Path) {
    $root = [IO.Path]::GetFullPath($Path).TrimEnd([char[]]'\/')
    if (!(Test-Path -LiteralPath $root -PathType Container)) { throw "Work folder is missing: $root" }
    $head = [string](git -C $root rev-parse HEAD 2>$null)
    if ($LASTEXITCODE -ne 0 -or !$head) { throw "Cannot read HEAD in work folder: $root" }
    $info = [Diagnostics.ProcessStartInfo]::new('git')
    foreach ($arg in @('-C',$root,'status','--porcelain=v1','-z','-uall')) { $info.ArgumentList.Add($arg) }
    $info.RedirectStandardOutput=$true; $info.RedirectStandardError=$true; $info.StandardOutputEncoding=[Text.Encoding]::UTF8; $info.UseShellExecute=$false
    $process=[Diagnostics.Process]::Start($info); $raw=$process.StandardOutput.ReadToEnd(); $err=$process.StandardError.ReadToEnd(); $process.WaitForExit()
    if ($process.ExitCode -ne 0) { throw "Cannot read worktree status: $err" }
    $files = [Collections.Generic.List[object]]::new(); $entries=$raw.Split([char]0)
    for ($i=0; $i -lt $entries.Count; $i++) {
        $entry=$entries[$i]; if (!$entry) { continue }
        $status=$entry.Substring(0,2); $paths=@($entry.Substring(3))
        if ($status -match '[RC]') { $i++; $paths += $entries[$i] }
        foreach ($relative in $paths) {
            if ($relative -match '^(?i)\.coord/logs(?:/|$)') { continue }
            $file=Join-Path $root $relative; $hash='missing'
            if (Test-Path -LiteralPath $file -PathType Leaf) {
                $hash='unreadable'
                try { $stream=[IO.File]::Open($file,[IO.FileMode]::Open,[IO.FileAccess]::Read,[IO.FileShare]::ReadWrite -bor [IO.FileShare]::Delete); try { $hash=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($stream)) } finally { $stream.Dispose() } } catch {}
            }
            $files.Add([pscustomobject]@{ path=$relative; hash="$status|$hash" })
        }
    }
    return [pscustomobject]@{ root=$root; head=$head.Trim(); files=@($files | Sort-Object path) }
}
function Get-SnapshotDifferences($expected, $actual) {
    $changed = [Collections.Generic.List[string]]::new()
    if ([string]$expected.head -cne [string]$actual.head) {
        $changed.Add("HEAD ($($expected.head) -> $($actual.head))")
        $committed = git -C ([string]$actual.root) diff --name-only ([string]$expected.head) ([string]$actual.head) 2>$null
        if ($LASTEXITCODE -eq 0) { foreach ($path in $committed) { if ($path) { $changed.Add("commit: $path") } } }
    }
    $before=@{}; $after=@{}
    foreach ($f in $expected.files) { $before[[string]$f.path]=[string]$f.hash }
    foreach ($f in $actual.files) { $after[[string]$f.path]=[string]$f.hash }
    foreach ($path in @($before.Keys + $after.Keys | Sort-Object -Unique)) {
        if (!$before.ContainsKey($path) -or !$after.ContainsKey($path) -or $before[$path] -cne $after[$path]) { $changed.Add([string]$path) }
    }
    return @($changed | Sort-Object -Unique)
}
function Read-LimitState([string]$TaskName, [string]$RoleName) {
    $path = Get-LimitStatePath $TaskName $RoleName
    if (!(Test-Path -LiteralPath $path -PathType Leaf)) { throw "Refused: no limit record for $TaskName / $RoleName." }
    try { return (Get-Content -LiteralPath $path -Raw | ConvertFrom-Json -Depth 100) } catch { throw "Refused: limit record is unreadable: $path" }
}
function Save-LimitState($state) {
    $path = Get-LimitStatePath ([string]$state.task) ([string]$state.role)
    $json = ConvertTo-Json -InputObject $state -Depth 100
    [IO.File]::WriteAllText($path,$json,[Text.UTF8Encoding]::new($false))
}
function Set-RecordUsed($state, [bool]$used) {
    $state | Add-Member -NotePropertyName used -NotePropertyValue $used -Force
    $state.auto_resume_at = ''
}
function Retire-LimitState {
    $path = Get-LimitStatePath $Task $Role
    if (!(Test-Path -LiteralPath $path)) { return }
    try { $state = Read-LimitState $Task $Role; if (!$state -or [string]$state.task -cne $Task -or [string]$state.role -cne $Role) { throw 'Invalid record' } }
    catch {
        try { Remove-Item -LiteralPath $path -Force -ErrorAction Stop; return }
        catch { throw 'Launch refused: cannot retire or remove the limit record.' }
    }
    try { Set-RecordUsed $state $true; Save-LimitState $state }
    catch { throw 'Launch refused: cannot retire the limit record.' }
}
function Decode-EncodedArgs([string]$encoded) {
    if (!$encoded -or $encoded -ceq 'x') { return @() }
    $parts = $encoded.Split(':') | Select-Object -Skip 1
    return @($parts | ForEach-Object { [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($_)) })
}
function Get-RemainingText([DateTimeOffset]$from, [DateTimeOffset]$to) {
    $minutes = [math]::Max(0,[math]::Ceiling(($to-$from).TotalMinutes))
    if ($minutes -ge 60) { return ('{0}h {1}m' -f [math]::Floor($minutes/60),($minutes%60)) }
    return "${minutes}m"
}
function Get-AutoResumeTime([DateTimeOffset]$reset, [DateTimeOffset]$now, [string]$ThreadId, [int]$ResumeCount, [switch]$WasResume) {
    if (!$reset -or !$ThreadId -or $ResumeCount -gt 0 -or $WasResume -or ($reset-$now).TotalHours -gt 2) { return $null }
    $ready = $reset.AddMinutes(10)
    if ($ready -lt $now) { return $now }
    return $ready
}
function Test-RecordedApproval($state, [string]$Brief, [string]$PreviewPath) {
    $previewArgs = @('check',[string]$state.role,[string]$state.task,$Brief)
    if ($state.encoded_args -and [string]$state.encoded_args -cne 'x') { $previewArgs += @('-EncodedArgs',[string]$state.encoded_args) }
    $previewFile = if ($script:PreviewOverride) { [string]$script:PreviewOverride } else { $PreviewPath }
    $effortName = if ([string]$state.role -eq 'reviewer') { 'CODEX_REVIEW_EFFORT' } else { 'CODEX_EFFORT' }
    $settings = @{ CODEX_WORKDIR=[string]$state.workdir; CODEX_SANDBOX=[string]$state.sandbox; CODEX_NETWORK=[string]$state.network; $effortName=[string]$state.effort }
    $previous = @{}
    try {
        foreach ($name in $settings.Keys) { $previous[$name] = [Environment]::GetEnvironmentVariable($name); [Environment]::SetEnvironmentVariable($name, $settings[$name]) }
        $output = & (Join-Path $PSHOME 'pwsh.exe') -NoProfile -File $previewFile @previewArgs 2>&1
    } finally { foreach ($name in $previous.Keys) { [Environment]::SetEnvironmentVariable($name, $previous[$name]) } }
    if ($LASTEXITCODE -ne 0) { return [pscustomobject]@{ Ok=$false; Detail=($output -join ' ') } }
    try { $approved = ($output -join "`n") | ConvertFrom-Json } catch { return [pscustomobject]@{ Ok=$false; Detail='Invalid approval settings.' } }
    foreach ($name in @('model','effort','sandbox','network','workdir')) {
        if (![string]::Equals([string]$state.$name, [string]$approved.$name, [StringComparison]::OrdinalIgnoreCase)) { return [pscustomobject]@{ Ok=$false; Detail="Recorded $name differs from approved settings." } }
    }
    return [pscustomobject]@{ Ok=$true; Detail='' }
}
function Append-WrapperExit([string]$LogPath, [int]$Code) {
    $ended = [DateTimeOffset]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ssZ')
    $event = @{ type='codex_wrapper.exit'; task=$Task; role=$Role; ended=$ended; exit_code=$Code }
    Add-Content -LiteralPath $LogPath -Value (ConvertTo-Json -InputObject $event -Compress -Depth 8) -Encoding utf8
}
function Write-LimitStop([string]$LogPath) {
    $data = Get-EventData $LogPath; $signal = Get-LimitSignal $data
    if (!$signal.IsLimit) { return }
    $statePath = Get-LimitStatePath $Task $Role
    $prior = $null
    if (Test-Path -LiteralPath $statePath) {
        try { $prior = Get-Content -LiteralPath $statePath -Raw | ConvertFrom-Json -Depth 100 } catch {}
        Remove-Item -LiteralPath $statePath -Force
    }
    $script:LimitThreadId = [string]$data.Meta.thread_id
    $resetInfo = Resolve-LimitReset $signal
    $now = [DateTimeOffset]::Now
    $resumeCount = if ($Resuming -and $prior) { [int]$prior.resume_count } else { 0 }
    $isResume = [bool]$Resuming
    Append-WrapperExit $LogPath $ExitCode
    $result = @(Write-Result $LogPath)
    $resultPath = Join-Path (Get-LogRoot) "$Task.$Role.result.md"
    [IO.File]::WriteAllLines($resultPath,[string[]]$result,[Text.UTF8Encoding]::new($false))
    foreach ($line in $result) { Write-Output $line }
    $work = if ($Workdir) { $Workdir } elseif ($data.Meta.workdir) { [string]$data.Meta.workdir } else { $script:RepoRoot }
    $snapshot = $null; $snapshotError = $null
    try { $snapshot = Get-WorktreeSnapshot $work } catch { $snapshotError = $_ }
    $savedBrief = "$statePath.resume.md"
    $promptBrief = if ($PromptBriefFile) { $PromptBriefFile } elseif (!$prior -or !(Test-Path -LiteralPath $savedBrief)) { $BriefFile } else { '' }
    if ($promptBrief -and (Test-Path -LiteralPath $promptBrief -PathType Leaf)) { [IO.File]::Copy($promptBrief,$savedBrief,$true) }
    $savedEncodedArgs = if ($Resuming -and $prior -and $prior.encoded_args) { [string]$prior.encoded_args } else { $EncodedArgs }
    $resetAt = if ($resetInfo.Reset) { ([DateTimeOffset]$resetInfo.Reset).ToString('o') } else { '' }
    $hasExtraArgs = [bool]($savedEncodedArgs -and $savedEncodedArgs -cne 'x')
    $autoAt = if ($resetInfo.Reset -and !$hasExtraArgs) { Get-AutoResumeTime ([DateTimeOffset]$resetInfo.Reset) $now $script:LimitThreadId $resumeCount -WasResume:$isResume } else { $null }
    $state = [ordered]@{
        task=$Task; role=$Role; stop_id=[guid]::NewGuid().ToString('N'); thread_id=$script:LimitThreadId; workdir=[IO.Path]::GetFullPath($work); brief_source=$(if ($BriefFile) { [IO.Path]::GetFullPath($BriefFile) } else { [string]$data.Meta.brief }); brief_copy=$savedBrief
        encoded_args=$savedEncodedArgs; model=$Model; effort=$Effort; sandbox=$Sandbox; network=$Network; reset_at=$resetAt; auto_resume_at=$(if ($autoAt) { ([DateTimeOffset]$autoAt).ToString('o') } else { '' }); resume_count=$resumeCount
        used=$false; limit_during_resume=[bool]$isResume; last_exit=$ExitCode; stopped_at=$now.ToString('o'); log=$LogPath; snapshot=$snapshot
    }
    if (!$snapshotError) {
        $newPath = "$statePath.$([guid]::NewGuid().ToString('N')).tmp"
        try {
            [IO.File]::WriteAllText($newPath,(ConvertTo-Json -InputObject $state -Depth 100),[Text.UTF8Encoding]::new($false))
            [IO.File]::Move($newPath,$statePath)
        } finally { Remove-Item -LiteralPath $newPath -Force -ErrorAction SilentlyContinue }
    } else { $autoAt = $null }
    $resetText = if ($resetInfo.Reset) { Format-LocalTime ([DateTimeOffset]$resetInfo.Reset) } else { 'unknown' }
    $left = if ($resetInfo.Reset) { Get-RemainingText $now ([DateTimeOffset]$resetInfo.Reset) } else { 'unknown' }
    Write-Output "Codex expired, waiting for refresh @ $resetText | Current time: $($now.ToLocalTime().ToString('h:mm tt')) | resets $left from now"
    $steps = @($data.Steps); $done = @($steps | Where-Object { $data.StepState[[int]$_.number] -eq 'done' }).Count; $remaining = $steps.Count - $done
    Write-Output "Steps: done $done; remaining $remaining; count left $remaining"
    Write-Output '| Step | Who | Work | Done | Remaining | Count left |' '|---:|---|---|---|---|---:|'
    foreach ($step in $steps) {
        $isDone = $data.StepState[[int]$step.number] -eq 'done'; $doneText = if ($isDone) { 'yes' } else { 'no' }; $remainingText = if ($isDone) { 'no' } else { 'yes' }; $leftCount = @($steps | Where-Object { [int]$_.number -ge [int]$step.number -and $data.StepState[[int]$_.number] -ne 'done' }).Count
        Write-Output "| $($step.number) | $($step.who) | $($step.what) | $doneText | $remainingText | $leftCount |"
    }
    if ($snapshotError) { Write-Output 'LIMIT: wait-for-user'; throw $snapshotError }
    if ($autoAt) { Write-Output "LIMIT: auto-resume-at $(([DateTimeOffset]$autoAt).ToString('o'))" }
    else { if ($hasExtraArgs) { Write-Output 'Extra Codex arguments were used; waiting for you because resume cannot replay them.' } else { Write-Output 'This is over the automatic wait window, reset is unknown, or this was a resume; waiting for you to request resume.' }; Write-Output 'LIMIT: wait-for-user' }
}
function Resume-Plan([string]$PlanPath) {
    if ($ExtraArgsUsed) { throw 'Refused: resume does not accept extra arguments.' }
    $lockPath = (Get-LimitStatePath $Task $Role) + '.lock'
    $lock = [IO.File]::Open($lockPath,[IO.FileMode]::OpenOrCreate,[IO.FileAccess]::ReadWrite,[IO.FileShare]::None)
    try {
    $state = Read-LimitState $Task $Role
    if ($state.used) { throw 'Refused: limit record has already been used.' }
    if ($env:CODEX_RESUME_AUTO -and (!$state.stop_id -or $env:CODEX_RESUME_AUTO -cne [string]$state.stop_id -or !$state.auto_resume_at -or [int]$state.resume_count -gt 0)) { throw 'Refused: automatic resume authorization is no longer valid.' }
    if ($state.encoded_args -and [string]$state.encoded_args -cne 'x') { throw 'Refused: the original run used extra arguments.' }
    if (!$state.thread_id) { throw 'Refused: limit record has no thread id.' }
    if (!$BriefFile -or !(Test-Path -LiteralPath $BriefFile -PathType Leaf)) { throw 'Refused: supply the original brief file.' }
    $briefPath = [IO.Path]::GetFullPath((Resolve-Path -LiteralPath $BriefFile).ProviderPath)
    if ($briefPath -cne [string]$state.brief_source) { throw "Refused: brief path differs from the limit record: $($state.brief_source)" }
    $actual = Get-WorktreeSnapshot ([string]$state.workdir)
    $changed = @(Get-SnapshotDifferences $state.snapshot $actual)
    if ($changed.Count) { throw ('Refused: worktree changed since the limit stop: ' + ($changed -join ', ')) }
    $approval = Test-RecordedApproval $state $briefPath (Join-Path $PSScriptRoot 'codex-preview.ps1')
    if (!$approval.Ok) { throw "Refused: approval check failed. $($approval.Detail)" }
    if (!$state.reset_at -and $env:CODEX_RESUME_EARLY -cne '1') { throw 'Refused: reset time is unknown; set CODEX_RESUME_EARLY=1 only on the user''s request.' }
    $reset = if ($state.reset_at) { [DateTimeOffset]::Parse([string]$state.reset_at) } else { [DateTimeOffset]::MinValue }
    if ([DateTimeOffset]::Now -lt $reset -and $env:CODEX_RESUME_EARLY -cne '1') { throw "Refused: reset is at $((Format-LocalTime $reset)); set CODEX_RESUME_EARLY=1 only for the user's own early request." }
    $steps = Get-BriefSteps $briefPath
    $stepNumbers = @($steps | ForEach-Object number) -join ', '
    $prompt = "Continue the same approved work in this session, following the original brief's scope and constraints. Resume at the first unfinished step and repeat the required step markers: print [STEP n START] when beginning each step and [STEP n DONE] only when that step is complete. Steps: $stepNumbers."
    $out = Join-Path (Get-LogRoot) "$Task.$Role.last.md"
    $fields = @([string]$state.model,[string]$state.effort,[string]$state.sandbox,[string]$state.network,[string]$state.thread_id,[string]$state.workdir,$out,$prompt,'0')
    $bytes = [Text.Encoding]::UTF8.GetBytes(($fields -join [char]0) + [char]0)
    [IO.File]::WriteAllBytes($PlanPath,$bytes)
    $log = [string]$state.log; $started = [DateTimeOffset]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ssZ'); $runId=[guid]::NewGuid().ToString('N')
    Add-Content -LiteralPath $log -Value (ConvertTo-Json -Compress -Depth 8 @{type='codex_wrapper.resume';task=$Task;role=$Role;thread_id=[string]$state.thread_id;started=$started;run_id=$runId}) -Encoding utf8
    $state.resume_count = [int]$state.resume_count + 1; Set-RecordUsed $state $true
    try { Save-LimitState $state } catch { throw 'Launch refused: cannot retire the limit record.' }
    Write-Output "RESUME: ready thread $($state.thread_id) with the approved model and settings."
    } finally { $lock.Dispose() }
}
function Test-WaitAuthorization($state, [string]$stopId) {
    return [bool]($state -and [string]$state.stop_id -ceq $stopId -and $state.auto_resume_at -and [int]$state.resume_count -eq 0)
}
function Wait-Limit {
    $state = Read-LimitState $Task $Role
    if (!$state.thread_id) { throw 'Refused: limit record has no thread id.' }
    if (!$state.auto_resume_at -or [int]$state.resume_count -gt 0) { throw 'Refused: this limit stop is waiting for the user.' }
    $stopId = [string]$state.stop_id
    if (!$stopId) { throw 'Refused: limit record has no stop id.' }
    $until = [DateTimeOffset]::Parse([string]$state.auto_resume_at)
    if ($SimulateWait) { Write-Output "WAIT: scheduled until $($until.ToString('o')); no sleep in selftest."; return }
    while ([DateTimeOffset]::Now -lt $until) {
        $seconds = [math]::Min(60,[math]::Max(1,[math]::Ceiling(($until-[DateTimeOffset]::Now).TotalSeconds)))
        Start-Sleep -Seconds ([int]$seconds)
    }
    try { $current = Read-LimitState $Task $Role } catch { Write-Output 'WAIT: cancelled'; return }
    if (!(Test-WaitAuthorization $current $stopId)) { Write-Output 'WAIT: cancelled'; return }
    Write-Output "WAIT: ready to resume at $(Format-LocalTime $until); run CODEX_RESUME_AUTO=$stopId codex-run.sh resume $Role $Task <brief>."
}
function Clear-LimitState {
    $path=Get-LimitStatePath $Task $Role
    Remove-Item -LiteralPath $path,"$path.resume.md" -Force -ErrorAction SilentlyContinue
}
function Save-FailedResume {
    $state=Read-LimitState $Task $Role
    $state.snapshot=Get-WorktreeSnapshot ([string]$state.workdir)
    Set-RecordUsed $state $false; $state.last_exit=$ExitCode
    Save-LimitState $state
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
    Write-Output "Time: $duration; tokens: $(if ($data.Meta.tokens) { ConvertTo-Json -InputObject $data.Meta.tokens -Compress -Depth 8 } else { 'unknown' })"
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
        $snapDirty=Get-WorktreeSnapshot $test
        [IO.File]::WriteAllText($changedPath,'changed again')
        if (@(Get-SnapshotDifferences $snapDirty (Get-WorktreeSnapshot $test)) -notcontains 'already-dirty.txt') { throw 'Snapshot missed a second edit.' }
        git -C $test restore -- already-dirty.txt
        if (@(Get-SnapshotDifferences $snapDirty (Get-WorktreeSnapshot $test)) -notcontains 'already-dirty.txt') { throw 'Snapshot missed a revert.' }
        Remove-Item -LiteralPath $changedPath
        if (@(Get-SnapshotDifferences $snapDirty (Get-WorktreeSnapshot $test)) -notcontains 'already-dirty.txt') { throw 'Snapshot missed a deletion.' }
        [IO.File]::WriteAllText($changedPath,'dirty before run')
        $space=Join-Path $test 'new file with spaces.txt'; $cleanSnap=Get-WorktreeSnapshot $test; [IO.File]::WriteAllText($space,'new')
        if (@(Get-SnapshotDifferences $cleanSnap (Get-WorktreeSnapshot $test)) -notcontains 'new file with spaces.txt') { throw 'Snapshot missed an untracked spaced path.' }
        Remove-Item -LiteralPath $space
        [IO.File]::WriteAllText((Join-Path $test 'rename old.txt'),'rename content')
        git -C $test add 'rename old.txt'; git -C $test -c user.name=Fixture -c user.email=fixture@example.test commit -qm 'rename fixture'
        $beforeRename=Get-WorktreeSnapshot $test; git -C $test mv 'rename old.txt' 'rename new.txt'
        $renameDiff=@(Get-SnapshotDifferences $beforeRename (Get-WorktreeSnapshot $test))
        if ($renameDiff -notcontains 'rename old.txt' -or $renameDiff -notcontains 'rename new.txt') { throw 'Snapshot missed a rename path.' }
        $changedHash = [string](git -C $test hash-object -- $changedPath)
        [IO.File]::WriteAllText($snapshot,"already-dirty.txt`t$changedHash")
        [IO.File]::WriteAllText($changedPath,'changed during run')
        if (@(Get-ChangedFiles $test $snapshot) -notcontains 'already-dirty.txt') { throw 'Restored tracked file was missed.' }
        $session = @{ type='event_msg'; timestamp=[DateTimeOffset]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ssZ'); payload=@{ type='token_count'; rate_limits=@{ primary=@{ used_percent=20; resets_at=[DateTimeOffset]::Now.AddHours(2).ToUnixTimeSeconds() }; secondary=@{ used_percent=35; resets_at=[DateTimeOffset]::Now.AddDays(3).ToUnixTimeSeconds() } } } }
        [IO.File]::WriteAllText((Join-Path $sessionDir 'rollout-2026-01-01T00-00-00-fixture-thread.jsonl'),(ConvertTo-Json -InputObject $session -Compress -Depth 20))
        Add-Content -LiteralPath (Join-Path $sessionDir 'rollout-2026-01-01T00-00-00-fixture-thread.jsonl') -Value ("`n" + (ConvertTo-Json -InputObject @{type='event_msg';payload=@{type='token_count';rate_limits=@{primary=$null;secondary=$null}}} -Compress -Depth 20))
        $env:CODEX_HOME = Join-Path $test '.codex'
        $brief = Join-Path $fixtureDir 'brief.md'
        [IO.File]::WriteAllText($brief, "## Steps`n| Set | Part | Step | Who | What | Done when |`n|---|---|---|---|---|---|`n| 1 | A | 1 | main | alpha | first |`n| 1 | A | 2 | main | beta | second |`n")
        function New-LimitFixture([string]$Name,[string]$Thread,[string]$UsageKind,[DateTimeOffset]$Reset,[string]$Message) {
            $attempt = [DateTimeOffset]::Now.AddMinutes(-2); $start = $attempt.ToString('o'); $at = $attempt.AddSeconds(30).ToString('o')
            $limitPath = Join-Path $sessionDir "rollout-2026-12-08T00-00-00-$Thread.jsonl"
            $sessionRows = @()
            if ($UsageKind -eq 'full') {
                $sessionRows += @{type='event_msg';timestamp=$at;payload=@{type='token_count';rate_limits=@{primary=@{used_percent=100;resets_at=$Reset.ToUnixTimeSeconds()};secondary=@{used_percent=35;resets_at=$Reset.AddDays(3).ToUnixTimeSeconds()}}}}
                $sessionRows += @{type='event_msg';timestamp=$attempt.AddSeconds(35).ToString('o');payload=@{type='token_count';rate_limits=@{primary=$null;secondary=$null}}}
            } elseif ($UsageKind -eq 'empty') {
                $sessionRows += @{type='event_msg';timestamp=$at;payload=@{type='token_count';rate_limits=@{primary=$null;secondary=$null}}}
            }
            $sessionRows += @{type='event_msg';timestamp=$attempt.AddSeconds(40).ToString('o');payload=@{type='task_complete';error=@{codex_error_info='usage_limit_exceeded';message=$Message}}}
            [IO.File]::WriteAllLines($limitPath,@($sessionRows | ForEach-Object { ConvertTo-Json -InputObject $_ -Compress -Depth 30 }))
            $logPath=Join-Path $logDir "$Name.quick.log"
            $feedRows=@(
                @{type='codex_wrapper.start';task=$Name;role='quick';brief=$brief;workdir=$test;started=$start;run_id=$Name},
                @{type='thread.started';thread_id=$Thread},
                @{type='agent_message';text='[STEP 1 START] alpha [STEP 1 DONE]'},
                @{type='error';message=$Message}
            ) | ForEach-Object { ConvertTo-Json -InputObject $_ -Compress -Depth 20 }
            [IO.File]::WriteAllLines($logPath,@($feedRows))
            return [pscustomobject]@{ Task=$Name; Thread=$Thread; Log=$logPath; Session=$limitPath; Start=$attempt }
        }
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
        if ($result -notmatch 'Verdict: failed' -or $result -notmatch 'Unticked steps: 2 beta' -or $result -notmatch 'Should I continue\?' -or $result -match 'Codex usage left') { throw 'Result fields or remaining-usage conversion missing.' }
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
        $Task='Loop44b-limit-auto'; $Role='quick'; $ExitCode=1; $Resuming=$false; $Workdir=$test; $BriefFile=$brief; $PromptBriefFile=$brief; $Model='gpt-6.1-terra'; $Effort='xhigh'; $Sandbox='workspace-write'; $Network='0'; $EncodedArgs='x'
        $limitFixture=New-LimitFixture $Task 'limit-auto-thread' 'full' ([DateTimeOffset]::Now.AddMinutes(45)) 'usage limit exceeded'
        [IO.File]::WriteAllLines($limitFixture.Session,[string[]]@(Get-Content -LiteralPath $limitFixture.Session | Where-Object { $_ -notmatch 'task_complete' }))
        $childTools=Join-Path $test '.coord/tools'; New-Item -ItemType Directory -Force $childTools | Out-Null
        $childFeed=Join-Path $childTools 'codex-feed.ps1'; Copy-Item -LiteralPath $PSCommandPath -Destination $childFeed
        Add-Content -LiteralPath $limitFixture.Log -Value '{"type":"error","message":"usage limit exceeded"}'
        $childOutput=@(& (Join-Path $PSHOME 'pwsh.exe') -NoProfile -File $childFeed limit $Task $Role -ExitCode 1 -Workdir $test -BriefFile $brief -Model $Model -Effort $Effort)
        if ($LASTEXITCODE -ne 0 -or ($childOutput -join "`n") -notmatch 'Codex expired, waiting for refresh @' -or ($childOutput -join "`n") -notmatch 'LIMIT: auto-resume-at') { throw 'Child limit mode did not print the alert and LIMIT line.' }
        $limitText=@(Write-LimitStop $limitFixture.Log) -join "`n"
        if ($limitText -notmatch 'LIMIT: auto-resume-at ' -or $limitText -notmatch 'Codex expired, waiting for refresh @' -or $limitText -match 'remaining: [0-9]+%' -or $limitText -notmatch 'Steps: done 1; remaining 1; count left 1' -or $limitText -notmatch '\| 1 \| main \| alpha \| yes \| no \|') { throw 'Real-shaped limit stop alert, usage ordering, or step counts failed.' }
        $limitState=Read-LimitState $Task $Role
        if (!$limitState.thread_id -or !$limitState.reset_at -or !$limitState.snapshot.head) { throw 'Limit record missed its thread, reset, or worktree snapshot.' }
        $limitState.resume_count=1; Save-LimitState $limitState
        $freshText=@(Write-LimitStop $limitFixture.Log) -join "`n"
        if ($freshText -notmatch 'LIMIT: auto-resume-at ' -or [int](Read-LimitState $Task $Role).resume_count -ne 0) { throw 'A fresh run inherited the resume count of an older record.' }
        $Task='Loop44b-limit-extra'; $EncodedArgs='x:Zm9v'; $extraFixture=New-LimitFixture $Task 'limit-extra-thread' 'full' ([DateTimeOffset]::Now.AddMinutes(45)) 'usage limit exceeded'
        $extraText=@(Write-LimitStop $extraFixture.Log) -join "`n"
        if ($extraText -notmatch 'Extra Codex arguments' -or $extraText -notmatch 'LIMIT: wait-for-user') { throw 'Extra arguments did not prevent auto-resume.' }
        try { Resume-Plan (Join-Path $fixtureDir 'extra-plan'); throw 'Original extra arguments were accepted.' } catch { if ($_.Exception.Message -notmatch 'original run used extra arguments') { throw } }
        $EncodedArgs='x'; $Task='Loop44b-limit-auto'
        $SimulateWait=$true; $waitText=@(Wait-Limit) -join "`n"; $SimulateWait=$false
        if ($waitText -notmatch '^WAIT: scheduled until ' -or $waitText -match 'codex exec') { throw 'Wait mode did not schedule and exit without launching Codex.' }
        if ($null -ne (Get-AutoResumeTime ([DateTimeOffset]::Now.AddHours(3)) ([DateTimeOffset]::Now) 'thread' 0)) { throw 'A reset over two hours received an automatic resume time.' }
        $Task='Loop44b-limit-empty'; $limitFixture=New-LimitFixture $Task 'limit-empty-thread' 'empty' ([DateTimeOffset]::Now.AddHours(2)) 'usage limit exceeded'
        $otherAt=[DateTimeOffset]::Now.AddMinutes(1); $otherReset=[DateTimeOffset]::Now.AddMinutes(70)
        $otherRow=@{type='event_msg';timestamp=$otherAt.ToString('o');payload=@{type='token_count';rate_limits=@{primary=@{used_percent=100;resets_at=$otherReset.AddMinutes(-20).ToUnixTimeSeconds()};secondary=@{used_percent=100;resets_at=$otherReset.ToUnixTimeSeconds()}}}}
        [IO.File]::WriteAllText((Join-Path $sessionDir 'rollout-2026-12-08T00-00-00-other-recent.jsonl'),(ConvertTo-Json -InputObject $otherRow -Compress -Depth 20))
        $emptyText=@(Write-LimitStop $limitFixture.Log) -join "`n"; $emptyState=Read-LimitState $Task $Role
        if ($emptyState.reset_at -or $emptyText -notmatch 'LIMIT: wait-for-user') { throw 'Other-session usage was used.' }
        $Task='Loop44b-limit-over-two'; $limitFixture=New-LimitFixture $Task 'limit-over-thread' 'full' ([DateTimeOffset]::Now.AddHours(3)) 'usage limit exceeded'
        $overText=@(Write-LimitStop $limitFixture.Log) -join "`n"
        if ($overText -notmatch 'waiting for you' -or $overText -notmatch 'LIMIT: wait-for-user' -or $overText -match 'LIMIT: auto-resume-at') { throw 'A reset over two hours did not wait for the user.' }
        $oldHomeForUnknown=$env:CODEX_HOME; $Task='Loop44b-limit-unknown'; $limitFixture=New-LimitFixture $Task 'limit-unknown-thread' 'none' ([DateTimeOffset]::Now.AddHours(1)) 'usage limit exceeded'
        $unknownHome=Join-Path $test 'unknown-home'; New-Item -ItemType Directory -Force (Join-Path $unknownHome 'sessions') | Out-Null; Copy-Item $limitFixture.Session (Join-Path $unknownHome 'sessions')
        $env:CODEX_HOME=$unknownHome
        $unknownText=@(Write-LimitStop $limitFixture.Log) -join "`n"
        if ($unknownText -notmatch 'resets unknown from now' -or $unknownText -notmatch 'waiting for you' -or $unknownText -notmatch 'LIMIT: wait-for-user') { throw 'Unknown reset did not wait for the user.' }
        $env:CODEX_HOME=$oldHomeForUnknown
        $Task='Loop44b-limit-try-again'; $retryAt=[DateTimeOffset]::Now.AddMinutes(45).ToLocalTime().ToString('h:mm tt',[Globalization.CultureInfo]::InvariantCulture); $limitFixture=New-LimitFixture $Task 'limit-retry-thread' 'none' ([DateTimeOffset]::Now.AddHours(1)) "Usage limit exceeded; try again at $retryAt"
        $retryHome=Join-Path $test 'retry-home'; New-Item -ItemType Directory -Force (Join-Path $retryHome 'sessions') | Out-Null; Copy-Item $limitFixture.Session (Join-Path $retryHome 'sessions'); $env:CODEX_HOME=$retryHome
        $retryText=@(Write-LimitStop $limitFixture.Log) -join "`n"
        if ($retryText -notmatch 'LIMIT: auto-resume-at ') { throw 'The error retry time was not used when session readings were empty.' }
        $env:CODEX_HOME=$oldHomeForUnknown
        $Task='Loop44b-limit-old-row'; $attempt=[DateTimeOffset]::Now.AddMinutes(-1); $oldThread='old-limit-thread'; $oldPath=Join-Path $sessionDir "rollout-2026-12-08T00-00-00-$oldThread.jsonl"
        $oldRow=@{type='event_msg';timestamp=$attempt.AddMinutes(-2).ToString('o');payload=@{type='task_complete';error=@{codex_error_info='usage_limit_exceeded';message='usage limit exceeded'}}}; [IO.File]::WriteAllText($oldPath,(ConvertTo-Json -InputObject $oldRow -Compress -Depth 20))
        $oldLog=Join-Path $logDir "$Task.quick.log"; [IO.File]::WriteAllLines($oldLog,@((ConvertTo-Json -Compress @{type='codex_wrapper.start';task=$Task;role='quick';started=$attempt.ToString('o')}),(ConvertTo-Json -Compress @{type='thread.started';thread_id=$oldThread}),'command output says quota usage limit reached',(ConvertTo-Json -Compress @{type='agent_message';timestamp=[DateTimeOffset]::Now.ToString('o');text='quota usage limit'})))
        if ((Get-LimitSignal (Get-EventData $oldLog)).IsLimit) { throw 'An old session error or command/message quota text counted as a current usage limit.' }
        Add-Content -LiteralPath $oldLog -Value '{"type":"turn.failed","error":{"message":"usage limit exceeded"}}'
        if (!(Get-LimitSignal (Get-EventData $oldLog)).IsLimit) { throw 'Timestamp-free feed failure was missed.' }
        Add-Content -LiteralPath $oldLog -Value (ConvertTo-Json -Compress @{type='codex_wrapper.resume';started=$attempt.ToString('o')})
        if ((Get-LimitSignal (Get-EventData $oldLog)).IsLimit) { throw 'An earlier attempt feed error was reused.' }
        $Task='Loop44b-limit-second'; $Resuming=$true; $limitFixture=New-LimitFixture $Task 'limit-second-thread' 'full' ([DateTimeOffset]::Now.AddMinutes(30)) 'usage limit exceeded'
        Save-LimitState ([ordered]@{task=$Task;role=$Role;thread_id='limit-second-thread';resume_count=1;workdir=$test;brief_source=$brief;model=$Model;effort=$Effort;sandbox=$Sandbox;network='0';encoded_args='x';reset_at='';auto_resume_at='';log=$limitFixture.Log;snapshot=(Get-WorktreeSnapshot $test)})
        $secondText=@(Write-LimitStop $limitFixture.Log) -join "`n"
        if ($secondText -notmatch 'waiting for you' -or $secondText -notmatch 'LIMIT: wait-for-user' -or $secondText -match 'LIMIT: auto-resume-at') { throw 'A second limit during resume scheduled an automatic resume.' }
        $Resuming=$false
        $Task='Loop44b-resume-refusal'; $Role='quick'; $cardDir=Join-Path $test '.coord/tasks'; $toolsDir=Join-Path $test '.coord/tools'; New-Item -ItemType Directory -Force $cardDir,$toolsDir | Out-Null
        $card=Join-Path $cardDir "$Task.md"; [IO.File]::WriteAllText($card,"## Plan`n- **After:** Resume the approved work.`n## Files`n- ``already-dirty.txt```n## Steps`n| Set | Part | Step | Who | What | Done when |`n|---|---|---|---|---|---|`n| 1 | A | 1 | main | resume | ready |`nWork folder: $test`n")
        $BriefFile=$card
        Copy-Item (Join-Path $PSScriptRoot 'codex-preview.ps1') (Join-Path $toolsDir 'codex-preview.ps1'); Copy-Item (Join-Path $PSScriptRoot 'codex-run.sh') (Join-Path $toolsDir 'codex-run.sh')
        $script:PreviewOverride=Join-Path $toolsDir 'codex-preview.ps1'; $env:CODEX_WORKDIR=$test; $env:CODEX_SANDBOX='read-only'; $env:CODEX_NETWORK='1'; $env:CODEX_EFFORT='xhigh'
        $approvedArg='--approved-flag'; $approvedEncoded='x:' + [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($approvedArg))
        $previewProc=& (Join-Path $PSHOME 'pwsh.exe') -NoProfile -File $script:PreviewOverride ok quick $Task $card -Said yes 2>&1; if ($LASTEXITCODE -ne 0) { throw "Could not prepare the isolated approval fixture: $previewProc" }
        $env:CODEX_WORKDIR=''; $env:CODEX_SANDBOX=''; $env:CODEX_NETWORK=''; $env:CODEX_EFFORT=''
        $resumeLog=Join-Path $logDir "$Task.quick.log"; $resumeStart=[DateTimeOffset]::Now.AddMinutes(-5).ToString('o')
        [IO.File]::WriteAllLines($resumeLog,@((ConvertTo-Json -Compress @{type='codex_wrapper.start';task=$Task;role='quick';brief=$card;workdir=$test;started=$resumeStart;run_id='resume-fixture'}),(ConvertTo-Json -Compress @{type='thread.started';thread_id='resume-fixture-thread'}),(ConvertTo-Json -Compress @{type='codex_wrapper.exit';task=$Task;role='quick';ended=$resumeStart;exit_code=1})))
        $resumeState=[ordered]@{task=$Task;role=$Role;thread_id='resume-fixture-thread';resume_count=0;workdir=$test;brief_source=[IO.Path]::GetFullPath($card);model='gpt-6.1-terra';effort='xhigh';sandbox='read-only';network='1';encoded_args='x';reset_at=[DateTimeOffset]::Now.AddMinutes(-1).ToString('o');auto_resume_at='';last_exit=1;log=$resumeLog;snapshot=(Get-WorktreeSnapshot $test)}
        Save-LimitState $resumeState
        $OutputPlan=Join-Path $fixtureDir 'resume-plan.bin'; $ExtraArgsUsed=$false
        $Task='Loop44b-resume-missing'; try { Resume-Plan $OutputPlan; throw 'Missing resume record was accepted.' } catch { if ($_.Exception.Message -notmatch 'no limit record') { throw } }; $Task='Loop44b-resume-refusal'
        $resumeState.thread_id=''; Save-LimitState $resumeState; try { Resume-Plan $OutputPlan; throw 'Missing thread id was accepted.' } catch { if ($_.Exception.Message -notmatch 'no thread id') { throw } }
        $resumeState.thread_id='resume-fixture-thread'; Save-LimitState $resumeState; $ExtraArgsUsed=$true; try { Resume-Plan $OutputPlan; throw 'Extra resume args were accepted.' } catch { if ($_.Exception.Message -notmatch 'extra arguments') { throw } }; $ExtraArgsUsed=$false
        $changedDuringWait=Join-Path $test 'changed-during-wait.tmp'; [IO.File]::WriteAllText($changedDuringWait,'changed'); try { Resume-Plan $OutputPlan; throw 'Changed worktree files were accepted.' } catch { if ($_.Exception.Message -notmatch 'changed since the limit stop' -or $_.Exception.Message -notmatch 'changed-during-wait.tmp') { throw } }; Remove-Item -LiteralPath $changedDuringWait -Force
        $resumeState.snapshot=Get-WorktreeSnapshot $test; Save-LimitState $resumeState
        [IO.File]::WriteAllText((Join-Path $test 'moved-head.txt'),'commit while waiting'); git -C $test add moved-head.txt; git -C $test -c user.name=Fixture -c user.email=fixture@example.test commit -qm 'move HEAD during wait'
        try { Resume-Plan $OutputPlan; throw 'Moved HEAD was accepted.' } catch { if ($_.Exception.Message -notmatch 'HEAD \(' -or $_.Exception.Message -notmatch 'commit: moved-head.txt') { throw } }
        $resumeState.snapshot=Get-WorktreeSnapshot $test; Save-LimitState $resumeState
        Resume-Plan $OutputPlan | Out-Null
        $planFields=[IO.File]::ReadAllText($OutputPlan,[Text.Encoding]::UTF8).Split([char]0)
        if ($planFields[0] -cne 'gpt-6.1-terra' -or $planFields[1] -cne 'xhigh' -or $planFields[2] -cne 'read-only' -or $planFields[3] -cne '1' -or $planFields[4] -cne 'resume-fixture-thread' -or $planFields[8] -cne '0' -or $planFields[7] -notmatch '\[STEP n START\]' -or $env:CODEX_WORKDIR -or $env:CODEX_SANDBOX -or $env:CODEX_NETWORK -or $env:CODEX_EFFORT) { throw 'Resume plan did not preserve settings or restore the caller environment.' }
        try { Resume-Plan $OutputPlan; throw 'Used record was accepted.' } catch { if ($_.Exception.Message -notmatch 'already been used') { throw } }
        $statePath=Get-LimitStatePath $Task $Role
        $held=[IO.File]::Open($statePath,[IO.FileMode]::Open,[IO.FileAccess]::Read,[IO.FileShare]::ReadWrite)
        try {
            $Resuming=$true
            Add-Content -LiteralPath $resumeLog -Value '{"type":"turn.failed","error":{"message":"usage limit exceeded"}}'
            try { Write-LimitStop $resumeLog | Out-Null; throw 'Locked record was deleted.' } catch { if ($_.Exception.Message -eq 'Locked record was deleted.') { throw } }
        } finally { $held.Dispose(); $Resuming=$false }
        try { Resume-Plan $OutputPlan; throw 'Record left by failed deletion was accepted.' } catch { if ($_.Exception.Message -notmatch 'already been used') { throw } }
        $held=[IO.File]::Open($statePath,[IO.FileMode]::Open,[IO.FileAccess]::Read,[IO.FileShare]::Read)
        try { try { Retire-LimitState; throw 'Locked retirement succeeded.' } catch { if ($_.Exception.Message -notmatch 'cannot retire') { throw } } } finally { $held.Dispose() }
        $resumeState.snapshot=Get-WorktreeSnapshot $test
        $resumeState.sandbox='workspace-write'; Save-LimitState $resumeState
        try { Resume-Plan $OutputPlan; throw 'Changed sandbox accepted.' } catch { if ($_.Exception.Message -notmatch 'approval check failed') { throw } }
        $resumeState.sandbox='read-only'; $resumeState.effort='low'; Save-LimitState $resumeState
        try { Resume-Plan $OutputPlan; throw 'Changed effort accepted.' } catch { if ($_.Exception.Message -notmatch 'approval check failed') { throw } }
        $resumeState.effort='xhigh'; $resumeState.resume_count=1; Save-LimitState $resumeState
        [IO.File]::WriteAllText((Join-Path $test 'failed-resume-change.txt'),'partial work')
        Save-FailedResume; $failedState=Read-LimitState $Task $Role
        if ($failedState.used -or $failedState.auto_resume_at -or [int]$failedState.resume_count -lt 1 -or @(Get-SnapshotDifferences $failedState.snapshot (Get-WorktreeSnapshot $test)).Count) { throw 'Failed resume record was not refreshed for manual continuation.' }
        try { Wait-Limit; throw 'Failed resume was scheduled automatically.' } catch { if ($_.Exception.Message -notmatch 'waiting for the user') { throw } }
        Resume-Plan $OutputPlan | Out-Null
        if ((Get-EventData $resumeLog).Meta.completed) { throw 'Resume record did not reopen the existing log.' }
        $resumeState.resume_count=0; $resumeState.snapshot=Get-WorktreeSnapshot $test; $resumeState.reset_at=[DateTimeOffset]::Now.AddMinutes(30).ToString('o'); Save-LimitState $resumeState
        try { Resume-Plan $OutputPlan; throw 'Resume before reset was accepted.' } catch { if ($_.Exception.Message -notmatch 'reset is at') { throw } }
        $oldEarly=$env:CODEX_RESUME_EARLY; $env:CODEX_RESUME_EARLY='1'; Resume-Plan $OutputPlan | Out-Null; $env:CODEX_RESUME_EARLY=$oldEarly
        # Regression cases: settings, unknown reset, elapsed windows, dates and timer invalidation.
        $resumeState.snapshot=Get-WorktreeSnapshot $test; $resumeState.reset_at=''; $resumeState.model='wrong-model'; Save-LimitState $resumeState
        try { Resume-Plan $OutputPlan; throw 'Changed model accepted.' } catch { if ($_.Exception.Message -notmatch 'approval check failed') { throw } }
        $resumeState.model='gpt-6.1-terra'; Save-LimitState $resumeState
        $env:CODEX_RESUME_EARLY=''; try { Resume-Plan $OutputPlan; throw 'Unknown reset accepted.' } catch { if ($_.Exception.Message -notmatch 'reset time is unknown') { throw } }
        $env:CODEX_RESUME_EARLY='1'; Resume-Plan $OutputPlan | Out-Null; $env:CODEX_RESUME_EARLY=$oldEarly
        $past=[DateTimeOffset]::Now.AddMinutes(-5); $pastReading=@([pscustomobject]@{At=[DateTimeOffset]::Now; Value=@{primary=@{used_percent=100;resets_at=$past.ToUnixTimeSeconds()}}})
        if (Get-ExhaustedReset $pastReading) { throw 'Past reset was accepted.' }
        if ((Format-LocalTime ([DateTimeOffset]::Now.AddDays(2))) -notmatch '^[A-Z][a-z]{2} \d+ ') { throw 'Later date was omitted.' }
        $resumeState.reset_at=[DateTimeOffset]::Now.AddMinutes(-1).ToString('o'); $resumeState.auto_resume_at=[DateTimeOffset]::Now.AddSeconds(-1).ToString('o'); $resumeState.stop_id='old-stop'; $resumeState.resume_count=0; Save-LimitState $resumeState
        $env:CODEX_RESUME_AUTO='new-stop'; try { Resume-Plan $OutputPlan; throw 'Wrong timer accepted.' } catch { if ($_.Exception.Message -notmatch 'authorization') { throw } }; $env:CODEX_RESUME_AUTO=''
        Resume-Plan $OutputPlan | Out-Null
        if (Test-WaitAuthorization (Read-LimitState $Task $Role) 'old-stop') { throw 'Timer survived manual resume.' }
        $resumeState.stop_id='new-stop'; Save-LimitState $resumeState
        if (Test-WaitAuthorization (Read-LimitState $Task $Role) 'old-stop') { throw 'Timer survived newer stop.' }
        $resumeState.auto_resume_at=''; Save-LimitState $resumeState
        try { Wait-Limit; throw 'Manual resume left timer authorized.' } catch { if ($_.Exception.Message -notmatch 'waiting for the user') { throw } }
        $env:CODEX_RESUME_AUTO='old-stop'; try { Resume-Plan $OutputPlan; throw 'Consumed timer accepted.' } catch { if ($_.Exception.Message -notmatch 'authorization') { throw } }; $env:CODEX_RESUME_AUTO=''
        Retire-LimitState; $retired=Read-LimitState $Task $Role
        if (!$retired.used -or $retired.auto_resume_at -or [int]$retired.resume_count -ne [int]$resumeState.resume_count) { throw 'Fresh launch retirement changed the resume count or left the record active.' }
        [IO.File]::WriteAllText((Get-LimitStatePath $Task $Role),'{bad json')
        Retire-LimitState
        if (Test-Path -LiteralPath (Get-LimitStatePath $Task $Role)) { throw 'Unreadable record was not removed.' }
        $Task='Loop44b-snapshot-failure'; $Workdir=Join-Path $test 'missing-folder'; $BriefFile=$brief
        $failureFixture=New-LimitFixture $Task 'snapshot-thread' 'full' ([DateTimeOffset]::Now.AddMinutes(30)) 'usage limit exceeded'
        $failureOutput=@(& (Join-Path $PSHOME 'pwsh.exe') -NoProfile -File $childFeed limit $Task $Role -ExitCode 1 -Workdir $Workdir -BriefFile $brief -Model $Model -Effort $Effort 2>&1) -join "`n"
        if ($LASTEXITCODE -ne 3 -or $failureOutput -notmatch 'Codex expired' -or $failureOutput -notmatch 'LIMIT: wait-for-user') { throw 'Snapshot failure did not alert and wait.' }
        Save-LimitState ([ordered]@{task=$Task;role=$Role;resume_count=1;encoded_args='x';auto_resume_at='old'})
        $failureStatePath=Get-LimitStatePath $Task $Role; $failureBrief="$failureStatePath.resume.md"; [IO.File]::WriteAllText($failureBrief,'saved brief')
        $failureOutput=@(& (Join-Path $PSHOME 'pwsh.exe') -NoProfile -File $childFeed limit $Task $Role -ExitCode 1 -Workdir $Workdir -BriefFile $brief -Model $Model -Effort $Effort -Resuming 2>&1) -join "`n"
        if ($LASTEXITCODE -ne 3 -or (Test-Path -LiteralPath $failureStatePath) -or !(Test-Path -LiteralPath $failureBrief)) { throw 'A later failed snapshot retained its old record or removed its saved brief.' }
        $Task='Loop44b-resume-refusal'; $Workdir=$test; $BriefFile=$card
        $approvalPath=Join-Path $logDir "codex-ok/$Task.$Role.ok"; $approvalRecord=Get-Content -LiteralPath $approvalPath -Raw | ConvertFrom-Json; $approvalRecord.fingerprint='bad'; $approvalRecord | ConvertTo-Json | Set-Content -LiteralPath $approvalPath -Encoding utf8
        $resumeState.resume_count=0; $resumeState.snapshot=Get-WorktreeSnapshot $test; Save-LimitState $resumeState
        try { Resume-Plan $OutputPlan; throw 'Approval mismatch was accepted.' } catch { if ($_.Exception.Message -notmatch 'approval check failed') { throw } }
        $wrapper=[IO.File]::ReadAllText((Join-Path $PSScriptRoot 'codex-run.sh'))
        $removedChain='next'+'\(\)'; $removedExit='return'+' 4'; $removedSearch='grep'+' -qiE "usage limit'
        if ($wrapper -match "(?m)^$removedChain" -or $wrapper.Contains($removedExit) -or $wrapper.Contains($removedSearch)) { throw 'Automatic model switching or command-text detection remains in the wrapper.' }
        if ((@(Write-Result $log)).Count -ge 40) { throw 'Result exceeded line limit.' }
        Write-Output 'PASS: fixture status, limit stop/reset/wait, refusal checks, resume settings, result and watcher alerts'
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
        'limit' { if (!(Get-LimitSignal (Get-EventData $logPath)).IsLimit) { exit 1 }; Write-LimitStop $logPath; exit 0 }
        'resume' { if (!$OutputPlan) { throw 'Supply -OutputPlan for resume.' }; Resume-Plan $OutputPlan }
        'wait' { Wait-Limit }
        'clear' { Clear-LimitState }
        'retire' { Retire-LimitState }
        'resume-failed' { Save-FailedResume }
    }
} catch { [Console]::Error.WriteLine($_.Exception.Message); exit 3 }
