# Merge checks: card phases, clean checkouts, dev ancestry, the gate and per-commit builds.
# Run from the main checkout before merging an item onto dev with --no-ff.
[CmdletBinding()]
param(
    [string]$Task,
    [string]$Base = 'dev',
    [switch]$Check,
    [switch]$Ready,
    [switch]$SelfTest,
    [switch]$Offline,
    [switch]$SkipBuilds
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'loop-common.ps1')
. (Join-Path $PSScriptRoot 'app-inputs.ps1')
$branchPattern = $loopBranchPattern

# Disable optional index writes and refuse Git failures rather than treating missing output as clean.
function Invoke-Git([string]$Path, [string[]]$Arguments) {
    $result = @(& git --no-optional-locks -C $Path @Arguments)
    if ($LASTEXITCODE -ne 0) { throw "git $($Arguments -join ' ') failed" }
    $result
}

function Test-BaseAncestry([string]$Root, [string]$BaseRef, [string]$BranchRef) {
    & git -C $Root merge-base --is-ancestor $BaseRef $BranchRef
    if ($LASTEXITCODE -eq 0) { return $true }
    if ($LASTEXITCODE -eq 1) { return $false }
    throw "cannot compare $BaseRef with item branch"
}

# Accept the gate tip or an ancestor whose later tree changes are limited to this item's card, reports and STATUS.
function Test-GateHead([string]$Root, [string]$Task, [string]$Tip, [string]$Report) {
    if ($Report -cmatch "(?m)^Head: $Tip\r?`$") { return $true }
    if ($Report -cnotmatch '(?m)^Head: (?<head>[0-9a-f]{40})\r?$') { return $false }
    $gateHead = $Matches.head
    & git -C $Root merge-base --is-ancestor $gateHead $Tip 2>$null
    if ($LASTEXITCODE -ne 0) { return $false }
    $allowed = '^\.coord/(?:tasks|reports)/' + [regex]::Escape($Task) + '(?:[-.]|$)'
    $files = @(Invoke-Git $Root @('diff', '--name-only', '--no-renames', $gateHead, $Tip))
    @($files | Where-Object { $_ -cnotmatch $allowed -and $_ -cne '.coord/STATUS.md' }).Count -eq 0
}

function Assert-SelfTestResult([string]$Commit, [bool]$Exists, [int]$Code, [string[]]$Output, [string[]]$Stderr) {
    if (-not $Exists) { throw "$Commit fails --selftest: missing executable" }
    if ($Code -eq 0 -and @($Output | Where-Object { $_ -match '^SELFTEST PASS\s*$' }).Count) { return }
    $marker = [Array]::IndexOf($Output, 'SELFTEST FAIL')
    $details = @(if ($marker -ge 0 -and $marker + 1 -lt $Output.Count) { $Output[($marker + 1)..($Output.Count - 1)] | Where-Object { -not [string]::IsNullOrWhiteSpace($_) } })
    if ($details.Count) { $reason = ($details -join '; ') -replace '[\r\n]+', ' ' }
    else {
        $first = @($Stderr | Where-Object { -not [string]::IsNullOrWhiteSpace($_) } | Select-Object -First 1)
        $diagnostic = if ($first.Count) { $first[0] -replace '[\r\n]+', ' ' } else { 'no failure details' }
        $reason = "exit code $Code; $diagnostic"
    }
    throw "$Commit fails --selftest: $reason"
}

# Run the executable and carry its full failure summary into the preflight refusal.
function Invoke-CommitSelfTest([string]$Commit, [string]$Exe, [string[]]$Arguments, [string]$WorkDir, [string]$Temp) {
    Assert-SelfTestResult $Commit (Test-Path -LiteralPath $Exe -PathType Leaf) 0 @('SELFTEST PASS') @()
    $logFile = Join-Path $Temp 'selftest.log'
    $errFile = Join-Path $Temp 'selftest.err'
    try {
        $process = Start-Process -FilePath $Exe -ArgumentList $Arguments -WorkingDirectory $WorkDir -NoNewWindow -Wait `
            -PassThru -RedirectStandardOutput $logFile -RedirectStandardError $errFile
    } catch { throw "$Commit fails --selftest: process start failed: $($_.Exception.Message -replace '[\r\n]+', ' ')" }
    $output = @(Get-Content -LiteralPath $logFile -ErrorAction SilentlyContinue)
    $stderr = @(Get-Content -LiteralPath $errFile -ErrorAction SilentlyContinue)
    if ($process.ExitCode -ne 0 -or @($output | Where-Object { $_ -match '^SELFTEST PASS\s*$' }).Count -eq 0) {
        $output | Select-Object -Last 15 | Out-Host
        $stderr | Out-Host
        Assert-SelfTestResult $Commit $true $process.ExitCode $output $stderr
    }
}

# Build each product-changing commit in an isolated detached worktree and remove it afterwards.
function Test-CommitBuilds([string]$Root, [string]$Branch, [string]$Task) {
    $commits = @(Invoke-Git $Root @('rev-list', '--reverse', '--no-merges', "$Base..$Branch"))
    $scratch = Join-Path $Root "build/$Task-preflight"
    $created = $false
    $built = 0
    $skipped = 0
    $oldTelemetry = $env:AVALONIA_TELEMETRY_OPTOUT
    $oldBuildServer = $env:DOTNET_CLI_USE_MSBUILD_SERVER
    $oldData = $env:ANTINOTEPAD_DATA
    $oldDev = $env:ANTINOTEPAD_DEV
    $oldSlot = $env:ANTINOTEPAD_SLOT
    try {
        foreach ($commit in $commits) {
            $short = (Invoke-Git $Root @('rev-parse', '--short', $commit)) -join ''
            $subject = (Invoke-Git $Root @('show', '-s', '--format=%s', $commit)) -join ''
            $files = @(Invoke-Git $Root @('diff-tree', '--no-renames', '--no-commit-id', '--name-only', '-r', '--root', $commit))
            # Product code and repository-level build inputs can change what builds.
            if (Test-LoopOnlyChanges $files) {
                Write-Host "SKIP ${short} ${subject}: loop-only"
                $skipped++
                continue
            }
            if (-not $created) {
                $others = @(Invoke-Git $Root @('worktree', 'list', '--porcelain'))
                $own = [regex]::Escape($scratch.Replace([char]92, '/'))
                for ($i = 0; $i -lt $others.Count; $i++) {
                    if ($others[$i] -match "^worktree $own$" -and ($i + 2) -lt $others.Count -and $others[$i + 2] -like 'branch *') {
                        throw "scratch path is a branch checkout: $scratch"
                    }
                }
                # A leftover from an earlier killed run is ours (build/ is ignored scratch space): clear it.
                if (Test-Path -LiteralPath $scratch) {
                    & git -C $Root worktree remove --force $scratch 2>$null
                    Remove-Item -LiteralPath $scratch -Recurse -Force -ErrorAction SilentlyContinue
                    & git -C $Root worktree prune
                    if (Test-Path -LiteralPath $scratch) { throw "cannot clear scratch worktree: $scratch" }
                }
                New-Item -ItemType Directory -Path (Split-Path $scratch -Parent) -Force | Out-Null
                Invoke-Git $Root @('worktree', 'add', '--detach', $scratch, $commit) | Out-Null
                $created = $true
            }
            Invoke-Git $scratch @('checkout', '--detach', $commit) | Out-Null
            $temp = Join-Path $scratch 'build/preflight-temp'
            if (Test-Path -LiteralPath $temp) { Remove-Item -LiteralPath $temp -Recurse -Force }
            $out = Join-Path $temp 'out'
            $data = Join-Path $temp 'data'
            $env:AVALONIA_TELEMETRY_OPTOUT = '1'
            $env:DOTNET_CLI_USE_MSBUILD_SERVER = '0'
            Remove-Item Env:ANTINOTEPAD_DEV, Env:ANTINOTEPAD_DATA, Env:ANTINOTEPAD_SLOT -ErrorAction SilentlyContinue
            $arguments = @('build', (Join-Path $scratch 'product/AntiNotepad/AntiNotepad.csproj'), '-c', 'Debug', '-o', $out, '-nodeReuse:false', '-p:UseSharedCompilation=false')
            if ($Offline) { $arguments += '-p:NuGetAudit=false' }
            Push-Location $scratch
            try { & dotnet @arguments | Out-Host }
            catch { throw "commit $short `"$subject`" does not build" }
            finally { Pop-Location }
            if ($LASTEXITCODE -ne 0) { throw "commit $short `"$subject`" does not build" }
            $env:ANTINOTEPAD_DATA = $data
            $exe = Join-Path $out 'AntiNotepad.exe'
            $commitLabel = "commit $short `"$subject`""
            Invoke-CommitSelfTest $commitLabel $exe @('--selftest') $out $temp
            $built++
        }
        if ($built -eq 0) { Write-Host "CHECK: all $skipped commit(s) skipped (loop-only)" }
        else { Write-Host "CHECK: $built commit(s) build and pass --selftest ($skipped skipped, loop-only)" }
    }
    finally {
        $env:AVALONIA_TELEMETRY_OPTOUT = $oldTelemetry
        $env:DOTNET_CLI_USE_MSBUILD_SERVER = $oldBuildServer
        $env:ANTINOTEPAD_DATA = $oldData
        $env:ANTINOTEPAD_DEV = $oldDev
        $env:ANTINOTEPAD_SLOT = $oldSlot
        if ($created) {
            # Git cannot always delete the build output on Windows; fall back to a plain delete, then prune.
            & git -C $Root worktree remove --force $scratch 2>$null
            if ($LASTEXITCODE -ne 0) {
                Remove-Item -LiteralPath $scratch -Recurse -Force -ErrorAction SilentlyContinue
                & git -C $Root worktree prune
                if (Test-Path -LiteralPath $scratch) { Write-Host "WARN: scratch worktree left behind: $scratch" }
            }
        }
    }
}

if ($SelfTest) {
    $temp = Join-Path ([IO.Path]::GetTempPath()) ('preflight-' + [guid]::NewGuid().ToString('N'))
    try {
        if ((Test-UnfilledSection '<missing>') -ne $true -or (Test-UnfilledSection 'filled') -ne $false) { throw 'section test failed' }
        [void](New-Item -ItemType Directory -Path $temp)
        Invoke-Git $temp @('init', '-q') | Out-Null
        Invoke-Git $temp @('config', 'user.name', 'Test') | Out-Null
        Invoke-Git $temp @('config', 'user.email', 'test@example.invalid') | Out-Null
        Invoke-Git $temp @('commit', '--allow-empty', '-qm', 'base') | Out-Null
        $baseTip = (Invoke-Git $temp @('rev-parse', 'HEAD')) -join ''
        Invoke-Git $temp @('commit', '--allow-empty', '-qm', 'child') | Out-Null
        if (-not (Test-BaseAncestry $temp $baseTip 'HEAD') -or (Test-BaseAncestry $temp 'HEAD' $baseTip)) { throw 'base ancestry test failed' }
        # Exercise the real command in an isolated repository, including output and independent failures.
        $fixture = Join-Path $temp 'fixture'
        New-Item -ItemType Directory -Force (Join-Path $fixture 'tools'), (Join-Path $fixture '.coord/tasks'), (Join-Path $fixture '.coord/reports') | Out-Null
        Copy-Item (Join-Path $PSScriptRoot 'merge-preflight.ps1'), (Join-Path $PSScriptRoot 'loop-common.ps1'), (Join-Path $PSScriptRoot 'app-inputs.ps1') (Join-Path $fixture 'tools')
        Invoke-Git $fixture @('init', '-q', '-b', 'dev') | Out-Null
        Invoke-Git $fixture @('config', 'user.name', 'Test') | Out-Null
        Invoke-Git $fixture @('config', 'user.email', 'test@example.invalid') | Out-Null
        $directors = @{ directors = @(
            @{ role = 'Master'; number = 88; items = @('A', 'D') },
            @{ role = 'Loop Hub'; number = 77; items = @('Loop', 'T', 'L') },
            @{ role = 'Roadmap Hub'; number = 22; items = @() },
            @{ role = 'PStack Manager'; number = $null; items = @() }
        ) }
        $directors | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $fixture '.coord/directors.json') -Encoding utf8
        Invoke-Git $fixture @('add', 'tools', '.coord/directors.json') | Out-Null
        Invoke-Git $fixture @('commit', '-qm', 'base') | Out-Null
        Invoke-Git $fixture @('checkout', '-qb', 'chore/T1-demo') | Out-Null
        $cardPath = Join-Path $fixture '.coord/tasks/T1-demo.md'
        $statusPath = Join-Path $fixture '.coord/STATUS.md'
        $reviewPath = Join-Path $fixture '.coord/reports/T1-demo.review.md'
        $gatePath = Join-Path $fixture '.coord/reports/T1-demo.gate.md'
        $card = "Tier: Medium`nState: accepted`nDirector: Loop Hub 77 local_abc123`n## Request`nfilled`n## Plan`nfilled`n## Approve`nfilled`n## Files`n- ``example.txt```n## Check`n- Verdict: accepted.`n## Hand test`nnone needed`n"
        [IO.File]::WriteAllText($cardPath, $card)
        Invoke-Git $fixture @('add', '.coord/tasks/T1-demo.md') | Out-Null
        Invoke-Git $fixture @('commit', '-qm', 'T1-demo: fixture') | Out-Null
        function Run-Fixture([string]$body, [string]$status, [string]$review, [string]$subject = 'T1-demo: fixture', [string]$buildLine = '', [bool]$skipBuilds = $true) {
            [IO.File]::WriteAllText($cardPath, $body)
            [IO.File]::WriteAllText($statusPath, $status)
            [IO.File]::WriteAllText($reviewPath, $review)
            Invoke-Git $fixture @('add', '.coord/tasks/T1-demo.md') | Out-Null
            & git -C $fixture commit -q --allow-empty --amend -m $subject 2>$null
            if ($LASTEXITCODE -ne 0) { Invoke-Git $fixture @('commit', '-qm', $subject) | Out-Null }
            $tip = (Invoke-Git $fixture @('rev-parse', 'HEAD')) -join ''
            [IO.File]::WriteAllText($gatePath, "GATE: PASS`nHead: $tip`n$buildLine`n")
            $skip = @(); if ($skipBuilds) { $skip += '-SkipBuilds' }
            $result = @(& pwsh -NoProfile -File (Join-Path $fixture 'tools/merge-preflight.ps1') -Task T1-demo -Ready @skip 2>&1)
            return [pscustomobject]@{ Output = ($result -join "`n"); Code = $LASTEXITCODE }
        }
        $status = '| T1-demo | x | Medium | Medium | accepted |'
        $cases = @(
            @{ Out = @('SELFTEST FAIL', 'contract first: bad', 'contract second: bad'); Err = @(); Code = 1; Exists = $true; Want = @('contract first: bad', 'contract second: bad') },
            @{ Out = @('SELFTEST FAIL', 'contract early: bad') + @(1..20 | ForEach-Object { "detail $_" }); Err = @(); Code = 1; Exists = $true; Want = @('contract early: bad', 'detail 20') },
            @{ Out = @(); Err = @('crash detail'); Code = 7; Exists = $true; Want = @('exit code 7', 'crash detail') },
            @{ Out = @(); Err = @(); Code = 1; Exists = $true; Want = @('exit code 1', 'no failure details') },
            @{ Out = @('other output'); Err = @(); Code = 0; Exists = $true; Want = @('exit code 0', 'no failure details') },
            @{ Out = @(); Err = @(); Code = 0; Exists = $false; Want = @('missing executable') }
        )
        $fixtureScript = Join-Path $fixture 'tools/merge-preflight.ps1'
        $originalScript = [IO.File]::ReadAllText($fixtureScript)
        $casePath = Join-Path $temp 'case.xml'
        $childScript = 'param($path) $case = Import-Clixml -LiteralPath $path; foreach ($line in $case.Out) { [Console]::Out.WriteLine($line) }; foreach ($line in $case.Err) { [Console]::Error.WriteLine($line) }; exit $case.Code'
        $childPath = Join-Path $temp 'case.ps1'
        [IO.File]::WriteAllText($childPath, $childScript)
        foreach ($case in $cases) {
            $case | Export-Clixml -LiteralPath $casePath
            $injection = "function Test-CommitBuilds([string]`$Root, [string]`$Branch, [string]`$Task) {`n" +
                "    `$case = Import-Clixml -LiteralPath '$($casePath.Replace("'", "''"))'`n" +
                "    `$exe = if (`$case.Exists) { (Get-Process -Id `$PID).Path } else { Join-Path `$Root 'missing-selftest.exe' }`n" +
                "    Invoke-CommitSelfTest 'commit test' `$exe @('-NoProfile', '-File', '`"$($childPath.Replace("'", "''"))`"', '`"$($casePath.Replace("'", "''"))`"') `$Root '$($temp.Replace("'", "''"))'`n    return`n"
            $signature = 'function Test-CommitBuilds([string]$Root, [string]$Branch, [string]$Task) {'
            $position = $originalScript.IndexOf($signature)
            $fixtureText = $originalScript.Remove($position, $signature.Length).Insert($position, $injection)
            [IO.File]::WriteAllText($fixtureScript, $fixtureText)
            $r = Run-Fixture $card $status 'VERDICT: accept' 'T1-demo: fixture' '' $false
            $filtered = @($r.Output -split "`n" | Where-Object { $_ -match '^- ' }) -join "`n"
            if ($r.Code -eq 0) { throw 'refusal case unexpectedly passed' }
            foreach ($want in $case.Want) { if (-not $filtered.Contains($want)) { throw "refusal case missing '$want': $filtered OUTPUT $($r.Output)" } }
        }
        [IO.File]::WriteAllText($fixtureScript, $originalScript)
        $r = Run-Fixture $card $status 'VERDICT: accept'
        if ($r.Code -ne 0 -or $r.Output -notmatch 'READY: T1-demo' -or $r.Output -notmatch '\[Loop Hub 77\]\(#local_abc123\)' -or $r.Output -notmatch 'builds skipped') { throw "ready fixture failed: $($r.Output)" }
        $r = Run-Fixture $card $status 'VERDICT: accept' 'T1-demo: fixture' 'Build: SKIP - loop-only'
        if ($r.Code -ne 0) { throw "loop-only gate fixture failed: $($r.Output)" }
        [IO.File]::WriteAllText((Join-Path $fixture 'app-input.txt'), 'app')
        Invoke-Git $fixture @('add', 'app-input.txt') | Out-Null
        $r = Run-Fixture $card $status 'VERDICT: accept' 'T1-demo: fixture' 'Build: SKIP - loop-only'
        if ($r.Code -eq 0 -or $r.Output -notmatch 'gate skipped Build') { throw "wrong-skip fixture failed: $($r.Output)" }
        Invoke-Git $fixture @('rm', '-q', 'app-input.txt') | Out-Null
        $r = Run-Fixture $card $status 'VERDICT: accept'
        $stamp = Join-Path $fixture 'build/ready/T1-demo.txt'
        if ([IO.File]::ReadAllText($stamp) -cne ((Invoke-Git $fixture @('rev-parse', 'HEAD')) -join '')) { throw 'ready stamp test failed' }
        $other = Join-Path $temp 'other-checkout'
        Invoke-Git $fixture @('worktree', 'add', '--detach', $other, 'HEAD') | Out-Null
        $wrong = @(& pwsh -NoProfile -File (Join-Path $other 'tools/merge-preflight.ps1') -Task T1-demo -Ready -SkipBuilds 2>&1)
        if ($LASTEXITCODE -eq 0 -or ($wrong -join "`n") -notmatch 'run -Ready from the item worktree') { throw 'wrong worktree fixture failed' }
        if (-not (Test-Path -LiteralPath $stamp) -or [IO.File]::ReadAllText($stamp) -cne ((Invoke-Git $fixture @('rev-parse', 'HEAD')) -join '')) { throw 'wrong worktree removed or changed the stamp' }
        Remove-Item -LiteralPath (Split-Path $stamp -Parent) -Recurse -Force
        [IO.File]::WriteAllText((Split-Path $stamp -Parent), 'blocks directory creation')
        $blocked = @(& pwsh -NoProfile -File (Join-Path $fixture 'tools/merge-preflight.ps1') -Task T1-demo -Ready -SkipBuilds 2>&1)
        if ($LASTEXITCODE -ne 0 -or ($blocked -join "`n") -cne $r.Output) { throw "unwritable stamp changed ready output: $($blocked -join "`n")" }
        Remove-Item -LiteralPath (Split-Path $stamp -Parent) -Force
        $r = Run-Fixture $card $status 'VERDICT: accept'
        if ($r.Code -ne 0 -or -not (Test-Path -LiteralPath $stamp)) { throw 'ready stamp restore fixture failed' }
        $r = Run-Fixture ($card -replace 'State: accepted','State: approved' -replace 'Verdict: accepted','Verdict: pending') $status 'VERDICT: accept'
        if ($r.Code -eq 0 -or $r.Output -notmatch 'card state' -or $r.Output -notmatch 'Check verdict' -or $r.Output -notmatch 'READY: no') { throw "multiple gaps fixture failed: $($r.Output)" }
        if (Test-Path -LiteralPath $stamp) { throw 'failed ready stamp was not removed' }
        $r = Run-Fixture $card '| T1-demo | x | Medium | Medium | building |' 'VERDICT: rework'
        if ($r.Code -eq 0 -or $r.Output -notmatch 'STATUS row' -or $r.Output -notmatch 'review rework') { throw "status/review fixture failed: $($r.Output)" }
        # S1: only a complete, exact-round user limits line permits a non-accept review.
        $limited = $card -replace 'Verdict: accepted\.', 'Verdict: accepted (limits accepted: T1-demo)' -replace '## Hand test', "Limits accepted (user, 2026-12-10, T1-demo): `"yes`"; findings: 1, 2`n## Hand test"
        $openReview = "## Findings (proven)`n1. **[major]** first`n2. [blocker] second`n3. [minor] other`nVERDICT: rework"
        $r = Run-Fixture $limited $status $openReview
        if ($r.Code -ne 0 -or $r.Output -notmatch 'WARNING.*limits') { throw "limits acceptance fixture failed: $($r.Output)" }
        foreach ($numbers in @('999', '1')) {
            $r = Run-Fixture ($limited.Replace('findings: 1, 2', "findings: $numbers")) $status $openReview
            if ($r.Code -eq 0) { throw "incorrect findings $numbers passed" }
        }
        foreach ($bad in @($limited.Replace('"yes"','yes'), $limited.Replace('2026-12-10, T1-demo','2026-12-10, T1-demo-r2'), $limited.Replace('findings: 1, 2','findings: '))) {
            $r = Run-Fixture $bad $status 'VERDICT: rework'
            if ($r.Code -eq 0) { throw 'malformed limits fixture passed' }
        }
        $r = Run-Fixture ($card -replace 'Tier: Medium','Tier: High') $status 'VERDICT: accept'
        if ($r.Code -eq 0 -or $r.Output -notmatch 'design review') { throw "design fixture failed: $($r.Output)" }
        $r = Run-Fixture ($card -replace 'Director: Loop Hub 77 local_abc123\n','') $status 'VERDICT: accept'
        if ($r.Code -ne 0 -or $r.Output -cnotmatch '(?m)^WARN: No director owns this item prefix in \.coord/directors\.json\.$') { throw "director fallback fixture failed: $($r.Output)" }
        $r = Run-Fixture ($card -replace 'Director: Loop Hub 77 local_abc123','Director: Loop Hub 77') $status 'VERDICT: accept'
        if ($r.Code -ne 0 -or $r.Output -notmatch 'WARN: Director link missing' -or $r.Output -notmatch 'In Loop Hub 77; ask Parent for the link') { throw "title-only director fixture failed: $($r.Output)" }
        $r = Run-Fixture ($card -replace 'Director: Loop Hub 77 local_abc123','Director: Loop Hub 76 local_abc123') $status 'VERDICT: accept'
        if ($r.Code -ne 0 -or $r.Output -notmatch 'WARN: Director link missing' -or $r.Output -notmatch 'In Loop Hub 77; ask Parent for the link' -or $r.Output -match 'local_abc123') { throw "stale director fixture failed: $($r.Output)" }
        $r = Run-Fixture ($card -replace 'Tier: Medium','Tier: High' -replace '## Hand test', "- Design review: accept-with-followup`n## Hand test") $status 'VERDICT: accept'
        if ($r.Code -ne 0) { throw "accepted design fixture failed: $($r.Output)" }
        [IO.File]::WriteAllText((Join-Path $fixture 'outside.txt'), 'outside')
        Invoke-Git $fixture @('add', 'outside.txt') | Out-Null
        $r = Run-Fixture $card $status 'VERDICT: accept'
        if ($r.Code -eq 0 -or $r.Output -notmatch 'out-of-scope file') { throw "scope fixture failed: $($r.Output)" }
        Invoke-Git $fixture @('rm', '-q', 'outside.txt') | Out-Null
        $r = Run-Fixture $card $status 'VERDICT: accept' 'fixup! T1-demo: fixture'
        if ($r.Code -eq 0 -or $r.Output -notmatch 'untidy commit') { throw "commit fixture failed: $($r.Output)" }
        $umbrella = $card + "`n## Children`n- T2-child`n"
        $r = Run-Fixture $umbrella $status 'VERDICT: accept' 'T2-child: fixture'
        if ($r.Code -ne 0) { throw "umbrella child commit fixture failed: $($r.Output)" }
        $r = Run-Fixture $umbrella $status 'VERDICT: accept' 'squash! T2-child: fixture'
        if ($r.Code -eq 0 -or $r.Output -notmatch 'untidy commit') { throw "umbrella squash fixture failed: $($r.Output)" }
        $r = Run-Fixture $card $status 'VERDICT: accept' 'T1-demo: fixture'
        Invoke-Git $fixture @('rm', '-q', '.coord/directors.json') | Out-Null
        Invoke-Git $fixture @('commit', '-qm', 'T1-demo: remove directors list') | Out-Null
        $noListEntry = '- `example.txt`' + [Environment]::NewLine + '- `.coord/directors.json`'
        $noListCard = $card.Replace('- `example.txt`', $noListEntry)
        $r = Run-Fixture $noListCard $status 'VERDICT: accept'
        if ($r.Code -ne 0 -or $r.Output -notmatch 'READY: T1-demo' -or $r.Output -notmatch 'WARN: Cannot read .coord/directors.json' -or $r.Output -notmatch 'Director text is unverified: Loop Hub 77 local_abc123' -or $r.Output -notmatch 'In \[Loop Hub 77\]\(#local_abc123\) \(unverified\)') { throw "unreadable directors fixture failed: $($r.Output)" }
        'MERGE PREFLIGHT SELFTEST PASS'; exit 0
    } catch { [Console]::Error.WriteLine($_.Exception.Message); exit 1 } finally { Remove-Item -LiteralPath $temp -Recurse -Force -ErrorAction SilentlyContinue }
}
if ($Check) {
    try {
        if ($Task -cnotmatch '^[A-Z][A-Za-z0-9]*(-[a-z0-9]+)+$') { throw 'invalid task name' }
        $card = Join-Path (Split-Path -Parent $PSScriptRoot) ".coord/tasks/$Task.md"
        $text = [IO.File]::ReadAllText($card)
        foreach ($problem in @(Get-CardSectionProblems $text)) { Write-Output "WARN: $problem" }
    } catch { Write-Output "WARN: card check failed: $($_.Exception.Message)" }
    exit 0
}
try {
    if ($Task -cnotmatch '^[A-Z][A-Za-z0-9]*(-[a-z0-9]+)+$') { throw 'invalid task name' }
    if ($Base -cnotmatch '^[A-Za-z0-9][A-Za-z0-9._/-]*$') { throw 'invalid base name' }
    $root = (Invoke-Git $PSScriptRoot @('rev-parse', '--show-toplevel')) -join ''
    $trees = @(Invoke-Git $root @('worktree', 'list', '--porcelain'))
    $main = $trees[0].Substring(9)
    $stamp = if ($Ready) { Join-Path $main "build/ready/$Task.txt" } else { $null }
    $problems = [Collections.Generic.List[string]]::new()
    function Check-Item([scriptblock]$Test) {
        try { & $Test } catch { $problems.Add($_.Exception.Message) }
    }
    if (-not $Ready -and $Base -ceq 'dev' -and $main -ne $root.Replace('\', '/')) { $problems.Add('run from the main checkout') }
    $branches = @(Invoke-Git $root @('for-each-ref', '--format=%(refname:short)', 'refs/heads') |
        Where-Object { $_ -cmatch $branchPattern -and $Matches.slug -ceq $Task })
    if ($branches.Count -ne 1) { throw 'expected exactly one local item branch; create or identify the item branch' }
    $branch = $branches[0]
    $checkout = $null; $path = $null
    foreach ($line in $trees) {
        if ($line -like 'worktree *') { $path = $line.Substring(9) }
        elseif ($line -ceq "branch refs/heads/$branch") { $checkout = $path }
    }
    if (-not $checkout) { throw 'item branch has no checkout; create its worktree' }
    if ($Ready -and $checkout -ne $root.Replace('\', '/')) { $problems.Add('run -Ready from the item worktree') }
    $text = (Invoke-Git $root @('show', "${branch}:.coord/tasks/$Task.md")) -join "`n"
    foreach ($problem in @(Get-CardSectionProblems $text)) { $problems.Add("$problem; fill the card") }
    if ($text -notmatch '(?im)^State:\s*accepted\s*$') { $problems.Add('card state is not accepted; set State: accepted') }
    $checkSection = [regex]::Match($text, '(?ms)^## Check\s*\r?\n(.*?)(?=^##\s|\z)').Groups[1].Value
    if ($checkSection -notmatch '(?im)^\s*[-*]?\s*Verdict:\s*accepted(?:\s*\(limits accepted:\s*[^)]+\))?\.?\s*$') { $problems.Add('Check verdict is not accepted; record Verdict: accepted') }
    Check-Item {
        $status = [IO.File]::ReadAllText((Join-Path $main '.coord/STATUS.md'))
        $row = @($status -split '\r?\n' | Where-Object { $_ -match ('^\|\s*(?:&nbsp;|\s)*`?' + [regex]::Escape($Task) + '`?\s*\|') })
        if ($row.Count -ne 1 -or $row[0] -notmatch '\|\s*(?:accepted|hand-tested)\s*\|\s*$') { throw 'STATUS row missing or not accepted/hand-tested; update the main checkout STATUS row' }
    }
    $tier = [regex]::Match($text, '(?im)^Tier:\s*(Low|Medium|High)\b').Groups[1].Value
    if (-not $tier) { $problems.Add('tier missing; record Low, Medium, or High') }
    $reports = Join-Path $checkout '.coord/reports'
    if ($tier -in @('Medium', 'High')) {
        Check-Item {
            $rounds = @(Get-ChildItem -LiteralPath (Join-Path $checkout '.coord/tasks') -File | Where-Object { $_.Name -cmatch ('^' + [regex]::Escape($Task) + '-r([0-9]+)\.md$') } | ForEach-Object { [int]([regex]::Match($_.Name, '-r([0-9]+)\.md$').Groups[1].Value) } | Sort-Object -Descending)
            $round = if ($rounds.Count) { "$Task-r$($rounds[0])" } else { $Task }
            $reviewPath = Join-Path $reports "$round.review.md"
            if (-not (Test-Path -LiteralPath $reviewPath -PathType Leaf)) { throw "Codex review missing for ${round}; run the review" }
            $review = [IO.File]::ReadAllText($reviewPath)
            $verdict = [regex]::Match($review, '(?im)^VERDICT:\s*(accept|rework|ask-user)\s*$')
            if (-not $verdict.Success) { throw "Codex review verdict missing for ${round}; record VERDICT" }
            Write-Host "CHECK: $round Codex review VERDICT: $($verdict.Groups[1].Value)"
            if ($verdict.Groups[1].Value -ne 'accept') {
                $exact = [regex]::Escape($round)
                $line = '(?m)^\s*(?:[-*]\s*)?Limits accepted \(user, \d{4}-\d{2}-\d{2}, ' + $exact + '\): "[^"\r\n]+"; findings: (?<numbers>\d+(?:\s*,\s*\d+)*)\s*$'
                $handoff = '(?im)^\s*[-*]?\s*Verdict:\s*accepted\s*\(limits accepted:\s*' + $exact + '\)\.?\s*$'
                $limits = [regex]::Match($checkSection, $line)
                $open = @([regex]::Matches($review, '(?im)^\s*(\d+)\.\s*(?:\*\*)?\[(?:major|blocker)\]') | ForEach-Object { $_.Groups[1].Value.TrimStart('0') } | Sort-Object -Unique)
                $recorded = if ($limits.Success) { @($limits.Groups['numbers'].Value -split '\s*,\s*' | ForEach-Object { $_.TrimStart('0') } | Sort-Object -Unique) } else { @() }
                if (-not $limits.Success -or $checkSection -notmatch $handoff -or -not $open.Count -or (Compare-Object $open $recorded)) { throw "Codex review $($verdict.Groups[1].Value) for ${round}; record the user's limits acceptance and exact open findings in Check" }
                Write-Host "WARNING: limits accepted for $round with open findings"
            }
        }
    }
    if ($tier -eq 'High' -and ($checkSection -match '(?im)^\s*(?:-\s*)?Design review[^\r\n]*\brework\b' -or $checkSection -notmatch '(?im)^\s*(?:-\s*)?Design review:?\s+[^\r\n]*\baccept(?:-with-followup)?\b[^\r\n]*$')) { $problems.Add('design review missing or not accepted; record its accepted verdict in Check') }
    $isUmbrella = $text -match '(?im)^## Children\s*\r?\n\s*[-*]\s+`?[A-Z][A-Za-z0-9]*-'
    Check-Item {
        $subjects = @(Invoke-Git $root @('log', '--no-merges', '--format=%s', "$Base..$branch"))
        foreach ($subject in $subjects) {
            $valid = if ($isUmbrella) { $subject -cmatch '^[A-Z][A-Za-z0-9]*(-[a-z0-9]+)+: ' } else { $subject.StartsWith("${Task}: ", [StringComparison]::Ordinal) }
            if (-not $valid) { throw "untidy commit subject '$subject'; squash fixup/squash commits and use an item prefix" }
        }
    }
    Check-Item {
        $filesSection = [regex]::Match($text, '(?ms)^## Files\s*\r?\n(.*?)(?=^##\s|\z)')
        $allowed = @([regex]::Matches($filesSection.Groups[1].Value, '`([^`\r\n]+)`') | ForEach-Object { $_.Groups[1].Value })
        if (-not $allowed.Count) { throw 'card Files list missing; list the allowed paths' }
        $changed = @(Invoke-Git $root @('diff', '--name-only', '--no-renames', "$Base...$branch"))
        $own = '^\.coord/(?:tasks|reports)/' + [regex]::Escape($Task) + '(?:[-.]|$)'
        foreach ($file in $changed) { if ($file -cnotin $allowed -and $file -cnotmatch $own) { throw "out-of-scope file ${file}; resolve the Files list or remove the change" } }
    }
    Check-Item {
        $changes = @(Invoke-Git $checkout @('status', '--porcelain', '--untracked-files=no'))
        if (@($changes | Where-Object { $_ -cnotmatch '^.. (\.coord/(STATUS|pending|lessons|status-archive)\.md|\.claude/settings\.json|\.coord/directors\.json)$' }).Count) { throw 'dirty item checkout; commit tracked changes' }
    }
    Check-Item { if (-not (Test-BaseAncestry $root $Base $branch)) { throw "behind ${Base}: rebase the item onto $Base" } }
    Check-Item {
        if (-not $isUmbrella -and @(Invoke-Git $root @('rev-list', '--merges', "$Base..$branch")).Count) { throw "branch has merge commits: rebase onto $Base" }
    }
    Check-Item {
        $gate = @(Get-ChildItem -LiteralPath $reports -File | Where-Object { $_.Name -cmatch "^$([regex]::Escape($Task))(?:-r[0-9]+)?\.gate\.md$" } | Sort-Object LastWriteTimeUtc -Descending | Select-Object -First 1)
        if (-not $gate.Count) { throw 'gate report missing; run the gate' }
        $report = [IO.File]::ReadAllText($gate[0].FullName)
        $head = (Invoke-Git $root @('rev-parse', $branch)) -join ''
        if ($report -notmatch '(?m)^GATE: PASS\r?$') { throw 'newest gate did not pass; fix and rerun the gate' }
        if ($report -match '(?m)^Head: [0-9a-f]{40}-dirty\r?$') { throw 'gate ran on a dirty tree: commit the card and re-run the gate' }
        if ($report -match '(?m)^Build: SKIP\s*-.*$' -and -not (Test-LoopOnlyChanges @(Invoke-Git $root @('diff', '--name-only', '--no-renames', "$Base...$branch")))) { throw 'gate skipped Build but branch has app inputs or an unknown change list; re-run full gate' }
        if (-not (Test-GateHead $root $Task $head $report)) { throw 'stale Head: re-run the gate' }
        Write-Host "CHECK: newest gate PASS ($($gate[0].Name))"
    }
    if ($SkipBuilds) { Write-Host 'CHECK: per-commit builds skipped (-SkipBuilds)' }
    else { Check-Item { Test-CommitBuilds $root $branch $Task } }
    if (-not $Ready) {
        Check-Item { & git -C $root diff --cached --quiet; if ($LASTEXITCODE -ne 0) { throw 'staged changes in main checkout; clear the index' } }
        Check-Item {
            $mergeHead = (Invoke-Git $root @('rev-parse', '--path-format=absolute', '--git-path', 'MERGE_HEAD')) -join ''
            if (Test-Path -LiteralPath $mergeHead) { throw 'merge in progress: resolve MERGE_HEAD' }
            $mainBranch = (Invoke-Git $root @('branch', '--show-current')) -join ''
            if ($mainBranch -cne $Base) { throw "run from the $Base checkout" }
        }
    }
    if ($problems.Count) {
        if ($Ready -and -not $problems.Contains('run -Ready from the item worktree')) { Remove-Item -LiteralPath $stamp -Force -ErrorAction SilentlyContinue }
        if ($Ready) { Write-Host 'READY: no' } else { Write-Host 'MERGE-PREFLIGHT: FAIL' }
        foreach ($problem in $problems) { Write-Host "- $problem" }
        exit 1
    }
    if ($Ready) {
        try {
            $tip = (Invoke-Git $root @('rev-parse', $branch)) -join ''
            [void](New-Item -ItemType Directory -Path (Split-Path $stamp -Parent) -Force)
            [IO.File]::WriteAllText($stamp, $tip)
        } catch { }
        $director = Get-ReadyDirector $text $Task
        if ($director.Unverified) {
            if ($director.Raw) { Write-Host "WARN: Cannot read .coord/directors.json; Director text is unverified: $($director.Raw)" }
            else { Write-Host 'WARN: Cannot read .coord/directors.json; the card has no Director text to verify.' }
        }
        elseif ($director.Missing) { Write-Host 'WARN: No director owns this item prefix in .coord/directors.json.' }
        elseif ($director.Fallback) { Write-Host "WARN: Director link missing; ask Parent for the link to $($director.Title)." }
        $qualifier = if ($SkipBuilds) { ' (builds skipped)' } else { '' }
        Write-Host "READY: $Task$qualifier. Merge the item by typing:"
        Write-Host '```'
        Write-Host "/merge-task $Task"
        Write-Host '```'
        if ($director.Unverified -and $director.Raw) {
            if ($director.Id) { Write-Host "In [$($director.Title)](#$($director.Id)) (unverified)." }
            else { Write-Host "In $($director.Title) (unverified)." }
        }
        elseif ($director.Missing) { }
        elseif ($director.Fallback) { Write-Host "In $($director.Title); ask Parent for the link." }
        else { Write-Host "In [$($director.Title)](#$($director.Id))." }
    } else {
        if ($Base -ceq 'dev') { Write-Host "NEXT: in the merge, move the $Task row from STATUS Pending work to the Finished rows table in .coord/status-archive.md (state done)" }
        Write-Host 'MERGE-PREFLIGHT: PASS (ready)'
    }
    exit 0
} catch {
    if ($Ready) { Write-Host 'READY: no' } else { Write-Host 'MERGE-PREFLIGHT: FAIL' }
    Write-Host "- $($_.Exception.Message)"
    exit 1
}
