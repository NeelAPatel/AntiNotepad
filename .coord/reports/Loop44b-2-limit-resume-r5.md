# Loop44b-2-limit-resume-r5

- Summary: Fixed the two recovery faults from re-review.
- Change list: Remove the previous limit record before recording a new stop; remove a partial record if saving fails. Run the approval check with the recorded work folder, sandbox, network and role effort, restoring the caller environment afterward. Added regression cases and updated `docs/agents.md`.
- Behavior changes: An incomplete limit stop leaves no resumable record but keeps the saved brief; a non-limit resume failure keeps its record. Resume needs no launch-setting environment variables, and altered settings still fail approval.
- Out-of-scope files: None intentionally changed. The offline gate generated its usual ignored report.
- Plan deviations: None. As requested, a first snapshot failure leaves no record; this limit is documented.
- Checks: Both PowerShell selftests passed; offline gate passed (loop-only checks; scope reported one changed file; existing lint budget warnings). Git Bash and fake-Codex checks were left to the item chat as instructed.
- Hand checks: Pending item chat's shell and fake-Codex checks.
