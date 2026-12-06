# T30-headless-visual-selftest-b5: rework r2 after the Codex review (stall tolerance, setup diagnostics, cleanup order)

Role: quick, three small test-code fixes in one file.
Card: .coord/tasks/T30-headless-visual-selftest.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\T\T30-headless-visual-selftest
Read first: `.coord/reports/T30-headless-visual-selftest.review.md` (findings 1 and 2, unproven risks 1 and 2), `product/AntiNotepad/SelfTest/Visual.Rail.cs`.
Never commit, never launch AntiNotepad, never touch the installed copy. Offline only. Build into `build/T30-headless-visual-selftest-check` with `AVALONIA_TELEMETRY_OPTOUT=1`. If the build is blocked by the sandbox (Avalonia log write), stop and say so; the Claude chat builds and runs.

## Do (only `SelfTest/Visual.Rail.cs`)
1. **Fade vs slow frames.** A stall must not fail a correct fade. Keep pumping until rest or 1000 ms. Fail only if: the first sample is already at rest, values increase, or rest is not reached by 1000 ms. Require an in-between value only when no gap over 60 ms occurred; if a gap occurred and the in-between value was skipped, print `SLOW FRAME` and `fade intermediate skipped by stall` and pass. Keep the printed samples.
2. **Setup diagnostics.** Replace the bare `Single` and `First` lookups (sidebar, row face) with explicit checks that add an error such as "sidebar not found: check SettingsWindow still hosts SettingsSidebar" or "row face (Border of height SettingsTokens.SidebarRow) not found: check SettingsSidebar face", and return the report instead of throwing.
3. **Cleanup order.** In `finally`, restore `Anim.Reduced` and `Anim.FrameDriverForTesting` first, then close the window inside its own try/catch (close even when not yet visible is unnecessary; keep `if (window.IsVisible)`).
4. Hit poll: use `Stopwatch` for the deadline and keep polling until the hit result is a descendant of the row's button or 1 s passes, not merely non-null.

## Done means
Build 0 warnings (or the blocked-build note); source diff limited to that file; no new rows.
## Report
`.coord/reports/T30-headless-visual-selftest-b5.md`: Summary, Change list, Checks, Deviations. Short.
