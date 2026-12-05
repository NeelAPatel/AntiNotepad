# A39d-padview-split-b3: edge fade, folding and key actions

Build round 3 of `A39d-padview-split`. Read the card `.coord/tasks/A39d-padview-split.md` (Plan, layout, Rule, "Must not change"), the audit `.coord/reports/A39d-padview-split-audit.md` (sections 2 and 4) and the b2 and b2-r2 reports. Behavior and looks must not change.

Tier: High (same as the card)
Role: terra (`docs/agents.md`), because these are moves with small seams across PadView and the selftests. The branch `refactor/A39d-padview-split` is checked out: never switch, merge or commit.

## Goal
Move three more jobs out of `Editor/PadView.cs` (883 lines) into one-job files in `Editor/Pane/`, following the card's Rule and principles (one job per class, small seams, no copied logic, no new interface unless a test or a second caller needs it).

## Moves (in this order; build after each)
1. `Editor/Pane/EdgeFade.cs`: the fade state field (today `PadView.cs:48`), `UpdateEdgeFade`, `EdgeFadeVaries`, `EdgeFadeAlphaAt`, `SetTopBackdropMask`, `ClearEdgeFade` (324-431). The two static alpha functions stay pure and testable. PadView keeps `SetTopBackdropMask` as a one-line forward only if `UI/PadWindow.TopBlur.cs` calls it; otherwise point that caller at the new type through PadView's instance.
2. `Editor/Pane/Folding.cs`: folding manager and gutter ownership, `UpdateFolds`, `StyleFoldingMargin`, `FoldAtCaret`, and the install/uninstall steps in `Bind` (keep uninstall-before-document-swap order exactly). General margins (`ApplyMargins`, `UpdateTopInset`) stay in PadView; Folding tells PadView when the gutter changes (callback), not the other way round.
3. `Editor/Pane/PadKeyActions.cs`: `OnKeyDown`, `ToggleCheckboxAtCaret`, `ToggleTimerAtCaret`, `ResetDoneTimer`, `StartTimerOnLine` (738-815). Reuse `ListEditing`, `DocumentCommands` and `Completion` as today; do not copy their logic. `ToggleCheckbox` stays public on PadView if outside callers use it (`Editor/Elements.cs:72`).

## Lessons from b2 (do these)
- Never make a new class subclass an Avalonia control that sits in the visual tree; own the control instead. The design snapshot records control type names (b2 broke the hash with `LoadHint : TextBlock`).
- In selftests that await, keep the UI sync context and pump `Dispatcher.UIThread.RunJobs()` until the task completes (see `SelfTest/PadPaste.cs` `Wait`); never set the sync context to null.
- Update the reflection helpers in `SelfTest/PadKeys.cs`, `PadFolding.cs`, `PadParts.cs`, `PadAnalysis.cs` to the new homes; keep their assertions.

## Add checks
- `SelfTest/PadParts.cs`: `EdgeFadeAlphaAt` at top, middle and bottom, and `EdgeFadeVaries` false for equal alphas (pure, no control).
- `SelfTest/PadBoundaries.cs` (extend): `EdgeFade`, `Folding`, `PadKeyActions` exist; PadView no longer declares `UpdateEdgeFade`, `UpdateFolds`, `OnKeyDown`. Run it once before the moves and report it red, then green.

## Files
- `product/AntiNotepad/Editor/PadView.cs`
- `product/AntiNotepad/Editor/Pane/EdgeFade.cs`
- `product/AntiNotepad/Editor/Pane/Folding.cs`
- `product/AntiNotepad/Editor/Pane/PadKeyActions.cs`
- `product/AntiNotepad/Editor/Elements.cs`
- `product/AntiNotepad/UI/PadWindow.TopBlur.cs`
- `product/AntiNotepad/UI/PadWindow.Keys.cs`
- `product/AntiNotepad/SelfTest/PadParts.cs`
- `product/AntiNotepad/SelfTest/PadBoundaries.cs`
- `product/AntiNotepad/SelfTest/PadKeys.cs`
- `product/AntiNotepad/SelfTest/PadFolding.cs`
- `product/AntiNotepad/SelfTest/PadAnalysis.cs`
- `product/AntiNotepad/SelfTest/Editor.cs`
- `product/AntiNotepad/SelfTest/UI.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`

## Done means
Offline checks only (`docs/agents.md`).
- The three files hold their jobs; PadView delegates; every existing check still passes with the same meaning; the new checks pass; `PadBoundaries` red before, green after.
- Design snapshot hash unchanged (`614587bf...`); layer rules hold.
- Build into `build/A39d-padview-split-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, `--selftest` with `ANTINOTEPAD_DATA` set to a temp folder, delete the folder (say so if the sandbox refuses). If a selftest run hangs, stop and report it; do not loop rebuilding against a locked exe.
- Build 0 warnings, `SELFTEST PASS`, `pwsh -NoProfile -File tools/gate.ps1 -Task A39d-padview-split-b3 -Base refactor/A39-modularity-audit -Offline` passes except Format if `dotnet format` cannot run in the sandbox (the item chat runs it).
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or any card. Stop and report if a move would change behavior.

Report: `.coord/reports/A39d-padview-split-b3.md`, short: 1 Summary; 2 Change list (`file:lines | what | move number`); 3 Behavior changes ("None" only if true); 4 Out-of-scope files; 5 Plan deviations; 6 Checks added and the red-before proof; 7 Checks run; 8 Hand checks for the user.
