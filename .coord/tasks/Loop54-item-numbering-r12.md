# Loop54-item-numbering-r12: lint checks item names

Card: .coord/tasks/Loop54-item-numbering.md

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop54-item-numbering
Tier: Medium, same as the card
Role: terra, because this is a build with offline tests

## Why this round
Plan version 2, After 7: `loop-lint.ps1` refuses a bad item name in STATUS rows and `working` lists. Only approve checks
names today.

## Change to the plan
None.

## Files
- `tools/loop-lint.ps1`

## Change
When `.coord/directors.json` under the lint `-Root` has `eras`, run
`tools/item-id.ps1 check <name> -Root <lint root>` (the script next to loop-lint.ps1) on:
- every `working` name in `eras`;
- the first cell of each table row in `.coord/STATUS.md` (if the file exists) that starts with an item ID, after any
  `&nbsp;` indent: `(E<n>:)?(Loop|A|D|T|L)<digits>`. Skip other rows (headers, `idea:` rows). Take the name up to the
  first space or `|`.
Each name once. On refusal report it with the existing `Write-Problem`, rule `item-name`, with the file, line and the
checker's reason. `check` allows `-Root` on the main checkout. No other lint behavior changes.

## Done means
- `pwsh -NoProfile -File tools/loop-lint.ps1` prints `LOOP-LINT: PASS`.
- On a temp copy of this folder's `.coord`, `tools` and `docs` (and whatever else lint needs), a STATUS row `A99-x` makes
  lint report `item-name` and FAIL, and a row `A47-ui-logic-split` does not. Show both outputs; delete the copy.
- Nothing else changed.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | the lint name check | lint passes and the bad row fails |

Report: `.coord/reports/Loop54-item-numbering-r12.md`, short: Summary; Change list; Checks run.
