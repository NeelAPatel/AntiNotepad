# A51-hover-helper-r7: slices 3 and 4 in one run

Tier: Medium
State: building
Branch: `refactor/A51-hover-helper` in `.claude/worktrees/refactor/A51-hover-helper`
Planned on: 59dd537ba3424ce2399ee7e5e4f1a27b3f4411be

## Request
The item card `.coord/tasks/A51-hover-helper.md` holds the goal and rules. One shared helper (`UI/Controls/PointerState.cs`) decides rest, hover, pressed, disabled; each control keeps drawing its own look. This is the last build run: the scope was cut so it finishes in one go.

## Findings
- All controls already use the helper (committed). 52 committed tests pass.
- `HoverControlTests.Inputs.cs` (uncommitted, from the last run) has passing preview and arrow-key tests. Keep them.
- Dropdown bug, read from code, not yet run: in `ChoiceField`, the helper callback calls `Hover(... || _forced == "Hover" ...)`, so a forced preview hover stays on when a parent is disabled.
- The guard matches one line at a time, so `x.PointerEntered` with `+=` on the next line passes it.
- `dotnet test` on this project exits 0 and runs no tests. Build it (`dotnet build product/AntiNotepad.Tests -c Debug -o build/A51-hover-helper-codex -m:1`), then run `AntiNotepad.Tests.exe` there; `-method "*Name*"` filters.
- The wiring guard finds the repo by walking up from the exe, so build inside the worktree.

## Plan
- **After:** items 1 to 4 below hold.
  - 1. A test fails first, then passes: the dropdown's preview hover clears when its parent is disabled. Fix it in `ChoiceField`.
  - 2. One table-driven test for text field, its clear button, number buttons, slider, dropdown and rows (`RowHighlight`), each case: click and stay (hover remains); drag off and release (highlight clears); parent disabled while hovered (highlight clears). Where a case does not apply to a control, say why. Prove the test once by breaking `PointerState.cs`, not once per control, then restore and confirm `git diff` shows no leftover.
  - 3. The guard also catches a subscription split over two or more lines. Show it catching one (a temporary source edit, then restore). The allow list stays as strict as now: an unlisted or missing site fails.
  - 4. New `CONTRACTS` row `toast-press-clears` with a self-test: the toast action shows the pressed shade while held and clears after drag off and release.
- **Do not write:** removal while pressed, mid-fade reversal, hold-to-repeat or slider-drag tests, or separate fail proofs for these controls. Leave the toggle fade test as it is.
- Send real input through the headless window; assert what is painted.
- **If only a case in item 2 cannot be finished:** leave it out, name it in the report for the hand test, and carry on. Items 1, 3 and 4 must be finished. If a test shows an app bug other than item 1, do not fix it: report it and stop.

## Files
Codex:
- `product/AntiNotepad.Tests/HoverControlTests.Inputs.cs`
- `product/AntiNotepad.Tests/HoverControlTests.cs`
- `product/AntiNotepad.Tests/HoverWiringGuard.cs`
- `product/AntiNotepad/UI/Controls/Lists/ChoiceField.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Controls.Dialogs.cs`

No other product file changes. No file over 600 lines.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | Item 1: dropdown preview bug | Test fails, fix, passes |
| 1 | A | 2 | terra:high | Item 2: shared table test | Seen failing once, then passes |
| 1 | A | 3 | terra:high | Item 3: guard split lines | Catches a split line, then passes |
| 1 | A | 4 | terra:high | Item 4: toast-press-clears | Row passes in the self-test |

## For Codex
Role: terra (`docs/agents.md`). Never switch, merge or commit. Read `AGENTS.md`, `.claude/rules/coding.md`, then the Files.
- Never launch or kill the AntiNotepad app (running the built exe with `--selftest` and disposable `ANTINOTEPAD_DATA` is not a launch). Set `AVALONIA_TELEMETRY_OPTOUT=1` and `TESTINGPLATFORM_TELEMETRY_OPTOUT=1`. Do NOT run `tools/gate.ps1`: Claude runs the gate after you.
- Keep all existing tests passing. Never edit an existing check's expectation, any card or brief, or STATUS. Offline only.
- One statement per line in C# (the gate checks formatting).
- Do the steps in order and finish all four before ending.
- Print `[STEP n START]` and `[STEP n DONE]` for each step.

Report `.coord/reports/A51-hover-helper-r7.md`, short: each item with its fail-then-pass output; the table of control by case; product changes; what is left for the hand test.
