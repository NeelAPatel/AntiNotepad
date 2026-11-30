# A40c-button-tip: Findings and Plan detail (own scout, 2026-11-29)

Evidence read: umbrella plan sections 1-7, A40b report, lab `LOCKED-DECISIONS.md` (1-25), `BUTTON-PRINCIPLES.md`, `TOOLTIP-PRINCIPLES.md`, both state matrices, `UI/Chrome/Buttons/*`, `Kit.cs`, `Theme/ButtonTokens.cs`, `Paint.cs`, `Palette.cs`, `Motion/*Tokens.cs`, `SelfTest/Layers.cs`, `Contrast.cs`, `docs/speed-baseline.md`, `docs/design-contract.md`.

## Where things are now
- `ChromeButton` (181 lines) has one private `Plain` (the only `new Button` besides `PadMenu.MenuButton` at `PadMenu.cs:257`) and `IconButton`. Washes are `Paint.Hover/Press` (Ink 9/15% dark, 6/11% light), hover fades in `Win11Fast` 167 ms and out `Win11Faster` 83 ms. `MotionTokens.HoverWash` (83) exists, unused.
- `Kit.IconButton` (15 callers: SearchOverlay, SettingsWindow, Kit.PanelHeader, selftests) and `Kit.Plain` (17: SettingsParts, SettingsWindow, Kit.Toggles, selftests) are already one-line calls into `ChromeButton.Create`. They cannot be deleted this step (Settings callers move in A40d-f); they become thin callers of `UiButton`, deletion is A40h.
- `ToolTip.SetTip` sites (8): `PadView.cs:762` (Editor, dynamic text or null on hover), `ChromeButton.cs:124` (with the 450 ms delay), `PadMenu.cs:142`, `PadBar.cs:158,236`, `PadWindow.Bar.cs:90`, `PadWindow.Layout.cs:448`, `SettingsParts.cs:523`. Only the chrome button sets a delay; the other 7 use the framework default. No tooltip look is themed.
- Layer rules: `Editor` must not reference `UI`; `Motion` must not reference `UI` (A40b). The Editor tooltip site therefore needs the narrow exception planned in section 6 of the umbrella plan.
- No Filled or Tonal button exists in the product. The first product users are A40f (Settings primary/secondary buttons). A40c builds them and proves them by selftest; they are not visible in the app yet.

## Conflicts and traps
1. **Accent hex values vs the product palettes (the one scope question).** The lab's accent pair `#AF5B00` light / `#FFA554` dark is amber. The product has no single accent: each of the 8 palettes has its own `Accent` (Paper `#D9822B`, Ink `#F2B84B`, Snow `#2F7CF6`, ...) and the user can pick one of 8 accents applied in both modes. The "one hue per role" rule can only change the two amber defaults (Paper, Ink). Everything else already keeps one hue.
2. Lab Button principles say hover in 167 ms; decision 20 (later) says 83 ms in and out for all washes, and A40b named `HoverWash`. Plan follows decision 20: 83 ms both ways, press immediate, 167 stays for appear/move.
3. Today's washes (9/15, 6/11) are replaced by the locked steps (14/28/38 dark, 11/24/36 light). Every chrome icon button gets a visibly stronger hover: a visible change for all bar buttons.
4. `new Button(` rule: `PadMenu.MenuButton` is a second builder until A40e. The selftest names it as an allowance with a reason and the step that removes it.
5. Tip card needs the lab's hard-won rules (transparent stock chrome; card margins 8/2/8/12 for the shadow; shadow on the card, not the template). Lab notes: `lab-source\notes\` and `TOOLTIP-PRINCIPLES.md`.

## Plan detail
- **ButtonStyle** `{Plain, Outlined, Filled, Tonal}` (satellite enum, own file as umbrella plan names it) and **ButtonState** `{Rest, Hover, Pressed, Selected, Disabled}`.
- **ButtonPaint** (pure, no Avalonia controls): `Face(style, state, palette) -> (Fill, Ink, Stroke)`. Steps live in `ButtonTokens` (alphas for dark/light; Tonal rest 18/14, hover 34/30, pressed 52/48, selected 60/60; Filled mix 12% / 24% toward the on-accent text). Filled text = `Contrast.OnAccent(p)`: light text in light mode, dark in dark mode, `BestText` when under 4.5:1 (new helper in `Contrast.cs`). Wash is drawn as an overlay layer whose alpha animates over 83 ms.
- **UiButton**: `ChromeButton` moved and renamed; `Create(ButtonSpec, Palette)` unchanged signature plus `ButtonSpec.Style` (default Plain, so existing buttons keep their look apart from the new wash steps). The toggled icon button (pin, keep on top) gets the Tonal rest backwash behind the colored glyph (decision 3).
- **Tip**: `Tip.Set(Control, string? text, string? shortcut = null, string? disabledReason = null)` on the stock ToolTip; one card look; `ToolTip.SetShowDelay` from `TimingTokens.TooltipDelayMs`; shows on keyboard focus, hides on blur and Esc; disabled anchors keep the tip (`ShowOnDisabled`). The 8 sites call `Tip.Set` with today's strings; no site passes a shortcut or reason yet (smallest change). `PadView` passes null to clear the tip.
- **Layers**: add rules `UI.Controls` and `UI.Motion` must not reference feature UI (`PadWindow`, `SettingsWindow`, `Shortcuts`, `PadBar`...) or `Model`; add the narrow exception so `Editor` may reference `UI.Controls` and `UI.Motion` only.
- **Selftests** (`SelfTest/Controls.Buttons.cs`, `Controls.Tooltips.cs`, each under 400 lines): every `ButtonSpec` kind builds; `ButtonPaint` hover/pressed/selected steps equal the locked values and differ from each other on all 8 palettes x accents; Filled text 4.5:1 and marks/rings 3:1 over palettes x accents; hover duration is `HoverWash` and nothing else in `Controls/` has a duration literal; `ToolTip.SetTip` only in `Tip`; `new Button` only in `Controls/Buttons` plus the named `PadMenu` allowance.
- **Design contract**: add rows for the new Controls types to Custom controls; update Motion rule (hover 83 both ways); run `-Write`.

## Speed
Chrome buttons are built once per window, not in `ShowResident`/`HideResident`; Tip attaches lazily (ToolTip content built on first open). Baseline: three sessions before Build (at Approve, on this branch's slot copy) and after Build; compare with the A39b numbers (median of medians 23.5 ms, worst p95 31.7 ms; stop if worse by 10% or 3 ms). The run presses hotkeys, so the user keeps hands off the machine for about 5 minutes each time.

## Risks
1. Popup clipping of the tooltip card (lab fix is known; verify on a dev build).
2. `PadView` tip is set on every pointer move: `Tip.Set` must be allocation-free when the text is unchanged.
3. A stronger hover wash on every bar button (intended; hand test).
4. Contrast sweep growth: each new check runs over 8 palettes x 9 accents; selftest time stays small (pure math).

## Speed baseline before Build (2026-11-28, dev copy Blue slot, branch tip d4a195c, three fresh launches, 20 presses, first dropped)
| median ms | p95 ms | sync median ms |
|---|---|---|
| 24.8 | 34.9 | 10.9 |
| 26.7 | 32.1 | 11.1 |
| 26.8 | 29.9 | 11.0 |
Median of medians 26.7 ms, worst p95 34.9 ms. The A39b reference (23.5 / 31.7) was measured on another day; the after-run is compared with these numbers, same machine and method.

## Lab paths for Codex (moved from the card)
- Lab record: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\docs\research\control-library\` (`rules\LOCKED-DECISIONS.md`, `principles\BUTTON-PRINCIPLES.md`, `principles\TOOLTIP-PRINCIPLES.md`, `matrices\STATE-MATRIX-button.md`, `matrices\STATE-MATRIX-tooltip.md`).
- Lab source: `C:\Users\Neel\AppData\Local\Claude-Data\claude_pzs8sxrjxfjjc\side-session-notes\local_fdc34f74-a5e0-4f81-8dcc-558ec877a463\control-lab\lab\Proposed\` (`ProposedPaint.cs`, `ActionButton*.cs`, `SpecialButton.cs`, `Tip.cs`). Lab build to compare by eye: `...\control-lab\out101\ControlLab.exe`.

## Speed baseline after Build (2026-11-30, commit c7a53c7, Blue slot, 3 fresh launches, 19 runs each)
| session | median ms | p95 ms | sync median ms | not focused |
|---|---|---|---|---|
| 1 | 21.9 | 29.3 | 10.4 | 0 |
| 2 (first attempt read no log lines; re-run) | 27.0 | 29.8 | 10.7 | 0 |
| 3 | 23.3 | 29.6 | 10.4 | 0 |

Median of medians 23.3 ms (before 26.7); worst p95 29.8 ms (before 34.9). No miss.
