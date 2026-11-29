# A40c-button-tip: first real control, `UiButton` with four styles, and the `Tip` wrapper

Tier: Medium · pad chrome buttons and tooltips (visible change, speed baseline, new layer rule)
State: pending
Branch: `refactor/A40c-button-tip` in `.claude/worktrees/refactor/A40c-button-tip` (off `refactor/A40-ui-library`; merges back `--no-ff`, never to dev)
Overrides: none
Director: Master 8 · LPv6.0.0 · app+design local_fdc34f74-a5e0-4f81-8dcc-558ec877a463
Parent: A40-ui-library manager chat, local_0e06edbe-a976-4d6f-bbef-dce84b52efb1

## Children
None.

## Request
User via A40-ui-library, 2026-11-28/29: build A40b to A40h in sub-chats, one writer at a time. A40c: fold A39a's button into `UI/Controls/Buttons` as `UiButton`, add Plain/Outlined/Filled/Tonal with locked steps (decisions 1, 5, 7, 8, 20), 83 ms hover, one hue per accent role and the Button re-check, one `Tip` wrapper for all 8 tooltip sites, layer rule, selftests, design contract rows, speed baseline before and after.

## Findings
- **Kind and why:** feature/refactor; first real library control, unblocks A40d to A40h.
- **Now:** `ChromeButton.Plain` is the one button builder (plus `PadMenu.cs:257`); washes 9/15% dark, 6/11% light; hover in 167 ms. `Kit.IconButton` (15 callers) and `Kit.Plain` (17) already call it. `ToolTip.SetTip` at 8 sites, a 450 ms delay only on chrome buttons, stock look. No Filled/Tonal exists. Editor may not reference UI, but one tip site is in Editor.
- **Where / Risk:** `UI/Chrome/Buttons`, `Kit.cs`, 7 tooltip files, `Layers.cs`, `Contrast.cs`. Riskiest: tooltip popup clipping, `PadView` tip set on every pointer move, hover look on every bar button.
- **Source:** own scout; detail `.coord/reports/A40c-button-tip-findings.md`.

## Plan
- **After:** `UI/Controls/Buttons/` holds `UiButton`, `ButtonSpec` (+`Style`), `ButtonStyle`, pure `ButtonPaint`; steps in `ButtonTokens`; `Contrast.OnAccent` (light text in light, dark in dark, `BestText` under 4.5:1). Hover/press wash 83 ms both ways, press instant. Pin/keep-on-top get the Tonal backwash. `UI/Controls/Tooltips/Tip` replaces the 8 sites, delay from `TimingTokens`, focus shows it, Esc hides. `Kit.IconButton`/`Plain` stay as thin callers (deleted in A40h, callers remain). `UI/Chrome/ChromeButtons.cs` stays. Layer rules: Controls and UI.Motion free of feature UI and Model; Editor may use them.
- **Expected time:** 2 to 3 hours with Codex and two baseline runs.
- **Must not change:** palette values except the answered scope question; toast, pager and menu behavior; show/hide path.
- **Scope questions:** amber pair for the two amber palettes. User, 2026-11-29: "Yes, amber only" (Paper accent `#AF5B00`, Ink accent `#FFA554`; other palettes and picked accents unchanged).
- **Test plan:** `SelfTest/Controls.Buttons.cs`, `Controls.Tooltips.cs`: specs build; steps equal locked values and differ per state over 8 palettes x accents; Filled text 4.5:1, marks 3:1; `SetTip` only in `Tip`; `new Button` only in `Controls/Buttons` (named `PadMenu` allowance until A40e); no duration literal in `Controls/`. `CONTRACTS` row. Hand test: hover/press every bar button in both modes; hover each tooltip site (bar, delete, slots, menu, count chip, settings swatch); Tab to a button shows its tip.
- **Lab match (standing rule, user via A40 manager, 2026-11-29):** Codex fills a "Lab match" table in its report: every built constant (sizes, radii, alphas, steps, durations, colors per palette) against `principles*-PRINCIPLES.md`, `matricesSTATE-MATRIX-*.md`, `rulesocked-decisions.md` and the lab source (`c:SERSNEELAPPDATAocalclaude-dataaude_pzs8sxrjxfjjcside-session-notesocal_fdc34f74-a5e0-4f81-8dcc-558ec877a463ntrol-lababproposedproposedpaint.cs`, `actionbutton*.cs`, `specialbutton.cs`, `tip.cs`), read from the files, not memory. check re-runs it on the diff; a mismatch is rework. hand test: you compare side by side with the lab build `c:SERSNEELAPPDATAocalclaude-dataaude_pzs8sxrjxfjjcside-session-notesocal_fdc34f74-a5e0-4f81-8dcc-558ec877a463ntrol-labout96controllab.exe` (state grid: rest, hover, pressed, selected, disabled, focus, light and dark). no screenshots or computer use unless you allow them here.
- **gates:** build 0 warnings; `--selftest`; gate with the umbrella flags; Tokens step; design contract `-Write`; speed baseline x3 before and after (miss blocks Check); Codex review.
- **Needs from you:** Approve, hands off the PC about 5 minutes twice (baseline), the hand test.

## Files
- `product/AntiNotepad/UI/Controls/Buttons/` (moved `ChromeButton`, `ButtonSpec`; new `ButtonStyle`, `ButtonPaint`)
- `product/AntiNotepad/UI/Controls/Tooltips/Tip.cs` (new)
- `product/AntiNotepad/UI/Chrome/ChromeButtons.cs` and other `Chrome` callers if present
- `product/AntiNotepad/Theme/ButtonTokens.cs`, `Theme/Contrast.cs`, `Theme/Palette.cs` (per answer)
- `product/AntiNotepad/UI/Kit.cs`, `UI/PadBar.cs`, `UI/PadMenu.cs`, `UI/PadWindow.Bar.cs`, `UI/PadWindow.Layout.cs`, `UI/SettingsParts.cs`, `Editor/PadView.cs`
- `product/AntiNotepad/SelfTest/Controls.Buttons.cs`, `Controls.Tooltips.cs`, `Layers.cs`, `Bar.cs`, `UI.cs`, `Contrast.cs`, `Contracts.cs`
- `docs/design-contract.md`, `tools/size-exceptions.tsv` if needed, `AGENTS.md` layout line

## Contracts
New row: one button recipe (washes 83 ms, locked steps); new row: one tooltip wrapper.

## Approve

## For Codex
Written at Approve.

## Check

## Hand test
