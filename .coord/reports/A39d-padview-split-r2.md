# A39d-padview-split-r2

## 1 Summary

Narrowed the three helper seams and restored an independent detached swipe-cancel regression check. Offline gate passes; hand testing remains with the item chat.

## 2 Change list

- `Editor/Pane/PadPointer.cs`, `Editor/PadView.cs`: pass the text view and live mode and palette getters alongside the existing actions.
- `Editor/Pane/PadKeyActions.cs`, `Editor/PadView.cs`: pass the editor, live mode, settings and note getters, checkbox and toast actions, and existing paste, timer and analysis objects. Existing list, document and timer logic is reused.
- `Editor/Parts/CompletionPopup.cs`, `Editor/Completion.cs`: pass the text area and palette directly.
- `SelfTest/PadMotion.cs`: seed fresh handles and dirty the pane and content immediately before cancel; assert both handles are canceled, cleared and visuals restored.

## 3 Behavior changes

None intended. Folding and NoteMotion inputs are unchanged. No visual-tree subclass or selftest synchronization-context change was introduced.

## 4 Out-of-scope files

None in product or selftests. The gate generated `.coord/reports/A39d-padview-split.gate.md`. The pre-existing untracked round brief was left untouched. Temporary mutation source, target and build remain under `build/A39d-padview-split-mutation`; green selftest logs remain under `build/`.

## 5 Plan deviations

None. Two initial mutation-harness builds failed because the source swap compiled both copies; correcting the temporary MSBuild target resolved this. Product `UI/NoteSwipe.cs` was never edited.

## 6 Checks added with the red-before proof

Built a temporary copy of NoteSwipe with only Cancel's `StopNoteMotion` call removed using an external MSBuild target. The build had zero warnings/errors; the complete selftest reported `SELFTEST FAIL` and `contract note-switch-settles: note switch: cancel restores pane and content even when detached` (116 pass, 1 manual, 1 deferred). With real code, selftest passed (117 pass, 1 manual, 1 deferred). The direct StopNoteMotion assertion remains separate.

## 7 Checks run

- Offline build into `build/A39d-padview-split-check` with telemetry opted out: zero warnings/errors.
- Isolated-data selftest: exit 0, `SELFTEST PASS`; design hash `614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf`.
- Offline gate against `refactor/A39-modularity-audit`: PASS, including Build, Selftest, Seam, Tokens, Contract, Format, Scope, LoopLint, Size and Cleanup. The final gate ran after the private-field naming adjustment; it rebuilt and passed selftest again. LoopLint reports existing budget warnings.
- `git diff --check`: pass. No branch switch, commit, installed-copy operation, interactive app launch or card/status edit.
