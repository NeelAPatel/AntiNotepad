# A39c-settings-split-b1

## 1 Summary
Characterization checks added; no product code moved or changed. The standalone build and selftest pass and the offline gate reports PASS. The requested standalone formatter could not connect to its build-host named pipe in the sandbox.

## 2 Existing coverage found
- `Controls.Settings.Window.cs:27` checks every section's library controls, search and navigation; `:164` checks picture selection, morph and focus restoration.
- `UI.cs:507` covers reset-all and undo, plus single-reset undo; `UI.cs:553` covers focus identity and fallback.
- `Notes.cs:142` and `:367` cover NotesSession move and next-start folder decisions; `UI.cs` also checks shortcut map routing and defaults.

## 3 Checks added
- `SelfTest/Settings.Pages.cs:14` | Nine visible sidebar labels in order and first-child headings for corresponding section IDs.
- `SelfTest/Shortcuts.cs:11` | Blocked, override, default and empty saves; another save clears single-reset undo; transfer save clears the old owner.
- `SelfTest/Notes.cs:453` | Host save before move; nested and indexed targets refused with an error; successful move and message; unavailable location writes next-start pointer only.
- `SelfTest/Contracts.cs:392` | Registers the three Avalonia checks in the contract runner.

## 4 Gaps you could not cover and why
- Picker cancel and same-folder selection require the picker and remain hand tests as instructed.
- The conflict dialog cannot be driven through the unopened headless owner here. The conflict request, displayed owner name, and accepting the dialog are not tested; the transfer save is invoked directly and does not prove the confirmation path.

## 5 Checks run
- `dotnet format whitespace --include` for all four changed files: attempted twice, failed with named-pipe `UnauthorizedAccessException`; gate Format reported PASS for four files.
- Offline build to `build/A39c-settings-split-check`: PASS, 0 warnings, 0 errors; folder deleted.
- `--selftest`: SELFTEST PASS (107 pass, 1 manual, 1 deferred).
- `pwsh -NoProfile -File tools/gate.ps1 -Task A39c-settings-split -Offline`: GATE PASS, including Format and Scope.
