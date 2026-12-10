# Loop51a-plan-quality-r4: the After block ends only at a real label

Card: .coord/tasks/Loop51a-plan-quality.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop51a-plan-quality

Rework round. Read the card first (After 6, Scenarios). Read-only git is fine; never commit. Offline only.

Tier: Medium
Role: terra at high effort, because the cause is in the code (step-up rule).

## Why this round
`.coord/reports/Loop51a-plan-quality-r3.review.md` finding 1: `-Check` ends the After block at any dash followed by `**`, so an indented `- **Unnumbered**` line and everything after it is never checked. User, 2026-12-10: "One more fix".

## Change to the plan
None. In `-Check`, the After block ends only at a label at column 0 (`- **Name:**` or `- **Name**:`, as the item template and real cards write it) or a `## ` heading; every other line inside it must be blank or a numbered `- N.` line. Normal approval behaves exactly as on dev.

## Files
- `tools/approve.ps1`

## Done means
- Parser selftest has cases, the first shown failing: an indented bold bullet; a column-0 bold bullet with no colon; each refused. The next real label still ends the block.
- `pwsh -NoProfile -File tools/approve.ps1 -Task Loop51a-plan-quality -Check` passes and changes nothing.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop51a-plan-quality-r4 -Offline` passes.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | Failing cases, then the block end | parser selftest passes |

Report: `.coord/reports/Loop51a-plan-quality-r4.md`, short: Summary; change list; behavior changes; out-of-scope files; plan deviations; checks run.
