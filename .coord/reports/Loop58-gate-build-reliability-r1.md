# Loop58-gate-build-reliability-r1

## Summary
Fixed both lock-report review findings. Windows holder lookup remains to be checked outside the sandbox.

## Changes by After line
- After 2: parse quoted paths containing apostrophes and report running workers even if the helper fails to load. Added parsing self-tests.
- After 1 and 3: unchanged this round.

## Behavior changes
Lock diagnostics retain the full path in the covered quote cases and include worker information or an unavailable message on helper initialization failure. Failures remain failures; no external process is stopped.

## Out-of-scope files
None. This report and the gate report are generated coordination artifacts.

## Deviations
The gate passed before the final parsing refinements prompted by lens review; the final parser was checked separately. Single-quoted paths in unescaped free-form messages are inherently ambiguous.

## Lens review
Found parsing cases involving multiple paths, apostrophes followed by spaces or punctuation, and MSBuild project suffixes; corrected and added self-test coverage. Final recheck found no further proven blocker.

## Checks run
- Before fix: double- and single-quoted apostrophe paths both truncated at `C:\Users\O`.
- `lock-holders.ps1 -SelfTest`: all parsing checks PASS; Windows holder lookup fails in sandbox with device error and worker lookup access denied. Outside-sandbox full self-test remains for Claude.
- Forced `Add-Type` to throw via a PowerShell function while invoking the gate's extracted `Get-BuildLockDetails`: printed the forced error and `Running build workers unavailable: Access denied`.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop58-gate-build-reliability-r1 -Offline`: GATE PASS, Tests PASS (58); ran before final parser refinements.
- `git diff --check`: no errors.
