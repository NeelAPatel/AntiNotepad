# A40c-button-tip: first real control, `UiButton` with four styles, and the `Tip` wrapper

Tier: Medium · pad chrome buttons and tooltips (visible change, speed baseline, new layer rule)
State: building
Branch: `refactor/A40c-button-tip` in `.claude/worktrees/refactor/A40c-button-tip` (off `refactor/A40-ui-library`; merges back `--no-ff`, never to dev)
Overrides: none
Director: Master 8 · LPv6.0.0 · app+design local_fdc34f74-a5e0-4f81-8dcc-558ec877a463
Parent: A40-ui-library manager chat, local_0e06edbe-a976-4d6f-bbef-dce84b52efb1

## Children
None.

## Request
User via A40-ui-library, 2026-11-28/29: build A40b to A40h in sub-chats. A40c: fold A39a's button into `UI/Controls/Buttons` as `UiButton`, Plain/Outlined/Filled/Tonal with locked steps (decisions 1, 5, 7, 8, 20), 83 ms hover, one hue per accent role and the Button re-check, one `Tip` for all 8 tooltip sites, layer rule, selftests, contract rows, speed baseline before and after.

## Findings
- **Kind and why:** feature/refactor; first library control, unblocks A40d to A40h.
- **Now:** `ChromeButton.Plain` is the one builder (plus `PadMenu.cs:257`); washes 9/15% dark, 6/11% light; hover in 167 ms. 8 `ToolTip.SetTip` sites, delay only on chrome buttons. No Filled/Tonal. One tip site is in Editor, which may not reference UI.
- **Risk:** tooltip popup clipping; `PadView` tip set on every pointer move; stronger hover on every bar button.
- **Source:** own scout; detail `.coord/reports/A40c-button-tip-findings.md`.

## Plan
- **After:** as in the report: `UI/Controls/Buttons/` (`UiButton`, `ButtonSpec`+`Style`, `ButtonStyle`, pure `ButtonPaint`), steps in `ButtonTokens`, `Contrast.OnAccent`, 83 ms wash, Tonal backwash on pin; `UI/Controls/Tooltips/Tip` for the 8 sites; `Kit.IconButton`/`Plain` thin callers; layer rules (Controls, UI.Motion free of feature UI and Model; Editor may use them); amber pair on Paper `#AF5B00`, Ink `#FFA554` only.
- **Expected time:** 2 to 3 hours.
- **Must not change:** other palette values; toast, pager, menu behavior; show/hide path.
- **Scope questions:** amber pair, answered "Yes, amber only" (user, 2026-11-29).
- **Test plan:** `SelfTest/Controls.Buttons.cs`, `Controls.Tooltips.cs`; `CONTRACTS` rows (one button recipe, one tooltip wrapper). Hand test: side by side with lab build `...\control-lab\out96\ControlLab.exe` (state grid, light and dark), every tooltip site, Tab shows a tip.
- **Lab match (standing rule, 2026-11-29):** Codex's report holds a Lab match table (each built constant vs lab principles, matrices, decisions and lab source, read from files); Check re-runs it; mismatch is rework.
- **Gates:** build 0 warnings; `--selftest`; gate (umbrella flags); Tokens; contract `-Write`; speed baseline x3 before and after; Codex review.

## Files
- `product/AntiNotepad/UI/Controls/Buttons/*`, `UI/Controls/Tooltips/Tip.cs`
- `product/AntiNotepad/UI/Chrome/*`, `UI/Kit.cs`, `UI/PadBar.cs`, `UI/PadMenu.cs`, `UI/PadWindow.Bar.cs`, `UI/PadWindow.Layout.cs`, `UI/SettingsParts.cs`, `Editor/PadView.cs`
- `product/AntiNotepad/Theme/ButtonTokens.cs`, `Theme/Contrast.cs`, `Theme/Palette.cs`
- `product/AntiNotepad/SelfTest/Controls.Buttons.cs`, `Controls.Tooltips.cs`, `Layers.cs`, `Bar.cs`, `UI.cs`, `Contrast.cs`, `Contracts.cs`
- `docs/design-contract.md`, `tools/size-exceptions.tsv`, `AGENTS.md`

## Contracts
New rows: one button recipe (83 ms wash, locked steps); one tooltip wrapper.

## Approve
User, 2026-11-29: "Approve" (plan with amber answer "Yes, amber only" and the Lab match rule).

## For Codex
Role: worker (`docs/agents.md`), many files across pad chrome and tests. Branch is checked out: never switch, merge or commit. Read `AGENTS.md`, `.claude/rules/coding.md`, the Files and `.coord/reports/A40c-button-tip-findings.md` (Plan detail) first.
- Build exactly the Plan's "After". Read every lab constant from the files, never from memory: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\docs\research\control-library\` (rules, principles, matrices) and lab source `C:\Users\Neel\AppData\Local\Claude-Data\claude_pzs8sxrjxfjjc\side-session-notes\local_fdc34f74-a5e0-4f81-8dcc-558ec877a463\control-lab\lab\Proposed\` (`ProposedPaint.cs`, `ActionButton*.cs`, `SpecialButton.cs`, `Tip.cs`).
- Hover and press: 83 ms both ways (`MotionTokens.HoverWash`), press instant. Tip card: `TOOLTIP-PRINCIPLES.md` hard-won rules 1 to 3.
- Build: `dotnet build product/AntiNotepad -c Debug -o build/A40c-button-tip-check -p:NuGetAudit=false` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A40c-button-tip -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline`.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or this card. Offline only.
- Done means: "After" built, selftests pass, build 0 warnings, `SELFTEST PASS`, gate passes, contract regenerated.
- Report `.coord/reports/A40c-button-tip.md` in template order plus section 10 "Lab match": `constant | product (file:line) | lab (file:line) | match`; list mismatches, do not hide them.

## Check

## Hand test
