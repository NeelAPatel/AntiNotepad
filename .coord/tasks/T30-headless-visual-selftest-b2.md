# T30-headless-visual-selftest-b2: rail checks on a shown window, then the three proofs

Role: terra, continuing b1 (same files, same rules). Goal and rules as in `.coord/tasks/T30-headless-visual-selftest-b1.md`; read it and `.coord/reports/T30-headless-visual-selftest-b1.md` first. Work in this worktree only (the work folder is already set). Offline only. Build into `build/T30-headless-visual-selftest-check` (reuse the folder; do not try to delete it, the Claude chat will).

## What b1 learned and my diagnosis (check it, do not trust it blindly)
- Pixel readback works (`Visual.Probe.cs`). Keep it.
- Hover failed because: (1) `RowButton` sets `face.Background = SettingsPaint.Wash(...)` on pointer enter, and the face has a `BrushTransition` (Win11Faster, 83 ms). Avalonia transitions only tick on a window that is shown and rendering. b1 never called `Show()`. Host the real `SettingsWindow` (or the sidebar) in a window with `ShowActivated=false`, `ShowInTaskbar=false`, `WindowStartupLocation=Manual` placed on screen like `FrameTestWindow` in `SelfTest/Motion.Teardown.cs`, call `Show()`, then pump with `Thread.Sleep(16)` plus `Dispatcher.UIThread.RunJobs()` (`PumpFrames`). Close it in `finally`.
- (2) The pixel `#ff92918b` at rest, hover and selected is probably the window or sidebar canvas, not the row face, or the face is under the tint layer. Read the face background brush first (`SettingsPaint.Wash(palette, hover, pressed)` and the tint border), then render the row's `Button` and compute the expected composite over the actual backdrop you read from a pixel of the same render outside the face (do not hard-code the canvas).
- Use `RaiseEvent` with the uninitialized `PointerEventArgs` as `ButtonWashChecks` does; `IsPointerOver` is not required to match.

## Do (same as b1 steps 2-4, in this order, stop and report at the first step that cannot be made reliable)
1. `SelfTest/Visual.Rail.cs`: edges and equal row gaps (reuse the existing edge numbers); hit area (`InputHitTest` 1 px inside a row face, 1 px outside the rail edge); fade (real clock, `Anim.Reduced=false`, `FrameDriverForTesting` null, sample face alpha about every 16 ms for 100 ms after exit: one value strictly between hover and rest, non-increasing, ends at rest; gaps over 60 ms printed as `SLOW FRAME`, never fail); pixels at rest, hover, selected within 2/255. Each failure text names the likely fix. Register rows in `SelfTest/Contracts.cs` (item `T30-headless-visual-selftest`, note "none: checks only"). Added time under 2 s, measured by timing the new rows alone.
2. Proofs, scratch copy only, never committed: red then green for (a) rail edge margin back to the A40k bug (search box and preview button without the `SidebarInset` margin), (b) sidebar tint made hit-testable (`IsHitTestVisible = true` on the tint, if that changes a hit result; if no check can see it, say so honestly), (c) face `Transitions` removed.

## Done means (offline only)
Build 0 warnings; `--selftest` prints `SELFTEST PASS`; both design checks pass; proofs pasted. If a check stays unreliable, drop it and say exactly why instead of leaving a flaky row.

## Report
`.coord/reports/T30-headless-visual-selftest-b2.md`: 1 Summary, 2 Change list, 3 Checks run (with new-row seconds), 4 Proofs, 5 Deviations and what is still unreliable.
