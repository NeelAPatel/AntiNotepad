# Loop44b-2-limit-resume-r3: fix five faults found by running the real wrapper

Card: .coord/tasks/Loop44b-2-limit-resume.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop44b-2-limit-resume

Read the card (Plan, Files, Check). Never switch, merge or commit.

Tier: Medium
Role: terra (gpt-6.1-terra medium), because these are five located fixes.

## Rules
- **Git Bash cannot start in your sandbox. Do not run `bash` or `codex`, and never ask to run anything outside the sandbox.** The item chat runs the shell and fake-`codex` checks after you. This is not a reason to stop.
- Fix all five before your final message. No other changes.

## Faults (proven by the item chat with the real wrapper and a fake `codex`)
1. **Alert never prints.** In `codex-feed.ps1` the `limit` mode calls `if (Write-LimitStop $logPath)`, so every line the function writes (result, alert, usage, step table, `LIMIT:`) is swallowed by the condition. All of it must reach stdout; keep exit 0 = limit, 1 = not a limit.
2. **Feed-only limit is missed.** `Get-LimitSignal` drops feed rows without a timestamp, and real `codex exec --json` events have none: `{"type":"error","message":"... usage limit ..."}` and `{"type":"turn.failed","error":{"message":"..."}}`. Take feed events that follow the last `codex_wrapper.start` or `codex_wrapper.resume` line instead. Still only `turn.failed`, `turn.error` and `error` events, never command output.
3. **Stop snapshot is too slow.** `Get-WorktreeSnapshot` hashes every file (147 s, 18,580 files in the main checkout). Use HEAD plus the paths from `git status --porcelain=v1 -uall` (staged, unstaged, untracked; handle renames and spaces) with their content hashes, skipping `.coord/logs`. A file that becomes dirty, changes again, is reverted or deleted must still count. Ignored files are not watched: say so in `docs/agents.md`.
4. **Extra arguments.** A run started with extra codex args must not auto-resume: print `LIMIT: wait-for-user` with the reason, and `resume` refuses it. Do not replay them.
5. **A failed resume loses the record.** On a non-limit failure of `codex exec resume`, keep the record, refresh its snapshot, never auto-resume it again, and let a later manual `resume` run.

## Change to the plan
None.

## Files
- `.coord/tools/codex-run.sh`
- `.coord/tools/codex-feed.ps1`
- `docs/agents.md`

## Done means
Offline checks only.
- `-SelfTest` runs `limit` mode as a child `pwsh` process and asserts the alert and `LIMIT:` lines appear on its stdout; its limit fixtures use feed events without timestamps; faults 3-5 have cases.
- Both `-SelfTest` pass; `pwsh -NoProfile -File tools/gate.ps1 -Task Loop44b-2-limit-resume-r3 -Offline` passes.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | faults 1 and 2: alert prints, feed-only limit | child-process selftest sees the alert |
| 1 | A | 2 | main | fault 3: snapshot from git status | changed, reverted and deleted files counted |
| 1 | A | 3 | main | faults 4 and 5, docs, checks | selftests and gate pass |

Report: `.coord/reports/Loop44b-2-limit-resume-r3.md`, in the card's report format.
