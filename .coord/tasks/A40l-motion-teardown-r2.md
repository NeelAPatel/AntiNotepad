# A40l-motion-teardown-r2: finish the timed-out build (compile, selftest, gate, report)

Role: terra, because the design is done and in the working tree; this run fixes one compile error, verifies, and reports.
Goal: tweens stop cleanly when their control leaves its window, the look-fade snapshot is freed on error, stale Settings focus/morph callbacks never act on a newer page or a closed window, and two dead Kit leftovers are gone.
Read first: `AGENTS.md`, `docs/coding.md`, `.coord/tasks/A40l-motion-teardown.md`, `.coord/tasks/A40l-motion-teardown-brief.md` (the full brief; its rules all still apply). Then `git diff` and `product/AntiNotepad/SelfTest/Motion.Teardown.cs`: the previous run wrote all of the change, then hit its time limit.
The branch is checked out: never switch, merge or commit. Never launch or kill AntiNotepad, never run `--quit`, never touch the installed copy. Offline only.

## State the last run left
- Probe result (record it in the report): after `Close()`, the Settings page still resolved to the window's TopLevel, stayed attached, and a queued frame callback fired. So `Closed` now sets `Content = null`, and the Anim owner check ends page tweens on the next frame.
- Last build failed: `SelfTest/Motion.Teardown.cs(21,33)` CS0507: the `Render` override must be `public override` (Visual.Render is public).
- **Hang warning:** a selftest that `Show()`s a window and then pumps `Dispatcher.UIThread.RunJobs()` before `Close()` hung the previous run for 13 minutes. Do not pump a shown window before close; disable activation and pump only after close, as the successful probe did. Wrap every selftest run in a wall-clock limit (e.g. `Start-Process` with `-PassThru` and `WaitForExit(600000)`); if it times out, stop only that scratch process and report it.

## Do
1. Fix the compile error. Remove any leftover temporary probe code that is not one of the four contract rows.
2. Review the diff against the brief's steps 2-6; complete anything missing. Check `done` runs at most once on every Anim path, and the pad window's own tweens (owner is the window) are unaffected.
3. Build with `AVALONIA_TELEMETRY_OPTOUT=1` into `build/A40l-motion-teardown-check`, run `--selftest` (all four rows `anim-ends-on-detach`, `settings-close-tweens`, `lookfade-render-throw`, `settings-stale-focus` pass), delete the folder.
4. Confirm the P3 change alone (LibraryStyles.cs, Controls.Buttons.cs, SettingsWindow.Parts.cs) builds and passes selftest on the base: say how you checked (e.g. reasoning that it touches nothing else, plus a targeted run if cheap).
5. `pwsh -NoProfile -File tools/gate.ps1 -Task A40l-motion-teardown -Base refactor/A40-ui-library -Offline`; survival lines from earlier A40 children are waived (say which tripped).
6. Run the `lens_reviewer` checklist on the diff and fix what it proves.

## Report
`.coord/reports/A40l-motion-teardown.md`, short: 1 Summary; 2 Probe answers and the close branch taken; 3 Change list (`file:lines | what | brief step`); 4 Behavior changes; 5 Out-of-scope files; 6 Deviations; 7 Contracts; 8 Lens review; 9 Checks run (command, result); 10 Hand checks for the user.
