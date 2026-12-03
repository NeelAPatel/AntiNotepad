# A40f-settings-kit-r5b: finish round 5 (run 1 hit the 45 minute limit)

Continuation of `.coord/tasks/A40f-settings-kit-r5.md` (read it: the four items, Must not change, Files, Done means). Run 1 left 16 modified files (about 420 lines added) and no report; `--selftest` was FAIL. Do not restart or redo: read `git diff`, keep what is right, finish, fix, verify. Same rules: never switch, merge or commit; no STATUS or card edits; offline; `AVALONIA_TELEMETRY_OPTOUT=1`; build into `build/A40f-settings-kit-check` and delete it after; `--selftest` 5 minute limit; never launch AntiNotepad; Avalonia checks only through `SelfTest/Contracts.cs`.

Role: worker. Target 25 minutes. Order: (1) get `--selftest` to PASS; (2) write `.coord/reports/A40f-settings-kit-r5.md` immediately; (3) run the gate once and append its summary.

## State left by run 1 (verify, do not trust)
Contracts it added or touched, last seen failing: `pinned-accent-ring`, `pad-corner-gap`, `pinned-border-geometry`, `float-bar-groups-shadow`, `float-bar-ui-spacing`, `pager-view-morph`, `timing-tokens-single-source`, `swap-view-toggle`. The failure text was "bottom bar content and settings; pad top and bottom corner gaps are equidistant at 32 px" and "bar decisions or settings failed": the shared bar check in `SelfTest/Bar.cs` or `SelfTest/UI.cs` is failing, probably a changed expectation (corner gap values, pill padding, bar button size) that was not updated, or a real regression in the bar. Find which: if the product behavior is right per the r5 items, fix the expectation; if the product is wrong, fix the product. Never weaken a check to hide a defect.

## Done means
As in r5: items 1 to 4 each have a passing selftest at Box 32 and 40 where relevant; build 0 warnings; `SELFTEST PASS` with DesignHash updated last; `tools/check-design-contract.ps1 -Write`; one gate run `pwsh -NoProfile -File tools/gate.ps1 -Task A40f-settings-kit-r5 -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline` summarized (Survival reasons as on the card); report written, listing per item what is done and what is not.
