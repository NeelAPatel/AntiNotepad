# pstack and NeoStack

Dev Loop = the whole process. **NeoStack** is the frame (what the user sees and decides). **pstack** (0.15.51 live; Lauren Tan's official Claude Code copy, `pstack@cursor-plugins` from `cursor/plugins`, never a third-party port) is the engine (how work is done inside a phase). Research: `.coord/research/Loop23a-precedence-map.md`.

## Precedence
1. The user's words in a chat.
2. NeoStack: phase cards, status line, reply style, ID rules, item card, STATUS and roadmap, Approve, `/merge-task`, safety (installed copy, `main`).
3. pstack: `/pstack:how`, `why`, `architect`, `blast-radius`, `interrogate`, `unslop`, `deslop`, `no-comments` and its principles, used inside a phase.

The NeoStack list in 2 is locked; retire none without the user's say. Checks default to warn; block only safe invariants. CI and PRs stay informational (`Loop23-dev-loop-neostack`).

## Codex builds
In an item chat, pstack's build, delegate, swarm and feature-playbook steps mean "brief Codex" (`docs/agents.md`), never a Claude subagent writing product code. Claude subagents may only read, run reports, or make a few-line fix in known places (the Haiku tiny-fix rule in the user's house rules). The poteto start brief repeats this in one line. Codex briefs omit pstack's `worker.md` kickoff line; `worker.md` never overrides Approve or the merge rules. Helpers: spawn `general-purpose` or pass `model`; never bare `pstack:poteto-agent`. Fable: only the user's words pick it.

## Approve
pstack 0.15.48 dropped its own "gates stay with the operator" sentence and its principle says never block on the human. In an item chat, stop at `## Approve` until the user answers; "just do it" covers read-only work and reversible work inside an approved plan.

## Upgrading pstack
1. Diff the new version against `.coord/research/pstack-user-files/` and the precedence map; look for new gates, hooks, build steps and model lines.
2. Re-check the Codex-builds and Approve rules above against the new skill text.
3. Edit the two user rule files (`~/.claude/rules/pstack-models.md`, `pstack-house-rules.md`), then refresh the mirror and the version in its README.
4. Live check: a fresh item chat shows the Skill call, passes `tools/poteto-gate.ps1` and stops at Approve.
5. An upgrade marks the skills "user only" again, so launched chats cannot load them. `tools/poteto-gate.ps1` warns at dispatch and prints the unlock command; the user (never a chat) runs it in PowerShell.
