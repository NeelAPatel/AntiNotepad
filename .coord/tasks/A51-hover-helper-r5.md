# A51-hover-helper-r5: slice 2 of 4, toggle, segmented, chips

Tier: Medium
State: building
Branch: `refactor/A51-hover-helper` in `.claude/worktrees/refactor/A51-hover-helper`
Planned on: 59dd537ba3424ce2399ee7e5e4f1a27b3f4411be

## Request
The item card `.coord/tasks/A51-hover-helper.md` holds the goal and rules. One shared helper (`UI/Controls/PointerState.cs`) decides rest, hover, pressed, disabled; each control keeps drawing its own look. This run does slice 2 only.

## Findings
`UiToggle`, `SegmentedControl` and `ChipGroup` already use the helper (committed) but have no tests of their own. Slice 1 is committed: the gate passes with 34 tests in `HoverControlTests.cs` and others. Compare with their code before the move: `git diff 59dd537b -- product/AntiNotepad/UI/Controls/Toggles`.

## Plan
- **After:** every scenario below has a test for the toggle, segmented control and chips, each seen failing with that behavior broken, then passing.
  - 1. Click and stay (hover, click, do not move): hover remains.
  - 2. Release over; drag off then release; capture loss with the pointer on and away; removal while pressed; parent disabled while hovered or pressed.
  - 3. Selected or on plus hover; forced preview state where the control has one; mid-fade reversal. Where one does not apply, say why.
  - 4. Keyboard press paints the same as before the move, with the pointer away and with the pointer over. If the helper changes it, fix the product so it matches the old behavior.

Send real input through the headless window; assert what is painted. To prove a test can fail, break the product behavior temporarily, record the failing output, restore it, and confirm `git diff` shows no leftover.

Fade tests must reuse the `Tick` helper pattern in `BrushTransitionReversesFromCurrentPaint`: each step calls `window.InvalidateVisual()` and `Dispatcher.UIThread.RunJobs()` before `ForceRenderTimerTick()`. Without it the headless clock stops partway through a fade.

## Files
Codex:
- `product/AntiNotepad.Tests/HoverControlTests.cs`
- `product/AntiNotepad/UI/Controls/PointerState.cs`
- `product/AntiNotepad/UI/Controls/Toggles/UiToggle.cs`
- `product/AntiNotepad/UI/Controls/Toggles/SegmentedControl.cs`
- `product/AntiNotepad/UI/Controls/Toggles/ChipGroup.cs`
- `product/AntiNotepad.Tests/HoverWiringGuard.cs`

Change product files only if a new test exposes a real defect.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 1, 2, 3, 4: slice 2 | Each seen failing, then all pass |

## For Codex
Role: terra (`docs/agents.md`). Never switch, merge or commit. Read `AGENTS.md`, `.claude/rules/coding.md`, then the Files.
- Never launch or kill the AntiNotepad app. Set `AVALONIA_TELEMETRY_OPTOUT=1`; build the test project with `-m:1` and run its exe. Do NOT run `tools/gate.ps1`: Claude runs the gate after you.
- Keep all existing tests passing. Never edit an existing check's expectation, any card or brief, or STATUS. Offline only.
- One statement per line in C# (the gate checks formatting).
- Finish the whole list before ending. **Stop** only if a change outside Files is needed or a third major product fix is needed.
- Print `[STEP 1 START]` and, when the list is done, `[STEP 1 DONE]`.

Report `.coord/reports/A51-hover-helper-r5.md`, short: a table of control by scenario (covered and fail output seen, covered but never seen failing, or not applicable and why); product changes; what is untested.
