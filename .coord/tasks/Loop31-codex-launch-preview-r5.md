# Loop31-codex-launch-preview-r5: briefs name their card; no more name guessing

Card: .coord/tasks/Loop31-codex-launch-preview.md
Role: terra, a focused rewrite of one function plus one-line template and doc edits. Work folder: F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop31-codex-launch-preview
Why this round: three review rounds each fixed one failure of guessing a brief's parent card from its file name and created the next (`.coord/reports/Loop31-codex-launch-preview-r4.review.md`, read it first). The user chose: an explicit `Card:` line. Never switch, merge or commit; offline; no git writes; never run codex-run.sh without `CODEX_DRY=1`.
1. `.coord/tools/codex-preview.ps1`: delete all suffix stripping. The card is the file named by the brief's first-lines `Card: <path>` line (relative to the repo or worktree root; must exist, else refuse with a message naming the fix). With no `Card:` line the brief is its own card. If the chosen card has no `## Files` section and the task is not read-only (a brief whose Files lists only a `.coord/reports/` file counts as read-only), refuse with "add a Card: line naming the item card". Goal, Must-not-touch and the fingerprint's Files part come from the chosen card; the brief's own bytes stay in the fingerprint; changing the named card's Files must change the fingerprint. Keep every other check as is (work folder, OK, network, failover, args).
2. Selftest: replace the suffix cases with: no Card line plus a card with Files works; `Card:` line resolves a review brief to its parent; a parent Files change changes the fingerprint; a missing Card path refuses; a real card named `<X>-audit` with no Card line resolves as itself; a brief with no Files and no Card line refuses.
3. Templates: add one line `Card: .coord/tasks/<ID-slug>.md` under the title of `.coord/templates/review.md`, `.coord/templates/round.md` and `.coord/templates/findings.md`.
4. `docs/agents.md` Launch paragraph (the one added by Loop31): add one sentence: a brief that is not the item card names it on a `Card:` line.
Only these files may change: the script, the three templates, `docs/agents.md` (Launch paragraph only).
Done means: `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 -SelfTest` PASS; the preview of `.coord/tasks/Loop31-codex-launch-preview-r4-review.md` fails with the add-a-Card-line message, and of this brief (r5) exits 0 showing the parent's Files; `git diff --stat` shows only the allowed files. Final message is the report: summary, checks run, doubts.

## Files
- `.coord/tools/codex-preview.ps1`
- `.coord/templates/review.md`
- `.coord/templates/round.md`
- `.coord/templates/findings.md`
- `docs/agents.md`
