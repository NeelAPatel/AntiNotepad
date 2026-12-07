[CmdletBinding()]
param([ValidateSet('Prompt','Tool')][string]$Mode, [switch]$SelfTest)
if ($env:ANTINOTEPAD_LOOP -cne '1' -and -not $SelfTest) { exit 0 }
if ($Mode -eq 'Tool' -and -not $SelfTest) { exit 0 }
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
function Invoke-Guard($Hook, [string]$HookMode) {
    if ($HookMode -eq 'Tool') { return }
    if (-not $Hook.session_id -or -not $Hook.transcript_path -or [string]$Hook.session_id -notmatch '^[a-zA-Z0-9_-]+$') { throw 'Missing or invalid hook input' }
    if ($null -eq $Hook.prompt) { throw 'Missing prompt' }
    $threshold = 160000
    if ($env:ANTINOTEPAD_CHAT_LIMITS) {
        $threshold = [long]::Parse($env:ANTINOTEPAD_CHAT_LIMITS)
        if ($threshold -lt 0) { throw 'Invalid warning threshold' }
    }
    $entries = Read-Log $Hook.transcript_path
    $size = Get-Size $entries
    if ($size -lt 0) { $size = 0 }
    if ($size -lt $threshold) { return }
    $notice = "Chat size: $([math]::Floor($size/1000))k."
    $clean = [regex]::Replace([string]$Hook.prompt, '(?is)^\s*(?:<system-reminder>.*?</system-reminder>\s*)*', '')
    $machine = $clean -match '^(?:<task-notification|<cross-session-message|<agent-message|Another Claude session sent a message:|<side-sessions-event|<ci-monitor-event|<scheduled-task)'
    if ($machine) { return @{systemMessage=$notice} }
    return @{systemMessage=$notice;hookSpecificOutput=@{hookEventName='UserPromptSubmit';additionalContext="End your reply with this one line: $notice"}}
}
function Invoke-SelfTest {
    $script:root = Join-Path ([IO.Path]::GetTempPath()) ('chat-guard-' + [guid]::NewGuid().ToString('N'))
    $oldLimit = $env:ANTINOTEPAD_CHAT_LIMITS
    $oldLoop = $env:ANTINOTEPAD_LOOP
    $oldRoot = $env:CLAUDE_PROJECT_DIR
    try {
        [void](New-Item -ItemType Directory $root -Force)
        $env:ANTINOTEPAD_CHAT_LIMITS = '16'
        $env:ANTINOTEPAD_LOOP = '1'
        $env:CLAUDE_PROJECT_DIR = $root
        $path = Join-Path $root 'log.jsonl'
        $hook = @{session_id='test';transcript_path=$path;prompt='hello';tool_name='Bash';tool_input=@{}}
        function Set-Usage([int]$Size, [bool]$Compact = $false) {
            $rows = @(@{type='user';message=@{content='goal'}}, @{type='assistant';message=@{usage=@{input_tokens=$Size}}})
            if ($Compact) { $rows += @{type='system';subtype='compact_boundary'} }
            $rows | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        }
        function Assert-Case([string]$Name, [bool]$Ok) { if (-not $Ok) { throw "FAIL: $Name" }; Write-Output "PASS: $Name" }
        Set-Usage 15; Assert-Case 'under threshold silent' ($null -eq (Invoke-Guard $hook Prompt))
        Set-Usage 16; $r=Invoke-Guard $hook Prompt; Assert-Case 'warn and reply request' ($r.systemMessage -eq 'Chat size: 0k.' -and $r.hookSpecificOutput.additionalContext -eq 'End your reply with this one line: Chat size: 0k.')
        Set-Usage 900000; $r=Invoke-Guard $hook Prompt; Assert-Case 'far over only warns' ($null -eq $r.decision -and $r.systemMessage -eq 'Chat size: 900k.')
        $hook.prompt='<task-notification>notice</task-notification>'; $r=Invoke-Guard $hook Prompt; Assert-Case 'machine notice only' ($r.systemMessage -and -not $r.hookSpecificOutput)
        $hook.prompt='hello'; Set-Usage 16 $true; Assert-Case 'compaction resets size' ($null -eq (Invoke-Guard $hook Prompt))
        Set-Usage 900000; Assert-Case 'tool silent before reading inputs' ($null -eq (Invoke-Guard @{} Tool))
        $hook.transcript_path=Join-Path $root 'missing'; Assert-Case 'missing log silent' ($null -eq (Invoke-Guard $hook Prompt))
        $hook.transcript_path=$path; [IO.File]::WriteAllText($path,'garbage'); $r=$null; try { $r=Invoke-Guard $hook Prompt } catch { $r=@{systemMessage="CHAT SIZE GUARD BROKEN: $($_.Exception.Message)"} }; Assert-Case 'broken log visible and fail open' ($r.systemMessage -match 'CHAT SIZE GUARD BROKEN')
        $large = Join-Path $root 'large.jsonl'; $writer=[IO.StreamWriter]::new($large)
        try { $writer.WriteLine('{"type":"assistant","message":{"usage":{"input_tokens":900000}}}'); for($i=0;$i -lt 600000;$i++){ $writer.WriteLine('{"type":"user","message":{"content":"x"}}') } } finally { $writer.Dispose() }
        $hook.transcript_path=$large; $timer=[Diagnostics.Stopwatch]::StartNew(); $r=Invoke-Guard $hook Prompt; $timer.Stop(); Assert-Case 'large log under ten seconds' ($timer.Elapsed.TotalSeconds -lt 10 -and $r.systemMessage -eq 'Chat size: 900k.')
        $env:ANTINOTEPAD_LOOP='0'; $output = '{}' | & (Get-Process -Id $PID).Path -NoProfile -File $PSCommandPath -Mode Prompt; Assert-Case 'switch off silent' (-not $output -and $LASTEXITCODE -eq 0)
    } finally { $env:ANTINOTEPAD_CHAT_LIMITS=$oldLimit; $env:ANTINOTEPAD_LOOP=$oldLoop; $env:CLAUDE_PROJECT_DIR=$oldRoot; Remove-Item -LiteralPath $root -Recurse -Force -ErrorAction SilentlyContinue }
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
