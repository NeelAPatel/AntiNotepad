# T30-headless-visual-selftest-b1: probe helper and Settings rail visual checks

Role: terra, new selftest code across a few files with some design (pixel readback, real-clock sampling).
Goal: `--selftest` checks what the Settings rail draws and how it moves, not only values. Add an off-screen probe helper and rail checks that fail with the fix named.
Read first: `.coord/tasks/T30-headless-visual-selftest.md` (Findings, Plan), `docs/coding.md`, `product/AntiNotepad/SelfTest/Controls.Settings.Rail.cs` (existing edge check to extend), `SelfTest/Bar.cs` ButtonWashChecks (fake pointer pattern), `SelfTest/Motion.Teardown.cs` (window and pump pattern), `UI/Controls/Settings/SettingsSidebar.cs`.
Work in this worktree only. Never commit, never launch AntiNotepad, never touch the installed copy. Build with `AVALONIA_TELEMETRY_OPTOUT=1` into `build/T30-headless-visual-selftest-check`, run `--selftest` there, then delete that folder. Offline only. No new package; no product code change (test-only internal switches only if unavoidable, say so).

## Do
1. `SelfTest/Visual.Probe.cs`: helper that hosts a control (or the real `SettingsWindow` as in the rail edge check) in an off-screen non-activated window; pumps frames (`RunJobs` plus short sleep); raises pointer enter/exit/press the way `ButtonWashChecks` does; `InputHitTest` at a point; renders with `RenderTargetBitmap` and reads a pixel (prove readback works first; if it needs a lock or copy API, use the first-party one; if it cannot work, stop and report).
2. `SelfTest/Visual.Rail.cs`, on the sidebar rows, search face and Control preview button:
   - edges and gaps: keep `SettingsRailEdgesChecks` and reuse its numbers; add equal row gaps.
   - hit area: a point 1 px inside a row face hits that row's button, 1 px outside the rail edge does not.
   - fade: real clock, Reduced motion off, `Anim.FrameDriverForTesting` null. After pointer exit sample the face background alpha about every 16 ms for 100 ms. Need at least one value strictly between hover and rest, non-increasing, ending at rest. A gap between samples over 60 ms is printed as `SLOW FRAME`, never a failure.
   - pixels: render at rest, hover and selected; the pixel at a row face centre matches the expected composite of the wash alpha over the canvas within 2/255. Expected alphas come from the same tokens the lab uses (`SettingsPaint.Wash`, `ButtonTokens`); name the token for each.
   Every failure message names the likely fix (for example "face has no BrushTransition: check SettingsSidebar face Transitions").
3. Register contract rows in `SelfTest/Contracts.cs` (never `Run.cs`), item `T30-headless-visual-selftest`, with a one-line hand-test note "none: checks only". Keep added selftest time under 2 s; print the measured time.
4. Proof (scratch only, in a copy folder outside tracked files, never committed): show each check red on a deliberate break then green: (a) rail edge margin reverted to the A40k bug, (b) sidebar tint made hit-testable, (c) face `Transitions` removed. Paste the failing lines in the report.

## Must not change
Product behavior and look; `--selftest` runner contract and exit codes; other Settings pages; `.coord/STATUS.md`; the card.

## Done means (offline only)
Build 0 warnings; `--selftest` prints `SELFTEST PASS` with the new rows; `pwsh tools/check-design-tokens.ps1` and `pwsh tools/check-design-contract.ps1` pass; the three red/green proofs recorded.

## Report
`.coord/reports/T30-headless-visual-selftest-b1.md`: 1 Summary, 2 Change list (exact paths), 3 Checks run (command and result, measured numbers and added seconds), 4 Proofs, 5 Deviations and what the probe could not do.
