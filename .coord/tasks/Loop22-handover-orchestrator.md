# Loop22-handover-orchestrator: a reliable /handover-orchestrator command for director chats

Item card (`docs/loop.md`). Budget: 4 KB.

Tier: Medium · loop-skills
State: dropped (user via Master 8, 2026-12-04)
Branch: `chore/Loop22-handover-orchestrator` in `.claude/worktrees/chore/Loop22-handover-orchestrator` (created at Approve)
Overrides: none.

## Request
User, 2026-11-23, while winding down Master 7, Loop Hub 4 and Roadmap Hub 1 ("stop and hand over"): "Going forward i want a reliable /handover-orchestrator". The user chose "Do it here" in Loop Hub 4's chat for the task; build it by the loop (item chat or worktree), not on dev.
- **Goal:** one typed command that a director (orchestrator) chat runs to hand over cleanly: the same fields every time, checked against facts, and a ready first message for the successor.
- **Done check:** (1) run in a throwaway copy of a director notes file, the command writes the hand-over section with every required field filled from facts (STATUS rows, branches, worktrees, child chats with ids and state, open decisions, peers, standing rules, first-read list); a missing fact is printed as `UNKNOWN`, never invented. (2) It refuses, with the reason, when a sub-chat is mid-step, a merge is in progress, or dev is dirty or unpushed, unless the user says go. (3) It prints the successor's first message (name `<Role> <N+1> · LP<vX.Y.Z> · <slug>`, reads, rename, `/roadmap`, status card, wait). (4) It archives, deletes and messages nothing by itself; it lists the peers to tell and asks once.
- **Proof:** the generated section from a real run on this chat's notes; self-test output; gate.
- **What we know:** today a hand-over is hand-written (Loop Hub 4 did one on 2026-11-23): `docs/loop-sessions.md` has only the "Handing over to a new master" paragraph; `tools/director-notes.ps1` reprints the notes after compaction; notes live untracked in `.coord/directors/`. Memory: no chat archives or deletes sessions; only the user starts typed-only skills. `.coord/research/loop-automation-consult.md` has the launcher design `/new-director` (C1, C8 roster, C10 hand-over block); this item is its hand-over half and should share the roster and template.
- **Constraints:** Medium. Typed-only skill (`disable-model-invocation: true`) plus a script under `tools/` that gathers facts (git, worktrees, STATUS, session ids passed in or read from the list), so the model fills prose only. Hooks fail open. Text over new gates; no edit to `docs/loop.md` (over budget): rules go in the skill file and `docs/loop-sessions.md`. Codex may write the script and self-tests offline; Claude writes the skill text. Stop at Approve.

## Findings
- Gathering facts is mechanical (git status, `git worktree list`, STATUS In flight, open branches, unpushed commits); judgment (decisions waiting, lessons) stays the director's prose. The session list and titles come only from the session tools, so the skill passes them to the script, not the other way.
- No existing roster file; C8 proposes `.coord/directors/roster.md`. Without it the command reads peers from the old notes' Peers section (marks `UNKNOWN` if absent).

## Plan
1. `tools/handover-facts.ps1`: prints Markdown facts (branch, dirty files, unpushed commits, worktrees with branch and state, STATUS In flight rows, in-progress merge) and exit code 2 on a blocker; `-SelfTest`.
2. `.claude/skills/handover-orchestrator/SKILL.md` (typed-only): run the script, refuse on blockers, write the `## HAND-OVER <date>` section into the notes file using a fixed template (listed fields), print the successor first message from `docs/loop-sessions.md`, list peers to tell, ask once.
3. `docs/loop-sessions.md`: replace the hand-over paragraph with a pointer plus the first-message template; `docs/playbook.md` one row.
4. Check: self-test, one real run on a copy of this chat's notes, gate offline, loop-lint.
- Expected time: 3-4 h (Codex builds the script). Hand test: you type `/handover-orchestrator` in a director chat and read the section.
- Needs from you at Approve: OK for the branch and one item chat (Sonnet) to build it; whether the skill may also be model-invocable (default: typed-only).
