# A51-hover-helper-r4: slice 1 retry, missing tests for shared button, row button, toast

Tier: Medium
State: building
Branch: `refactor/A51-hover-helper` in `.claude/worktrees/refactor/A51-hover-helper`
Planned on: 59dd537ba3424ce2399ee7e5e4f1a27b3f4411be

## Request
The item card `.coord/tasks/A51-hover-helper.md` holds the goal and rules. This run finishes slice 1 only.

## Findings
Round r3 fixed both bugs (capture loss dropped hover; keyboard press overwritten) and is committed. The gate passes with 10 tests outside your sandbox. What is missing is coverage: most of the plan's scenarios for these three controls have no test and no fail-then-pass proof.

## Plan
- **After:** every scenario below has a test for the shared button (`UiButton`), row button (`RowButton`) and toast Undo, each seen failing with that behavior broken.
  - 1. Release over the control; drag off then release; capture loss with the pointer on (hover stays) and away (rest); removal from the tree while pressed; parent disabled while hovered or pressed.
  - 2. Keyboard press: shared button shows pressed and clears on key up, focus loss and disable. Row button keeps its old rule (pressed only with the pointer over it). Toast Undo: test its current behavior.
  - 3. Where the control has it: selected or toggled plus hover, forced preview state, mid-fade reversal. Where it does not, say so in the report with the reason.

Send real input through the headless window (`MouseMove`, `MouseDown`, `KeyPress`); do not set the state directly. Assert what is painted. To prove a test can fail, break the product behavior temporarily, record the failing output, restore it, and confirm `git diff` shows no leftover.

## Files
Codex:
- `product/AntiNotepad.Tests/HoverControlTests.cs`
- `product/AntiNotepad/UI/Controls/PointerState.cs`
- `product/AntiNotepad/UI/Controls/Buttons/UiButton.cs`
- `product/AntiNotepad/UI/Controls/Buttons/RowButton.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/Toast.cs`

Change product files only if a new test exposes a real defect.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | After 1, 2, 3: tests for the three controls | Each seen failing, then all pass |

## For Codex
Role: terra (`docs/agents.md`). Never switch, merge or commit. Read `AGENTS.md`, `.claude/rules/coding.md`, then the Files.
- Never launch or kill the AntiNotepad app. Set `AVALONIA_TELEMETRY_OPTOUT=1`; build the test project with `-m:1` and run its exe. Do NOT run `tools/gate.ps1`: its test step fails in your sandbox; Claude runs the gate after you.
- Never edit an existing check's expectation, any card or brief, or STATUS. Offline only.
- Finish the whole list before ending. **Stop** only if a change outside Files is needed or a third major product fix is needed.
- Print `[STEP 1 START]` and, when the list is done, `[STEP 1 DONE]`.

Report `.coord/reports/A51-hover-helper-r4.md`, short: a table of control by scenario (covered, fail output seen, or not applicable and why); product changes; what is untested.
