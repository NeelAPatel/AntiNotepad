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
        $Data.eras[$Era][$Prefix] = [ordered]@{ last = 0; latest = ''; skip = @(); working = @() }
    }
    return $Data.eras[$Era][$Prefix]
}
function Next-Number($Counter) {
    if ($null -eq $Counter) { return 1 }
    $n = [int]$Counter.last + 1
    while (@($Counter.skip) -contains $n) { $n++ }
    return $n
}
function Parse-Name([string]$Name) {
    if ($Name -cnotmatch '^(?:E([0-9]+):)?(Loop|A|D|T|L)([0-9]+)([a-z]?)(?:-([0-9]+))?-([a-z0-9]+(?:-[a-z0-9]+)*)$') { return $null }
    $slug = $Matches[6] -creplace '(?:-r[1-9][0-9]*)?(?:-review)$|-r[1-9][0-9]*$', ''
    return @{ tag = $Matches[1]; prefix = $Matches[2]; number = $Matches[3]; step = $Matches[4]; part = $Matches[5]; slug = $slug }
}
function Get-Cards([string]$Base) {
    $path = Join-Path $Base '.coord/tasks'
    if (Test-Path -LiteralPath $path) { Get-ChildItem -LiteralPath $path -File -Filter '*.md' }
}
function Invoke-CommandMain {
    $common = & git -C $PSScriptRoot rev-parse --path-format=absolute --git-common-dir 2>$null
    if ($LASTEXITCODE -ne 0 -or -not $common) { throw 'Cannot locate main checkout using git rev-parse.' }
    $main = [IO.Path]::GetFullPath((Split-Path -Parent $common)).TrimEnd('\','/')
    if ($Root) {
        $base = [IO.Path]::GetFullPath($Root).TrimEnd('\','/')
        if ($Command -cin @('next','done','new-era') -and [string]::Equals($base, $main, [StringComparison]::OrdinalIgnoreCase)) { throw '-Root may not be the main checkout.' }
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
                $requestedSlug = (Parse-Name $name).slug
                foreach ($card in @(Get-Cards $base)) {
                    $parsed = Parse-Name $card.BaseName
                    if ($null -ne $parsed -and $parsed.slug -ceq $requestedSlug) { throw "Name already held: $($card.BaseName)" }
                }
                foreach ($eraData in $data.eras.Values) {
                    foreach ($prefix in @('A','D','T','Loop','L')) {
                        if (-not $eraData.Contains($prefix)) { continue }
                        $existing = $eraData[$prefix]
                        foreach ($held in @($existing.working)) {
                            $parsed = Parse-Name $held
                            if ($null -ne $parsed -and $parsed.slug -ceq $requestedSlug) { throw "Name already held: $held" }
                        }
                    }
                }
                $counter.last = $number
                $counter.latest = $Slug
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
                $latest = if ($null -eq $counter) { '' } else { [string]$counter.latest }
                Write-Output ("{0}: latest {0}{1}-{2}; next {3}; working: {4}" -f $prefix, $last, $latest, (Next-Number $counter), $working)
            }
        }
        'check' {
            $parsed = Parse-Name $Value
            if ($null -eq $parsed) { throw 'Malformed name.' }
            $era = Current-Era $base
            if ($parsed.tag) {
                $tagEra = "Era $($parsed.tag)"
                $eras = Read-JsonFile $erasPath
                if ($tagEra -cnotin @($eras | ForEach-Object { $_.name })) { throw 'Unknown era.' }
                if ($tagEra -cne $era) { return }
            }
            $cards = @(Get-Cards $base)
            $same = @($cards | Where-Object { $p = Parse-Name $_.BaseName; $null -ne $p -and -not $p.tag -and $p.prefix -ceq $parsed.prefix -and $p.number -ceq $parsed.number })
            if ($parsed.prefix -ceq 'L') {
                $untagged = if ($parsed.tag) { $Value.Substring($Value.IndexOf(':') + 1) } else { $Value }
                foreach ($card in $same) { $p = Parse-Name $card.BaseName; if ($card.BaseName -ceq $untagged -or $p.slug -ceq $parsed.slug) { return } }
                throw 'L is retired.'
            }
            $data = Read-JsonFile $directorsPath
            $counter = Get-Counter $data $era $parsed.prefix $false
            $number = [bigint]::Parse($parsed.number)
            $numberPattern = '^' + [regex]::Escape($parsed.prefix + $parsed.number) + '(?![0-9])'
            $numberCards = @($cards | Where-Object { $_.BaseName -cmatch $numberPattern })
            if ($null -eq $counter -or $number -lt 1 -or ($number -gt [bigint]$counter.last -and (-not (@($counter.skip) -contains $number) -or $numberCards.Count -eq 0))) { throw 'Number was never issued.' }
            if ($parsed.step -or $parsed.part) { return }
            $eras = Read-JsonFile $erasPath
            $from = [string]$eras[-1].from
            $oldCards = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
            if (-not [string]::IsNullOrWhiteSpace($from)) {
                $oldPaths = @(& git -C $PSScriptRoot ls-tree -r --name-only --full-tree $from -- .coord/tasks/ 2>$null)
                if ($LASTEXITCODE -ne 0) { throw "Cannot read current era from commit: $from" }
                foreach ($path in $oldPaths) { [void]$oldCards.Add([IO.Path]::GetFileName($path)) }
            }
            $held = @($same | Where-Object { -not $oldCards.Contains($_.Name) } | ForEach-Object { $p = Parse-Name $_.BaseName; if (-not $p.step -and -not $p.part) { $p.slug } })
            foreach ($slug in $held) {
                if ($slug -cne $parsed.slug -and -not $slug.StartsWith($parsed.slug + '-', [StringComparison]::Ordinal) -and -not $parsed.slug.StartsWith($slug + '-', [StringComparison]::Ordinal)) { throw "Number held by another slug: $slug" }
            }
        }
        'new-era' {
            if ([string]::IsNullOrWhiteSpace($Value)) { throw 'An era name is required.' }
            $lock = Get-Lock "$directorsPath.lock"
            try {
                $null = Read-JsonFile $directorsPath
                $eras = Read-JsonFile $erasPath
                $head = & git -C $PSScriptRoot rev-parse --short HEAD 2>$null
                if ($LASTEXITCODE -ne 0 -or -not $head) { throw 'Cannot read HEAD for new era.' }
                Write-AtomicJson $erasPath @($eras + @([ordered]@{ name = $Value; from = $head.Trim() }))
            } finally { $lock.Dispose() }
        }
        default { throw 'Use next, done, show, check, or new-era.' }
    }
}

function Invoke-SelfTest {
    $testRoot = Join-Path ([IO.Path]::GetTempPath()) ('item-id-' + [guid]::NewGuid().ToString('N'))
    try {
        New-Item -ItemType Directory -Force (Join-Path $testRoot '.coord/tasks'), (Join-Path $testRoot 'tools/roadmap') | Out-Null
        [IO.File]::WriteAllText((Join-Path $testRoot '.coord/directors.json'), '{"directors":[],"eras":{"Era 1":{"A":{"last":47,"latest":"ui-logic-split","skip":[60],"working":["A46-living-test-coverage"]},"Loop":{"last":54,"latest":"item-numbering","skip":[],"working":[]}}}}')
        [IO.File]::WriteAllText((Join-Path $testRoot 'tools/roadmap/eras.json'), '[{"name":"Era 0"},{"name":"Era 1","from":"a2b7b5e4"}]')
        function Run-Case([string[]]$Arguments, [bool]$Success = $true) {
            $result = & pwsh -NoProfile -File $PSCommandPath @Arguments -Root $testRoot 2>&1
            if (($LASTEXITCODE -eq 0) -ne $Success) { throw "Unexpected exit for $($Arguments -join ' '): $result" }
            return "$result"
        }
        foreach ($card in @('A47-ui-logic-split','A45-release-e2e','A45-release-e2e-audit','L6-lv4-docs-diet')) { [IO.File]::WriteAllText((Join-Path $testRoot ".coord/tasks/$card.md"), '') }
        [IO.File]::WriteAllText((Join-Path $testRoot '.coord/tasks/A42-padview-commands-plan.md'), '')
        $null = Run-Case @('check','A42-pin-inset')
        [IO.File]::WriteAllText((Join-Path $testRoot '.coord/tasks/A42-pin-inset.md'), '')
        [IO.File]::WriteAllText((Join-Path $testRoot '.coord/tasks/A42-unrelated-newer.md'), '')
        $result = Run-Case @('check','A42-pin-inset') $false
        if ($result -notmatch 'Number held by another slug: unrelated-newer') { throw "New card did not refuse: $result" }
        Remove-Item -LiteralPath (Join-Path $testRoot '.coord/tasks/A42-unrelated-newer.md')
        [IO.File]::WriteAllText((Join-Path $testRoot 'tools/roadmap/eras.json'), '[{"name":"Era 0"},{"name":"Era 1"}]')
        $result = Run-Case @('check','A42-pin-inset') $false
        if ($result -notmatch 'Number held by another slug: padview-commands-plan') { throw "Missing from ignored an old card: $result" }
        [IO.File]::WriteAllText((Join-Path $testRoot 'tools/roadmap/eras.json'), '[{"name":"Era 0"},{"name":"Era 1","from":"bad-commit-for-test"}]')
        $result = Run-Case @('check','A42-pin-inset') $false
        if ($result -notmatch 'Cannot read current era from commit') { throw "Unreadable commit was not refused: $result" }
        [IO.File]::WriteAllText((Join-Path $testRoot 'tools/roadmap/eras.json'), '[{"name":"Era 0"},{"name":"Era 1","from":"a2b7b5e4"}]')
        foreach ($name in @('A47-ui-logic-split','Loop54a-x','Loop54a-x-r1','Loop44b-2-limit-resume','A35a-data-safety-r2-review','E0:A12-old-thing','L6-lv4-docs-diet','A45-release-e2e','A45-release-e2e-audit','A5x-bad')) { $null = Run-Case @('check',$name) }
        foreach ($case in @(@('A99-x','Number was never issued.'),@('A47-other','Number held by another slug: ui-logic-split'),@('L7-nothing','L is retired.'),@('E9:A44-x','Unknown era.'),@('A5X-bad','Malformed name.'),@('A60-version-0-7-2','Number was never issued.'))) {
            $result = Run-Case @('check',$case[0]) $false
            if (-not $result.Contains($case[1])) { throw "Wrong refusal for $($case[0]): $result" }
        }
        [IO.File]::WriteAllText((Join-Path $testRoot '.coord/tasks/A60-version-0-7-2.md'), '')
        $null = Run-Case @('check','A60-version-0-7-2')
        $result = Run-Case @('next','Loop','y','-Said','words')
        if ($result.Trim() -cne 'Loop55-y') { throw "Wrong next name: $result" }
        $result = Run-Case @('next','A','x','-Said','y')
        if ($result.Trim() -cne 'A48-x') { throw "Wrong next name: $result" }
        $state = Read-JsonFile (Join-Path $testRoot '.coord/directors.json')
        if ($state.eras['Era 1'].Loop.latest -cne 'y') { throw 'Latest slug not updated.' }
        if ($state.eras['Era 1'].A.working -cnotcontains 'A48-x') { throw 'Reservation not in working.' }
        $null = Run-Case @('next','A','missing') $false
        [IO.File]::WriteAllText((Join-Path $testRoot '.coord/tasks/A49-card-exists.md'), '')
        $result = Run-Case @('next','A','card-exists','-Said','y') $false
        if ($result -notmatch 'Name already held: A49-card-exists') { throw "Wrong refusal: $result" }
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
        $null = Run-Case @('check','A46-other')
        $null = Run-Case @('new-era','Era 2')
        $eras = Read-JsonFile (Join-Path $testRoot 'tools/roadmap/eras.json')
        $head = & git -C $PSScriptRoot rev-parse --short HEAD 2>$null
        if ($LASTEXITCODE -ne 0 -or $eras[-1].from -cne $head.Trim()) { throw 'New era did not record HEAD.' }
        $result = Run-Case @('next','A','fresh','-Said','y')
        if ($result.Trim() -cne 'A1-fresh') { throw "New era did not reset: $result" }
        $state = Read-JsonFile (Join-Path $testRoot '.coord/directors.json')
        if (-not $state.eras.Contains('Era 2') -or $state.eras['Era 2'].A.latest -cne 'fresh') { throw 'New reservation was not stored under Era 2.' }
        foreach ($eraData in $state.eras.Values) { foreach ($counter in $eraData.Values) { if ($counter.Contains('items')) { throw 'Items key was written.' } } }
        $null = Run-Case @('check','E1:A46-living-test-coverage')
        [IO.File]::WriteAllText((Join-Path $testRoot '.coord/directors.json'), '{invalid')
        $null = Run-Case @('new-era','Era 3') $false
        $eras = Read-JsonFile (Join-Path $testRoot 'tools/roadmap/eras.json')
        if ($eras.Count -ne 3 -or $eras[-1].name -cne 'Era 2') { throw 'Failed new-era changed eras.json.' }
        $liveRoot = Join-Path $testRoot 'live-copy'
        New-Item -ItemType Directory -Force (Join-Path $liveRoot '.coord/tasks'), (Join-Path $liveRoot 'tools/roadmap') | Out-Null
        Copy-Item -LiteralPath (Join-Path $PSScriptRoot '../.coord/directors.json') -Destination (Join-Path $liveRoot '.coord/directors.json')
        Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'roadmap/eras.json') -Destination (Join-Path $liveRoot 'tools/roadmap/eras.json')
        Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot '../.coord/tasks') -Filter '*.md' -File | Copy-Item -Destination (Join-Path $liveRoot '.coord/tasks')
        $liveState = Read-JsonFile (Join-Path $liveRoot '.coord/directors.json')
        $liveState.eras[(Current-Era $liveRoot)].A.last = 47
        Write-AtomicJson (Join-Path $liveRoot '.coord/directors.json') $liveState
        foreach ($n in 48..55) {
            $name = & pwsh -NoProfile -File $PSCommandPath next A "r13-fixture-$n" -Said test -Root $liveRoot 2>&1
            if ($LASTEXITCODE -ne 0 -or $name -cne "A$n-r13-fixture-$n") { throw "Live-copy next failed: $name" }
            $result = & pwsh -NoProfile -File $PSCommandPath check $name -Root $liveRoot 2>&1
            if ($LASTEXITCODE -ne 0) { throw "Live-copy check failed for ${name}: $result" }
        }
        Write-Output 'TEMP NEXT A48-A55 CHECK PASS'
        Write-Output 'ITEM ID SELFTEST PASS'
    } finally { if (Test-Path -LiteralPath $testRoot) { Remove-Item -LiteralPath $testRoot -Recurse -Force } }
}
try {
    if ($SelfTest) { Invoke-SelfTest } else { Invoke-CommandMain }
} catch {
    [Console]::Error.WriteLine($_.Exception.Message)
    exit 1
}
