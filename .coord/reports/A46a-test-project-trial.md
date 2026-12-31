# A46a-test-project-trial report

## Summary
The separate xUnit v3 project drives the real pad headlessly through Delete and Undo using pointer input, checks the note and trash, and reloads the saved note. The offline gate passes with one test.

## Change list
- Added `product/AntiNotepad.Tests` and internal access for its fixture. Its temporary store and session use the same disposable directory; the log has no home. It quits the pad, drains writes, restores shared state and removes the directory.
- Added a gate Tests step with a 120-second process timeout, result-file validation and zero-test rejection, and included test files in the relevant format project.
- Added monthly grouped NuGet Dependabot updates for the app, tests and vendored editor, targeting dev. Updated AGENTS and architecture documentation.

## Behavior changes
None intended in the app. The test project is separate from the shipped app; existing selftests remain.

## Out-of-scope files
No out-of-scope product changes. The item card had a pre-existing modification and was not edited. Temporary edits to `PadWindow.Navigation.cs` were restored.

## Deviations
The offline gate's standard Offline notice and existing loop-lint document-budget notices are warnings; the app and test builds report zero warnings. GitHub gate is pending the director's push and workflow dispatch; Dependabot reads configuration from main after release.

## Lens review
The requested reviewer found two major fixture isolation issues: normal Close hides the pad, and two appearance statics were not restored. Fixed by using Quit and restoring both `ControlContrast.Strict` and `ButtonTokens.Box`; the final offline gate passed afterward.

## Checks run
- Local offline gate: GATE PASS; Build 0 warnings / 0 errors; SELFTEST PASS; Tests PASS, 1 test; Format and Scope PASS.
- Delete disabled temporarily: xUnit exit 1, one failed test, waiting for the note to reach trash.
- Undo disabled temporarily: xUnit exit 1, one failed test, waiting for the note to return to the stack.
- Test attribute removed temporarily: gate exit 1, `Tests: Test run failed: exit 0, total 0, failed 0, skipped 0, errors 0`.
- Endless wait temporarily: gate exit 1, `Tests: ... AntiNotepad.Tests.exe exceeded 120 seconds and was killed.`
- Faults restored; final gate passed. Avalonia build telemetry log required sandbox escalation for offline builds.

## Hand checks
Run `pwsh -NoProfile -File tools/gate.ps1 -Task A46a-test-project-trial -Offline` and look for `Tests: 1 test(s)` and `GATE: PASS`. Director to push and dispatch GitHub gate after commit; GitHub result is not yet verified.
