# A51-hover-helper-r6: slice 3 of 4, text field and clear, number, slider

Tier: Medium
State: building
Branch: `refactor/A51-hover-helper` in `.claude/worktrees/refactor/A51-hover-helper`
Planned on: 59dd537ba3424ce2399ee7e5e4f1a27b3f4411be

## Request
The item card `.coord/tasks/A51-hover-helper.md` holds the goal and rules. One shared helper (`UI/Controls/PointerState.cs`) decides rest, hover, pressed, disabled; each control keeps drawing its own look. This run does slice 3 only.

## Findings
`TextField` (and its clear button), `NumberField` (steppers) and `SliderField` already use the helper (committed) but have no tests of their own. Slices 1 and 2 are committed: the gate passes with 52 tests. Compare with their code before the move: `git diff 59dd537b -- product/AntiNotepad/UI/Controls/Inputs`. `SelfTest/Controls.Inputs.cs` raises pointer events at these controls.

What the last slice taught:
- `dotnet test` on this project exits 0 and runs no tests. Build it (`dotnet build product/AntiNotepad.Tests -c Debug -o build/A51-hover-helper-codex -m:1`), then run `AntiNotepad.Tests.exe` there; `-method "*Name*"` filters.
- A combined test stops at its first failed assertion, so break one behavior at a time.
- Removing only the helper's detach handler leaves removal tests green, because other events also clear. Break removal so the highlight really stays.
- A reversal test that reads paint right after the pointer moves, with a tolerance as wide as the whole wash, stays green when the fade jumps. Read after a frame (or drive frames with `Anim.FrameDriverForTesting`, as `SharedButtonReversesMidFadeFromCurrentPaint` does), use a tolerance well under the wash range, and show it failing with a jump.

## Plan
- **After:** every scenario below has a test for the text field, its clear button, the number steppers and the slider, each seen failing with that behavior broken, then passing.
  - 1. Click and stay (hover, click, do not move): hover remains.
  - 2. Release over; drag off then release; capture loss with the pointer on and away; removal while pressed; parent disabled while hovered or pressed.
  - 3. Selected or focused plus hover (text field: no hover wash while focused or read-only); forced preview states; mid-fade reversal that fails on a jump as well as on a missing fade.
  - 4. Number: press and hold repeats, and stops on release, drag off, capture loss, disable and removal. Slider: dragging outside the rail keeps changing the value and keeps the dragging look until release.
  - 5. Keyboard behaves and paints the same as before the move. If the helper changes it, fix the product so it matches the old behavior.
  Where a scenario does not apply to a control, say why.

Send real input through the headless window; assert what is painted or the value. To prove a test can fail, break the product behavior temporarily, record the failing output, restore it, and confirm `git diff` shows no leftover.

Fade tests on brush transitions must reuse the `Tick` helper pattern in `BrushTransitionReversesFromCurrentPaint`: each step calls `window.InvalidateVisual()` and `Dispatcher.UIThread.RunJobs()` before `ForceRenderTimerTick()`.

## Files
Codex:
- `product/AntiNotepad.Tests/HoverControlTests.Inputs.cs` (new; `public partial class HoverControlTests`, reuse its helpers)
- `product/AntiNotepad.Tests/HoverControlTests.cs`
- `product/AntiNotepad/UI/Controls/PointerState.cs`
- `product/AntiNotepad/UI/Controls/Inputs/TextField.cs`
- `product/AntiNotepad/UI/Controls/Inputs/NumberField.cs`
- `product/AntiNotepad/UI/Controls/Inputs/SliderField.cs`
- `product/AntiNotepad.Tests/HoverWiringGuard.cs`

Change product files only if a new test exposes a real defect. No file over 600 lines.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 1 to 5: slice 3 | Each seen failing, then all pass |

## For Codex
Role: terra (`docs/agents.md`). Never switch, merge or commit. Read `AGENTS.md`, `.claude/rules/coding.md`, then the Files.
- Never launch or kill the AntiNotepad app. Set `AVALONIA_TELEMETRY_OPTOUT=1` and `TESTINGPLATFORM_TELEMETRY_OPTOUT=1`. Do NOT run `tools/gate.ps1`: Claude runs the gate after you.
- Keep all existing tests passing. Never edit an existing check's expectation, any card or brief, or STATUS. Offline only.
- One statement per line in C# (the gate checks formatting).
- Finish the whole list before ending. **Stop** only if a change outside Files is needed or a third major product fix is needed.
- Print `[STEP 1 START]` and, when the list is done, `[STEP 1 DONE]`.

Report `.coord/reports/A51-hover-helper-r6.md`, short: a table of control by scenario (covered and fail output seen, covered but never seen failing, or not applicable and why); product changes; what is untested.
