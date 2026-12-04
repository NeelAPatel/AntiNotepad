# A39c-settings-split-b3d: System, Shortcuts and Storage pages into their own files (part 3 of 3b)

Build round 3d of `A39c-settings-split`. Read the item card `.coord/tasks/A39c-settings-split.md` first ("Target tree", the build note, Files). Round 3a is committed: `ISettingsPage`, `SettingsPages` (registry), `SettingsContext` (a forwarding front over the window), `Pages/AboutPage.cs` and `Pages/ExperimentalPage.cs`. Follow exactly how `AboutPage` is written.

Role: terra (`docs/agents.md`), because this is a large mechanical move across many new files with reflection-based selftests. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, `.claude/rules/coding.md`, all of `UI/Settings/` before editing.

## This run: scope (smaller than the full list below)
Rounds 3b and 3c are committed: Theme, UI, Editor, Feel, About and Experimental live in `Pages/`, parts in `Parts/`; copy their pattern exactly. Do only: step 1 for **`SystemPage`, `ShortcutsPage` and `StoragePage`** (page-only helpers such as `OpenAtName`, `Store`, `HotkeyControl`, `ShortcutControl`, `ShortcutResetControl`, `InlineNote`, `RecoveredFileCount` move with their page), plus steps 5 and 6. Per step 2, the shortcut decision methods with their undo fields and the notes-folder methods with their fields stay on the window and are reached through `SettingsContext`; the round-1 checks in `SelfTest/Shortcuts.cs` and `SelfTest/Notes.cs` must keep reflecting on the window unchanged. After this run no `Adapter` is left: delete the class.

## Full list (later runs use the rest)
1. Move each remaining page body out of `SettingsWindow` into its own file, as a class implementing `ISettingsPage` like `AboutPage`: `Pages/ThemePage.cs`, `UiPage.cs`, `EditorPage.cs`, `FeelPage.cs`, `SystemPage.cs`, `ShortcutsPage.cs`, `StoragePage.cs`. Page-only helpers move with their page (for example `MaterialHint`, `TuningRows`, `ScrollName`, `ScrollHint`, `OpenAtName`, `Label`, `Num`, `Closest`, `HotkeyControl`, `InlineNote`, `RecoveredFileCount`). Replace the `Adapter` entries in `SettingsPages.Create` with the real page types; delete `Adapter` when none is left.
2. **Leave on the window, exposed through `SettingsContext`:** the shortcut decision methods and their undo state (`ApplyShortcut`, `SaveShortcut`, `ResetShortcut`, `ResetAllShortcuts`, `UndoShortcutReset`, `ClearShortcutUndo`, `ConfirmShortcutTake`, the `_shortcut*` fields) and the notes-folder methods and state (`ChooseNotesFolder`, `MoveNotes`, `UseFolder`, `OpenNotesFolder`, `OpenFolder`, `SamePath`, `IsSameOrNestedPath`, the `_notes*` and `_pendingNotesFolder` fields). Rounds 4 and 5 extract those to `Model/`. Also leave all search, morph, look fade, focus and builder code on the window.
3. Parts, out of `SettingsWindow.Parts.cs` into static classes that take what they need as parameters (palette, ink, or `SettingsContext`):
   - `Parts/ThemePickers.cs`: `PaletteChips`, `AccentDots`.
   - `Parts/SettingsPictures.cs`: `CaretPicture`, `MaterialPicture`, `PatternSwatch`, `ScreenPicture`.
   - `Parts/SettingsIcons.cs`: `Fl`, `Drawn`, `DrawnIcon`, `ModeIcon`, `ScaleIcon`, `ToolbarIcon`, `IndentIcon`, `CursorIcon`.
   What stays in `SettingsWindow.Parts.cs` (segment helpers, thin control wrappers, `Heading`, `Group`) stays.
4. **If something is entangled, leave it on the window and expose it through the context. Do not stop.** List each such case in the report.
5. Selftests and rules: update reflection names and `typeof(...)` targets that moved (`SelfTest/UI.cs`, `Design.cs`, `Controls.Settings.Window.cs`, `Controls.Toggles.cs`, `Settings.Pages.cs`, `Shortcuts.cs`, `Notes.cs`, `Contracts.cs`); same meaning, no weaker assertions. `SelfTest/Layers.cs`: the settings-setter allowance lists each page type and part type that sets settings, exactly; never widen to all of UI. Path tables: move the `tools/design-exceptions.tsv` rows that named moved literals to the new files (same counts and reasons, split per file as needed), then `pwsh -NoProfile -File tools/check-design-contract.ps1 -Write`.
6. If `SettingsWindow.cs` drops to 600 lines or fewer, delete its `tools/size-exceptions.tsv` line; otherwise update the line's number to the new count and say how many lines are left and what they are.

## Constraints
- No behavior change. Bodies move content-identical apart from receiver edits (`_p` to `context.P`, `Set(...)` to `context.Set(...)`). Same order, rows, search, preview reuse, morph, focus.
- Only files in the card's `## Files` may change; new files exactly as named.
- `dotnet format whitespace --include <each changed file>`; if blocked, say so.
- Build into `build/A39c-settings-split-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`. Design snapshot hash must stay `614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf`; if it changes, stop and report why. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A39c-settings-split -Offline`.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or any card. Offline only.

Done means (this run): all nine page files exist; `SettingsPages.Create` lists the nine real types in today's order and `Adapter` is gone; build 0 warnings; `SELFTEST PASS`; design hash unchanged; gate passes.

Report `.coord/reports/A39c-settings-split-b3d.md`, short: 1 Summary; 2 Change list (`file | lines | what`); 3 Behavior changes ("None" only if true); 4 Left on the window and why; 5 `SettingsWindow.cs` line count and size-line action; 6 Checks run.
