# Loop29-ready-hook-r2-review: lens review of Loop29-ready-hook-r2

Role: reviewer (fresh run, read-only). Loop tooling, no `product/` changes. Branch `chore/Loop29-ready-hook` (checked out; never switch, merge, commit or edit files except the report).
Tier: Medium

## Inputs
- Card `.coord/tasks/Loop29-ready-hook.md`; round brief `.coord/tasks/Loop29-ready-hook-r2.md`; first review `.coord/reports/Loop29-ready-hook.review.md` (two major findings)
- Implementer reports `.coord/reports/Loop29-ready-hook.md`, `.coord/reports/Loop29-ready-hook-r2.md`; gate `.coord/reports/Loop29-ready-hook-r2.gate.md` (PASS)
- Diff: `git diff dev...HEAD`

## Do
Follow `.agents/skills/lens-review/SKILL.md`. First prove each of the two earlier findings is fixed: (1) a stamp write failure leaves preflight output and exit code unchanged; (2) a `-Ready` call from the wrong worktree keeps another item's stamp. Then look for anything new the fix introduced (stamp deleted or kept wrongly, `$problems.Contains` matching, fixtures that pass for the wrong reason, a stale stamp passing the hook). Offline only; no ports, no AntiNotepad launch. You may run both `-SelfTest` scripts.

## Write: `.coord/reports/Loop29-ready-hook-r2.review.md`
In the skill's format. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
