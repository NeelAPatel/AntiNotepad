# A45-release-e2e test report (version 0.8.0)

Verdicts: **pass** = an automated check ran and passed; **fail**; **not checked** = nothing ran it. Reading code is not a pass.

## Release checks
| Check | Result | What it covers |
|---|---|---|
| Full gate (Debug build, selftest, seam, design tokens, design contract, format, scope, size) | pass | branch tip after the hand-walk fixes and tidy-up; loop lint skipped (no loop files changed) |
| Selftest contract rows | pass | 123 rows: 121 pass, 1 manual, 1 deferred |
| 0.7.2 notes and settings load (new) | pass | temp folders, default place and pointer file; stack, slot and trashed notes and settings; each of four losses detected |
| Release package + unzipped app selftest | pass | local dry run, 2026-12-12 |
| Zip checksum | pass | against SHA256SUMS.txt |
| Codex code review (Terra high) | pass | accept; 1 minor, fixed in the release notes. Re-review of the two hand-walk fixes: accept, no findings |
| Show/hide speed | pass by hand, not measured | hand step 1; hot files unchanged since the last measured run (28.4 ms median) |
| Copy of real notes | pass | hand step 4 |
| Antipad-only data | not checked | import was removed on the user's word; noted in the release notes |

## Feature areas
The selftest passing covers parts of these; no feature is proven end to end. These rows do not block the release (user, 2026-12-11).

| Area | Features | Partly tested | No test | Not audited | End-to-end |
|---|---|---|---|---|---|
| Top App Bar | 10 | 3 | 1 | 6 | not checked |
| Bottom App Bar | 3 | 3 | 0 | 0 | not checked |
| Pill Bar | 4 | 3 | 0 | 1 | not checked |
| Editor - Edits | 11 | 6 | 0 | 5 | not checked |
| Editor Movement | 5 | 2 | 1 | 2 | not checked |
| Editor - Keyword toggles | 10 | 9 | 1 | 0 | not checked |
| Editor - Commands | 25 | 9 | 0 | 16 | not checked |
| System (windowing) | 7 | 5 | 2 | 0 | not checked |
| Settings - Theme | 7 | 2 | 5 | 0 | not checked |
| Settings - UI | 8 | 6 | 2 | 0 | not checked |
| Settings - Editor | 7 | 1 | 5 | 1 | not checked |
| Settings - Feel | 3 | 1 | 2 | 0 | not checked |
| Settings - System | 6 | 2 | 4 | 0 | not checked |
| Settings - Shortcuts | 1 | 1 | 0 | 0 | not checked |
| Settings - Storage | 4 | 3 | 0 | 1 | not checked |
| Settings - About | 3 | 1 | 0 | 2 | not checked |
| Misc and experimental | 3 | 0 | 1 | 2 | not checked |
| **Total** | 117 | 57 | 24 | 36 | |

## UI, UX and motion rules
From the 2026-12-10 code reading of the design guides and contract (`A45-release-e2e-audit.md`), dev `8ab7de08`.

| Rule group | Result |
|---|---|
| Automated: design tokens, design contract, contrast checks in the selftest | pass |
| Editor insets, default Amber colors, top backdrop, selection tint (read in source) | not checked (source agrees) |
| All other rows: spacing, targets, type, corners, icons, focus, wording, motion, custom controls, shared-control ground rules, intent library | not checked |
| Proven violations | none |

## UI library (all files read)
No major. Minor, not blocking:
- With Reduce motion on, some hover and selection fades still play (toast buttons, list check mark, row highlight, menus, tabs, Settings rows).
- Some toggles and choices do not tell screen readers whether they are selected; a few field names are generic.
- Two places build their own control instead of the library's (shortcut-conflict window, slot and dev chips).
- Progress indicators keep moving with Reduce motion, which the ground rules allow; they stay still if re-attached (developer preview only).

## Fails
Found on the hand walk, fixed and retested: Settings sidebar highlight stuck after a drag; right-click did not reopen the editor menu.

Open, not blocking: fast swipe skips the slide at either end of the list (same code as 0.7.2); developer preview number field stretched.

## Hand walk (release bar)
| # | Step | Result |
|---|---|---|
| 1 | Show and hide with the hotkey several times: as fast as your installed copy | pass (wish: show/hide animation) |
| 2 | Type a few lines; wait a second; hide and show: text is there | pass |
| 3 | Quit from the tray, start again: edits are there | pass |
| 4 | Open a copy of your real notes: all notes and slots appear complete | pass |
| 5 | Move between notes (keys, swipe or wheel), open a slot, turn Split on and off | issue: slide skipped at either end of the list (same code as 0.7.2) |
| 6 | Open Settings and click through every page | pass (sidebar highlight fixed and retested) |
| 7 | Use the refreshed controls: a toggle, a segmented choice, a dropdown, a slider, a number field | pass (developer preview number field stretched) |
| 8 | Search, open a result, delete a note and undo, open Trash | pass |
| 9 | Right-click menu and F1 help open and close cleanly | pass (menu reopen fixed and retested) |
| 10 | Turn Reduce motion on: show/hide, Settings and menus still work | pass |
