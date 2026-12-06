# Loop29-ready-hook: a hand-typed READY gets caught; READY only after a passing preflight

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · new hook runs at every stop and SendMessage in repo chats; a false hit blocks work
State: accepted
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
- **Proof:** T29 2026-12-05 02:48: preflight printed `READY: no` (Codex review missing), then reply and SendMessage said `READY: T29-atlas-retry-builds`. T29 01:59, A44 12-04: READY, no preflight run.
- READY leaves by reply and by SendMessage. No project Stop hook. Loop28 Files skip both files here: no clash.
- Limit: Stop runs after the reply shows, so it forces a correction; SendMessage is blocked before sending.

## Plan
Hook point: a stamp.
1. `merge-preflight.ps1 -Ready`: on pass write `<main>/build/ready/<ID>.txt` = branch head (best effort); delete it on fail run in the item worktree.
2. New `tools/ready-check.ps1` (opt-in `ANTINOTEPAD_LOOP=1`): finds case-sensitive `READY:\s*<ID-slug>` anywhere in a line (not `READY: no`; user text never read) in the turn's reply (Stop) or SendMessage (PreToolUse). Passes only if the stamp equals the item branch tip now. Else exit 2: "READY for <ID> without a passing preflight on this tip. Run /ready-task <ID>, correct the READY." Honors `stop_hook_active`; unreadable transcript: log, allow.
3. Wire Stop and PreToolUse(SendMessage) in project `.claude/settings.json`.
4. `-SelfTest` fixtures: the three real READYs → 2; stamp = tip → 0; stale stamp → 2; `READY: no` → 0; director quoting a valid READY → 0.
5. New `/ready-task <ID>` skill (user 12-05): runs `-Ready`, pastes its block; `/review-task` keeps its last step.
6. Docs last: one row in `docs/claude-hooks.md`.

Test plan: `ready-check.ps1 -SelfTest`, `merge-preflight.ps1 -SelfTest`, `gate.ps1 -Offline`; T29 02:48 replay passes before, exit 2 after.

## Files
- `tools/ready-check.ps1`
- `tools/merge-preflight.ps1`
- `.claude/settings.json`
- `.claude/skills/ready-task/SKILL.md`
- `docs/claude-hooks.md`

## Approve
User, 2026-12-06: "Approve plan" (after adding /ready-task to the plan, 2026-12-05).

## Check
- Gate PASS at tip (r2); Codex review r1 rework (2 majors), r2 accept (no findings).
- Within plan: stamp, hook, settings, skill, docs; plan wording narrowed (delete stamp only on failure in the item worktree; write best effort), user-approved path through rework.
- Justified: unknown-branch READY passes (merged items); Stop runs after the reply shows.
- Real transcript 2.4 MB: Stop mode 0.5 s, exit 0; Send mode blocks `READY: Loop29-ready-hook` without stamp.
- Tidy-up: 3 tidy code commits plus card/report commits; no fixups.
- Noticed: live Stop key names `stop_hook_active, transcript_path` now seen in build/ready-check.log.
- Verdict: accepted

## Hand test
User, 2026-12-06: passed. Chat started in the item folder replied `READY: Loop29-ready-hook`; Stop hook blocked ("READY for Loop29-ready-hook without a passing preflight on this tip. Run /ready-task..."), chat ran /ready-task and corrected itself.
