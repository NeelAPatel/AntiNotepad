# A53-failed-save-retry-r2-review: re-review of round r2

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `fix/A53-failed-save-retry` (already checked out; never switch, merge, commit or edit product files).
Tier: High

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\fix\A53-failed-save-retry
Card: .coord/tasks/A53-failed-save-retry.md

## Computer rule
- **Computer rule (user, verbatim):** "Normal builds, tests, the gate, short repeats and the app's own background work are fine; don't stop to ask about them. Anything you start must have an end: a set number of runs or a time limit, and nothing left running when the step is done. Warn me with ⚠️⚠️ and wait for my yes only before something meant to strain the PC, or likely to keep it near full CPU or memory for more than a few minutes. This covers Codex and helpers too. The retry this ticket adds is part of the app, so this rule doesn't block it."

## This is a re-review
Read the earlier reviews `.coord/reports/A53-failed-save-retry.review.md` and `-r1.review.md`, the round brief `.coord/tasks/A53-failed-save-retry-r2.md`, its report `.coord/reports/A53-failed-save-retry-r2.md` and gate report `.coord/reports/A53-failed-save-retry-r2.gate.md` (PASS, run outside your sandbox; the 16 A53 journeys then passed 5 times in a row). Check the r1 major and the three r2 points, and the lines and paths they changed.

For every finding, say on its own line `Notes: can lose or damage notes` or `Notes: cannot lose or damage notes`, with the reason. The user decides on another fix by that line.

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. For app inputs you may build into
`build/A53-failed-save-retry-review` and run `--selftest`, or add a temporary probe there to prove a finding; delete that folder
after. Never change files under `product/`.

## Severity
Follow [stop rules](../../docs/stop-rules.md): the first review lists every proven in-scope major and its card line; a re-review checks the fixes and the lines and paths they changed. A new major elsewhere counts only for data loss, acting without the user or a safety break. Put off-card findings under `## Pending rows` for the item chat to copy as unnumbered rows to `.coord/pending.md`; they never start a fix.

## Write: `.coord/reports/A53-failed-save-retry-r2.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
