# Loop23-dev-loop-neostack: Dev Loop = pstack engine + NeoStack frame (umbrella)

Umbrella item card (`docs/loop.md`). Children `Loop23a..` merge into `chore/Loop23-dev-loop-neostack`; the director merges to dev once, on the user's typed `/merge-task`.

Tier: Medium · docs-tools
State: approved (2026-11-28)
Branch: `chore/Loop23-dev-loop-neostack` (made at Approve; `chore/` because `approve.ps1` rejects `loop/` until Loop23h lands; children c and e already use `chore/`)

## Request
User, 2026-11-27 (via Loop Hub 5, words condensed):
- Update to the latest pstack and make better use of its playbooks, commands and enforcement.
- Scrutinize the dev loop: all hooks and lints up to date; add and adjust as needed.
- Keep development flexible: no rigid blocking tests or commands.
- Master to sub chats start with `/pstack:poteto-mode`; the first-level sub's sub-chats use pstack unless the brief says not to. Chats form a tree of sub-chats when time calls for it, not one layer.
- Codex used for any building and small reviews, as our files dictate. Codex use is "a mess" today.
- CI/CD-style tests: open question. Roadmap plus PR hybrid development: open question.
- Names: Dev Loop = the whole process; pstack = potetostack; NeoStack = our own requirements layer.
- Direction (user, 2026-11-27, answer "Frame/engine split"): NeoStack is the frame (what the user sees and decides), pstack is the engine (how work is done inside a phase). Precedence: the user's words in a chat, then NeoStack, then pstack.
- Locked, never retired without the user's say: phase cards, status line, reply output style, ID rules, item card, STATUS and roadmap, Approve, `/merge-task`.
- Inputs: `.coord/research/user-complaints-scan-2026-11-27.md`, `loop-reflection-2026-11-25.md`, `pstack-update-audit.md`.

## Findings
Not started. Known: the poteto start gate only checks briefs containing "You are the item chat"; Codex use is text-only; checks default to warn, block only safe invariants.

## Plan
- **After:** one written precedence map (frame vs engine, per rule), refreshed hooks and lints on a block/warn/log scale, tree-of-chats start rule, a Codex-use check at warn level, and two research answers (CI/CD, PR hybrid).
- **Expected time:** research children about 1 hour each; build children set in their own Plans.
- **Must not change:** the locked list above; hard blocks stay only for the installed copy, `main` moves and merges without `/merge-task`.
- **Scope questions:** none open. Decided by the user 2026-11-27: CI and PRs stay informational and optional; nothing blocks (no required checks, no branch protection, no PR-only merge).
- **Children, in order:**
  1. `Loop23a-precedence-map` (Low, research): table of every loop rule: keep (frame), replace by pstack, or drop; first step counts always-loaded bytes against the poteto-mode skill.
  2. `Loop23b-hook-lint-audit` (Low, research, Codex scouts): inventory hooks and lints, mark stale, propose adds; each tagged block, warn or log.
  3. `Loop23f-ci-research` (Low, research): what CI adds over `tools/gate.ps1`.
  4. `Loop23g-pr-roadmap-research` (Low, research): PRs beside the roadmap and dev merges.
  5. `Loop23c-pstack-update` (Low): the audit's 4 text edits, after the user's keep-or-roll-back call.
  6. `Loop23d-chat-tree-template` (Medium): widen `tools/poteto-gate.ps1`; tree rule.
  7. `Loop23e-codex-use` (Medium): Codex-use rule and Check-phase warning; the Codex no-internet question.
- **Must address (user, 2026-11-27):** pstack's feature playbook builds with Claude subagents; we build with Codex. Do not let this drift. `Loop23c` and `Loop23d` each state in text that in an item chat poteto-mode's build, delegate and swarm steps mean "brief Codex" (builder rule in the house rules), the poteto start brief repeats it in one line, and `Loop23e` adds a warning when an item's build shows Claude subagent edits. Small Haiku fixes stay allowed only as the house rules say.
- **Must address (user, 2026-11-28):** "Happens too frequently. Add this as a fix in loop23": no merge, release or `main` move is ever offered as a button or yes/no question; the chat gives the exact `/merge-task <ID-slug>` to type. Owner: `Loop23d-chat-tree-template` (rule text and template line).
- **Decided (user, 2026-11-27):** keep pstack 0.15.48 and allow future upgrades. Each upgrade is checked against the precedence map and the Codex-builds rule before the text edits are refreshed.
- **Needs from you:** Approve; keep or roll back pstack 0.15.48; hand test if any child is visible.

## Files
Umbrella only; each child's own card lists its files.
- `.coord/tasks/Loop23-dev-loop-neostack.md`
- `.coord/research/Loop23a-precedence-map.md`
- `.coord/research/Loop23b-hook-lint-audit.md`
- `.coord/research/Loop23f-ci-research.md`
- `.coord/research/Loop23g-pr-roadmap-research.md`
- `.coord/research/loop-reflection-2026-11-25.md`
- `.coord/research/user-complaints-scan-2026-11-27.md`

## Approve
User, 2026-11-28: "Approve umbrella" (after being told the umbrella branch counts past the cap and needs the user's one-time bypass; the user's words are taken as that bypass). Order after Approve: merge c then e into the umbrella on typed `/merge-task`; approve and build d after c is in (trim its playbook step); then h.
