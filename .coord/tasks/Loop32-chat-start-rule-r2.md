# Loop32-chat-start-rule-r2: repair a broken sentence, restore the opt-out line, remove repeats

Card: .coord/tasks/Loop32-chat-start-rule.md

Rework round of `Loop32-chat-start-rule` (`docs/loop.md`). Read the item card first: its Plan, Files, Contracts and "For Codex" section still apply unless this file says otherwise.

Tier: Low, same as the card
Role: quick, because this is a few text lines in three known files
Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop32-chat-start-rule`

## Why this round
Check of round 1 (2026-12-07) found:
1. `.claude/skills/next-task/SKILL.md` 1a: a stray word. "the user answers you, not the director; send" now runs into "edit only your own row". Remove "send" and make the sentence read cleanly. Say "any chat" where it says "any child or helper chat".
2. `.coord/templates/subchat.md`: the `No pstack:` line was removed, so the form no longer shows how to opt out. Plan item 5 means: keep the line, as the last line, exactly `No pstack: <user's words; delete this line unless the user said to skip pstack>`. The value must start with `<` so `tools/poteto-gate.ps1` does not read the placeholder as an opt-out.
3. Same file, line 2: replace "check the chat folder first" with "check your working directory first (it must be the main checkout, `<absolute path of the repo with dev checked out>`, not a worktree)". The `<...>` part stays a placeholder the starting chat fills in; never write a machine path into the repo. Keep the line starting "Your first action is a Skill tool call" and keep the fenced-command wording.
4. `docs/loop-sessions.md` "Umbrellas": the main-checkout sentence appears in both paragraphs, and the second paragraph has two sentences starting "Dispatch requires". State the main-checkout rule once and the user's-word rule once, with no repeated opener.
5. Terms, in the three Files (user, 2026-12-07: "Yes, reword, i prefer knowing the exact directory/status as well"): in the lines round 1 added or changed, say "working directory" for where a chat starts (not "folder" or "cwd"), "main checkout" for the repo directory with `dev` checked out, and "worktree" for an item's separate directory on its own branch. In the template define them once: "main checkout (the repo directory with `dev` checked out)" and "worktree (a second directory of the same repo, on the item's branch)". The literal tool setting `cwd =` in next-task 1a may stay.

## Change to the plan
None.

## Files
- `.coord/templates/subchat.md`
- `docs/loop-sessions.md`
- `.claude/skills/next-task/SKILL.md`

## Done means
Done means: points 1-5 hold, and lint, gate selftest and offline gate pass.
Offline checks only.
- Points 1-5 under "Why this round" hold and nothing else changes.
- `pwsh -NoProfile -File tools/loop-lint.ps1` and `tools/poteto-gate.ps1 -SelfTest` pass; `pwsh -NoProfile -File tools/gate.ps1 -Task Loop32-chat-start-rule-r2 -Offline` passes.

Report: `.coord/reports/Loop32-chat-start-rule-r2.md`, short, in the card's report format.
