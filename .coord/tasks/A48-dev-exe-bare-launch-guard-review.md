# A48-dev-exe-bare-launch-guard-review: close review of the block on Production notes

Card: .coord/tasks/A48-dev-exe-bare-launch.md

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Work folder: `F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/fix/A48-dev-exe-bare-launch`
Branch: `fix/A48-dev-exe-bare-launch` (already checked out; never switch, merge, commit or edit product files).
Tier: High. The user asked for this block to be checked closely before the installer work starts.

## Scope
Only the card's After lines 1 to 4 (steps 1 and 2). Steps 3 and 4 are not built yet; do not report their absence.
Diff: `git diff dev...HEAD -- product tools/dev.ps1`. Gate report: none for this focused pass. Claude ran `--selftest` outside your sandbox on a Developer and a Production-marked build: both `SELFTEST PASS`.

## Attack
The card's Never line: a Developer build reads or writes the real notes folder, or signals or quits the installed copy. Look for any way in: startup order (anything before the guard: logging, instance or slot identity, pipe signals, `--quit`, `--hidden`, settings, directory creation), DATA and `location.json` handling, path comparison and link resolution, the link scan, both in-app folder changes and any other code path that writes to a folder the user picks or restarts into one, later rereads of the pointer, and failures that fall through to "allow". Also: can a Production build ever be refused or slowed (startup speed is the product's priority)?
Test strength: would each guard check fail if the line it covers were removed? Is each card scenario really covered? Judge test-only code that ships in the product (`TestJunction` starts `cmd.exe`) and the static `_start` seam.

## Already decided (do not report as findings)
- Known limits the user chose to record, not build: another spelling of the same folder (mapped drive, 8.3 short name), a hard link to a note file, a folder swapped for a link just after the check or added while a Developer build runs.
- The folder-change check may run after the open notes are saved to the current folder.
- A new unusual case outside the card goes under `## Rare cases found` with what it needs and how likely it is; it is not a finding and nothing is built for it without the user's yes.

## Do
Follow `.agents/skills/lens-review/SKILL.md`. You may build into `build/A48-dev-exe-bare-launch-review` and run `--selftest` (with `ANTINOTEPAD_DATA` set to a new temp folder) or `--design-dump` only, or add a temporary probe there on fake temp roots to prove a finding; delete that folder after. Never start the app any other way, never run `--quit`, never change files under `product/`.

## Severity
Follow [stop rules](../../docs/stop-rules.md): list every proven in-scope major and the card line it breaks. Put off-card findings under `## Pending rows`.

## Write: `.coord/reports/A48-dev-exe-bare-launch-guard.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
