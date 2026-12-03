# A40h-retire-kit-b1: text and button helpers leave Kit

Role: terra, a mechanical move across about 14 files with a build to run.
Read first: `.coord/tasks/A40h-retire-kit.md` (Findings, Plan), `docs/coding.md`.
Work in this worktree only. Never commit, never launch AntiNotepad, never touch the installed copy. Build with `AVALONIA_TELEMETRY_OPTOUT=1` into `build/A40h-retire-kit-check`, run `--selftest` there, then delete that folder.

## Do
1. Add `UiText.Create(string text, Color color, double size = Typography.Body, FontWeight weight = Typography.Regular)` in `product/AntiNotepad/UI/Controls/Text/UiText.cs` (namespace `AntiNotepad.UI.Controls`), same body as `Kit.Text`. Replace every `Kit.Text(` in product code.
2. Add two static factories to `UiButton` (in `UI/Controls/Buttons`): `UiButton.Icon(...)` with exactly `Kit.IconButton`'s parameters and behavior, and `UiButton.Plain(...)` with exactly `Kit.Plain`'s. Replace every `Kit.IconButton(` and `Kit.Plain(` in product code and in `SelfTest/` (`Bar.cs`, `Controls.Buttons.cs`, `Controls.ChromeBox.cs`, `UI.cs`). Named arguments must still compile.
3. Remove `Text`, `IconButton`, `Plain` from `Kit.cs`. Leave `Material`, `InputStyles`, `Ago` for run b2.
4. `SelfTest/Controls.Buttons.cs` around line 195 reads `Kit.cs` source; keep its intent (no `new Button(` outside `Controls/Buttons`, and so on) but point it at the new locations. Selftests register via `Contracts.cs` only, never `Run.cs`.
5. Update `tools/check-design-tokens.ps1` line 18 so its `Kit.Text` pattern also matches `UiText.Create`. Update `docs/design-contract.md` and `tools/design-exceptions.tsv` only if a count or path changes; run `pwsh tools/check-design-contract.ps1 -Write`, then `pwsh tools/check-design-contract.ps1` and `pwsh tools/check-design-tokens.ps1` and report both results.

## Must not change
Any visible behavior, sizes, colors or timing. No new files other than `UiText.cs`. Do not touch `SettingsParts.cs` beyond its two `Kit.Plain` calls.

## Done means (offline only)
Build 0 warnings; `--selftest` passes; `rg "Kit\.(Text|IconButton|Plain)" product tools` returns nothing; contract and token checks pass.

## Report
`.coord/reports/A40h-retire-kit-b1.md` with sections: 1 Summary, 2 Change list (every file changed, exact paths), 3 Checks run (command and result), 4 Deviations. Keep it short.
