# A40g-status-feedback-b4: close test gaps, preview, final report

Run 4 of 5 for card `.coord/tasks/A40g-status-feedback.md`. Read `AGENTS.md`, `.claude/rules/coding.md`, the card, the findings report (lab match table), and reports b1, b1b, b2, b3a, b3b in `.coord/reports/`. Lab copies: `.coord/scratch/a40g-lab/`.

Role: quick, because it is tests and a report on finished code. Branch checked out: never switch, merge or commit; do not edit `.coord/STATUS.md` or the card. Never launch AntiNotepad; offline only; `AVALONIA_TELEMETRY_OPTOUT=1`; build into `build/A40g-status-feedback-check`, run `--selftest` with a 5 minute limit, **stop that process before building again**, delete the folder at the end. Do NOT run `dotnet format`. Change production code only if a check proves a bug, and say so.

## Do
1. Add the deterministic checks earlier runs left open, in `SelfTest/Controls.Dialogs.cs` and `Controls.Status.cs` (each file stays <= 400 lines; split to `Controls.Dialogs.Keys.cs` if needed, registered through `Contracts.cs`, never `Run.cs`): a scrim pointer press does nothing when `ScrimDismiss` is false and closes with `Dismissed` when true; the dialog opens with scale .97 only when `Anim.Reduced` is false (frame driver); toast time bar exists only with an action, not persistent and not Reduced; hover pause stops the toast timer and leaving resumes it; a bar `SetValue` with `Anim.Reduced = true` still animates (already there, keep); a count badge pop is skipped when Reduced.
2. Fill the **Lab match table** in `.coord/reports/A40g-status-feedback.md` (final report, same sections as other items: 1 Summary, 2 Change list per commit, 3 Lab-match table with `constant | product file:line | lab file:line | match` for every row of the findings table (read both sides, mark any mismatch), 4 Behavior changes (copy the visible differences from the b3a and b3b reports), 5 Out-of-scope files, 6 Deviations, 7 Checks run, 8 Hand checks for the user).
3. Break one new check, see it fail, restore, say which.

## Done means
Build 0 warnings; `--selftest` ends `SELFTEST PASS`; `pwsh tools/check-design-tokens.ps1` passes; the report exists with a complete table. Stop and report if the same error repeats twice.
