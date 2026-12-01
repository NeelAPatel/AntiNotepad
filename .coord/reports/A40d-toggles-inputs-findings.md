# A40d-toggles-inputs: Findings and Plan detail (2026-11-30)

Source: Codex quick scout `A40d-toggles-inputs-audit` (log `.coord/logs/A40d-toggles-inputs-audit.quick.last.md`, main checkout) plus own reads of the card set, `LOCKED-DECISIONS.md` 1-32, L1-L16 answers, lab-vs-principles lists, `SettingsParts.Seg`, and the lab's `SegmentedControl`, `TextField`, `NumberBox`, `Slider`, `ProposedPaint`, `Marks`. Lab files are the final out101 source; copy kept at `.coord/scratch/a40d-lab/` (ignored) because Codex's read-only sandbox cannot read outside the worktree. Lab = `.coord/scratch/a40d-lab/proposed/` (file:line below are in that copy, same as the lab repo `lab\Proposed\`).

## Product now
| What | Where | Today |
|---|---|---|
| Segmented | `SettingsParts.cs:204` `Seg`, 15 callers in `SettingsWindow.cs` | WrapPanel of separate pills (button height, margin M by Xs, 4 px gap), sliding accent tint `Paint.Selected` .22/.18, hover fades in 167 ms, weight flips to `Typography.Strong` at `:254` so width shifts (decision 9); cross-instance slide memory (`_segmentPositions`) |
| Multi chips | `Kit.cs:32` `Toggles`, 1 caller (`SettingsWindow.cs:539`, code languages) | pills, selected tint, same weight flip |
| Switch | `SettingsParts.cs:298` `Toggle`, 17 callers | custom track and knob, On/Off word, `Win11Faster` |
| Text input | `SettingsWindow.cs:270` find box; `SettingsParts.cs:430` `ReadOnlyPath`; `Kit.cs:79` `InputStyles` (TextBox border states, scrollbar Opacity .5 at `:104`) | stock TextBox + border style; no bottom line, no clear, no Fluent glyph |
| Pad search | `SearchOverlay.cs:50` | TextBox on the pad window; a pad path |
| Number, slider | none | no product control exists |
| Tokens | `ChromeTokens.Size.ToggleTrackWidth` 40 x 20; `MotionTokens.ToggleRest/Hover/PressedWidth` 12/14/17, `HoverWash` 83, `PillFade` 160; `Paint.Selected` .22/.18, `DisabledIcon` .5, `FocusBorder` .9 | no `Marks` (stroke 1.5), no selected-tint .30/.24, no focus-line helper |
| Icons | `Icons.cs`: Search and Close are Segoe; Fluent font bundled; `SettingsSearch` 16 px Fluent | need Fluent Search/Dismiss at 20 px |

## Lab constants (file:line, copied into Plan's Lab match table; Codex confirms in report section 10)
| Constant | Lab value | Lab file:line |
|---|---|---|
| Switch track / border | `ToggleTrackWidth` x 20, 1 px | SelectionFace.cs:24-26 |
| Knob rest/hover/pressed, inset | 12 / 14 / 17 x 14, inset 4 | SelectionFace.cs:50-51,63 |
| Hit box, gap | min 32, `Space.S` | SelectionFace.cs:35-37 |
| Mark stroke | `Marks.Stroke` 1.5, round caps | Marks.cs:7 |
| Segment | face h 32, min w 32, body margin 14, hit min h 40, contiguous, bold-width reserve copy | SegmentedControl.cs:20-28 |
| Segment focus ring | 2 px, margin -4, radius Control+4, Tab/Directional only, 83 ms | SegmentedControl.cs:26,35 |
| Segment wash / selection slide / multi tint | 83 ms in and out; 167 ms slide; 167 in / 83 out tint | SegmentedControl.cs:31,43 |
| Arrow keys | Left/Right/Home/End (single); multi ignores | SegmentedControl.cs:37 |
| Selected tint | .30 dark / .24 light | ProposedPaint.cs:21-23 |
| Hover / pressed ink | .14/.11 and .28/.24 | ProposedPaint.cs:9-10 |
| Disabled | `DisOpacity` = .5 via `Paint.DisabledIcon`, 160 ms `PillFade` | ProposedPaint.cs:27-33 |
| TextField | face h 32, border 1, inner box h 30 min w 40, text inset 10 (0 with search cell 32), clear 32 x 32, bottom line 2 px accent | TextField.cs:24-39 |
| NumberBox | box h 30 min w 56, left margin M, steppers 32 x 32, bottom line 2 px, error wash .12 | NumberBox.cs:22-30 |
| Slider | rail 180 x 32, track 4 px inset 15 (150 visible), thumb 18 + 1 px, dot 12/14/10, ring 26 + 2 | Slider.cs:22-27,47-49 |
| Slider ticks | 5 ticks, 5 px, labels 0..100 | Slider.cs:32-34 |
| Keys | Slider Left/Right, PgUp/PgDn, Home/End; Number Up/Down/PgUp/PgDn, Enter commits, Esc reverts; text Enter, Esc | Slider.cs:39; NumberBox.cs:34; TextField.cs:45 |

## Gaps the lab leaves to us (Plan decides)
- Lab controls are prototypes (hard-coded labels, 0-100 slider, no value callback on number, no min/max/step). Specs add these: `SegmentedSpec(options, selected)`, `ChipSpec`, `NumberSpec(min,max,step,value,format)`, `SliderSpec(min,max,step,ticks,value)`. Defaults come from tokens.
- Chips: no final lab "chip group". Product chips (`Kit.Toggles`) become `ChipGroup`: wrapping, multi, built from the segment face recipe (own tint, bold-width reserve), selected tint token. Lab `SpecialButton` "Chip" is the palette chip (button family) and is not this.
- Checkbox and radio exist in the lab and have no product caller: not built now.
- Reduced motion: lab sources carry no `decorative:` flags; the product `Anim.Reduced` rule is applied (slides, bars, eases snap; hover and focus fades short; slider, number have no progress motion).

## Risks
1. Visible change in Settings: segmented control becomes one contiguous group (lab), wider switch hit box, text boxes get the bottom line. Intended; hand test side by side.
2. Segment slide memory across rebuilds must be preserved or consciously dropped (Settings rebuilds rows on `rows: true`).
3. `Seg` and `Toggle` live in the 698-line `SettingsParts.cs`; deleting them there shrinks it (size exception line).
4. Number and slider have no caller: proven by selftest and a preview only.
5. Contrast: bottom line, thumb, ring, error wash over 8 palettes x accents.

## Speed
Settings builds these controls on open, never in `ShowResident`/`HideResident`. `SearchOverlay` untouched. No pad baseline; add a Settings open-time line from the dev log before (now) and after Build.

## Lab-vs-docs fixes in Files
Update the stale text to the lab (83 ms hover, stroke 1.5, segment hit 40, bottom line on number box, text gap 12 / min 56, selected tint .30/.24, arrow keys built, disabled .5 plus 160 ms): `TOGGLES-PRINCIPLES.md`, `SLIDER-NUMBER-PRINCIPLES.md`, `TEXT-INPUT-PRINCIPLES.md` (lab record, untracked: edit in the main checkout copy) and `docs/design-contract.md` Focus, Icons, Motion, Disabled rules.
