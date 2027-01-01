# Loop58-gate-build-reliability lens review

## Findings (proven)
1. [major] tools/lock-holders.ps1:45 - A valid Windows path containing an apostrophe is truncated even when the path is enclosed in double quotes. For `error MSB3061: Unable to delete file "C:\Users\O'Brien\obj\ref.dll". Access is denied.`, a probe of `Get-LockHolderReport` printed `Lock: C:\Users\O` and queried that different path, so it cannot name the actual file's holder. The character class treats both quote types as terminators instead of matching the opening delimiter. This breaks Plan After 2, card line 41 (report the holder or fallback per held file). Parse matching quote pairs while allowing the other quote inside the path.
2. [major] tools/gate.ps1:119 - If dot-sourcing the helper fails, for example because `Add-Type` at tools/lock-holders.ps1:4 fails, the catch at gate.ps1:121 returns only `Lock holder lookup failed`; the worker enumeration at lock-holders.ps1:59-63 is never reached. The gate remains FAIL and retains its original diagnostic, but the promised running-worker fallback is absent. This breaks Plan After 2, card line 41. Make worker fallback available when helper initialization fails too.

## Pending rows
- None.

## Behavior changes check
The report describes the intended new diagnostic and input classification. The two proven exceptions above limit the claimed fallback and file attribution. Both `Test-LoopOnlyChanges` callers, gate and merge preflight, use the changed classification as planned; the only lock-report callers are the two failed-build paths and helper self-test. Build status is set before diagnostics; the Tests catch still records FAIL. The helper's only stop targets the self-test child it starts.

## Scope and plan check
All script hunks serve After 1, 2 or 3; no unrelated hunks or unlisted scope deviations found. The helper is 99 lines including its two-scenario self-test; no proven excess machinery warrants a separate finding. Product layering and visible UI checks do not apply.

## Unproven risks
- None.

## Checks run
- Read the full card, implementer and gate reports, changed scripts, callers, and stop rules; traced failure and cleanup paths.
- Ran `Get-LockHolderReport` on a quoted apostrophe-containing Windows path: it printed the truncated `Lock: C:\Users\O`; the sandbox then returned the expected device error.
- Relied on the user-provided outside-sandbox results for the full gate, self-test, real lock scenarios, and planted failures; did not rerun them.

VERDICT: rework
