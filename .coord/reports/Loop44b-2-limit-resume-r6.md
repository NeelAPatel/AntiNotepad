## Summary
Each stop record is retired before a launch and permits one resume.

## Change list
- Retire records before fresh and resumed launches; refuse used records.
- Save new stop records through a temporary file and restore retry eligibility only after a non-limit resume failure.
- Update agent documentation and add failure-path selftests.

## Behavior changes
A failed retirement prevents launch. An unreadable record is removed before a fresh launch, or blocks launch if removal fails. A second limit can leave a used record if deletion fails; it cannot be resumed. Dry runs leave records alone.

## Out-of-scope files
None; this report and the offline gate report are requested artifacts.

## Plan deviations
None.

## Checks run
- Feed and preview PowerShell selftests: PASS, including locked-file deletion and retirement failures.
- Offline gate: PASS; loop-only checks skip product build and selftests. Existing document budget warnings remain.
- `git diff --check`: PASS.
- Git Bash and Codex were not run per brief.

## Hand checks
Item chat to run shell and fake-Codex scenarios, including dry run and both launch paths.
