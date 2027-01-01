# Kept independent of gate.ps1 so post-run checks use the same line classification.
function Invoke-FormatGit {
    param([string]$RepoRoot, [string[]]$Arguments)
    $info = [Diagnostics.ProcessStartInfo]::new('git')
    $info.WorkingDirectory = $RepoRoot
    $info.UseShellExecute = $false
    $info.RedirectStandardOutput = $true
    $info.RedirectStandardError = $true
    foreach ($arg in @('-C', $RepoRoot) + $Arguments) { [void]$info.ArgumentList.Add($arg) }
    $p = [Diagnostics.Process]::Start($info)
    $out = $p.StandardOutput.ReadToEndAsync(); $err = $p.StandardError.ReadToEndAsync()
    $p.WaitForExit()
    return [pscustomobject]@{ ExitCode = $p.ExitCode; StdOut = $out.GetAwaiter().GetResult(); StdErr = $err.GetAwaiter().GetResult() }
}

# WHITESPACE problems start at the end of the line before the bad indent, so that line counts too.
function Test-FormatLineTouched {
    param([hashtable]$Touched, [string]$Path, [int]$Line)
    $set = $Touched[$Path]
    return $Touched.ContainsKey($Path) -and ($null -eq $set -or $set.Contains($Line) -or $set.Contains($Line + 1))
}

function Get-FormatTouchedLines {
    param([string]$RepoRoot, [string]$BaseRevision, [string[]]$CsFiles)
    $touched = @{}
    $removed = $null
    foreach ($file in $CsFiles) {
        $set = [Collections.Generic.HashSet[int]]::new()
        $diff = Invoke-FormatGit -RepoRoot $RepoRoot -Arguments @('diff', '-U0', $BaseRevision, '--', $file)
        if ($diff.ExitCode -ne 0) { throw "git diff failed for ${file}: $($diff.StdErr)" }
        $tracked = (Invoke-FormatGit -RepoRoot $RepoRoot -Arguments @('cat-file', '-e', "${baseRevision}:$file")).ExitCode -eq 0
        if (-not $tracked) {
            if ($null -eq $removed) {
                $removed = [Collections.Generic.HashSet[string]]::new()
                $all = Invoke-FormatGit -RepoRoot $RepoRoot -Arguments @('diff', '-U0', '--no-renames', $BaseRevision, '--', 'product/*.cs')
                if ($all.ExitCode -ne 0) { throw "git diff failed for product C#: $($all.StdErr)" }
                foreach ($l in ($all.StdOut -split '\r?\n')) {
                    if ($l.StartsWith('-') -and -not $l.StartsWith('---')) { [void]$removed.Add($l.Substring(1).TrimEnd()) }
                }
            }
            $lineNo = 0
            foreach ($l in [IO.File]::ReadAllLines((Join-Path $RepoRoot $file))) {
                $lineNo++
                if (-not $removed.Contains($l.TrimEnd())) { [void]$set.Add($lineNo) }
            }
        }
        else {
            foreach ($m in [regex]::Matches($diff.StdOut, '(?m)^@@ -\S+ \+(\d+)(?:,(\d+))? @@')) {
                $start = [int]$m.Groups[1].Value
                $count = if ($m.Groups[2].Success) { [int]$m.Groups[2].Value } else { 1 }
                for ($i = $start; $i -lt $start + $count; $i++) { [void]$set.Add($i) }
            }
        }
        $touched[[IO.Path]::GetFullPath((Join-Path $RepoRoot $file))] = $set
    }
    return $touched
}
