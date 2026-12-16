# Checks live loop instructions and their file references without changing the checkout.
[CmdletBinding()]
param([string]$Root = (Split-Path -Parent $PSScriptRoot))
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

# Reports once per rule per line; exceptions require an exact path and rule plus literal line text.
function Write-Problem([string]$Path, [int]$Number, [string]$Rule, [string]$Line) {
    foreach ($entry in $script:exceptions) {
        if ($entry[0] -ceq $Path -and $entry[1] -ceq $Rule -and $Line.Contains($entry[2])) { return }
    }
    $script:problems++
    Write-Output "${Path}:${Number}: ${Rule}: $Line"
}

try {
    $Root = (Resolve-Path -LiteralPath $Root).Path
    if (-not [IO.Directory]::Exists($Root)) { throw "Root must be an existing directory: $Root" }
    $patterns = @(
        'docs/intent/*.md', 'AGENTS.md', 'docs/loop.md', 'docs/glossary.md', 'docs/agents.md', 'docs/coding.md', 'docs/dev-loop.md', 'docs/loop-*.md',
        '.claude/skills/*/SKILL.md', '.claude/skills/*/*.md', '.claude/rules/*.md', '.claude/agents/*.md', '.coord/templates/*.md', '.agents/skills/*/SKILL.md',
        '.codex/agents/*.toml', '.coord/directors.json', 'tools/*.ps1', 'tools/*.sh', '.coord/tools/*.sh'
    )
    $escapedRoot = [Management.Automation.WildcardPattern]::Escape($Root)
    $files = @($patterns | ForEach-Object { Get-ChildItem -Path (Join-Path $escapedRoot $_) -File -ErrorAction SilentlyContinue } |
        Sort-Object FullName -Unique)
    if ($files.Count -eq 0) { throw "No live loop files found under: $Root" }
    $directorsPath = Join-Path $Root '.coord/directors.json'
    if (-not (Test-Path -LiteralPath $directorsPath -PathType Leaf)) { throw 'Missing .coord/directors.json' }
    . (Join-Path $Root 'tools/loop-common.ps1')
    try {
        $directors = ConvertFrom-Json -InputObject ([IO.File]::ReadAllText($directorsPath)) -ErrorAction Stop
        Test-Directors $directors | Out-Null
    } catch { throw "Invalid .coord/directors.json: $($_.Exception.Message)" }
    $versionText = [IO.File]::ReadAllText((Join-Path $Root 'docs/loop.md'))
    $versionMatch = [regex]::Match($versionText, '(?im)\bLoop version:\s*(v\d+\.\d+\.\d+)\b')
    if (-not $versionMatch.Success) { throw 'Loop version missing from docs/loop.md' }
    $currentVersion = $versionMatch.Groups[1].Value
    $script:exceptions = @()
    $allowPath = Join-Path $Root 'tools/loop-lint.allow'
    if (Test-Path -LiteralPath $allowPath -PathType Leaf) {
        $script:exceptions = @(foreach ($line in [IO.File]::ReadAllLines($allowPath)) {
            if ([string]::IsNullOrWhiteSpace($line) -or $line.TrimStart().StartsWith('#')) { continue }
            $parts = $line.Split('|', 3)
            if ($parts.Count -ne 3 -or $parts -contains '') { throw "Invalid allow entry: $line" }
            ,$parts
        })
    }
    $script:problems = 0
    if ($directors.PSObject.Properties['eras']) {
        $checkedNames = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
        $directorText = [IO.File]::ReadAllText($directorsPath)
        $checkName = {
            param([string]$Name, [string]$Path, [int]$Number)
            if (-not $checkedNames.Add($Name)) { return }
            $reason = & pwsh -NoProfile -File (Join-Path $PSScriptRoot 'item-id.ps1') check $Name -Root $Root 2>&1
            if ($LASTEXITCODE -ne 0) { Write-Problem $Path $Number 'item-name' "$Name`: $($reason -join ' ')" }
        }
        foreach ($era in $directors.eras.PSObject.Properties) {
            foreach ($prefix in $era.Value.PSObject.Properties) {
                if (-not $prefix.Value.PSObject.Properties['working']) { continue }
                foreach ($name in $prefix.Value.working) {
                    if ($name -isnot [string]) { continue }
                    $lineNumber = 1
                    foreach ($list in [regex]::Matches($directorText, '"working"\s*:\s*\[(?:[^"\]]|"(?:\\.|[^"\\])*")*\]')) {
                        foreach ($entry in [regex]::Matches($list.Value, '"(?:\\.|[^"\\])*"(?=\s*[,\]])')) {
                            if ((ConvertFrom-Json -InputObject $entry.Value) -ceq $name) {
                                $lineNumber = 1 + [regex]::Matches($directorText.Substring(0, $list.Index + $entry.Index), "`n").Count
                                break
                            }
                        }
                        if ($lineNumber -ne 1) { break }
                    }
                    & $checkName $name '.coord/directors.json' $lineNumber
                }
            }
        }
        $statusPath = Join-Path $Root '.coord/STATUS.md'
        if (Test-Path -LiteralPath $statusPath -PathType Leaf) {
            $lineNumber = 0
            foreach ($line in [IO.File]::ReadAllLines($statusPath)) {
                $lineNumber++
                if ($line -cmatch '^\s*\|\s*(?:&nbsp;\s*)*((?:E[0-9]+:)?(?:Loop|A|D|T|L)[0-9]+[^\s|]*)') {
                    & $checkName $Matches[1] '.coord/STATUS.md' $lineNumber
                }
            }
        }
    }
    $archivePath = Join-Path $Root '.coord/status-archive.md'
    if ($directors.PSObject.Properties['eras'] -and (Test-Path -LiteralPath $archivePath -PathType Leaf)) {
        $archiveLines = [IO.File]::ReadAllLines($archivePath)
        foreach ($era in $directors.eras.PSObject.Properties) {
            foreach ($prefix in $era.Value.PSObject.Properties) {
                if (-not $prefix.Value.PSObject.Properties['working']) { continue }
                foreach ($name in $prefix.Value.working) {
                    if ($name -isnot [string]) { continue }
                    $pattern = [regex]::Escape($name) + '(?![A-Za-z0-9-]).*\bdone\b'
                    if ($archiveLines -match $pattern) { Write-Problem '.coord/directors.json' 1 'working-archived' $name }
                }
            }
        }
    }
    foreach ($file in $files) {
        $path = [IO.Path]::GetRelativePath($Root, $file.FullName).Replace('\', '/')
        $number = 0
        foreach ($line in [IO.File]::ReadAllLines($file.FullName)) {
            $number++
            if ($line -match 'tools/v2[.]2/') { Write-Problem $path $number 'stale-path' $line }
            if ($line -match '(?i)(^\s*##\s+Go\b|●\s+Go\b|Plan\s*>\s*Go\b|"[G]o"|\bpast Go\b)' -and
                $line -notmatch '(?i)(era-one|before loop v3)') { Write-Problem $path $number 'stale-phase' $line }
            if ($line -cmatch '\b(C|N|P)[0-9]+[a-z]?-[a-z]|\bS[0-9]+-status\b') {
                Write-Problem $path $number 'stale-id' $line
            }
            foreach ($version in [regex]::Matches($line, '(?i)\bloop\s+(v\d+\.\d+\.\d+)\b')) {
                if ($version.Groups[1].Value -ine $currentVersion -and
                    $line -notmatch '(?i)\b(since|introduced|history|changelog|formerly|before|until)\b') { Write-Problem $path $number 'stale-version' $line; break }
            }

            $missing = $false
            foreach ($match in [regex]::Matches($line, '`((?:tools/|docs/|\.claude/|\.coord/templates/|\.coord/tools/|\.agents/|\.codex/)[^`]+)`')) {
                $target = $match.Groups[1].Value
                if ($target -match '[<*{]' -or $target -notmatch '\.[A-Za-z0-9]+$') { continue }
                if (-not (Test-Path -LiteralPath (Join-Path $Root $target) -PathType Leaf)) { $missing = $true }
            }
            if ($file.Extension -eq '.md') {
                # Balance parentheses in link destinations; titles may use either quote style or parentheses.
                $linkPattern = '\]\(\s*(?:<(?<url>[^>]+)>|(?<url>(?:\\.|[^\s()\\]|\((?<depth>)|\)(?<-depth>))+)(?(depth)(?!)))(?:\s+(?:"[^"]*"|''[^'']*''|\([^)]*\)))?\s*\)'
                foreach ($match in [regex]::Matches($line, $linkPattern)) {
                    $target = $match.Groups['url'].Value
                    if ($target -match '^(?:[A-Za-z][A-Za-z0-9+.-]*:|/|#)') { continue }
                    $target = [regex]::Replace($target, '\\([\x21-\x2f\x3a-\x40\x5b-\x60\x7b-\x7e ])', '$1')
                    $target = [Uri]::UnescapeDataString(($target -split '[#?]', 2)[0])
                    if ($target.Length -gt 0 -and -not (Test-Path -LiteralPath (Join-Path $file.DirectoryName $target))) {
                        $missing = $true
                    }
                }
            }
            if ($missing) { Write-Problem $path $number 'missing-path' $line }
        }
    }
    # Hot-file budgets: WARN only, never fails (bytes).
    $budgets = @(
        @{ Path = '.coord/STATUS.md'; Limit = 8192 }, @{ Path = 'docs/loop.md'; Limit = 8192 },
        @{ Path = '.coord/lessons.md'; Limit = 3072 }
    )
    foreach ($b in $budgets) {
        $full = Join-Path $Root $b.Path
        if ((Test-Path -LiteralPath $full) -and (Get-Item -LiteralPath $full).Length -gt $b.Limit) {
            Write-Output "  WARN budget: $($b.Path) is $((Get-Item -LiteralPath $full).Length) bytes (budget $($b.Limit))"
        }
    }
    $cards = Join-Path $Root '.coord/tasks'
    if (Test-Path -LiteralPath $cards) {
        # Only the current item's card: older cards are history and stay as they are.
        $branchName = [string](& git -C $Root rev-parse --abbrev-ref HEAD 2>$null)
        $slug = if ($branchName -match '^[^/]+/(.+)$') { $Matches[1] } else { '' }
        foreach ($card in Get-ChildItem -LiteralPath $cards -Filter "$slug.md" -File | Where-Object { $slug -and $_.Length -gt 4096 }) {
            Write-Output "  WARN budget: .coord/tasks/$($card.Name) is $($card.Length) bytes (budget 4096)"
        }
    }
    if ($script:problems -gt 0) { Write-Output "LOOP-LINT: FAIL ($script:problems problems)"; exit 1 }
    Write-Output "LOOP-LINT: PASS ($($files.Count) files)"
    exit 0
}
catch {
    Write-Output "LOOP-LINT: ERROR: $($_.Exception.Message)"
    exit 2
}
