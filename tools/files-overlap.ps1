<#
Compares an item's Files with other item checkouts, including the main checkout.
Usage: pwsh -NoProfile -File tools/files-overlap.ps1 -Task <ID-slug>
Exit 0 = no overlap or hot-file warnings only; exit 1 = a shared non-hot file or Git failure.
#>
[CmdletBinding()]
param(
    [string]$Task,
    [switch]$SelfTest,
    [string[]]$HotFiles = @(
        'product/AntiNotepad/SelfTest/Contracts.cs',
        'product/AntiNotepad/SelfTest/*.cs',
        'docs/loop.md',
        'docs/glossary.md',
        '.claude/skills/*/SKILL.md'
    )
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'loop-common.ps1')
$branchPattern = $loopBranchPattern

# Reads only the Files section so other card lists cannot cause false overlaps.
function Get-CardFiles([string]$CardPath) {
    if (-not (Test-Path -LiteralPath $CardPath -PathType Leaf)) { return $null }
    $text = [IO.File]::ReadAllText($CardPath)
    $section = [regex]::Match($text, '(?ms)^## Files\s*\r?\n(.*?)(?=^##\s|\z)')
    if (-not $section.Success) { return ,@() }
    return ,@([regex]::Matches($section.Groups[1].Value, '(?m)^\s*-\s+`([^`]+)`') |
        ForEach-Object { $_.Groups[1].Value.Trim().Replace('\', '/') } | Where-Object { $_.Length -gt 0 })
}

if ($SelfTest) {
    $test = Join-Path ([IO.Path]::GetTempPath()) ('overlap-' + [guid]::NewGuid().ToString('N'))
    try {
        [IO.File]::WriteAllText($test, "# Card`n")
        $files = Get-CardFiles $test
        if ($null -eq $files -or @($files).Count -ne 0) { throw 'missing Files section' }
        [IO.File]::WriteAllText($test, "## Files`n`n## Plan`n")
        $files = Get-CardFiles $test
        if ($null -eq $files -or @($files).Count -ne 0) { throw 'empty Files section' }
        if ($null -ne (Get-CardFiles "$test-missing")) { throw 'missing card' }
        'FILES OVERLAP SELFTEST PASS'; exit 0
    } finally { Remove-Item -LiteralPath $test -Force -ErrorAction SilentlyContinue }
}
if (-not $Task) { throw 'Task is required' }

$repoRoot = & git -C $PSScriptRoot rev-parse --show-toplevel
if ($LASTEXITCODE -ne 0) { Write-Host 'FILES-OVERLAP: FAIL (cannot find repository root)'; exit 1 }
$repoRoot = $repoRoot.Trim()
$mine = Get-CardFiles (Join-Path $repoRoot ".coord/tasks/$Task.md")
if ($null -eq $mine) { throw "No card .coord/tasks/$Task.md in this checkout." }

$others = @{}
$path = $null
$worktrees = @(& git -C $repoRoot worktree list --porcelain)
if ($LASTEXITCODE -ne 0) { Write-Host 'FILES-OVERLAP: FAIL (cannot list worktrees)'; exit 1 }
foreach ($line in $worktrees) {
    if ($line -like 'worktree *') { $path = $line.Substring(9) }
    elseif ($line -like 'branch refs/heads/*' -and $line.Substring(18) -cmatch $branchPattern) {
        $slug = $Matches.slug
        if ($slug -ceq $Task) { continue }
        $files = Get-CardFiles (Join-Path $path ".coord/tasks/$slug.md")
        if ($null -ne $files) { $others[$slug] = $files }
    }
}

$hard = 0; $hot = 0
foreach ($slug in ($others.Keys | Sort-Object)) {
    foreach ($f in $mine) {
        if ($others[$slug] -contains $f) {
            if (@($HotFiles | Where-Object { $f -like $_ }).Count -gt 0) { $hot++; Write-Host "WARN hot file shared with ${slug}: $f" }
            else { $hard++; Write-Host "FAIL shared with ${slug}: $f" }
        }
    }
}
if ($hard -gt 0) { Write-Host "FILES-OVERLAP: FAIL ($hard shared file(s), $hot hot)"; exit 1 }
Write-Host "FILES-OVERLAP: PASS ($($others.Count) other item(s) in flight, $hot hot file warning(s))"
exit 0
