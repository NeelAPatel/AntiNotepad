# A52-selftest-icon-fade-lock

## Summary
Pin-ring self-test cleanup drains its own store before removing temporary files.

## Changes
Added a cleanup helper and the selftest-cleanup-drains-saves contract; existing checks and product save code are unchanged.

## Checks
- Regression contract failed without the drain (save unacknowledged), then passed with it.
- Offline Debug build: 0 warnings, 0 errors. Selftest: SELFTEST PASS.
- Offline gate: FAIL. Build, selftest, scope, seam, tokens and contract passed; test-project build failed without diagnostics, and format could not run (exit 1 without diagnostics). Direct test-project build also failed without diagnostics. Size warning for UI.cs.
- Designated check build folder removed. Held-file reproduction remains for the item chat.

## Change list
- `product/AntiNotepad/SelfTest/UI.cs` | cleanup helper (drain, delete), used by the pin-ring check; its check | After 2, 2.a
- `product/AntiNotepad/SelfTest/Contracts.cs` | row `selftest-cleanup-drains-saves` | After 2.a

## Behavior changes
None in the app. The self-test waits for its queued saves before deleting its folder, and ignores a leftover-folder IOException.

## Plan deviations
- The item chat moved one doc comment in `UI.cs` back onto `PinRingChecks` (comment only, no code).
