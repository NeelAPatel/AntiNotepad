# Loop58-gate-build-reliability build report

Historical: the holder report described below was dropped before merge (After 2 and 3, user, 2027-01-01). The card's Check has the final state.

- Summary: implementation is incomplete pending verification. Both offline gates failed the documented segmented hover test; the test build succeeded in each.
- After 1: previous run added `-m:1 -nodeReuse:false` to both builds. After 2: added Restart Manager holder diagnostics and self-test. After 3: helper classified as an app input and covered by its self-test.
- Behavior: on matching build failures the gate attempts to name holders or reports lookup failure and build workers; original failures stay failures. No process outside the self-test's own child is stopped by the helper.
- Out-of-scope files: none; this report and the gate report are requested artifacts.
- Deviations: Microsoft online documentation was not accessed due to the offline instruction; the installed Windows SDK header was read. Holder self-test reached the loaded-DLL access-denied case, but Restart Manager returned a device-write error in the sandbox; the open-handle case did not run. Claude must run the self-test and both real-gate lock scenarios outside the sandbox. Planted test/compile failures and worker attribution were not run after the repeated gate failure. The sandbox denied Win32_Process queries used for worker attribution. STATUS was not edited: this checkout has no item row, and the main checkout is outside the writable root.
- Lens review: first review found self-test cleanup could remove a pre-existing fixed directory; changed it to a GUID-named directory. Re-review accepted that fix. The full external holder checks remain outstanding.
- Checks: `app-inputs.ps1 -SelfTest` PASS. `lock-holders.ps1 -SelfTest` blocked as above. Two `gate.ps1 -Task Loop58-gate-build-reliability -Offline` runs: Build PASS, Tests FAIL (57/58; `HoverControlTests.ToggleFamilyReversesFadeFromCurrentPaint`, segmented), GATE FAIL. The second gate report records the full output. Under the step-up rule, stop after the repeated failure; no test was edited.
