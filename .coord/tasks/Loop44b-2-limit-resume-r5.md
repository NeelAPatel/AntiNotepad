# Loop44b-2-limit-resume-r5: two recovery faults from the re-review

Card: .coord/tasks/Loop44b-2-limit-resume.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop44b-2-limit-resume

Read the card (Plan, Check) and `.coord/reports/Loop44b-2-limit-resume-review-r2.review.md`. Fix findings 1 and 2 only. Never switch, merge or commit.

Tier: Medium
Role: terra (gpt-6.1-terra medium), because both faults are located and each rule is written out below.

## Rules for this run
- **Git Bash cannot start in your sandbox. Do not run `bash` or `codex`, and never ask to run anything outside the sandbox.** The item chat runs the shell and fake-`codex` checks after you. This is not a reason to stop.
- Finish every step. No other changes. Prefer deleting code to adding branches.

## Behavior to build
1. **No old record after a limit stop.** Once an attempt is recognized as a usage limit, the earlier stop record for this task and role must not survive: read what you need from it (resume count, extra args), then remove the `.limit.json` before any step that can fail. Only a stop that is fully recorded writes a new one. So a failed snapshot, result write or save leaves nothing to resume, on a first or a later stop. Keep the saved brief copy. A non-limit failure of a resume still keeps its record.
2. **Resume carries the launch settings itself.** The approval check run by `resume` must compute with the record's own work folder, sandbox, network and effort (the role's effort variable), set only for that check, not with whatever `CODEX_*` the caller has. The caller then needs no settings beyond `CODEX_RESUME_AUTO` or `CODEX_RESUME_EARLY`. The recorded-approval fingerprint and the model, effort, sandbox, network and folder comparison stay, so a record changed to unapproved settings is still refused.

Finding 3 (a failed first snapshot leaves no record) is accepted: document it in `docs/agents.md` as a limit, in one sentence, together with rule 1. Update that file to match both rules.

## Change to the plan
None.

## Files
- `.coord/tools/codex-feed.ps1`
- `docs/agents.md`

## Done means
Offline checks only.
- `-SelfTest` has a case per rule, failing on today's code: an earlier record is gone after a later stop whose snapshot fails; a record made with non-default settings resumes with none of them in the environment, and a record edited to another sandbox or effort is refused.
- Both `-SelfTest` pass; `pwsh -NoProfile -File tools/gate.ps1 -Task Loop44b-2-limit-resume-r5 -Offline` passes.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | rule 1: drop the earlier record | selftest case passes |
| 1 | A | 2 | main | rule 2: settings from the record, docs, checks | selftests and gate pass |

Report: `.coord/reports/Loop44b-2-limit-resume-r5.md`, in the card's report format.
