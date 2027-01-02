# A53-failed-save-retry-review: lens review of A53-failed-save-retry

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `fix/A53-failed-save-retry` (already checked out; never switch, merge, commit or edit product files).
Tier: High

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\fix\A53-failed-save-retry
Card: .coord/tasks/A53-failed-save-retry.md

## Computer rule
- **Computer rule (user, verbatim):** "Normal builds, tests, the gate, short repeats and the app's own background work are fine; don't stop to ask about them. Anything you start must have an end: a set number of runs or a time limit, and nothing left running when the step is done. Warn me with ⚠️⚠️ and wait for my yes only before something meant to strain the PC, or likely to keep it near full CPU or memory for more than a few minutes. This covers Codex and helpers too. The retry this ticket adds is part of the app, so this rule doesn't block it."

## Already known
The gate fails on two things: the two contract rows for a disappeared folder (`Store.Flush()` still returns true) and `UI/PadWindow.cs` 726 lines over its 687 max. List them, then look hard for anything else: this review feeds the last automatic fix run. Check lost-text and lost-change paths, retry stop on success, quit and session end, the startup unavailable mode, hidden pad, and whether each new journey would fail without its part of the fix.

## Inputs
- Item card: `.coord/tasks/A53-failed-save-retry.md` (Request, Plan with "After" and "Must not change", Files, Contracts, Approve), plus
  any round briefs `.coord/tasks/A53-failed-save-retry-rN.md`
- Implementer report: `.coord/reports/A53-failed-save-retry.md` and, after a rework, `.coord/reports/A53-failed-save-retry.md`
- Gate report: `.coord/reports/A53-failed-save-retry.gate.md`
- Diff: `git diff dev...HEAD -- product` plus uncommitted changes (`git diff -- product`)

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. For app inputs you may build into
`build/A53-failed-save-retry-review` and run `--selftest`, or add a temporary probe there to prove a finding; delete that folder
after. Never change files under `product/`.

## Severity
Follow [stop rules](../../docs/stop-rules.md): the first review lists every proven in-scope major and its card line; a re-review checks the fixes and the lines and paths they changed. A new major elsewhere counts only for data loss, acting without the user or a safety break. Put off-card findings under `## Pending rows` for the item chat to copy as unnumbered rows to `.coord/pending.md`; they never start a fix.

## Write: `.coord/reports/A53-failed-save-retry.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
