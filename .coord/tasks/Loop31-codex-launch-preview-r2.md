# Loop31-codex-launch-preview-r2: polish the launch preview and close two check gaps

Role: terra, small edits to two scripts Codex wrote last run. Work folder: F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop31-codex-launch-preview
Read `AGENTS.md`, the Plan in `.coord/tasks/Loop31-codex-launch-preview.md`, then `.coord/tools/codex-preview.ps1` and `.coord/tools/codex-run.sh`. Never switch, merge or commit; offline; no git writes.
1. Goal line: print one line only (first sentence of Plan "After", cut at the first full stop followed by a space, max 160 chars).
2. Drift flags: ignore branch names, `~/` paths, anything under a "Must not touch" / "Must not change" line, and anything already ignored. Keep the Files-vs-brief rule for the rest. Warnings only.
3. Extra args: `codex-run.sh` passes its extra Codex args (`"$@"` after the 3rd) to `check`, and the fingerprint includes them.
4. Edit race: `codex-run.sh` copies the brief to a temp file once, checks that copy, and runs Codex from that same copy (so the checked bytes are the run bytes); the fingerprint must not depend on the file path. Delete the copy on exit.
5. Keep `-SelfTest` passing; add a case for 1 to 3 (a brief with Must-not-touch paths gives no drift flag; changed extra args need a new OK).
Only `.coord/tools/codex-preview.ps1`, `.coord/tools/codex-run.sh` (and the selftest inside the script) may change.
Done means: `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 -SelfTest` PASS; `CODEX_DRY=1` run still prints PLAN; preview of `.coord/tasks/Loop31-codex-launch-preview.md` shows a one-line Goal; `git diff --stat` only those 2 files. Report `.coord/reports/Loop31-codex-launch-preview-r2.md`, short: summary, checks run, doubts.

## Files
- `.coord/tools/codex-preview.ps1`
- `.coord/tools/codex-run.sh`
