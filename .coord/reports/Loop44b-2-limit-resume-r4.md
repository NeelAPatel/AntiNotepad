# Loop44b-2-limit-resume-r4 report

## Summary
Fixed reset selection, approval validation, limit handling and automatic resume authorization.

## Change list
- Use current attempt readings and future exhausted resets; fall back to the current error time.
- Compare resume settings against the current approved preview; surface limit handling failures.
- Bind timers to stop IDs, consume authorization before resume, and show dates for later days.
- Update agent instructions and regression fixtures.

## Behavior changes
Unknown reset requires an explicit early-resume request. Snapshot failure alerts and waits; no other session supplies usage. Stale automatic resume commands are refused.

## Out-of-scope files
None; this report and the offline gate report are generated artifacts.

## Deviations
Bash syntax and fake-Codex checks are reserved for the item chat per the brief. The timer cancellation fixtures exercise the authorization check directly; end-to-end timer behavior remains for the item chat.

## Checks run
Both PowerShell selftests pass; offline gate passes with existing documentation budget warnings. git diff --check passes.

## Hand checks
Item chat: run shell syntax and fake-Codex stop, error, timer cancellation, manual resume and newer-stop scenarios.
