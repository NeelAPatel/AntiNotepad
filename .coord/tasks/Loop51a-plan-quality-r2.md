# Loop51a-plan-quality-r2: close two holes in the card check and restore two dropped rules

Card: .coord/tasks/Loop51a-plan-quality.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop51a-plan-quality

Rework round of `Loop51a-plan-quality`. Read the card first: its Plan, Files and "For Codex" section still apply. Read-only git is fine; never commit. Offline only.

Tier: Medium
Role: terra at high effort, because this is fix round 1 of the Run table.

## Why this round
Proven review findings (`.coord/reports/Loop51a-plan-quality.review.md`), card After 6:
1. A restricted path passes the check when written as `.\.claude\settings.json` or `foo/../.claude/settings.json`. Refuse any Files path that is not canonical (backslash, a leading `./`, or a `.` or `..` segment) or normalize fully before the restriction test; either way both examples must be refused.
2. An After bullet without a number is ignored by `-Check`. `-Check` refuses a list line in the After block that has no number. Normal approval (no `-Check`) must behave exactly as before.

Plan deviation: the build removed two rules from `.coord/templates/item.md` that no After line replaces. Restate both, briefly, in `docs/planning.md`:
3. Every card's Request has Your words, Change, Never and You will see; the other fields only when they apply (UI, motion).
4. Only the files listed under `## Files` may change (`tools/gate.ps1` reads the list); anything else needs an "Out-of-scope files" line in the report.

The skill-file findings are already fixed by Claude; do not touch `.claude/`.

## Change to the plan
None.

## Files
- `tools/approve.ps1`
- `docs/planning.md`

## Done means
- `pwsh -NoProfile -File tools/approve.ps1 -Task x -Prefix chore -ParserSelfTest` passes with new cases for 1 (both paths) and 2, shown failing first.
- `pwsh -NoProfile -File tools/approve.ps1 -Task Loop51a-plan-quality -Check` passes and changes nothing.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop51a-plan-quality-r2 -Offline` passes.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | Findings 1 and 2 with selftest cases | parser selftest passes with the new cases |
| 1 | A | 2 | terra:high | Restore the two dropped rules | both sentences are in `docs/planning.md` |

Report: `.coord/reports/Loop51a-plan-quality-r2.md`, short: Summary; change list; behavior changes; out-of-scope files; plan deviations; checks run.
