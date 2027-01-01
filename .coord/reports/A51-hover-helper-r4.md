# A51-hover-helper-r4

Step 1 incomplete. The real Settings-row fade test fails headlessly with the unmodified product; the required fail-then-pass matrix is incomplete.

| Scenario | UiButton | RowButton | Toast Undo |
|---|---|---|---|
| Release over / capture loss on | Covered; capture-on mutation: FAIL | Covered; capture-on mutation: FAIL | Covered; capture-on mutation: FAIL |
| Drag off / capture loss away | Covered; capture-away mutation: FAIL | Covered; capture-away mutation: FAIL | Covered; capture-away mutation: FAIL |
| Removal while pressed | Covered; detach-only mutation did **not** fail | Covered; detach-only mutation did **not** fail | Covered; detach-only mutation did **not** fail |
| Parent disable, hover / press | Covered; disabled-state mutation: FAIL | Covered; disabled-state mutation: FAIL | Covered; disabled-state mutation: FAIL |
| Keyboard away, up, focus loss, disable | Covered; press, key-up and focus-loss mutations: FAIL; disable latch not independently proven | Covered away and over; no independent mutation proof | Covered away and over; no independent mutation proof |
| Selected / toggled plus hover | Toggled covered; toggle mutation: FAIL | Supplied tint covered; no independent mutation proof | N/A: no selection or toggle |
| Forced preview | N/A: no preview state | N/A: no preview state | N/A: no preview state |
| Mid-fade reversal | Covered; reversal mutation: FAIL | **Failing** on real SettingsItem transition; no mutation proof | Covered; zero-duration mutation: FAIL |

A combined press-decision mutation failed the shared, row and toast press tests. The detach-only and tracked-press-only mutations passed because other event/`Button.IsPressed` paths still clear or provide the state; they do not prove those behaviors independently. No dedicated drag-release, row/tint or toast/row keyboard mutations were completed.

Product changes: none. The temporary mutations were restored. The build uses `AVALONIA_TELEMETRY_OPTOUT=1`, `-m:1`, and the test executable. The unmodified run fails `BrushTransitionReversesFromCurrentPaint(kind: "row")`: hover alpha remains 0 after 120 ms and render ticks. As a diagnostic, removing that face transition allowed immediate hover paint (alpha 0.1098); this does not establish whether the cause is the headless animation clock, setup, or a product defect. Native animation and the gate are untested.

Lens review found three test issues; the revised tests use real transitions, check re-enable paint, and compare keyboard paint to mouse-pressed paint. Re-review confirms the changes but reports the row fade failure unresolved.
