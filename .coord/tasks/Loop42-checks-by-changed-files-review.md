# Loop42-checks-by-changed-files-review: lens review of Loop42-checks-by-changed-files

Card: .coord/tasks/Loop42-checks-by-changed-files.md

Role: reviewer (fresh run), because Medium tier. Read-only for everything except the report.
Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop42-checks-by-changed-files`
Branch: already checked out; never switch, merge, commit or edit files.

## Inputs
- Item card (Request, Plan "After" and "Must not change", Files) and `.coord/reports/Loop42-checks-by-changed-files-findings.md`
- Implementer report: `.coord/reports/Loop42-checks-by-changed-files.md`
- Gate report: `.coord/reports/Loop42-checks-by-changed-files.gate.md` (full gate, run by the item chat)
- Diff: `git diff dev...HEAD -- tools .claude docs .coord/templates` plus uncommitted changes

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including the plan-bounds item. The main risk is a **wrong skip**: any way an
app or check change passes the gate or preflight without build and self-test. Also check that `tools/umbrella-mock.ps1`
expectation changes match current hook behavior and do not hide a real failure. Never build, run or launch AntiNotepad;
script self-tests and probes in a temporary folder are fine. Report only proven findings.

Done means: the report exists with a verdict.

## Write: `.coord/reports/Loop42-checks-by-changed-files.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
