param([string]$Root = (Split-Path $PSScriptRoot -Parent), [switch]$SelfTest)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
function Get-Nudge([string]$Transcript, [string]$Id, [string]$Ledger) {
    if (-not $Id -or -not (Test-Path -LiteralPath $Transcript)) { return }
    if (Test-Path -LiteralPath $Ledger) {
        foreach ($line in [IO.File]::ReadLines($Ledger)) {
            $p = $line -split "`t"
            if ($p.Count -ge 5 -and $p[4] -cmatch ('^' + [regex]::Escape($Id) + '(?:-.*)?$')) { return }
        }
    }
    $count = 0
    foreach ($line in [IO.File]::ReadLines($Transcript)) {
        try {
            $e = $line | ConvertFrom-Json -AsHashtable
            if ($e.type -ne 'user' -or -not $e.message) { continue }
            $c = $e.message.content
            if ($c -is [string] -or @($c | Where-Object { $_ -is [System.Collections.IDictionary] -and $_.type -eq 'text' }).Count) { $count++ }
        } catch { continue }
    }
    if ($count -gt 0 -and $count % 10 -eq 0) { 'INFO: Ask the user: Hand the bulk to Codex? / Keep it here.' }
}
try {
    if ($SelfTest) {
        $tmp = Join-Path ([IO.Path]::GetTempPath()) ('codex-nudge-' + [guid]::NewGuid().ToString('N'))
        try {
            $null = New-Item -ItemType Directory -Path $tmp -Force
            $transcript = Join-Path $tmp 'session.jsonl'; $ledger = Join-Path $tmp 'usage.tsv'
            foreach ($n in 1..20) {
                [IO.File]::AppendAllText($transcript, '{"type":"user","message":{"content":"hello"}}' + "`n")
                $got = @(Get-Nudge $transcript 'A1-test' $ledger).Count
                if (($n -in @(10,20) -and $got -ne 1) -or ($n -notin @(10,20) -and $got -ne 0)) { throw "turn $n" }
            }
            [IO.File]::WriteAllText($ledger, "x`tdate`tquick`tm`tA1-test-plan`texit=0`n")
            if (@(Get-Nudge $transcript 'A1-test' $ledger).Count) { throw 'run' }
            'INFO: codex-nudge selftest pass.'
        } finally { Remove-Item -LiteralPath $tmp -Recurse -Force -ErrorAction SilentlyContinue }
        exit 0
    }
    if ($env:ANTINOTEPAD_LOOP -cne '1') { exit 0 }
    $hook = [Console]::In.ReadToEnd() | ConvertFrom-Json -AsHashtable
    $transcript = [string]$hook.transcript_path; $id = ''
    if ($hook.cwd -match '(?i)[\\/]\.claude[\\/]worktrees[\\/][^\\/]+[\\/]([^\\/]+)') { $id = $Matches[1] }
    if (-not $id -and (Test-Path -LiteralPath $transcript)) {
        foreach ($line in [IO.File]::ReadLines($transcript)) {
            if ($line -match '(?i)you are the item chat for\s+`?(?<id>[A-Z][A-Za-z0-9]*(?:-[a-z0-9]+)+)') { $id = $Matches.id; break }
        }
    }
    if (-not $PSBoundParameters.ContainsKey('Root')) {
        $common = & git -C $Root rev-parse --path-format=absolute --git-common-dir 2>$null
        if ($LASTEXITCODE -eq 0 -and $common) { $Root = Split-Path $common.Trim() -Parent }
    }
    Get-Nudge $transcript $id (Join-Path $Root '.coord/logs/usage.tsv')
} catch { if ($SelfTest) { "WARN: selftest failed: $($_.Exception.Message)" } }
exit 0
