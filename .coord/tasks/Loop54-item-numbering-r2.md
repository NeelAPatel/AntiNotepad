# Loop54-item-numbering-r2: build all five steps

Card: .coord/tasks/Loop54-item-numbering.md

Rework round of `Loop54-item-numbering` (`docs/loop.md`). Read the item card first: its Plan, Files, Scenarios, Failure
rules and "For Codex" section all apply.

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop54-item-numbering
Tier: Medium, same as the card
Role: terra, because this is a build with offline tests

## Why this round
Two earlier runs ended early. The second stopped because the review-task and merge-task skills did not yet say a
director runs `next` before starting an item's sub-chat (cause: Claude's skill edits were incomplete). Both say it now.
`tools/item-id.ps1` is still the stub with seven failing self-test cases; no step is done.

Do every step in this run. A scaffold, a stub or a partial pass is not a place to stop. A missing sentence in a doc or
skill outside your Files is not a reason to stop: record it under Plan deviations and finish the rest.

`.coord/tools/codex-run.sh`, `merge-preflight.ps1` and `codex-feed.ps1` need no change.

## Change to the plan
None.

## Files
- `.coord/directors.json`
- `tools/item-id.ps1`
- `tools/loop-common.ps1`
- `tools/loop-common.selftest.ps1`
- `tools/approve.ps1`
- `tools/gate.ps1`
- `tools/loop-lint.ps1`
- `tools/roadmap/eras.json`
- `.coord/tools/codex-preview.ps1`
- `.coord/templates/round.md`
- `.coord/templates/subchat.md`
- `docs/stop-rules.md`
- `docs/loop.md`
- `docs/glossary.md`
- `AGENTS.md`

## Done means
Offline checks only.
- `pwsh -NoProfile -File tools/item-id.ps1 -SelfTest` prints PASS and covers every card Scenario.
- `.coord/directors.json` holds the seeded Era 1 counters; unsettled entries are listed in the report.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop54-item-numbering-r2 -Offline` passes (app checks may show SKIP, loop-only).

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | Finish the Scenarios in the self-test | each card Scenario has a case that fails against the stub |
| 1 | A | 2 | terra:high | After 1, 2, 3, 5, 6: file, hand-out, working, eras | cases for next, done, lock, new-era pass |
| 1 | A | 3 | terra:high | After 4: checks in approve and lint | every existing name passes; the bad samples fail |
| 1 | A | 4 | terra:high | After 7, 8: rounds start at r1 | self-tests print PASS |
| 1 | A | 5 | terra:high | After 9: docs and templates, then lens review and gate | `loop-lint.ps1` and the gate pass |

Report: `.coord/reports/Loop54-item-numbering-r2.md`, in the card's report format.
