[CmdletBinding()]
param([ValidateSet('Tool','Prompt')][string]$Mode, [switch]$SelfTest, [string]$ListRoot, [string]$CommittedListPath)
if ($env:ANTINOTEPAD_LOOP -cne '1' -and -not $SelfTest) { exit 0 }
$ErrorActionPreference = 'Stop'
try {
    . (Join-Path $PSScriptRoot 'loop-common.ps1')
    # Reuse the checkout classifier without running the other hook.
    $ast = [Management.Automation.Language.Parser]::ParseFile((Join-Path $PSScriptRoot 'guard-bash.ps1'), [ref]$null, [ref]$null)
    foreach ($name in @('Get-GitContext')) {
        $node = $ast.Find({ param($n) $n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -ceq $name }, $true)
        if (-not $node) { throw "Missing parser function: $name" }
        . ([scriptblock]::Create($node.Extent.Text))
    }
} catch {
    if ($SelfTest) { [Console]::Error.WriteLine($_.Exception.Message); exit 1 }
    try { $folder = Join-Path (Split-Path -Parent $PSScriptRoot) 'build'; [void](New-Item -ItemType Directory $folder -Force); [IO.File]::AppendAllText((Join-Path $folder 'merge-guard.log'), "$($_.Exception.Message)`n") } catch { }
    exit 0
}

$script:DirectorListWarning = 'WARNING: directors list missing or invalid; using committed role names with any number. Fix .coord/directors.json.'
$script:UsedDegradedDirectorsList = $false
$script:AdditionalSystemMessage = $null

function Get-GuardDirectors([string]$ListRoot, [string]$CommittedListPath) {
    $list = Get-Directors -ListRoot $ListRoot -CommittedListPath $CommittedListPath
    if ($list.Degraded) { $script:UsedDegradedDirectorsList = $true }
    return $list
}

function Get-RequestItem($Transcript, [string]$PromptItem) {
    if ($PromptItem) { return $PromptItem }
    if ($Transcript.Item) { return $Transcript.Item }
    if ($Transcript.Title -match '((?:Loop|A|D|T|L)\d+[A-Za-z0-9]*(?:-[a-z0-9]+)+)') { return $Matches[1] }
    '<ID-slug>'
}

function Get-CommandParts([string]$Text) {
    $parts = New-Object System.Collections.ArrayList
    $words = New-Object System.Collections.ArrayList
    $word = New-Object System.Text.StringBuilder
    $quote = [char]0
    $started = $false
    $heredocs = New-Object System.Collections.ArrayList
    $lines = $Text -split "`n", 0, 'SimpleMatch'
    $bodyEnd = $null
    foreach ($line in $lines) {
        $line = $line.TrimEnd("`r")
        if ($null -ne $bodyEnd) {
            if ($line -ceq $bodyEnd) { $bodyEnd = $null }
            continue
        }
        for ($i = 0; $i -lt $line.Length; $i++) {
            $c = $line[$i]
            if ($quote -ne [char]0) {
                if ($c -eq $quote) { $quote = [char]0 }
                elseif ($c -eq '\' -and $quote -eq '"' -and $i + 1 -lt $line.Length -and $line[$i + 1] -in @('"', '\', '$', '`')) { $i++; [void]$word.Append($line[$i]) }
                else { [void]$word.Append($c) }
                continue
            }
            if ($c -eq '#' -and -not $started) { break }
            if ($c -eq "'" -or $c -eq '"') { $quote = $c; $started = $true; continue }
            if ($c -eq '\' -and $i + 1 -lt $line.Length) { $i++; [void]$word.Append($line[$i]); $started = $true; continue }
            if ($c -eq '<' -and $i + 1 -lt $line.Length -and $line[$i + 1] -eq '<') {
                $tail = $line.Substring($i)
                if ($tail -notmatch '^<<-?\s*[''""]?([A-Za-z_][A-Za-z0-9_]*)[''""]?') { throw 'Unparseable heredoc' }
                [void]$heredocs.Add($Matches[1]); $i += $Matches[0].Length - 1; continue
            }
            if ([char]::IsWhiteSpace($c) -or $c -eq ';' -or $c -eq '|' -or $c -eq '&') {
                if ($started) { [void]$words.Add($word.ToString()); [void]$word.Clear(); $started = $false }
                if (-not [char]::IsWhiteSpace($c)) {
                    if ($words.Count) { [void]$parts.Add(@($words.ToArray())); $words.Clear() }
                    if ($i + 1 -lt $line.Length -and $line[$i + 1] -eq $c -and ($c -eq '|' -or $c -eq '&')) { $i++ }
                }
                continue
            }
            [void]$word.Append($c); $started = $true
        }
        if ($quote -ne [char]0) { [void]$word.Append("`n"); continue }
        if ($started) { [void]$words.Add($word.ToString()); [void]$word.Clear(); $started = $false }
        if ($words.Count) { [void]$parts.Add(@($words.ToArray())); $words.Clear() }
        if ($heredocs.Count -gt 1) { throw 'Multiple heredocs are not supported' }
        if ($heredocs.Count) { $bodyEnd = $heredocs[0]; $heredocs.Clear() }
    }
    if ($quote -ne [char]0) { throw 'Unterminated quote' }
    if ($null -ne $bodyEnd) { throw 'Unterminated heredoc' }
    return ,$parts.ToArray()
}

function Get-Transcript([string]$Path) {
    $title = ''; $command = $null; $item = $null
    $stream = [IO.File]::Open($Path, 'Open', 'Read', 'ReadWrite')
    try {
        $reader = [IO.StreamReader]::new($stream, [Text.Encoding]::UTF8)
        while ($null -ne ($line = $reader.ReadLine())) {
            if ([string]::IsNullOrWhiteSpace($line)) { continue }
            $e = $line | ConvertFrom-Json
            if ($e.type -ceq 'custom-title') { $title = [string]$e.customTitle }
            if ($e.type -ceq 'user' -and $e.origin.kind -ceq 'human') {
                $content = if ($e.message.content -is [string]) { $e.message.content } else { (@($e.message.content | Where-Object { $_.type -ceq 'text' } | ForEach-Object { $_.text }) -join "`n") }
                if ($content -match '<command-name>([^<]+)</command-name>') {
                    $command = $Matches[1]
                    $item = if ($content -match '<command-args>\s*([^\s<]+)') { $Matches[1] } else { $null }
                }
            }
        }
    } finally { if ($reader) { $reader.Dispose() } else { $stream.Dispose() } }
    return @{ Title = $title; Command = $command; Item = $item }
}

function Get-MergeStep([string]$Command, [string]$Cwd) {
    try { $parts = Get-CommandParts $Command } catch { throw [System.FormatException]::new('Command tokenizer failed', $_.Exception) }
    foreach ($part in $parts) {
        $tokens = @($part); $i = 0; $dir = $Cwd
        while ($i -lt $tokens.Count -and $tokens[$i] -match '^[A-Za-z_][A-Za-z0-9_]*=') { $i++ }
        if ($i -lt $tokens.Count -and $tokens[$i] -eq '&') { $i++ }
        if ($i -ge $tokens.Count -or $tokens[$i] -notmatch '(?i)^(git|git\.exe)$') { continue }
        $i++
        while ($i -lt $tokens.Count) {
            $option = $tokens[$i]; $value = $null
            if ($option -cin @('--no-optional-locks','--no-pager','--paginate','-p','--bare','--no-replace-objects','--literal-pathspecs','--glob-pathspecs','--noglob-pathspecs','--icase-pathspecs')) { $i++; continue }
            if ($option -cin @('-C','-c','--git-dir','--work-tree','--namespace','--exec-path','--super-prefix','--config-env')) {
                $i++; if ($i -ge $tokens.Count) { throw 'Missing git option value' }; $value = $tokens[$i]; $i++
            } elseif ($option -cmatch '^(-C|-c)(.+)$') { $option = $Matches[1]; $value = $Matches[2]; $i++ }
            elseif ($option -cmatch '^(--git-dir|--work-tree|--namespace|--exec-path|--super-prefix|--config-env)=(.*)$') { $option = $Matches[1]; $value = $Matches[2]; $i++ }
            else { break }
            if ($option -ceq '-C') { $dir = if ([IO.Path]::IsPathRooted($value)) { $value } else { Join-Path $dir $value } }
        }
        if ($i -ge $tokens.Count) { continue }
        $sub = $tokens[$i]; $argsLeft = @($tokens | Select-Object -Skip ($i + 1))
        if ($sub -eq 'merge' -and $argsLeft -notcontains '--abort' -and (Get-GitContext $dir) -eq 'main-dev') { @{ Action = 'git merge'; Refs = @($argsLeft | ForEach-Object { $_ -creplace '^refs/heads/', '' } | Where-Object { $_ -cmatch $loopBranchPattern }) } }
        if ($sub -eq 'push') {
            foreach ($arg in $argsLeft) {
                if ($arg -in @('--delete','-d') -or $arg -match '^--delete=' -or $arg -match '^:.+' -or $arg -match '^(\+?[^:]+:)?(refs/heads/)?dev$') {
                    $refs = @($argsLeft | ForEach-Object { ($_ -creplace '^:', '' -creplace '^--delete=', '') -csplit ':' } | ForEach-Object { $_ -creplace '^\+', '' -creplace '^refs/heads/', '' } | Where-Object { $_ -cmatch $loopBranchPattern })
                    @{ Action = 'git push'; Refs = $refs }; break
                }
            }
        }
        if ($sub -eq 'branch' -and @($argsLeft | Where-Object { $_ -cmatch '^-[a-zA-Z]*[dD]' -or $_ -eq '--delete' }).Count) {
            $refs = @($argsLeft | ForEach-Object { $_ -creplace '^refs/heads/', '' } | Where-Object { $_ -cmatch $loopBranchPattern })
            if ($refs.Count) { @{ Action = 'git branch delete'; Refs = $refs } }
        }
    }
}

function Get-Reason($Hook, [string]$HookMode, [string]$ListRoot, [string]$CommittedListPath) {
    $script:UsedDegradedDirectorsList = $false
    $script:AdditionalSystemMessage = $null
    if (-not $Hook.transcript_path) { throw 'Missing transcript path' }
    $promptItem = $null
    if ($HookMode -eq 'Prompt') {
        $prompt = [string]$Hook.prompt
        if ($prompt -notmatch '^\s*/merge-task(?:\s|$)') {
            if ($prompt -match '/merge-task(?:\s|$)') {
                try {
                    $transcript = Get-Transcript ([string]$Hook.transcript_path)
                    $list = Get-GuardDirectors -ListRoot $ListRoot -CommittedListPath $CommittedListPath
                    if ((Get-DirectorTitleMatch $transcript.Title $list).Matched) {
                        if ($list.Degraded) { $script:AdditionalSystemMessage = 'Send /merge-task <ID-slug> alone as a command.' }
                        else { Write-Host 'Send /merge-task <ID-slug> alone as a command.' }
                    } elseif ($list.Degraded) { $script:UsedDegradedDirectorsList = $false }
                } catch { }
            }
            return
        }
        $action = '/merge-task'
        if ($prompt -match '^\s*/merge-task\s+(\S+)') { $promptItem = $Matches[1] }
    } else {
        if ($Hook.tool_name -notin @('Bash','PowerShell')) { return }
        if (-not $Hook.cwd -or $null -eq $Hook.tool_input.command) { throw 'Missing tool command or cwd' }
        try { $steps = @(Get-MergeStep ([string]$Hook.tool_input.command) ([string]$Hook.cwd)) }
        catch [System.FormatException] {
            if ([string]$Hook.tool_input.command -notmatch '(?is)\bgit\b.*\b(merge|push|branch)\b') { throw }
            $transcript = Get-Transcript ([string]$Hook.transcript_path)
            try { $list = Get-GuardDirectors -ListRoot $ListRoot -CommittedListPath $CommittedListPath }
            catch { return 'Command could not be parsed; cannot read .coord/directors.json or its committed copy.' }
            $match = Get-DirectorTitleMatch $transcript.Title $list
            if ($match.Matched -and -not $match.Allowed) {
                try {
                    $item = Get-RequestItem $transcript $promptItem
                    $title = Get-DirectorTitle $match.Row
                    return "Command could not be parsed: retired director. Go to $title and send /merge-task $item alone."
                } catch {
                    return 'Command could not be parsed: retired director. Find the current director in .coord/directors.json and send /merge-task <ID-slug> alone.'
                }
            }
            if ($match.Matched) { return }
            return 'Command could not be parsed. Run it from the current director chat.'
        }
        if (-not $steps.Count) { return }
        $action = $steps[0].Action
    }
    $transcript = Get-Transcript ([string]$Hook.transcript_path)
    try { $list = Get-GuardDirectors -ListRoot $ListRoot -CommittedListPath $CommittedListPath } catch { return "$action blocked: cannot read directors list or its committed copy; fix .coord/directors.json." }
    $match = Get-DirectorTitleMatch $transcript.Title $list
    if ($match.Matched -and -not $match.Allowed) {
        try {
            $item = Get-RequestItem $transcript $promptItem
            $title = Get-DirectorTitle $match.Row
            return "$action blocked: retired director. Go to $title and send /merge-task $item alone."
        } catch {
            return "$action blocked. Find the current director in .coord/directors.json and send /merge-task <ID-slug> alone."
        }
    }
    if ($match.Matched) {
        if ($HookMode -eq 'Tool' -and $transcript.Command -cne '/merge-task') { return "$action blocked. Send /merge-task <ID-slug> alone in this chat." }
        if ($HookMode -eq 'Tool' -and $transcript.Item) {
            foreach ($step in $steps) { foreach ($ref in $step.Refs) {
                if (($ref -split '/')[-1] -cne $transcript.Item) { return "$($step.Action) blocked: $ref does not match the typed /merge-task $($transcript.Item)." }
            } }
        }
        return
    }
    $item = '<ID-slug>'
    try {
        $item = Get-RequestItem $transcript $promptItem
        $target = $null
        $card = Join-Path $list.Root ".coord/tasks/$item.md"
        if (Test-Path -LiteralPath $card) {
            $text = [IO.File]::ReadAllText($card)
            if ($text -match '(?im)^Director:\s*(.+)$') {
                $named = $Matches[1]
                $cardDirector = Get-DirectorTitleMatch $named $list
                if ($cardDirector.Matched) { $target = $cardDirector.Row }
            }
        }
        if (-not $target -and $item -match '^(Loop|A|D|T|L)\d') { $prefix = $Matches[1]; $target = @($list.Directors | Where-Object { $_.items -ccontains $prefix } | Select-Object -First 1) }
        if ($target -is [array]) { $target = $target | Select-Object -First 1 }
        if ($target) {
            $title = Get-DirectorTitle $target
            return "$action blocked. Go to $title and send /merge-task $item alone."
        }
    } catch {
        return "$action blocked. Find the item's director in .coord/directors.json and send /merge-task $item alone."
    }
    return "$action blocked. Find the item's director in .coord/directors.json and send /merge-task $item alone."
}

function Invoke-SelfTest {
    function Get-GitContext([string]$Directory) { return 'main-dev' }
    $root = Join-Path ([IO.Path]::GetTempPath()) ('merge-guard-' + [guid]::NewGuid().ToString('N'))
    try {
        [void](New-Item -ItemType Directory -Path (Join-Path $root '.coord/tasks') -Force)
        $fixture = @{ directors = @(
            @{ role = 'Master'; number = 88; items = @('A', 'D') },
            @{ role = 'Loop Hub'; number = 77; items = @('Loop', 'T', 'L') },
            @{ role = 'Roadmap Hub'; number = 22; items = @() },
            @{ role = 'PStack Manager'; number = $null; items = @() }
        ) }
        $listPath = Join-Path $root '.coord/directors.json'
        $committedPath = Join-Path $root 'committed-directors.json'
        $fixture | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $listPath -Encoding utf8
        $fixture | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $committedPath -Encoding utf8
        $path = Join-Path $root 'transcript.jsonl'
        $human = @{type='user';origin=@{kind='human'};message=@{content='<command-name>/merge-task</command-name><command-args>Loop30-merge-chat-guard</command-args>'}}
        $peer = @{type='user';origin=@{kind='peer'};message=@{content=$human.message.content}}
        $plain = @{type='user';origin=@{kind='human'};message=@{content='hello'}}
        $hook = @{transcript_path=$path;cwd=$root;tool_name='Bash';tool_input=@{command='git push origin dev'};prompt='/merge-task Loop30-merge-chat-guard'}
        function Reason([string]$Mode) { Get-Reason $hook $Mode $root $committedPath }
        function Run-GuardChild([string]$Mode, [string]$Label) {
            $stdoutPath = Join-Path $root "$Label.stdout"
            $stderrPath = Join-Path $root "$Label.stderr"
            $oldLoop = $env:ANTINOTEPAD_LOOP
            try {
                $env:ANTINOTEPAD_LOOP = '1'
                $json = $hook | ConvertTo-Json -Depth 10 -Compress
                $json | & (Get-Process -Id $PID).Path -NoProfile -File $PSCommandPath -Mode $Mode -ListRoot $root -CommittedListPath $committedPath 1> $stdoutPath 2> $stderrPath
                $code = $LASTEXITCODE
            } finally { $env:ANTINOTEPAD_LOOP = $oldLoop }
            [pscustomobject]@{ Code = $code; Stdout = [IO.File]::ReadAllText($stdoutPath).Trim(); Stderr = [IO.File]::ReadAllText($stderrPath).Trim() }
        }
        foreach ($case in @(
            @('item human','Loop30-merge-chat-guard',$human,'Tool',$true), @('director human','Loop Hub 77',$human,'Tool',$false),
            @('director peer','Loop Hub 77',$peer,'Tool',$true), @('director plain','Loop Hub 77',$plain,'Tool',$true),
            @('prompt item','Loop30-merge-chat-guard',$human,'Prompt',$true), @('prompt director','Loop Hub 77',$human,'Prompt',$false)
        )) {
            @(@{type='custom-title';customTitle=$case[1]},$case[2]) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
            $actual = [bool](Reason $case[3]); if ($actual -ne $case[4]) { throw "Selftest failed: $($case[0])" }
        }
        foreach ($title in @('Loop Hub 76', 'Loop Hub 78')) {
            @(@{type='custom-title';customTitle=$title},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
            if ((Reason 'Tool') -notmatch 'retired director.*Loop Hub 77') { throw "Selftest failed: retired or higher director $title" }
        }
        @(@{type='custom-title';customTitle='PStack Manager'},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        if (Reason 'Tool') { throw 'Selftest failed: unnumbered director title' }
        foreach ($title in @('Master list review', 'Loop Hub notes')) {
            @(@{type='custom-title';customTitle=$title},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
            $reason = Reason 'Tool'
            if (-not $reason -or $reason -match 'retired director' -or $reason -notmatch 'Go to Loop Hub 77') { throw "Selftest failed: bare role title was treated as a director: $title" }
        }
        $healthyReview = Run-GuardChild 'Tool' 'healthy-title'
        if ($healthyReview.Code -ne 2 -or $healthyReview.Stdout -or $healthyReview.Stderr -notmatch 'Go to Loop Hub 77' -or $healthyReview.Stderr -match 'retired director') { throw 'Selftest failed: healthy-list bare role title must get ordinary refusal' }
        $hook.prompt = '/merge-task A2-test'
        $itemHuman = @{type='user';origin=@{kind='human'};message=@{content='<command-name>/merge-task</command-name><command-args>A2-test</command-args>'}}
        @(@{type='custom-title';customTitle='item chat'},$itemHuman) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        $cardPath = Join-Path $root '.coord/tasks/A2-test.md'
        [void](New-Item -ItemType Directory -Path $cardPath)
        $directoryCardReview = Run-GuardChild 'Tool' 'directory-card'
        if ($directoryCardReview.Code -ne 2 -or $directoryCardReview.Stdout -or $directoryCardReview.Stderr -notmatch 'Find the item''s director in \.coord/directors\.json') { throw 'Selftest failed: directory card must keep the item chat blocked' }
        Remove-Item -LiteralPath $cardPath -Force
        [IO.File]::WriteAllText($cardPath, "Director: Master 88`n")
        $lockedCard = [IO.File]::Open($cardPath, [IO.FileMode]::Open, [IO.FileAccess]::ReadWrite, [IO.FileShare]::None)
        try {
            $lockedCardReview = Run-GuardChild 'Tool' 'locked-card'
            if ($lockedCardReview.Code -ne 2 -or $lockedCardReview.Stdout -or $lockedCardReview.Stderr -notmatch 'Find the item''s director in \.coord/directors\.json') { throw 'Selftest failed: locked card must keep the item chat blocked' }
        } finally { $lockedCard.Dispose() }
        Remove-Item -LiteralPath $cardPath -Force
        $hook.prompt = '/merge-task Loop30-merge-chat-guard'
        $human | ConvertTo-Json -Depth 10 -Compress | Set-Content -LiteralPath $path -Encoding utf8
        foreach ($mode in @('Prompt','Tool')) {
            $reason = Reason $mode
            if ($reason -notmatch 'Go to Loop Hub 77 and send /merge-task Loop30-merge-chat-guard alone') { throw "Selftest failed: untitled $mode reason" }
            $oldLoop = $env:ANTINOTEPAD_LOOP
            try {
                $env:ANTINOTEPAD_LOOP = '1'
                $output = $hook | ConvertTo-Json -Depth 10 -Compress | & (Get-Process -Id $PID).Path -NoProfile -File $PSCommandPath -Mode $mode -ListRoot $root -CommittedListPath $committedPath 2>&1
                if ($LASTEXITCODE -ne 2 -or "$output" -notmatch 'Go to Loop Hub 77 and send /merge-task Loop30-merge-chat-guard alone') { throw "Selftest failed: untitled $mode exit or message" }
            } finally { $env:ANTINOTEPAD_LOOP = $oldLoop }
        }
        foreach ($case in @(@('T1-test','Loop Hub 77'),@('L1-test','Loop Hub 77'),@('A1-test','Master 88'),@('D1-test','Master 88'))) {
            $hook.prompt = "/merge-task $($case[0])"
            $reason = Reason 'Prompt'
            if (-not $reason.Contains("Go to $($case[1]) and send /merge-task $($case[0]) alone.")) { throw "Selftest failed: role for $($case[0])" }
        }
        $hook.prompt = '/merge-task T1-owner-test'
        [IO.File]::WriteAllText((Join-Path $root '.coord/tasks/T1-owner-test.md'), "Director: Master 88 local_aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa`n")
        $reason = Reason 'Prompt'
        if ($reason -notmatch 'Go to Master 88') { throw 'Selftest failed: card director beats prefix owner' }
        [IO.File]::WriteAllText((Join-Path $root '.coord/tasks/T1-owner-test.md'), "Director: Loop Hub 76 local_aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa`n")
        $reason = Reason 'Prompt'
        if ($reason -notmatch 'Go to Loop Hub 77') { throw 'Selftest failed: stale card director uses current role title' }
        $hook.prompt = '/merge-task Other1-test'
        if ((Reason 'Prompt') -notmatch 'Find the item''s director in .coord/directors.json') { throw 'Selftest failed: ownerless prefix does not route to Roadmap' }
        $hook.prompt = '/merge-task Loop30-merge-chat-guard'
        @(@{type='custom-title';customTitle='Loop30-merge-chat-guard'},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        $hook.tool_name='PowerShell'; if (-not (Reason 'Tool')) { throw 'Selftest failed: PowerShell' }
        foreach ($command in @('echo ok & git push origin HEAD:dev', "git push origin HEAD:dev # user's merge", "git push origin HEAD:dev; Write-Output `"line one`nline two`"", 'git --no-optional-locks push origin HEAD:dev', 'git -C"some path" merge --no-ff chore/Loop30-merge-chat-guard', 'git push origin HEAD:dev "unterminated')) {
            $hook.tool_input.command = $command
            if (-not (Reason 'Tool')) { throw "Selftest failed: item parser: $command" }
        }
        foreach ($option in @('--no-optional-locks','--no-pager','--paginate','-p','--bare','--no-replace-objects','--literal-pathspecs','--glob-pathspecs','--noglob-pathspecs','--icase-pathspecs','-C path','-Cpath','-c key=value','-ckey=value','--git-dir path','--git-dir=path','--work-tree path','--work-tree=path','--namespace path','--namespace=path','--exec-path path','--exec-path=path','--super-prefix path','--super-prefix=path','--config-env key=value','--config-env=key=value')) {
            $hook.tool_input.command = "git $option push origin HEAD:dev"
            if (-not (Reason 'Tool')) { throw "Selftest failed: global option: $option" }
        }
        @(@{type='custom-title';customTitle='Loop Hub 77'},$human,$peer) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        foreach ($command in @('git merge --no-ff refs/heads/chore/Loop31-other-item','git push origin refs/heads/chore/Loop31-other-item:dev','git branch -d refs/heads/chore/Loop31-other-item')) {
            $hook.tool_input.command = $command
            if ((Reason 'Tool') -notmatch 'does not match') { throw "Selftest failed: qualified different ref: $command" }
        }
        foreach ($command in @('git merge --no-ff refs/heads/chore/Loop30-merge-chat-guard','git push origin refs/heads/chore/Loop30-merge-chat-guard:dev','git branch -d refs/heads/chore/Loop30-merge-chat-guard','git push origin HEAD:dev "unterminated')) {
            $hook.tool_input.command = $command
            if ($command -like '*unterminated') { if (Reason 'Tool') { throw 'Selftest failed: current director parse error was blocked' } }
            elseif (Reason 'Tool') { throw "Selftest failed: qualified same ref: $command" }
        }
        @(@{type='custom-title';customTitle='Loop Hub 76'},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        $hook.tool_input.command = 'git push origin dev "unterminated'
        if ((Reason 'Tool') -notmatch 'retired director.*Loop Hub 77') { throw 'Selftest failed: retired director parse error was not refused' }
        $oldLoop = $env:ANTINOTEPAD_LOOP
        try {
            $env:ANTINOTEPAD_LOOP = '1'
            $json = $hook | ConvertTo-Json -Depth 10 -Compress
            $output = @($json | & (Get-Process -Id $PID).Path -NoProfile -File $PSCommandPath -Mode Tool -ListRoot $root -CommittedListPath $committedPath 2>&1)
            if ($LASTEXITCODE -ne 2 -or ($output -join "`n") -notmatch 'retired director') { throw 'Selftest failed: retired unparseable command did not block in the hook' }
            @(@{type='custom-title';customTitle='Loop Hub 77'},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
            $output = @($json | & (Get-Process -Id $PID).Path -NoProfile -File $PSCommandPath -Mode Tool -ListRoot $root -CommittedListPath $committedPath 2>&1)
            if ($LASTEXITCODE -ne 0) { throw 'Selftest failed: current director unparseable command blocked in the hook' }
            @(@{type='custom-title';customTitle='Loop30-merge-chat-guard'},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
            $json = $hook | ConvertTo-Json -Depth 10 -Compress
            $output = @($json | & (Get-Process -Id $PID).Path -NoProfile -File $PSCommandPath -Mode Tool -ListRoot $root -CommittedListPath $committedPath 2>&1)
            if ($LASTEXITCODE -ne 2 -or ($output -join "`n") -notmatch 'current director chat') { throw 'Selftest failed: non-director unparseable command did not block in the hook' }
        } finally { $env:ANTINOTEPAD_LOOP = $oldLoop }
        $hook.tool_input.command='git push origin dev'
        @(@{type='custom-title';customTitle='Loop Hub 77'},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        if (Reason 'Tool') { throw 'Selftest failed: peer after human command' }
        foreach ($kind in @('host_synthetic','sdk','task-notification','human')) {
            $entry = @{type='user';origin=@{kind=$kind};message=@{content='reminder'}}
            @(@{type='custom-title';customTitle='Loop Hub 77'},$human,$entry) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
            if (Reason 'Tool') { throw "Selftest failed: $kind after human command" }
        }
        foreach ($command in @('git branch -d chore/Loop31-other-item', 'git push origin --delete chore/Loop31-other-item', 'git push origin :chore/Loop31-other-item', 'git push origin dev; git branch -D chore/Loop31-other-item')) {
            $hook.tool_input.command = $command
            if ((Reason 'Tool') -notmatch 'Loop30-merge-chat-guard') { throw "Selftest failed: different item ref: $command" }
        }
        $hook.tool_input.command='git branch -d chore/Loop30-merge-chat-guard'
        if (Reason 'Tool') { throw 'Selftest failed: same item ref' }
        $review = @{type='user';origin=@{kind='human'};message=@{content='<command-name>/review-task</command-name><command-args>Loop30-merge-chat-guard</command-args>'}}
        @(@{type='custom-title';customTitle='Loop Hub 77'},$human,$review) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        $hook.tool_input.command='git push origin dev'; if (-not (Reason 'Tool')) { throw 'Selftest failed: later review command' }
        $hook.tool_input.command='git worktree remove scratch'; if (Reason 'Tool') { throw 'Selftest failed: scratch' }

        $hook.tool_input.command='git push origin dev'
        @(@{type='custom-title';customTitle='Loop Hub 77'},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        $hook.prompt = 'Please run /merge-task T1-owner-test when ready.'
        $oldLoop = $env:ANTINOTEPAD_LOOP
        try {
            $env:ANTINOTEPAD_LOOP = '1'
            $json = $hook | ConvertTo-Json -Depth 10 -Compress
            $output = @($json | & (Get-Process -Id $PID).Path -NoProfile -File $PSCommandPath -Mode Prompt -ListRoot $root -CommittedListPath $committedPath 2>$null)
            if ($LASTEXITCODE -ne 0 -or ($output -join "`n") -notmatch 'Send /merge-task <ID-slug> alone as a command') { throw 'Selftest failed: sentence command must print the note to stdout without blocking' }
            @(@{type='custom-title';customTitle='T1-owner-test'},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
            $output = @($json | & (Get-Process -Id $PID).Path -NoProfile -File $PSCommandPath -Mode Prompt -ListRoot $root -CommittedListPath $committedPath 2>$null)
            if ($LASTEXITCODE -ne 0 -or ($output -join "`n") -match 'Send /merge-task') { throw 'Selftest failed: sentence note outside a director chat' }
        } finally { $env:ANTINOTEPAD_LOOP = $oldLoop }

        $hook.prompt = '/merge-task T1-owner-test then extra text'
        @(@{type='custom-title';customTitle='Loop Hub 77'},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        if (Reason 'Prompt') { throw 'Selftest failed: prompt starting with /merge-task must remain a typed command with trailing text' }

        $working = [IO.File]::ReadAllText($listPath)
        Remove-Item -LiteralPath $listPath
        $list = Get-Directors -ListRoot $root -CommittedListPath $committedPath
        if (-not $list.Degraded) { throw 'Selftest failed: missing working list did not use committed copy' }
        @(@{type='custom-title';customTitle='Loop Hub 999'},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        if (Reason 'Tool') { throw 'Selftest failed: committed list recovery must accept any number' }
        $allowedDegraded = Run-GuardChild 'Tool' 'allowed-degraded'
        if ($allowedDegraded.Code -ne 0 -or $allowedDegraded.Stderr -or @($allowedDegraded.Stdout -split '\r?\n' | Where-Object { $_ }).Count -ne 1) { throw 'Selftest failed: degraded allowed tool must print one stdout JSON object' }
        $allowedPayload = $allowedDegraded.Stdout | ConvertFrom-Json
        if ($allowedPayload.systemMessage -notmatch 'WARNING: directors list missing or invalid') { throw 'Selftest failed: degraded warning missing from systemMessage' }
        $hook.prompt = '/merge-task Loop30-merge-chat-guard'
        $allowedPrompt = Run-GuardChild 'Prompt' 'allowed-prompt'
        if ($allowedPrompt.Code -ne 0 -or $allowedPrompt.Stderr -or @($allowedPrompt.Stdout -split '\r?\n' | Where-Object { $_ }).Count -ne 1 -or ($allowedPrompt.Stdout | ConvertFrom-Json).systemMessage -notmatch 'WARNING: directors list missing or invalid') { throw 'Selftest failed: degraded merge prompt must print systemMessage JSON' }
        $hook.prompt = 'ordinary question'
        $quietPrompt = Run-GuardChild 'Prompt' 'quiet-prompt'
        if ($quietPrompt.Code -ne 0 -or $quietPrompt.Stdout -or $quietPrompt.Stderr) { throw 'Selftest failed: unrelated prompt must stay silent with degraded list' }
        $hook.prompt = 'Please run /merge-task Loop30-merge-chat-guard when ready.'
        @(@{type='custom-title';customTitle='T1-owner-test'},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        $quietMention = Run-GuardChild 'Prompt' 'quiet-mention'
        if ($quietMention.Code -ne 0 -or $quietMention.Stdout -or $quietMention.Stderr) { throw 'Selftest failed: non-director sentence mention must stay silent with degraded list' }
        @(@{type='custom-title';customTitle='Loop Hub 999'},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        $hook.tool_input.command = 'git status'
        $quietTool = Run-GuardChild 'Tool' 'quiet-tool'
        if ($quietTool.Code -ne 0 -or $quietTool.Stdout -or $quietTool.Stderr) { throw 'Selftest failed: unguarded command must stay silent with degraded list' }
        $hook.tool_input.command = 'git push origin dev'
        [IO.File]::WriteAllText($listPath, '{ broken')
        $list = Get-Directors -ListRoot $root -CommittedListPath $committedPath
        if (-not $list.Degraded -or (Reason 'Tool')) { throw 'Selftest failed: broken working list with committed copy' }
        @(@{type='custom-title';customTitle='Master list review'},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        $brokenTitleReason = Reason 'Tool'
        if (-not $brokenTitleReason -or $brokenTitleReason -match 'retired director' -or $brokenTitleReason -notmatch 'Go to Loop Hub 77') { throw 'Selftest failed: broken-list bare role title must get ordinary refusal' }
        $blockedDegraded = Run-GuardChild 'Tool' 'blocked-degraded'
        if ($blockedDegraded.Code -ne 2 -or $blockedDegraded.Stdout -or $blockedDegraded.Stderr -notmatch 'Go to Loop Hub 77' -or $blockedDegraded.Stderr -match 'retired director' -or $blockedDegraded.Stderr -notmatch 'WARNING: directors list missing or invalid') { throw 'Selftest failed: blocked degraded action must include warning in stderr reason' }
        @(@{type='custom-title';customTitle='Loop Hub 999'},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        Remove-Item -LiteralPath $committedPath
        try { Get-Directors -ListRoot $root -CommittedListPath $committedPath | Out-Null; throw 'Selftest failed: unreadable working and committed lists' }
        catch { if ($_.Exception.Message -notmatch 'Cannot read committed directors list') { throw } }
        if ((Reason 'Tool') -notmatch 'cannot read directors list or its committed copy') { throw 'Selftest failed: guard did not refuse without a readable list' }
        $hook.tool_input.command='git push origin dev'; $hook.transcript_path=Join-Path $root 'missing'
        $oldLoop = $env:ANTINOTEPAD_LOOP
        try {
            $env:ANTINOTEPAD_LOOP = '1'
            $json = $hook | ConvertTo-Json -Depth 10 -Compress
            $json | & (Get-Process -Id $PID).Path -NoProfile -File $PSCommandPath -Mode Tool
            if ($LASTEXITCODE -ne 0) { throw 'Selftest failed: unreadable transcript must allow' }
        } finally { $env:ANTINOTEPAD_LOOP = $oldLoop }
        Write-Output 'MERGE GUARD SELFTEST PASS'
    } finally { Remove-Item -LiteralPath $root -Recurse -Force -ErrorAction SilentlyContinue }
}

if ($SelfTest) { try { Invoke-SelfTest; exit 0 } catch { [Console]::Error.WriteLine($_.Exception.Message); exit 1 } }
try {
    $hook = [Console]::In.ReadToEnd() | ConvertFrom-Json
    $reason = Get-Reason $hook $Mode $ListRoot $CommittedListPath
    if ($reason) {
        if ($script:UsedDegradedDirectorsList) { $reason += "`n$script:DirectorListWarning" }
        [Console]::Error.WriteLine($reason)
        exit 2
    }
    if ($script:UsedDegradedDirectorsList) {
        $message = $script:DirectorListWarning
        if ($script:AdditionalSystemMessage) { $message += "`n$script:AdditionalSystemMessage" }
        [Console]::Out.WriteLine(([ordered]@{ systemMessage = $message } | ConvertTo-Json -Compress))
    }
} catch {
    try {
        $folder = Join-Path (Split-Path -Parent $PSScriptRoot) 'build'
        [void](New-Item -ItemType Directory -Path $folder -Force)
        [IO.File]::AppendAllText((Join-Path $folder 'merge-guard.log'), "$(Get-Date -Format o)`t$Mode`t$($_.Exception.Message)`n")
    } catch { }
}
exit 0
