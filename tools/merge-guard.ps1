[CmdletBinding()]
param([ValidateSet('Tool','Prompt')][string]$Mode, [switch]$SelfTest)
if ($env:ANTINOTEPAD_LOOP -cne '1' -and -not $SelfTest) { exit 0 }
$ErrorActionPreference = 'Stop'
try {
    . (Join-Path $PSScriptRoot 'loop-common.ps1')
    # Reuse the existing shell tokenizer and checkout classifier without running its hook.
    $ast = [Management.Automation.Language.Parser]::ParseFile((Join-Path $PSScriptRoot 'guard-bash.ps1'), [ref]$null, [ref]$null)
    foreach ($name in @('Get-CommandParts', 'Get-GitContext')) {
        $node = $ast.Find({ param($n) $n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -ceq $name }, $true)
        if (-not $node) { throw "Missing parser function: $name" }
        . ([scriptblock]::Create($node.Extent.Text))
    }
} catch {
    if ($SelfTest) { [Console]::Error.WriteLine($_.Exception.Message); exit 1 }
    try { $folder = Join-Path (Split-Path -Parent $PSScriptRoot) 'build'; [void](New-Item -ItemType Directory $folder -Force); [IO.File]::AppendAllText((Join-Path $folder 'merge-guard.log'), "$($_.Exception.Message)`n") } catch { }
    exit 0
}

function Get-Transcript([string]$Path) {
    $title = $null; $command = $null; $item = $null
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
    if (-not $title) { throw 'Missing chat title' }
    return @{ Title = $title; Command = $command; Item = $item }
}

function Get-MergeStep([string]$Command, [string]$Cwd) {
    foreach ($part in (Get-CommandParts $Command)) {
        $tokens = @($part); $i = 0; $dir = $Cwd
        while ($i -lt $tokens.Count -and $tokens[$i] -match '^[A-Za-z_][A-Za-z0-9_]*=') { $i++ }
        if ($i -lt $tokens.Count -and $tokens[$i] -eq '&') { $i++ }
        if ($i -ge $tokens.Count -or $tokens[$i] -notmatch '(?i)^(git|git\.exe)$') { continue }
        $i++
        while ($i -lt $tokens.Count -and $tokens[$i] -cin @('-C','-c')) {
            $option = $tokens[$i]; $i++
            if ($i -ge $tokens.Count) { throw 'Missing git option value' }
            if ($option -ceq '-C') { $dir = if ([IO.Path]::IsPathRooted($tokens[$i])) { $tokens[$i] } else { Join-Path $dir $tokens[$i] } }
            $i++
        }
        if ($i -ge $tokens.Count) { continue }
        $sub = $tokens[$i]; $argsLeft = @($tokens | Select-Object -Skip ($i + 1))
        if ($sub -eq 'merge' -and $argsLeft -notcontains '--abort' -and (Get-GitContext $dir) -eq 'main-dev') { @{ Action = 'git merge'; Refs = @($argsLeft | Where-Object { $_ -cmatch $loopBranchPattern }) } }
        if ($sub -eq 'push') {
            foreach ($arg in $argsLeft) {
                if ($arg -in @('--delete','-d') -or $arg -match '^--delete=' -or $arg -match '^:.+' -or $arg -match '^(\+?[^:]+:)?(refs/heads/)?dev$') {
                    $refs = @($argsLeft | ForEach-Object { ($_ -replace '^:', '' -replace '^--delete=', '' -replace '^refs/heads/', '') } | Where-Object { $_ -cmatch $loopBranchPattern })
                    @{ Action = 'git push'; Refs = $refs }; break
                }
            }
        }
        if ($sub -eq 'branch' -and @($argsLeft | Where-Object { $_ -cmatch '^-[a-zA-Z]*[dD]' -or $_ -eq '--delete' }).Count) {
            $refs = @($argsLeft | Where-Object { $_ -cmatch $loopBranchPattern })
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
        $steps = @(Get-MergeStep ([string]$Hook.tool_input.command) ([string]$Hook.cwd))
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
    $chat = if ($item -match '^(Loop|T|L)\d') { 'Loop Hub 5' } elseif ($item -match '^(A|D)\d') { 'Master 8' } else { 'Roadmap Hub 2' }
    return "$action blocked. Merges run only in a director chat on your typed /merge-task <ID-slug>. Go to $chat and type /merge-task $item."
}

function Invoke-SelfTest {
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
        @(@{type='custom-title';customTitle='Loop30-merge-chat-guard'},$human) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
        $hook.tool_name='PowerShell'; if (-not (Get-Reason $hook 'Tool')) { throw 'Selftest failed: PowerShell' }
        @(@{type='custom-title';customTitle='Loop Hub 5'},$human,$peer) | ForEach-Object { $_ | ConvertTo-Json -Depth 10 -Compress } | Set-Content -LiteralPath $path -Encoding utf8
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
