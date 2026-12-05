# A39d-padview-split-b4: analysis scheduling, chips, note motion, Stage 1 cleanup

Build round 4 (last of Stage 1) of `A39d-padview-split`. Read the card `.coord/tasks/A39d-padview-split.md` (Plan, layout, Rule, "Must not change", Files), the audit `.coord/reports/A39d-padview-split-audit.md` (sections 2 to 4) and the b2 and b3 reports. Behavior and looks must not change. The document cache (`DocumentFor`, `Forget`, `Evict`, `IsBlank`, `FirstLine`) stays in PadView: it is Stage 2.

Tier: High (typing and switch-note paths)
Role: worker (`docs/agents.md`), because analysis timing and note motion are the typing and switch-note hot paths with timers and animation handles. The branch `refactor/A39d-padview-split` is checked out: never switch, merge or commit.

## Moves (in this order; build after each)
1. `Editor/Pane/AnalysisScheduler.cs`: pending-change fields (today `PadView.cs:59-65` `_observedLineCount`, `_pending*`), the `_analyse` timer (547), `OnDocumentChanged`, `ClearPendingAnalysis`, `Analyse` (511-576). It owns scheduling and publication; PadView keeps `Mode`, `CodeLanguage`, `Structure` as the read surface and gets results through a callback. Keep exactly: the 1,500-line threshold, 140 ms deferral, `Edited` firing at once, the second-line-count-change full analysis, reset on Bind, and document `Changed` handling order relative to model `TextChanged` (save scheduling depends on it).
2. `Editor/Pane/AnalysisChips.cs`: chip and result queries `InFence`, `MathLine`, `InlineLine`, `InlineResult`, `ChipFor` (580-612). PadView keeps one-line forwards only for callers outside `Editor/Pane` that use them today (`Editor/Renderers.cs`, `Colorizers.cs`, `Elements.cs`); prefer pointing those callers at the new type through a PadView property.
3. `Editor/Pane/NoteMotion.cs`: swipe and motion state (52-58, `_bindToken` if only motion uses it), `PrepareSwipe`, `DiscardSwipe`, `SwitchTo`, `SpringSwipe`, `EnsureMotionContent`, `StopNoteMotion`, `ClearDeparture`, `Arrive` (342-507). It calls PadView's `Bind` through a callback. Reuse `Motion.cs` spring math; do not copy it. Keep the cleanup order in `Release`. Outside callers (`UI/PadWindow.Navigation.cs:39,45`, `UI/NoteSwipe.cs`, `UI/MotionPreview.cs`) keep calling PadView methods unless a direct reference is simpler.
4. Cleanup: remove forwards left from b2 and b3 that no outside caller needs; remove the `PadView.cs` line from `tools/size-exceptions.tsv` if PadView is under 600 lines; update `docs/architecture.md` (Editor row: name `Editor/Pane/` behavior and `Editor/Parts/` visible parts) and the AGENTS.md product-layout line for `Editor/` the same way, one short clause each.

## Lessons from b2 and b3 (do these)
- Never subclass an Avalonia control that sits in the visual tree; own it. The design snapshot records type names.
- In selftests that await, keep the UI sync context and pump `Dispatcher.UIThread.RunJobs()` (see `SelfTest/PadPaste.cs` `Wait`).
- Prefer narrow constructor inputs (the editor, callbacks, the values needed) over passing the whole PadView; say in the report where PadView itself had to be passed and why.

## Add checks
- `SelfTest/PadAnalysis.cs`: update helpers to the new home; add one pure check of the scheduling decision (immediate vs deferred vs full) if the scheduler exposes it without a control.
- `SelfTest/PadMotion.cs` (new): swipe interruption (a second `SwitchTo` during motion) leaves one bound note and no departure image; `StopNoteMotion` and `Release` clear handles. Use the existing motion checks in `SelfTest/UI.cs` (around note switching and motion cleanup) and point them at the new home.
- `SelfTest/PadBoundaries.cs` (extend): `AnalysisScheduler`, `AnalysisChips`, `NoteMotion` exist; PadView no longer declares `OnDocumentChanged`, `ChipFor`, `SpringSwipe`. Red before, green after.

## Done means
Offline checks only (`docs/agents.md`).
- The three files hold their jobs; PadView keeps construction, Bind, look, focus, margins, highlighting and the Stage 2 cache; every existing check passes with the same meaning; new checks pass; `PadBoundaries` red before, green after.
- Design snapshot hash unchanged (`614587bf...`); layer rules hold.
- Build into `build/A39d-padview-split-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, `--selftest` with `ANTINOTEPAD_DATA` set to a temp folder; if a run hangs, stop and report it.
- Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A39d-padview-split -Base refactor/A39-modularity-audit -Offline` (the item card holds the exact Files list) passes, except Format if `dotnet format` cannot run in the sandbox (the item chat runs it).
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or any card. Stop and report if a move would change behavior.

Report: `.coord/reports/A39d-padview-split-b4.md`, short: 1 Summary; 2 Change list (`file:lines | what | move number`); 3 Behavior changes ("None" only if true); 4 Out-of-scope files; 5 Plan deviations; 6 Checks added and the red-before proof; 7 Checks run; 8 Hand checks for the user.
