[CmdletBinding()]
param([ValidateSet('Prompt','Tool')][string]$Mode, [switch]$SelfTest)
if ($env:ANTINOTEPAD_LOOP -cne '1' -and -not $SelfTest) { exit 0 }
$ErrorActionPreference = 'Stop'
$root = if ($env:CLAUDE_PROJECT_DIR) { [IO.Path]::GetFullPath($env:CLAUDE_PROJECT_DIR) } else { Split-Path -Parent $PSScriptRoot }
$script:clock = [Diagnostics.Stopwatch]::StartNew()
Add-Type -TypeDefinition @'
using System;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Collections.Generic;
public static class GuardScanner {
    public static string[] Read(string path, Stopwatch clock) {
        var rows = new List<string>();
        string first = null, title = null, compact = null, usage = null;
        bool valid = false; int count = 0;
        FileStream opened;
        try { opened = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete); }
        catch (FileNotFoundException) { return rows.ToArray(); }
        catch (DirectoryNotFoundException) { return rows.ToArray(); }
        using (var stream = opened)
        using (var reader = new StreamReader(stream)) {
            string line;
            while ((line = reader.ReadLine()) != null) {
                if ((++count & 1023) == 0 && clock.ElapsedMilliseconds >= 9500) throw new TimeoutException("Transcript scan deadline exceeded");
                if (valid && !line.Contains("usage") && !line.Contains("compact_boundary") && !line.Contains("custom-title") && !(first == null && line.Contains("user"))) continue;
                try {
                    using (var doc = JsonDocument.Parse(line)) {
                        var e = doc.RootElement; JsonElement v, m;
                        valid = true;
                        if (e.ValueKind != JsonValueKind.Object || !e.TryGetProperty("type", out v) || v.ValueKind != JsonValueKind.String) continue;
                        string type = v.GetString();
                        if (type == "custom-title") title = line;
                        else if (type == "system" && e.TryGetProperty("subtype", out v) && v.ValueKind == JsonValueKind.String && v.GetString() == "compact_boundary") { compact = line; usage = null; }
                        else if (type == "assistant" && (!e.TryGetProperty("isSidechain", out v) || v.ValueKind != JsonValueKind.True) && e.TryGetProperty("message", out m) && m.ValueKind == JsonValueKind.Object && m.TryGetProperty("usage", out v) && v.ValueKind == JsonValueKind.Object) {
                            long sum = 0, n; JsonElement t;
                            foreach (var key in new[]{"input_tokens", "cache_creation_input_tokens", "cache_read_input_tokens"}) if (v.TryGetProperty(key, out t) && t.ValueKind == JsonValueKind.Number && t.TryGetInt64(out n)) sum += n;
                            if (sum > 0) usage = line;
                        } else if (type == "user" && first == null && (!e.TryGetProperty("isMeta", out v) || v.ValueKind != JsonValueKind.True) && e.TryGetProperty("message", out m) && m.ValueKind == JsonValueKind.Object && m.TryGetProperty("content", out v)) {
                            string text = "";
                            if (v.ValueKind == JsonValueKind.String) text = v.GetString();
                            else if (v.ValueKind == JsonValueKind.Array) foreach (var part in v.EnumerateArray()) { JsonElement t, x; if (part.ValueKind == JsonValueKind.Object && part.TryGetProperty("type", out t) && t.ValueKind == JsonValueKind.String && t.GetString() == "text" && part.TryGetProperty("text", out x) && x.ValueKind == JsonValueKind.String) text += x.GetString() + "\n"; }
                            if (Regex.Replace(text, "<system-reminder>.*?</system-reminder>", "", RegexOptions.Singleline | RegexOptions.IgnoreCase).Trim().Length > 0) first = line;
                        }
                    }
                } catch (JsonException) { }
            }
            if (!valid && stream.Length > 0) throw new InvalidDataException("Transcript contains no parseable entries");
        }
        if (first != null) rows.Add(first);
        if (title != null) rows.Add(title);
        if (compact != null) rows.Add(compact);
        if (usage != null) rows.Add(usage);
        return rows.ToArray();
    }
}
'@

function Read-Log([string]$Path, [bool]$Full = $false) {
    $entries = @([GuardScanner]::Read($Path, $script:clock) | ForEach-Object { ConvertFrom-Json -InputObject $_ })
    return ,$entries
}
function Get-Size($Entries) {
    for ($i = $Entries.Count - 1; $i -ge 0; $i--) {
        $e = $Entries[$i]
        if ($e.type -eq 'system' -and $e.subtype -eq 'compact_boundary') { return 0 }
        if ($e.type -eq 'assistant' -and -not $e.isSidechain -and $e.message.usage) {
            $u = $e.message.usage
            $sum = [long]$u.input_tokens + [long]$u.cache_creation_input_tokens + [long]$u.cache_read_input_tokens
            if ($sum -gt 0) { return $sum }
        }
    }
    return -1
}
function Log-Event([string]$Event, [string]$Session, [long]$Size, [string]$Reason = '') {
    try {
    $Reason = $Reason -replace '[\r\n\t]+', ' '
    $folder = Join-Path $root 'build'; [void](New-Item -ItemType Directory $folder -Force)
    [IO.File]::AppendAllText((Join-Path $folder 'chat-guard.log'), "$(Get-Date -Format o)`t$Event`t$Session`t$Size`t$Reason`n")
    } catch { }
}
function Get-Advice($Entries) {
    $title = ''; $first = ''; $compacted = $false
    foreach ($e in $Entries) {
        if ($e.type -eq 'custom-title') { $title = [string]$e.customTitle }
        if ($e.type -eq 'system' -and $e.subtype -eq 'compact_boundary') { $compacted = $true }
        if (-not $first -and $e.type -eq 'user' -and -not $e.isMeta) {
            if ($e.message.content -is [string]) { $first = $e.message.content }
            else { $first = (@($e.message.content | Where-Object type -eq 'text' | ForEach-Object text) -join "`n") }
            $first = ([regex]::Replace($first, '(?is)<system-reminder>.*?</system-reminder>', '')).Trim()
        }
    }
    $id = ''; if ($title -match '((?:Loop|A|D|T|L)\d+[A-Za-z0-9]*(?:-[a-z0-9]+)+)') { $id = $Matches[1] }
    elseif ($first -match '(?m)^ID:\s*((?:Loop|A|D|T|L)\d+[A-Za-z0-9]*(?:-[a-z0-9]+)+)') { $id = $Matches[1] }
    $card = $null; $phase = ''; $worktree = ''; $branch = ''; $directorLine = ''
    if ($id) {
        $candidates = @(Get-ChildItem -Path (Join-Path $root ".claude/worktrees/*/$id/.coord/tasks/$id.md") -File -ErrorAction SilentlyContinue)
        if ($candidates.Count) { $card = $candidates[0].FullName }
        elseif (Test-Path -LiteralPath (Join-Path $root ".coord/tasks/$id.md")) { $card = Join-Path $root ".coord/tasks/$id.md" }
    }
    if ($card) {
        $content = Get-Content -LiteralPath $card -Raw
        foreach ($section in @('Request','Findings','Plan','Approve','Check','Hand test')) {
            $match = [regex]::Match($content, "(?ms)^## $([regex]::Escape($section))\s*\r?\n(.*?)(?=^## |\z)")
            if ($match.Success -and $match.Groups[1].Value.Trim() -and $match.Groups[1].Value.Trim() -notmatch '^<[^>]+>$' -and $match.Groups[1].Value.Trim() -notmatch '^\(?pending\)?$') { $phase = $section }
        }
        if ($content -match '(?m)^\s*(?:-\s*)?(?:\*\*)?Branch:(?:\*\*)?\s*(.+)$') { $branch = $Matches[1].Trim() }
        if ($content -match '(?m)^\s*(?:-\s*)?(?:\*\*)?Director:(?:\*\*)?\s*(.+)$') { $directorLine = $Matches[1].Trim() }
        if ($card -match '^(.*?[\\/]\.claude[\\/]worktrees[\\/][^\\/]+[\\/][^\\/]+)[\\/]') { $worktree = $Matches[1] }
        elseif ($root -match '[\\/]\.claude[\\/]worktrees[\\/]') { $worktree = $root }
    } else { $id = '' }
    $directorTitle = $title -replace '^(?:\[[^\]]+\]\s*)+', ''
    $notes = $null
    if ($directorTitle -match '^(Master \d+|Loop Hub \d+|Roadmap Hub \d+|PStack Manager)') {
        $slug = ($Matches[1].ToLowerInvariant() -replace '[^a-z0-9]+','-').Trim('-')
        $candidate = Join-Path $root ".coord/directors/$slug.md"
        if (Test-Path -LiteralPath $candidate) { $notes = $candidate }
    }
    $newChat = $compacted -or $phase -in @('Plan','Check','Hand test')
    if ($newChat) {
        if ($id) { $text = "/pstack:poteto-mode`nContinue $id from its card $card. Phase: $phase."; if ($worktree) { $text += " Worktree: $worktree." }; if ($directorLine) { $text += " Director: $directorLine." } }
        elseif ($notes) { $text = "Read $notes and take over from $directorTitle." }
        else { $goal = $first.Substring(0, [Math]::Min(300, $first.Length)); $text = "Continue this goal: $goal" }
        return "Recommended: start a new chat from the main checkout $root; this phase is finished or the chat was already compacted.`n$text"
    }
    if ($id) { $keep = "$id; phase $phase; card $card; worktree $worktree; branch $branch; the user's decisions in their own words; open question; next step" }
    elseif ($notes) { $keep = "$directorTitle; notes $notes; open items; decisions; next step" }
    else { $keep = 'goal; user decisions; files changed; open question; next step' }
    return "Recommended: compact this chat; the current phase is still in progress.`n/compact Keep: $keep. Drop: file contents, command output, diffs, logs, finished detail."
}
function Invoke-Guard($Hook, [string]$HookMode) {
    if (-not $HookMode -or -not $Hook.session_id -or -not $Hook.transcript_path -or [string]$Hook.session_id -notmatch '^[a-zA-Z0-9_-]+$') { throw 'Missing or invalid hook input' }
    if ($HookMode -eq 'Prompt' -and $null -eq $Hook.prompt) { throw 'Missing prompt' }
    if ($HookMode -eq 'Tool' -and -not $Hook.tool_name) { throw 'Missing tool name' }
    if ($HookMode -eq 'Tool' -and $Hook.agent_id) { return }
    $limits = @(160000,200000,220000,40000)
    if ($env:ANTINOTEPAD_CHAT_LIMITS) {
        $parts = $env:ANTINOTEPAD_CHAT_LIMITS -split ','
        if ($parts.Count -ne 4) { throw 'Invalid limits' }
        $limits = @($parts | ForEach-Object { [long]::Parse($_) })
        if ($limits[0] -lt 0 -or $limits[1] -le $limits[0] -or $limits[2] -lt $limits[1] -or $limits[3] -le 0) { throw 'Invalid limits' }
    }
    if ($HookMode -eq 'Tool') {
        if ($Hook.tool_name -in @('SendMessage','ToolSearch','mcp__ccd_session_mgmt__set_session_title') -or $Hook.tool_name -like 'mcp__ccd_turn__*') { return }
        if ($Hook.tool_name -in @('Edit','Write') -and $Hook.tool_input.file_path) {
            $path = [IO.Path]::GetFullPath([string]$Hook.tool_input.file_path, $root)
            $relative = [IO.Path]::GetRelativePath($root, $path)
            if (-not [IO.Path]::IsPathRooted($relative) -and $relative -notmatch '^\.\.([\\/]|$)' -and $relative -match '(^|[\\/])\.coord[\\/]') { return }
        }
    }
    $entries = Read-Log $Hook.transcript_path
    $size = Get-Size $entries
    if ($size -lt 0) { $size = 0 }
    $machine = $false
    if ($HookMode -eq 'Prompt') {
        $clean = [regex]::Replace([string]$Hook.prompt, '(?is)^\s*(?:<system-reminder>.*?</system-reminder>\s*)*', '')
        $machine = $clean -match '^(?:<task-notification|<cross-session-message|<agent-message|Another Claude session sent a message:|<side-sessions-event|<ci-monitor-event|<scheduled-task)'
        if ($machine) {
            Log-Event 'machine pass' $Hook.session_id $size
            if ($size -ge $limits[0]) { return @{systemMessage="Chat size: $([math]::Floor($size/1000))k; block at $([math]::Floor($limits[1]/1000))k."} }
            return
        }
    }
    $statePath = Join-Path $root "build/chat-guard/$($Hook.session_id).json"
    [void](New-Item -ItemType Directory (Split-Path -Parent $statePath) -Force)
    $lock = $null; $wait = [Diagnostics.Stopwatch]::StartNew()
    while (-not $lock) {
        try { $lock = [IO.File]::Open("$statePath.lock", 'OpenOrCreate', 'ReadWrite', 'None') }
        catch [IO.IOException] { if ($wait.ElapsedMilliseconds -ge 2500) { throw 'Session lock timed out' }; Start-Sleep -Milliseconds 40 }
    }
    try {
    $state = @{overrideUntil=0; saved=@()}
    if (Test-Path -LiteralPath $statePath) {
        $state = Get-Content -LiteralPath $statePath -Raw | ConvertFrom-Json -AsHashtable
        if ($null -eq $state -or -not $state.ContainsKey('overrideUntil') -or -not $state.ContainsKey('saved') -or $state.saved -isnot [array]) { throw 'Invalid guard state' }
        $state.overrideUntil = [long]$state.overrideUntil
    }
    if ($size -lt $limits[1] -and $state.overrideUntil -ne 0) { $state.overrideUntil = 0; Save-State $statePath $state }
    if ($HookMode -eq 'Tool') {
        $threshold = if ($state.overrideUntil -gt 0) { $state.overrideUntil + $limits[2] - $limits[1] } else { $limits[2] }
        if ($size -ge $threshold) { Log-Event 'tool deny' $Hook.session_id $size; return @{hookSpecificOutput=@{hookEventName='PreToolUse';permissionDecision='deny';permissionDecisionReason='Stop, summarize where things stand, and tell the user to compact or type continue past limit.'}} }
        return
    }
    if ($size -ge $limits[1] -and ([string]$Hook.prompt).Trim() -ieq 'continue past limit') {
        $state.overrideUntil = $size + $limits[3]; $messages = @($state.saved)
        Log-Event 'override' $Hook.session_id $size
        $lines = foreach ($m in $messages) { if ([string]$m.text -match '^\s*/|<command-name>') { "A refused slash command must be typed again by the user: $($m.text)" } else { "Refused message: $($m.text)" } }
        $context = if ($messages.Count) { "The limit is lifted. Carry on with these refused messages in order; do not execute slash commands, ask the user to type them again:`n$($lines -join "`n")" } else { 'The chat size limit is lifted.' }
        $response = @{hookSpecificOutput=@{hookEventName='UserPromptSubmit';additionalContext=$context}}
        $state.saved = @(); Save-State $statePath $state
        return $response
    }
    if ($size -ge $limits[1] -and $size -ge $state.overrideUntil) {
        $state.saved = @($state.saved) + @(@{at=(Get-Date -Format o);size=$size;text=[string]$Hook.prompt}); Save-State $statePath $state
        Log-Event 'block' $Hook.session_id $size
        $advice = "Recommended: compact this chat; the current phase is still in progress.`n/compact Keep: goal; user decisions; files changed; open question; next step. Drop: file contents, command output, diffs, logs, finished detail."
        try { if ($script:clock.ElapsedMilliseconds -lt 9000) { $advice = Get-Advice $entries } } catch { }
        return @{decision='block';reason="Chat size $([math]::Floor($size/1000))k; limit $([math]::Floor($limits[1]/1000))k.`n$advice`nOr type exactly: continue past limit (+$([math]::Floor($limits[3]/1000))k, brings this message back)."}
    }
    if ($size -ge $limits[0]) {
        $blockAt = if ($state.overrideUntil -gt 0) { $state.overrideUntil } else { $limits[1] }
        $notice = "Chat size: $([math]::Floor($size/1000))k; block at $([math]::Floor($blockAt/1000))k."
        return @{systemMessage=$notice;hookSpecificOutput=@{hookEventName='UserPromptSubmit';additionalContext="End your reply with this one line: $notice"}}
    }
    } finally { $lock.Dispose() }
}
function Save-State([string]$Path, $State) {
    [void](New-Item -ItemType Directory (Split-Path -Parent $Path) -Force)
    $temp = "$Path.$([guid]::NewGuid().ToString('N')).tmp"
    try { [IO.File]::WriteAllText($temp, ($State | ConvertTo-Json -Depth 20 -Compress), [Text.UTF8Encoding]::new($false)); [IO.File]::Move($temp, $Path, $true) } finally { if ([IO.File]::Exists($temp)) { [IO.File]::Delete($temp) } }
}
function Invoke-SelfTest {
    $script:root = Join-Path ([IO.Path]::GetTempPath()) ('chat-guard-' + [guid]::NewGuid().ToString('N'))
    $oldLimits = $env:ANTINOTEPAD_CHAT_LIMITS
    try {
        [void](New-Item -ItemType Directory $root -Force)
        $env:ANTINOTEPAD_CHAT_LIMITS = '16,20,22,4'
        $path = Join-Path $root 'log.jsonl'
        $hook = @{session_id='test';transcript_path=$path;prompt='hello';tool_name='Bash';tool_input=@{}}
        function Set-Usage([int]$Size, [bool]$Compact = $false) {
            $rows = @(@{type='user';message=@{content='goal'}}, @{type='assistant';message=@{usage=@{input_tokens=$Size}}})
            if ($Compact) { $rows += @{type='system';subtype='compact_boundary'} }
            $rows | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        }
        function Assert-Case([string]$Name, [bool]$Ok) { if (-not $Ok) { throw "FAIL: $Name" }; Write-Output "PASS: $Name" }
        Set-Usage 15; Assert-Case 'under' ($null -eq (Invoke-Guard $hook Prompt))
        Set-Usage 16; $r = Invoke-Guard $hook Prompt; Assert-Case 'warn' ($r.systemMessage -and $r.hookSpecificOutput.additionalContext)
        Set-Usage 20; $r = Invoke-Guard $hook Prompt; Assert-Case 'block and compact recommendation' ($r.decision -eq 'block' -and $r.reason -match '/compact Keep:')
        $hook.prompt='/merge-task Loop1-test'; [void](Invoke-Guard $hook Prompt)
        $hook.prompt=' CONTINUE PAST LIMIT '; $r = Invoke-Guard $hook Prompt
        Assert-Case 'override returns saved messages and slash command' ($r.hookSpecificOutput.additionalContext -match 'hello' -and $r.hookSpecificOutput.additionalContext -match 'typed again')
        $hook.prompt='again'; Set-Usage 23; Assert-Case 'override active' ($null -ne (Invoke-Guard $hook Prompt).systemMessage)
        Set-Usage 24; Assert-Case 'override expiry' ((Invoke-Guard $hook Prompt).decision -eq 'block')
        Set-Usage 24 $true; Assert-Case 'compaction zero' ($null -eq (Invoke-Guard $hook Prompt))
        Set-Usage 24; foreach ($tag in @('<task-notification','<cross-session-message','<agent-message','Another Claude session sent a message:','<side-sessions-event','<ci-monitor-event','<scheduled-task')) {
            $hook.prompt=" <system-reminder>x</system-reminder> $tag test"; $r=Invoke-Guard $hook Prompt; Assert-Case "machine $tag" ($r.systemMessage -and -not $r.decision)
        }
        $state = Get-Content -LiteralPath (Join-Path $root 'build/chat-guard/test.json') -Raw | ConvertFrom-Json; Assert-Case 'machine never saved' (@($state.saved).Count -eq 1)
        $rows = @(@{type='user';message=@{content='goal'}},@{type='system';subtype='compact_boundary'},@{type='assistant';message=@{usage=@{input_tokens=24}}})
        $rows | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        $hook.prompt='new'; $r=Invoke-Guard $hook Prompt; Assert-Case 'new chat recommendation' ($r.reason -match 'start a new chat')
        $hook.session_id='tool'; $hook.tool_name='Bash'; $r=Invoke-Guard $hook Tool; Assert-Case 'tool deny' ($r.hookSpecificOutput.permissionDecision -eq 'deny')
        foreach ($name in @('SendMessage','ToolSearch','mcp__ccd_turn__status','mcp__ccd_session_mgmt__set_session_title')) { $hook.tool_name=$name; Assert-Case "tool allow $name" ($null -eq (Invoke-Guard $hook Tool)) }
        $hook.tool_name='Edit'; $hook.tool_input=@{file_path=(Join-Path $root '.coord/tasks/test.md')}; Assert-Case 'coord allow' ($null -eq (Invoke-Guard $hook Tool))
        $hook.tool_input.file_path=Join-Path $root 'outside.txt'; Assert-Case 'outside coord denied' ((Invoke-Guard $hook Tool).hookSpecificOutput.permissionDecision -eq 'deny')
        $hook.agent_id='child'; Assert-Case 'subagent skipped' ($null -eq (Invoke-Guard $hook Tool)); $hook.Remove('agent_id')
        [void](New-Item -ItemType Directory (Join-Path $root '.coord/directors') -Force)
        [IO.File]::WriteAllText((Join-Path $root '.coord/directors/loop-hub-6.md'), 'notes')
        $advice=Get-Advice @(@{type='custom-title';customTitle='[LP] Loop Hub 6 · x'})
        Assert-Case 'director slug uses matched name' ($advice -match 'loop-hub-6\.md')
        $advice=Get-Advice @(@{type='user';isMeta=$true;message=@{content='wrong'}},@{type='user';message=@{content='<system-reminder>hidden</system-reminder>'}},@{type='user';message=@{content='<system-reminder>hidden</system-reminder> real goal'}},@{type='system';subtype='compact_boundary'})
        Assert-Case 'first user strips reminders and skips meta' ($advice -match 'real goal' -and $advice -notmatch 'hidden|wrong')
        [void](New-Item -ItemType Directory (Join-Path $root '.coord/tasks') -Force)
        [IO.File]::WriteAllText((Join-Path $root '.coord/tasks/Loop1-test.md'), "## Plan`nfilled`n")
        $advice=Get-Advice @(@{type='custom-title';customTitle='Loop1-test'})
        Assert-Case 'empty new chat fields omitted' ($advice -match 'Continue Loop1-test' -and $advice -notmatch 'Worktree:|Director:')
        $hook.transcript_path=Join-Path $root 'missing'; $hook.prompt='hello'
        $oldLoop=$env:ANTINOTEPAD_LOOP; $oldRoot=$env:CLAUDE_PROJECT_DIR
        try {
            $env:ANTINOTEPAD_LOOP='1'; $env:CLAUDE_PROJECT_DIR=$root
            $hook.transcript_path=$path; $hook.session_id='parallel'; Set-Usage 24
            $processes = @()
            foreach ($message in @('parallel one','parallel two')) {
                $hook.prompt=$message
                $start = [Diagnostics.ProcessStartInfo]::new((Get-Process -Id $PID).Path)
                foreach ($arg in @('-NoProfile','-File',$PSCommandPath,'-Mode','Prompt')) { $start.ArgumentList.Add($arg) }
                $start.RedirectStandardInput=$true; $start.RedirectStandardOutput=$true; $start.UseShellExecute=$false
                $proc=[Diagnostics.Process]::Start($start)
                $proc.StandardInput.WriteLine(($hook | ConvertTo-Json -Depth 10 -Compress)); $proc.StandardInput.Close()
                $processes += $proc
            }
            foreach ($proc in $processes) { $answer=$proc.StandardOutput.ReadToEnd(); $proc.WaitForExit(); Assert-Case 'parallel blocked' ($answer -match '"decision":"block"'); $proc.Dispose() }
            $saved = Get-Content -LiteralPath (Join-Path $root 'build/chat-guard/parallel.json') -Raw | ConvertFrom-Json
            Assert-Case 'parallel messages retained' (@($saved.saved).Count -eq 2)
            $logLock = [IO.File]::Open((Join-Path $root 'build/chat-guard.log'), 'Open', 'ReadWrite', 'None')
            try { $hook.prompt='continue past limit'; $answer=($hook | ConvertTo-Json -Depth 10 -Compress) | & (Get-Process -Id $PID).Path -NoProfile -File $PSCommandPath -Mode Prompt }
            finally { $logLock.Dispose() }
            Assert-Case 'locked event log hands back' ("$answer" -match 'parallel one' -and "$answer" -match 'parallel two')
            $large = Join-Path $root 'large.jsonl'
            $writer = [IO.StreamWriter]::new($large)
            try { $writer.WriteLine('{"type":"assistant","message":{"usage":{"input_tokens":24}}}'); for ($i=0; $i -lt 600000; $i++) { $writer.WriteLine('{"type":"user","message":{"content":"x"}}') } } finally { $writer.Dispose() }
            $hook.transcript_path=$large; $hook.session_id='large'; $hook.prompt='large test'
            $timer=[Diagnostics.Stopwatch]::StartNew(); $answer=($hook | ConvertTo-Json -Depth 10 -Compress) | & (Get-Process -Id $PID).Path -NoProfile -File $PSCommandPath -Mode Prompt; $timer.Stop()
            Assert-Case 'large log under ten seconds' ($timer.Elapsed.TotalSeconds -lt 10 -and "$answer" -match '"decision":"block"')
            $hook.transcript_path=Join-Path $root 'missing'; $hook.prompt='hello'
            $output = ($hook | ConvertTo-Json -Depth 10 -Compress) | & (Get-Process -Id $PID).Path -NoProfile -File $PSCommandPath -Mode Prompt
            Assert-Case 'missing log silent' (-not $output -and $LASTEXITCODE -eq 0)
            [IO.File]::WriteAllText($hook.transcript_path, 'garbage')
            $output = ($hook | ConvertTo-Json -Depth 10 -Compress) | & (Get-Process -Id $PID).Path -NoProfile -File $PSCommandPath -Mode Prompt
            Assert-Case 'broken log' ("$output" -match 'CHAT SIZE GUARD BROKEN' -and $LASTEXITCODE -eq 0)
            $env:ANTINOTEPAD_LOOP='0'; $output = '{}' | & (Get-Process -Id $PID).Path -NoProfile -File $PSCommandPath -Mode Prompt
            Assert-Case 'switch off silent' (-not $output -and $LASTEXITCODE -eq 0)
        } finally { $env:ANTINOTEPAD_LOOP=$oldLoop; $env:CLAUDE_PROJECT_DIR=$oldRoot }
    } finally { $env:ANTINOTEPAD_CHAT_LIMITS=$oldLimits; Remove-Item -LiteralPath $root -Recurse -Force -ErrorAction SilentlyContinue }
}
if ($SelfTest) { try { Invoke-SelfTest; exit 0 } catch { [Console]::Error.WriteLine($_.Exception.Message); exit 1 } }
try {
    try { $hook = [Console]::In.ReadToEnd() | ConvertFrom-Json -ErrorAction Stop } catch { throw 'Invalid hook JSON' }
    $result = Invoke-Guard $hook $Mode
    if ($result) { $result | ConvertTo-Json -Depth 20 -Compress }
} catch {
    $reason = $_.Exception.Message
    try { Log-Event 'error' 'unknown' 0 $reason } catch { }
    @{systemMessage="CHAT SIZE GUARD BROKEN: $reason"} | ConvertTo-Json -Compress
}
exit 0
