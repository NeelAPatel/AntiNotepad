# A40d-toggles-inputs implementation

## 1 Summary
Six spec-based library controls are implemented and Settings callers migrated. Standalone offline build: zero warnings/errors. Full selftest: PASS (66 contract rows: 64 automated passes, one manual, one deferred). Fresh lens review: ACCEPT. Final offline gate: PASS (expected Offline and loose-scope warnings). No GUI/dev app launch, git mutation, commit, branch switch or installed-copy interaction.

## 2 Change list
| File:line | What | Plan |
|---|---|---|
| `Theme/Marks.cs:9` | Shared rounded 1.5 px marks | tokens |
| `Theme/ToggleTokens.cs:5` | Selection geometry and pointer strengths | tokens |
| `Theme/FieldTokens.cs:5` | Text/number/slider geometry and repeat timing | tokens |
| `Theme/Paint.cs:11` | Single selected tint with button token aliases | tokens |
| `Icons.cs:59` | Fluent Search20 F68F and Dismiss20 F369 | icons |
| `UI/Controls/Toggles/UiToggle.cs:16` | Switch spec/view, independent feedback and slide | toggle families |
| `UI/Controls/Toggles/SegmentedControl.cs:16` | Contiguous reserved-width segments and rebuild slide handoff | toggle families |
| `UI/Controls/Toggles/ChipGroup.cs:16` | Wrapping independent chips | toggle families |
| `UI/Controls/Inputs/TextField.cs:17` | Stock text editing, search/clear, bottom focus and state-aware paint | input families |
| `UI/Controls/Inputs/NumberField.cs:18` | Bounded numeric editing, format/step, commit/revert and hold-repeat | input families |
| `UI/Controls/Inputs/SliderField.cs:15` | Captured dragging, keys, five aligned ticks and reserved label extent | input families |
| `UI/Controls/ControlsPreview.cs:15` | All six families and state examples behind dev-slot gates | preview |
| `UI/SettingsParts.cs:207` | Stored-value adapter and recent indicator handoff; old builders deleted | Settings migration |
| `UI/SettingsWindow.cs:274` | Search/path and selection callers migrated | Settings migration |
| `SelfTest/Controls.Toggles.cs:14` | Widths, geometry, values, shared host, motion and palette/state contrast | capability checks |
| `SelfTest/Controls.Inputs.cs:16` | Arranged geometry, tick extent/endpoints, numeric edits, motion and contrast | capability checks |
| `SelfTest/Contracts.cs:29` | Nine contract rows; lazy UI checks preserve existing save-test ordering | contracts |

Also: `Kit.cs` removes the old multi-toggle builder and scrollbar opacity override; `docs/design-contract.md` and its generated tables are refreshed. `tools/size-exceptions.tsv` drops the now-small SettingsParts exception and records SettingsWindow's 1,025-line size; the existing A39c split remains separate.

## 3 Behavior changes
Settings segments are contiguous, reserve strong-label width, support Left/Right/Home/End and retain indicator handoff during row rebuilds. Arrow navigation focuses its target before callbacks rebuild the page. Chips wrap and select independently. Switches follow the lab's graphic-then-word order and keep slide/hover animations independent. Settings search offers a clear action; text and number focus use bottom accent lines. Number fields handle min/max/step, formatted/grouped input, Enter/Esc and captured hold-repeat with detach/disable cleanup. Sliders handle captured dragging and the lab keys, optional aligned ticks and their layout extent. Effective disabled state fades the entire control to .5 over 160 ms; hover/focus feedback remains short with reduced motion. No stored settings or palette values change.

## 4 Out-of-scope files
- `Theme/ButtonTokens.cs`: existing tint constants alias Paint, satisfying the single-token requirement without changing values.
- `UI/Controls/Buttons/UiButton.cs`: stock-template host for compound faces, preserving the central button-builder contract.
- `UI/PadWindow.Keys.cs`: forwards already-validated runtime dev context and logs dev-only Settings open duration around the existing Settings call. No pad show/hide implementation changes.
- `SelfTest/Design.cs`: registers new tokens and pins the deterministic changed Settings snapshot.
- The gate's loose-scope checker compares literal paths, so it also warns about the 15 new family files already covered by the brief's two `*.cs` entries. Those remain within planned folders.

## 5 Plan deviations
Legacy TextBox styles remain in Kit solely for pad callers: Settings excludes them. Removing them globally would change SearchOverlay, explicitly excluded by the brief. The requested stock scrollbar behavior is restored globally.
Contrast helpers strengthen some enabled text/mark colors on low-contrast palette/state combinations. All lab dimensions, state strengths, durations and easing curves remain intact; raw palette values are unchanged. Section 10 records these adjustments.
No pre-build Settings open log exists in this clean worktree. The new `settings-open ms=...` dev log line supports the owning chat's live timing comparison, but there is no measured before/after claim here. Live side-by-side acceptance is outstanding.
Main-checkout STATUS is outside writable scope and Codex is prohibited from editing the item card/branch STATUS. Progress and evidence are in this report for the owning chat.

## 6 Contracts
Added switch-slide-interruption, segment-slide-destination, segment-rebuild-arrow-focus, slider-tick-extent, numeric-format-round-trip, segment-stable-width, shared-control-hover, field-bottom-focus and control-disabled-opacity. New capability files remain below 400 lines. Existing targets/keyboard reflection now calls Choices and checks its minimum hit height.

## 7 Lens review
ACCEPT: `.coord/reports/A40d-toggles-inputs-lens.md`, including a second review of the preview context and test-order fixes. Proven findings repaired: interrupted switch slide, restarting segment slide, arrow/rebuild focus ordering, unmeasured preview indicator, initial chip weight, duplicate chip tween, tick-label extent, numeric grouping/nonfinite handling, repeat callback cleanup, and composed text/mark contrast.
Unproven risks retained for hand checks: optical/frame parity and stock Fluent disabled rendering inside action cells.

## 8 Checks run
- Offline restore from the local NuGet package cache passed; no dependency added. Final checks set `NuGetAudit=false` as well as the gate's `-Offline` switch because its format stage otherwise restores with audit defaults.
- Build: zero warnings/errors.
- `--selftest`: exit 0, SELFTEST PASS; 66 contract rows, 64 pass, one manual, one deferred. Design snapshot deterministic at `81919a2cdeb368809373957e9914e70e4dfe8a0340610f94fc0f93df2bcb695e` (20,360 rows); 206,480 token values, zero allowances. 64 icon declarations match their bundled glyph names.
- Toggle sweep over all eight palettes and accent choices, selection/pointer states and chip tint progress: minimum text 4.500:1, marks 3.001:1. Input sweeps include placeholder/read-only/error text and invalid-field focus marks.
- Contract `-Write`, token guard and changed-file whitespace checks passed.
- Initial test ordering initialized Avalonia before an old synchronous background-save check; a noninvasive native stack identified that wait. New capability rows now run last. Only the owned hung selftest child was stopped, verified by PID/path/start time/no window; no resident app was stopped.
- Initial detached slider probes read stale descendant bounds. Probes now explicitly measure/arrange the rail, as a live layout manager would do; endpoint and tick bounds pass.
- Final gate: PASS with the exact requested Base/Umbrella/LooseScope/Offline arguments. Build, selftest, survival, platform seam, tokens, contract, format and size all pass; expected offline-audit and literal-path loose-scope warnings remain. Gate report: `.coord/reports/A40d-toggles-inputs.gate.md`. Gate output/data cleanup passed. The separate manual `build/A40d-toggles-inputs-check` output remains: automatic approval review rejected its deletion with "blocked by policy", including a second attempt using the verified fixed literal path. No further deletion was attempted.

## 9 Hand checks for the user
Owning Claude chat: launch this isolated slot build after review and confirm badge/EXE/DATA. Compare every gallery family/state beside `out101/ControlLab.exe` in light/dark and custom accents. Check Settings switches and repeated rapid segment changes; use Right twice on a row that rebuilds dependent controls. Check chip wrapping and selection, Tab-only rings, search/clear/Esc and selectable paths. In preview check number Enter/Esc/range/fractional steps/hold-repeat and slider drag/endpoints/ticks. Inspect whole-control disabled opacity and reduced motion, including clear/stepper cells. Capture Settings open timing. No screen-based acceptance was performed here.

## 10 Lab match
Re-read every Lab constants row against the copied out101 source. Supporting audit: `.coord/reports/A40d-toggles-inputs-lab.md`. No unplanned geometry or motion mismatch remains; contrast-strengthened colors are explicit below. Source/probe evidence does not establish optical acceptance.

| Constant / behavior | Product source | Lab source | Match |
|---|---|---|---|
| Switch track: 40 × 20 px, 1 px border | `Theme/ToggleTokens.cs:9`; `UI/Controls/Toggles/UiToggle.cs:40-47` | `SelectionFace.cs:24-25` | Match. Product uses shared tokens. |
| Switch knob: 12 rest, 14 hover, 17 pressed width; 14 high on hover/press; 4 px inset | `Theme/ToggleTokens.cs:9-10`; `UI/Controls/Toggles/UiToggle.cs:42-56,184-190` | `SelectionFace.cs:50-51,63` | Match. |
| Switch hit target: at least 32 px; gaps use `Space.S` | `Theme/ToggleTokens.cs:7`; `UI/Controls/Toggles/UiToggle.cs:75-90` | `SelectionFace.cs:35-37` | Match. The switch spec permits an explicit taller hit area. |
| Switch label placement: graphic then label, with `Space.S` gap | `UI/Controls/Toggles/UiToggle.cs:80-89` | `SelectionFace.cs:35-36` | Match. |
| Switch border and knob visibility | `UI/Controls/Toggles/TogglePaint.cs:32-48`; `UiToggle.cs:192-201` | `SelectionFace.cs:60-63` | Same color roles and states. Product applies `Contrast.EnsureOn` to border and thumb; low-contrast palette colors may be adjusted to meet the mark contrast target. |
| Fluent marks: 1.5 px stroke and round caps | `Theme/Marks.cs:11-20`; `UI/Controls/Inputs/NumberField.cs:108-115` | `Marks.cs:7`; `SelectionFace.cs:29,66` | Match. |
| Segmented face: 32 px high, 32 px min width, 14 px horizontal body inset, contiguous options; reserve bold width | `Theme/ToggleTokens.cs:7-8`; `UI/Controls/Toggles/SegmentedControl.cs:116-139` | `SegmentedControl.cs:20-28` | Match. Both reserve semibold label width under regular selected/unselected text. |
| Segment hit height 40 px; chip hit height 32 px; focus ring 2 px with 4 px outset | `Theme/ToggleTokens.cs:7,11`; `UI/Controls/Toggles/SegmentedControl.cs:144-153`; `ChipGroup.cs:112-129` | `SegmentedControl.cs:26,35`; lab ChipGroup has no final prototype | Segment matches. Chip sizing is the planned product adaptation; lab's multi-select concept is derived from its segment face. |
| Segment keyboard navigation: Left/Right/Home/End | `UI/Controls/Toggles/SegmentedControl.cs:167-182` | `SegmentedControl.cs:37` | Match. Chip multi-select ignores group arrow navigation, as specified. |
| Focus ring is keyboard navigation only; 83 ms | `UI/Controls/Toggles/SegmentedControl.cs:162-163,201-209`; `ChipGroup.cs:146-147,178-185`; `UiToggle.cs:97-98,168-177` | `SegmentedControl.cs:35`; `SelectionFace.cs:48` | Match. Focus triggers and durations match. Switch uses `Win11Exit` in both directions, matching lab; segment focus omits an easing argument like lab and uses the same default `EaseOut`. |
| Focus and state timing/easing | Product `Motion/MotionTokens.cs:14-18`; callers in toggle/input sources below | lab `SegmentedControl.cs:31,35,43`; `TextField.cs:67-70`; `NumberBox.cs:48,53-54`; `Slider.cs:47-48` | Durations map correctly: `HoverWash`/`Win11Faster` = 83 ms, `Win11Fast` = 167 ms. Text, number, slider, switch and segment easing choices match. Product marks focus and hover fades `decorative: false` where shown so essential feedback still runs under reduced motion; other transitions follow the app's reduced-motion rule. |
| Switch filled wash .12/.24; hover/pressed ink wash .14/.11 and .28/.24; selected tint .30/.24 | `Theme/ToggleTokens.cs:12-14`; `Theme/Paint.cs:11-12`; `UI/Controls/Toggles/TogglePaint.cs:11-39`; `SegmentedControl.cs:157-160,185-199`; `ChipGroup.cs:142-144,164-176` | `ProposedPaint.cs:9-10,21-23`; `SegmentedControl.cs:26,31,43` | Match. Toggle/segment/chip palette strengths are shared through theme paint; segment and chip labels also account for current tint/wash to keep contrast. |
| Segment slide: 167 ms; chip tint: 167 ms on, 83 ms off | `UI/Controls/Toggles/SegmentedControl.cs:259-271`; `ChipGroup.cs:151-162`; `Motion/MotionTokens.cs:14-15` | `SegmentedControl.cs:43`; tint transition in proposed multi segment `SegmentedControl.cs:26,36` | Match. Chip uses the specified separate fade durations. |
| Disabled state: whole control fades to .5 over 160 ms | `Theme/Paint.cs:28`; `Motion/MotionTokens.cs:23`; `UI/Controls/Toggles/UiToggle.cs:180-189`; `SegmentedControl.cs:290-299`; `ChipGroup.cs:194-203`; input disabled methods | `ProposedPaint.cs:27-33` (updated decision 26); `SelectionFace.cs:45`; `TextField.cs:52`; `NumberBox.cs:35`; `Slider.cs:40` | Match to the later approved reversal in the lab copy: `.5` opacity and 160 ms. Product fields also use the whole-control fade. |
| Text face: 32 px high, 1 px border; editor 30 px high/min-width 40; 10 px text inset; 32 px clear cell | `Theme/FieldTokens.cs:7-8`; `UI/Controls/Inputs/TextField.cs:34-52` | `TextField.cs:24,29-39` | Match. Product hides the clear cell's column when absent, following the spec; lab reserves a zero-width column. |
| Fluent Search/Dismiss glyphs: 20 px in 32 px cells | `Theme/FieldTokens.cs:8`; `UI/Controls/Inputs/TextField.cs:42-49,67-70`; `UI/Controls/GlyphIcon.cs:12-15,35-39` | `TextField.cs:33-36,64` | Glyph size matches: product passes 20 px and lab requests 20 px. Product `GlyphIcon` measures a 22 px box (`GlyphIcon.cs:35-39`) for optical clearance, centered in the same 32 px cell; this changes allocation, not requested glyph size. |
| Text focus line: 2 px accent at bottom; clear wash 83 ms; Enter/Esc behavior | `Theme/FieldTokens.cs:7`; `UI/Controls/Inputs/TextField.cs:50-58,73-108` | `TextField.cs:38,45,68,70` | Match. Product retains stock TextBox editing and implements the same commit/clear behavior. |
| Number face: 32 px high; editor 30 px, min-width 56; 12 px (`Space.M`) left inset; zero effective editor padding; 32 px steppers | `Theme/FieldTokens.cs:7,9`; `UI/Controls/Inputs/NumberField.cs:37-50,108-115` | `NumberBox.cs:22-29,42,47` | Match after accounting for lab `StripStockChrome` resetting constructor right padding to zero (`NumberBox.cs:42`). Product editor padding is zero (`NumberField.cs:41`). Configurable format and range are approved spec extensions. |
| Number bottom line: 2 px; invalid wash .12; Up/Down, PgUp/PgDn, Enter commits, Esc reverts | `Theme/FieldTokens.cs:7,9`; `UI/Controls/Inputs/NumberField.cs:46-60,91-106` | `NumberBox.cs:26-34,53-54` | Match. The line is laid out at the inner bottom of the 32 px clipped face in both versions (`NumberField.cs:47-48`; lab `NumberBox.cs:27-29`). Product validation uses 167 ms `Win11Enter`; focus line uses 83 ms `Win11Exit`, matching lab. State-aware field paint keeps the line, border and hint visible over error and hover states (`NumberField.cs:91-103`; `FieldPaint.cs:13-22`). |
| Stepper wash/repeat | `Motion/MotionTokens.cs:14-15,23`; `Theme/FieldTokens.cs:14`; `UI/Controls/Inputs/NumberField.cs:118-136` | `NumberBox.cs:48-49` | Match. Wash is 83 ms with directional `Win11Enter`/`Win11Exit`; press applies immediately. Product repeat delay/interval are named tokens (400/70 ms); lab uses the same initial delay and repeat. |
| Slider rail 180 × 32; visible track 150 px (4 px thick, 15 px inset); thumb 18 + 1 px border; dots 12/14/10; ring 26 + 2 px | `Theme/FieldTokens.cs:11-13`; `UI/Controls/Inputs/SliderField.cs:34-45,87-103` | `Slider.cs:22-27` | Geometry matches. Product applies mark contrast checks to track, fill and dot; this can change colors in low-contrast palettes. Product range and step are configurable as approved. |
| Slider ticks: 5 marks, 5 px long; labels at evenly spaced values | `Theme/FieldTokens.cs:13-14`; `UI/Controls/Inputs/SliderField.cs:46-52,87-98` | `Slider.cs:32-34,46` | Geometry/count match. Product derives the five labels from the spec range, while the lab prototype is fixed at 0, 25, 50, 75, 100; this is the approved min/max extension. Labels use the text contrast role. |
| Slider keys and focus: Left/Right, PgUp/PgDn, Home/End; keyboard-only ring; dot/ring animation | `UI/Controls/Inputs/SliderField.cs:53-58,108-110`; `Motion/MotionTokens.cs:14-15` | `Slider.cs:36-39,47-48` | Match. Keys and 83 ms durations/easings match. |
