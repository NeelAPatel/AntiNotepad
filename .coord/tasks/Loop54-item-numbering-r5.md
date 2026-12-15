# Loop54-item-numbering-r5: approve refuses a bad item name

Card: .coord/tasks/Loop54-item-numbering.md

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop54-item-numbering
Tier: Medium, same as the card
Role: terra, because this is a build with offline tests

## Why this round
`tools/item-id.ps1 check <name>` exists and works (exit 0, or exit 1 with a reason on stderr). This run wires it into
`tools/approve.ps1` and nothing else. Other scripts belong to later runs.

## Change to the plan
None.

## Files
- `tools/approve.ps1`

## Change
In the `try` block at the bottom of `tools/approve.ps1`, right after the existing `invalid task name` pattern check
(the line that tests `$Task -cnotmatch '^[A-Z][A-Za-z0-9]*(-[a-z0-9]+)+$'`) and before `-Launch` is handled, run:

`pwsh -NoProfile -File (Join-Path $PSScriptRoot 'item-id.ps1') check $Task`

Capture its output (both streams). If the exit code is not 0, `throw "item name refused: <its output, trimmed>"`.
Do not pass `-Root`. Do not run it in `-ParserSelfTest` mode (that branch exits earlier; leave it as it is).
Do not change anything else in the file.

## Done means
- `pwsh -NoProfile -File tools/approve.ps1 -ParserSelfTest` still prints `APPROVE PARSER SELFTEST PASS`.
- `pwsh -NoProfile -File tools/approve.ps1 -Task A99-never-issued -Check` fails with `item name refused` and a reason.
- `pwsh -NoProfile -File tools/approve.ps1 -Task Loop54-item-numbering -Check` is not refused for its name. (It may fail
  later for another reason in the main checkout; that is fine. Say which.)
- Nothing else in the repo changed.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | call `item-id.ps1 check` from `approve.ps1` | the three commands above behave as stated |

Report: `.coord/reports/Loop54-item-numbering-r5.md`: Summary; the change as `file:lines`; output of the three commands.
