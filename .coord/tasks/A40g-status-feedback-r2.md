# A40g-status-feedback-r2: fix the review findings

Rework round of `A40g-status-feedback`. Read the card `.coord/tasks/A40g-status-feedback.md` (Plan, "Must not change"), the review `.coord/reports/A40g-status-feedback.review.md` (all three findings and the unproven risks), `AGENTS.md`, `.claude/rules/coding.md`, and `UI/Controls/Toggles/UiToggle.cs` as a style model.

Tier: Medium, unchanged.
Role: worker, because finding 1 is a focus-ordering bug on the quit path. Branch checked out: never switch, merge or commit; do not edit `.coord/STATUS.md` or the card. Never launch AntiNotepad; offline only; `AVALONIA_TELEMETRY_OPTOUT=1`; build into `build/A40g-status-feedback-check`, run `--selftest` with a 5 minute limit, **stop that process before building again**, delete the folder at the end. Do NOT run `dotnet format` (the manager runs it).

## Why this round
Sol review verdict rework: one major and two minors, all proven from source.

## Change to the plan
None.

## Files
- `product/AntiNotepad/UI/PadWindow.cs`
- `product/AntiNotepad/UI/PadWindow.Layout.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/Dialog.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/Toast.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/ToastHandle.cs`
- `product/AntiNotepad/UI/Controls/Status/Badge.cs`
- `product/AntiNotepad/UI/Controls/Status/UiProgressBar.cs`
- `product/AntiNotepad/UI/Controls/Status/ProgressRing.cs`
- `product/AntiNotepad/Theme/BadgePaint.cs`
- `product/AntiNotepad/Theme/Oklch.cs`
- `product/AntiNotepad/SelfTest/Controls.Dialogs.cs`
- `product/AntiNotepad/SelfTest/Controls.Status.cs`
- `product/AntiNotepad/SelfTest/UI.SaveFailure.cs`

## Do
1. **Finding 1 (major).** A failed Quit from a hidden pad: `ShowResident` queues `FocusActive()` at Input priority, which lands after the dialog's Loaded-priority Retry focus and steals it into the editor. Fix at the cause: `FocusActive` (and any other focus restore the pad queues while visible) must do nothing while the save-failure dialog is open (`_saveFailureDialog is { IsOpen: true }`). Add a selftest in `UI.SaveFailure.cs`: call `Quit` path equivalent (`ShowResident` then `ShowSaveFailurePrompt`), run the queued dispatcher work, and assert focus is on the dialog's Retry button, not the editor. Show the test failing before the fix and passing after (paste both results in the report). Also check the second unproven risk cheaply: opening the dialog over an open search or help overlay must leave focus on Retry and must return focus to a sensible target; fix only if a deterministic check proves a defect.
2. **Finding 2 (minor).** Rewrite `Badge.cs`, `UiProgressBar.cs`, `ProgressRing.cs`, `BadgePaint.cs`, `Oklch.cs` in the repo's style, behavior and every number unchanged: 4-space indent, Allman braces, one declaration or statement per line, private fields with the repo's naming (read what `UiToggle.cs` and `Settings/*` do), no inline method or control-flow bodies on one line, an XML summary on every type and nontrivial method. Fix the wrong comment in `UiProgressBar.cs` (about line 38): determinate progress is NOT instant under Reduce motion.
3. **Finding 3 (minor).** Remove `TimerRunningForTesting`, `SetHoveredForTesting` and the stored `Active.Pause/Resume` callbacks from the product Toast if the pause check can drive the real routed pointer-enter, pointer-exit, got-focus and lost-focus events on the pill and read timer state through a normal `internal` read-only property that is not named for tests (for example `ToastHandle.IsPaused`). If routing the real events in a headless selftest is not possible, keep one honest `internal` pause state property used by the real handlers, delete the `ForTesting` names, and say in the report why.
4. Keep every existing check passing; repo style in new code; no duration literal in `UI/Controls/`.

## Done means
Build 0 warnings; `--selftest` ends `SELFTEST PASS` (design hash lines are the manager's); `pwsh tools/check-design-tokens.ps1` passes; report `.coord/reports/A40g-status-feedback-r2.md` (1 Summary, 2 Change list `file:lines | what`, 3 Behavior changes, 4 Out-of-scope files, 5 Deviations, 6 Checks run incl. the failing-then-passing focus test). Stop and report if the same error repeats twice.
