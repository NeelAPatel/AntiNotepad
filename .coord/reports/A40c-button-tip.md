# A40c-button-tip

## 1 Summary

Completed the shared `UiButton` recipe and `Tip` wrapper. The requested contract limits now match the file sizes; the contract and final offline gate pass. The lab audit also caught a product mismatch in disabled buttons: the button body now fades as one face to 50% opacity over 160 ms, and the selftests reflect that behavior.

## 2 Change list

| File:lines | What | Plan line |
| --- | --- | --- |
| `product/AntiNotepad/UI/Controls/Buttons/ButtonPaint.cs:11-75`; `ButtonSpec.cs:8-36`; `ButtonStyle.cs:4-8`; `UiButton.cs:22-251` | One recipe for Plain, Outlined, Filled and Tonal, including state washes, focus, toggled pin, and the shared disabled face. Replaces `UI/Chrome/Buttons/ChromeButton.cs` and its spec. | One button builder and four appearances. |
| `product/AntiNotepad/Theme/ButtonTokens.cs:20-34`; `Theme/Contrast.cs:41-45`; `Theme/Palette.cs:34,46` | Added locked paint steps and geometry; implements on-accent text contrast and the Paper/Ink amber pair. | Locked state steps and one hue per accent role. |
| `product/AntiNotepad/UI/Controls/Tooltips/Tip.cs:21-132`; `Theme/TooltipTokens.cs:7-18` | Adds the shared stock-ToolTip wrapper, card, shadow room, delay, keyboard focus and disabled-anchor behavior. | One `Tip` wrapper for all sites. |
| `product/AntiNotepad/Editor/PadView.cs:762`; `UI/PadBar.cs:159,237`; `UI/PadMenu.cs:144`; `UI/PadWindow.Bar.cs:91`; `UI/PadWindow.Layout.cs:449`; `UI/SettingsParts.cs:523`; `UI/SettingsWindow.cs:280,312` | Routes the eight existing tooltip sites through `Tip`; button callers use the shared builder. `UI/Kit.cs` keeps thin callers. Settings glyphs use the new controls namespace. | Replace the eight tooltip sites and existing button callers. |
| `product/AntiNotepad/SelfTest/Controls.Buttons.cs:13-144`; `SelfTest/Controls.Tooltips.cs:16-84`; `SelfTest/Bar.cs:94-130`; `SelfTest/Contracts.cs:32-42,297`; `SelfTest/Design.cs:21` | Checks the appearance steps, 72 palette/accent combinations, disabled face opacity, tooltips, contract rows and updated design snapshot. | Selftests and contract rows. |
| `docs/design-contract.md:17,61-62,100-106`; `tools/size-exceptions.tsv:6,9`; `product/AntiNotepad/UI/SettingsWindow.cs:1-1016` | Regenerated contract tables; PadWindow.Layout max is 895 (was 903). SettingsWindow is 1,016 lines against its 1,016 max; neither limit was raised. | Contract rows and size bounds. |

## 3 Behavior changes

Buttons now share the locked wash values, use 83 ms hover transitions, preserve a 32 px face, and use one contrast-checked filled-text rule. Disabled buttons dim the full face to 50% over 160 ms and lose focusability. Pin-on uses the Tonal backwash with the 110-alpha glyph. All eight tooltip sites now share a 450 ms delay and the same card and keyboard behavior. Paper defaults to `#AF5B00`; Ink defaults to `#FFA554`.

## 4 Out-of-scope files

None. The final gate reports 30 changed files, all allowed by the brief's loose scope.

## 5 Plan deviations

- The first gate attempt found stale selftest expectations for glyph-only disabled opacity and the prior design hash. Updated `SelfTest/Bar.cs` and `SelfTest/Design.cs`, then ran the final gate successfully.
- The product follows the approved written principles for an 8 px icon radius and a 160 ms disabled fade. The current lab prototype code instead uses a 4 px radius on its icon-only face and applies disabled opacity immediately. Those prototype discrepancies are explicitly marked in section 10; the external lab source was not edited.
- No app hand test or speed run was performed because this run was instructed not to launch AntiNotepad.

## 6 Contracts

Added `shared-button-recipe` and `shared-tooltip-card` contract rows. Final selftest reports 57 contract rows: 55 pass, 1 manual and 1 deferred. The new button and tooltip checks pass.

## 7 Lens review

Worker self-review: checked the state paint, disabled transition, button and tooltip call sites, and layer constraints. No independent lens review was run for this worker task.

## 8 Checks run

- `pwsh -NoProfile -File tools/check-design-contract.ps1 -Write`: `CONTRACT tables regenerated`; the final gate's contract step passed.
- Initial gate attempt: selftest failed on the old disabled-state assertion and design hash. Updated those expectations before final verification.
- Final command: `pwsh -NoProfile -File tools/gate.ps1 -Task A40c-button-tip -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline`.

```text
GATE: PASS
Offline: WARN - NuGet audit disabled for this build only
Survival: PASS - survival.py exit 0
Build: PASS - dotnet exit 0, 0 warning(s), 0 error(s)
Selftest: PASS - exe exit 0; contains SELFTEST PASS
Seam: PASS - check-platform-seam.ps1 exit 0
Tokens: PASS - check-design-tokens.ps1 exit 0
Contract: PASS - check-design-contract.ps1 exit 0
Format: PASS - 26 changed C# file(s), no format problems on changed lines; 0 older one(s) ignored
Scope: PASS - 30 changed file(s); all are allowed by the brief (loose scope)
LoopLint: SKIP - no loop files changed
Size: PASS - no changed product C# file crossed 600 lines or grew by more than 25 while already over it
Cleanup: PASS - removed only the task build and data folders under build/
```

## 9 Hand checks for the user

Not run here. In the dev copy, compare the light and dark button state grid with the lab; check the pin backwash; visit all eight tooltip sites; confirm Tab opens a tooltip and Esc closes it.

## 10 Lab match

Lab source paths below are relative to the `control-lab/lab` root; principle and decision paths are relative to `docs/research/control-library`. The written button principles are the approved target where current prototype code differs.

| Constant | Product (file:line) | Lab (file:line) | Match |
| --- | --- | --- | --- |
| Plain/Outlined hover wash: dark 14%, light 11% | `Theme/ButtonTokens.cs:27`; `UI/Controls/Buttons/ButtonPaint.cs:55-61` | `Proposed/ProposedPaint.cs:8,21` | Match |
| Plain/Outlined pressed wash: dark 28%, light 24% | `Theme/ButtonTokens.cs:28`; `UI/Controls/Buttons/ButtonPaint.cs:55-61` | `Proposed/ProposedPaint.cs:9,22` | Match |
| Plain/Outlined selected wash: dark 38%, light 36% | `Theme/ButtonTokens.cs:29`; `UI/Controls/Buttons/ButtonPaint.cs:55-61` | `Proposed/ProposedPaint.cs:10,23` | Match |
| Filled mix: 12% hover, 24% pressed, away from on-accent text | `Theme/ButtonTokens.cs:30`; `UI/Controls/Buttons/ButtonPaint.cs:41-51` | `Proposed/ProposedPaint.cs:12,30-35` | Match |
| Tonal rest: dark 18%, light 14% | `Theme/ButtonTokens.cs:31`; `UI/Controls/Buttons/ButtonPaint.cs:64-70` | `Proposed/ProposedPaint.cs:13,24-27` | Match |
| Tonal hover: dark 34%, light 30% | `Theme/ButtonTokens.cs:32`; `UI/Controls/Buttons/ButtonPaint.cs:64-70` | `Proposed/ProposedPaint.cs:14,24-27` | Match |
| Tonal pressed: dark 52%, light 48% | `Theme/ButtonTokens.cs:33`; `UI/Controls/Buttons/ButtonPaint.cs:64-70` | `Proposed/ProposedPaint.cs:15,24-27` | Match |
| Tonal selected: dark 60%, light 60% | `Theme/ButtonTokens.cs:34`; `UI/Controls/Buttons/ButtonPaint.cs:64-70` | `Proposed/ProposedPaint.cs:16,20` | Match |
| Hover wash 83 ms in and out; press immediate | `Motion/MotionTokens.cs:14-15`; `UI/Controls/Buttons/UiButton.cs:99-120` | `Kit/MotionTokens.cs:14`; `Proposed/ActionButton.States.cs:32-42`; `rules/LOCKED-DECISIONS.md:29` | Match; decision 20 sets 83 ms both ways. |
| Disabled fade: 160 ms | `Motion/MotionTokens.cs:23`; `UI/Controls/Buttons/UiButton.cs:86-104` | `Kit/MotionTokens.cs:22`; `principles/BUTTON-PRINCIPLES.md:42`; `Proposed/ActionButton.cs:87` | Written principle matches; prototype applies opacity immediately. |
| Face height 32 px | `Theme/ChromeTokens.cs:19`; `UI/Controls/Buttons/ButtonSpec.cs:29-30` | `Kit/ChromeTokens.cs:19`; `Proposed/ActionButton.cs:48` | Match |
| Icon radius 8 px | `Theme/ButtonTokens.cs:21`; `UI/Controls/Buttons/ButtonSpec.cs:31` | `Kit/ChromeTokens.cs:44`; `principles/BUTTON-PRINCIPLES.md:27`; `Proposed/ActionButton.cs:59` | Approved principle says 8; proposed icon-only prototype uses `Shape.Control` (4). Prototype mismatch. |
| Text radius 4 px | `Theme/ButtonTokens.cs:22`; `UI/Kit.cs:25` | `Kit/Shape.cs:8`; `Proposed/ActionButton.cs:59` | Match |
| Focus ring: 2 px Ink at .9 opacity, inset 1 px | `UI/Controls/Buttons/UiButton.cs:56-62`; `Theme/Paint.cs:27`; `Theme/Shape.cs:11` | `Proposed/ActionButton.cs:61`; `Kit/Paint.cs:27`; `Kit/Shape.cs:11` | Match |
| Disabled face opacity .5 | `Theme/Paint.cs:26`; `UI/Controls/Buttons/UiButton.cs:86-104` | `Kit/Paint.cs:26`; `Proposed/ActionButton.cs:87` | Match |
| Pin backwash uses Tonal rest; glyph alpha 110 | `Theme/ButtonTokens.cs:31`; `UI/Controls/Buttons/UiButton.cs:24-25,184`; `Theme/Paint.cs:49` | `Proposed/SpecialButton.cs:73-84`; `Kit/Paint.cs:49` | Match |
| Tooltip card radius 4 px | `UI/Controls/Tooltips/Tip.cs:88-94`; `Theme/Shape.cs:8` | `Proposed/Tip.cs:32`; `Kit/Shape.cs:8` | Match |
| Tooltip padding 10/6/10/7 px | `Theme/TooltipTokens.cs:17`; `UI/Controls/Tooltips/Tip.cs:92` | `Proposed/Tip.cs:18` | Match |
| Tooltip card max width 320 px | `Theme/TooltipTokens.cs:9`; `UI/Controls/Tooltips/Tip.cs:70-71,132` | `Proposed/Tip.cs:17,21` | Match |
| Tooltip margins 8/2/8/12 px | `Theme/TooltipTokens.cs:10-11`; `Theme/Shape.cs:23`; `UI/Controls/Tooltips/Tip.cs:90-92` | `Proposed/Tip.cs:17,32`; `Kit/Shape.cs:23` | Match |
| Tooltip gap 4 px | `Theme/TooltipTokens.cs:12`; `UI/Controls/Tooltips/Tip.cs:46` | `Proposed/Tip.cs:47` | Match |
| Tooltip delay 450 ms | `Motion/TimingTokens.cs:7`; `UI/Controls/Tooltips/Tip.cs:44` | `Kit/TimingTokens.cs:7`; `Proposed/Tip.cs:46` | Match |
| Accent pair: Paper `#AF5B00`, Ink `#FFA554` | `Theme/Palette.cs:34,46` | `Kit/Palette.cs:34,46`; `rules/LOCKED-DECISIONS.md:27` | Match |
| On-accent text: white in light mode, dark in dark mode; use the better black/white option if below 4.5:1 | `Theme/Contrast.cs:41-45`; `UI/Controls/Buttons/ButtonPaint.cs:20-22,49-51` | `Proposed/ProposedPaint.cs:30`; `rules/LOCKED-DECISIONS.md:27` | Match |
