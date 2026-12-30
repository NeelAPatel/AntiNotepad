# Checks director briefs and the first turn of started item chats.
[CmdletBinding()]
param(
    [ValidateSet('Brief', 'Stop')][string]$Mode,
    [switch]$LogOnly,
    [switch]$SelfTest
)
$ErrorActionPreference = 'Stop'
$command = '/pstack:poteto-mode'
$fallback = "Run this command to start poteto mode, then wait for it to load:`n``````text`n/pstack:poteto-mode`n``````"
$briefReason = 'Use .coord/templates/subchat.md: start with /pstack:poteto-mode and the Skill call, and include Codex and Parent lines.'

function Write-GateLog([string]$Message) {
    $root = Split-Path -Parent $PSScriptRoot
    $folder = Join-Path $root 'build'
    [void](New-Item -ItemType Directory -Path $folder -Force)
    [IO.File]::AppendAllText((Join-Path $folder 'poteto-gate.log'), "$(Get-Date -Format o)`t$Mode`t$Message`n")
}

# Warn level: PreToolUse hook JSON puts the text in the model's context; stderr on exit 0 is not shown.
function Write-Warn([string]$Text) {
    Write-Output (@{ hookSpecificOutput = @{ hookEventName = 'PreToolUse'; additionalContext = "WARN: $Text" } } | ConvertTo-Json -Compress -Depth 4)
}

function Get-Text($Content) {
    if ($Content -is [string]) { return $Content }
    return ((@($Content) | Where-Object { $_.type -eq 'text' } | ForEach-Object { $_.text }) -join "`n")
}

# A pstack update restores the user-only mark, and then launched chats cannot load these skills.
$loopSkills = 'poteto-mode', 'how', 'why', 'interrogate', 'in-your-own-words', 'sharpen', 'tdd', 'architect', 'reframe', 'correct', 'blast-radius', 'unslop', 'no-comments'

function Get-LockedSkills([string]$Root) {
    $config = if ($env:CLAUDE_CONFIG_DIR) { $env:CLAUDE_CONFIG_DIR } else { Join-Path $HOME '.claude' }
    $list = Join-Path $config 'plugins/installed_plugins.json'
    if (-not (Test-Path -LiteralPath $list -PathType Leaf)) { return }
    $entries = @((Get-Content -LiteralPath $list -Raw | ConvertFrom-Json).plugins.'pstack@cursor-plugins')
    $entry = @($entries | Where-Object { $_.projectPath -and [IO.Path]::GetFullPath($_.projectPath) -eq [IO.Path]::GetFullPath($Root) })
    if ($entry.Count -eq 0) { $entry = @($entries | Where-Object { -not $_.projectPath }) }
    if ($entry.Count -eq 0) { return }
    foreach ($skill in $loopSkills) {
        $file = Join-Path $entry[0].installPath "skills/$skill/SKILL.md"
        if ((Test-Path -LiteralPath $file -PathType Leaf) -and (@(Get-Content -LiteralPath $file -TotalCount 12) -match '^disable-model-invocation:\s*true')) {
            $script:skillsDir = Join-Path $entry[0].installPath 'skills'
            $skill
        }
    }
}

# The unlock command is built from $loopSkills so the list lives in one place.
function Get-UnlockCommand([string]$Names, [string]$SkillsDir) {
    $list = ($Names -split ', ' | ForEach-Object { "'$_'" }) -join ','
    return "$list | ForEach-Object { `$f = Join-Path '$SkillsDir' `"`$_/SKILL.md`"; (Get-Content `$f -Raw) -replace '(?m)^disable-model-invocation:\s*true\r?\n','' | Set-Content `$f -NoNewline }"
}

function Get-Verdict($Hook) {
    if ($Mode -eq 'Brief') {
        if ($null -eq $Hook.tool_input -or $null -eq $Hook.tool_input.prompt) { throw 'Missing prompt' }
        $project = if ($Hook.tool_input.cwd) { [string]$Hook.tool_input.cwd } elseif ($Hook.cwd) { [string]$Hook.cwd } else { $env:CLAUDE_PROJECT_DIR }
        if (-not $project) { return 'outside-repo' }
        $common = & git -C $project rev-parse --path-format=absolute --git-common-dir 2>$null
        if ($LASTEXITCODE -ne 0 -or -not $common) { return 'outside-repo' }
        $ownCommon = & git -C $PSScriptRoot rev-parse --path-format=absolute --git-common-dir 2>$null
        if ($LASTEXITCODE -ne 0 -or -not $ownCommon -or -not [string]::Equals($common.Trim(), $ownCommon.Trim(), [StringComparison]::OrdinalIgnoreCase)) { return 'outside-repo' }
        $prompt = [string]$Hook.tool_input.prompt
        if ($prompt -match '(?im)^No pstack:\s*(?!<)\S') { return 'opt-out' }
        $lines = $prompt -split "`r?`n"
        if ($lines.Count -lt 2 -or $lines[0] -cne $command -or -not $lines[1].StartsWith('Your first action is a Skill tool call', [StringComparison]::Ordinal)) { return 'bad-brief' }
        if ($prompt -notmatch '(?i)\bCodex\b' -or $prompt -notmatch '(?im)^Parent:\s*\S') { return 'bad-brief' }
        if ($prompt -match '(?i)(?:you are the item chat for\s+`?|(?m)^ID:\s*`?)(?<id>[A-Z][A-Za-z0-9]*(?:-[a-z0-9]+)+)`?') {
            $id = $Matches.id
            $root = if ($LASTEXITCODE -eq 0 -and $common) { Split-Path -Parent $common.Trim() } else { $project }
            $found = $false
            foreach ($file in @('.coord/STATUS.md', '.coord/pending.md')) {
                $path = Join-Path $root $file
                if (Test-Path -LiteralPath $path -PathType Leaf) {
                    foreach ($line in [IO.File]::ReadLines($path)) {
                        $itemCell = '(?:&nbsp;)*\s*'
                        if ($line -match ('^\|\s*' + $itemCell + [regex]::Escape($id) + '\s*\|')) { $found = $true; break }
                    }
                }
            }
            if (-not $found) { return "missing-row:$id" }
        }
        $locked = @(try { Get-LockedSkills (Split-Path -Parent $common.Trim()) } catch { })
        if ($locked.Count) { return "locked-skills:$($locked -join ', ')" }
        return 'valid-brief'
    }
    if ($Mode -ne 'Stop') { throw 'Mode is required' }
    if ($Hook.stop_hook_active -eq $true) { return 'active' }
    if (-not $Hook.transcript_path) { throw 'Missing transcript path' }
    # Count only unambiguous root-level user records; uncertain layouts use the JSON path below.
    $turns = 0
    $reader = [IO.File]::OpenText([string]$Hook.transcript_path)
    try {
        while ($null -ne ($raw = $reader.ReadLine())) {
            # Escaped keys/values and unfamiliar user-record layouts must be
            # classified by ConvertFrom-Json below, not guessed by this scan.
            if ($raw -match '\\u') { break }
            if ($raw -match '"user"') {
                if ($raw -notmatch '^\s*\{\s*"type"\s*:\s*"user"\s*,') { break }
                if ($raw -match '"isMeta"\s*:\s*true' -or $raw -match '"type"\s*:\s*"tool_result"') { continue }
                $turns++
                if ($turns -ge 2) { return 'past-first-turn' }
            }
        }
    } finally { $reader.Dispose() }
    $firstUser = $false; $item = $false; $success = $false; $launched = $false
    foreach ($line in [IO.File]::ReadLines([string]$Hook.transcript_path)) {
        if ([string]::IsNullOrWhiteSpace($line)) { continue }
        $entry = $line | ConvertFrom-Json
        if ($entry.type -eq 'user' -and $entry.isMeta -eq $true) { continue }
        if ($entry.type -eq 'user') {
            $content = $entry.message.content
            # Tool results use the user role but are not a new user turn.
            if ($content -isnot [string] -and @($content | Where-Object { $_.type -eq 'tool_result' }).Count -gt 0) {
                foreach ($result in @($content | Where-Object { $_.type -eq 'tool_result' })) {
                    if ((Get-Text $result.content).Contains('Launching skill: pstack:poteto-mode')) { $launched = $true }
                }
                continue
            }
            if ($firstUser) { return 'past-first-turn' }
            $firstUser = $true
            $userText = Get-Text $content
            $item = $userText -cmatch '(?m)^Task:\s*\r?\n/pstack:poteto-mode\r?$'
            if (-not $item) { return 'unrelated' }
        }
        elseif ($firstUser -and $entry.type -eq 'assistant') {
            foreach ($block in @($entry.message.content)) {
                if ($block.type -eq 'tool_use' -and $block.name -ceq 'Skill' -and $block.input.skill -ceq 'pstack:poteto-mode') { $success = $true }
                if ($block.type -eq 'text' -and [string]$block.text -cmatch '(?ms)^ {0,3}(`{3,}|~{3,})[^\r\n]*\r?\n(?:(?!\1).)*?^/pstack:poteto-mode(?:[ \t\r]|$)(?:(?!\1).)*?^ {0,3}\1[ \t]*\r?$') { $success = $true }
            }
        }
    }
    if (-not $firstUser) { throw 'No user message in transcript' }
    if ($success -and $launched) { return 'first-turn-pass: Launching skill: pstack:poteto-mode' }
    if ($success) { return 'first-turn-pass' }
    return 'first-turn-missing'
}

function Invoke-SelfTest {
    $root = Join-Path ([IO.Path]::GetTempPath()) ('poteto-' + [guid]::NewGuid().ToString('N'))
    $oldRoot = $env:CLAUDE_PROJECT_DIR
    $oldConfig = $env:CLAUDE_CONFIG_DIR
    try {
        [void](New-Item -ItemType Directory -Path $root -Force)
        $env:CLAUDE_PROJECT_DIR = $root
        & git init -q $root
        $env:CLAUDE_CONFIG_DIR = Join-Path $root 'claude'
        [void](New-Item -ItemType Directory -Path (Join-Path $root 'tools') -Force)
        $testScript = Join-Path $root 'tools/poteto-gate.ps1'
        Copy-Item -LiteralPath $PSCommandPath -Destination $testScript
        $shell = (Get-Process -Id $PID).Path
        $transcript = Join-Path $root 'transcript.jsonl'
        $user = @{ type='user'; message=@{ content="wrapper`nTask:`n/pstack:poteto-mode`nParent: director`nBuild with Codex`nYou are the item chat" } }
        $skill = @{ type='assistant'; message=@{ content=@(@{ type='tool_use'; name='Skill'; input=@{ skill='pstack:poteto-mode' } }) } }
        $fenced = @{ type='assistant'; message=@{ content=@(@{ type='text'; text="Please run:`n``````text`n/pstack:poteto-mode Loop16: work the brief`n``````" }) } }
        $plain = @{ type='assistant'; message=@{ content=@(@{ type='text'; text='I will begin.' }) } }
        $second = @{ type='user'; message=@{ content='next turn' } }
        function Check([string]$Name, [string]$TestMode, [string]$InputJson, [int]$Expected, [string]$ExpectedText = '', [bool]$TestLogOnly = $false) {
            $arguments = @('-NoProfile', '-File', $testScript, '-Mode', $TestMode)
            if ($TestLogOnly) { $arguments += '-LogOnly' }
            $previous = $ErrorActionPreference; $ErrorActionPreference = 'Continue'
            try { $output = $InputJson | & $shell @arguments 2>&1; $code = $LASTEXITCODE } finally { $ErrorActionPreference = $previous }
            if ($code -ne $Expected -or (-not $ExpectedText -and $output) -or ($ExpectedText -and ($output -join "`n") -notmatch $ExpectedText)) { throw "Selftest failed: $Name (exit $code): $output" }
        }
        function Json($Value) { return ($Value | ConvertTo-Json -Depth 20 -Compress) }
        $valid = "/pstack:poteto-mode`nYour first action is a Skill tool call with skill pstack:poteto-mode`nParent: director`nBuild with Codex`nYou are the item chat"
        Check 'valid brief' Brief (Json @{tool_input=@{prompt=$valid}}) 0
        $install = Join-Path $root 'claude/plugins/pstack'
        $skillFile = Join-Path $install 'skills/poteto-mode/SKILL.md'
        [void](New-Item -ItemType Directory -Path (Split-Path -Parent $skillFile) -Force)
        [IO.File]::WriteAllText((Join-Path $root 'claude/plugins/installed_plugins.json'), (Json @{plugins=@{'pstack@cursor-plugins'=@(@{projectPath=$root; installPath=$install})}}))
        [IO.File]::WriteAllText($skillFile, "---`ndisable-model-invocation: true`n---`n")
        Check 'locked skill warns' Brief (Json @{tool_input=@{prompt=$valid; cwd=$root}; cwd=$root}) 0 'user-only again'
        [IO.File]::WriteAllText($skillFile, "---`nname: poteto-mode`n---`n")
        Check 'unlocked skill is quiet' Brief (Json @{tool_input=@{prompt=$valid; cwd=$root}}) 0
        $template = [IO.File]::ReadAllText((Join-Path (Split-Path -Parent $PSScriptRoot) '.coord/templates/subchat.md'))
        Check 'template brief' Brief (Json @{tool_input=@{prompt=$template}}) 0
        $named = $valid + ' for `Loop21-test-item`'
        Check 'missing row' Brief (Json @{tool_input=@{prompt=$named}}) 0 'Loop21-test-item'
        Check 'missing row log-only' Brief (Json @{tool_input=@{prompt=$named}}) 0 '' $true
        [void](New-Item -ItemType Directory -Path (Join-Path $root '.coord') -Force)
        [IO.File]::WriteAllText((Join-Path $root '.coord/pending.md'), "| Loop21-test-item | scope | Low | S | request |`n")
        Check 'existing row' Brief (Json @{tool_input=@{prompt=$named}}) 0
        [IO.File]::WriteAllText((Join-Path $root '.coord/pending.md'), "| &nbsp;&nbsp;Loop21-test-item | Child of Loop21: scope | Low | S | request |`n")
        Check 'indented existing row' Brief (Json @{tool_input=@{prompt=$named}}) 0
        Check 'bad first line' Brief (Json @{tool_input=@{prompt="prefix`n$valid"}}) 0 'subchat.md'
        Check 'lowercase marker with bad first line' Brief (Json @{tool_input=@{prompt="you are the item chat for Loop16-poteto-trigger; begin Findings"}}) 0 'subchat.md'
        Check 'bad second line' Brief (Json @{tool_input=@{prompt="/pstack:poteto-mode`nwrong`nParent: director`nBuild with Codex`nYou are the item chat"}}) 0 'subchat.md'
        Check 'sub-chat wording' Brief (Json @{tool_input=@{prompt='You are a sub-chat'}}) 0 'subchat.md'
        Check 'missing Codex' Brief (Json @{tool_input=@{prompt=($valid -replace 'Build with Codex', 'Build')}}) 0 'subchat.md'
        Check 'opt-out' Brief (Json @{tool_input=@{prompt='No pstack: user requested otherwise'}}) 0
        Check 'grandchild handoff' Brief (Json @{tool_name='mcp__ccd_session__hand_off_to_session';tool_input=@{prompt=$valid;cwd=$root}}) 0
        Check 'outside repo' Brief (Json @{tool_input=@{prompt='bad';cwd=[IO.Path]::GetTempPath()}}) 0
        Check 'log-only brief' Brief (Json @{tool_input=@{prompt="wrong`nParent: director`nBuild with Codex`nYou are the item chat"}}) 0 '' $true
        Check 'garbage' Brief '{' 0
        $stop = Json @{ transcript_path=$transcript; stop_hook_active=$false }
        [IO.File]::WriteAllLines($transcript, @((Json $user), (Json $skill)))
        Check 'skill' Stop $stop 0
        [IO.File]::WriteAllLines($transcript, @((Json $user), (Json $fenced)))
        Check 'fenced fallback' Stop $stop 0
        $fencedSuffix = @{ type='assistant'; message=@{ content=@(@{ type='text'; text="Please run:`n``````text`n/pstack:poteto-mode-unavailable`n``````" }) } }
        [IO.File]::WriteAllLines($transcript, @((Json $user), (Json $fencedSuffix)))
        Check 'fenced command suffix' Stop $stop 2 '/pstack:poteto-mode'
        $fencedBare = @{ type='assistant'; message=@{ content=@(@{ type='text'; text="Please run:`r`n``````text`r`n/pstack:poteto-mode`r`n``````" }) } }
        [IO.File]::WriteAllLines($transcript, @((Json $user), (Json $fencedBare)))
        Check 'fenced bare command with CRLF' Stop $stop 0
        [IO.File]::WriteAllLines($transcript, @((Json $user), (Json $plain)))
        Check 'missing first turn' Stop $stop 2 '/pstack:poteto-mode'
        [IO.File]::WriteAllLines($transcript, @((Json $user), (Json $plain), '{"type":"user","is\u004deta":true,"message":{"content":"Base directory for this skill"}}'))
        Check 'escaped metadata does not hide missing launch' Stop $stop 2 '/pstack:poteto-mode'
        [IO.File]::WriteAllLines($transcript, @((Json $user), (Json $plain), '{"type":"user","message":{"content":[{"type":"tool\u005fresult","content":"result"}]}}'))
        Check 'escaped tool result does not hide missing launch' Stop $stop 2 '/pstack:poteto-mode'
        [IO.File]::WriteAllLines($transcript, @((Json $user), (Json $plain), (Json $second), (Json $skill)))
        Check 'later turn' Stop $stop 0
        [IO.File]::WriteAllLines($transcript, @('{"type":"user","message":{"content":"first"}}', 'not-json', '{"type":"user","message":{"content":"second"}}'))
        $Mode = 'Stop'
        if ((Get-Verdict @{transcript_path=$transcript; stop_hook_active=$false}) -ne 'past-first-turn') { throw 'later turn before JSON parsing' }
        $meta = @{ type='user'; isMeta=$true; message=@{ content=@(@{ type='text'; text='Base directory for this skill' }) } }
        [IO.File]::WriteAllLines($transcript, @((Json $user), (Json $skill), (Json $meta), (Json $plain)))
        Check 'skill text is not a turn' Stop $stop 0
        [IO.File]::WriteAllLines($transcript, @((Json $user), (Json $meta), (Json $plain)))
        Check 'meta does not hide a missing launch' Stop $stop 2 '/pstack:poteto-mode'
        Check 'active guard' Stop (Json @{ transcript_path=$transcript; stop_hook_active=$true }) 0
        Check 'unreadable transcript' Stop (Json @{ transcript_path=(Join-Path $root 'missing'); stop_hook_active=$false }) 0
        [IO.File]::WriteAllLines($transcript, @((Json @{type='user';message=@{content='hello'}}), (Json $plain)))
        Check 'unrelated chat' Stop $stop 0
        Write-Output 'POTETO GATE SELFTEST PASS'
    }
    finally { $env:CLAUDE_PROJECT_DIR = $oldRoot; $env:CLAUDE_CONFIG_DIR = $oldConfig; Remove-Item -LiteralPath $root -Recurse -Force -ErrorAction SilentlyContinue }
}

if ($SelfTest) {
    try { Invoke-SelfTest; exit 0 } catch { [Console]::Error.WriteLine($_.Exception.Message); exit 1 }
}
try {
    $hook = [Console]::In.ReadToEnd() | ConvertFrom-Json
    $verdict = Get-Verdict $hook
    try { Write-GateLog "$verdict$(if ($LogOnly) { ' (log-only)' })" } catch { }
    if (-not $LogOnly -and $verdict -eq 'bad-brief') { Write-Warn $briefReason; exit 0 }
    if (-not $LogOnly -and $verdict -like 'missing-row:*') { Write-Warn "Missing STATUS or pending row for $($verdict.Substring(12)); add it before dispatch."; exit 0 }
    if (-not $LogOnly -and $verdict -like 'locked-skills:*') { Write-Warn "pstack skills are user-only again ($($verdict.Substring(14))); a launched chat cannot load them. Before dispatch, give the user this command to run in PowerShell, and never run it yourself: $(Get-UnlockCommand $verdict.Substring(14) $script:skillsDir)"; exit 0 }
    if (-not $LogOnly -and $verdict -eq 'first-turn-missing') { [Console]::Error.WriteLine($fallback); exit 2 }
    exit 0
}
catch {
    try { Write-GateLog "error: $($_.Exception.Message -replace '[\r\n]+', ' ')" } catch { }
    exit 0
}
