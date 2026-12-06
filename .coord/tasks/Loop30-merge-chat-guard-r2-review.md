# Loop30-merge-chat-guard-r2-review: lens review of Loop30-merge-chat-guard-r2

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `chore/Loop30-merge-chat-guard` (already checked out; never switch, merge, commit or edit product files).
Tier: Medium

## Inputs
- Item card: `.coord/tasks/Loop30-merge-chat-guard.md` (Request, Plan with "After" and "Must not change", Files, Contracts, Approve), plus
  any round briefs `.coord/tasks/Loop30-merge-chat-guard-rN.md`
- Implementer report: `.coord/reports/Loop30-merge-chat-guard.md` and, after a rework, `.coord/reports/Loop30-merge-chat-guard-r2.md`
- Gate report: `.coord/reports/Loop30-merge-chat-guard-r2.gate.md`
- Diff: `git diff dev...HEAD` (no product code here: `tools/merge-guard.ps1`, `.claude/settings.json`, `docs/claude-hooks.md`)

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. You may build into
`build/Loop30-merge-chat-guard-review` and run `--selftest`, or add a temporary probe there to prove a finding; delete that folder
after. Never change files under `product/`.

## Write: `.coord/reports/Loop30-merge-chat-guard-r2.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.

## Focus (this item)
Work folder: this worktree. Try to break the guard: tokenization gaps (`git -C`, `&`, quoted refs, chained commands), a director chat that still gets blocked wrongly, an item chat that slips through (e.g. renamed title, PowerShell tool, `git push origin HEAD:dev`), fail-open paths that hide a real bug, and whether `.claude/settings.json` wiring matches the other hooks. `build/replay.py` replays real transcripts. Known and accepted: titles are editable; a button click reads as human; bare shorthand IDs in old chats are blocked.
