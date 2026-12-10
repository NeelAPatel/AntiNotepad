# Loop44b-2-limit-resume-r3

## Summary
Fixed the five wrapper faults found in the real-wrapper fake-Codex checks.

## Changes
- Limit output reaches stdout; timestamp-free error events are scoped to the latest wrapper attempt.
- Snapshots compare HEAD and Git status paths with content hashes, including renames; ignored files are not watched.
- Runs with extra arguments wait for the user and cannot resume. A non-limit resume failure retains and refreshes the record for a later manual resume.
- Added child-process and snapshot/resume regression cases and updated the agent guidance.

## Behavior changes
Limit alerts and LIMIT lines are visible. Changed, reverted, deleted, renamed and newly dirty paths are detected at snapshot comparison. A failed resume cannot be auto-resumed again.

## Out-of-scope files
None changed, apart from this requested report and the offline gate's generated report.

## Deviations
None. Bash and Codex were not run, per the rework brief.

## Checks run
- `codex-feed.ps1 -SelfTest`: pass.
- `codex-preview.ps1 -SelfTest`: pass.
- `tools/gate.ps1 -Task Loop44b-2-limit-resume-r3 -Offline`: pass; existing loop-lint budget warnings for lessons and the item card.

## Hand checks
The item chat will run the real wrapper with fake Codex and the shell checks.
