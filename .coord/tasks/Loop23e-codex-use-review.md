# Loop23e-codex-use-review: lens review of Loop23e-codex-use

Role: reviewer (fresh run, read-only). No product code changed in this item; review the tooling and text.
Branch: `chore/Loop23e-codex-use` (already checked out; never switch, merge, commit or edit any file except the report).
Tier: Medium

## Inputs
- Item card `.coord/tasks/Loop23e-codex-use.md` (Request, Plan "After" and "Must not change", Files, Approve)
- Implementer report `.coord/reports/Loop23e-codex-use.md`; gate report `.coord/reports/Loop23e-codex-use.gate.md` (PASS)
- Diff: `git diff dev...HEAD` (3 commits): `docs/agents.md`, `.coord/tools/codex-run.sh`, `tools/codex-use-check.ps1`, `tools/codex-nudge.ps1`, `.claude/settings.json`, `.claude/skills/review-task/SKILL.md`

## Do
Check, with evidence: (1) the rule text in `docs/agents.md` matches the Plan and contradicts no rule in `AGENTS.md` or `docs/loop.md`; (2) both scripts always exit 0 and never block, with correct matching (build run = quick, terra, worker, director, backup with exit=0 and task `<ID-slug>` or `-rN`; review = `reviewer` with `<ID-slug>[-rN]-review`; suffixes `-audit`, `-sN`, `-plan` never count); (3) `codex-run.sh` is unchanged unless `CODEX_NETWORK=1` (empty array under `set -u`, quoting, ledger line); (4) the hook line in `.claude/settings.json` is valid and changes nothing else; (5) Must-not-change items untouched. Run only offline checks: `pwsh -NoProfile -File tools/codex-use-check.ps1 -SelfTest`, `tools/codex-nudge.ps1 -SelfTest`. No ports, servers, browser or network. Never launch AntiNotepad.

## Write: `.coord/reports/Loop23e-codex-use.review.md`
Findings ranked, each with file:line, failing input and why it matters; "None" if none. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
