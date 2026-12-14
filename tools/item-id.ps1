[CmdletBinding()]
param(
    [Parameter(Position=0)][string]$Command,
    [Parameter(Position=1)][string]$Value,
    [Parameter(Position=2)][string]$Slug,
    [string]$Said,
    [string]$Root,
    [switch]$SelfTest
)
$ErrorActionPreference = 'Stop'

function Read-JsonFile([string]$Path) {
    $data = Get-Content -LiteralPath $Path -Raw -Encoding UTF8 | ConvertFrom-Json -AsHashtable -NoEnumerate -ErrorAction Stop
    if ($null -eq $data) { throw "Empty or unreadable JSON: $Path" }
    return ,$data
}
function Write-AtomicJson([string]$Path, $Data) {
    $temp = "$Path.$([guid]::NewGuid().ToString('N')).tmp"
    try {
        $json = ConvertTo-Json -InputObject $Data -Depth 100
        [IO.File]::WriteAllText($temp, $json + [Environment]::NewLine, [Text.UTF8Encoding]::new($false))
        [IO.File]::Move($temp, $Path, $true)
    } finally {
        if ([IO.File]::Exists($temp)) { [IO.File]::Delete($temp) }
    }
}
function Get-Lock([string]$Path) {
    $until = [DateTime]::UtcNow.AddSeconds(30)
    while ($true) {
        try { return [IO.File]::Open($Path, [IO.FileMode]::OpenOrCreate, [IO.FileAccess]::ReadWrite, [IO.FileShare]::None) }
        catch [IO.IOException] {
            if ([DateTime]::UtcNow -ge $until) { throw "Timed out acquiring lock: $Path" }
            Start-Sleep -Milliseconds 50
        }
    }
}
function Current-Era([string]$Base) {
    $eras = Read-JsonFile (Join-Path $Base 'tools/roadmap/eras.json')
    if ($eras.Count -eq 0 -or [string]::IsNullOrWhiteSpace($eras[-1].name)) { throw 'No current era in eras.json' }
    return [string]$eras[-1].name
}
function Get-Counter($Data, [string]$Era, [string]$Prefix, [bool]$Create) {
    if (-not $Data.Contains('eras')) { if (-not $Create) { return $null }; $Data['eras'] = [ordered]@{} }
    if (-not $Data.eras.Contains($Era)) { if (-not $Create) { return $null }; $Data.eras[$Era] = [ordered]@{} }
    if (-not $Data.eras[$Era].Contains($Prefix)) {
        if (-not $Create) { return $null }
        $Data.eras[$Era][$Prefix] = [ordered]@{ last = 0; skip = @(); working = @(); items = [ordered]@{} }
    }
    return $Data.eras[$Era][$Prefix]
}
function Next-Number($Counter) {
    if ($null -eq $Counter) { return 1 }
    $n = [int]$Counter.last + 1
    while (@($Counter.skip) -contains $n) { $n++ }
    return $n
}
function Invoke-CommandMain {
    $common = & git -C $PSScriptRoot rev-parse --path-format=absolute --git-common-dir 2>$null
    if ($LASTEXITCODE -ne 0 -or -not $common) { throw 'Cannot locate main checkout using git rev-parse.' }
    $main = [IO.Path]::GetFullPath((Split-Path -Parent $common)).TrimEnd('\','/')
    if ($Root) {
        $base = [IO.Path]::GetFullPath($Root).TrimEnd('\','/')
        if ([string]::Equals($base, $main, [StringComparison]::OrdinalIgnoreCase)) { throw '-Root may not be the main checkout.' }
    } else { $base = $main }
    $directorsPath = Join-Path $base '.coord/directors.json'
    $erasPath = Join-Path $base 'tools/roadmap/eras.json'
    switch -CaseSensitive ($Command) {
        'next' {
            if ($Value -cnotin @('A','D','T','Loop')) { throw 'Unknown or retired prefix.' }
            if ($Slug -cnotmatch '^[a-z0-9]+(-[a-z0-9]+)*$') { throw 'Malformed slug.' }
            if ([string]::IsNullOrWhiteSpace($Said)) { throw '-Said must contain the user''s words.' }
            $lock = Get-Lock "$directorsPath.lock"
            try {
                $era = Current-Era $base
                $data = Read-JsonFile $directorsPath
                $counter = Get-Counter $data $era $Value $true
                $number = Next-Number $counter
                $name = "$Value$number-$Slug"
                if (Test-Path -LiteralPath (Join-Path $base ".coord/tasks/$name.md") -PathType Leaf) { throw "Card already exists: $name" }
                foreach ($eraData in $data.eras.Values) {
                    foreach ($prefix in @('A','D','T','Loop','L')) {
                        if (-not $eraData.Contains($prefix)) { continue }
                        $existing = $eraData[$prefix]
                        if (@($existing.working) -ccontains $name) { throw "Name already held: $name" }
                        if ($existing.items) {
                            foreach ($key in $existing.items.Keys) {
                                if ("$prefix$key-$($existing.items[$key].name)" -ceq $name) { throw "Name already held: $name" }
                            }
                        }
                    }
                }
                if (-not $counter.Contains('items') -or $null -eq $counter.items) { $counter['items'] = [ordered]@{} }
                $counter.last = $number
                $counter.items["$number"] = [ordered]@{ name = $Slug; said = $Said }
                $counter.working = @($counter.working) + @($name)
                Write-AtomicJson $directorsPath $data
                Write-Output $name
            } finally { $lock.Dispose() }
        }
        'done' {
            if ([string]::IsNullOrWhiteSpace($Value)) { throw 'A name is required.' }
            $lock = Get-Lock "$directorsPath.lock"
            try {
                $data = Read-JsonFile $directorsPath
                $era = Current-Era $base
                foreach ($prefix in @('A','D','T','Loop')) {
                    $counter = Get-Counter $data $era $prefix $false
                    if ($null -ne $counter) { $counter.working = @($counter.working | Where-Object { $_ -cne $Value }) }
                }
                Write-AtomicJson $directorsPath $data
            } finally { $lock.Dispose() }
        }
        'show' {
            $data = Read-JsonFile $directorsPath
            $era = Current-Era $base
            Write-Output $era
            foreach ($prefix in @('A','D','T','Loop')) {
                $counter = Get-Counter $data $era $prefix $false
                $last = if ($null -eq $counter) { 0 } else { [int]$counter.last }
                $working = if ($null -eq $counter) { '' } else { @($counter.working) -join ', ' }
                Write-Output ("{0}: latest {1}; next {2}; working: {3}" -f $prefix, $last, (Next-Number $counter), $working)
            }
        }
        'check' {
            if ($Value -cnotmatch '^(?:E([0-9]+):)?(Loop|A|D|T)([0-9]+)([a-z]?)-([a-z0-9]+(?:-[a-z0-9]+)*)$') { throw 'Malformed name.' }
            $tag = $Matches[1]; $prefix = $Matches[2]; $number = $Matches[3]; $step = $Matches[4]; $nameSlug = $Matches[5]
            $untagged = if ($tag) { $Value.Substring($Value.IndexOf(':') + 1) } else { $Value }
            $data = Read-JsonFile $directorsPath
            $era = if ($tag) { "Era $tag" } else { Current-Era $base }
            $counter = Get-Counter $data $era $prefix $false
            if (Test-Path -LiteralPath (Join-Path $base ".coord/tasks/$untagged.md") -PathType Leaf) { return }
            if ($null -eq $counter -or [long]$number -gt [long]$counter.last -or [long]$number -lt 1) { throw 'Number was never issued.' }
            if ($counter.items -and $counter.items.Contains($number)) {
                if ($step) { return }
                $held = [string]$counter.items[$number].name
                if ($nameSlug -ceq $held -or $nameSlug -cmatch ('^' + [regex]::Escape($held) + '-r[0-9]+(?:-review)?$')) { return }
                throw "Number held by another slug: $held"
            }
            throw 'Number was never issued.'
        }
        'new-era' {
            if ([string]::IsNullOrWhiteSpace($Value)) { throw 'An era name is required.' }
            $null = Read-JsonFile $directorsPath
            $eras = Read-JsonFile $erasPath
            Write-AtomicJson $erasPath @($eras + @([ordered]@{ name = $Value }))
        }
        default { throw 'Use next, done, show, check, or new-era.' }
    }
}

function Invoke-SelfTest {
    $testRoot = Join-Path ([IO.Path]::GetTempPath()) ('item-id-' + [guid]::NewGuid().ToString('N'))
    try {
        New-Item -ItemType Directory -Force (Join-Path $testRoot '.coord/tasks'), (Join-Path $testRoot 'tools/roadmap') | Out-Null
        [IO.File]::WriteAllText((Join-Path $testRoot '.coord/directors.json'), '{"directors":[],"eras":{"Era 1":{"A":{"last":47,"skip":[60],"working":["A46-living-test-coverage"],"items":{"46":{"name":"living-test-coverage","said":"the user''s words"}}}}}}')
        [IO.File]::WriteAllText((Join-Path $testRoot 'tools/roadmap/eras.json'), '[{"name":"Era 1"}]')
        function Run-Case([string[]]$Arguments, [bool]$Success = $true) {
            $result = & pwsh -NoProfile -File $PSCommandPath @Arguments -Root $testRoot 2>&1
            if (($LASTEXITCODE -eq 0) -ne $Success) { throw "Unexpected exit for $($Arguments -join ' '): $result" }
            return "$result"
        }
        $result = Run-Case @('next','A','x','-Said','y')
        if ($result.Trim() -cne 'A48-x') { throw "Wrong next name: $result" }
        $state = Read-JsonFile (Join-Path $testRoot '.coord/directors.json')
        if ($state.eras['Era 1'].A.working -cnotcontains 'A48-x') { throw 'Reservation not in working.' }
        $null = Run-Case @('next','A','missing') $false
        [IO.File]::WriteAllText((Join-Path $testRoot '.coord/tasks/A49-card-exists.md'), '')
        $result = Run-Case @('next','A','card-exists','-Said','y') $false
        if ($result -notmatch 'Card already exists: A49-card-exists') { throw "Wrong refusal: $result" }
        $state = Read-JsonFile (Join-Path $testRoot '.coord/directors.json')
        if ($state.eras['Era 1'].A.last -ne 48) { throw 'Card refusal changed the counter.' }
        $null = Run-Case @('done','A48-x')
        $state = Read-JsonFile (Join-Path $testRoot '.coord/directors.json')
        if ($state.eras['Era 1'].A.working -ccontains 'A48-x') { throw 'Done did not remove working name.' }
        $a = Start-Process pwsh -ArgumentList @('-NoProfile','-File',"`"$PSCommandPath`"",'next','A','parallel-one','-Said','y','-Root',"`"$testRoot`"") -PassThru -NoNewWindow -RedirectStandardOutput (Join-Path $testRoot 'a.out') -RedirectStandardError (Join-Path $testRoot 'a.err')
        $b = Start-Process pwsh -ArgumentList @('-NoProfile','-File',"`"$PSCommandPath`"",'next','A','parallel-two','-Said','y','-Root',"`"$testRoot`"") -PassThru -NoNewWindow -RedirectStandardOutput (Join-Path $testRoot 'b.out') -RedirectStandardError (Join-Path $testRoot 'b.err')
        $a.WaitForExit(); $b.WaitForExit()
        if ($a.ExitCode -ne 0 -or $b.ExitCode -ne 0) { throw "Parallel calls failed: $([IO.File]::ReadAllText((Join-Path $testRoot 'a.err'))) $([IO.File]::ReadAllText((Join-Path $testRoot 'b.err')))" }
        $one = [IO.File]::ReadAllText((Join-Path $testRoot 'a.out')).Trim()
        $two = [IO.File]::ReadAllText((Join-Path $testRoot 'b.out')).Trim()
        if ($one -cnotmatch '^A([0-9]+)-parallel-one$') { throw "Bad parallel name: $one" }; $first = $Matches[1]
        if ($two -cnotmatch '^A([0-9]+)-parallel-two$' -or $Matches[1] -eq $first) { throw "Parallel numbers not distinct: $one, $two" }
        $null = Run-Case @('check','A46-living-test-coverage')
        $null = Run-Case @('check','A46-other') $false
        $null = Run-Case @('check','A5x-bad') $false
        $null = Run-Case @('new-era','Era 2')
        $result = Run-Case @('next','A','fresh','-Said','y')
        if ($result.Trim() -cne 'A1-fresh') { throw "New era did not reset: $result" }
        $state = Read-JsonFile (Join-Path $testRoot '.coord/directors.json')
        if (-not $state.eras.Contains('Era 2') -or $state.eras['Era 2'].A.items['1'].name -cne 'fresh') { throw 'New reservation was not stored under Era 2.' }
        $null = Run-Case @('check','E1:A46-living-test-coverage')
        [IO.File]::WriteAllText((Join-Path $testRoot '.coord/directors.json'), '{invalid')
        $null = Run-Case @('new-era','Era 3') $false
        $eras = Read-JsonFile (Join-Path $testRoot 'tools/roadmap/eras.json')
        if ($eras.Count -ne 2 -or $eras[-1].name -cne 'Era 2') { throw 'Failed new-era changed eras.json.' }
        Write-Output 'ITEM ID SELFTEST PASS'
    } finally { if (Test-Path -LiteralPath $testRoot) { Remove-Item -LiteralPath $testRoot -Recurse -Force } }
}
try {
    if ($SelfTest) { Invoke-SelfTest } else { Invoke-CommandMain }
} catch {
    [Console]::Error.WriteLine($_.Exception.Message)
    exit 1
}
