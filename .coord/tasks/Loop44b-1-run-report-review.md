# Loop44b-1-run-report-review: review the run report tools

Card: .coord/tasks/Loop44b-1-run-report.md
Work folder: `F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop44b-1-run-report`

Role: terra, because it is a normal review of a few loop scripts

## Plan
Read-only review. Change nothing; the final message is the report.
- **After:** a list of proven problems in what this branch adds, or "none found".
- **Must not change:** anything. Never run `codex`; never launch or kill AntiNotepad.

## Files
- `.coord/reports/Loop44b-1-run-report-review.md`

## What to review
`git diff 13bc0cc3..HEAD -- .coord/tools .coord/templates docs/agents.md`, against the card's Request and Plan and `.coord/reports/Loop44b-1-run-report-design.md`.
- Unchanged contracts: approval check and fingerprint inputs, sandbox, failover chain, timeout, `.last.md`, `usage.tsv`, exit codes.
- Watcher: false alarms, missed alerts, never ending, leftover state files. Two known gaps (say how serious): started after its run ended it waits for the next run; status marks print garbled when output is piped.
- Real feed shape: events carry no `timestamp`; session files are `rollout-<date-time>-<thread_id>.jsonl`.
- Result under 40 lines and honest when data is missing.
- Needless code in the diff (dead variables, odd defensive code, repeated logic).

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | check the unchanged contracts | each is confirmed or broken, with the line |
| 1 | A | 2 | main | hunt watcher and result faults | each has a way to reproduce it |
| 1 | A | 3 | main | report | findings ranked by severity, checked and not checked listed |

Final message: findings first (severity, file and line, how to reproduce, smallest fix), then checked, then not checked. Short.
