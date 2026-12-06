[CmdletBinding()]
param([ValidateSet('Tool','Prompt')][string]$Mode, [switch]$SelfTest)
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

function Get-Reason($Hook, [string]$HookMode) {
    if (-not $Hook.transcript_path) { throw 'Missing transcript path' }
    if ($HookMode -eq 'Prompt') {
        if ([string]$Hook.prompt -notmatch '^\s*/merge-task(?:\s|$)') { return }
        $action = '/merge-task'; $promptItem = if ($Hook.prompt -match '^\s*/merge-task\s+(\S+)') { $Matches[1] } else { $null }
    } else {
        if ($Hook.tool_name -notin @('Bash','PowerShell')) { return }
        if (-not $Hook.cwd -or $null -eq $Hook.tool_input.command) { throw 'Missing tool command or cwd' }
        try { $steps = @(Get-MergeStep ([string]$Hook.tool_input.command) ([string]$Hook.cwd)) }
        catch [System.FormatException] {
            if ([string]$Hook.tool_input.command -notmatch '(?is)\bgit\b.*\b(merge|push|branch)\b') { throw }
            $transcript = Get-Transcript ([string]$Hook.transcript_path)
            if ($transcript.Title -notmatch '^(Master|Loop Hub|Roadmap Hub) \d+|^PStack Manager') { return 'Command could not be parsed. Run it from the director chat.' }
            throw
        }
        if (-not $steps.Count) { return }
        $action = $steps[0].Action
    }
    $transcript = Get-Transcript ([string]$Hook.transcript_path)
    $director = $transcript.Title -match '^(Master|Loop Hub|Roadmap Hub) \d+|^PStack Manager'
    if ($director -and ($HookMode -eq 'Prompt' -or $transcript.Command -ceq '/merge-task')) {
        if ($HookMode -eq 'Tool' -and $transcript.Item) {
            foreach ($step in $steps) {
                foreach ($ref in $step.Refs) {
                    if (($ref -split '/')[-1] -cne $transcript.Item) { return "$($step.Action) blocked: $ref does not match the typed /merge-task $($transcript.Item)." }
                }
            }
        }
        return
    }
    $item = if ($promptItem) { $promptItem } elseif ($transcript.Item) { $transcript.Item } elseif ($transcript.Title -match '((?:Loop|A|D|T|L)\d+[A-Za-z0-9]*(?:-[a-z0-9]+)+)') { $Matches[1] } else { '<ID-slug>' }
    $chat = if ($item -match '^(Loop|T|L)\d') { 'the Loop Hub director chat' } elseif ($item -match '^(A|D)\d') { 'the Master director chat' } else { 'the Roadmap Hub director chat' }
    return "$action blocked. Merges run only in a director chat on your typed /merge-task <ID-slug>. Go to $chat and type /merge-task $item."
}

function Invoke-SelfTest {
    function Get-GitContext([string]$Directory) { return 'main-dev' }
    $root = Join-Path ([IO.Path]::GetTempPath()) ('merge-guard-' + [guid]::NewGuid().ToString('N'))
    try {
        [void](New-Item -ItemType Directory -Path $root -Force)
        $path = Join-Path $root 'transcript.jsonl'
        $human = @{type='user';origin=@{kind='human'};message=@{content='<command-name>/merge-task</command-name><command-args>Loop30-merge-chat-guard</command-args>'}}
        $peer = @{type='user';origin=@{kind='peer'};message=@{content=$human.message.content}}
        $plain = @{type='user';origin=@{kind='human'};message=@{content='hello'}}
        $hook = @{transcript_path=$path;cwd=$root;tool_name='Bash';tool_input=@{command='git push origin dev'};prompt='/merge-task Loop30-merge-chat-guard'}
        foreach ($case in @(
            @('item human','Loop30-merge-chat-guard',$human,'Tool',$true), @('director human','Loop Hub 5',$human,'Tool',$false),
            @('director peer','Loop Hub 5',$peer,'Tool',$true), @('director plain','Loop Hub 5',$plain,'Tool',$true),
            @('prompt item','Loop30-merge-chat-guard',$human,'Prompt',$true), @('prompt director','Loop Hub 5',$human,'Prompt',$false)
        )) {
            @(@{type='custom-title';customTitle=$case[1]},$case[2]) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
            $actual = [bool](Get-Reason $hook $case[3]); if ($actual -ne $case[4]) { throw "Selftest failed: $($case[0])" }
        }
        $human | ConvertTo-Json -Depth 10 -Compress | Set-Content -LiteralPath $path -Encoding utf8
        foreach ($mode in @('Prompt','Tool')) {
            $reason = Get-Reason $hook $mode
            if ($reason -notmatch 'Go to the Loop Hub director chat and type /merge-task Loop30-merge-chat-guard') { throw "Selftest failed: untitled $mode reason" }
            $oldLoop = $env:ANTINOTEPAD_LOOP
            try {
                $env:ANTINOTEPAD_LOOP = '1'
                $output = $hook | ConvertTo-Json -Depth 10 -Compress | & (Get-Process -Id $PID).Path -NoProfile -File $PSCommandPath -Mode $mode 2>&1
                if ($LASTEXITCODE -ne 2 -or "$output" -notmatch 'Go to the Loop Hub director chat and type /merge-task Loop30-merge-chat-guard') { throw "Selftest failed: untitled $mode exit or message" }
            } finally { $env:ANTINOTEPAD_LOOP = $oldLoop }
        }
        foreach ($case in @(@('T1-test','Loop Hub'),@('L1-test','Loop Hub'),@('A1-test','Master'),@('D1-test','Master'),@('Other1-test','Roadmap Hub'))) {
            $hook.prompt = "/merge-task $($case[0])"
            $reason = Get-Reason $hook 'Prompt'
            if (-not $reason.Contains("Go to the $($case[1]) director chat and type /merge-task $($case[0]).")) { throw "Selftest failed: role for $($case[0])" }
        }
        $hook.prompt = '/merge-task Loop30-merge-chat-guard'
        @(@{type='custom-title';customTitle='Loop30-merge-chat-guard'},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        $hook.tool_name='PowerShell'; if (-not (Get-Reason $hook 'Tool')) { throw 'Selftest failed: PowerShell' }
        foreach ($command in @('echo ok & git push origin HEAD:dev', "git push origin HEAD:dev # user's merge", "git push origin HEAD:dev; Write-Output `"line one`nline two`"", 'git --no-optional-locks push origin HEAD:dev', 'git -C"some path" merge --no-ff chore/Loop30-merge-chat-guard', 'git push origin HEAD:dev "unterminated')) {
            $hook.tool_input.command = $command
            if (-not (Get-Reason $hook 'Tool')) { throw "Selftest failed: item parser: $command" }
        }
        foreach ($option in @('--no-optional-locks','--no-pager','--paginate','-p','--bare','--no-replace-objects','--literal-pathspecs','--glob-pathspecs','--noglob-pathspecs','--icase-pathspecs','-C path','-Cpath','-c key=value','-ckey=value','--git-dir path','--git-dir=path','--work-tree path','--work-tree=path','--namespace path','--namespace=path','--exec-path path','--exec-path=path','--super-prefix path','--super-prefix=path','--config-env key=value','--config-env=key=value')) {
            $hook.tool_input.command = "git $option push origin HEAD:dev"
            if (-not (Get-Reason $hook 'Tool')) { throw "Selftest failed: global option: $option" }
        }
        @(@{type='custom-title';customTitle='Loop Hub 5'},$human,$peer) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        foreach ($command in @('git merge --no-ff refs/heads/chore/Loop31-other-item','git push origin refs/heads/chore/Loop31-other-item:dev','git branch -d refs/heads/chore/Loop31-other-item')) {
            $hook.tool_input.command = $command
            if ((Get-Reason $hook 'Tool') -notmatch 'does not match') { throw "Selftest failed: qualified different ref: $command" }
        }
        foreach ($command in @('git merge --no-ff refs/heads/chore/Loop30-merge-chat-guard','git push origin refs/heads/chore/Loop30-merge-chat-guard:dev','git branch -d refs/heads/chore/Loop30-merge-chat-guard','git push origin HEAD:dev "unterminated')) {
            $hook.tool_input.command = $command
            if ($command -like '*unterminated') { try { Get-Reason $hook 'Tool'; throw 'Selftest failed: director parse error' } catch [System.FormatException] { } }
            elseif (Get-Reason $hook 'Tool') { throw "Selftest failed: qualified same ref: $command" }
        }
        $hook.tool_input.command='git push origin dev'
        if (Get-Reason $hook 'Tool') { throw 'Selftest failed: peer after human command' }
        foreach ($kind in @('host_synthetic','sdk','task-notification','human')) {
            $entry = @{type='user';origin=@{kind=$kind};message=@{content='reminder'}}
            @(@{type='custom-title';customTitle='Loop Hub 5'},$human,$entry) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
            if (Get-Reason $hook 'Tool') { throw "Selftest failed: $kind after human command" }
        }
        foreach ($command in @('git branch -d chore/Loop31-other-item', 'git push origin --delete chore/Loop31-other-item', 'git push origin :chore/Loop31-other-item', 'git push origin dev; git branch -D chore/Loop31-other-item')) {
            $hook.tool_input.command = $command
            if ((Get-Reason $hook 'Tool') -notmatch 'Loop30-merge-chat-guard') { throw "Selftest failed: different item ref: $command" }
        }
        $hook.tool_input.command='git branch -d chore/Loop30-merge-chat-guard'
        if (Get-Reason $hook 'Tool') { throw 'Selftest failed: same item ref' }
        $review = @{type='user';origin=@{kind='human'};message=@{content='<command-name>/review-task</command-name><command-args>Loop30-merge-chat-guard</command-args>'}}
        @(@{type='custom-title';customTitle='Loop Hub 5'},$human,$review) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        $hook.tool_input.command='git push origin dev'; if (-not (Get-Reason $hook 'Tool')) { throw 'Selftest failed: later review command' }
        $hook.tool_input.command='git worktree remove scratch'; if (Get-Reason $hook 'Tool') { throw 'Selftest failed: scratch' }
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
    $reason = Get-Reason $hook $Mode
    if ($reason) { [Console]::Error.WriteLine($reason); exit 2 }
} catch {
    try {
        $folder = Join-Path (Split-Path -Parent $PSScriptRoot) 'build'
        [void](New-Item -ItemType Directory -Path $folder -Force)
        [IO.File]::AppendAllText((Join-Path $folder 'merge-guard.log'), "$(Get-Date -Format o)`t$Mode`t$($_.Exception.Message)`n")
    } catch { }
}
exit 0
