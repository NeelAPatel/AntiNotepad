# Loop58-gate-build-reliability-review: lens review

Card: .coord/tasks/Loop58-gate-build-reliability.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop58-gate-build-reliability

Role: reviewer (fresh run, read-only for the change itself), because the card plans a Codex review.
Branch: `chore/Loop58-gate-build-reliability` (already checked out; never switch, merge, commit or edit the reviewed files).
Tier: Medium

## Inputs
- Item card (Request, Plan with "After" and "Must not change", Failure rules, Files) and report `.coord/reports/Loop58-gate-build-reliability.md`
- Diff: `git diff dev...HEAD -- tools` (scripts only; no product code)

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including the plan-bounds item. Look hardest at: can any path in the new
lock report turn a FAIL into a PASS or lose the original build output; can it stop a process; is the script as small as it
can be.

Already checked by Claude outside the sandbox, do not re-prove: full gate PASS; lock self-test PASS; real gate names the
holder for a loaded DLL and an open handle; a planted failing test and compile error fail the gate. Inside the sandbox
the lock lookup itself returns a Windows device error (expected fallback), and one hover test is timing-sensitive; that
test is out of scope.

## Severity
Follow `docs/stop-rules.md`: list every proven in-scope major with its card line. Put off-card findings under `## Pending rows`.

## Write: `.coord/reports/Loop58-gate-build-reliability-review.review.md`
End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 1, 2, 3: review the diff | the review report ends with a VERDICT line |
