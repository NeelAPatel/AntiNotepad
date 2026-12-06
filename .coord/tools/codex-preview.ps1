param(
    [Parameter(Position=0)][string]$Mode,
    [Parameter(Position=1)][string]$Role,
    [Parameter(Position=2)][string]$Task,
    [Parameter(Position=3)][string]$Brief,
    [string]$Said,
    [switch]$SelfTest,
    [string]$EncodedArgs,
    [Parameter(ValueFromRemainingArguments=$true)][string[]]$ExtraArgs = @()
)
$ErrorActionPreference = 'Stop'
if ($EncodedArgs) {
    $ExtraArgs = @($EncodedArgs.Substring(2).Split(':') | ForEach-Object { [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($_)) })
}
$root = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))

function Section([string]$text, [string]$name) {
    $m = [regex]::Match($text, '(?ms)^## ' + [regex]::Escape($name) + '\s*\r?\n(.*?)(?=^## |\z)')
    if ($m.Success) { return $m.Groups[1].Value.Trim() }
    return ''
}
function Folder([string]$path) {
    return [IO.Path]::GetFullPath($path).TrimEnd([char[]]'\/')
}
function Context {
    if ($Task -cnotmatch '^[A-Z][A-Za-z0-9]*(-[a-z0-9]+)+$') { throw 'Invalid task name.' }
    $wrapper = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'codex-run.sh') -Raw
    $tiers = @(); $tierRole = $Role; $seen = @{}
    $nextTable = [regex]::Match($wrapper, '(?m)^next\(\)\s*\{\s*case "\$1" in (.*?)\s*esac;\s*\}').Groups[1].Value
    if (!$nextTable) { throw 'Cannot read failover table.' }
    while ($tierRole) {
        if ($seen.ContainsKey($tierRole)) { throw 'Failover cycle in wrapper.' }; $seen[$tierRole] = $true
        $line = [regex]::Match($wrapper, '(?m)^\s*' + [regex]::Escape($tierRole) + '\)\s+echo "([^ ]+) \$\{(CODEX_(?:REVIEW_)?EFFORT):-([^}]+)\}";;')
        if (!$line.Success) { throw "Unknown role: $tierRole" }
        $effort = [Environment]::GetEnvironmentVariable($line.Groups[2].Value)
        if (!$effort) { $effort = $line.Groups[3].Value }
        $tiers += [ordered]@{ role=$tierRole; model=$line.Groups[1].Value; effort=$effort }
        $nextRole = ''
        foreach ($entry in [regex]::Matches($nextTable, '([^\s()]+)\)\s*echo\s+([^;]+);;')) {
            if ($tierRole -cin ($entry.Groups[1].Value -split '\|')) { $nextRole = $entry.Groups[2].Value.Trim('"'); break }
        }
        $tierRole = $nextRole
    }
    $model = $tiers[0].model; $effort = $tiers[0].effort
    $network = if ($env:CODEX_NETWORK -ceq '1') { '1' } else { '0' }
    $sandbox = if ($env:CODEX_SANDBOX) { $env:CODEX_SANDBOX } else { 'workspace-write' }
    if ($sandbox -notin @('workspace-write','read-only')) { throw 'Invalid sandbox.' }
    $work = if ($env:CODEX_WORKDIR) { Folder $env:CODEX_WORKDIR } else { Folder $root }
    $briefPath = (Resolve-Path -LiteralPath $Brief).ProviderPath
    $bytes = [IO.File]::ReadAllBytes($briefPath)
    $briefText = [Text.Encoding]::UTF8.GetString($bytes)
    $common = git -C $root rev-parse --path-format=absolute --git-common-dir 2>$null
    $main = if ($LASTEXITCODE -eq 0 -and $common) { Split-Path $common -Parent } else { $root }
    $cardLine = [regex]::Match($briefText, '(?m)^Card:\s*`?([^`\r\n]+?)`?\s*$')
    $cardPath = $briefPath
    if ($cardLine.Success) {
        $namedCard = $cardLine.Groups[1].Value.Trim()
        $cardPath = $null
        if ([IO.Path]::IsPathRooted($namedCard)) { throw 'Card path must be relative to the repo or worktree root; fix the Card: line.' }
        foreach ($cardRoot in @($root, $main | Select-Object -Unique)) {
            $tasksRoot = [IO.Path]::GetFullPath((Join-Path $cardRoot '.coord/tasks')).TrimEnd([char[]]'\/')
            $candidate = [IO.Path]::GetFullPath((Join-Path $cardRoot $namedCard))
            if ($candidate.StartsWith($tasksRoot + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase) -and
                (Test-Path -LiteralPath $candidate -PathType Leaf)) { $cardPath = $candidate; break }
        }
        if (!$cardPath) { throw 'Card must be a file under .coord/tasks of this checkout; fix the Card: line.' }
    }
    $card = [IO.File]::ReadAllText($cardPath)
    $files = Section $card 'Files'; $plan = Section $card 'Plan'
    $readOnlyTask = $Task -match '(?:-audit|-plan|-review)(?:-r[0-9]+|-review|-audit|-plan)*$'
    $briefFiles = Section $briefText 'Files'
    $listedPaths = @([regex]::Matches($briefFiles, '`([^`]+)`') | ForEach-Object { $_.Groups[1].Value })
    if ($listedPaths.Count -gt 0 -and @($listedPaths | Where-Object { $_ -notmatch '^\.coord/reports/[^/]+$' }).Count -eq 0) { $readOnlyTask = $true }
    if ($card -notmatch '(?m)^## Files\s*$' -and !$readOnlyTask) { throw 'Item card has no Files section; add a Card: line naming the item card.' }
    $declared = [regex]::Match($briefText, '(?im)\bWork folder:\s*`?((?:[A-Za-z]:[/\\]|/)[^`\r\n]+?)(?:`|\.\s+(?:Never|Read)\b|\s*$)')
    $folder = if ($declared.Success) { $declared.Groups[1].Value.Trim().TrimEnd('.') } else { '' }
    if (!$folder -and $briefText -ceq $card) {
        $branch = [regex]::Match($card, '(?im)^Branch:.*?`(\.claude/worktrees/[^`]+)`')
        if ($branch.Success) {
            $common = git -C $root rev-parse --path-format=absolute --git-common-dir 2>$null
            if ($LASTEXITCODE -ne 0) { throw 'Cannot find main checkout.' }
            $folder = Join-Path (Split-Path $common -Parent) $branch.Groups[1].Value
        }
    }
    $folderUnverified = $false
    if (!$folder -and $Mode -eq 'preview' -and $readOnlyTask) { $folder = $work; $folderUnverified = $true }
    if (!$folder) { throw 'Missing Work folder: add an explicit Work folder path to the brief.' }
    if (![string]::Equals((Folder $folder), $work, [StringComparison]::OrdinalIgnoreCase)) { throw "Wrong Work folder: brief says '$folder'; run uses '$work'." }
    $argsJson = ConvertTo-Json -InputObject @($ExtraArgs) -Compress
    $tiersJson = ConvertTo-Json -InputObject @($tiers) -Compress
    $metadata = [Text.Encoding]::UTF8.GetBytes("`n$files`n$Role`n$tiersJson`n$network`n$sandbox`n$work`n$argsJson")
    $all = [byte[]]::new($bytes.Length + $metadata.Length)
    [Array]::Copy($bytes, 0, $all, 0, $bytes.Length); [Array]::Copy($metadata, 0, $all, $bytes.Length, $metadata.Length)
    $hash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($all)).ToLowerInvariant()
    return @{ Brief=$briefText; BriefPath=$briefPath; Card=$card; Files=$files; Plan=$plan; Model=$model; Effort=$effort; Tiers=$tiers; Network=$network; Sandbox=$sandbox; Work=$work; FolderUnverified=$folderUnverified; Main=$main; Hash=$hash; ReadOnlyTask=$readOnlyTask }
}
function Drift($ctx) {
    $allowed = [regex]::Matches($ctx.Files, '`([^`]+)`') | ForEach-Object { $_.Groups[1].Value.TrimEnd('/') }
    $flags = @(); $excluded = $false; foreach ($line in ($ctx.Brief -split '\r?\n')) {
        if ($line -match '(?i)must not (touch|change)') { $excluded = $true; continue }
        if ($excluded -and $line -match '^\s*(?:#{1,6}\s|[-*]\s+\*\*[^*]+:\*\*)') { $excluded = $false }
        if ($excluded) { continue }
        if ($line -match '(?i)\b(read|never|do not)\b|^\s*(?:[-*]\s*)?branch\s*:') { continue }
        foreach ($m in [regex]::Matches($line, '`([^`\s]+/[^`\s]+)`')) {
            $p = $m.Groups[1].Value.TrimEnd('/')
            if ($p -match '^(\.coord/(logs|reports|tasks)/|build/|~/|(?:chore|feat|fix|docs|test|refactor|hotfix|release)/)') { continue }
            if (!($allowed | Where-Object { $p -eq $_ -or $p.StartsWith("$_/", [StringComparison]::OrdinalIgnoreCase) })) { $flags += $p }
        }
    }
    return @($flags | Select-Object -Unique)
}
function Run {
    $ctx = Context
    $ok = Join-Path $ctx.Main ".coord/logs/codex-ok/$Task.$Role.ok"
    switch ($Mode) {
        'check' {
            if (!(Test-Path -LiteralPath $ok)) { throw 'No recorded OK for this brief.' }
            $record = Get-Content -LiteralPath $ok -Raw | ConvertFrom-Json
            if ($record.fingerprint -cne $ctx.Hash) { throw 'Recorded OK does not match this brief or launch settings.' }
            Write-Output 'Launch approval matches.'
        }
        'ok' {
            if ([string]::IsNullOrWhiteSpace($Said)) { throw 'Supply the exact user yes with -Said.' }
            New-Item -ItemType Directory -Force -Path (Split-Path $ok) | Out-Null
            @{ fingerprint=$ctx.Hash; time=[DateTimeOffset]::Now.ToString('o'); quote=$Said } | ConvertTo-Json | Set-Content -LiteralPath $ok -Encoding utf8
            Write-Output "Recorded OK: $ok ($($ctx.Hash))"
        }
        'preview' {
            $goal = [regex]::Match($ctx.Plan, '(?im)^-\s*\*\*After:\*\*\s*(.+)$').Groups[1].Value
            $goal = ($goal -split '(?<=\.)\s+', 2)[0]
            if ($goal.Length -gt 160) { $goal = $goal.Substring(0, 160) }
            $must = [regex]::Match($ctx.Plan, '(?im)^-\s*\*\*Must not change:\*\*\s*(.+)$').Groups[1].Value
            if ($ctx.ReadOnlyTask -and !$goal) { $goal = 'Read-only task; see brief' }
            if ($ctx.ReadOnlyTask -and !$must) { $must = 'See brief and parent card' }
            $done = [regex]::Match($ctx.Brief, '(?im)Done means:\s*(.+)$').Groups[1].Value
            $reason = [regex]::Match($ctx.Brief, '(?im)^Role:\s*(.+)$').Groups[1].Value
            $reason = ($reason -split '\.\s+', 2)[0]
            $gates = [regex]::Match($ctx.Plan, '(?im)^-\s*\*\*Gates:\*\*\s*(.+)$').Groups[1].Value
            $times = @(); $ledger = Join-Path $ctx.Main '.coord/logs/usage.tsv'
            if (Test-Path $ledger) { foreach ($row in (Get-Content $ledger)) { $v = $row -split "`t"; if ($v.Count -ge 7 -and $v[2] -eq $Role -and $v[6] -match '^(\d+)s$') { $times += [int]$Matches[1] } } }
            $estimate = 'unknown (no usage history)'; if ($times.Count) { $times = @($times | Sort-Object); $n=$times.Count; $estimate = '{0:N1} minutes (median of {1} runs)' -f (($times[[int][math]::Floor(($n-1)/2)] + $times[[int][math]::Floor($n/2)])/120),$n }
            $flags = @(Drift $ctx)
            $tierDisplay = ($ctx.Tiers | ForEach-Object { "$($_.role): $($_.model) $($_.effort)" }) -join ' -> '
            $mayTouch = if ($ctx.Files) { "`n$($ctx.Files)" } else { ' none listed (read-only task)' }
            Write-Output "Goal: $(if ($goal) { $goal } else { 'Not found in Plan' })" "May touch:$mayTouch" "Must not touch: $(if ($must) { $must } else { 'Not found in Plan' })" "Done when: $(if ($done) { $done } else { 'Not found in brief' }); Gates: $(if ($gates) { $gates } else { 'not found' })" "Model and effort: $tierDisplay; $reason" "Work folder: $($ctx.Work)$(if ($ctx.FolderUnverified) { ' (unverified: brief must specify Work folder before approval)' })" "Time estimate: $estimate" "Risks and unknowns: sandbox=$($ctx.Sandbox); network=$($ctx.Network); offline checks depend on brief." "Drift flags (warnings): $(if ($flags.Count) { $flags -join ', ' } else { 'none detected' })" "Brief: $($ctx.BriefPath)" "Log: $($ctx.Main)/.coord/logs/$Task.$Role.log" "Report: $root/.coord/reports/$Task.md" "Fingerprint: $($ctx.Hash)"
        }
        default { throw 'Use preview, ok, or check.' }
    }
}
if ($SelfTest) {
    # Exercise the real parser and approval record in an isolated temporary checkout-shaped fixture.
    $test = Join-Path $env:TEMP ('codex-preview-' + [guid]::NewGuid())
    try {
        New-Item -ItemType Directory -Force (Join-Path $test '.coord/tasks'),(Join-Path $test '.coord/tools') | Out-Null
        Copy-Item (Join-Path $PSScriptRoot 'codex-run.sh') (Join-Path $test '.coord/tools/codex-run.sh')
        Set-Content (Join-Path $test '.coord/tasks/Loop24-loop-check-fixes.md') "## Plan`n- **After:** First sentence. Second sentence.`n## Files`n- ``tools/a.ps1```n"
        Set-Content (Join-Path $test 'brief-r2.md') "## Plan`n- **After:** First sentence. Second sentence.`n## Files`n- ``tools/a.ps1```n"
        $oldRoot=$root; $oldScript=$PSScriptRoot; $oldWork=$env:CODEX_WORKDIR; $oldNetwork=$env:CODEX_NETWORK; $oldEffort=$env:CODEX_EFFORT
        $root=$test; $PSScriptRoot=Join-Path $test '.coord/tools'; $env:CODEX_WORKDIR=$test
        $Role='quick'; $Task='Loop24-loop-check-fixes-r2'; $Brief=Join-Path $test 'brief-r2.md'; $Mode='check'
        try { Run; throw 'Expected missing folder refusal' } catch { if ($_.Exception.Message -notmatch 'Missing Work folder') { throw } }
        Add-Content $Brief "`n## Instructions`nWork folder: $test`n``tools/extra.ps1```nMust not touch:`n- ``tools/untouched.ps1```n- ``~/private/file```n## Next`n``chore/branch-name``"
        try { Run; throw 'Expected missing OK refusal' } catch { if ($_.Exception.Message -notmatch 'No recorded OK') { throw } }
        if (!(@(Drift (Context)) -contains 'tools/extra.ps1')) { throw 'Drift warning missing' }
        if (@(Drift (Context)) -contains 'tools/untouched.ps1') { throw 'Must-not-touch path flagged' }
        $Mode='preview'; $preview = @(Run); if ($preview[0] -cne 'Goal: First sentence.') { throw 'Goal is not the first sentence' }
        $Mode='ok'; $Said='yes'; Run | Out-Null; $Mode='check'; Run | Out-Null
        $env:CODEX_NETWORK='0'; $baseHash=(Context).Hash; $env:CODEX_NETWORK='1'; if ((Context).Hash -ceq $baseHash) { throw 'Network change did not change fingerprint' }; $env:CODEX_NETWORK='0'
        $Role='reviewer'; $env:CODEX_EFFORT='low'; $baseHash=(Context).Hash; $env:CODEX_EFFORT='xhigh'; if ((Context).Hash -ceq $baseHash) { throw 'Failover effort change did not change fingerprint' }; $Role='quick'; $env:CODEX_EFFORT=$oldEffort; $env:CODEX_NETWORK=$oldNetwork
        # A brief without Card is its own card, including real names ending in -audit.
        $Mode='preview'; $output=@(Run)
        if (($output -join "`n") -notmatch 'tools/a.ps1') { throw 'Brief as card failed' }
        $audit = Join-Path $test '.coord/tasks/Loop24-loop-check-fixes-audit.md'
        Set-Content $audit "## Plan`n- **After:** Audit card.`n## Files`n- ``tools/audit.ps1```nWork folder: $test"
        $Brief=$audit; $Task='Loop24-loop-check-fixes-audit'; $output=@(Run)
        if (($output -join "`n") -notmatch 'tools/audit.ps1') { throw 'Audit card did not resolve as itself' }
        $review = Join-Path $test 'review.md'
        Set-Content $review "# Review`nCard: .coord/tasks/Loop24-loop-check-fixes.md`nWork folder: $test"
        $Brief=$review; $Task='Loop24-loop-check-fixes-review'; $output=@(Run)
        if (($output -join "`n") -notmatch 'tools/a.ps1') { throw 'Review did not resolve parent card' }
        $baseHash=(Context).Hash
        Add-Content (Join-Path $test '.coord/tasks/Loop24-loop-check-fixes.md') '- ``tools/new.ps1``'
        if ((Context).Hash -ceq $baseHash) { throw 'Parent Files change did not change fingerprint' }
        Set-Content $review "Card: .coord/tasks/missing.md`nWork folder: $test"
        try { Run; throw 'Expected missing card refusal' } catch { if ($_.Exception.Message -notmatch 'fix the Card: line') { throw } }
        Set-Content (Join-Path $test 'outside-card.md') "## Plan`n- **After:** Outside card.`n## Files`n- ``tools/outside.ps1```n"
        Set-Content $review "Card: .coord/tasks/../../outside-card.md`nWork folder: $test"
        try { Run; throw 'Expected outside tasks card refusal' } catch { if ($_.Exception.Message -notmatch 'Card must be a file under \.coord/tasks of this checkout') { throw } }
        Set-Content $review "# Brief`nWork folder: $test"
        $Task='Loop24-loop-check-fixes-r2'
        try { Run; throw 'Expected missing Files refusal' } catch { if ($_.Exception.Message -notmatch 'add a Card: line naming the item card') { throw } }
        $Brief=Join-Path $test 'brief-r2.md'
        $Task='Loop24-loop-check-fixes-r2'; $Mode='check'
        $ExtraArgs=@('--example', 'changed'); try { Run; throw 'Expected changed arguments refusal' } catch { if ($_.Exception.Message -notmatch 'does not match') { throw } }; $ExtraArgs=@()
        $copy = Join-Path $test 'brief-copy.md'; Copy-Item $Brief $copy; $Brief=$copy; Run | Out-Null
        Add-Content $Brief 'edit'
        try { Run; throw 'Expected stale OK refusal' } catch { if ($_.Exception.Message -notmatch 'does not match') { throw } }
        Write-Output 'PASS: folder and approval checks, drift, explicit cards, network and failover fingerprints'
    } finally {
        $root=$oldRoot; $PSScriptRoot=$oldScript; $env:CODEX_WORKDIR=$oldWork; $env:CODEX_NETWORK=$oldNetwork; $env:CODEX_EFFORT=$oldEffort
        if (Test-Path $test) { Remove-Item -LiteralPath $test -Recurse -Force }
    }
    exit 0
}
try { Run } catch { [Console]::Error.WriteLine($_.Exception.Message); exit 3 }
