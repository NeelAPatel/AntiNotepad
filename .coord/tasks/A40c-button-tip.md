# A40c-button-tip: `UiButton` (four styles) and the `Tip` wrapper

Tier: Medium · pad chrome, visible hover change, speed baseline, new layer rule
State: accepted
Branch: `refactor/A40c-button-tip` in `.claude/worktrees/refactor/A40c-button-tip` (off `refactor/A40-ui-library`; merges back `--no-ff`)
Overrides: none
Director: Master 8 · LPv6.0.0 · app+design local_fdc34f74-a5e0-4f81-8dcc-558ec877a463
Parent: A40-ui-library manager chat, local_0e06edbe-a976-4d6f-bbef-dce84b52efb1

## Children
None.

## Request
User via A40-ui-library, 2026-11-28/29: fold A39a's button into `UI/Controls/Buttons` as `UiButton`; Plain/Outlined/Filled/Tonal with locked steps (decisions 1, 5, 7, 8, 20); 83 ms hover; one hue per accent role; one `Tip` for all 8 tooltip sites; layer rule; selftests; contract rows; speed baseline before and after.

## Findings
- **Now:** one button builder (`ChromeButton.Plain`, plus `PadMenu.cs:257`); washes 9/15% dark, 6/11% light; hover in 167 ms; 8 `ToolTip.SetTip` sites; Editor may not reference UI.
- **Risk:** tooltip popup clipping; `PadView` tip on every pointer move; stronger hover on every bar button.
- **Source:** own scout; detail `.coord/reports/A40c-button-tip-findings.md` (also Plan detail, baseline, lab paths).

## Plan
- **After:** `UI/Controls/Buttons/` (`UiButton`, `ButtonSpec`+`Style`, `ButtonStyle`, pure `ButtonPaint`); steps in `ButtonTokens`; `Contrast.OnAccent`; 83 ms wash; Tonal backwash on pin; `Tip` for the 8 sites; `Kit.IconButton`/`Plain` thin callers; layer rules (Controls and UI.Motion free of feature UI and Model; Editor may use them); amber pair on Paper `#AF5B00`, Ink `#FFA554` only (user, 2026-11-29: "Yes, amber only").
- **Must not change:** other palette values; toast, pager, menu behavior; show/hide path.
- **Test plan:** `SelfTest/Controls.Buttons.cs`, `Controls.Tooltips.cs`; `CONTRACTS` rows. Hand test: side by side with lab build `out101\ControlLab.exe` (state grid, light and dark), each tooltip site, Tab shows a tip.
- **Lab match (standing rule, 2026-11-29):** report table of each built constant vs lab files; Check re-runs it; mismatch is rework.
- **Gates:** build 0 warnings; `--selftest`; gate; Tokens; contract `-Write`; speed baseline after; Codex review.

## Files
- `docs/design-contract.md`
- `product/AntiNotepad/Editor/PadView.cs`
- `product/AntiNotepad/SelfTest/Bar.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Contrast.cs`
- `product/AntiNotepad/SelfTest/Controls.Buttons.cs`
- `product/AntiNotepad/SelfTest/Controls.Tooltips.cs`
- `product/AntiNotepad/SelfTest/Design.cs`
- `product/AntiNotepad/SelfTest/Layers.cs`
- `product/AntiNotepad/SelfTest/UI.cs`
- `product/AntiNotepad/Theme/ButtonTokens.cs`
- `product/AntiNotepad/Theme/FilledFill.cs`
- `product/AntiNotepad/Theme/Contrast.cs`
- `product/AntiNotepad/Theme/Palette.cs`
- `product/AntiNotepad/Theme/TooltipTokens.cs`
- `product/AntiNotepad/UI/Controls/Buttons/ButtonPaint.cs`
- `product/AntiNotepad/UI/Controls/Buttons/ButtonSpec.cs`
- `product/AntiNotepad/UI/Controls/Buttons/ButtonStyle.cs`
- `product/AntiNotepad/UI/Controls/Buttons/UiButton.cs`
- `product/AntiNotepad/UI/Controls/GlyphIcon.cs`
- `product/AntiNotepad/UI/Controls/Tooltips/Tip.cs`
- `product/AntiNotepad/UI/Kit.cs`
- `product/AntiNotepad/UI/PadBar.cs`
- `product/AntiNotepad/UI/PadMenu.cs`
- `product/AntiNotepad/UI/PadWindow.Bar.cs`
- `product/AntiNotepad/UI/PadWindow.Layout.cs`
- `product/AntiNotepad/UI/SettingsParts.cs`
- `product/AntiNotepad/UI/SettingsWindow.cs`
- `tools/size-exceptions.tsv`
- `product/AntiNotepad/UI/Chrome/Buttons/ChromeButton.cs`
- `product/AntiNotepad/UI/Chrome/Buttons/ButtonSpec.cs`

## Contracts
New rows: one button recipe (83 ms wash, locked steps); one tooltip wrapper.

## Approve
User, 2026-11-29: "Approve" (plan with "Yes, amber only" and the Lab match rule).

## For Codex
Role: worker. Branch is checked out: never switch, merge or commit. Read `AGENTS.md`, `.claude/rules/coding.md`, the Files and the findings report first.
- Build exactly the Plan's "After". Read lab constants from the lab files, never from memory (paths: report section "Lab paths for Codex").
- Build: `dotnet build product/AntiNotepad -c Debug -o build/A40c-button-tip-check -p:NuGetAudit=false`, `AVALONIA_TELEMETRY_OPTOUT=1`, `--selftest`. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A40c-button-tip -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline`.
- Never launch or kill AntiNotepad, never `--quit`, never edit STATUS or this card. Offline only.
- Report `.coord/reports/A40c-button-tip.md` in template order plus section 10 "Lab match": `constant | product (file:line) | lab (file:line) | match`; list mismatches.

## Check
Verdict: accepted
Codex review r4 (`.coord/reports/A40c-button-tip-r4.review.md`): no findings; 22 locked Filled rows recomputed independently, min 4.51:1; Lab match re-read, all match. Build 0 warnings, SELFTEST PASS, gate pass (r4). Speed after Build: median of medians 23.3 ms (before 26.7), worst p95 29.8 ms (before 34.9); see findings report.

## Hand test
User, 2026-11-30, Blue dev copy beside lab build out101: "Accept A40c --> ill try 40px as part of experimental tab." Noted outside A40c: dropdown selected row has no hover wash; expandables not in lab format.
