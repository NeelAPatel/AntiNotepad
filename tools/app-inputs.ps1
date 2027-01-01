[CmdletBinding()]
param([Alias('SelfTest')][switch]$AppInputsSelfTest)

# Unknown paths are app inputs. Git-quoted names remain unknown and therefore safe.
function Test-LoopOnlyChanges {
    param([AllowEmptyCollection()][string[]]$Paths)
    if ($null -eq $Paths -or $Paths.Count -eq 0) { return $false }
    foreach ($path in $Paths) {
        if ([string]::IsNullOrWhiteSpace($path)) { return $false }
        if ($path -match '^(\.coord|\.claude|\.codex|\.agents)/') { continue }
        if ($path -match '^docs/' -and $path -notmatch '^docs/(shortcuts|design-contract)\.md$') { continue }
        if ($path -match '^[^/]+\.md$' -or $path -eq 'LICENSE') { continue }
        if ($path -match '^tools/' -and $path -notmatch '^tools/(gate\.ps1|format-lines\.ps1|merge-preflight\.ps1|app-inputs\.ps1|check-platform-seam\.ps1|check-design-tokens\.ps1|check-design-contract\.ps1|design-exceptions\.tsv|size-exceptions\.tsv|survival\.py|dev\.ps1|dev\.sh|install\.ps1|uninstall\.ps1|setup\.ps1|package-release\.ps1|make-icon\.ps1|make-dev-icon\.ps1)$') { continue }
        return $false
    }
    return $true
}
if ($AppInputsSelfTest) {
    foreach ($path in @('.coord/a', '.claude/a', '.codex/a', '.agents/a', 'docs/loop.md', 'README.md', 'LICENSE', 'tools/loop-lint.ps1')) {
        if (-not (Test-LoopOnlyChanges @($path))) { throw "Expected loop-only: $path" }
    }
    foreach ($path in @('global.json', 'tools/format-lines.ps1', 'product/a', 'third_party/a', '.github/a', '.editorconfig', 'docs/shortcuts.md', 'docs/design-contract.md', 'tools/gate.ps1', 'tools/app-inputs.ps1', 'tools/merge-preflight.ps1', 'tools/dev.ps1', 'tools/survival.py', '"docs/quoted"')) {
        if (Test-LoopOnlyChanges @($path)) { throw "Expected app input: $path" }
    }
    if (Test-LoopOnlyChanges @()) { throw 'Empty list must require full checks' }
    'APP INPUTS SELFTEST PASS'
}
