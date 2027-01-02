# A46d-old-notes-check-r1: a cleared shortcut must not come back

Card: .coord/tasks/A46d-old-notes-check.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\A46d-old-notes-check

Role: terra (Terra medium), a two-line test fix. You are the approved run: do not check or switch models. Write the change
now; do not end your turn before the steps pass, or name the exact command or line that blocks you.

Why this round: review major 1 (`.coord/reports/A46d-old-notes-check.review.md`), cause `code`, card After 3
("a cleared one has no key"). In `product/AntiNotepad/SelfTest/UpgradeV080.cs` the check
`map.GetLabel("new-note") != ""` also passes when the `new-note` definition is renamed, and then Ctrl+N comes back.

## Fix
Find the definition by its hand-written action (`ShortcutAction.NewNote`), require its `Id` to be `new-note`, require no
label for it, and require that Ctrl+N does not route to `NewNote`. Name `ShortcutOverrides.new-note` in the failure.
Nothing else.

## Prove it
- First, before the fix: rename the id `new-note` to `new-note-renamed` in `UI/Shortcuts.cs`, build and selftest; record
  that `upgrade-v080` still prints PASS. Then fix and run again: it must print `upgrade-v080 FAIL` naming it. Restore the
  exact original line and run once more: PASS.
- Build: `$env:AVALONIA_TELEMETRY_OPTOUT='1'; dotnet build product/AntiNotepad -c Debug -o build/A46d-old-notes-check-r1-check`.
  Selftest: set `ANTINOTEPAD_DATA` to a new temp folder, run the built `AntiNotepad.exe --selftest`, one at a time.
- Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A46d-old-notes-check-r1 -Offline`. Delete the build folder.
- Report `.coord/reports/A46d-old-notes-check-r1.md`: Summary; Change list; Behavior changes; Plan deviations; Checks run.

Load rule: no load or stress runs and no loops you start. `Store.Save`, one `--selftest` at a time and the gate are
allowed. Never run `--quit`, no git.

## Files
- `product/AntiNotepad/SelfTest/UpgradeV080.cs`

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 3: cleared shortcut fix | the rename plant prints `upgrade-v080 FAIL`; restored prints PASS |
