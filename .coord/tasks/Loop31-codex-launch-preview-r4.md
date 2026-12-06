# Loop31-codex-launch-preview-r4: stop suffix stripping from eating real item names

Role: quick, one small fix in one function. Work folder: F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop31-codex-launch-preview
Why this round: re-review `.coord/reports/Loop31-codex-launch-preview-r3.review.md` (read it first), one major finding: `A39-modularity-audit` is a real item card, but the suffix stripping in `.coord/tools/codex-preview.ps1` (about lines 52-54) removes `-audit` and looks for `A39-modularity.md`. Never switch, merge or commit; offline; no git writes; never run codex-run.sh without `CODEX_DRY=1`.
1. Card lookup: look for `.coord/tasks/<name>.md` first; if absent strip ONE trailing suffix (`-rN`, `-review`, `-audit`, `-plan`) and try again, repeating until a card exists or no suffix is left. A real card name always wins over stripping. Look in the main checkout's `.coord/tasks` as well as the worktree's, as the script already does.
2. Selftest: add cases: a card named `<X>-audit` resolves as itself; `<X>-audit-review` resolves to `<X>-audit`; the plain `-review`/`-audit` cases still resolve to the parent. Use temp fixtures.
Only `.coord/tools/codex-preview.ps1` may change.
Done means: `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 -SelfTest` PASS; `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 preview director A39-modularity-audit .coord/tasks/A39-modularity-audit.md` exits 0 (the card is in the main checkout; if absent in this worktree, say so); the Loop25 audit and Loop31 review previews still exit 0; `git diff --stat` shows only the allowed file. Final message is the report: summary, checks run, doubts.

## Files
- `.coord/tools/codex-preview.ps1`
