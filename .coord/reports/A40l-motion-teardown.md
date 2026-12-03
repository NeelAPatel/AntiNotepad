# A40l-motion-teardown report

## 1 Summary
The r4 callback behavior and tests are implemented. The final build and bounded selftest pass. The requested full gate remains unrun because its own selftest has an unbounded wait, contrary to the r4 hang precaution.

## 2 Probe answers and close branch
The earlier close probe found that a closed Settings page retained its TopLevel and a queued frame fired. Setting Content to null on Closed detaches the page; the settings-close-tweens contract passes.

## 3 Change list
- `product/AntiNotepad/Motion/Anim.cs:13` | finish detached tweens once and run cleanup | P2 #3 and #4.
- `product/AntiNotepad/UI/Motion/LookFade.cs:13` | dispose failed render snapshot and rethrow | P2 #1.
- `product/AntiNotepad/UI/SettingsWindow.cs:68` | close detachment and closed-only callback guards; preserve current-page morph behavior | P2 #2, r4 step 1.
- `product/AntiNotepad/UI/Controls/Styles/LibraryStyles.cs:32`, `product/AntiNotepad/SelfTest/Controls.Buttons.cs:193`, `product/AntiNotepad/UI/SettingsWindow.Parts.cs:24` | remove unused plain selector and Line | P3.
- `product/AntiNotepad/SelfTest/Contracts.cs:417`, `product/AntiNotepad/SelfTest/Motion.Teardown.cs:1` | four lifecycle contracts and checks | test plan, r4 step 2.
- `product/AntiNotepad/UI/Motion/LayoutMorph.cs` | zero net diff | r4 step 3.

## 4 Behavior changes
Detached control tweens finish at their final value and complete at most once; cancellation suppresses completion. Closing Settings detaches its content and blocks subsequent posted focus and morph work. An open Settings callback targets the current page as before. A failed look snapshot render disposes its bitmap and rethrows.

## 5 Out-of-scope files
Existing untracked r2, r3 and r4 briefs were retained. STATUS was not edited. Scratch folders listed below remain after cleanup was rejected.

## 6 Deviations
P2 #2 is narrowed to closed-window only: one palette or accent click can queue both SyncLook and AfterSetCaptured callbacks, and the older callback must still start its once-only morph on the current page for ring progression. Related Settings field declarations were grouped without changing values to retain the restored blank lines and meet the 1243-line cap. The callback test observes whether focus lookup is reached, rather than real keyboard focus; recorder refocus is reviewed in source. The gate was not run: `tools/gate.ps1:93` calls unbounded `WaitForExit()` for its selftest, conflicting with the explicit requirement to bound every selftest. Survival checks therefore were not evaluated. Automatic approval review rejected the requested recursive scratch cleanup command without a more specific reason. Retained directories: `build/A40l-motion-teardown-check`, `build/A40l-motion-teardown-gate`, `build/A40l-motion-teardown-gate-data`, `build/A40l-p3-base`, `build/A40l-p3-base-output`, `build/A40l-probe-base-anim`, `build/A40l-probe-base-settings`.

## 7 Contracts
Final selftest: 104 rows, 102 pass, one manual, one deferred. The four A40l rows pass: `anim-ends-on-detach`, `settings-close-tweens`, `lookfade-render-throw`, `settings-closed-callbacks`. The three existing morph rows also pass: `settings-persistent-row-morph`, `settings-picture-choice-morph`, `settings-look-crossfade`.

## 8 Lens review
Independent lens reviewer: accept; no proven findings. Reviewed scope, contracts and callers, shared state, timing, edge cases, cleanup, failures, layering, and tests. All RebuildWithFocus callers retain base semantics; Anim cancellation and final-state cleanup remain intact. Risks: real keyboard focus and recorder refocus were not directly exercised. Reviewer confirmed 1243 lines, empty LayoutMorph diff, and `git diff --check` pass.

## 9 Checks run on the final tree
- `AVALONIA_TELEMETRY_OPTOUT=1 dotnet build product/AntiNotepad/AntiNotepad.csproj -o build/A40l-motion-teardown-check --no-restore`: pass, two NU1900 warnings for unavailable vulnerability data.
- `Start-Process .../AntiNotepad.exe --selftest -PassThru` with `WaitForExit(600000)`: exit 0, `SELFTEST PASS`, 102 pass, one manual, one deferred.
- `git diff --check`: pass; `git diff --numstat -- product/AntiNotepad/UI/Motion/LayoutMorph.cs`: empty.
- Requested `pwsh -NoProfile -File tools/gate.ps1 -Task A40l-motion-teardown -Base refactor/A40-ui-library -Umbrella refactor/A40-ui-library -Offline`: not run, because of the unbounded internal selftest wait described above.

## 10 Hand checks for the user
In the dev copy, rapidly open and close Settings, switch pages and palette/accent/theme, check focus and row motion, and check pad summon/hide speed and motion.
