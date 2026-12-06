# Loop29-ready-hook-review: lens review of Loop29-ready-hook

Role: reviewer (fresh run, read-only). This item is loop tooling (no `product/` changes). Branch `chore/Loop29-ready-hook` (checked out; never switch, merge, commit or edit files except the report).
Tier: Medium

## Inputs
- Card: `.coord/tasks/Loop29-ready-hook.md` (Request, Findings, Plan, Files, Approve)
- Implementer report: `.coord/reports/Loop29-ready-hook.md`; gate: `.coord/reports/Loop29-ready-hook.gate.md` (PASS)
- Diff: `git diff dev...HEAD`

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including the plan-bounds item. Focus on:
- False blocks: can `tools/ready-check.ps1` block a legitimate chat (director quoting, merged items, worktree vs main checkout, `-Ready` run from another worktree, CRLF/UTF-8 transcript lines, very large transcripts)?
- False passes: any hand-typed READY that still gets through (stamp location, tip compare, id matching by branch suffix, `stop_hook_active`)?
- `tools/merge-preflight.ps1`: stamp write/delete must not change anything it prints or its exit codes.
- `.claude/settings.json`: existing hooks untouched; new Stop and SendMessage entries valid.
Do not run anything that binds ports or launches AntiNotepad. Offline only. You may run `pwsh -NoProfile -File tools/ready-check.ps1 -SelfTest`.

## Write: `.coord/reports/Loop29-ready-hook.review.md`
In the skill's format. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
