# A40h-retire-kit-b3: SettingsParts rename, contract, docs

Role: terra, a rename plus doc edits and a contract regeneration.
Read first: `.coord/tasks/A40h-retire-kit.md`, `.coord/reports/A40h-retire-kit-b2.md`, `.claude/rules/coding.md`.
Work in this worktree only. Never commit, never launch AntiNotepad. Build with `AVALONIA_TELEMETRY_OPTOUT=1` into `build/A40h-retire-kit-check`.

## Do
1. Rename `product/AntiNotepad/UI/SettingsParts.cs` to `product/AntiNotepad/UI/SettingsWindow.Parts.cs` (move the file, contents unchanged except the one-line header comment if it names the old file). Update every reference: `tools/design-exceptions.tsv` lines for it, `SelfTest/Controls.Settings.Window.cs` (line about `SettingsParts.cs` source), `tools/size-exceptions.tsv` if present, and anything else `rg "SettingsParts" product tools docs .claude` finds. Playground HTML/CSS comments under `tools/playground` and `docs/playground` stay untouched (history).
2. Run `pwsh tools/check-design-contract.ps1 -Write` so `docs/design-contract.md` shows the new path, then run the check without `-Write`.
3. `AGENTS.md` product layout line: drop `Kit` from the `UI/` list (write `UI/ (windows, Settings, Shortcuts, menu, Controls library)`). `docs/architecture.md` line 14: drop `Kit`, add `UI/Controls/` (the library: Buttons, Toggles, Inputs, Lists, Menus, Settings, Status, Dialogs, Navigation, Tooltips, Text, Styles) and `UI/Chrome/` if it exists; remove the stale `UI/Chrome/Buttons/` mention if that folder is gone (check with `ls`).
4. `docs/layers` or the layer-rule doc and `.claude/rules/coding.md`: find any text naming `UI/Kit` or `Kit`; replace it. Also add to `coding.md`, in one short bullet each and only if not already present: stock templates (restyle stock Avalonia controls with a `<Name>Style` resource file instead of a custom view), spec convention (`<Name>Spec` record with `init` properties and token defaults, one static factory per variant), satellite enums beside the spec.
5. Run `pwsh tools/check-design-tokens.ps1`, build and `--selftest`.

## Must not change
Any code behavior. This run only renames one file and edits docs and exception lists.

## Done means (offline only)
Build 0 warnings; `--selftest` passes; contract and token checks pass; `rg "SettingsParts" product tools docs .claude AGENTS.md` has no hits outside playground files; `rg "\bKit\b" docs AGENTS.md .claude` has no hits outside playground files.

## Report
`.coord/reports/A40h-retire-kit-b3.md` with sections: 1 Summary, 2 Change list (every file changed, exact paths), 3 Checks run (command and result), 4 Deviations. Keep it short.
