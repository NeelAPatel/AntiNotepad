[CmdletBinding()]
param([string]$Workdir, [switch]$SelfTest)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
. (Join-Path $root 'tools/format-lines.ps1')

function Invoke-FormatterProcess {
    param([string]$Directory, [string[]]$Arguments)
    $info = [Diagnostics.ProcessStartInfo]::new('dotnet')
    $info.WorkingDirectory = $Directory; $info.UseShellExecute = $false
    $info.RedirectStandardOutput = $true; $info.RedirectStandardError = $true
    $info.Environment['TESTINGPLATFORM_TELEMETRY_OPTOUT'] = '1'
    foreach ($arg in $Arguments) { [void]$info.ArgumentList.Add($arg) }
    $p = [Diagnostics.Process]::Start($info)
    $out = $p.StandardOutput.ReadToEndAsync(); $err = $p.StandardError.ReadToEndAsync()
    if (-not $p.WaitForExit(120000)) { $p.Kill($true); $p.WaitForExit(); throw 'formatter timed out' }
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
            if (-not (Test-Path (Join-Path $Directory $project))) { $unchecked += $selected; continue }
            $items = Invoke-FormatterProcess $Directory @('msbuild', $project, '-getItem:Compile', '-verbosity:quiet')
            if ($items.ExitCode -ne 0) { $unchecked += $selected; continue }
            try { $compiled = @((($items.Output | ConvertFrom-Json).Items.Compile) | ForEach-Object { [IO.Path]::GetFullPath($_.FullPath) }) }
            catch { $unchecked += $selected; continue }
            $notIncluded = @($selected | Where-Object { [IO.Path]::GetFullPath((Join-Path $Directory $_)) -notin $compiled })
            $unchecked += $notIncluded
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
            if ($run.ExitCode -ne 0 -and -not $diagnostics.Count) { throw "formatter failed for $project (exit $($run.ExitCode))" }
            foreach ($line in $diagnostics) {
                $m = [regex]::Match($line, $pattern); $path = $m.Groups['path'].Value
                if (-not [IO.Path]::IsPathRooted($path)) { $path = Join-Path $Directory $path }
                $path = [IO.Path]::GetFullPath($path); $n = [int]$m.Groups['line'].Value
                $problems.Add($line)
            }
        }
        $parts = @(); if ($fixed) { $parts += "fixed $fixed file(s)" }; if ($problems.Count) { $parts += "problems left: $($problems -join '; ')" }; if ($unchecked.Count) { $parts += "not checked: $($unchecked -join ', ')" }
        if (-not $parts.Count) { return 'Format: clean' }; return 'Format: ' + ($parts -join '; ')
    } catch {
        foreach ($path in $backups.Keys) { [IO.File]::WriteAllBytes($path, $backups[$path]) }
        return "Format: not checked ($($_.Exception.Message))"
    }
}
if ($SelfTest) {
    # A throwaway repository exercises the shared line logic and write guards.
    $fixture = Join-Path ([IO.Path]::GetTempPath()) ('codex-format-' + [guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory -Path (Join-Path $fixture 'product/AntiNotepad') -Force | Out-Null
    try {
        foreach ($argsList in @(@('init', '-b', 'dev'), @('config', 'user.email', 'fixture@example.invalid'), @('config', 'user.name', 'Fixture'))) {
            $result = Invoke-FormatGit $fixture $argsList
            if ($result.ExitCode -ne 0) { throw "fixture git failed: $($result.StdErr)" }
        }
        $folder = Join-Path $fixture 'product/AntiNotepad'
        [IO.File]::WriteAllText((Join-Path $folder 'AntiNotepad.csproj'), '<Project/>')
        [IO.File]::WriteAllText((Join-Path $folder 'Old.cs'), "class Old { int removed; }`n")
        foreach ($argsList in @(@('add', '.'), @('commit', '-m', 'base'), @('checkout', '-b', 'fixture'))) {
            $result = Invoke-FormatGit $fixture $argsList
            if ($result.ExitCode -ne 0) { throw "fixture git failed: $($result.StdErr)" }
        }
        [IO.File]::WriteAllText((Join-Path $folder 'Old.cs'), "class Old { }`n")
        [IO.File]::WriteAllText((Join-Path $folder 'Moved.cs'), "class Old { int removed; }`n")
        [IO.File]::WriteAllText((Join-Path $folder 'New.cs'), "class New{ }`n")
        $base = (Invoke-FormatGit $fixture @('merge-base', 'HEAD', 'dev')).StdOut.Trim()
        $map = Get-FormatTouchedLines $fixture $base @('product/AntiNotepad/Old.cs', 'product/AntiNotepad/Moved.cs', 'product/AntiNotepad/New.cs')
        if (-not $map[(Join-Path $folder 'Old.cs')].Contains(1)) { throw 'changed old line was missed' }
        if ($map[(Join-Path $folder 'Moved.cs')].Contains(1)) { throw 'moved line was classified as new' }
        if (-not $map[(Join-Path $folder 'New.cs')].Contains(1)) { throw 'new line was missed' }
        function Invoke-FormatterProcess {
            param([string]$Directory, [string[]]$Arguments)
            if ($Arguments[0] -eq 'msbuild') {
                $items = @(Get-ChildItem (Join-Path $Directory 'product/AntiNotepad') -Filter '*.cs' | ForEach-Object { @{ FullPath = $_.FullName } })
                return [pscustomobject]@{ ExitCode=0; Output=(@{ Items=@{ Compile=$items } } | ConvertTo-Json -Depth 5) }
            }
            if ($script:formatFixtureFailure) { return [pscustomobject]@{ ExitCode=1; Output='fixture failure' } }
            if ($Arguments[1] -eq 'whitespace') {
                $path = Join-Path $Directory $Arguments[-1]
                $text = [IO.File]::ReadAllText($path).Replace('New{', 'New {')
                [IO.File]::WriteAllText($path, $text)
            }
            return [pscustomobject]@{ ExitCode=0; Output='' }
        }
        $oldBytes = [IO.File]::ReadAllText((Join-Path $folder 'Old.cs'))
        $movedBytes = [IO.File]::ReadAllText((Join-Path $folder 'Moved.cs'))
        $result = Get-FormatOutcome $fixture
        if ($result -notmatch 'fixed 1 file' -or [IO.File]::ReadAllText((Join-Path $folder 'New.cs')) -notmatch 'New \{') { throw "new file was not fixed: $result" }
        if ([IO.File]::ReadAllText((Join-Path $folder 'Old.cs')) -cne $oldBytes -or [IO.File]::ReadAllText((Join-Path $folder 'Moved.cs')) -cne $movedBytes) { throw 'an old or moved file was changed' }
        $script:formatFixtureFailure = $true
        $result = Get-FormatOutcome $fixture
        if ($result -notmatch 'not checked') { throw "formatter failure was not reported: $result" }
        $script:formatFixtureFailure = $false
    } finally {
        Remove-Item -LiteralPath $fixture -Recurse -Force -ErrorAction SilentlyContinue
    }
    'CODEX FORMAT SELFTEST PASS'
} else {
    if (-not $Workdir) { throw 'Workdir is required' }
    Get-FormatOutcome -Directory $Workdir
}
