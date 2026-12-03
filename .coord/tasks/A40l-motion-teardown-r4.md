# A40l-motion-teardown-r4: keep only the closed-window guard for Settings callbacks; green selftest and full gate

Role: terra, because it is a few decided lines plus one test rewrite and the full verification.
Goal: tweens stop cleanly when their control leaves its window, the look-fade snapshot is freed on error, posted Settings focus/morph callbacks never act after the window closes, and two dead Kit leftovers are gone.
Read first: `AGENTS.md`, `docs/coding.md`, `.coord/tasks/A40l-motion-teardown.md`, `.coord/reports/A40l-motion-teardown.md`, then `git diff`.
The branch is checked out: never switch, merge or commit. **Never edit `.coord/STATUS.md`** (the last run did; it was reverted). Never launch or kill AntiNotepad, never run `--quit`, never touch the installed copy. Offline only.
**Hang warning:** never `Show()` a window and pump `RunJobs()` before `Close()`. Bound every selftest run (`Start-Process -PassThru`, `WaitForExit(600000)`). No synchronization-context experiments.

## Why (decided by Claude from the r3 selftest output)
In one palette or accent click, `SyncLook` and `AfterSetCaptured` can each call `RebuildWithFocus`. Before A40l the older posted callback started its morph on the *current* page (`_pageHost.Child` at callback time); `LayoutMorph.Start` is once-only and diffs against whatever page it is given. The Palette chips and Accent dots checks need that: with a page-identity or generation guard the older callback is skipped and the ring progression fails. So targeting the newest page is intended; the only real gap is callbacks running after close.

## Do (exactly this)
1. `UI/SettingsWindow.cs`: restore `RebuildWithFocus` and its callers to the base form (`Action? afterLayout`, callers `afterLayout: () => morph?.Start(_pageHost.Child)`), then add only: `if (_closed) return;` at the top of `RebuildWithFocus`, and `if (_closed) return;` as the first line of its posted callback. In the recorder refocus callback (around line 896) remove the captured-page check; keep only `if (_closed) return;`. Keep `_closed` and `Content = null` in `Closed`. Restore any blank lines removed only for the line budget; the file must be at or under 1243 lines (it should be well under after this).
2. `SelfTest/Motion.Teardown.cs` + `SelfTest/Contracts.cs`: rename row `settings-stale-focus` to `settings-closed-callbacks`, promise "After Settings closes, posted focus and morph callbacks do nothing." Assert: a rebuild then close: the posted callback starts no morph and moves no focus; a rebuild with the window open: the callback runs its morph. Remove the stale-page assertion.
3. No other product changes. `UI/Motion/LayoutMorph.cs` stays at zero net diff.
4. Build (`AVALONIA_TELEMETRY_OPTOUT=1`, `build/A40l-motion-teardown-check`), bounded `--selftest`: every row passes, including `settings-persistent-row-morph`, `settings-picture-choice-morph`, `settings-look-crossfade` and the four A40l rows.
5. Gate on the final tree: `pwsh -NoProfile -File tools/gate.ps1 -Task A40l-motion-teardown -Base refactor/A40-ui-library -Umbrella refactor/A40-ui-library -Offline`. Survival lines from earlier A40 children are waived; list any that trip.
6. Try to delete scratch folders under `build/` whose names start with `A40l`; if refused, list them.
If step 4 still fails on the three morph rows, report the failing lines verbatim and stop.

## Report
Overwrite `.coord/reports/A40l-motion-teardown.md`: 1 Summary; 2 Probe answers and close branch; 3 Change list (`file:lines | what | step`); 4 Behavior changes; 5 Out-of-scope files; 6 Deviations (include: P2 #2 narrowed to closed-window only, with the reason above); 7 Contracts (every A40l row and the three morph rows); 8 Lens review (`lens_reviewer` checklist on the final diff); 9 Checks run on the final tree (command, result); 10 Hand checks for the user.
