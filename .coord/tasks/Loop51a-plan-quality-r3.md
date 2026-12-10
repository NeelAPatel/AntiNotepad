# Loop51a-plan-quality-r3: make the card check an allow-list

Card: .coord/tasks/Loop51a-plan-quality.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop51a-plan-quality

Rework round. Read the card first: After 6 and Scenarios were rewritten. Read-only git is fine; never commit. Offline only.

Tier: Medium
Role: terra at medium effort, because the cause was the plan, which is now fixed on the card (step-up rule).

## Why this round
Two review rounds each found new forms that slip past the check, because it listed bad forms (`.coord/reports/Loop51a-plan-quality-r2.review.md`: an absolute restricted path and an uncited `2.` line pass). User, 2026-12-10: "Re-plan it".

## Change to the plan
Replace the bad-form tests in `-Check` with the allow-list in card After 6. Delete the code it makes unneeded. Normal approval (no `-Check`) behaves exactly as on dev. Check how `tools/gate.ps1` Scope matches entries (folders, globs); if it honors a form After 6 refuses and a real card on this repo uses it, stop and report instead of widening the rule.

## Files
- `tools/approve.ps1`
- `docs/planning.md`
- `.coord/templates/item.md`

Touch the last two only so they state or show the exact accepted forms.

## Done means
- Parser selftest passes with every case in card Scenarios a-d and the accepted cases in e, the new ones shown failing first.
- `pwsh -NoProfile -File tools/approve.ps1 -Task Loop51a-plan-quality -Check` passes and changes nothing.
- The item template's Files and After examples, with placeholders filled, pass the same parser.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop51a-plan-quality-r3 -Offline` passes.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Scenario cases, then the allow-list | parser selftest passes |
| 1 | A | 2 | terra:medium | Doc and template show the accepted forms | template example passes |

Report: `.coord/reports/Loop51a-plan-quality-r3.md`, short: Summary; change list; behavior changes; out-of-scope files; plan deviations; checks run.
