# A40d-toggles-inputs: review (Claude reviewer, replaces the Codex run that hit its usage limit)

Method: read-only Claude `reviewer`; own Release build (0 warnings), `--selftest` PASS (66 rows, 64 pass, 1 manual, 1 deferred); standalone contrast probe over 392 palette x accent x tone combinations, product colors vs lab raw colors.

## Findings
1. **major** `TogglePaint.cs:34-40` (used by `SegmentedControl.cs:221-222`, `ChipGroup.cs:190`): the selected label flips light to near-black while pressed on dark palettes (ink `#E8E4DA` to `#0C0B0B`, graphite `#E3E3E3` to `#070707`). `OptionInk` judges contrast against tint plus wash, which crosses the luminance .179 pivot. Lab never changes the selected label (`lab SegmentedControl.cs:42`). Fix: judge against the resting tint, ignoring the transient wash.
2. **major** Hover, focus and stepper fades are `decorative: false` (`UiToggle.cs:154,165,177`, `SegmentedControl.cs:198,208`, `ChipGroup.cs:175,185`, `TextField.cs:84,96,109`, `NumberField.cs:254,268`, `SliderField.cs:401`), so they keep running under reduced motion. Decision 8 says reduced motion makes them instant; the lab uses the default decorative flag. `SelfTest/Controls.Toggles.cs:149-151` asserts the opposite. Fix: drop the flag and fix that check.
3. minor: `TextField` has no helper or error text API (lab has). Not in the plan.
4. minor: dev preview TextField stretches across the column; lab pins editor width (`lab TextField.cs:29-30`).
5. minor: the dev-only `settings-open` log (`PadWindow.Keys.cs:231-242`) is in report section 4 but not in Plan deviations.

## Lab match
Geometry, timing, keys, focus and disabled rows match for Switch, Segmented, Chip, TextField, NumberField, Slider (file:lines in the Claude reviewer message and report section 10). Decision 9 holds by construction (hidden Strong copy in the same cell). Colors differ from lab raw values (class: text 4.5 or mark 3):
| Item | Changed of 392 | Visible | Needed |
|---|---|---|---|
| Field border and slider track (Faint to 3:1), e.g. paper `#B8B2A6` to `#979288` | 294 | yes, every field and slider | only by the plan's 3:1 rule; lab is about 2.0:1 |
| Placeholder (lab 3.0 to 4.5) | 294 | slightly | 4.5 text |
| Muted labels, readonly text, tick labels | 269 | subtle | 4.5 text; lab 3.45-3.7 |
| Label on hover/press wash | 628 of 784 | yes | avoidable (judge vs resting surface) |
| Selected label on press | 166 of 784 | yes | avoidable (finding 1) |
| Switch knob off, pressed | 294 | press only | mark 3 |
| Switch knob on, customized accents | 83 | yes (white to `#4A4A4A`) | lab 2.66-2.93 |
| Accent marks | 111 | no | mark 3 |

## Plan bounds
In plan. Out-of-scope files listed and justified. Legacy TextBox styles stay in Kit for pad callers (correct). The Opacity .5 scrollbar style is removed everywhere including the pad window: pad scrollbars now draw at full opacity (decision 23; mention at hand test). Preview page double gated to dev-slot builds. Nothing added to ShowResident or HideResident.

VERDICT: rework
