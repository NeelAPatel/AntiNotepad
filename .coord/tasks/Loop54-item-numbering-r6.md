# Loop54-item-numbering-r6: lint fails on a working item that is already done

Card: .coord/tasks/Loop54-item-numbering.md

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop54-item-numbering
Tier: Medium, same as the card
Role: terra, because this is a build with offline tests

## Why this round
`.coord/directors.json` now has `eras.<era>.<prefix>.working`, a list of full item names being worked on now.
`tools/item-id.ps1 done <name>` removes a name when its item merges. This run adds the safety net in
`tools/loop-lint.ps1` only: lint must fail when a name is still listed as working after it was archived as done.

## Change to the plan
None.

## Files
- `tools/loop-lint.ps1`

## Change
After the existing `Test-Directors` block in `tools/loop-lint.ps1` (it reads `$directors` with `ConvertFrom-Json`),
collect every string in `$directors.eras.<era>.<prefix>.working` over all eras and prefixes (the `eras` key may be
missing: then do nothing). Read `$Root/.coord/status-archive.md` if it exists. A name is archived as done when one line
of that file contains the name followed later on the same line by the word `done` (as `**done**` or a table cell
`done`). For each such name call the file's existing `Write-Problem` with path `.coord/directors.json`, line number 1,
rule `working-archived` and the name as the line text, so the usual problem count and exit code apply.

Do not change anything else in the file, and do not edit `.coord/directors.json` or the archive.

## Done means
- `pwsh -NoProfile -File tools/loop-lint.ps1` passes on this folder as it is (the only working name is
  `Loop54-item-numbering`, which is not archived).
- Run it against a throwaway copy of the folder's files `tools/`, `docs/`, `.coord/templates`, `.claude`, `AGENTS.md`,
  `.coord/directors.json` and `.coord/status-archive.md` (under the system temp folder; remove it afterwards) after
  adding the name `Loop13-drop-chat-titles` to a `working` list in the copy's `directors.json`: lint must fail with
  `working-archived`. Show both outputs in the report.
- Nothing else in the repo changed.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | `working-archived` rule in `loop-lint.ps1` | both runs behave as stated |

Report: `.coord/reports/Loop54-item-numbering-r6.md`: Summary; the change as `file:lines`; the two lint outputs.
