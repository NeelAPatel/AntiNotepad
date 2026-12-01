# A40d-toggles-inputs-r2 report (Claude Sonnet/Haiku build; docs text by the item chat)

Built by Claude subagents at the user's word (Codex usage limit; no Opus), one atomic commit per part, each built (0 warnings) and `--selftest` PASS before commit.

## 1 Summary
Review findings fixed, lab-raw colors by default, Experimental Settings page added.

## 2 Change list
| Part (commit) | What |
|---|---|
| A | `Theme/ControlContrast.cs` (`Strict`, default off); `TogglePaint`, `FieldPaint`, `TextField`, `NumberField`, `SliderField` use lab raw colors unless Strict; `OptionInk` judges the resting tint only (no label color shift on hover or press); selftests sweep both modes; `control-lab-colors` contract row |
| B | `decorative: false` removed from hover, focus and stepper fades (UiToggle, SegmentedControl, ChipGroup, TextField, NumberField, SliderField) so Reduce motion snaps them; selftest flipped (source check); preview TextField left aligned |
| C | `Settings.ControlColors` (lab/strict) and `ChromeButtonSize` (32/40) with persistence and live apply; page `experimental` in `UI/SettingsWindow.Experimental.cs`; `ButtonTokens.Box`; top-row icon buttons and the swap button follow it; selftests and contract rows `experimental-defaults/persist/live` |

## 3 Behavior changes
Default look equals the lab: field borders, slider track, muted labels, knob use raw lab colors. New Settings page Experimental, last. 40 px covers the top-row icon buttons (search, split, keep on top, settings, hide) and the slots/stack swap button; the pager arrows, count button, slot dots, floating Delete/New, search overlay and toast buttons stay 32 (pill height is derived from 32). Takes effect on chrome rebuild (setting or palette change).

## 4 Out-of-scope files
`PadWindow.Layout.cs`, `PadWindow.Bar.cs` (button box), `SelfTest/Layers.cs`, `SelfTest/UI.cs` (counts), `docs/design-contract.md` (regenerated). From r1: `PadWindow.Keys.cs` carries the dev-only `settings-open ms` log (also a plan deviation); `ButtonTokens.cs`, `UiButton.cs`, `SelfTest/Design.cs`.

## 5 Plan deviations
Preview TextField is left aligned, not bound to the lab's reserve text width. Reduced-motion check is a source grep, not a runtime test. 40 px is partial (see 3).

## 6 Contracts
Added: control-lab-colors, experimental-defaults, experimental-persist, experimental-live.

## 7 Review
r1 Claude review (`.coord/reports/A40d-toggles-inputs.review.md`) rework; r2 review run after this report (see card Check).

## 8 Checks run
Per part: Release/Debug build 0 warnings, `--selftest` SELFTEST PASS with isolated `ANTINOTEPAD_DATA`. Gate: see card.

## 9 Hand checks for the user
Settings > Experimental: flip Control colors and watch field borders, slider track, muted labels (lab vs stricter). Flip Chrome button size to 40 and check the top row. Side by side with lab out101: segments, switch, text and number fields, slider (preview page). Press a selected segment on a dark palette: label stays light. Turn on Reduce motion: hover and focus fades snap. Pad scrollbars now draw at full opacity (decision 23).

## 10 Lab match
r1 section 10 stands (`.coord/reports/A40d-toggles-inputs.md`). r2 changes the color rows to lab-raw by default: field border and slider track Faint (`lab TextField.cs:39,70`, `NumberBox.cs:27`, `Slider.cs:22`), placeholder `EnsureOn(Faint, Surface, Mark)` (`lab TextField.cs:27`), Muted labels and selected Ink (`lab SegmentedControl.cs:42`), switch knob and border (`lab SelectionFace.cs:60-63`); the selftest asserts equality with these raw values.

## 11 What Strict changes versus lab (from the r1 review probe, 392 palette x accent x tone combinations)
| Item | Changed | Size | Class |
|---|---|---|---|
| Field border, slider track (Faint to 3:1) | 294 | up to 38 per channel | mark |
| Placeholder (3.0 to 4.5) | 294 | up to 34 | text |
| Muted labels, readonly, tick labels | 269 | up to 21 | text |
| Switch knob off, pressed | 294 | up to 43 | mark |
| Switch knob on, custom accents | 83 | up to 183 | mark |
| Accent marks | 111 | at most 9 | mark |
Label hover and press shifts (628 of 784) and the pressed selected-label flip are removed in both modes.
