# A46-living-test-coverage: tests tied to feature IDs that survive app and design changes

Tier: Medium · test regime
State: pending
Branch: `chore/A46-living-test-coverage` in `.claude/worktrees/chore/A46-living-test-coverage` (created at Approve)
Overrides: none
Director: Master 9 · LPv6.1.0 · push-triage local_504091a6-02cc-4d97-b03e-4a4cd88d9495

## Request
Follow `docs/planning.md`; mark guesses and retain the user's words.
- **Your words:** "we need to start making some sort of test coverage that can be used even when the app evolves in terms of features and design" (2026-12-10); "create A46 and 47 accordingly" (2026-12-11).
- **Order:** after A45-release-e2e, before A47-ui-logic-split (Master 9 and A45 chat advice; the user accepted by this request).
- **Change:** (guess) every feature ID in `docs/feature-register.md` and every design rule names its automated check or hand step, or says it has none; the gate fails when a new setting or shortcut has no row, or a named check is gone.
- **Keep:** app behavior.
- **Notes from Master 9:** check behavior at the model or session level (the seam A47 will create), not through today's window controls; reuse the T30 headless probe.
- **Starting point:** A45's feature table (117 rows: none fully tested) and `.coord/reports/A45-release-e2e-audit.md`.
- **Not in this item:** moving code (A47), new features.
