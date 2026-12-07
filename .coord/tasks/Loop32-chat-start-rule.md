# Loop32-chat-start-rule: sub-chats start from the main checkout, rename themselves, report only at READY

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Low · loop text, no product code
State: accepted
Branch: `chore/Loop32-chat-start-rule` in `.claude/worktrees/chore/Loop32-chat-start-rule` (at Approve)
Overrides: `docs/loop.md` Tiers tier-line may change (user, 2026-12-07, "approve, drop it")
Director: Loop Hub 5 local_ab8dc5f2-7905-4613-990f-8f8cb1ff8abd

## Children
None.

## Request
User, 2026-12-05: "Fold into Loop32"; 2026-12-05: "We start with reliability and make atomic changes instead of bulk"; 2026-12-06: "we need to update our loop to give our subchats more autonomy for atleast renaming their own chats via that Tool with ToolSearch"; 2026-12-07: director decides what runs in parallel. Sources: pending rows Loop32-chat-start-rule and Loop28-main-checkout-start (folded in here: both are one-line edits to the same template).
- **Change 1 (start rule):** chats start other chats only on the user's word (T26 started 3 demo chats).
- **Change 2 (reports):** `.coord/templates/subchat.md` line "Report to Parent in one line when done (tier, reason after Findings)" becomes: message the parent only at READY, at a major task done, or when asked; never per turn or phase.
- **Change 3 (rename):** sub-chats rename themselves: load `mcp__ccd_session_mgmt__set_session_title` with ToolSearch, call it with `session_id: "self"` at Codex start, Codex end, needs-you and phase changes, per `docs/loop-sessions.md` "Item chat titles". Template and that doc say so; the director only backstops. Tested working 2026-12-06.
- **Change 4 (folded Loop28):** every chat starts in the main checkout, never with cwd in a worktree (pstack does not load there): one line in the template and in the umbrella child-start text; the refused-skill fallback says "check the chat folder first". Rule already in `docs/loop.md` line 9.
- **Must not change:** product code, hooks, `docs/loop.md` rules other than the cross-reference, the output style, the title scheme itself.
- **Out of scope:** Loop33, Loop35 (a directors registry will later replace director names in these texts), enforcing any of this by hook.
- **Nearby:** Loop33 edits `tools/merge-preflight.ps1` and the review skill, not these files. Loop35 may later touch `docs/loop-sessions.md`; this item lands first.
- **Constraints:** Codex builds (house rules); checks offline; the user approves each Codex launch after the preview (Loop31). Report to the parent only at READY.

## Findings
Evidence: `.coord/reports/Loop32-chat-start-rule-findings.md`.
- **Kind and why:** process; four chat habits rest on missing or conflicting text.
- **Now:** start rule covers only split children. Template asks for a tier line after Findings, and so do `docs/loop.md`, `loop-sessions.md` and next-task 1a. Rename tool works on `self` but no text says how. Template omits the main-checkout rule.
- **Extra (a):** a template brief filled "No pstack: none" switches the brief check off.
- **Extra (b):** chats started in the main checkout get the director start card (hook; not ours).
- **Where / Risk:** loop text only; the poteto-gate selftest reads the real template.
- **Source:** own scout.

## Plan
- **After:** chats start others only on your word, report only at READY or a major task, rename themselves, and start with their working directory set to the main checkout. In detail:
  1. Any new chat (child, helper, demo, test) starts only on the user's word; a brief or the chat's judgment is not that word.
  2. Message Parent in one line only at READY, a major task done, or when asked (plus a block only Parent can clear); never per turn or phase. Drop the tier line after Findings everywhere (tier stays on the item's row).
  3. Template and "Item chat titles": rename self with the ToolSearch call at Codex start, Codex end, needs-you, phase change; if refused, carry on, director backstops. Title scheme unchanged.
  4. Template, next-task 1a and "Split or linear": start from the main checkout, never a worktree; refused-skill line says check the chat folder first.
  5. Template's last line: delete it unless the user opted out.
- **Expected time:** under an hour.
- **Must not change:** product code, hooks, title scheme, output style, review skill, preflight, `AGENTS.md`.
- **Scope questions:** tier line after Findings: answered at Approve, drop everywhere (includes `docs/loop.md` Tiers).
- **Test plan:** `tools/loop-lint.ps1` PASS; `tools/poteto-gate.ps1 -SelfTest` PASS; filled template with the last line deleted is a valid brief; `docs/loop.md` at most 8192 bytes. Hand test: None (not visible); user may read the template.
- **Gates:** `tools/gate.ps1 -Task Loop32-chat-start-rule` (scope against Files, lint, size); preflight `-Ready`.
- **Needs from you:** Approve; then OK the Codex launch preview. Director: clear the folded Loop28 pending row.

## Files
- `.coord/templates/subchat.md`
- `docs/loop-sessions.md`
- `.claude/skills/next-task/SKILL.md`
- `docs/loop.md`

## Contracts
None (no product code).

## Approve
User, 2026-12-07: "approve, drop it"

## For Codex
Role: quick (`docs/agents.md`), because these are a few text lines in four known files. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files.
- Build exactly "After" in the Files; no drive-by edits. `docs/loop.md`: only the Tiers tier-line text. The user is still told at once when a tier is raised. `loop-sessions.md` spots: "Item chat titles", "Split or linear", "One item chat per item", "Umbrellas".
- Template must keep line 1 `/pstack:poteto-mode`, line 2 starting "Your first action is a Skill tool call", a `Parent:` line, the word Codex, and the fenced-command wording.
- Offline only. Never edit STATUS, pending or this card.
- Done means: "After" holds; loop-lint, poteto-gate `-SelfTest` and `tools/gate.ps1 -Task Loop32-chat-start-rule -Offline` pass.
- Report `.coord/reports/Loop32-chat-start-rule.md`, short, with the sections in `.coord/templates/item.md`.

## Check
Round 1: gate PASS (build, selftest, scope, lint). Codex-use check: no output. Sent back as r2.
- Reports, start rule, rename, tier line: within plan.
- Stray "send" in next-task 1a; opt-out line removed rather than marked "delete unless"; refused-skill line vague; repeated sentences in Umbrellas: rework.
- Noticed: `AGENTS.md` Umbrellas line still says "Crosstalk only for coordination..." (kept out by Must not change).
- Misses: found at Check; cause code (and Plan item 5 was worded loosely); caught by diff read; should have caught by the item chat at Plan; lesson: state the exact new line in the card.
- Round 2 (`-r2`): five points hold (diff read): within plan. Terms reword asked by the user, 2026-12-07: within plan.
- Filled template: valid brief with the opt-out placeholder left or deleted; a filled "No pstack:" line opts out.
- Codex-use check: no output.
- Verdict: accepted
- Noticed: start card greets main-checkout item chats as director; review phases still say "tell the director". Both logged in pending.
- Tidy-up: four card/brief wording commits folded into their parents; tree content unchanged.

## Hand test
None (not visible).
