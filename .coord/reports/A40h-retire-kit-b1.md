# A40h-retire-kit-b1

## 1 Summary
Moved text and button factories from Kit to UI controls, preserving their behavior.

## 2 Change list
- `product/AntiNotepad/UI/Controls/Text/UiText.cs`
- `product/AntiNotepad/UI/Controls/Buttons/UiButton.cs`
- `product/AntiNotepad/UI/Kit.cs`
- `product/AntiNotepad/UI/HotkeyRecorder.cs`
- `product/AntiNotepad/UI/MotionPreview.cs`
- `product/AntiNotepad/UI/PadWindow.Layout.cs`
- `product/AntiNotepad/UI/SearchOverlay.cs`
- `product/AntiNotepad/UI/SettingsParts.cs`
- `product/AntiNotepad/UI/SettingsWindow.cs`
- `product/AntiNotepad/SelfTest/Bar.cs`
- `product/AntiNotepad/SelfTest/Controls.Buttons.cs`
- `product/AntiNotepad/SelfTest/Controls.ChromeBox.cs`
- `product/AntiNotepad/SelfTest/UI.cs`
- `tools/check-design-tokens.ps1`
- `.coord/reports/A40h-retire-kit-b1.md`

## 3 Checks run
- `dotnet restore product/AntiNotepad/AntiNotepad.csproj --source "$env:USERPROFILE\.nuget\packages" -p:NuGetAudit=false`: pass, local cache only.
- With `AVALONIA_TELEMETRY_OPTOUT=1`, `dotnet build product/AntiNotepad/AntiNotepad.csproj --no-restore -o build/A40h-retire-kit-check`: pass, 0 warnings, 0 errors.
- `dotnet build/A40h-retire-kit-check/AntiNotepad.dll --selftest`: SELFTEST PASS.
- `pwsh -NoProfile tools/check-design-contract.ps1 -Write` and `pwsh -NoProfile tools/check-design-contract.ps1`: regenerated and CONTRACT PASS; no content changes.
- `pwsh -NoProfile tools/check-design-tokens.ps1`: TOKENS PASS.
- `rg 'Kit\.(Text|IconButton|Plain)' product tools`: no matches.
- `git diff --check`: pass.

## 4 Deviations
- The command policy rejected recursive removal of `build/A40h-retire-kit-check`; the output folder remains and needs removal by the user or manager.
