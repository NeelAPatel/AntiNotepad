# A48-dev-exe-bare-launch — fix 2

## Summary
Fixed the reported formatting and replaced the stale installer rollback example with a tested disposable fixture.

## Change list
- Indented the nested startup-check loops in `SelfTest/App.cs` to clear the gate's 14 whitespace diagnostics.
- Updated `docs/dev-loop.md` with fake install, home, pointer, Documents and notes paths, plus an explicit rollback assertion.

## Behavior changes
None to the app or installer; the documented check now supplies the required test-mode inputs.

## Out-of-scope files
No out-of-scope source files edited. The gate updated its usual report; the rollback fixture and its verified backup remain under `build/` for inspection.

## Plan deviations
No failing-first tests added: both changes fix formatting or an already reported documentation failure. The first standalone selftest invocation returned before the GUI executable completed; rerunning with an explicit process wait passed. No installed copy or real notes were accessed.

## Contracts
The gate and both channel selftests reported 130 rows: 128 pass, 1 manual, 1 deferred. No contract changed.

## Lens review
No separate lens review in this fix run; the brief restricts the run to the two named fixes and the gate. Prior code review accepted with the documentation finding addressed here.

## Checks run
- The exact documented PowerShell rollback example passed: the intended simulated failure exited 1, the fixture's old executable and file were restored, and the installer reported a verified fake-data backup.
- Offline gate: PASS, including Format. LoopLint retained existing budget warnings.
- Developer and Production builds: 0 warnings, 0 errors; each printed its expected CHANNEL and SELFTEST PASS. The temporary check output was removed.
- Both selftests reported the access-denied ACL fixture could not be applied in the sandbox.

## Rare cases found
None.

## Hand checks
Pending the item chat's planned real-entry and dev launcher checks, plus the user's installed upgrade in a normal terminal. Pre-release installer and updater remain for app-updates; tell the director at READY.
