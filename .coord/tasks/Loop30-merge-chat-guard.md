# Loop30-merge-chat-guard: /merge-task runs only in a director chat, on the user's typed command

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: (set after Findings; expected Low or Medium · loop tools and hooks, no product code)
State: request
Branch: created at Approve (`approve.ps1`)
Overrides: none
Director: Loop Hub 5 local_ab8dc5f2-7905-4613-990f-8f8cb1ff8abd

## Children
None.

## Request
User, 2026-12-05 (to Loop Hub 5): "We start with reliability and make atomic changes instead of bulk"; "launch the merge-chat guard" item from the retro list (`.coord/research/chat-retro-2026-12-05.md`, pattern 5: "`/merge-task` refuses outside the item's director; demo/helper chats only on your word"). 2026-12-06: "can loop 30 be kicked off?".
- **Problem:** the house rule says only directors merge, on the user's own typed `/merge-task`. Nothing enforces it. An item chat, helper or demo chat could run the merge steps, or run them on a peer message or a button instead of the user's typed command.
- **Goal:** `/merge-task` (and its merge steps: merge to dev, push, branch delete) stops with a clear message that names the right chat when it runs in an item chat, helper chat or demo chat, or when the command was not typed by the user. In a director chat it runs as today.
- **Approach:** `/pstack:correct` levels: structure first (a check the skill runs first, for example an entry check in the skill or `tools/merge-preflight.ps1`, or a hook on the skill call), then a message that names the fix, then a test, docs last. Findings picks the hook point and proves the check fails on a real case (an item chat running the merge steps; Loop29's `tools/ready-check.ps1` hook shows how a hook reads the chat). Say honestly what a script cannot prove (that the user typed the command).
- **Must not change:** the `/merge-task` steps and READY line format; Loop29's stamp and ready check (now on dev); locked list (phase cards, status line, output style, ID rules, item card, STATUS and roadmap, Approve). Never edit `~/.claude/settings.json` without the user's yes.
- **Out of scope** (separate atomic items): Loop31-codex-launch-preview, Loop32-chat-start-rule, Loop33-review-one-command.
- **Nearby:** Loop31 (building) edits `.coord/tools/codex-run.sh`, `.coord/tools/codex-preview.ps1`, `docs/agents.md`; Loop33 (not started) will edit `tools/merge-preflight.ps1`: avoid that file or say so in Findings. `.claude/settings.json` and `docs/claude-hooks.md` are free now that Loop29 is merged.
- **Constraints:** Codex builds (house rules); checks offline; every Codex brief names its work folder; the user approves each Codex launch after seeing the exact work. Sub-chat reports to the parent only at READY or a major task done.

## Findings

## Plan

## Approve
