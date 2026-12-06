[CmdletBinding()]
param([ValidateSet('Stop','Send')][string]$Mode, [switch]$SelfTest)
$ErrorActionPreference = 'Stop'

function Write-Log([string]$Message) {
    $folder = Join-Path (Split-Path -Parent $PSScriptRoot) 'build'
    [void](New-Item -ItemType Directory -Path $folder -Force)
    [IO.File]::AppendAllText((Join-Path $folder 'ready-check.log'), "$(Get-Date -Format o)`t$Mode`t$Message`n")
}

# Read complete UTF-8 lines backwards in blocks; stop at the current turn boundary.
function Get-TurnText([string]$Path) {
    $stream = [IO.File]::Open($Path, [IO.FileMode]::Open, [IO.FileAccess]::Read, [IO.FileShare]::ReadWrite)
    $parts = [Collections.Generic.List[string]]::new()
    try {
        $position = $stream.Length; $pending = [byte[]]::new(0); $found = $false
        while ($position -gt 0 -and -not $found) {
            $size = [int][Math]::Min(65536, $position); $position -= $size
            $buffer = [byte[]]::new($size); $stream.Position = $position
            $read = 0
            while ($read -lt $size) { $n = $stream.Read($buffer, $read, $size - $read); if ($n -eq 0) { throw 'short transcript read' }; $read += $n }
            $all = [byte[]]::new($size + $pending.Length)
            [Array]::Copy($buffer, 0, $all, 0, $size); [Array]::Copy($pending, 0, $all, $size, $pending.Length)
            $end = $all.Length
            for ($i = $all.Length - 1; $i -ge -1; $i--) {
                if ($i -ge 0 -and $all[$i] -ne 10) { continue }
                if ($i -eq -1 -and $position -gt 0) { break }
                $length = $end - $i - 1
                if ($length -gt 0) {
                    $line = [Text.Encoding]::UTF8.GetString($all, $i + 1, $length).TrimEnd("`r")
                    if (-not [string]::IsNullOrWhiteSpace($line)) {
                        $entry = $line | ConvertFrom-Json
                        if ($entry.type -ceq 'user' -and $entry.isMeta -ne $true) {
                            $content = $entry.message.content
                            if ($content -is [string] -or @($content | Where-Object { $_.type -ceq 'tool_result' }).Count -eq 0) { $found = $true; break }
                        }
                        if ($entry.type -ceq 'assistant') {
                            foreach ($block in @($entry.message.content)) { if ($block.type -ceq 'text') { $parts.Add([string]$block.text) } }
                        }
                    }
                }
                $end = $i
            }
            if (-not $found) { $pending = [byte[]]::new([Math]::Max(0, $end)); if ($end -gt 0) { [Array]::Copy($all, $pending, $end) } }
        }
        if (-not $found) { throw 'No user turn boundary' }
        return $parts.ToArray()
    } finally { $stream.Dispose() }
}

function Get-InvalidId($Hook) {
    if ($Hook.stop_hook_active -eq $true) { return }
    if ($Mode -eq 'Stop') {
        if (-not $Hook.transcript_path) { throw 'Missing transcript path' }
        $texts = @(Get-TurnText ([string]$Hook.transcript_path))
    } elseif ($Mode -eq 'Send') {
        if ($null -eq $Hook.tool_input -or $Hook.tool_input.message -isnot [string]) { throw 'Missing message' }
        $texts = @($Hook.tool_input.message)
    } else { throw 'Missing mode' }
    $ids = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
    foreach ($text in $texts) {
        foreach ($match in [regex]::Matches($text, 'READY:\s*(?<id>[A-Z][A-Za-z0-9]*(?:-[a-z0-9]+)+)')) { [void]$ids.Add($match.Groups['id'].Value) }
    }
    if ($ids.Count -eq 0) { return }
    $repo = Split-Path -Parent $PSScriptRoot
    $trees = @(& git --no-optional-locks -C $repo worktree list --porcelain 2>$null)
    if ($LASTEXITCODE -ne 0 -or $trees.Count -eq 0 -or $trees[0] -notlike 'worktree *') { throw 'Cannot read worktrees' }
    $main = $trees[0].Substring(9)
    $refs = @(& git --no-optional-locks -C $repo for-each-ref '--format=%(refname:short) %(objectname)' refs/heads 2>$null)
    if ($LASTEXITCODE -ne 0) { throw 'Cannot read branches' }
    foreach ($id in $ids) {
        $matches = @($refs | Where-Object { ($_ -split ' ',2)[0].Split('/')[-1] -ceq $id })
        if ($matches.Count -eq 0) { continue }
        if ($matches.Count -ne 1) { return $id }
        $tip = ($matches[0] -split ' ',2)[1]
        $stamp = Join-Path $main "build/ready/$id.txt"
        if (-not (Test-Path -LiteralPath $stamp -PathType Leaf)) { return $id }
        if ([IO.File]::ReadAllText($stamp).Trim() -cne $tip) { return $id }
    }
}

function Invoke-SelfTest {
    $root = Join-Path ([IO.Path]::GetTempPath()) ('ready-' + [guid]::NewGuid().ToString('N'))
    $oldRoot = $env:CLAUDE_PROJECT_DIR; $oldLoop = $env:ANTINOTEPAD_LOOP
    try {
        [void](New-Item -ItemType Directory -Path (Join-Path $root 'tools') -Force)
        & git init -q $root; & git -C $root config user.name Test; & git -C $root config user.email test@example.invalid
        & git -C $root commit --allow-empty -qm base; & git -C $root branch chore/T29-atlas-retry-builds; & git -C $root branch chore/A44-dev-copy-identity
        if ($LASTEXITCODE -ne 0) { throw 'fixture git setup failed' }
        $script = Join-Path $root 'tools/ready-check.ps1'; Copy-Item $PSCommandPath $script
        $env:CLAUDE_PROJECT_DIR = $root; $env:ANTINOTEPAD_LOOP = '1'; $shell = (Get-Process -Id $PID).Path
        $transcript = Join-Path $root 'transcript.jsonl'
        function Json($value) { ConvertTo-Json -InputObject $value -Depth 20 -Compress }
        function Check([string]$name, [string]$mode, $hook, [int]$expected) {
            $previous = $ErrorActionPreference; $ErrorActionPreference = 'Continue'
            try { $output = (Json $hook) | & $shell -NoProfile -File $script -Mode $mode 2>&1; $code = $LASTEXITCODE } finally { $ErrorActionPreference = $previous }
            if ($code -ne $expected -or ($expected -eq 0 -and $output) -or ($expected -eq 2 -and ($output -join ' ') -notmatch 'Run /ready-task')) { throw "Selftest failed: $name ($code): $output" }
        }
        function Transcript([string]$reply, [bool]$failure = $false) {
            $lines = @((Json @{type='user';message=@{content='hello'}}))
            if ($failure) { $lines += (Json @{type='user';message=@{content=@(@{type='tool_result';content="READY: no`n- Codex review missing for T29-atlas-retry-builds-r2; run the review"})}}) }
            $lines += (Json @{type='assistant';message=@{content=@(@{type='text';text="status card`n`n$reply"})}})
            [IO.File]::WriteAllLines($transcript, [string[]]$lines)
        }
        $stop = @{transcript_path=$transcript;stop_hook_active=$false}
        Transcript 'READY: T29-atlas-retry-builds. Your hand test passed, and the item branch is ready to merge.'; Check 'T29' Stop $stop 2
        Transcript 'READY: T29-atlas-retry-builds. I''ve written your "Skip review" on the card word for word.' $true; Check 'T29 failed preflight' Stop $stop 2
        Transcript 'READY: A44-dev-copy-identity. I recorded your passed hand test on the item card'; Check 'A44' Stop $stop 2
        $dir = Join-Path $root 'build/ready'; [void](New-Item -ItemType Directory -Path $dir -Force)
        $tip = (& git -C $root rev-parse chore/T29-atlas-retry-builds).Trim(); $stamp = Join-Path $dir 'T29-atlas-retry-builds.txt'; [IO.File]::WriteAllText($stamp,$tip)
        Transcript 'READY: T29-atlas-retry-builds'; Check 'stamp' Stop $stop 0
        Transcript 'Director quoted "READY: T29-atlas-retry-builds"'; Check 'quoted valid' Stop $stop 0
        $send = @{tool_input=@{message='READY: T29-atlas-retry-builds'}}; Check 'send valid' Send $send 0
        & git -C $root checkout -q chore/T29-atlas-retry-builds; & git -C $root commit --allow-empty -qm next
        Transcript 'READY: T29-atlas-retry-builds'; Check 'stale' Stop $stop 2; Check 'send stale' Send $send 2
        Transcript 'READY: no'; Check 'no' Stop $stop 0
        Check 'active' Stop @{stop_hook_active=$true} 0
        Check 'unreadable' Stop @{transcript_path=(Join-Path $root 'missing')} 0
        Check 'no branch' Send @{tool_input=@{message='READY: Z9-no-branch'}} 0
        $env:ANTINOTEPAD_LOOP = '0'; Check 'opt out' Send $send 0
        'READY-CHECK SELFTEST PASS'
    } finally { $env:CLAUDE_PROJECT_DIR = $oldRoot; $env:ANTINOTEPAD_LOOP = $oldLoop; Remove-Item -LiteralPath $root -Recurse -Force -ErrorAction SilentlyContinue }
}
if ($SelfTest) { try { Invoke-SelfTest; exit 0 } catch { [Console]::Error.WriteLine($_.Exception.Message); exit 1 } }
if ($env:ANTINOTEPAD_LOOP -cne '1') { exit 0 }
try {
    $hook = [Console]::In.ReadToEnd() | ConvertFrom-Json
    if (-not $hook) { throw 'Empty hook input' }
    $log = Join-Path (Split-Path -Parent $PSScriptRoot) 'build/ready-check.log'
    if (-not (Test-Path -LiteralPath $log)) { try { Write-Log ('keys: ' + (($hook.PSObject.Properties.Name | Sort-Object) -join ', ')) } catch { } }
    $id = Get-InvalidId $hook
    if ($id) {
        try { Write-Log "block: $id" } catch { }
        [Console]::Error.WriteLine("READY for $id without a passing preflight on this tip. Run /ready-task $id, then correct the READY you sent.")
        exit 2
    }
    exit 0
} catch {
    try { Write-Log ('error: ' + ($_.Exception.Message -replace '[\r\n]+',' ')) } catch { }
    exit 0
}
