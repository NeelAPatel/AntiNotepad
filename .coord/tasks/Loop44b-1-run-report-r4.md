# Loop44b-1-run-report-r4: fix the review findings

Work folder: `F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop44b-1-run-report`

Rework round of `Loop44b-1-run-report` (`docs/loop.md`). Read `AGENTS.md`, the item card `.coord/tasks/Loop44b-1-run-report.md`, the design `.coord/reports/Loop44b-1-run-report-design.md`, then the scripts as committed.

Tier: Medium, as the card
Role: terra, because each cause below is already known

## Why this round
Codex review and item chat findings, 2026-12-08. Line numbers refer to the committed scripts.

1. Failover: `codex-run.sh` writes a result but no `codex_wrapper.exit` record for the attempt that hit a limit, so a restarted watcher can pick that dead log and raise a false silence alert or wait forever.
2. `codex-feed.ps1 result` on a missing log with `-ExitCode 0` reports `finished` and no unticked steps.
3. "Files changed" misses a file that was already modified before the run and was restored to its committed content during it.
4. `.watch-*.json` files are never removed.
5. A watcher started after its run has already ended waits for the next run and never exits.
6. Status marks print garbled when the output is piped.
7. The preview's "Run number for this item" counts only the exact task name. Design: runs for the item, so rounds, audit and review of the same `<ID-slug>` count (`<ID-slug>`, `<ID-slug>-rN`, `-audit`, `-plan`, `-review`), and no other item's.
8. The preview's Goal cell is cut off mid-sentence. Show the whole goal, or cut at a word with `...`.

## Plan
No change to the approved plan.
- **After:** the eight problems above are fixed, each with a self-test case where it can be tested offline.
- **Must not change:** model and effort approval, fingerprint inputs, sandbox, failover chain, timeout, `.last.md`, `usage.tsv` format, exit codes. The watcher never stops or signals the run.

## Required behavior
- Problem 1: the failed attempt's log records its exit; the watcher goes on to follow the fallback attempt and does not end only because an earlier tier ended.
- Problem 2: with no feed, the verdict is `incomplete` (or `failed` by exit code) and steps are reported as unknown.
- Problem 5: after its run has ended the watcher exits quietly, and it still does not quit on an earlier run's log when started alongside a new launch (a short grace period is fine; say how long in `docs/agents.md`).
- Problem 6: plain ASCII marks are fine.

## Files
- `.coord/tools/codex-feed.ps1`
- `.coord/tools/codex-preview.ps1`
- `.coord/tools/codex-run.sh`
- `docs/agents.md`

## How to work
- Do all of it in this one turn. Do not send a final message while something is still unfinished and you are able to continue.
- Delete code you make dead, including the unused `$payload` variable in `codex-feed.ps1`.
- Never run `codex`. Never launch or kill AntiNotepad; offline only. Never switch, merge or commit.
- If Git Bash is refused by the sandbox, say so under Not checked and carry on.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | watcher and failover (1, 4, 5) | their self-test cases pass |
| 1 | A | 2 | main | result (2, 3, 6) | their self-test cases pass |
| 1 | A | 3 | main | preview (7, 8) | its self-test passes |
| 1 | A | 4 | main | checks | both self-tests and the offline gate pass |

## Done means
Offline checks only (`docs/agents.md`, "What Codex can and cannot check").
- Both `-SelfTest` runs pass.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop44b-1-run-report-r4 -Offline` passes.

Report: `.coord/reports/Loop44b-1-run-report-r4.md`, short: 1 Summary; 2 Change list; 3 Behavior changes; 4 Out-of-scope files; 5 Plan deviations; 6 Checks run; 7 Not checked. For each fix give root cause, upstream and downstream.
