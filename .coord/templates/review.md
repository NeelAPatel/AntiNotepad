# <round>-review: lens review of <round>

Card: .coord/tasks/<ID-slug>.md

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `<prefix>/<ID-slug>` (already checked out; never switch, merge, commit or edit product files).
Tier: <Medium | High>

## Inputs
- Item card: `.coord/tasks/<ID-slug>.md` (Request, Plan with "After" and "Must not change", Files, Contracts, Approve), plus
  any round briefs `.coord/tasks/<ID-slug>-rN.md`
- Implementer report: `.coord/reports/<ID-slug>.md` and, after a rework, `.coord/reports/<round>.md`
- Gate report: `.coord/reports/<round>.gate.md`
- Diff: `git diff <base>...HEAD -- product` plus uncommitted changes (`git diff -- product`)

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. For app inputs you may build into
`build/<ID-slug>-review` and run `--selftest`, or add a temporary probe there to prove a finding; delete that folder
after. Never change files under `product/`.

## Severity
Follow [stop rules](../../docs/stop-rules.md): the first review lists every proven in-scope major and its card line; a re-review checks the fixes and the lines and paths they changed. A new major elsewhere counts only for data loss, acting without the user or a safety break. Put off-card findings under `## Pending rows` for the item chat to copy as unnumbered rows to `.coord/pending.md`; they never start a fix.

## Write: `.coord/reports/<round>.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
