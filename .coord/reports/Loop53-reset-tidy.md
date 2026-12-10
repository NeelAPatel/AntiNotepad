# Loop53-reset-tidy report

## Summary
Approved documentation and script edits are in place. The offline gate failed during build; selftest did not run.

## Change list
- `docs/planning.md`, `.coord/templates/item.md`: planning carry-forwards and precise read-only git wording (After 1, 1.a).
- `docs/agents.md`, `docs/decisions.md`: remove stale handoff and playbook references; point scroll values to MotionTokens (After 3, 4).
- `tools/gate.ps1`, `tools/merge-preflight.ps1`: disable the MSBuild server for builds; gate also disables shared compilation, and preflight restores the previous environment (After 6).
- `tools/codex-nudge.ps1`: removed retired hook script (After 7).

## Behavior changes
Gate and preflight builds run with the MSBuild server disabled; gate also disables shared compilation. The retired periodic nudge no longer runs. The merge step now stages `status-archive.md` and `pending.md` as well as STATUS and lessons (added by the item chat from the review's minor finding).

## Out-of-scope files
None edited by Codex; the gate created its report and retained build/data folders on failure. The Claude-owned merge skill and settings were read only. Main-checkout pending rows were not inspected.

## Deviations
Gate did not pass; no code fix was identified for the sandbox named-pipe denial. An escalation request to rerun the offline gate was rejected. Review and completion remain outstanding. `tools/playground/loop-map.html` still describes the old nudge; it is outside the assigned Files.

## Checks run
- Before/after searches confirmed the stale targeted references and missing build-server variables, then their removal/addition; the merge skill names all four status files and settings has no nudge reference.
- Offline gate: FAIL, build MSB3883; selftest skipped. Seam, tokens, contract, format, scope, loop lint and size passed. See `.coord/reports/Loop53-reset-tidy.gate.md`.
- Direct offline build: access denied to `\\.\pipe\LOCAL\dotnet_...`, 0 warnings and 2 errors.
