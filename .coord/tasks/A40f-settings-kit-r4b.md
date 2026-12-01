# A40f-settings-kit-r4b: finish round 4 (run 1 hit the 45 minute limit)

Continuation of `.coord/tasks/A40f-settings-kit-r4.md` (read it first: parts A, B, C, Files, Done means). The first run left its edits in the working tree (`LayoutMorph.cs`, new `LookFade.cs`, `SettingsItem*.cs`, `SettingsSubItem.cs`, `SettingsEntry.cs`, `SettingsWindow.cs`, `PadWindow.Bar.cs`, `Icons.cs`, selftests) but wrote no report and left checks failing. Do not restart or redo; review the diff (`git diff`), finish, fix, verify. Same rules as r4: never switch, merge or commit; no STATUS or card edits; offline; `AVALONIA_TELEMETRY_OPTOUT=1`; build into `build/A40f-settings-kit-check` and delete it after; `--selftest` 5 minute limit; never launch AntiNotepad; Avalonia checks only through `SelfTest/Contracts.cs`. Do not touch `tools/playground/a40f-icons-lab.html`.

Role: worker. Target 25 minutes. Write `.coord/reports/A40f-settings-kit-r4.md` FIRST as soon as `--selftest` is green (change list, behavior changes, deviations, root cause of part A, not verified), then run the gate once and append its summary.

## Added decision (user, 2026-12-01)
The stack/slots toggle uses ONE icon: `ic_fluent_note_pin_20_regular`, codepoint U+E870, as `Icons.Slots` (Fluent Regular font, meaning text "Show the slotted notes"). No icon swap between views: off = default stack of notes, plain icon; on = slotted notes, accent color like the Pin button. Tooltip and accessible name: off `Show slotted notes`, on `Back to stack` (keep the shortcut label and the ` in the left pane` suffix in split view). Check the glyph name and codepoint against the font with the existing icon registry selftest (`icon-font-glyph-names`); if U+E870 is wrong for that name, use the codepoint the font actually has for that name and say so in the report. Remove `Icons.Grid` and `Icons.Stack` usages on this button; leave them defined if other code still uses them.

## Known open failure from run 1 (verify, then fix)
- `contract settings-control-sources`: direct color use in `Settings/SettingsItem.cs`; go through `Palette`, `Paint`, `SettingsPaint`; no color literals.
- Design hash last: update `SelfTest/Design.cs`, run `--selftest` again, run `tools/check-design-contract.ps1 -Write`.
- Parts A, B and C each need their selftest named in the r4 brief; check which exist and pass, add the missing ones.

## Done means
Build 0 warnings; `SELFTEST PASS`; one gate run `pwsh -NoProfile -File tools/gate.ps1 -Task A40f-settings-kit-r4 -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline` summarized (Survival reasons as on the card); report as above.
