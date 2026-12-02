# A40h-retire-kit-b2: last Kit helpers move, Kit.cs deleted

Role: terra, a mechanical move across about 8 files with a build to run.
Read first: `.coord/tasks/A40h-retire-kit.md` (Findings, Plan), `.coord/reports/A40h-retire-kit-b1.md`, `docs/coding.md`.
Work in this worktree only. Never commit, never launch AntiNotepad, never touch the installed copy. Build with `AVALONIA_TELEMETRY_OPTOUT=1` into `build/A40h-retire-kit-check`, run `--selftest` there. Leave the folder if you cannot delete it; say so.

## Do
1. `Kit.Material` becomes `WindowMaterial.Levels(string material)` in a new `product/AntiNotepad/UI/WindowMaterial.cs` (same switch). Update `PadWindow.cs` and `SettingsWindow.cs`.
2. `Kit.Ago` becomes a private static method in `SearchOverlay` (only user). Same output.
3. `Kit.InputStyles` becomes `LibraryStyles.Apply(Styles styles, Palette p, bool padFields)` in `product/AntiNotepad/UI/Controls/Styles/LibraryStyles.cs` (namespace `AntiNotepad.UI.Controls`). Same setters and same order; rename `legacyFields` to `padFields` and say in a one-line doc comment what it does. Update the two call sites (`PadWindow.cs`, `SettingsWindow.cs`).
4. Delete `product/AntiNotepad/UI/Kit.cs` (use `git rm`-free delete; just remove the file). `rg "\bKit\b" product tools` must return nothing in code; selftest source pins that read `Kit.cs` (for example in `SelfTest/Controls.Buttons.cs`) are repointed at the new files or dropped if the check is now meaningless; say which in the report. `SelfTest/Controls.Settings.Window.cs` lines about `Kit.Section` / `Kit.PanelHeader` stay as forbidden-text checks (they guard against reintroduction); keep them but make sure they still pass.
5. Add one selftest capability check in the right `SelfTest/Controls.*.cs` file, registered via `Contracts.cs` (never `Run.cs`): `UI/Kit.cs` does not exist, and no product source contains `Kit.` as a type reference.
6. Run `pwsh tools/check-design-contract.ps1 -Write`, then `pwsh tools/check-design-contract.ps1` and `pwsh tools/check-design-tokens.ps1`.

## Must not change
Any visible behavior. The style setters (colors, thickness, template parts) must be identical.

## Done means (offline only)
Build 0 warnings; `--selftest` passes; contract and token checks pass; `rg "\bKit\b" product tools` has no code hits.

## Report
`.coord/reports/A40h-retire-kit-b2.md` with sections: 1 Summary, 2 Change list (every file changed, exact paths), 3 Checks run (command and result), 4 Deviations. Keep it short.
