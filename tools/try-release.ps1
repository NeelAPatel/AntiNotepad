[CmdletBinding()]
param([string]$Tag, [string]$Repo = 'NeelAPatel/AntiNotepad', [string]$Zip, [string]$Checksum, [switch]$SelfTest)
$ErrorActionPreference = 'Stop'
function Save-RunValue([string]$Path) {
    $key = [Microsoft.Win32.Registry]::CurrentUser.CreateSubKey($Path)
    try {
        $exists = @($key.GetValueNames()) -contains 'AntiNotepad'
        if ($exists) { return @{ Exists = $true; Value = $key.GetValue('AntiNotepad', $null, 'DoNotExpandEnvironmentNames'); Kind = $key.GetValueKind('AntiNotepad') } }
        return @{ Exists = $false }
    } finally { $key.Dispose() }
}
function Restore-RunValue([string]$Path, [hashtable]$Saved) {
    $key = [Microsoft.Win32.Registry]::CurrentUser.CreateSubKey($Path)
    try {
        if ($Saved.Exists) { $key.SetValue('AntiNotepad', $Saved.Value, $Saved.Kind) }
        else { $key.DeleteValue('AntiNotepad', $false) }
    } finally { $key.Dispose() }
}
function Test-TrialRan([bool]$ExitedEarly) { return -not $ExitedEarly }
if ($SelfTest) {
    $keyPath = 'Software\AntiNotepad-release-test-' + [guid]::NewGuid().ToString('N')
    try {
        $key = [Microsoft.Win32.Registry]::CurrentUser.CreateSubKey($keyPath)
        $key.SetValue('AntiNotepad', '%TEMP%\fixture', [Microsoft.Win32.RegistryValueKind]::ExpandString); $key.Dispose()
        $saved = Save-RunValue $keyPath
        $key = [Microsoft.Win32.Registry]::CurrentUser.OpenSubKey($keyPath, $true); $key.DeleteValue('AntiNotepad'); $key.Dispose()
        Restore-RunValue $keyPath $saved
        $again = Save-RunValue $keyPath
        if (-not $again.Exists -or $again.Value -cne '%TEMP%\fixture' -or $again.Kind -ne 'ExpandString') { throw 'Registry restoration failed.' }
        if ((Test-TrialRan $true) -or -not (Test-TrialRan $false)) { throw 'Trial duration decision failed.' }
        Write-Host 'try-release self-test: PASS'
    } finally { [Microsoft.Win32.Registry]::CurrentUser.DeleteSubKeyTree($keyPath, $false) }
    return
}
if (-not $Zip -and -not $Tag) { throw 'Supply -Tag for a draft or -Zip and -Checksum for local files.' }
$root = Join-Path ([IO.Path]::GetTempPath()) ('AntiNotepad-trial-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $root | Out-Null
if (-not $Zip) {
    if ($Tag -cnotmatch '^v\d+\.\d+\.\d+$' -or $Repo -notmatch '^[\w.-]+/[\w.-]+$') { throw 'Invalid tag or repository.' }
    & gh release download $Tag --repo $Repo --dir $root --pattern '*.zip' --pattern SHA256SUMS.txt
    if ($LASTEXITCODE -ne 0) { throw 'Could not download the release assets.' }
    $archives = @(Get-ChildItem -LiteralPath $root -Filter '*.zip')
    if ($archives.Count -ne 1) { throw 'Expected one zip.' }
    $Zip = $archives[0].FullName; $Checksum = Join-Path $root 'SHA256SUMS.txt'
}
if (-not $Checksum) { throw 'Supply the checksum file.' }
$name = [IO.Path]::GetFileName($Zip)
$lines = @(Get-Content -LiteralPath $Checksum | Where-Object { $_ -cmatch '^([0-9a-f]{64})  (.+)$' -and $Matches[2] -ceq $name })
if ($lines.Count -ne 1) { throw 'No unique matching checksum.' }
$expected = $lines[0].Substring(0, 64)
if ((Get-FileHash -LiteralPath $Zip -Algorithm SHA256).Hash.ToLowerInvariant() -cne $expected) { throw 'Checksum mismatch.' }
$extract = Join-Path $root 'app'; $data = Join-Path $root 'notes'
Expand-Archive -LiteralPath $Zip -DestinationPath $extract
New-Item -ItemType Directory -Path $data | Out-Null
$exe = Join-Path $extract 'AntiNotepad.exe'
if (-not (Test-Path -LiteralPath $exe -PathType Leaf)) { throw 'The archive does not contain AntiNotepad.exe.' }
$runKey = 'Software\Microsoft\Windows\CurrentVersion\Run'
$saved = Save-RunValue $runKey
$info = [Diagnostics.ProcessStartInfo]::new($exe)
$info.UseShellExecute = $false
foreach ($key in @($info.Environment.Keys)) { if ($key.StartsWith('ANTINOTEPAD_', [StringComparison]::OrdinalIgnoreCase)) { [void]$info.Environment.Remove($key) } }
$info.Environment['ANTINOTEPAD_DATA'] = $data
$info.Environment['ANTINOTEPAD_SLOT'] = 'Silver'
$info.Environment['ANTINOTEPAD_HOTKEY'] = 'Ctrl+Alt+Shift+6'
$info.Environment['ANTINOTEPAD_NEWNOTE_HOTKEY'] = 'Ctrl+Alt+Shift+F6'
Write-Host "Trial notes: $data"
Write-Host 'Use disposable notes. Do not change Storage or Start with Windows. Quit the trial from its tray when finished.'
try {
    $sid = [Security.Principal.WindowsIdentity]::GetCurrent().User.Value
    $suffix = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($sid))).Substring(0,20)
    $mutex = [Threading.Mutex]::new($false, "Local\AntiNotepad-dev-silver-$suffix-Mutex")
    $owned = $false
    try {
        try { $owned = $mutex.WaitOne(0) } catch [Threading.AbandonedMutexException] { $owned = $true }
        if (-not $owned) { throw 'Silver is already in use. Close the Silver dev copy and try again.' }
    } finally { if ($owned) { $mutex.ReleaseMutex() }; $mutex.Dispose() }
    $process = [Diagnostics.Process]::Start($info)
    try {
        if (-not (Test-TrialRan $process.WaitForExit(5000))) { throw 'The trial did not run: the app exited within five seconds. A Silver copy may have started; close it and try again.' }
        $process.WaitForExit()
    } finally { $process.Dispose() }
} finally { Restore-RunValue $runKey $saved }
Write-Host 'Trial exited; the Start with Windows entry was restored.'
