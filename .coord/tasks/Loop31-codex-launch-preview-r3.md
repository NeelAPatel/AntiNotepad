# Loop31-codex-launch-preview-r3: fix two proven review findings

Role: terra, two proven fixes in the preview script. Work folder: F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop31-codex-launch-preview
Why this round: Codex review `.coord/reports/Loop31-codex-launch-preview.review.md` (read it first) returned rework with two major findings. Never switch, merge or commit; offline; no git writes; never run codex-run.sh without `CODEX_DRY=1`.
1. Card lookup: strip a trailing `-rN`, `-review`, `-audit`, `-plan` (and combinations like `-r2-review`) to find the item card; keep brief bytes separate in the fingerprint and hash the parent card's Files (empty Files is allowed when the brief is an audit or plan: show "May touch: none listed (read-only task)" and do not fail). Goal and Must-not-touch come from the parent card Plan, or the brief's own `Goal`/`Must not` lines when present; never print "Not found in Plan" for a valid review or audit brief.
2. Fingerprint: include effective `CODEX_NETWORK`, and the effective model and effort of every role reachable by failover (role, then its next tiers), and print them in the preview. Read the tier table from `codex-run.sh` as before; do not edit the table.
3. Selftest: add cases: `<ID>-review`, `<ID>-audit`, `<ID>-plan` briefs resolve and preview (no exit 3); changing `CODEX_NETWORK` or `CODEX_EFFORT` changes the fingerprint.
Only `.coord/tools/codex-preview.ps1` may change (and `.coord/tools/codex-run.sh` only if a flag must be passed through; say so in the report).
Done means: `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 -SelfTest` PASS; preview of `.coord/tasks/Loop25-doc-budgets-audit.md` as role director and of `.coord/tasks/Loop31-codex-launch-preview-review.md` as reviewer both exit 0; `git diff --stat` shows only the allowed file(s). Report `.coord/reports/Loop31-codex-launch-preview-r3.md`: summary, checks run, doubts.

## Files
- `.coord/tools/codex-preview.ps1`
