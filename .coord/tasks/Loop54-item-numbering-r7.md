# Loop54-item-numbering-r7: the gate treats -r1 as a rework round

Card: .coord/tasks/Loop54-item-numbering.md

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop54-item-numbering
Tier: Medium, same as the card
Role: terra, because this is a build with offline tests

## Why this round
Fix rounds are now named `-r1`, `-r2`, `-r3` (before: `-r2` was the first fix). `tools/gate.ps1` decides a task name
is a rework round at about line 466: `$isReworkRound = $roundMatch.Success -and ... -and $roundNumber -ge 2`. A task
named `<item>-r1` must now count as rework too, so its scope check reads the round brief's Files. This run changes the
gate only. The launch preview script is a later run.

## Change to the plan
None.

## Files
- `tools/gate.ps1`

## Change
Change that threshold from `-ge 2` to `-ge 1`. Then look in `tools/gate.ps1` and its self-test for any fixture or
comment that names `-r2` as the first rework round; where one exists, make it `-r1` and keep a case for `-r2`. Do not
touch anything else. If the self-test or a fixture cannot show the new behavior, say so in the report.

## Done means
- `pwsh -NoProfile -File tools/gate.ps1 -SelfTest` (or the gate's own self-test switch; find it) still passes.
- A short proof that `-r1` takes the rework path: name the check or fixture that exercises it and its output.
- Nothing else in the repo changed.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | `-r1` counts as rework in `gate.ps1` | the self-test passes and shows the `-r1` path |

Report: `.coord/reports/Loop54-item-numbering-r7.md`: Summary; the change as `file:lines`; the self-test output.
