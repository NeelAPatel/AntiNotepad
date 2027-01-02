[CmdletBinding()]
param([switch]$SelfTest)
$ErrorActionPreference = 'Stop'

function Check-Release {
    param([string]$Root, [string]$Tag, [string]$MainRef, [string]$PreviousTag, [scriptblock]$Gate)
    $commit = (& git -C $Root rev-parse --verify "$Tag^{commit}" 2>$null)
    if ($LASTEXITCODE -ne 0 -or -not $commit) { throw 'REFUSED: cannot resolve the release tag.' }
    $head = (& git -C $Root rev-parse --verify 'HEAD^{commit}' 2>$null)
    if ($LASTEXITCODE -ne 0 -or $head -ne $commit) { throw 'REFUSED: checkout does not match the tag.' }
    & git -C $Root merge-base --is-ancestor $commit $MainRef
    if ($LASTEXITCODE -ne 0) { throw 'REFUSED: the tagged commit is not on main, or main cannot be read.' }
    if ([string]::IsNullOrWhiteSpace($PreviousTag)) { throw 'REFUSED: no previous published release was found.' }
    $savedEncoding = [Console]::OutputEncoding
    try {
        [Console]::OutputEncoding = [Text.UTF8Encoding]::new($false)
        $old = & git -C $Root show "${PreviousTag}:.github/release-notes-template.md" 2>$null
        $gitExitCode = $LASTEXITCODE
    } finally { [Console]::OutputEncoding = $savedEncoding }
    if ($gitExitCode -ne 0) { throw 'REFUSED: cannot read the previous release notes.' }
    $path = Join-Path $Root '.github/release-notes-template.md'
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw 'REFUSED: release notes are missing.' }
    $now = Get-Content -LiteralPath $path -Raw -Encoding utf8
    if ([string]::IsNullOrWhiteSpace($now) -or (($now -replace '\s','') -ceq (($old -join "`n").TrimStart([char]0xFEFF) -replace '\s',''))) {
        throw 'REFUSED: release notes have not changed since the last release.'
    }
    & $Gate
    if (-not $?) { throw 'REFUSED: the release gate failed.' }
}

if ($SelfTest) {
    $tmp = Join-Path ([IO.Path]::GetTempPath()) ('release-check-' + [guid]::NewGuid().ToString('N'))
    try {
        New-Item -ItemType Directory -Path (Join-Path $tmp '.github') -Force | Out-Null
        & git -C $tmp init -q -b main
        & git -C $tmp config user.name 'Release test'
        & git -C $tmp config user.email 'release-test@example.invalid'
        Set-Content -LiteralPath (Join-Path $tmp '.github/release-notes-template.md') -Value 'old notes'
        & git -C $tmp add .; & git -C $tmp commit -qm old; & git -C $tmp tag v1.0.0
        & git -C $tmp checkout -qb side
        Set-Content -LiteralPath (Join-Path $tmp '.github/release-notes-template.md') -Value 'new notes'
        & git -C $tmp commit -qam new; & git -C $tmp tag v2.0.0
        foreach ($case in @('off-main', 'old-notes', 'failed-gate')) {
            if ($case -eq 'old-notes') { & git -C $tmp checkout -q main }
            if ($case -eq 'failed-gate') { & git -C $tmp checkout -q side; & git -C $tmp branch -f main HEAD }
            $tag = if ($case -eq 'old-notes') { 'v1.0.0' } else { 'v2.0.0' }
            $gate = if ($case -eq 'failed-gate') { { throw 'REFUSED: the release gate failed.' } } else { { } }
            $refused = $false
            try { Check-Release $tmp $tag main v1.0.0 $gate } catch { $refused = $true; Write-Host "$case $($_.Exception.Message)" }
            if (-not $refused) { throw "Self-test did not refuse $case." }
        }
        Check-Release $tmp v2.0.0 main v1.0.0 { }
        $savedEncoding = [Console]::OutputEncoding
        try {
            [Console]::OutputEncoding = [Text.Encoding]::GetEncoding(437)
            $notes = 'unchanged ' + [char]0x2014 + ' notes'
            [IO.File]::WriteAllText((Join-Path $tmp '.github/release-notes-template.md'), $notes, [Text.UTF8Encoding]::new($false))
            & git -C $tmp commit -qam 'unicode notes'; & git -C $tmp tag v3.0.0
            & git -C $tmp branch -f main HEAD
            $refused = $false
            try { Check-Release $tmp v3.0.0 main v3.0.0 { } } catch {
                if ($_.Exception.Message -ne 'REFUSED: release notes have not changed since the last release.') { throw }
                $refused = $true
                Write-Host 'code-page-437 unchanged Unicode notes: refused'
            }
            if (-not $refused) { throw 'Self-test did not refuse code-page-437 unchanged Unicode notes.' }
        } finally { [Console]::OutputEncoding = $savedEncoding }
        Write-Host 'release-check self-test: PASS'
    } finally { if (Test-Path -LiteralPath $tmp) { Remove-Item -LiteralPath $tmp -Recurse -Force } }
    return
}
$root = Split-Path -Parent $PSScriptRoot
if (-not $env:GITHUB_REF_NAME -or -not $env:GITHUB_REPOSITORY) { throw 'REFUSED: GitHub tag and repository are required.' }
$releases = & gh api --paginate "repos/$env:GITHUB_REPOSITORY/releases?per_page=100" | ConvertFrom-Json
if ($LASTEXITCODE -ne 0) { throw 'REFUSED: cannot read published releases.' }
$previous = @($releases | Where-Object { -not $_.draft -and -not $_.prerelease } | Sort-Object { [datetime]$_.published_at } -Descending | Select-Object -First 1)
$previousTag = if ($previous.Count -eq 1) { [string]$previous[0].tag_name } else { '' }
Check-Release $root $env:GITHUB_REF_NAME 'refs/remotes/origin/main' $previousTag {
    & pwsh -NoProfile -File (Join-Path $root 'tools/gate.ps1') -Ci
    if ($LASTEXITCODE -ne 0) { throw 'REFUSED: the release gate failed.' }
}
Write-Host 'Release checks: PASS'
