# Measures hotkey-to-focus from a dev copy's log and prints one markdown row. Method: docs/speed-baseline.md.
#   -Run -Slot Blue [-Count 20]  presses the slot hotkey show/hide Count times, then reads the new log lines.
#   -Parse <log> [-SkipFirst 1]   reads an existing dev log only.
#   -Check                        offline self-check on a built-in sample; no app, no keys.
# Dev copy only: the log is this checkout's build/testdata/antinotepad.log. It never touches the installed copy and never quits anything.
[CmdletBinding()]
param(
    [switch]$Run,
    [string]$Slot,
    [ValidateRange(3, 200)][int]$Count = 20,
    [string]$Parse,
    [ValidateRange(0, 10)][int]$SkipFirst = 1,
    [switch]$Check
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

# Pulls the ms, sync and focused fields out of every hotkey-to-focus line.
function Read-Samples([string[]]$Lines, [int]$Skip) {
    $all = @(foreach ($line in $Lines) {
        if ($line -match 'hotkey-to-focus ms=(?<ms>[\d.]+) sync=(?<sync>[\d.]+) focused=(?<focused>True|False)') {
            [pscustomobject]@{ Ms = [double]::Parse($Matches.ms, [cultureinfo]::InvariantCulture); Sync = [double]::Parse($Matches.sync, [cultureinfo]::InvariantCulture); Focused = ($Matches.focused -eq 'True') }
        }
    })
    if ($all.Count -le $Skip) { return @() }
    @($all | Select-Object -Skip $Skip)
}

# Nearest-rank percentile of a sorted array.
function Get-Percentile([double[]]$Sorted, [double]$P) {
    $rank = [math]::Ceiling($P * $Sorted.Count)
    $Sorted[[math]::Max(0, [math]::Min($Sorted.Count - 1, $rank - 1))]
}

function Get-Summary($Samples) {
    $ms = @($Samples | ForEach-Object { $_.Ms } | Sort-Object)
    $sync = @($Samples | ForEach-Object { $_.Sync } | Sort-Object)
    [pscustomobject]@{
        N = $ms.Count; Min = $ms[0]; Median = Get-Percentile $ms 0.5; P95 = Get-Percentile $ms 0.95; Max = $ms[-1]
        SyncMedian = Get-Percentile $sync 0.5; Unfocused = @($Samples | Where-Object { -not $_.Focused }).Count
    }
}

function Format-Row($Summary, [string]$Commit) {
    '| {0} | {1} | {2} | {3:F1} | {4:F1} | {5:F1} | {6:F1} | {7:F1} | {8} |' -f (Get-Date -Format 'yyyy-MM-dd'), $Commit, $Summary.N, $Summary.Min, $Summary.Median, $Summary.P95, $Summary.Max, $Summary.SyncMedian, $Summary.Unfocused
}

if ($Check) {
    $sample = @(
        '2026-11-24T10:00:00 hotkey-to-focus ms=40.0 sync=9.0 focused=True open-at=remember',   # prewarm press, skipped
        '2026-11-24T10:00:05 hotkey-to-focus ms=10.0 sync=2.0 focused=True open-at=remember',
        '2026-11-24T10:00:10 other line',
        '2026-11-24T10:00:15 hotkey-to-focus ms=12.0 sync=3.0 focused=True open-at=remember',
        '2026-11-24T10:00:20 hotkey-to-focus ms=14.0 sync=4.0 focused=False open-at=remember',
        '2026-11-24T10:00:25 hotkey-to-focus ms=20.0 sync=5.0 focused=True open-at=remember')
    $s = Get-Summary (Read-Samples $sample 1)
    $ok = $s.N -eq 4 -and $s.Min -eq 10 -and $s.Median -eq 12 -and $s.P95 -eq 20 -and $s.Max -eq 20 -and $s.SyncMedian -eq 3 -and $s.Unfocused -eq 1
    if (-not $ok) { throw "speed-baseline check failed: $($s | ConvertTo-Json -Compress)" }
    if (@(Read-Samples $sample 9).Count -ne 0) { throw 'speed-baseline check failed: skip larger than sample count must give no samples' }
    Write-Host 'SPEED-BASELINE CHECK PASS'
    return
}

$root = (& git -C $PSScriptRoot rev-parse --show-toplevel).Trim()
$commit = (& git -C $root rev-parse --short HEAD).Trim()
$log = Join-Path $root 'build/testdata/antinotepad.log'

if ($Parse) {
    $samples = Read-Samples (Get-Content -LiteralPath $Parse) $SkipFirst
    if (-not $samples.Count) { throw 'no hotkey-to-focus lines after the skipped ones' }
    Format-Row (Get-Summary $samples) $commit
    return
}

if (-not $Run) { throw 'use -Run -Slot <color>, -Parse <log> or -Check' }
if ([string]::IsNullOrWhiteSpace($Slot)) { throw '-Run needs -Slot <Blue|Red|Green|Purple|Orange|Silver>' }
if (-not (Test-Path -LiteralPath $log)) { throw "no dev log at $log; launch the dev copy with tools/dev.ps1 first" }
$before = @(Get-Content -LiteralPath $log).Count
Write-Host "Pressing the $Slot slot hotkey $Count times (show, then hide). Keep hands off keyboard and mouse."
for ($i = 1; $i -le $Count; $i++) {
    & pwsh -NoProfile -File (Join-Path $PSScriptRoot 'press-hotkey.ps1') -Slot $Slot
    Start-Sleep -Milliseconds 1500
    & pwsh -NoProfile -File (Join-Path $PSScriptRoot 'press-hotkey.ps1') -Slot $Slot
    Start-Sleep -Milliseconds 1000
}
Start-Sleep -Milliseconds 1500   # the log writer is asynchronous
$new = @(Get-Content -LiteralPath $log | Select-Object -Skip $before)
$samples = Read-Samples $new $SkipFirst
if (-not $samples.Count) { throw 'no hotkey-to-focus lines were logged; is the dev copy running with that slot?' }
Write-Host '| date | commit | runs | min ms | median ms | p95 ms | max ms | sync median ms | not focused |'
Write-Host '|---|---|---|---|---|---|---|---|---|'
Format-Row (Get-Summary $samples) $commit
