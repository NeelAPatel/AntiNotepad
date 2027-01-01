# A51-hover-helper-r3: slice 1 of 4, helper, shared button, row button, toast

Tier: Medium
State: building
Branch: `refactor/A51-hover-helper` in `.claude/worktrees/refactor/A51-hover-helper`
Planned on: 59dd537ba3424ce2399ee7e5e4f1a27b3f4411be

## Request
The item card `.coord/tasks/A51-hover-helper.md` holds the goal and rules. One shared helper (`UI/Controls/PointerState.cs`) decides rest, hover, pressed, disabled; each control keeps drawing its own look. This run does slice 1 only.

## Findings
The tree already holds the helper and every control moved to it, uncommitted. Earlier runs stopped because one run covered too much.
- **Bug A:** `PointerState` turns hover off on capture loss. Every normal click ends in capture loss, so the highlight vanishes while the pointer is still on the control (reproduced headless on the shared button and toast Undo).
- **Bug B:** holding Space on the shared button with the pointer away paints rest. `UiButton`'s key handlers set the look and the helper overwrites it (`SharedButtonShowsKeyboardPressAwayFromPointer` fails now).
- In a throwaway copy, fixing both as in After 3 passed click tests on shared button and toast and the four `HoverControlTests`. The row button and the full gate were not checked there.

## Plan
- **After:** clicking and staying keeps hover; the keyboard press shows on the shared button.
  - 1. Add a failing click-and-stay test first (hover, click, do not move; hover must remain) for the shared button, row button and toast Undo; see each fail.
  - 2. Capture loss clears the press, then hover follows `IsPointerOver`. Exit still means off.
  - 3. The helper owns the Space and Enter press, switched on only for the shared button; it clears on key up, focus loss and disable (also removal). `UiButton`'s own key handlers go. `RowButton` keeps its old keyboard behavior (pressed only with the pointer over it).
  - 4. Per control in this slice, also the plan's tests where they apply: release, drag off, capture loss, removal, parent disable, keyboard press, selected plus hover, forced preview, mid-fade reversal. See each fail with that behavior broken, then pass.
- **Note:** `SelfTest/Controls.Buttons.cs` requires the text `SetState(ButtonState.Pressed);` in `UiButton.cs`. Keep it true with a real call in your mapping. Do not edit the check.
- **Not in this slice:** toggle, segmented, chips (r4); text field, number, slider (r5); dropdown, rows, guard split lines, `toast-press-clears` (r6). Do not change them beyond what the helper fix itself does.

## Files
Codex:
- `product/AntiNotepad/UI/Controls/PointerState.cs`
- `product/AntiNotepad/UI/Controls/Buttons/UiButton.cs`
- `product/AntiNotepad/UI/Controls/Buttons/RowButton.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/Toast.cs`
- `product/AntiNotepad.Tests/HoverControlTests.cs`
- `product/AntiNotepad.Tests/HoverJourney.cs`
- `product/AntiNotepad.Tests/HoverWiringGuard.cs`

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 1, 2, 3, 4: slice 1 | New tests seen failing, then pass; `tools/gate.ps1 -Task A51-hover-helper -Offline` passes |

## For Codex
Role: terra (`docs/agents.md`). The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, `.claude/rules/coding.md`, then the Files.
- Never launch or kill the AntiNotepad app; `--selftest` with a disposable `ANTINOTEPAD_DATA` (as the gate does) is not a launch and is required. Set `AVALONIA_TELEMETRY_OPTOUT=1`; build with `-m:1`. Offline only.
- Never edit an existing check's expectation, any card or brief, or STATUS. Keep the existing 7 tests.
- **Done means:** the After lines hold, gate passes, build 0 warnings, `SELFTEST PASS`.
- **Stop** if a change outside Files is needed, a scenario cannot run offline, or a third major fix is needed.
- Print `[STEP 1 START]` and `[STEP 1 DONE]`.

Report `.coord/reports/A51-hover-helper-r3.md`, short: changes; behavior changes; checks run with fail-then-pass output; what is untested.
