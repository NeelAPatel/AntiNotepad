param([string]$Task, [string]$Root = (Split-Path $PSScriptRoot -Parent), [switch]$SelfTest)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
function Check-Use([string]$Base, [string]$Id, [string]$Projects, [string]$LedgerBase = $Base) {
    if ($Id -cnotmatch '^[A-Z][A-Za-z0-9]*(?:-[a-z0-9]+)+$') { return }
    $card = Join-Path $Base ".coord/tasks/$Id.md"
    if (-not (Test-Path -LiteralPath $card)) { return }
    $tier = [regex]::Match([IO.File]::ReadAllText($card), '(?m)^Tier:\s*(Low|Medium|High)\b').Groups[1].Value
    if ($tier -notin @('Medium','High')) { return }
    $ledger = Join-Path $LedgerBase '.coord/logs/usage.tsv'
    $build = $false; $review = $false
    if (Test-Path -LiteralPath $ledger) {
        foreach ($line in [IO.File]::ReadLines($ledger)) {
            $p = $line -split "`t"
            if ($p.Count -lt 6 -or $p[5] -cne 'exit=0') { continue }
            $pattern = '^' + [regex]::Escape($Id) + '(?:-r[0-9]+)?$'
            if ($p[2] -cin @('quick','terra','worker','director','backup') -and $p[4] -cmatch $pattern) { $build = $true }
            if ($p[2] -ceq 'reviewer' -and $p[4] -cmatch ($pattern.TrimEnd('$') + '-review$')) { $review = $true }
        }
    }
    if (-not $build) { 'WARN: no successful Codex build run found.' }
    if (-not $review) { 'WARN: no successful Codex review run found.' }
    if (Test-Path -LiteralPath $Projects) {
        foreach ($file in @(Get-ChildItem -LiteralPath $Projects -Filter '*.jsonl' -File -Recurse -ErrorAction SilentlyContinue | Where-Object { $_.Directory.Name -eq 'subagents' })) {
            foreach ($line in [IO.File]::ReadLines($file.FullName)) {
                try {
                    $entry = $line | ConvertFrom-Json -AsHashtable
                    foreach ($block in @($entry.message.content)) {
                        if ($block -is [System.Collections.IDictionary] -and $block.type -eq 'tool_use' -and $block.name -in @('Edit','Write') -and $block.input.file_path) {
                            $path = ([string]$block.input.file_path).Replace('\','/')
                            if ($path -imatch ('/' + [regex]::Escape($Id) + '/product/')) { 'WARN: Claude subagent product edit found.'; return }
                        }
                    }
                } catch { continue }
            }
        }
    }
}
try {
    if ($SelfTest) {
        $tmp = Join-Path ([IO.Path]::GetTempPath()) ('codex-check-' + [guid]::NewGuid().ToString('N'))
        try {
            $null = New-Item -ItemType Directory -Force -Path "$tmp/.coord/tasks", "$tmp/.coord/logs", "$tmp/projects/s/subagents"
            $id='A1-test'; $card="$tmp/.coord/tasks/$id.md"; $ledger="$tmp/.coord/logs/usage.tsv"
            [IO.File]::WriteAllText($card, 'Tier: Low'); if (@(Check-Use $tmp $id "$tmp/projects").Count) { throw 'low' }
            [IO.File]::WriteAllText($card, 'Tier: Medium'); if (@(Check-Use $tmp $id "$tmp/missing").Count -ne 2) { throw 'missing' }
            [IO.File]::WriteAllText($ledger, "bad`nx`tdate`tquick`tm`t$id-plan`texit=0`n"); if (@(Check-Use $tmp $id "$tmp/projects").Count -ne 2) { throw 'scout' }
            [IO.File]::AppendAllText($ledger, "x`tdate`tterra`tm`t$id-r2`texit=0`nx`tdate`treviewer`tm`t$id-r2-review`texit=0`n"); if (@(Check-Use $tmp $id "$tmp/projects").Count) { throw 'runs' }
            [IO.File]::WriteAllText("$tmp/projects/s/subagents/a.jsonl", '{bad' + "`n" + '{"message":{"content":[{"type":"tool_use","name":"Edit","input":{"file_path":"C:/x/A1-test/product/a.cs"}}]}}')
            if (@(Check-Use $tmp $id "$tmp/projects").Count -ne 1) { throw 'edit' }
            $windowsPath = 'F:' + [char]92 + 'repo' + [char]92 + '.claude' + [char]92 + 'worktrees' + [char]92 + 'chore' + [char]92 + 'A1-test' + [char]92 + 'product' + [char]92 + 'AntiNotepad' + [char]92 + 'Program.cs'
            $toolUse = @{ message = @{ content = @(@{ type = 'tool_use'; name = 'Edit'; input = @{ file_path = $windowsPath } }) } } | ConvertTo-Json -Compress -Depth 8
            [IO.File]::WriteAllText("$tmp/projects/s/subagents/windows.jsonl", $toolUse)
            if (@(Check-Use $tmp $id "$tmp/projects").Count -ne 1) { throw 'windows-edit' }
            'INFO: codex-use-check selftest pass.'
        } finally { Remove-Item -LiteralPath $tmp -Recurse -Force -ErrorAction SilentlyContinue }
        exit 0
    }
    $base = $Root
    if (-not $PSBoundParameters.ContainsKey('Root')) {
        $common = & git -C $Root rev-parse --path-format=absolute --git-common-dir 2>$null
        if ($LASTEXITCODE -eq 0 -and $common) { $base = Split-Path $common.Trim() -Parent }
    }
    $projects = if ($PSBoundParameters.ContainsKey('Root')) { Join-Path $Root '.claude/projects' } else { Join-Path $env:USERPROFILE ('.claude/projects/' + (($base -replace '[^a-zA-Z0-9]', '-'))) }
    # Cards belong to the item worktree; ledger belongs to the main checkout.
    $cardPath = Join-Path $Root ".coord/tasks/$Task.md"
    if ($base -ne $Root -and (Test-Path -LiteralPath $cardPath)) {
        $tempBase = $Root
        # Read ledger from main without copying files.
    } else { $tempBase = $base }
    Check-Use $tempBase $Task $projects $base
} catch { if ($SelfTest) { "WARN: selftest failed: $($_.Exception.Message)" } }
exit 0
