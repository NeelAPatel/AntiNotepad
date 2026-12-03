# A40l-motion-teardown-brief: end tweens and stale Settings callbacks at teardown; drop Kit leftovers

Role: worker, because the core change is shared frame timing in the tween engine plus Settings callback state, and step 1 must settle an unknown by probe.
Goal: tweens stop cleanly when their control leaves its window, the look-fade snapshot is freed on error, stale Settings focus/morph callbacks never act on a newer page or a closed window, and two dead Kit leftovers are gone.
Read first: `AGENTS.md`, `docs/coding.md`, `.coord/tasks/A40l-motion-teardown.md` (Findings, Plan, Files), `.coord/reports/A40-ui-library-testsweep.md` ("Proven findings").
The branch is checked out: never switch, merge or commit. Never launch or kill AntiNotepad, never run `--quit`, never touch the installed copy, never edit `.coord/STATUS.md` or the card. Offline only (no ports, servers, browser). Build with `AVALONIA_TELEMETRY_OPTOUT=1` into `build/A40l-motion-teardown-check`, run `--selftest` there, then delete that folder.

## Do
1. **Probe first (no product change).** In a scratch selftest run, build a headless `SettingsWindow` (see `SelfTest/Controls.Settings.Window.cs:170` for setup), show it, then close it. Record: (a) does `TopLevel.GetTopLevel(page control)` still return the window after close; (b) is the page control still `IsAttachedToVisualTree`; (c) does a pending `RequestAnimationFrame` callback fire after close (pump the dispatcher). Put the answers in the report. They decide step 3's close branch.
2. **P3 cleanup.** `UI/Controls/Styles/LibraryStyles.cs`: drop `"plain"`, so the loop covers `ui-button` only (simplify the loop if it becomes one class). `SelfTest/Controls.Buttons.cs:196`: update the expectation to match (keep the `ui-button` assertion). `UI/SettingsWindow.Parts.cs:27`: delete the unused `Line` getter.
3. **Anim lifetime rule** (`Motion/Anim.cs`). Real path: in each `Frame`, if `TopLevel.GetTopLevel(owner)` is not the captured `top`, call `step(1)`, call `done` once, and stop (no further frames). Test-driver path: capture whether the owner had a TopLevel at `Run`, and apply the same check per driven frame only then (existing headless tests that animate unattached controls must behave as today). `done` must run at most once per tween in every path. Do not edit the per-control files (PageTransition, LayoutMorph's Anim calls, SettingsSidebar, TabBar, UiToggle, TextField, progress controls, MenuSkin, MenuStyle); the rule covers them. Close: if the probe shows content leaves the TopLevel at close, nothing more. If it stays attached and no frame fires after close, the tweens are inert; prove that in the row. Otherwise make `SettingsWindow`'s `Closed` end them through the same rule (smallest change) and say how.
4. **LookFade** (`UI/Motion/LookFade.cs` `Capture`): if `snapshot.Render(content)` throws, dispose `snapshot` and rethrow.
5. **Settings stale callbacks** (`UI/SettingsWindow.cs`): add `_rebuildGeneration` (incremented by each `RebuildWithFocus` and by `Closed`) and `_closed` (set in `Closed`). In the `RebuildWithFocus` Loaded callback: capture the generation; if superseded or closed, skip focus; for a superseded morph, settle it to its end state instead of animating it (check whether `LayoutMorph` prepares shells at height 0 before `Start`; if it does, those must not stay at 0 height or opacity 0: add a minimal settle path in `UI/Motion/LayoutMorph.cs` if needed). After close, do nothing. The recorder refocus callback (around line 896) captures the generation after `AfterSet` and returns if superseded or closed.
6. **Selftests**: new file `SelfTest/Motion.Teardown.cs`, rows registered in `SelfTest/Contracts.cs` (never `Run.cs`), item `A40l-motion-teardown`. Behavior tests, not source text:
   - `anim-ends-on-detach`: a control in a real headless window runs a tween; remove it from the window mid-tween; next frame: final state applied, `done` called exactly once, no more steps. Also: a tween owned by the window itself is unaffected.
   - `settings-close-tweens`: per step 1's outcome, prove a page tween is ended or inert after Settings closes.
   - `lookfade-render-throw`: a capture whose render throws leaves its bitmap disposed. Prefer a real control whose `Render` throws; if `RenderTargetBitmap.Render` swallows that, add an internal test seam like `Anim.FrameDriverForTesting` (default off) and say so.
   - `settings-stale-focus`: two rebuilds before Loaded: only the newest callback focuses and starts its morph, and the older morph leaves no 0-height shell; a rebuild then close: no callback acts.

## Must not change
Pad window summon/hide motion and every tween's curve, duration and look. Settings layout. Any file not in the card's `## Files`; if you need one, stop and report why.

## Done means (offline only)
Build 0 warnings; `--selftest` passes with the four new rows; `pwsh -NoProfile -File tools/gate.ps1 -Task A40l-motion-teardown -Base refactor/A40-ui-library -Offline` passes (survival lines from earlier A40 children are waived; say which tripped). Keep the P3 change (step 2) confined to its three files so it can be committed alone and still pass selftest.
Before reporting, run the `lens_reviewer` checklist on your diff and fix what it proves.

## Report
`.coord/reports/A40l-motion-teardown.md`, short: 1 Summary; 2 Probe answers (a, b, c) and which close branch you took; 3 Change list (`file:lines | what | brief step`); 4 Behavior changes; 5 Out-of-scope files; 6 Deviations; 7 Contracts; 8 Lens review; 9 Checks run (command, result); 10 Hand checks for the user.
