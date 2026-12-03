# A40h-retire-kit-b3

## 1 Summary
Renamed the Settings window part and updated its references, contract, and library documentation without changing behavior.

## 2 Change list
- `product/AntiNotepad/UI/SettingsParts.cs` -> `product/AntiNotepad/UI/SettingsWindow.Parts.cs` (unchanged contents)
- `product/AntiNotepad/SelfTest/Controls.Settings.Window.cs`
- `tools/design-exceptions.tsv`
- `docs/design-contract.md`
- `AGENTS.md`
- `docs/architecture.md`
- `.claude/rules/coding.md`
- `.coord/reports/A40h-retire-kit-b3.md`

## 3 Checks run
- `pwsh -NoProfile tools/check-design-contract.ps1 -Write` and `pwsh -NoProfile tools/check-design-contract.ps1`: regenerated; CONTRACT PASS.
- `pwsh -NoProfile tools/check-design-tokens.ps1`: TOKENS PASS.
- `AVALONIA_TELEMETRY_OPTOUT=1 dotnet build product/AntiNotepad/AntiNotepad.csproj --no-restore -o build/A40h-retire-kit-check`: pass, 0 warnings, 0 errors.
- `dotnet build/A40h-retire-kit-check/AntiNotepad.dll --selftest`: SELFTEST PASS.
- `rg "SettingsParts" product tools docs .claude AGENTS.md` and `rg "\bKit\b" docs AGENTS.md .claude`: playground references only.
- `git diff --check`: pass.

## 4 Deviations
- `UI/Chrome/` does not exist, so it was omitted from the architecture row. The main checkout STATUS was not edited: branch work does not edit STATUS, and this run is restricted to this worktree.
