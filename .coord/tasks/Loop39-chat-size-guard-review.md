# Loop39-chat-size-guard-review: lens review of Loop39-chat-size-guard

Card: .coord/tasks/Loop39-chat-size-guard.md

Role: reviewer (fresh run, read-only; tooling only, no product code).
Branch: `chore/Loop39-chat-size-guard` (already checked out; never switch, merge, commit or edit the changed files).
Tier: Medium
Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop39-chat-size-guard`
Done means: a review report with proven findings and one verdict line; no changed file edited.

## Inputs
- Item card and `.coord/tasks/Loop39-chat-size-guard-spec.md`.
- Implementer report `.coord/reports/Loop39-chat-size-guard.md`; gate report `.coord/reports/Loop39-chat-size-guard.gate.md`.
- Diff: `git diff dev` plus the untracked `tools/chat-guard.ps1`.

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including the plan-bounds item. Offline checks only. The guard runs in every chat of this project, so weigh above all: can it lock a chat, block a machine message, lose a refused message, or fail silently; its time per call against the 15 s hook timeout (a 78 MB log took 6.0 s here); concurrent hook calls on one state file.

Already proven by Claude, to be fixed in the next round; do not re-prove, find what else is wrong:
1. On a chat's first message the transcript file does not exist yet, so every new chat shows "CHAT SIZE GUARD BROKEN". It must be size 0 and silent.
2. Director notes slug is built from the whole title, not the matched director name, so a suffixed title finds no notes.
3. New-chat text for a chat with no item and no notes quotes the leading `<system-reminder>` block as the goal.
4. `error` lines in `build/chat-guard.log` carry no reason.
5. Empty `Worktree: .` and `Director: .` fields appear in the new-chat prompt.

## Write: `.coord/reports/Loop39-chat-size-guard.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
