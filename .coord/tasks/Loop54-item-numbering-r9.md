# Loop54-item-numbering-r9: templates and stop rules say the new numbering

Card: .coord/tasks/Loop54-item-numbering.md

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop54-item-numbering
Tier: Medium, same as the card
Role: terra, because this is a build with offline tests

## Why this round
Fix rounds are now named `-r1`, `-r2`, `-r3`, whole numbers only; the first fix is `-r1`; the third needs the card line
`Rounds raised (...)`. A director gets an item's number from `tools/item-id.ps1 next` before starting its sub-chat.
Three text files must say so. Text only; no script changes.

## Change to the plan
None.

## Files
- `.coord/templates/round.md`
- `.coord/templates/subchat.md`
- `docs/stop-rules.md`

## Change
Add each line below. Keep every other line exactly as it is. No new headings.
1. `.coord/templates/round.md`: add this as a new line directly under the line `Card: .coord/tasks/<ID-slug>.md`:
   `Round name: the first fix is `-r1`, then `-r2`; whole numbers only, no dots; never reuse an existing round name. A third fix (`-r3`) needs the card's `Rounds raised` line.`
2. `.coord/templates/subchat.md`: directly under the line `ID: <ID-slug>` add:
   `ID source: a director ran `pwsh -NoProfile -File tools/item-id.ps1 next <prefix> <slug> -Said "<the user's words>"`; never pick a number yourself.`
3. `docs/stop-rules.md`: in the second paragraph, change the sentence
   `Every fix, including a text fix, gets an `-rN` name and a separate review report.` to
   `Every fix, including a text fix, gets the next whole `-rN` name (the first is `-r1`; no dots) and a separate review report.`

## Done means
- `pwsh -NoProfile -File tools/loop-lint.ps1` still prints `LOOP-LINT: PASS`. Show its last lines.
- `git diff` shows exactly three added or changed places, one per file. Show the diff.
- Nothing else in the repo changed.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | the three text edits | lint passes and the diff has three places |

Report: `.coord/reports/Loop54-item-numbering-r9.md`: Summary; the diff; the lint output.
