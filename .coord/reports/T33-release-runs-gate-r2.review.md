# T33-release-runs-gate lens review

## Findings (proven)

1. **[minor]** [try-release.ps1](/F:/LocalVSProj/Visual%20Studio%20Apps/AntiQuickPad/.claude/worktrees/chore/T33-release-runs-gate/tools/try-release.ps1:72) — Silver can be claimed after the launcher releases its mutex probe and before the trial starts. The trial then signals the existing Silver instance and exits; the launcher reports that the trial did not run. The five-second check prevents the earlier false success for that prompt-exit path, but it does not eliminate the race. The card’s failure rule says the launcher must say when Silver is already in use.

## Pending rows

- None.

## Behavior changes check

The original build report is stale: it says the changes are incomplete and still describes the job-permission conflict as major. The r1 and r2 reports describe the subsequent changes. The card expressly accepts job-level write permission for the draft job, including artifact download.

The earlier release-documentation finding is resolved: [releasing.md](/F:/LocalVSProj/Visual%20Studio%20Apps/AntiQuickPad/.claude/worktrees/chore/T33-release-runs-gate/docs/releasing.md:7) restores the ancestor check and main move, and `dev-loop.md` points to that procedure. The latest requested fixes are present: encoding-independent comparison and its code-page test, the remote commit check and STATUS step, and 30-minute limits on both jobs.

## Scope and plan check

The reviewed diff is within the card’s listed files and serves its plan. The workflow runs the check before packaging, makes the draft job depend on it, verifies the artifact and tag, and invokes draft creation with `--draft`. The launcher supplies a fresh data folder and Silver identity; the app code selects separate instance and storage paths from those values.

## Unproven risks

- The Silver occupancy probe and launch are not atomic; the five-second heuristic cannot establish ownership in every possible timing.
- The real GitHub tag workflow, private-repository permissions, artifact handoff, draft download and publication remain unproven until the approved practice-repository exercise.

## Checks run

- Read the card, skill, stop rules, reports, complete requested diff, and relevant app and gate callers.
- Checked PowerShell’s parsing of the workflow’s version argument: it produced the expected version.
- No app was launched and no GitHub operation was run. The previously reported self-tests, offline gate and refusal checks were accepted as supplied, without rerunning them.

VERDICT: accept