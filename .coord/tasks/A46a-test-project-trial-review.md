# A46a-test-project-trial-review: review the build

Card: .coord/tasks/A46a-test-project-trial.md

Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\A46a-test-project-trial`
Role: reviewer (Terra medium), read-only, because a Medium item needs a review by a run that did not write the code. Never launch or kill AntiNotepad, switch, merge, commit or write files.
Read `AGENTS.md`, the card, `.coord/reports/A46a-test-project-trial.md`, then the uncommitted diff and new files (read-only git allowed). No builds.

## Review
1. Bugs in the test and the gate's Tests and Format steps: can the gate pass while Delete or Undo is broken, hang, or fail on a clean GitHub Windows runner under `-Ci`?
2. Can the test reach real notes, registry, clipboard, hotkey, tray or the installed copy?
3. Does the diff do what each After line says, and nothing else?
4. `.github/dependabot.yml`: is it valid, and can the separate app, test and vendored-editor groups split an Avalonia version bump into pull requests that cannot restore? If so, give the smallest fix.

## Files
- `.coord/reports/A46a-test-project-trial-review.md`

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Review questions 1-4 | Each answered; findings ranked with file:line |

## Final message: the report
Never write it to a file. Ranked findings, each major or minor, with evidence and a concrete fix; guesses marked. Under 50 lines. End with `VERDICT: accept` or `VERDICT: rework`.
