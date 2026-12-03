# A40k-settings-rail-align-b1

## 1 Summary
Aligned the search face and Control preview button to the sidebar item edges; real-window checks pass at both chrome sizes.

## 2 Change list
- `product/AntiNotepad/Theme/SettingsTokens.cs` — named sidebar inset.
- `product/AntiNotepad/UI/Controls/Settings/SettingsSidebar.cs` — reuse inset.
- `product/AntiNotepad/UI/SettingsWindow.cs` — align search and preview.
- `product/AntiNotepad/UI/Controls/ControlsPreview.cs` — test availability override.
- `product/AntiNotepad/SelfTest/Controls.Settings.Window.cs` — visible-edge check and updated vertical-gap check.
- `product/AntiNotepad/SelfTest/Contracts.cs` — register check and update corner-gap description.
- `product/AntiNotepad/SelfTest/Design.cs` — update design snapshot hash for the new margin.
- `docs/design-contract.md` — regenerate token table.
- `.coord/STATUS.md` — record check completion.
- `.coord/reports/A40k-settings-rail-align-b1.md` — this report.

## 3 Checks run
- `dotnet restore product/AntiNotepad/AntiNotepad.csproj --source <local NuGet cache> -p:NuGetAudit=false` — passed offline.
- `dotnet build product/AntiNotepad/AntiNotepad.csproj --no-restore -o build/A40k-settings-rail-align-check` with `AVALONIA_TELEMETRY_OPTOUT=1` — passed, 0 warnings.
- `dotnet build/A40k-settings-rail-align-check/AntiNotepad.dll --selftest` — passed. At 32 px: search 22-192, item 22-192, button 22-192. At 40 px: search 22-192, item 22-192, button 22-192.
- `pwsh -NoProfile -File tools/check-design-tokens.ps1` — passed.
- `pwsh -NoProfile -File tools/check-design-contract.ps1 -Write`, then without `-Write` — regenerated token table; passed.

## 4 Deviations
The existing corner-gap contract was updated because search now has a different horizontal inset; its vertical gap remains checked. The design snapshot hash was updated for the intentional margin change. The requested build-folder deletion was blocked by automatic command policy; the folder remains. Hand test remains pending.
