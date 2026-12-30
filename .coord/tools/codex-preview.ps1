param(
    [Parameter(Position=0)][string]$Mode,
    [Parameter(Position=1)][string]$Role,
    [Parameter(Position=2)][string]$Task,
    [Parameter(Position=3)][string]$Brief,
    [string]$Said,
    [switch]$SelfTest,
    [switch]$Repro,
    [switch]$Unclear,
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
function Assert-LaunchBounds([string]$name, [string]$card, [string]$brief, [bool]$readOnly, [string]$cardId) {
    if ($name -cmatch ('^' + [regex]::Escape($cardId) + '-r([0-9]+)$') -and [long]$Matches[1] -ge 3) {
        $round = [long]$Matches[1]; $covered = $false
        foreach ($raise in [regex]::Matches($card, '(?m)^Rounds raised \(user, \d{4}-\d{2}-\d{2}, up to -r(\d+)\): "[^"\r\n]+"\s*$')) {
            if ([long]$raise.Groups[1].Value -ge $round) { $covered = $true }
        }
        if (!$covered) { throw 'Round needs a bounded Rounds raised line with the user quote in the card.' }
    }
    if ($readOnly) { return }
    foreach ($source in @($card, $brief)) {
        $claudeSection = $false
        foreach ($line in ((Section $source 'Files') -split '\r?\n')) {
            if ($line -match '^\s*(?:[-*]\s*)?Claude before launch\b') { $claudeSection = $true; continue }
            if ($line -match '^\S.*:\s*$') { $claudeSection = $false; continue }
            if (!$claudeSection -and $line -match '(?i)^\s*[-*]\s+`?\.(?:claude|codex|agents)[/\\]') { throw 'Move restricted paths to a Claude before launch Files line.' }
        }
    }
}
function SharedLines([string]$path) {
    $stream = $null; $reader = $null; $lines = [Collections.Generic.List[string]]::new()
    try {
        $stream = [IO.File]::Open($path,[IO.FileMode]::Open,[IO.FileAccess]::Read,[IO.FileShare]::ReadWrite)
        $reader = [IO.StreamReader]::new($stream)
        while (($line = $reader.ReadLine()) -ne $null) { $lines.Add($line) }
    } catch { return @() } finally { if ($reader) { $reader.Dispose() } elseif ($stream) { $stream.Dispose() } }
    return ,$lines.ToArray()
}
function Folder([string]$path) {
    return [IO.Path]::GetFullPath($path).TrimEnd([char[]]'\/')
}
function Context {
    if ($Task -cnotmatch '^[A-Z][A-Za-z0-9]*(-[a-z0-9]+)+$') { throw 'Invalid task name.' }
    $wrapper = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'codex-run.sh') -Raw
    $tierTable = [regex]::Match($wrapper, '(?ms)^tier\(\)\s*\{\s*case "\$1" in(.*?)\s*esac;\s*\}').Groups[1].Value
    if (!$tierTable) { throw 'Cannot read the role table.' }
    $line = [regex]::Match($tierTable, '(?m)^\s*' + [regex]::Escape($Role) + '\)\s+echo "([^ ]+) \$\{(CODEX_(?:REVIEW_)?EFFORT):-([^}]+)\}";;')
    if (!$line.Success) { throw "Unknown role: $Role" }
    $effort = [Environment]::GetEnvironmentVariable($line.Groups[2].Value)
    if (!$effort) { $effort = $line.Groups[3].Value }
    $tiers = @([ordered]@{ role=$Role; model=$line.Groups[1].Value; effort=$effort })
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
    $roundItem = if ($Task -cmatch '^(.+)-r[0-9]+$') { $Matches[1] } else { '' }
    if ($Mode -ne 'check' -and $roundItem -and !$cardLine.Success) {
        throw "Round brief needs Card: .coord/tasks/$roundItem.md naming its item card."
    }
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
    if ($Mode -ne 'check' -and $roundItem -and [IO.Path]::GetFileNameWithoutExtension($cardPath) -cne $roundItem) {
        throw "Round brief needs Card: .coord/tasks/$roundItem.md naming its item card."
    }
    $card = [IO.File]::ReadAllText($cardPath)
    $files = Section $card 'Files'; $plan = Section $card 'Plan'
    $readOnlyTask = $Task -match '(?:-audit|-plan|-review)(?:-r[0-9]+|-review|-audit|-plan)*$'
    $briefFiles = Section $briefText 'Files'
    $listedPaths = @([regex]::Matches($briefFiles, '`([^`]+)`') | ForEach-Object { $_.Groups[1].Value })
    if ($listedPaths.Count -gt 0 -and @($listedPaths | Where-Object { $_ -notmatch '^\.coord/reports/[^/]+$' }).Count -eq 0) { $readOnlyTask = $true }
    if ($Mode -ne 'check') { Assert-LaunchBounds $Task $card $briefText $readOnlyTask ([IO.Path]::GetFileNameWithoutExtension($cardPath)) }
    if ($card -notmatch '(?m)^## Files\s*$' -and !$readOnlyTask) { throw 'Item card has no Files section; add a Card: line naming the item card. -audit, -plan and -review names are exempt.' }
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
function PreviewSteps([string]$text) {
    $rows = @(); $section = Section $text 'Steps'
    foreach ($line in ($section -split '\r?\n')) {
        if ($line -notmatch '^\s*\|') { continue }
        $cells = @($line.Trim().Trim('|').Split('|') | ForEach-Object { $_.Trim() })
        if ($cells.Count -lt 6 -or $cells[2] -notmatch '^\d+$') { continue }
        $rows += [pscustomobject]@{ Set=$cells[0]; Part=$cells[1]; Step=$cells[2]; Who=$cells[3]; What=$cells[4]; DoneWhen=$cells[5] }
    }
    if (!$rows.Count) {
        return @{ Rows=@([pscustomobject]@{ Set='1'; Part='A'; Step='1'; Who='main'; What='whole brief'; DoneWhen='see brief' }); Warning='No Steps table in the brief; this row treats the whole brief as one step.' }
    }
    return @{ Rows=$rows; Warning='' }
}
function MdCell([string]$value) { return ($value -replace '\|','\|').Replace("`r",' ').Replace("`n",' ') }
function TimeEstimate($ctx) {
    $ledger = Join-Path $ctx.Main '.coord/logs/usage.tsv'; $times = @(); $itemRuns = 0
    $suffix = '(?:-r[0-9]+|-audit|-plan|-review)*$'   # names stack, e.g. -r4-review
    $item = $Task -replace "(?i)$suffix",''
    if (Test-Path -LiteralPath $ledger) {
        foreach ($row in [IO.File]::ReadLines($ledger)) {
            $v = $row -split "`t"
            if ($v.Count -ge 7 -and $v[4] -match ('^' + [regex]::Escape($item) + $suffix)) { $itemRuns++ }
            if ($v.Count -ge 7 -and $v[2] -eq $Role -and $v[6] -match '^(\d+)s$') { $times += [int]$Matches[1] }
        }
    }
    $estimate = 'unknown (no usage history)'
    if ($times.Count) { $times = @($times | Sort-Object); $n=$times.Count; $estimate = '{0:N1} minutes (median of {1} {2} runs)' -f (($times[[int][math]::Floor(($n-1)/2)] + $times[[int][math]::Floor($n/2)])/120),$n,$Role }
    return @{ Estimate=$estimate; RunNumber=$itemRuns+1 }
}
function Run {
    $ctx = Context
    $ok = Join-Path $ctx.Main ".coord/logs/codex-ok/$Task.$Role.ok"
    switch ($Mode) {
        'check' {
            if (!(Test-Path -LiteralPath $ok)) { throw 'No recorded OK for this brief.' }
            $record = Get-Content -LiteralPath $ok -Raw | ConvertFrom-Json
            if ($record.fingerprint -cne $ctx.Hash) { throw 'Recorded OK does not match this brief or launch settings.' }
            Write-Output (ConvertTo-Json -Compress @{ model=$ctx.Model; effort=$ctx.Effort; sandbox=$ctx.Sandbox; network=$ctx.Network; workdir=$ctx.Work })
        }
        'ok' {
            if ([string]::IsNullOrWhiteSpace($Said)) { throw 'Supply the exact user yes with -Said.' }
            New-Item -ItemType Directory -Force -Path (Split-Path $ok) | Out-Null
            @{ fingerprint=$ctx.Hash; time=[DateTimeOffset]::Now.ToString('o'); quote=$Said } | ConvertTo-Json | Set-Content -LiteralPath $ok -Encoding utf8
            Write-Output "Recorded OK: $ok ($($ctx.Hash))"
        }
        'preview' {
            $goal = [regex]::Match($ctx.Plan, '(?im)^-\s*\*\*After:\*\*\s*(.+)$').Groups[1].Value
            $must = [regex]::Match($ctx.Plan, '(?im)^-\s*\*\*Must not change:\*\*\s*(.+)$').Groups[1].Value
            if ($ctx.ReadOnlyTask -and !$goal) { $goal = 'Read-only task; see brief' }
            if ($ctx.ReadOnlyTask -and !$must) { $must = 'See brief and parent card' }
            $reason = [regex]::Match($ctx.Brief, '(?im)^Role:\s*(.+)$').Groups[1].Value
            $reason = ($reason -split '\.\s+', 2)[0]
            $flags = @(Drift $ctx)
            $mayTouch = if ($ctx.Files) { "`n$($ctx.Files)" } else { ' none listed (read-only task)' }
            $usage = TimeEstimate $ctx; $steps = PreviewSteps $ctx.Brief
            $primaryTier = $ctx.Tiers[0]
            $fallbacks = 'none'
            $tierLine = "$($primaryTier.role): $($primaryTier.model) $($primaryTier.effort)"
            $network = if ($ctx.Network -eq '1') { 'on' } else { 'off' }
            Write-Output '## Plan for approval' '' '| Summary | Plan |' '|---|---|' `
                "| Goal | $(MdCell $(if ($goal) { $goal } else { 'Not found in Plan' })) |" `
                "| Role / model / effort | $(MdCell $tierLine); $reason |" `
                "| Fallbacks | $(MdCell $fallbacks) |" `
                "| Run number for this item | $($usage.RunNumber) |" `
                "| Sandbox / network | $($ctx.Sandbox) / $network |" `
                "| Time estimate | $($usage.Estimate) |" `
                "| Drift flags | $(if ($flags.Count) { MdCell ($flags -join ', ') } else { 'none detected' }) |" '' '## Steps'
            if ($steps.Warning) { Write-Output "> $($steps.Warning)" }
            Write-Output '| Set | Part | Step | Who | What | Done when |' '|---|---|---|---|---|---|'
            foreach ($step in $steps.Rows) { Write-Output "| $($step.Set) | $($step.Part) | $($step.Step) | $(MdCell $step.Who) | $(MdCell $step.What) | $(MdCell $step.DoneWhen) |" }
            Write-Output '' "May touch:$mayTouch" "Must not touch: $(if ($must) { $must } else { 'Not found in Plan' })" '' "Work folder: $($ctx.Work)$(if ($ctx.FolderUnverified) { ' (unverified: brief must specify Work folder before approval)' })" "Brief: $($ctx.BriefPath)" "Log: $($ctx.Main)/.coord/logs/$Task.$Role.log" "Report: $root/.coord/reports/$Task.md" "Fingerprint: $($ctx.Hash)"
        }
        default { throw 'Use preview, ok, or check.' }
    }
}
function Scout([bool]$stubWorktree = $false) {
    $item = $Role
    if ($item -cnotmatch '^[A-Z][A-Za-z0-9]*(-[a-z0-9]+)+$') { throw 'Invalid task name.' }
    $card = Join-Path $root ".coord/tasks/$item.md"
    if (!(Test-Path -LiteralPath $card -PathType Leaf)) { throw 'Item card not found.' }
    $scoutTask = "$item-audit"
    if ($Repro) {
        $scoutTask = "$item-repro-audit"; $number = 2
        while (Test-Path -LiteralPath (Join-Path $root ".coord/tasks/$scoutTask.md")) {
            $scoutTask = "$item-repro$number-audit"; $number++
        }
    }
    $briefPath = Join-Path $root ".coord/tasks/$scoutTask.md"
    if (Test-Path -LiteralPath $briefPath) { throw 'Scout brief already exists; never overwritten.' }
    $slug = $item -replace '^[^-]+-', ''
    $scanPath = Join-Path $root ".coord/research/$slug.md"
    $scanInput = ''
    if (Test-Path -LiteralPath $scanPath) {
        $delta = @(& pwsh -NoProfile -File (Join-Path $root 'tools/scan-delta.ps1') -Slug $slug 2>&1)
        if ($LASTEXITCODE -ne 0) { throw "Scan delta failed: $($delta -join ' ')" }
        $scanInput = "`n## Scan inputs`nRead the scan: $scanPath`n`nScan delta:`n``````text`n$($delta -join "`n")`n```````n"
    }
    $work = Folder $root; $createdWork = $false; $createdBrief = $false
    try {
        if ($Repro) {
            $work = Join-Path ([IO.Path]::GetTempPath()) ("$item-repro-" + [guid]::NewGuid().ToString('N'))
            if (Test-Path -LiteralPath $work) { throw "Worktree path already exists: $work" }
            if ($stubWorktree) { New-Item -ItemType Directory -Path $work | Out-Null; $createdWork = $true }
            else {
                # The unique path is ours even if Git fails after partially creating it.
                $createdWork = $true
                & git -C $root worktree add --detach $work dev
                if ($LASTEXITCODE -ne 0) { throw 'Could not create detached dev worktree.' }
            }
        }
    $roleName = if ($Unclear) { 'terra' } else { 'quick' }
    $modeName = if ($Repro) { 'workspace-write' } else { 'read-only' }
    $instructions = if ($Repro) { 'Repro mode: write only inside this throwaway worktree, including build output and your own data folder; wrapper logs are separate. Stop after two failures or a stated lower limit. A blocked sandbox build is "could not run"; if no failures occur, say "sandbox does not show it". Do not write in the main checkout.' } else { 'Read mode: do not write files or run builds; describe probes for the chat.' }
    $template = [IO.File]::ReadAllText((Join-Path $root '.coord/templates/findings.md'))
    $effortName = if ($Unclear) { 'medium' } else { 'low' }
    $body = $template.Replace('<ID-slug>', $item).Replace('<WORK-FOLDER>', $work).Replace('<CARD-PATH>', $card).Replace('<ROLE>', $roleName).Replace('<MODEL-EFFORT>', "gpt-6.1-terra $effortName").Replace('<MODE>', $modeName).Replace('<MODE-INSTRUCTIONS>', $instructions) + $scanInput
    $stream = [IO.File]::Open($briefPath, [IO.FileMode]::CreateNew, [IO.FileAccess]::Write, [IO.FileShare]::None)
    $createdBrief = $true
    try { $bytes = [Text.Encoding]::UTF8.GetBytes($body); $stream.Write($bytes, 0, $bytes.Length) } finally { $stream.Dispose() }
    $Role=$roleName; $Task=$scoutTask; $Brief=$briefPath; $Mode='preview'
    $env:CODEX_WORKDIR=$work; $env:CODEX_SANDBOX=$modeName; $env:CODEX_NETWORK='0'
    Run
    $pwWork = $work.Replace("'", "''"); $pwBrief = $briefPath.Replace("'", "''")
    $shWork = "'" + $work.Replace('\','/').Replace("'", "'`"'`"'") + "'"
    $shBrief = "'" + $briefPath.Replace('\','/').Replace("'", "'`"'`"'") + "'"
    Write-Output '' 'Record the user yes (replace the placeholder with their exact words):' "`$env:CODEX_WORKDIR='$pwWork'; `$env:CODEX_SANDBOX='$modeName'; `$env:CODEX_NETWORK='0'; pwsh -NoProfile -File .coord/tools/codex-preview.ps1 ok $roleName $Task '$pwBrief' -Said '<user yes>'" 'Run in Bash:' "CODEX_WORKDIR=$shWork CODEX_SANDBOX=$modeName CODEX_NETWORK=0 bash .coord/tools/codex-run.sh $roleName $Task $shBrief"
    if ($Repro) { Write-Output "Before launch, snapshot the main checkout files including ignored files, excluding .git, other worktrees and .coord/logs; compare after the run. Any other main checkout change means the repro failed. Record the evidence." "After the run, remove the throwaway worktree: git -C `"$root`" worktree remove --force `"$work`"" }
    } catch {
        $reason = $_.Exception.Message; $cleanup = @()
        if ($createdBrief) {
            try { Remove-Item -LiteralPath $briefPath -Force -ErrorAction Stop } catch { $cleanup += "Could not remove brief ${briefPath}: $($_.Exception.Message)" }
        }
        if ($createdWork) {
            try {
                if ($stubWorktree) { if (Test-Path -LiteralPath $work) { Remove-Item -LiteralPath $work -Recurse -Force -ErrorAction Stop } }
                else {
                    & git -C $root worktree remove --force $work 2>&1 | Out-Null
                    if ($LASTEXITCODE -ne 0) { throw "git worktree remove failed for $work; inspect the path and worktree registration" }
                }
            } catch { $cleanup += "Could not remove worktree ${work}: $($_.Exception.Message)" }
        }
        if ($cleanup.Count) { $reason += " Cleanup: $($cleanup -join '; ')" }
        throw "Scout failed: $reason"
    }
}
if ($SelfTest) {
    # S2/S4: refusal checks operate on the card and brief without altering fingerprint inputs.
    $safe = "## Files`n- ``tools/a.ps1```n"
    foreach ($name in @('Loop1-example-r1', 'Loop1-example-r2', 'Loop1-example-r3-audit')) {
        Assert-LaunchBounds $name $safe $safe ($name -like '*-audit') 'Loop1-example'
    }
    try { Assert-LaunchBounds 'Loop1-example-r3' $safe $safe $false 'Loop1-example'; throw 'expected round refusal' }
    catch { if ($_.Exception.Message -notmatch 'Rounds raised') { throw } }
    $raised = $safe + "`nRounds raised (user, 2026-12-10, up to -r3): `"yes`"`n"
    Assert-LaunchBounds 'Loop1-example-r3' $raised $safe $false 'Loop1-example'
    try { Assert-LaunchBounds 'Loop1-example-r4' $raised $safe $false 'Loop1-example'; throw 'expected bounded round refusal' }
    catch { if ($_.Exception.Message -notmatch 'Rounds raised') { throw } }
    $restricted = "## Files`n- ``.claude/skills/x/SKILL.md```n"
    try { Assert-LaunchBounds 'Loop1-example' $restricted $restricted $false 'Loop1-example'; throw 'expected sandbox refusal' }
    catch { if ($_.Exception.Message -notmatch 'Claude before launch') { throw } }
    $claude = "## Files`nClaude before launch:`n- ``.claude/skills/x/SKILL.md```n"
    Assert-LaunchBounds 'Loop1-example' $claude $claude $false 'Loop1-example'
    Assert-LaunchBounds 'Loop1-example-review' $restricted $restricted $true 'Loop1-example'
    Assert-LaunchBounds 'Loop1-example' $safe ($safe + 'Requires Git Bash') $false 'Loop1-example'
    try { Assert-LaunchBounds 'Loop1-example-r3' $safe $safe $true 'Loop1-example'; throw 'expected inferred read-only round refusal' }
    catch { if ($_.Exception.Message -notmatch 'Rounds raised') { throw } }
    $ownCardPath = Join-Path $root '.coord/tasks/Loop50-spiral-stop.md'
    if (Test-Path -LiteralPath $ownCardPath) {
        $ownCard = [IO.File]::ReadAllText($ownCardPath)
        Assert-LaunchBounds 'Loop50-spiral-stop' $ownCard $ownCard $false 'Loop50-spiral-stop'
    }
    # Exercise the real parser and approval record in an isolated temporary checkout-shaped fixture.
    $test = Join-Path $env:TEMP ('codex-preview-' + [guid]::NewGuid())
    try {
        New-Item -ItemType Directory -Force (Join-Path $test '.coord/tasks'),(Join-Path $test '.coord/tools'),(Join-Path $test '.coord/logs') | Out-Null
        Copy-Item (Join-Path $PSScriptRoot 'codex-run.sh') (Join-Path $test '.coord/tools/codex-run.sh')
        Set-Content (Join-Path $test '.coord/tasks/Loop24-loop-check-fixes.md') "## Plan`n- **After:** First sentence. Second sentence.`n## Files`n- ``tools/a.ps1```n"
        Set-Content (Join-Path $test 'brief-r2.md') "Card: .coord/tasks/Loop24-loop-check-fixes.md`n## Plan`n- **After:** First sentence. Second sentence.`n- **Must not change:** settings.`n## Files`n- ``tools/a.ps1```n## Steps`n| Set | Part | Step | Who | What | Done when |`n|---|---|---|---|---|---|`n| 1 | A | 1 | main | parse | output exists |`n"
        Set-Content (Join-Path $test '.coord/logs/usage.tsv') "2026-12-01`t2026-12-01T00:00:00`tquick`tgpt-6-luna`tLoop24-loop-check-fixes-r2`texit=0`t45s"
        $oldRoot=$root; $oldScript=$PSScriptRoot; $oldWork=$env:CODEX_WORKDIR; $oldNetwork=$env:CODEX_NETWORK; $oldEffort=$env:CODEX_EFFORT; $oldReviewEffort=$env:CODEX_REVIEW_EFFORT
        $root=$test; $PSScriptRoot=Join-Path $test '.coord/tools'; $env:CODEX_WORKDIR=$test
        $Role='quick'; $Task='Loop24-loop-check-fixes-r2'; $Brief=Join-Path $test 'brief-r2.md'; $Mode='check'
        try { Run; throw 'Expected missing folder refusal' } catch { if ($_.Exception.Message -notmatch 'Missing Work folder') { throw } }
        Add-Content $Brief "`n## Instructions`nWork folder: $test`n``tools/extra.ps1```nMust not touch:`n- ``tools/untouched.ps1```n- ``~/private/file```n## Next`n``chore/branch-name``"
        try { Run; throw 'Expected missing OK refusal' } catch { if ($_.Exception.Message -notmatch 'No recorded OK') { throw } }
        if (!(@(Drift (Context)) -contains 'tools/extra.ps1')) { throw 'Drift warning missing' }
        if (@(Drift (Context)) -contains 'tools/untouched.ps1') { throw 'Must-not-touch path flagged' }
        $Mode='preview'; $baseHash=(Context).Hash; $preview = @(Run); $previewText=$preview -join "`n"
        if ($preview[0] -cne '## Plan for approval' -or $preview[-1] -notmatch '^Fingerprint: ') { throw 'Approval heading or final fingerprint is missing.' }
        if ($previewText -notmatch '\| Fallbacks \| none \|' -or $previewText -notmatch '\| Run number for this item \| 2 \|' -or $previewText -match 'Codex usage left') { throw 'Fallback, run number, or remaining-usage summary is wrong.' }
        if ($previewText -notmatch 'First sentence\. Second sentence\.') { throw 'Goal was truncated.' }
        foreach ($name in @('Loop24-loop-check-fixes','Loop24-loop-check-fixes-r3','Loop24-loop-check-fixes-audit','Loop24-loop-check-fixes-plan','Loop24-loop-check-fixes-review','Loop24-loop-check-fixes-other')) { Add-Content (Join-Path $test '.coord/logs/usage.tsv') "d`tdate`tquick`tmodel`t$name`texit=0`t1s`tmedium" }
        if ((TimeEstimate (Context)).RunNumber -ne 7) { throw 'Item run count included another item or missed a round.' }
        $savedTask = $Task; $Task = 'Loop24-loop-check-fixes-r3-review'
        try { if ((TimeEstimate (Context)).RunNumber -ne 7) { throw 'Run count of a round review lost the item runs.' } } finally { $Task = $savedTask }
        if ($previewText -notmatch '\| 1 \| A \| 1 \| main \| parse \| output exists \|') { throw 'Steps table was not rendered.' }
        if ((Context).Hash -cne $baseHash) { throw 'Preview changed fingerprint inputs.' }
        $Mode='ok'; $Said='yes'; Run | Out-Null; $Mode='check'; Run | Out-Null
        # An unchanged previously approved round remains valid even if new launch bounds would refuse it.
        $savedTask=$Task; $Task='Loop24-loop-check-fixes-r3'; $Mode='check'
        $roundContext=Context
        $roundOk=Join-Path $roundContext.Main ".coord/logs/codex-ok/$Task.$Role.ok"
        @{ fingerprint=$roundContext.Hash; quote='yes' } | ConvertTo-Json | Set-Content -LiteralPath $roundOk -Encoding utf8
        Run | Out-Null
        $Task=$savedTask
        $env:CODEX_EFFORT=if ((Context).Effort -eq 'high') { 'low' } else { 'high' }; try { Run; throw 'Expected changed effort approval refusal' } catch { if ($_.Exception.Message -notmatch 'does not match') { throw } }; $Mode='ok'; $Said='standing Approve'; Run | Out-Null; $Mode='check'; Run | Out-Null; $env:CODEX_EFFORT=$oldEffort; $Mode='ok'; Run | Out-Null; $Mode='check'
        $env:CODEX_NETWORK='0'; $baseHash=(Context).Hash; $env:CODEX_NETWORK='1'; if ((Context).Hash -ceq $baseHash) { throw 'Network change did not change fingerprint' }; $env:CODEX_NETWORK='0'
        $Role='reviewer'; $env:CODEX_REVIEW_EFFORT='low'; $baseHash=(Context).Hash; $env:CODEX_REVIEW_EFFORT='xhigh'; if ((Context).Hash -ceq $baseHash) { throw 'Role effort change did not change fingerprint' }; $Role='quick'; $env:CODEX_EFFORT=$oldEffort; $env:CODEX_REVIEW_EFFORT=$oldReviewEffort; $env:CODEX_NETWORK=$oldNetwork
        # A brief without Card is its own card, including real names ending in -audit.
        $Mode='preview'; $output=@(Run)
        if (($output -join "`n") -notmatch 'tools/a.ps1') { throw 'Brief as card failed' }
        $audit = Join-Path $test '.coord/tasks/Loop24-loop-check-fixes-audit.md'
        Set-Content $audit "## Plan`n- **After:** Audit card.`n## Files`n- ``tools/audit.ps1```nWork folder: $test"
        $Brief=$audit; $Task='Loop24-loop-check-fixes-audit'; $output=@(Run); $outputText=$output -join "`n"
        if ($outputText -notmatch 'tools/audit.ps1') { throw 'Audit card did not resolve as itself' }
        if ($outputText -notmatch 'whole brief' -or $outputText -notmatch 'No Steps table in the brief') { throw 'Missing Steps table fallback warning was not rendered.' }
        $suffixCard = Join-Path $test '.coord/tasks/Loop1-example.md'
        Set-Content $suffixCard "## Request`nItem.`n## Files`n- ``tools/a.ps1```nWork folder: $test"
        $Brief=$suffixCard; $Task='Loop1-example'; Run | Out-Null
        $suffixBrief = Join-Path $test 'suffix-brief.md'
        Set-Content $suffixBrief "Card: .coord/tasks/Loop1-example.md`nWork folder: $test"
        $Brief=$suffixBrief; $Task='Loop1-example-r3'
        try { Run; throw 'Expected round refusal' } catch { if ($_.Exception.Message -notmatch 'Rounds raised') { throw } }
        Set-Content $suffixBrief "Card: .coord/tasks/Loop24-loop-check-fixes.md`nWork folder: $test"
        try { Run; throw 'Expected wrong card refusal' } catch { if ($_.Exception.Message -notmatch 'Loop1-example\.md') { throw } }
        Set-Content $suffixBrief "Card: .coord/tasks/Loop1-example.md`nWork folder: $test"
        Add-Content $suffixCard 'Rounds raised (user, 2026-12-10, up to -r3): "yes"'
        Run | Out-Null
        Set-Content $suffixBrief "## Files`n- ``tools/a.ps1```nWork folder: $test"
        $Task='Loop1-example-r1'
        try { Run; throw 'Expected missing round Card refusal' } catch { if ($_.Exception.Message -notmatch 'Loop1-example\.md') { throw } }
        $Task='Loop1-example-r3-review'; Run | Out-Null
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
        $Task='Loop24-loop-check-fixes'
        try { Run; throw 'Expected missing Files refusal' } catch { if ($_.Exception.Message -notmatch 'add a Card: line naming the item card') { throw } }
        Set-Content (Join-Path $test '.coord/tasks/Loop24-loop-check-fixes.md') "## Plan`n- **After:** First sentence. Second sentence.`n## Files`n- ``tools/a.ps1```n"
        $Brief=Join-Path $test 'brief-r2.md'
        $Task='Loop24-loop-check-fixes-r2'; $Mode='check'
        $ExtraArgs=@('--example', 'changed'); try { Run; throw 'Expected changed arguments refusal' } catch { if ($_.Exception.Message -notmatch 'does not match') { throw } }; $ExtraArgs=@()
        $copy = Join-Path $test 'brief-copy.md'; Copy-Item $Brief $copy; $Brief=$copy; Run | Out-Null
        Add-Content $Brief 'edit'
        try { Run; throw 'Expected stale OK refusal' } catch { if ($_.Exception.Message -notmatch 'does not match') { throw } }
        New-Item -ItemType Directory -Force (Join-Path $test '.coord/templates') | Out-Null
        Copy-Item (Join-Path $oldRoot '.coord/templates/findings.md') (Join-Path $test '.coord/templates/findings.md')
        Copy-Item (Join-Path $oldScript 'codex-preview.ps1') (Join-Path $test '.coord/tools/codex-preview.ps1')
        $savedSandbox=$env:CODEX_SANDBOX
        try {
            foreach ($variant in @('read','repro','unclear')) {
                $item="Loop2-$variant"; $Role=$item; $Task=''; $Mode='scout'; $Repro=($variant -eq 'repro'); $Unclear=($variant -eq 'unclear')
                Set-Content (Join-Path $test ".coord/tasks/$item.md") '## Request`nTest'
                $output=@(Scout $true); $scoutName=if ($Repro) { "$item-repro-audit" } else { "$item-audit" }; $briefPath=Join-Path $test ".coord/tasks/$scoutName.md"
                if (($output -join "`n") -notmatch '## Plan for approval' -or !(Test-Path $briefPath)) { throw 'Scout did not generate preview and brief.' }
                $roleName=if ($Unclear) { 'terra' } else { 'quick' }; $Task=$scoutName; $Role=$roleName; $Brief=$briefPath
                if (!([IO.File]::ReadAllText($Brief).Contains((Join-Path $test ".coord/tasks/$item.md")))) { throw 'Scout card path is not explicit.' }
                $workLine=[regex]::Match([IO.File]::ReadAllText($Brief), '(?m)^Work folder: (.+)$').Groups[1].Value.Trim()
                $env:CODEX_WORKDIR=$workLine; $env:CODEX_SANDBOX=if ($Repro) { 'workspace-write' } else { 'read-only' }; $env:CODEX_NETWORK='0'
                $okPath=Join-Path $test ".coord/logs/codex-ok/$Task.$Role.ok"
                if (Test-Path $okPath) { throw 'Scout recorded an OK.' }
                 $command = @($output | Where-Object { $_ -like '*pwsh -NoProfile -File* -Said*' })[0].Replace('<user yes>', 'yes')
                if (!$command) { throw 'Printed OK command missing.' }
                $previousLocation = Get-Location
                try { Set-Location $test; Invoke-Expression $command | Out-Null; if ($LASTEXITCODE -ne 0) { throw 'Printed OK command failed.' } } finally { Set-Location $previousLocation }
                $Mode='check'; Run | Out-Null
                $env:CODEX_SANDBOX=if ($Repro) { 'read-only' } else { 'workspace-write' }
                try { Run; throw 'Expected changed sandbox refusal' } catch { if ($_.Exception.Message -notmatch 'does not match') { throw } }
                if (!$Repro) { $Role=$item; try { Scout $true; throw 'Expected overwrite refusal' } catch { if ($_.Exception.Message -notmatch 'already exists') { throw } } }
                if ($Repro) { Remove-Item -LiteralPath $workLine -Recurse -Force }
            }
            # Repro can follow read and chooses successive free names without changing existing briefs.
            $item='Loop2-read'; $readPath=Join-Path $test ".coord/tasks/$item-audit.md"; $readBefore=[IO.File]::ReadAllText($readPath)
            $Repro=$true; $Unclear=$false; $Role=$item; $first=@(Scout $true)
            $firstPath=Join-Path $test ".coord/tasks/$item-repro-audit.md"
            if (!(Test-Path $firstPath) -or [IO.File]::ReadAllText($readPath) -cne $readBefore) { throw 'Repro did not preserve the read brief.' }
            $firstBefore=[IO.File]::ReadAllText($firstPath); $Role=$item; $second=@(Scout $true)
            if (!(Test-Path (Join-Path $test ".coord/tasks/$item-repro2-audit.md")) -or [IO.File]::ReadAllText($firstPath) -cne $firstBefore) { throw 'Repro did not choose the next free name.' }
            foreach ($path in @($firstPath, (Join-Path $test ".coord/tasks/$item-repro2-audit.md"))) {
                $folder=[regex]::Match([IO.File]::ReadAllText($path), '(?m)^Work folder: (.+)$').Groups[1].Value.Trim()
                Remove-Item -LiteralPath $folder -Recurse -Force
            }
            # Break preview after creating both resources, and verify cleanup and the reason.
            $item='Loop2-cleanup'; Set-Content (Join-Path $test ".coord/tasks/$item.md") '## Request'
            $templatePath=Join-Path $test '.coord/templates/findings.md'; $templateText=[IO.File]::ReadAllText($templatePath)
            $before=@(Get-ChildItem ([IO.Path]::GetTempPath()) -Filter "$item-repro-*" | ForEach-Object FullName)
            try {
                [IO.File]::WriteAllText($templatePath, $templateText.Replace('<WORK-FOLDER>', $test)); $Role=$item
                try { Scout $true; throw 'Expected preview failure' } catch { if ($_.Exception.Message -notmatch 'Wrong Work folder') { throw } }
                $after=@(Get-ChildItem ([IO.Path]::GetTempPath()) -Filter "$item-repro-*" | ForEach-Object FullName)
                if (Test-Path (Join-Path $test ".coord/tasks/$item-repro-audit.md")) { throw 'Failed scout left its brief.' }
                if (@(Compare-Object $before $after).Count) { throw 'Failed scout left its worktree.' }
            } finally { [IO.File]::WriteAllText($templatePath, $templateText) }
            # A scan delta failure precedes writes; successful output is included in the fingerprinted brief.
            New-Item -ItemType Directory -Force (Join-Path $test '.coord/research'),(Join-Path $test 'tools') | Out-Null
            $item='Loop2-scan'; Set-Content (Join-Path $test ".coord/tasks/$item.md") '## Request'
            Set-Content (Join-Path $test '.coord/research/scan.md') 'scan'
            $deltaScript=Join-Path $test 'tools/scan-delta.ps1'
            Set-Content $deltaScript 'param($Slug) Write-Host "delta failure"; exit 1'
            $Repro=$false; $Role=$item
            try { Scout $true; throw 'Expected scan failure' } catch { if ($_.Exception.Message -notmatch 'Scan delta failed:.*delta failure') { throw } }
            if (Test-Path (Join-Path $test ".coord/tasks/$item-audit.md")) { throw 'Scan failure wrote a brief.' }
            Set-Content $deltaScript 'param($Slug) Write-Host "DELTA: $Slug"; exit 0'
            $Role=$item; $null=@(Scout $true); $scanBrief=[IO.File]::ReadAllText((Join-Path $test ".coord/tasks/$item-audit.md"))
            if (!$scanBrief.Contains((Join-Path $test '.coord/research/scan.md')) -or !$scanBrief.Contains('DELTA: scan')) { throw 'Scan inputs missing from brief.' }
            $Repro=$true; $Role=$item; $null=@(Scout $true)
            $reproScan=[IO.File]::ReadAllText((Join-Path $test ".coord/tasks/$item-repro-audit.md"))
            if (!$reproScan.Contains((Join-Path $test '.coord/research/scan.md')) -or !$reproScan.Contains('DELTA: scan')) { throw 'Repro scan inputs missing.' }
            $scanWork=[regex]::Match($reproScan, '(?m)^Work folder: (.+)$').Groups[1].Value.Trim()
            Remove-Item -LiteralPath $scanWork -Recurse -Force
        } finally { $env:CODEX_SANDBOX=$savedSandbox; $Repro=$false; $Unclear=$false }
        Write-Output 'PASS: scout read, repro, unclear, approval and no overwrite'
        Write-Output 'PASS: folder and approval checks, drift, explicit cards, network and role fingerprints'
    } finally {
        $root=$oldRoot; $PSScriptRoot=$oldScript; $env:CODEX_WORKDIR=$oldWork; $env:CODEX_NETWORK=$oldNetwork; $env:CODEX_EFFORT=$oldEffort; $env:CODEX_REVIEW_EFFORT=$oldReviewEffort
        if (Test-Path $test) { Remove-Item -LiteralPath $test -Recurse -Force }
    }
    exit 0
}
try { if ($Mode -eq 'scout') { Scout } else { Run } } catch { [Console]::Error.WriteLine($_.Exception.Message); exit 3 }
