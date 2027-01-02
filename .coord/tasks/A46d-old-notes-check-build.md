# A46d-old-notes-check: build the v0.8.0 upgrade check

Card: .coord/tasks/A46d-old-notes-check.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\A46d-old-notes-check

Role: worker (Terra High), because the Terra medium build stopped without building. You are that run: do not check or
switch models. The job is to write the code now. Read the card's Plan and `product/AntiNotepad/SelfTest/Upgrade.cs`, then write.
Packages are already restored. Do not end your turn before step 3 passes; if something truly blocks you, name the exact
command or line that blocks it.

Load rule: no load or stress runs and no loops you start. The app's own `Store.Save`, one `--selftest` at a time and the
gate are normal and allowed. Never open AntiNotepad's window yourself, never run `--quit`, no git.

## Build this
1. `product/AntiNotepad/SelfTest/UpgradeV080.Sample.cs` (`partial class SelfTest`): the made-up v0.8.0 sample.
   - `index.json` text shaped like `Store` writes it (`Model/Store.cs`), dates with a time-zone offset; Trash `Deleted`
     filled in at run time with yesterday.
   - 3 stack notes (multi-line, non-ASCII, CRLF written as `\r\n` escapes, one list, one math), slots 2 and 5 filled and
     7 empty, 2 Trash notes, non-zero `Current` and `ViewSlot`.
   - All 64 properties of `Model/Settings.cs`, each non-default and non-empty, using values the loader keeps unchanged.
     `Swipe` has one choice: store `"other"`.
   - Shortcut overrides: `help` changed, one cleared, one number family (`open-slot` or `keep-slot`), one Search-only
     (`grid` or `trash`), each key accepted by `ShortcutMap.BlockedReason` (`UI/Shortcuts.cs`). Beside them, write the
     expected scope and `ShortcutAction` of each by hand.
2. `product/AntiNotepad/SelfTest/UpgradeV080.cs`: the check `UpgradeV080Checks(out string report)`.
   - Capture expected values from the untouched sample first. Write the sample into a new temp folder, `Store.Load`,
     compare, read each non-empty note's `Text` and set `Dirty = true` (never assign `Text`), `Save()` must return true,
     compare `index.json` and the note files, load a new `Store`, compare again.
   - Compare: every value in the sample exists under the same name with equal value, order and count; extra new
     settings are ignored; dates compare as instants. Failures name the path (`Settings.Tint: missing`); a load error
     shows `Store.LastError`.
   - Custom shortcuts: build `UI.ShortcutMap` from the loaded settings; `TryGet` must route each key to the written scope
     and action (digits 1 to 9 for a family); a cleared one has no label.
   - One method, `ApplyDeliberateChanges`, empty today, with a comment: a later intended format change is recorded there
     with date and reason; the sample is never edited.
   - Built-in failing cases, changing only the throwaway files: a missing note body, a changed setting, a removed
     setting. Each must fail and name it.
   - Print `upgrade-v080 PASS` or `upgrade-v080 FAIL <what>`.
3. `product/AntiNotepad/SelfTest/Contracts.cs`: one row `upgrade-v080` beside `upgrade-v072`, item `A46d-old-notes-check`.
4. `docs/testing.md`: a short section: make a new sample at each release, and how.

## Prove it
- Build: `$env:AVALONIA_TELEMETRY_OPTOUT='1'; dotnet build product/AntiNotepad -c Debug -o build/A46d-old-notes-check-check`
  (0 warnings).
- Selftest: `$env:ANTINOTEPAD_DATA=` a new temp folder, then `build/A46d-old-notes-check-check/AntiNotepad.exe --selftest`.
- Plants, one at a time, rebuild and selftest each, then restore the exact original line:
  `[System.Text.Json.Serialization.JsonPropertyName("TintRenamed")]` on `Settings.Tint`; shortcut id `help` renamed in
  `UI/Shortcuts.cs`. Each must print `upgrade-v080 FAIL` naming it. Put both FAIL lines in the report.
- Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A46d-old-notes-check -Offline`. Delete the build folder.
- Report: overwrite `.coord/reports/A46d-old-notes-check.md` with 1 Summary; 2 Change list; 3 Behavior changes; 4
  Out-of-scope files; 5 Plan deviations; 6 Contracts; 7 Lens review; 8 Checks run; 9 Hand checks for the user.

## Files
- `product/AntiNotepad/SelfTest/UpgradeV080.cs`
- `product/AntiNotepad/SelfTest/UpgradeV080.Sample.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `docs/testing.md`

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | After 1, 2, 3, 4, 5, 6: sample, check, contract row | `--selftest` prints `upgrade-v080 PASS` |
| 1 | A | 2 | terra:high | Scenarios 2, 3: plants, revert | each plant prints `upgrade-v080 FAIL` naming it |
| 1 | A | 3 | terra:high | After 7: testing page | gate passes |
