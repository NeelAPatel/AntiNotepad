# Loop24-loop-check-fixes-review: lens review of Loop24-loop-check-fixes

Role: reviewer (fresh run, read-only). This item changes loop scripts only; no product code.
Branch: `chore/Loop24-loop-check-fixes` (already checked out; never switch, merge, commit or edit any file except the report).
Tier: Medium

## Inputs
- Item card: `.coord/tasks/Loop24-loop-check-fixes.md` (Request, Plan, Files, Approve, Check)
- Implementer report: `.coord/reports/Loop24-loop-check-fixes.md`
- Gate report: `.coord/reports/Loop24-loop-check-fixes.gate.md`
- Diff: `git diff dev...HEAD` (script files under `tools/` and `.coord/tools/`)

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including the plan-bounds item (Plan steps 1-7; guard rules and `tools/guard.mode` must stay untouched). Focus: do hooks stay fail-open (a `Write-HookError` failure can never change a hook's exit code or output)? Is the poteto Stop pre-scan safe (never returns `past-first-turn` for a first turn, falls back to JSON on odd layouts)? Does `merge-preflight.ps1` keep its merge-time throwing behaviour? Does `loop-lint.ps1` `stale-version` produce false positives on legitimate history text? Offline only; do not run network or ports.

## Write: `.coord/reports/Loop24-loop-check-fixes.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
