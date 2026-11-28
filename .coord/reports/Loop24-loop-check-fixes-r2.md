# Loop24-loop-check-fixes-r2 report

Addressed both findings from `Loop24-loop-check-fixes.review.md` in this worktree, offline, without Git writes.

- `tools/poteto-gate.ps1`: the Stop pre-scan now abandons its fast path when a line contains a JSON Unicode escape or has an uncertain user-record shape. Those transcripts continue through the existing JSON parser. Added regressions for escaped `isMeta` and `tool_result` records after an item turn without a Skill call; both expect `first-turn-missing` (hook exit 2).
- `tools/loop-lint.ps1`: `stale-version` ignores lines containing `(?i)\b(since|introduced|history|changelog|formerly|before|until)\b`, allowing plainly historical version references.

## Checks

- `pwsh -NoProfile -File tools/poteto-gate.ps1 -SelfTest`: PASS.
- `pwsh -NoProfile -File tools/loop-lint.ps1`: PASS (67 files); existing hot-file budget warnings only.
- `git diff --check`: PASS.

Only the two requested scripts were edited, plus this report. No Git writes were performed.
