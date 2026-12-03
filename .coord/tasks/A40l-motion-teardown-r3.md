# A40l-motion-teardown-r3: replace the generation counter with a page-identity guard; green selftest and full gate

Role: terra, because the design is decided below; this is a bounded edit plus verification.
Goal: tweens stop cleanly when their control leaves its window, the look-fade snapshot is freed on error, stale Settings focus/morph callbacks never act on a replaced page or a closed window, and two dead Kit leftovers are gone.
Read first: `AGENTS.md`, `docs/coding.md`, `.coord/tasks/A40l-motion-teardown.md`, `.coord/reports/A40l-motion-teardown.md` (last run), then `git diff`. Keep everything in the working tree except what this brief changes.
The branch is checked out: never switch, merge or commit. Never launch or kill AntiNotepad, never run `--quit`, never touch the installed copy. Offline only.
**Hang warning:** never `Show()` a window and pump `Dispatcher.UIThread.RunJobs()` before `Close()`. Wrap every selftest run in a wall-clock limit (`Start-Process -PassThru`, `WaitForExit(600000)`); on timeout stop only that scratch process and say so. No synchronization-context experiments.

## Why
The last run's `_rebuildGeneration` counter is bumped before `rebuild()`, so any nested rebuild marks the outer callback stale; `Settle()` then flips global `Anim.Reduced` and snaps the morph. Likely cause of the three regressed rows (`settings-persistent-row-morph`, `settings-picture-choice-morph`, `settings-look-crossfade`). The proven defect only needs: an old callback must not act on a newer page or after close.

## Do (exactly this)
1. `UI/SettingsWindow.cs`:
   - Remove `_rebuildGeneration` and every use, the `settleOnSupersede` parameter and its arguments. Keep `_closed` and `Content = null` in `Closed`.
   - `RebuildWithFocus`: if `_closed`, return before rebuilding. After `rebuild()`, capture `var page = _pageHost.Child;`. In the posted callback: return if `_closed` or `!ReferenceEquals(page, _pageHost.Child)`; otherwise run `afterLayout` and focus as before A40l. Make `afterLayout` callers start the morph on that captured page (e.g. change `afterLayout` to `Action<Control?>` and pass `page`, so `morph?.Start(page)`), keeping behavior identical when the page is unchanged.
   - Recorder refocus (around line 896): capture the page after `AfterSet`; in the callback return if `_closed` or the page changed. No generation.
2. `UI/Motion/LayoutMorph.cs`: remove `Settle()` and revert the `!change.Appearing &&` edit to the base. Net diff in this file should be zero unless a row fails without it (then say which and why).
3. `SettingsWindow.cs` must be at or under its design-contract budget (1243 lines). Fit under it; never run the design tool's `-Write` to raise it.
4. `SelfTest/Motion.Teardown.cs` `settings-stale-focus`: assert only what a headless unshown window can observe: a callback whose captured page was replaced starts no morph and moves no focus; after close no callback acts; a callback whose page is still current runs its morph. Do not assert real keyboard focus.
5. Build (`AVALONIA_TELEMETRY_OPTOUT=1`, `build/A40l-motion-teardown-check`), bounded `--selftest`: all rows pass, including the four new ones and the three that regressed. Delete scratch folders under `build/` that this item created (ask nothing; if deletion is refused, list them).
6. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A40l-motion-teardown -Base refactor/A40-ui-library -Umbrella refactor/A40-ui-library -Offline`, run on the final tree. Survival lines from earlier A40 children are waived; list any that trip.

## Fallback (only if the three regressed rows still fail after step 5)
Split: (a) revert only `Motion/Anim.cs` to the base and run those three rows; (b) restore Anim, revert only the Settings guard, run again. Report which half breaks them, restore the tree to the step-5 state, and stop. Do not attempt a further fix.

## Report
Overwrite `.coord/reports/A40l-motion-teardown.md`: 1 Summary; 2 Probe answers and close branch; 3 Change list (`file:lines | what | step`); 4 Behavior changes; 5 Out-of-scope files; 6 Deviations; 7 Contracts (every row's result); 8 Lens review (run `lens_reviewer` checklist on the final diff); 9 Checks run (command, result, on the final tree); 10 Hand checks for the user.
