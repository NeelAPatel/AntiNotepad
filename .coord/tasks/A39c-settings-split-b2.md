# A39c-settings-split-b2: move the Settings files into UI/Settings (pure move)

Build round 2 of `A39c-settings-split`. Read the item card `.coord/tasks/A39c-settings-split.md` first ("Target tree", Files). Round 1 added characterization checks (`SelfTest/Settings.Pages.cs`, `SelfTest/Shortcuts.cs`, the Settings part of `SelfTest/Notes.cs`); they must keep passing unchanged in meaning.

Role: terra (`docs/agents.md`), because a namespace move touches callers, selftests and layer rules across several files. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, `.claude/rules/coding.md` ("Folders and namespaces" and the pure-move rule) before editing.

## Before editing
Build and run `--selftest` once on the untouched tree and keep its output in `build/A39c-b2-baseline.txt` (delete it at the end); this is the pure-move baseline.

## Do exactly this (pure move, no logic change)
1. Move these four files, content unchanged except the namespace line and `using` lines:
   - `product/AntiNotepad/UI/SettingsWindow.cs` → `product/AntiNotepad/UI/Settings/SettingsWindow.cs`
   - `product/AntiNotepad/UI/SettingsWindow.Parts.cs` → `product/AntiNotepad/UI/Settings/SettingsWindow.Parts.cs`
   - `product/AntiNotepad/UI/SettingsWindow.Experimental.cs` → `product/AntiNotepad/UI/Settings/SettingsWindow.Experimental.cs`
   - `product/AntiNotepad/UI/SettingsEntry.cs` → `product/AntiNotepad/UI/Settings/SettingsEntry.cs`
2. Namespace becomes `AntiNotepad.UI.Settings` (the folder rule). Watch the name clash: inside `AntiNotepad.UI`, a bare `Settings` now means the namespace, not `AntiNotepad.Model.Settings`. Fix each break with `Model.Settings` where the code means the settings record (some files already do, for example `UI/PadWindow.Keys.cs:322`), in the moved files too; known sites outside them: `UI/MotionPreview.cs` (93, 105, 205), `UI/PadMenu.cs` (20, 28), `UI/Shortcuts.cs` (78, 83, 86, 215). These qualifications are the only allowed edits besides namespace and `using` lines. Do not rename any type.
3. Fix callers: `UI/PadWindow.cs`, `UI/PadWindow.Keys.cs` and the selftests that name `SettingsWindow` or `SettingsEntry` (`SelfTest/UI.cs`, `Design.cs`, `Contracts.cs`, `Layers.cs`, `Notes.cs`, `Settings.Pages.cs`, `Shortcuts.cs`, `Controls.Settings.Rail.cs`, `Controls.Settings.Window.cs`, `Controls.Toggles.cs`, `Motion.Teardown.cs`): `using` lines or qualified names only.
4. `SelfTest/Layers.cs`: keep every rule meaning the same for the new namespace (the `SettingsWindow` to `PadWindow` rule and the settings-setter allowance at about line 182). The UI layer rules must still cover `AntiNotepad.UI.Settings`.
5. Path tables: in `tools/size-exceptions.tsv` and `tools/design-exceptions.tsv` change the old paths to the new ones (same numbers and reasons), then regenerate `docs/design-contract.md` with `pwsh -NoProfile -File tools/check-design-contract.ps1 -Write`. The design snapshot hash must stay unchanged; if it changes, stop and report why.

## Constraints
- No behavior change, no logic edits, no reordering of members. Prove the pure move: `--selftest` output equal to the baseline except wall-clock timing lines and changing timestamps (such as `savedAt`), and equal sorted moved lines (old four files vs new four files, ignoring the namespace and `using` lines). Put both results in the report.
- Only files listed in the card's `## Files` may change. Docs `architecture.md` and `feature-register.md` are NOT changed in this round.
- Run `dotnet format whitespace --include <each changed file>`; if the sandbox blocks it, say so (the gate Format step still runs).
- Build into `build/A39c-settings-split-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`, delete the folder. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A39c-settings-split -Offline`.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or any card. Offline only.

Done means: the four files live in `UI/Settings/` under `AntiNotepad.UI.Settings`; nothing is left in `UI/` with those names; build 0 warnings; `SELFTEST PASS`; design snapshot hash unchanged; gate passes.

Round r2 (2026-12-04): the first run stopped on CS0118 in files outside Files; they are now in Files (card) and named above. `SelfTest/Controls.Settings.Window.cs` source-path literals: update them to the new paths. Overwrite the report.

Report `.coord/reports/A39c-settings-split-b2.md`, short: 1 Summary; 2 Change list (`file | what`); 3 Behavior changes ("None" only if true); 4 Pure-move proof (selftest diff, sorted-lines diff); 5 Plan deviations; 6 Checks run.
