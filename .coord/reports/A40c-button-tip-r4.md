# A40c-button-tip-r4

## 1 Summary

Implemented the locked Filled colors and the lab's final button and tooltip values. `FilledFill.Calculate` produces all 22 specified rows within one RGB channel, and the lowest measured contrast is 4.5098:1 against `#111111`. The custom accent check passes in both modes.

## 2 Change list

| File | Change | Plan |
| --- | --- | --- |
| `product/AntiNotepad/Theme/FilledFill.cs` | Added a UI-free OKLCH pastel lift and tuned rest/hover/pressed color function. | Use the locked option F algorithm. |
| `product/AntiNotepad/Theme/ButtonTokens.cs`, `Theme/Contrast.cs`, `UI/Controls/Buttons/ButtonPaint.cs` | Added `#111111` Filled text, changed the RGB mix steps, shared the selected tint, and removed the unused multi-fill `OnAccent` overload. | Keep Filled text fixed across every state. |
| `product/AntiNotepad/UI/Controls/Buttons/UiButton.cs`, `UI/Kit.cs`, `UI/Controls/GlyphIcon.cs` | Set icon glyphs to 20 px, radius to 4 px, added 40 px opt-in target, and implemented the Tab-only focus ring with an 83 ms fade. | Match the lab's button geometry and focus behavior. |
| `product/AntiNotepad/Theme/TooltipTokens.cs`, `UI/Controls/Tooltips/Tip.cs` | Removed the fixed shortcut column and reserve the shortcut's measured width plus the 16 px gap. | Match the lab's measured tooltip layout; preserve keyboard and disabled tooltip behavior. |
| `product/AntiNotepad/SelfTest/Controls.Buttons.cs`, `SelfTest/Contrast.cs`, `SelfTest/Controls.Tooltips.cs` | Added the 22-row hex and contrast sweep, custom accent coverage, and checks for geometry, motion, selection and measured tooltip sizing. | Verify the locked values offline. |
| `product/AntiNotepad/SelfTest/Bar.cs`, `SelfTest/UI.cs` | Updated existing assertions that expected an 8 px icon radius and the stock focus adorner. | Keep adjacent shared-control checks aligned with the new 4 px radius and animated ring layer. |
| `product/AntiNotepad/SelfTest/Design.cs` | Updated the deterministic visual snapshot hash after the button geometry and focus-ring changes. | Keep the design snapshot check current. |
| `docs/design-contract.md` | Regenerated token tables with `check-design-contract.ps1 -Write`. | Record the current button and tooltip tokens. |

`tools/size-exceptions.tsv` is unchanged.

## 3 Behavior changes

- Filled rest, hover and pressed now come from one pure function. Light mode starts with the 25% OKLCH pastel lift (lightness toward `.86`, chroma toward at most `.09`); dark Pink starts 6% toward white. Both modes only lighten rest further as needed for all three states to reach 4.5:1 against `#111111`.
- Filled text uses the `ButtonTokens.FilledText` token (`#111111`) in every mode and state. The raw palette accents, including Paper `#AF5B00` and Ink `#FFA554`, and the caret colors remain unchanged. High-contrast palettes are excluded from the Filled sweep and were not edited.
- Selected plain/outlined and tonal fills now share one tint pair: `.30` in dark mode and `.24` in light mode.
- Icon buttons use a 20 px glyph, a 4 px radius and a 32 px default target. Callers can opt into the 40 px target with `ButtonTokens.LargeTarget`.
- The focus ring fades over 83 ms and appears only after Tab navigation. Tooltip keyboard focus, disabled-control display, measured shortcut width and the 16 px gap are retained. Shortcut measurement falls back to zero width only when the headless selftest has no Avalonia font manager; the UI path measures the text.
- Hover wash stays at 83 ms, pointer/key press stays immediate, and disabled controls retain the existing 50% face opacity and 160 ms fade.

## 4 Out-of-scope files

Two adjacent selftests were updated because they asserted the superseded icon radius and stock focus adorner. The gate accepted both under the item card's rework scope. No size maximum was raised.

## 5 Plan deviations

The lab's shortcut measurement is guarded for headless selftests, where Avalonia's font manager is not registered. When available, the shortcut is measured directly and its desired width is reserved just as in the lab.

## 6 Contracts

`pwsh -NoProfile -File tools/check-design-contract.ps1 -Write` regenerated the contract tables. The gate's contract check passes. The selftest reports 57 contract rows: 55 pass, one manual and one deferred.

## 7 Lens review

No independent lens review was run on this worker pass.

## 8 Checks run

- `dotnet build product/AntiNotepad -c Debug -o build/A40c-button-tip-check -p:NuGetAudit=false`: pass, 0 warnings and 0 errors.
- `build/A40c-button-tip-check/AntiNotepad.exe --selftest`: `SELFTEST PASS`; all 22 locked rows match within one RGB channel, minimum contrast is 4.5098:1, and the custom accent passes in both modes.
- `pwsh -NoProfile -File tools/check-design-contract.ps1 -Write`: pass.
- `pwsh -NoProfile -File tools/gate.ps1 -Task A40c-button-tip-r4 -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline`: `GATE: PASS`. Build, selftest, seam, tokens, contract, format, scope and size pass. Offline NuGet audit was disabled for the build only.

## 9 Hand checks for the user

Not run; this round is offline-only. The visible lab comparison and keyboard/tooltip checks remain for the hand-test phase.

## 10 Lab match

| Constant | Product (file:line) | Lab (file:line) | Match |
| --- | --- | --- | --- |
| Icon-only radius 4 | `Theme/ButtonTokens.cs:25`, `Theme/Shape.cs:8` | `Proposed/ActionButton.cs:62`, `Kit/Shape.cs:8` | Match. |
| Icon glyph 20 px | `Theme/ButtonTokens.cs:24`, `UI/Controls/Buttons/UiButton.cs:201` | `Proposed/ActionButton.cs:54` | Match. |
| Target 32 default, 40 opt-in | `Theme/ButtonTokens.cs:22-23`, `Theme/ChromeTokens.cs:19`, `UI/Kit.cs:21` | `Proposed/ActionButton.cs:28,69`, `Kit/ChromeTokens.cs:19` | Match. |
| Focus ring fade 83 ms, Tab only | `UI/Controls/Buttons/UiButton.cs:90,95`, `Motion/MotionTokens.cs:14-15` | `Proposed/ActionButton.cs:65,94`, `Proposed/ActionButton.States.cs:46` | Match. |
| One selected-tint pair `.30` dark / `.24` light | `Theme/ButtonTokens.cs:33`, `UI/Controls/Buttons/ButtonPaint.cs:51,60` | `Proposed/ProposedPaint.cs:22-23` | Match. |
| Tooltip on keyboard focus and disabled controls | `UI/Controls/Tooltips/Tip.cs:47,52` | `Proposed/Tip.cs:49,52` | Match; keyboard navigation includes Tab and directional focus. |
| Shortcut gap 16, measured width | `Theme/TooltipTokens.cs:13`, `UI/Controls/Tooltips/Tip.cs:75,134` | `Proposed/Tip.cs:23` | Match. |
| Disabled face at 50%, fading 160 ms | `Theme/Paint.cs:26`, `UI/Controls/Buttons/UiButton.cs:109,115,126`, `Motion/MotionTokens.cs:23` | `Proposed/ProposedPaint.cs:28`, `Proposed/ActionButton.cs:82-83,93`, `Kit/MotionTokens.cs:22` | Match; this behavior was already built. |
| Hover wash 83 ms; press immediate | `Motion/MotionTokens.cs:14-15`, `UI/Controls/Buttons/UiButton.cs:126,134,141` | `Kit/MotionTokens.cs:14`, `Proposed/ActionButton.States.cs:35,42,44` | Match. |

Lab sources were re-read from `C:/Users/Neel/AppData/Local/Claude-Data/claude_pzs8sxrjxfjjc/side-session-notes/local_fdc34f74-a5e0-4f81-8dcc-558ec877a463/control-lab/lab/Proposed/` and `lab/Kit/`.
