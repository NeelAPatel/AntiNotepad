# T33-release-runs-gate build report

Stopped before hand test: lens review found two major issues, including a conflict between the approved job-level permission design and the request's step-only write access. The changes are incomplete and must not be used for a release.

## Changes and behavior
- Added release checks and disposable-repository refusal tests for off-main tags, old notes and gate failure.
- Added extracted-zip Production self-test, a two-job draft workflow, a draft trial launcher and aligned release documentation.
- Intended behavior is to gate before packaging, make a draft and try isolated downloaded bytes; review findings prevent accepting that behavior.

## Lens review
- Major: the draft job grants contents write to the artifact download step as well as draft creation. GitHub job permissions apply to all steps; the approved plan conflicts with the request's step-only permission rule. Re-plan the draft job.
- Major: Silver can become occupied after the launcher's vacancy probe and before app launch; the existing instance may be signaled and the trial falsely reported as finished. Verify ownership and coordinate launch.
- Verdict: rework; separate review still required after fixes.

## Checks
- `release-check.ps1 -SelfTest`: PASS; all three refusals printed.
- Local package: PASS, including `Extracted zip self-test: PASS`.
- `try-release.ps1 -SelfTest`: could not run; sandbox denied creation of the disposable HKCU test key.
- `gate.ps1 -Task T33-release-runs-gate -Offline`: GATE: PASS; 80 tests passed; existing loop budget warnings.
- Real failing gate in a throwaway clone: not run; card assigns it to Claude.

## Scope and deviations
Only listed files changed, plus this report and the gate-generated report. No product code, tags, GitHub calls, releases or settings changed. Step 2 and step 3 remain incomplete. The practice repository and real GitHub flow remain untested. A new fix run requires the user's explicit yes, after the plan conflict is resolved.

## Hand checks
Do not run the launcher or test a draft until the findings are fixed and reviewed. Claude should rerun the registry self-test outside the sandbox. The user must approve creation and pushing of the practice repository separately.
