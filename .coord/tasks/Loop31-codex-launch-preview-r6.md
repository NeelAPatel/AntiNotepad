# Loop31-codex-launch-preview-r6: a Card line must stay inside the checkout

Card: .coord/tasks/Loop31-codex-launch-preview.md
Role: quick, one small check in one function. Work folder: F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop31-codex-launch-preview
Why this round: re-review `.coord/reports/Loop31-codex-launch-preview-r5.review.md` (read it first), one major finding: a relative `Card:` path with `..` segments can resolve to a file outside both checkouts and is accepted as the card. Never switch, merge or commit; offline; no git writes; never run codex-run.sh without `CODEX_DRY=1`.
1. `.coord/tools/codex-preview.ps1` (about lines 59-66): after joining the relative Card path to each checkout root, canonicalize it (`[IO.Path]::GetFullPath`) and accept it only if it stays inside that root's `.coord/tasks` folder; otherwise refuse with a message naming the fix ("Card must be a file under .coord/tasks of this checkout"). Absolute paths keep refusing.
2. Selftest: add a case where a `..` path reaches an existing file outside `.coord/tasks` (use a temp fixture) and must refuse; keep every existing case passing.
Only `.coord/tools/codex-preview.ps1` may change.
Done means: `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 -SelfTest` PASS; the preview of `.coord/tasks/Loop31-codex-launch-preview-r5.md` still exits 0; `git diff --stat` shows only the allowed file. Final message is the report: summary, checks run, doubts.

## Files
- `.coord/tools/codex-preview.ps1`
