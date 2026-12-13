# A45-release-e2e-review: lens review

Card: .coord/tasks/A45-release-e2e.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\A45-release-e2e

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `chore/A45-release-e2e` (already checked out; never switch, merge, commit or edit product files).
Tier: High

## Inputs
- Item card: `.coord/tasks/A45-release-e2e.md` (Request, Plan with "After" and "Must not change", Files, Contracts, Approve), plus
  any round briefs `.coord/tasks/A45-release-e2e-rN.md`
- Implementer report: `.coord/reports/A45-release-e2e.md` and, after a rework, `.coord/reports/A45-release-e2e.md`
- Gate report: `.coord/reports/A45-release-e2e.gate.md`
- Diff: `git diff dev...HEAD -- product` plus uncommitted changes (`git diff -- product`)

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. For app inputs you may build into
`build/A45-release-e2e-review` and run `--selftest`, or add a temporary probe there to prove a finding; delete that folder
after. Never change files under `product/`.

## Severity
Follow [stop rules](../../docs/stop-rules.md): the first review lists every proven in-scope major and its card line; a re-review checks the fixes and the lines and paths they changed. A new major elsewhere counts only for data loss, acting without the user or a safety break. Put off-card findings under `## Pending rows` for the item chat to copy as unnumbered rows to `.coord/pending.md`; they never start a fix.

## Write: `.coord/reports/A45-release-e2e.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.

Round reports and briefs include A45-release-e2e-r2. Also check the release-notes text against the v0.7.2..HEAD changes a release user can see.
