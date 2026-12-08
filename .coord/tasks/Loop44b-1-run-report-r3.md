# Loop44b-1-run-report-r3: make alerts, times and usage work on real Codex output

Work folder: `F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop44b-1-run-report`

Rework round of `Loop44b-1-run-report` (`docs/loop.md`). Read `AGENTS.md`, the item card `.coord/tasks/Loop44b-1-run-report.md`, the design `.coord/reports/Loop44b-1-run-report-design.md`, then the scripts as they are now (round r2, uncommitted in this work folder; keep it).

Tier: Medium, as the card
Role: terra, because the user chose it (2026-12-08) for a fix whose five causes are already known

## Why this round
The r2 self-tests pass, but their made-up data differs from real Codex output. Probed by the item chat on 2026-12-08:

1. **Silence alert never fires.** Real `codex exec --json` events have NO `timestamp` field. The parser substitutes "now" at read time, so a 20-minute-silent run gave no alert and status said "last event: 0.0 min ago".
2. **Usage left is always "unknown".** Session files are named `rollout-<date-time>-<thread_id>.jsonl`; the code looks for `<thread_id>.jsonl`.
3. **Times are wrong by the UTC offset.** `ConvertFrom-Json` turns ISO strings into `[datetime]`; casting to `[string]` drops the UTC kind. A run started 20 minutes ago reported `Time: -280.0 min`. `codex-preview.ps1` reads the usage record's `timestamp` the same way (seen in the code, not probed).
4. **A restarted watcher repeats the same alert at once.** The design says restart it after an alert, so this loops and burns tokens.
5. **The watcher quits silently when any older log of the same task has an exit record** (for example a finished terra run beside a live worker run). By the same logic it can quit on the previous run's log if it starts before the wrapper has rewritten it (not probed).

## Plan
No change to the approved plan.
- **After:** the five problems above are fixed, and the self-tests use data shaped like real output.
- **Must not change:** model and effort approval, fingerprint inputs, sandbox, failover, timeout, `.last.md`, `usage.tsv`, exit codes. The watcher never stops or signals the run.

## Required behavior
- Feed events without a timestamp: take the time of the last activity from the log file's last write time. Do not invent a start time for a running command that the feed does not give.
- A silent stretch alerts once; a repeated failure alerts once per distinct failure per run. A restarted watcher stays quiet about what was already alerted and still alerts on anything new, including a later silent stretch.
- The watcher follows the current run only. Started alongside a new launch, it must not quit or alert because of an earlier run's log.
- Every `ALERT:` and "Current command" is a single line; collapse whitespace and cut long commands (about 160 characters). The result stays under 40 lines.
- When the last fallback tier fails on a usage limit, the result is printed once, not twice.

## Self-tests
Fixtures must match the real shapes: feed events with no `timestamp`; wrapper start and exit times in UTC ending `Z`; session file `rollout-2026-01-01T00-00-00-<thread_id>.jsonl`; session record timestamps in UTC ending `Z`. Add a case for each of the five problems, run it before the fix to see it fail, then after. Do not copy real session content or personal paths into the repo.

## How to work
- Do all of it in this one turn. Do not send a final message while something is still unfinished and you are able to continue.
- Never run `codex`. Never launch or kill AntiNotepad; offline only. Never switch, merge or commit.
- If Git Bash is refused by the sandbox, say so under Not checked and carry on.

## Files
- `.coord/tools/codex-feed.ps1`
- `.coord/tools/codex-preview.ps1`
- `.coord/tools/codex-run.sh`
- `docs/agents.md`

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | self-tests with real-shaped data | the new cases fail on the r2 code |
| 1 | A | 2 | main | silence, times and usage (problems 1 to 3) | those cases pass |
| 1 | A | 3 | main | watcher restart and current run (problems 4 and 5), single-line output, one result | those cases pass |
| 1 | A | 4 | main | checks | both self-tests and the offline gate pass |

## Done means
Offline checks only (`docs/agents.md`, "What Codex can and cannot check").
- Both `-SelfTest` runs pass, with the new cases.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop44b-1-run-report-r3 -Offline` passes.

Report: `.coord/reports/Loop44b-1-run-report-r3.md`, short: 1 Summary; 2 Change list; 3 Behavior changes; 4 Out-of-scope files; 5 Plan deviations; 6 Checks run; 7 Not checked. For each of the five fixes also give root cause, what feeds it (upstream) and what depends on it (downstream).
