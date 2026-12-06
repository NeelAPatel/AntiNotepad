# Loop31-codex-launch-preview: every Codex launch shows the user the exact work, and runs only that brief

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: (set after Findings; expected Low or Medium · loop tools, no product code)
State: request
Branch: created at Approve (`approve.ps1`)
Overrides: none
Director: Loop Hub 5 local_ab8dc5f2-7905-4613-990f-8f8cb1ff8abd

## Children
None.

## Request
User, 2026-12-05/06 (to Loop Hub 5): "this isn't an issue [per-launch approval clicks], id rather you check with me by evaluating the exact work that will be sent to codex"; then, after a mock-up of the preview: "okay launch Loop 31, i approve of the changes".
- **Problem:** before a Codex run the item chat asks "OK to launch Codex <role> at <effort> on this job?" with a description it wrote itself. The text varies per chat and can differ from the brief Codex really gets. The user approves settings, not the work.
- **Goal:** a standard launch preview built from the brief and the card by a script, pasted unchanged by the chat. The launch script then starts a run only if the user's OK is recorded for that exact brief.
- **Preview fields (the approved mock-up):** Goal (one line, from the approved plan); May touch (card Files); Must not touch (card "Must not change"); Done when (checks and gates); Model and effort with the role's one-line reason; Work folder; Time estimate; Risks and unknowns; Drift flags (anything in the brief not in the approved plan: extra files, extra scope, extra steps), plus brief path and where log and report land.
- **Enforcement:** `.coord/tools/codex-run.sh` refuses to start without a recorded OK whose fingerprint matches the brief file; a changed brief needs a new OK. The OK is recorded by the item chat only after the user's own "yes" in that chat; a peer message or a button is not the OK. Local and offline.
- **Approach:** `/pstack:correct` levels: structure (script plus launch-script check), then a message that names the fix, then a test, docs last. Prove the check fails on a real past launch (a brief that drifted from its plan, or one with no work folder: Loop24 r2).
- **Open for Plan (item chat decides, tells the user in the plan):** whether the preview also lists Codex's steps; whether one OK can cover a small repeat run (failed check retry) of the same brief.
- **Must not change:** the Codex roles and models table, role choice rules, `docs/agents.md` "When Codex runs", the Approve step, locked list (phase cards, status line, output style, ID rules, item card, STATUS and roadmap, `/merge-task`). Never edit `~/.claude/settings.json` without the user's yes.
- **Out of scope:** Loop29 (READY check, own files), Loop30/32/33, Codex run visibility research (last item), any change to how Codex runs.
- **Nearby:** Loop29-ready-hook is building now (files: `tools/ready-check.ps1`, `tools/merge-preflight.ps1`, `.claude/settings.json`, `docs/claude-hooks.md`). Loop31 must avoid those; if a hook entry in `.claude/settings.json` is needed, say so in Findings and wait for Loop29 to merge.
- **Constraints:** Codex builds (house rules); checks offline; every Codex brief names its work folder; the user approves each Codex launch after seeing the preview. Sub-chat reports to the parent only at READY or a major task done.

## Findings

## Plan

## Approve
