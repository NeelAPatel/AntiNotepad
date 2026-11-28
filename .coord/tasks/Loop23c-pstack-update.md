# Loop23c-pstack-update: adapt our files to pstack 0.15.48, write Codex-builds and precedence down

Item card (`docs/loop.md`). Child of `Loop23-dev-loop-neostack`.

Tier: Low · tooling/text
State: hand test
Branch: `chore/Loop23c-pstack-update` in `.claude/worktrees/chore/Loop23c-pstack-update`; merges into `chore/Loop23-dev-loop-neostack`
Overrides: none

## Children
None.

## Request
User, 2026-11-27 (via Loop Hub 5): keep pstack 0.15.48 live and allow future upgrades; adapt our files: the audit's 4 text edits, the precedence map's text conflicts (human-gate sentence, poteto Brief gate blocks while `docs/playbook.md` says log-only, refresh the `pstack-user-files` mirrors). NeoStack is the frame, pstack the engine; precedence: user's words, NeoStack, pstack. Locked: phase cards, status line, output style, ID rules, item card, STATUS/roadmap, Approve, `/merge-task`. Must address: pstack's feature playbook builds with Claude subagents, we build with Codex; write it down so an upgrade cannot drift. Checks default to warn; CI and PRs informational.

## Findings
- **Kind and why:** process; 0.15.48 is already live and three of its changes (worker.md, Fable path, Approve sentence) are backed only by user-scope text.
- **Now:** the audit's edits are not applied: `~/.claude/rules/pstack-models.md:3` still `# defaults: 2` plus 4 retired role lines; house rules lack the worker.md, helper-spawn and Fable lines, and say "architect (at least two runners)". The Codex-builds rule exists only in user-scope house rules (Builder rule), not in the repo. `docs/playbook.md:30` says the poteto gate is log-only, but the Brief hook runs without `-LogOnly` (Loop23b). `docs/playbook.md:4,22-24`, `docs/loop-sessions.md:26,42`, `merge-task/SKILL.md:65` still name Master 4, Loop Hub 2. The mirror `pstack-user-files/` exists only on unmerged branches `chore/loop-automation-consult` and `D/D5-public-prep`, not on dev. Live user files equal that mirror today (diffed).
- **Where / Risk:** two user-scope files load in every project (low risk, small text). Repo docs and two skill files. Riskiest: wording that weakens Approve or the Codex rule; none touches hooks or scripts.
- **Source:** audit `pstack-update-audit.md` (branch `claude/pstack-update-audit-bc6148`), `Loop23a`, `Loop23b` reports.

## Plan
- **After:**
  1. User scope: `pstack-models.md` `# defaults: 3`, retired lines removed. `pstack-house-rules.md`: add worker.md-never-overrides-Approve (Codex briefs omit its kickoff line), spawn `general-purpose` or pass `model` (never bare `pstack:poteto-agent`), Fable two-failures path never applies; reword the architect/defaults comment; keep the Approval line.
  2. New `docs/pstack.md` (about 2 KB): frame/engine split, precedence (user, NeoStack, pstack), locked list, **Codex builds**: in an item chat, poteto-mode's build, delegate, swarm and feature-playbook steps mean "brief Codex" (house Builder rule), Claude subagents only for reading and the Haiku tiny-fix rule; Approve text kept at `## Approve` because 0.15.48 dropped its own gate sentence; upgrade checklist (diff against the precedence map and this rule, then refresh the mirror); checks default warn, block only the safe invariants; CI and PRs informational.
  3. One-line pointers: `docs/loop.md` "Who builds", `next-task/SKILL.md` poteto start line (repeat "build means brief Codex").
  4. Text fixes: `docs/playbook.md` (poteto gate: blocks today, warn after Loop23d; director names), `loop-sessions.md` and `merge-task/SKILL.md` live director names.
  5. Mirror: `.coord/research/pstack-user-files/` rules copied fresh on this branch, README says version 0.15.48.
- **Expected time:** about 45 minutes, request to merge into the umbrella.
- **Must not change:** locked list above; hooks, scripts and `settings.json`; Approve and merge rules; Fable stays user-only; no product code.
- **Scope questions:** none left (user decided keep 0.15.48, Codex builds, warn-first). Out of scope: `docs/agents.md` (Loop23e owns its "When Codex runs" section; `docs/pstack.md` only points to it), widening the poteto gate (`Loop23d`), the Codex-use warning (`Loop23e`), branch-prefix lists in scripts (Loop23b #1).
- **Test plan:** None (text). Checks: `tools/loop-lint.ps1` PASS, gate scope check, `tools/poteto-gate.ps1 -SelfTest` PASS, grep shows no `Master 4`/`Loop Hub 2` left in live docs, mirror diffs equal to the live user files. Optional live check by the director after merge: a fresh item chat shows the Skill call, passes the gate and stops at `## Approve`.
- **Gates:** `tools/gate.ps1 -Task Loop23c-pstack-update -Offline` (loop-lint, scope vs Files).
- **Needs from you:** Approve; yes to editing the two user-scope files (they load in every project).

## Files
- `docs/pstack.md` (new)
- `docs/loop.md`
- `docs/playbook.md`
- `docs/loop-sessions.md`
- `.claude/skills/next-task/SKILL.md`
- `.claude/skills/merge-task/SKILL.md`
- `.coord/research/pstack-user-files/**`
- Outside the repo (user scope, no commit): `~/.claude/rules/pstack-models.md`, `~/.claude/rules/pstack-house-rules.md`

## Contracts
None.

## Approve
User, 2026-11-27: "aprove" (after the plain-words before/after walk-through; includes edits to the two user-scope rule files).

## For Codex
Not used: docs-only text, written by the item chat (`docs/loop.md` "Who builds"); report says so.

## Check
Built by the item chat (docs-only, no Codex). Gate PASS (scope 6 files, loop-lint PASS; WARN card 5.4 KB over 4 KB). `poteto-gate -SelfTest` PASS. User-scope edits done: models `defaults: 3`, 4 retired lines gone; house rules +worker.md, helper-spawn, Fable, architect/defaults wording; mirror = live files. Left: `loop-sessions.md:52` example name (history).
Misses: found at merge review (director); cause: stale peer names (Master 7, Roadmap Hub 1 instead of Master 8, Roadmap Hub 2); should have caught: STATUS Working rules line; lesson: take live director names from STATUS, not memory.

## Hand test
None (not visible). Optional live check by the director after merge: fresh item chat shows the Skill call, passes the gate, stops at `## Approve`.
