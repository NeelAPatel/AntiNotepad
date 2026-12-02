# A40h-retire-kit-b2

## 1 Summary
Moved the remaining helpers and deleted the shared helper file without changing their behavior.

## 2 Change list
- `product/AntiNotepad/UI/WindowMaterial.cs`
- `product/AntiNotepad/UI/Controls/Styles/LibraryStyles.cs`
- `product/AntiNotepad/UI/Kit.cs` (deleted)
- `product/AntiNotepad/UI/PadWindow.cs`
- `product/AntiNotepad/UI/SettingsWindow.cs`
- `product/AntiNotepad/UI/SearchOverlay.cs`
- `product/AntiNotepad/SelfTest/Controls.Buttons.cs` (style source pin repointed; retirement check added)
- `product/AntiNotepad/SelfTest/Controls.Settings.Window.cs` (forbidden-text checks preserved)
- `product/AntiNotepad/SelfTest/Contracts.cs` (registers retirement check)
- `tools/check-design-tokens.ps1` (retired helper pattern removed)
- `.coord/reports/A40h-retire-kit-b2.md`

## 3 Checks run
- `AVALONIA_TELEMETRY_OPTOUT=1 dotnet build product/AntiNotepad/AntiNotepad.csproj --no-restore -o build/A40h-retire-kit-check`: pass, 0 warnings and 0 errors.
- `dotnet build/A40h-retire-kit-check/AntiNotepad.dll --selftest`: SELFTEST PASS.
- `pwsh -NoProfile tools/check-design-contract.ps1 -Write`, then `pwsh -NoProfile tools/check-design-contract.ps1`: regenerated, CONTRACT PASS; no content changes.
- `pwsh -NoProfile tools/check-design-tokens.ps1`: TOKENS PASS.
- `rg "\bKit\b" product tools`: three historical playground comments only; no code hits.
- `git diff --check`: pass.

## 4 Deviations
- The command policy rejected recursive removal of `build/A40h-retire-kit-check`; the output folder remains.
