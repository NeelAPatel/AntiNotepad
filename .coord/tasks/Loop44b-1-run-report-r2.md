# Loop44b-1-run-report-r2: build the unfinished steps

Work folder: `F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop44b-1-run-report`

Rework round of `Loop44b-1-run-report` (`docs/loop.md`). Read `AGENTS.md`, the item card, then `.coord/reports/Loop44b-1-run-report-design.md`: the card's Plan, Files and "For Codex" still apply unless this file says otherwise.

Tier: Medium, as the card
Role: worker, because the first build run on terra ended its turn with most of the work not started

## Why this round
The first run ended on its own after 75 s with exit 0: only the repeated-error rule in `docs/agents.md` and the Steps tables in the two templates were written (uncommitted in this work folder; keep them). The feed script, the wrapper changes, the approval-table preview and their selftests do not exist. First-run report: `.coord/reports/Loop44b-1-run-report.md`.

## Plan
No change to the approved plan.
- **After:** finish the approved plan: a headed "Plan for approval" table, progress from the event feed on request, a short result after each run, and a watcher that alerts on silence or a repeated failure and never stops a run.
- **Must not change:** model and effort approval, fingerprint inputs, sandbox, failover, timeout, `.last.md`, `usage.tsv`, exit codes.

## How to work
- Do all the Steps below in this one turn, in order. Do not send a final message while a step is still unfinished and you are able to continue. A passing gate does not mean the work is done.
- If something truly blocks a step, finish every other step, then say in the final message which step, the exact error and what you tried.
- Never run `codex`; test with fixture feeds. Never launch or kill AntiNotepad; offline only. Never switch, merge or commit.

## Files
- `.coord/tools/codex-feed.ps1` (new)
- `.coord/tools/codex-run.sh`
- `.coord/tools/codex-preview.ps1`
- `docs/agents.md`
- `.coord/templates/item.md`
- `.coord/templates/round.md`

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | `codex-feed.ps1`: status, result, watch, fixtures | its `-SelfTest` passes |
| 1 | A | 2 | main | wrapper: event feed, step request, result on exit | `CODEX_DRY=1` works; failover unchanged |
| 1 | A | 3 | main | preview becomes the approval table | its `-SelfTest` passes, fingerprint inputs unchanged |
| 1 | A | 4 | main | `docs/agents.md`: the preview, status, result and watcher rules | matches the design |
| 1 | A | 5 | main | checks | both selftests and the offline gate pass |

## Done means
Offline checks only (`docs/agents.md`, "What Codex can and cannot check").
- The five Steps' "Done when" hold.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop44b-1-run-report-r2 -Offline` passes.

Report: `.coord/reports/Loop44b-1-run-report-r2.md`, short: 1 Summary; 2 Change list; 3 Behavior changes; 4 Out-of-scope files; 5 Plan deviations; 6 Checks run; 7 Not checked.
