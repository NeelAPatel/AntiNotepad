# A39d-padview-split-b4

## 1 Summary

Moved analysis scheduling, chip queries and note motion into owned `Editor/Pane/` classes. PadView is 404 lines and keeps the Stage 2 document cache. Selftests and the design snapshot pass. The gate is blocked only by Scope: `Renderers.cs` is required by the no-`ChipFor` boundary but is absent from the card's Files list.

## 2 Change list

- `Editor/Pane/AnalysisScheduler.cs:10`, `Editor/PadView.cs:124,270,284,328` | own edit scheduling/publication; preserve Changed attachment point and Bind reset | 1
- `SelfTest/PadAnalysis.cs:16` | reflect scheduler state and check immediate/deferred/full decision | 1
- `Editor/Pane/AnalysisChips.cs:10`, `Editor/PadView.cs:57,345` | own analysis queries/chips; retain narrow outside-caller forwards | 2
- `Editor/Renderers.cs:264`, `Editor/Elements.cs:178` | use `PadView.Chips` directly; `Colorizers.cs` callers use PadView forwards | 2
- `Editor/Pane/NoteMotion.cs:13,43,96,162`, `Editor/PadView.cs:88,292,321` | own swipe state, capture, transition and cleanup; keep used PadView forwards | 3
- `SelfTest/PadMotion.cs:16`, `SelfTest/UI.cs:1395` | move note-switch checks; add interruption and handle cleanup checks | 3
- `SelfTest/PadBoundaries.cs:9`, `SelfTest/Contracts.cs:277` | require new homes and verify moved methods | 4
- `tools/size-exceptions.tsv:2`, `docs/design-contract.md:40`, `docs/architecture.md:13`, `AGENTS.md:21` | remove PadView size entry and describe Pane/Parts layout | 4

## 3 Behavior changes

None. The document cache remains in PadView for Stage 2. Selftests pass and the design snapshot hash is unchanged.

## 4 Out-of-scope files

- `product/AntiNotepad/Editor/Renderers.cs`: direct `pad.Chips.ChipFor` access is required to remove `ChipFor` from PadView; it is not listed in the task card. No card or STATUS file was edited.
- The untracked `.coord/tasks/A39d-padview-split-b4.md` was present before work and left untouched.

## 5 Plan deviations

- The final gate fails only Scope for `Renderers.cs`. The card's Files list omits this explicit caller; resolving that mismatch requires the task owner to update scope or choose a different boundary.
- `NoteMotion` receives the PadView instance as a `Grid` because it owns the pane's children, transforms and capture surface; binding is a callback. `AnalysisScheduler` and `AnalysisChips` receive narrow values and callbacks.

## 6 Checks added and the red-before proof

- Before extraction, `PadBoundaries` failed with `missing=AnalysisScheduler,AnalysisChips,NoteMotion; remaining=OnDocumentChanged,ChipFor,SpringSwipe`.
- Added a pure scheduling decision check and `PadMotion` checks for interruption, one bound note, no departure image, and handle cleanup on `StopNoteMotion` and `Release`.

## 7 Checks run

- Build after each move and cleanup; final Debug build to `build/A39d-padview-split-check`: pass, 0 warnings and 0 errors (`NuGetAudit=false`).
- `--selftest` with temporary `ANTINOTEPAD_DATA`: pass; 117 contracts pass, 1 manual, 1 deferred; design hash `614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf`.
- `git diff --check`: pass.
- Offline gate: Build, Selftest, Seam, Tokens, Contract, Format, LoopLint and Size pass; Scope fails for `Renderers.cs`. Cleanup skipped because the gate failed. NuGet audit was disabled for the offline gate.

## 8 Hand checks for the user

In the dev copy, type and undo at and above 1,500 lines; check timer and math chips while editing; switch notes rapidly during swipe motion, including reduced motion and split panes; verify the departure image clears after interruption. No app was launched by this run.
