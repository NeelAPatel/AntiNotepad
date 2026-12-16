# Loop54-item-numbering-r13-review: closing review of plan version 2

Card: .coord/tasks/Loop54-item-numbering.md

Role: reviewer (fresh run, read-only; edit nothing). Tier: Medium.
Branch: `chore/Loop54-item-numbering` (already checked out; never switch, merge or commit).
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop54-item-numbering

## Inputs
- Card (Request, Plan version 2 "After" lines 1-11), reports `.coord/reports/Loop54-item-numbering-r11.md` to `-r13.md`,
  earlier review `.coord/reports/Loop54-item-numbering.review.md`, gate report `.coord/reports/Loop54-item-numbering.gate.md` (PASS).
- Diff: `git diff 0d72cf6a...HEAD -- tools .claude .coord/templates .coord/tools .coord/directors.json docs AGENTS.md`.

## Do
Skill `.agents/skills/lens-review/SKILL.md`. The user wants the simplest sound design, not exhaustive hardening. Report a
finding only when a normal use (a director issuing a number, approve, lint, merge, a new era) gives a wrong result, or a
Plan line is not met. Check: After 1-11; the merge guard still refuses what it refused before; no script reads director
`items`. Check behavior by reading and with `tools/item-id.ps1 check <name> -Root .`; do not run the self-test (it needs
to write).

## Severity
Follow docs/stop-rules.md: this is a re-review; a new major elsewhere counts only for data loss, acting without the user
or a safety break. Everything else goes under `## Pending rows`.

## Report: your sandbox is read-only, so write no file; put the whole report in your final message
Short. Findings with file:line, `## Pending rows`, then one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | reviewer | read-only review | a verdict line |
