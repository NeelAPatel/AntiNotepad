# Loop47-lean-text-r4: re-review after the r3 fixes (read-only)

Card: .coord/tasks/Loop47-lean-text.md
Work folder: F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/docs/Loop47-lean-text

## Plan
- **After:** Final read-only review after the r3 fixes (r3 report `.coord/reports/Loop47-lean-text-r3.md` said rework: 2 majors, 2 minors, since fixed). Confirm each is fixed and look only for new majors. Review of the finished item: the item template, review template and docs/loop.md lean rules against the card's Request and Plan and the user's later adjustments listed under Check and Hand test. Edit nothing except the report.
- **Must not change:** every file except the report.

## Files
- `.coord/reports/Loop47-lean-text-r4.md`

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | read the card and the r3 report | list of r3 findings and required changes printed |
| 1 | A | 2 | terra:medium | check `.coord/templates/item.md` and `.coord/templates/review.md` against that list | each required item found or flagged |
| 1 | A | 3 | terra:medium | check `docs/loop.md` lean rules for conflicts, lost meaning, wrong numbers or links | each rule checked |
| 1 | A | 4 | terra:medium | write the report with majors and minors and a verdict | report ends with one VERDICT line |

## For Codex
Role: terra, a fresh read-only reviewer. Post [STEP n START] before and [STEP n DONE] after each step, each as its own short text update. Severity: major only if it breaks a Plan line or a written failure rule, acts without the user, or loses data; everything else is minor, listed not fixed. Known and out of scope: `docs/loop-sessions.md` still has the old second-chat rule (pending row); the `## Steps` heading cannot be renamed because scripts parse it; `docs/loop.md` is over its 8 KB budget (lint warns only). Report `.coord/reports/Loop47-lean-text-r4.md`: findings, then one line `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
