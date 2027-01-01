# Loop57-post-mortem-fixes-r1 report

## Summary
Partial build; not ready for review or merge. The wrapper integration and other After lines are implemented, but the required real-wrapper self-test scenarios remain unwritten and unverified.

## Changes by After line
- 1, 1.a-1.c: extracted shared changed-line classification; wrapper invokes post-run formatting, reports outcomes, protects existing/dev and moved files, checks project membership, limits formatter processes, and retains Codex exit codes. Usage-limit paths report not checked.
- 2, 2.a: selected Microsoft.Testing.Platform; app-input self-test covers global.json and the new routine.
- 3, 3.a: added disposable-data self-test exceptions and instructions for changed scripts and Claude's steps.
- 4, 4.a: added probe-or-guess review and shared-control test/slicing rules.

## Behavior changes
Writable runs now attempt formatting after the run; read-only and limit stops report not checked. New files may be formatted, subject to the guards. Test selection and planning/brief requirements change as above.

## Out-of-scope files
None changed by this run. Existing changes include the item card, Claude's .codex reviewer edit, the earlier report, and the running wrapper copy; left intact. This requested report and gate-generated report are outputs.

## Deviations
The formatter self-test exercises shared classification and a mocked formatter in a temporary Git repository, but does not exercise the real wrapper, read-only, failed or timed-out Codex, hung formatter, resume, usage-limit, or exit-code scenarios. Step 2 is incomplete; its PASS is limited to the scenarios actually implemented. Bash could not start in this sandbox (CreateFileMapping Win32 error 5), so the changed shell wrapper could not be run or syntax checked. The real-wrapper fixture still needs to be written, then run by Claude outside the sandbox. Claude also needs the card's real dotnet format, test/filter, release packaging, gate Format comparison and planning rule check.

## Lens review
Reviewer found excluded project files, dev-only files, quoted non-ASCII Git paths, invalid UTF-8 and missing wrapper scenarios. Guards and encoding were corrected; re-review confirms those guards exist, but they lack fixture coverage. The real-wrapper scenarios remain a major open finding. No final clean review.

## Checks run
- codex-format.ps1 -SelfTest: PASS, limited as above.
- app-inputs.ps1 -SelfTest: PASS.
- gate -Task Loop57-post-mortem-fixes-r1 -Offline: all steps passed except Tests, which reported Build FAILED with 0 warnings and 0 errors (the known sandbox failure); build and disposable-data app self-test passed.
- Shared routine loaded and ran in the fixture; dotnet msbuild Compile-item query succeeded; git diff --check passed with line-ending warnings.
- codex-run.sh: Bash failed to start, so not run. gate.ps1 and app-inputs.ps1 ran as above.
