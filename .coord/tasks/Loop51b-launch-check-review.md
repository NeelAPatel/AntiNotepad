# Loop51b-launch-check-review: lens review of Loop51b-launch-check

Card: .coord/tasks/Loop51b-launch-check.md
Work folder: F:\\LocalVSProj\\Visual Studio Apps\\AntiQuickPad\\.claude\\worktrees\\chore\\Loop51b-launch-check

Role: reviewer (fresh run, read-only for product code). Loop-only item: no app build or selftest.
Branch: `chore/Loop51b-launch-check` (already checked out; never switch, merge, commit or edit the item's files).
Tier: Medium

## Inputs
- Item card (Request, Plan with "After", "Failure rules" and "Must not change", Files, Approve)
- Implementer report `.coord/reports/Loop51b-launch-check.md`; gate report `.coord/reports/Loop51b-launch-check.gate.md`
- Diff: `git diff dev...HEAD -- tools docs .coord/templates`
- The item chat ran 16 planted cases in a throwaway repo (every Scenario a-g, r, k, w): all passed. Scenario h on the real Loop52 card listed the three relied-on docs and `nothing changed`.

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including the plan-bounds item. Judge each After line and Failure rule against the code. Look hardest for any input where the check prints `nothing changed` although a watched path moved, or writes anything. Run only read-only commands and `-ParserSelfTest`; do not create repositories.

## Severity
Follow `docs/stop-rules.md`: list every proven in-scope major with its card line. Off-card findings go under `## Pending rows`.

## Write: `.coord/reports/Loop51b-launch-check.review.md`
In the format the skill gives, short. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Review the diff against the card | the review report ends with a VERDICT line |
