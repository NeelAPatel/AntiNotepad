[CmdletBinding()]
param([string]$Workdir, [switch]$SelfTest)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
. (Join-Path $root 'tools/format-lines.ps1')

function Invoke-FormatterProcess {
    param([string]$Directory, [string[]]$Arguments)
    $tool = $env:CODEX_FORMAT_TOOL
    $info = [Diagnostics.ProcessStartInfo]::new($(if ($tool) { 'pwsh' } else { 'dotnet' }))
    if ($tool) { foreach ($arg in @('-NoProfile', '-File', $tool)) { [void]$info.ArgumentList.Add($arg) } }
    $info.WorkingDirectory = $Directory; $info.UseShellExecute = $false
    $info.RedirectStandardOutput = $true; $info.RedirectStandardError = $true
    $info.Environment['TESTINGPLATFORM_TELEMETRY_OPTOUT'] = '1'
    foreach ($arg in $Arguments) { [void]$info.ArgumentList.Add($arg) }
    $p = [Diagnostics.Process]::Start($info)
    $out = $p.StandardOutput.ReadToEndAsync(); $err = $p.StandardError.ReadToEndAsync()
    $timeout = 120; if ($env:CODEX_FORMAT_TIMEOUT_SEC) { $timeout = [int]$env:CODEX_FORMAT_TIMEOUT_SEC }
    if ($timeout -le 0) { throw 'invalid formatter timeout' }
    if (-not $p.WaitForExit($timeout * 1000)) { $p.Kill($true); $p.WaitForExit(); throw 'formatter timed out' }
    return [pscustomobject]@{ ExitCode=$p.ExitCode; Output=($out.GetAwaiter().GetResult() + "`n" + $err.GetAwaiter().GetResult()) }
}

function Get-FormatOutcome {
    param([string]$Directory)
    $backups = @{}
    try {
        $base = Invoke-FormatGit $Directory @('merge-base', 'HEAD', 'dev')
        if ($base.ExitCode -ne 0) { throw 'cannot resolve merge-base with dev' }
        $revision = $base.StdOut.Trim()
        $branch = Invoke-FormatGit $Directory @('branch', '--show-current')
        if ($branch.ExitCode -ne 0) { throw 'cannot determine branch' }
        $names = Invoke-FormatGit $Directory @('diff', '-z', '--name-only', '--no-renames', $revision, '--', 'product')
        $untracked = Invoke-FormatGit $Directory @('ls-files', '-z', '--others', '--exclude-standard', '--', 'product')
        if ($names.ExitCode -ne 0 -or $untracked.ExitCode -ne 0) { throw 'cannot list changed files' }
        $files = @(($names.StdOut + "`0" + $untracked.StdOut) -split "`0" | Where-Object { $_ -match '^product/.+\.cs$' -and (Test-Path -LiteralPath (Join-Path $Directory $_) -PathType Leaf) } | Sort-Object -Unique)
        if ($files.Count -eq 0) { return 'Format: clean (no changed product C# files)' }
        $touched = Get-FormatTouchedLines -RepoRoot $Directory -BaseRevision $revision -CsFiles $files
        $unchecked = @($files | Where-Object { $_ -notmatch '^product/(AntiNotepad|AntiNotepad.Tests)/' })
        $projects = @('AntiNotepad', 'AntiNotepad.Tests')
        $fixed = 0; $problems = [Collections.Generic.List[string]]::new()
        foreach ($name in $projects) {
            $selected = @($files | Where-Object { $_.StartsWith("product/$name/", [StringComparison]::OrdinalIgnoreCase) })
            if (-not $selected.Count) { continue }
            $project = "product/$name/$name.csproj"
            if (-not (Test-Path (Join-Path $Directory $project))) { $unchecked += @($selected | ForEach-Object { "$_ (project missing: $project)" }); continue }
            try { $items = Invoke-FormatterProcess $Directory @('msbuild', $project, '-getItem:Compile', '-verbosity:quiet') }
            catch { $reason = $_.Exception.Message; $unchecked += @($selected | ForEach-Object { "$_ (Compile query failed for $project`: $reason)" }); continue }
            if ($items.ExitCode -ne 0) { $unchecked += @($selected | ForEach-Object { "$_ (Compile query failed for $project; exit $($items.ExitCode))" }); continue }
            try {
                $parsed = $items.Output | ConvertFrom-Json -ErrorAction Stop
                if ($null -eq $parsed.Items -or $null -eq $parsed.Items.Compile) { throw 'missing Compile items' }
                $compiled = @($parsed.Items.Compile | ForEach-Object { if (-not $_.FullPath) { throw 'missing FullPath' }; [IO.Path]::GetFullPath($_.FullPath) })
            } catch { $unchecked += @($selected | ForEach-Object { "$_ (unreadable Compile query for $project)" }); continue }
            $notIncluded = @($selected | Where-Object { [IO.Path]::GetFullPath((Join-Path $Directory $_)) -notin $compiled })
            $unchecked += @($notIncluded | ForEach-Object { "$_ (not in Compile items for $project)" })
            $selected = @($selected | Where-Object { $_ -notin $notIncluded })
            if (-not $selected.Count) { continue }
            foreach ($file in $selected) {
                $exists = Invoke-FormatGit $Directory @('cat-file', '-e', "${revision}:$file")
                $devExists = Invoke-FormatGit $Directory @('cat-file', '-e', "dev:$file")
                if ($exists.ExitCode -eq 0 -or $devExists.ExitCode -eq 0 -or $branch.StdOut.Trim() -in @('dev','main')) { continue }
                $path = [IO.Path]::GetFullPath((Join-Path $Directory $file)); $lines = [IO.File]::ReadAllLines($path)
                $set = $touched[$path]; $moved = $false
                for ($i=0; $i -lt $lines.Length; $i++) { if ($lines[$i] -match '[\p{L}\p{N}]' -and -not $set.Contains($i+1)) { $moved = $true; break } }
                if ($moved) { continue }
                $before = [IO.File]::ReadAllBytes($path); $backups[$path] = $before
                $run = Invoke-FormatterProcess $Directory @('format', 'whitespace', $project, '--verbosity', 'quiet', '--include', $file)
                if ($run.ExitCode -ne 0) { throw "formatter failed for $file (exit $($run.ExitCode))" }
                $after = [IO.File]::ReadAllBytes($path)
                $a = [Text.Encoding]::UTF8.GetString($before); $b = [Text.Encoding]::UTF8.GetString($after)
                if (($a -replace '\s','') -cne ($b -replace '\s','')) { throw "formatter made a non-whitespace change in $file" }
                if (-not [Linq.Enumerable]::SequenceEqual[byte]($before, $after)) { $fixed++ }
            }
            $run = Invoke-FormatterProcess $Directory (@('format', $project, '--verify-no-changes', '--verbosity', 'quiet', '--include') + $selected)
            $pattern = '^(?<path>.+?\.cs)\((?<line>\d+),\d+\): (?:error|warning) (?<code>\S+): (?<msg>.*?)(?: \[.*\])?$'
            $diagnostics = @($run.Output -split '\r?\n' | Where-Object { $_ -match $pattern })
            if ($run.ExitCode -ne 0 -and ($run.ExitCode -ne 2 -or -not $diagnostics.Count)) { throw "formatter failed for $project (exit $($run.ExitCode))" }
            foreach ($line in $diagnostics) {
                $m = [regex]::Match($line, $pattern); $path = $m.Groups['path'].Value
                if (-not [IO.Path]::IsPathRooted($path)) { $path = Join-Path $Directory $path }
                $path = [IO.Path]::GetFullPath($path); $n = [int]$m.Groups['line'].Value
                if (Test-FormatLineTouched $touched $path $n) {
                    $relative = [IO.Path]::GetRelativePath($Directory, $path).Replace('\', '/')
                    $problems.Add("${relative}:${n} $($m.Groups['code'].Value)")
                }
            }
        }
        $parts = @(); if ($fixed) { $parts += "fixed $fixed file(s)" }; if ($problems.Count) { $unique = @($problems | Select-Object -Unique); $summary = @($unique | Select-Object -First 5) -join '; '; if ($unique.Count -gt 5) { $summary += "; and $($unique.Count - 5) more" }; $parts += "problems left: $summary" }; if ($unchecked.Count) { $parts += "not checked: $($unchecked -join ', ')" }
        if (-not $parts.Count) { return 'Format: clean' }; return 'Format: ' + ($parts -join '; ')
    } catch {
        foreach ($path in $backups.Keys) { [IO.File]::WriteAllBytes($path, $backups[$path]) }
        return "Format: not checked ($($_.Exception.Message))"
    }
}
if ($SelfTest) {
    $fixture = Join-Path ([IO.Path]::GetTempPath()) ('codex-format-' + [guid]::NewGuid().ToString('N'))
    $repo = Join-Path $fixture 'repo'; $work = Join-Path $fixture 'work'; $bin = Join-Path $fixture 'bin'
    $keys = @('CODEX_FORMAT_TOOL','CODEX_FORMAT_TIMEOUT_SEC','CODEX_WORKDIR','CODEX_SANDBOX','FIXTURE_MODE','FIXTURE_CODEX_EXIT','FIXTURE_LIMIT_EXIT','FIXTURE_WORKDIR')
    $saved = @{}; foreach ($key in $keys) { $saved[$key] = [Environment]::GetEnvironmentVariable($key, 'Process') }
    $scenario = 'setup'; $output = ''
    try {
        New-Item -ItemType Directory -Force $repo, $bin, (Join-Path $repo '.coord/tools'), (Join-Path $repo 'tools'), (Join-Path $repo 'product/AntiNotepad') | Out-Null
        Copy-Item (Join-Path $root '.coord/tools/codex-run.sh'), (Join-Path $root '.coord/tools/codex-format.ps1') (Join-Path $repo '.coord/tools')
        Copy-Item (Join-Path $root 'tools/format-lines.ps1') (Join-Path $repo 'tools')
        Set-Content (Join-Path $repo '.coord/tools/codex-preview.ps1') 'exit 0'
        @'
param([string]$Mode, [string]$Task, [string]$Role, [string]$OutputPlan)
if ($Mode -eq 'limit') { exit [int]$env:FIXTURE_LIMIT_EXIT }
if ($Mode -eq 'result') { Write-Output 'Result: fixture' }
if ($Mode -eq 'resume') {
    $fields = @('fixture-model','medium','workspace-write','0','fixture-thread',$env:FIXTURE_WORKDIR,'fixture-output','resume prompt','0')
    [IO.File]::WriteAllBytes($OutputPlan, [Text.Encoding]::UTF8.GetBytes(($fields -join "`0") + "`0"))
}
exit 0
'@ | Set-Content (Join-Path $repo '.coord/tools/codex-feed.ps1')
        @'
$Arguments = $args
if ($Arguments[0] -eq 'msbuild') {
    $files = @(Get-ChildItem (Join-Path (Get-Location) 'product/AntiNotepad') -Filter '*.cs' | ForEach-Object { @{FullPath=$_.FullName} })
    @{Items=@{Compile=$files}} | ConvertTo-Json -Depth 5
    exit 0
}
if ($env:FIXTURE_MODE -eq 'broken') { exit 7 }
if ($env:FIXTURE_MODE -eq 'hung') { Start-Sleep -Seconds 15; exit 0 }
if ($Arguments[1] -eq 'whitespace') {
    $path = Join-Path (Get-Location) $Arguments[-1]
    [IO.File]::WriteAllText($path, [IO.File]::ReadAllText($path).Replace('New{', 'New {'))
    exit 0
}
if ($env:FIXTURE_MODE -in @('old','untouched','before','verify-fail')) {
    $line = switch ($env:FIXTURE_MODE) { 'untouched' { 1 } 'before' { 2 } default { 3 } }
    $path = Join-Path (Get-Location) 'product/AntiNotepad/Old.cs'
    Write-Output "${path}(${line},1): error WHITESPACE: fixture"
    if ($env:FIXTURE_MODE -eq 'old') { Write-Output "${path}(${line},2): error WHITESPACE: fixture" }
    if ($env:FIXTURE_MODE -eq 'verify-fail') { exit 7 }
    exit 2
}
exit 0
'@ | Set-Content (Join-Path $fixture 'formatter.ps1')
        [IO.File]::WriteAllText((Join-Path $bin 'codex'), "#!/usr/bin/env bash`nexit `"`${FIXTURE_CODEX_EXIT:-0}`"`n", [Text.UTF8Encoding]::new($false))
        [IO.File]::WriteAllText((Join-Path $repo 'product/AntiNotepad/AntiNotepad.csproj'), '<Project/>')
        [IO.File]::WriteAllText((Join-Path $repo 'product/AntiNotepad/Old.cs'), "class Old { int moved; }`nkeep line`nold line`n")
        [IO.File]::WriteAllText((Join-Path $repo 'brief.md'), 'Fixture brief')
        foreach ($argsList in @(@('init','-b','dev'), @('config','user.email','fixture@example.invalid'), @('config','user.name','Fixture'), @('add','.'), @('commit','-m','base'), @('worktree','add','-b','fixture-item',$work))) {
            $gitResult = Invoke-FormatGit $repo $argsList
            if ($gitResult.ExitCode -ne 0) { throw "fixture git failed: $($gitResult.StdErr)" }
        }
        $gitExe = (Get-Command git -CommandType Application | Select-Object -First 1).Source
        $gitDir = Split-Path $gitExe -Parent; $bash = $null
        while ($gitDir) {
            $candidate = Join-Path $gitDir 'bin/bash.exe'
            if (Test-Path -LiteralPath $candidate) { $bash = $candidate; break }
            $parent = Split-Path $gitDir -Parent; if ($parent -eq $gitDir) { break }; $gitDir = $parent
        }
        if (-not $bash) { throw "Git bash not found above $gitExe" }
        $env:CODEX_FORMAT_TOOL = Join-Path $fixture 'formatter.ps1'
        $env:CODEX_WORKDIR = $work; $env:FIXTURE_WORKDIR = $work
        $folder = Join-Path $work 'product/AntiNotepad'; $old = Join-Path $folder 'Old.cs'; $new = Join-Path $folder 'New.cs'; $moved = Join-Path $folder 'Moved.cs'
        $cases = @(
            @{Name='new fixed'; Mode='new'; Code=0; Limit=1; Expected='fixed 1 file'; Exit=0},
            @{Name='old reported'; Mode='old'; Code=0; Limit=1; Expected='problems left: product/AntiNotepad/Old.cs:3 WHITESPACE\s*$'; Exit=0},
            @{Name='line before a changed line'; Mode='before'; Code=0; Limit=1; Expected='problems left: product/AntiNotepad/Old.cs:2 WHITESPACE'; Exit=0},
            @{Name='untouched diagnostic'; Mode='untouched'; Code=0; Limit=1; Expected='Format: clean'; Exit=0},
            @{Name='moved lines'; Mode='moved'; Code=0; Limit=1; Expected='Format: clean'; Exit=0},
            @{Name='read only'; Mode='new'; Code=0; Limit=1; Expected='not checked \(read-only run\)'; Exit=0; ReadOnly=$true},
            @{Name='broken formatter'; Mode='broken'; Code=0; Limit=1; Expected='not checked'; Exit=0},
            @{Name='hung formatter'; Mode='hung'; Code=0; Limit=1; Expected='not checked.*timed out'; Exit=0},
            @{Name='verify failure with diagnostic'; Mode='verify-fail'; Code=0; Limit=1; Expected='not checked'; Exit=0},
            @{Name='failed run'; Mode='new'; Code=9; Limit=1; Expected='fixed 1 file'; Exit=9},
            @{Name='timed-out run'; Mode='new'; Code=124; Limit=1; Expected='fixed 1 file'; Exit=124},
            @{Name='resumed run'; Mode='new'; Code=0; Limit=1; Expected='fixed 1 file'; Exit=0; Resume=$true},
            @{Name='usage limit'; Mode='new'; Code=9; Limit=0; Expected='not checked \(usage limit\)'; Exit=9},
            @{Name='limit handling error'; Mode='new'; Code=9; Limit=2; Expected='not checked \(limit handling failed\)'; Exit=3},
            @{Name='resume limit handling error'; Mode='new'; Code=9; Limit=2; Expected='not checked \(limit handling failed\)'; Exit=3; Resume=$true}
        )
        foreach ($case in $cases) {
            $scenario = $case.Name; $output = ''
            [IO.File]::WriteAllText($old, "class Old { int moved; }`nkeep line`nchanged line`n")
            foreach ($path in @($new,$moved)) { if (Test-Path $path) { Remove-Item -LiteralPath $path -Force } }
            if ($case.Mode -in @('new','broken','hung','verify-fail')) { [IO.File]::WriteAllText($new, "class New{ }`n") }
            if ($case.Mode -eq 'moved') { [IO.File]::WriteAllText($old, "class Old { }`nkeep line`nchanged line`n"); [IO.File]::WriteAllText($moved, "class Old { int moved; }`n") }
            $oldBytes = [IO.File]::ReadAllBytes($old); [byte[]]$movedBytes = if (Test-Path $moved) { [IO.File]::ReadAllBytes($moved) } else { $null }
            $env:CODEX_FORMAT_TIMEOUT_SEC = if ($case.Mode -eq 'hung') { '3' } else { '60' }
            $env:FIXTURE_MODE = $case.Mode; $env:FIXTURE_CODEX_EXIT = [string]$case.Code; $env:FIXTURE_LIMIT_EXIT = [string]$case.Limit
            $env:CODEX_SANDBOX = if ($case.ReadOnly) { 'read-only' } else { 'workspace-write' }
            $wrapper = (Join-Path $work '.coord/tools/codex-run.sh').Replace('\','/')
            $brief = (Join-Path $work 'brief.md').Replace('\','/'); $binPath = $bin.Replace('\','/')
            $mode = if ($case.Resume) { 'resume' } else { 'run' }
            $resultPath = Join-Path $repo '.coord/logs/Fixture-format.terra.result.md'
            if (Test-Path $resultPath) { Remove-Item -LiteralPath $resultPath -Force }
            $output = (& $bash -c 'export PATH="$(cygpath -u "$1"):$PATH"; shift; mode="$1"; shift; if [ "$mode" = resume ]; then exec "$1" resume terra Fixture-format "$2"; else exec "$1" terra Fixture-format "$2"; fi' -- $binPath $mode $wrapper $brief 2>&1 | Out-String)
            $exitCode = $LASTEXITCODE
            if (-not (Test-Path $resultPath)) { throw 'result file missing' }
            $result = Get-Content -Raw $resultPath
            if ($exitCode -ne $case.Exit -or $result -notmatch $case.Expected) { throw "expected exit $($case.Exit), Format matching $($case.Expected); got exit $exitCode, result: $result" }
            if (-not [Linq.Enumerable]::SequenceEqual[byte]($oldBytes, [IO.File]::ReadAllBytes($old))) { throw 'old file changed' }
            if ($movedBytes -and -not [Linq.Enumerable]::SequenceEqual[byte]($movedBytes, [IO.File]::ReadAllBytes($moved))) { throw 'moved file changed' }
            if ($case.Mode -eq 'new') {
                $shouldFix = -not $case.ReadOnly -and $case.Limit -eq 1
                $actual = [IO.File]::ReadAllText($new)
                if ($shouldFix -and $actual -notmatch 'New \{') { throw 'new file was not fixed' }
                if (-not $shouldFix -and $actual -notmatch 'New\{') { throw 'new file was unexpectedly changed' }
            }
            if ($case.Mode -eq 'verify-fail' -and [IO.File]::ReadAllText($new) -notmatch 'New\{') { throw 'backup was not restored' }
        }
        'CODEX FORMAT SELFTEST PASS'
    } catch {
        Write-Host "SELFTEST FAILED: $scenario`: $($_.Exception.Message)`nWrapper output:`n$output"
        throw
    } finally {
        foreach ($key in $saved.Keys) { [Environment]::SetEnvironmentVariable($key, $saved[$key], 'Process') }
        if (Test-Path -LiteralPath $fixture) { Remove-Item -LiteralPath $fixture -Recurse -Force -ErrorAction SilentlyContinue }
    }
} else {
    if (-not $Workdir) { throw 'Workdir is required' }
    Get-FormatOutcome -Directory $Workdir
}
