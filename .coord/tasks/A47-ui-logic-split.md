# A47-ui-logic-split: UI and Motion hold visuals only; feature logic lives elsewhere

Tier: High · hot path (save and note navigation)
State: pending
Branch: `refactor/A47-ui-logic-split` in `.claude/worktrees/refactor/A47-ui-logic-split` (created at Approve)
Overrides: none
Director: Master 9 · LPv6.1.0 · push-triage local_504091a6-02cc-4d97-b03e-4a4cd88d9495

## Request
Follow `docs/planning.md`; mark guesses and retain the user's words.
- **Your words (2026-12-11):** "UI should be focused on the visual aspect of said feature. Motion, likewise. The actual functionality of it should stay somewhere else to avoid UI vs actual feature unlinking and breakage"; "create A46 and 47 accordingly".
- **Order:** after A46-living-test-coverage, so its checks protect the move.
- **Change:** (guess) write the rule into `docs/decisions.md` and `.claude/rules/coding.md`, add a selftest layer check, then move feature logic out of `UI/` and `Motion/`. Absorbs the pending ideas padwindow-region-split and save-nav-extraction.
- **Keep:** looks and behavior; show and hide speed (`docs/speed-baseline.md`).
- **Evidence today:** note navigation and save scheduling sit in `PadWindow`; swipe decision and animation share `UI/NoteSwipe.cs`.
- **Open (ask the user):** whether to record the rule as a decision before this item starts, so new work stops adding logic to `UI/` (Master 9 suggestion).
