# Loop31-codex-launch-preview-r4-review: re-review after rework r4

Role: reviewer (fresh run, read-only). Work folder: F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop31-codex-launch-preview
Branch: `chore/Loop31-codex-launch-preview` (checked out; never switch, merge, commit or edit any file except the report). Tier: Medium. Loop tooling only, no product code.

## Do
Re-review round r4 only: the card lookup in `.coord/tools/codex-preview.ps1` (brief `.coord/tasks/Loop31-codex-launch-preview-r4.md`; previous finding in `.coord/reports/Loop31-codex-launch-preview-r3.review.md`). Diff: `git diff dev...HEAD -- .coord/tools`. Confirm the finding is fixed with proof (real `-audit` card resolves as itself; `-audit-review` resolves to it; plain suffix cases still resolve), then look for new bugs the fix introduced (worktree vs main checkout lookup, a brief with no card at all, fingerprint stability). Offline; never run codex-run.sh without `CODEX_DRY=1`. Earlier focus items are closed.

## Write: `.coord/reports/Loop31-codex-launch-preview-r4.review.md`
Short findings with proof, then one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.

## Files
Only this file may be written:
- `.coord/reports/Loop31-codex-launch-preview-r4.review.md`
