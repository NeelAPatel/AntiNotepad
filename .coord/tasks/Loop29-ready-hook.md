# Loop29-ready-hook: a hand-typed READY gets caught; READY only after a passing preflight

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: (set after Findings; expected Low or Medium · loop tools and hooks, no product code)
State: request
Branch: created at Approve (`approve.ps1`)
Overrides: none
Director: Loop Hub 5 local_ab8dc5f2-7905-4613-990f-8f8cb1ff8abd

## Children
None.

## Request
User, 2026-12-05 (to Loop Hub 5): "We start with reliability and make atomic changes instead of bulk", then "yes start loop29 card".
- **Problem:** item chats say `READY: <ID-slug>` before a passing `tools/merge-preflight.ps1 -Ready`. The user types `/merge-task`, preflight then fails (T29: 6 problems; A44: 4; also Loop24, Loop23d, T23). Each costs a merge round trip.
- **Today:** Loop27 made `merge-preflight.ps1 -Ready` print the READY line, but nothing stops an agent typing READY itself (Loop28 Findings, class D: "a hand-typed READY stays possible").
- **Goal:** a READY line the user sees always comes from a passing preflight run on the current branch tip. A hand-typed READY is caught at once and the chat is told to run preflight instead.
- **Approach:** `/pstack:correct` levels: structure first, then a check whose message names the fix, then a test, docs last. Findings picks the hook point (for example a Stop hook reading the last reply, or a check on the preflight output stamp), and proves the check fails on a real past READY (T29 or A44 transcript text).
- **Must not change:** the READY line format and `/merge-task` steps; Loop27's `-Ready` behaviour; locked list (phase cards, status line, output style, ID rules, item card, STATUS and roadmap, Approve). Never edit `~/.claude/settings.json` without the user's yes.
- **Out of scope** (separate atomic items, user 2026-12-05): merge-chat guard (Loop30-merge-chat-guard), Codex launch preview (Loop31-codex-launch-preview), chat-start rule (Loop32-chat-start-rule).
- **Nearby:** Loop28-main-checkout-start (plan ready, not approved) also edits `tools/poteto-gate.ps1`; say in Findings if the two touch the same file and how to avoid a clash.
- **Constraints:** Codex builds (house rules); checks run offline; every Codex brief names its work folder; the user approves each Codex launch after seeing the exact work.

## Findings

## Plan

## Approve
