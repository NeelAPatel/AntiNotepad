# A39c-settings-split-b6: FocusRestore, window under 600 lines, cleanup

Final build round of `A39c-settings-split`. Read the item card `.coord/tasks/A39c-settings-split.md` first. Rounds 1-5 are committed: nine pages in `Pages/`, `Model/Shortcuts/ShortcutBindings.cs`, `Model/Notes/NotesFolderWorkflow.cs`. `UI/Settings/SettingsWindow.cs` is 753 lines; the item is done only when it is 600 or fewer and its `tools/size-exceptions.tsv` line is gone.

Role: terra (`docs/agents.md`), because it moves code across several files, updates reflection selftests and docs. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, `.claude/rules/coding.md`, all of `UI/Settings/*.cs` (not `Pages/`), `SelfTest/Notes.cs` (the pure workflow checks), the b5 report's "Design review" section.

## Steps
1. **`UI/Settings/FocusRestore.cs`**: a static class `FocusRestore` holding the pure focus helpers now on the window: `FocusIdentity` (record struct), `IdentifyFocus`, `FocusTarget`, `StableFocusName`. Bodies as is. The window keeps `CaptureFocus`, `PageControls` and `RebuildWithFocus` (they touch window state) and calls `FocusRestore`. Update callers: `SelfTest/Controls.Settings.Window.cs`, `SelfTest/UI.cs` (about 553), `SelfTest/Motion.Teardown.cs` (about 229), and any page or context use. Same meaning.
2. **Two more partial files of `SettingsWindow`**, content moved as is, same member order inside each, no logic change (the window already splits this way: `SettingsWindow.Parts.cs`):
   - `UI/Settings/SettingsWindow.Shortcuts.cs`: `ApplyShortcut`, `SaveShortcut`, `ResetShortcut`, `ResetAllShortcuts`, `UndoShortcutReset`, `ConfirmShortcutTake`.
   - `UI/Settings/SettingsWindow.Notes.cs`: `ChooseNotesFolder`, `MoveNotes`, `UseFolder`, `OpenNotesFolder`, `OpenFolder`.
   Fields stay in `SettingsWindow.cs`. If the window is still over 600 after steps 1-2, also move the search members (`SearchEntries`, `ShowResults`, `BuildSearchResults`) into `SettingsWindow.Search.cs` the same way.
3. **Size line**: when `SettingsWindow.cs` is 600 or fewer, delete its `tools/size-exceptions.tsv` line; every new file must be under 600 with no line. Regenerate `docs/design-contract.md` with `pwsh -NoProfile -File tools/check-design-contract.ps1 -Write`. Move `tools/design-exceptions.tsv` rows that named moved literals to the new files (same counts and reasons).
4. **Design review nits (b5)**: drop the unused `INotesFolderPort.DataFolder` (interface, `NotesFolderPort`, the test fake); in the pure notes checks, call `Choose` and `ChooseFailed` before `Cancel()` so the Cancel check can fail; assert `RestartPending` is unchanged by a move (run a use-success step before one move check).
5. **Tidy, changed files of this item only** (`git diff --name-only feb5c2db`): the file's header comment comes first, then `using` lines (some files now have a `using` above the header comment: `UI/Settings/SettingsWindow.cs`, `UI/PadWindow.Keys.cs`, several `SelfTest/*.cs`); put the moved `using` in sorted order with the others. No other style edits.
6. **Docs**: `docs/architecture.md` (the `UI/` row names `UI/Settings/` with its pages, parts and registry; `Model/` row names `Model/Shortcuts/` and `Model/Notes/`; the "add a setting" step points to the right page file and says a new page is one `ISettingsPage` registered in `SettingsPages`) and `docs/feature-register.md` (every `UI/SettingsWindow.cs` path becomes the page file that now holds that control, for example `UI/Settings/Pages/ThemePage.cs`; shortcut editor names `Model/Shortcuts/ShortcutBindings.cs` too). Paths and names only; keep each row's other cells.

## Constraints
- No behavior change. Only files in the card's `## Files` may change; new files exactly as named.
- `dotnet format whitespace --include <each changed file>`; if blocked, say so.
- Build into `build/A39c-settings-split-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`, delete the folder. Design snapshot hash must stay `614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf`. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A39c-settings-split -Offline`, with no Size warning.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or any card. Offline only.

Done means: `FocusRestore.cs` and the partial files exist; `SettingsWindow.cs` is 600 lines or fewer and has no size-exceptions line; the three nits are fixed; docs paths are current; build 0 warnings; `SELFTEST PASS`; design hash unchanged; gate passes with no Size warning.

Report `.coord/reports/A39c-settings-split-b6.md`, short: 1 Summary; 2 Change list (`file | lines | what`); 3 Behavior changes ("None" only if true); 4 Line counts of every `UI/Settings/*.cs` file; 5 Docs rows changed; 6 Checks run.
