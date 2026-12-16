# Loop54-item-numbering-review: lens review of Loop54-item-numbering

Card: .coord/tasks/Loop54-item-numbering.md

Role: reviewer (fresh run, read-only; edit nothing). Tier: Medium.
Branch: `chore/Loop54-item-numbering` (already checked out; never switch, merge or commit).
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop54-item-numbering

## Inputs
- Card (Request, Plan "After" lines 1-9, Files), briefs `.coord/tasks/Loop54-item-numbering-r1..r10.md`, reports `.coord/reports/Loop54-item-numbering-r*.md`, gate report `.coord/reports/Loop54-item-numbering.gate.md`.
- Diff: `git diff 0d72cf6a...HEAD -- tools .claude .coord/templates .coord/tools .coord/directors.json docs AGENTS.md` (ignore card/report/brief files).

## Do
Skill `.agents/skills/lens-review/SKILL.md` if present. Check:
1. `tools/item-id.ps1`: two chats cannot get the same number (lock), `next` refuses missing `-Said`, `L`, bad slug, existing card; `done`, `show`, `check`, `new-era` behave as the card says.
2. `.coord/directors.json` is valid JSON, Era 1 counters match existing item names (A last 47 skip 60, D 15, T 31, Loop 54).
3. Any script, skill, template or doc that still assumes a first fix is `-r2`, dotted rounds (`r2.1`), the `L` prefix, or a number given before the sub-chat request. Grep the repo and list each hit with file:line and whether it is in plan scope.
4. Plan-bounds: nothing outside the card's Plan.
Run only offline read commands and `pwsh -NoProfile -File tools/item-id.ps1 -SelfTest`; never touch the main checkout or the installed app.

## Severity
Follow docs/stop-rules.md. Off-card findings go under `## Pending rows`, never a fix.

## Report: your sandbox is read-only, so write no file; put the whole report in your final message (I save it as `.coord/reports/Loop54-item-numbering.review.md`)
Findings with file:line, then `## Pending rows`, then one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | reviewer | read-only review, write report | report has a verdict line |
