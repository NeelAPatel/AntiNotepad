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
