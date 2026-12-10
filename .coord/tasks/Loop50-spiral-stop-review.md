# Loop50-spiral-stop-review: separate review of Loop50-spiral-stop

Card: .coord/tasks/Loop50-spiral-stop.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop50-spiral-stop

Role: reviewer (fresh run, read-only). Branch `chore/Loop50-spiral-stop` (already checked out; never switch, merge, commit or edit any file). Tier: Medium.

## Inputs
- Card `.coord/tasks/Loop50-spiral-stop.md` and the full plan `.coord/reports/Loop50-spiral-stop-plan.md` (After 1-8, Must not change, Failure rules, Scenarios). User decisions on the card are binding (including "drop it": no text refusal for a shell name).
- Implementer report `.coord/reports/Loop50-spiral-stop.md`; gate report `.coord/reports/Loop50-spiral-stop.gate.md` (Claude ran the full gate: PASS).
- Diff: `git diff dev...HEAD`.
- Claude already ran outside the sandbox: `tools/merge-preflight.ps1 -SelfTest` PASS (S1), `tools/files-overlap.ps1 -SelfTest` PASS (S5), `.coord/tools/codex-preview.ps1 -SelfTest` PASS (S2, S4, S6), `tools/approve.ps1 -ParserSelfTest` PASS, and a real `approve.ps1 -DryRun` on a Loop44b-2-shaped card in a scratch clone: dev PASS (wrong), branch FAIL naming the uncited takeover line, branch PASS once cited (S3). Do not rerun selftests that write git repos.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Each After line and failure rule against the diff, with file:line | every After line and failure rule: met, or a major with its card line |
| 1 | A | 2 | terra:medium | Ways around the new checks: a non-accept verdict passing READY without a matching limits line; a raise line covering rounds past its bound; a round name dodging the `-r4` guard; an unchanged OK'd brief refused at `check` or resume; overlap skipping a worktree with unmerged or uncommitted work | each: probe (read-only) and result |
| 1 | A | 3 | terra:medium | Leftover old wording or dangling references after the docs change (`docs/`, `.coord/templates/`, `.claude/skills/review-task/`, `.agents/skills/lens-review/`) | each with file:line |

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including its new severity and scope rules and the Pending rows section. Never change any file.

## Severity
Major only if it breaks a card criterion or written failure rule, acts without the user, or loses data; cite the card or plan line. Everything else is minor or a Pending row.

## Final message: the report
Never write a file. The lens-review format, at most 80 lines, plain words. End with one line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
