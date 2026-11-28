# Loop23a-precedence-map: Dev Loop precedence (pstack engine + NeoStack frame)

Research only, 2026-11-27. Order: user's words in a chat, then NeoStack (frame), then pstack 0.15.48 (engine). Bytes are `wc -c`. Scout inventory of skills, agents and hook docs: `.coord/logs/Loop23a-precedence-map.quick.last.md` (Codex `quick`, read-only; I spot-checked it against the files).

## 1. Summary
- **Cost:** the always-loaded set is 17,335 B (about 4.3k tokens, guess at 4 B/token). Invoking `poteto-mode` adds 17,626 B at once, as big as everything always loaded.
- **Real duplication** sits in five topics told in 3 to 5 places each: one chat per item, Codex does the building, Approve and merge, status card, ID names. Memory index repeats most of them.
- **Keep as NeoStack:** everything the user sees or decides (cards, Approve, `/merge-task`, STATUS, IDs, output style, safety). pstack supplies how a phase is done: `how`, `why`, `architect`, `blast-radius`, `interrogate`, `unslop`, `deslop`, `no-comments`.
- **Real conflicts today: 8** (section 4). The sharpest: pstack's "never block on the human" and `worker.md` against Approve; stale Master/Loop Hub names in two docs.
- **Safe cuts:** drop or shrink the memory-index duplicates, `docs/playbook.md` director names, and Haiku-vs-Codex wording. No locked rule is touched.

## 2. Token cost
**Always loaded (item chat in the main checkout)**
| File | Bytes |
|---|---|
| `~/.claude/CLAUDE.md` | 1,251 |
| `~/.claude/rules/pstack-house-rules.md` | 3,569 |
| `~/.claude/rules/pstack-models.md` | 739 |
| `CLAUDE.md` (only `@AGENTS.md`) | 11 |
| `AGENTS.md` | 3,475 |
| `.claude/output-styles/antinotepad.md` | 2,962 |
| `MEMORY.md` index (this project) | 5,328 |
| **Total** | **17,335** |
Not counted: skill description list, deferred-tool list, per-turn hook text (279 chars, `docs/playbook.md:66`). `.claude/rules/coding.md` (5,345) loads only for `product/**` (its `paths:` header).

**Read at start or on demand (AGENTS.md:19-20)**
| File | Bytes |
|---|---|
| `docs/loop.md` | 7,981 |
| `docs/agents.md` | 5,347 |
| `docs/loop-sessions.md` | 11,331 |
| `docs/playbook.md` | 7,371 |
| `/next-task` SKILL + phases | 13,234 |
| `/review-task` SKILL + phases | 9,676 |
| `/merge-task` SKILL + branches | 12,181 |

**pstack, when called**
| File | Bytes |
|---|---|
| `poteto-mode/SKILL.md` | 11,538 |
| Claude Code adapter (`docs/harness/claude-code.md`, read once per session) | 6,088 |
| `worker.md` (every helper reads it) | 1,363 |
| Playbook files, 0.9 to 6.9 KB each (`feature` 2,821, `bug-fix` 2,362, `shipping` 4,440) | one per task |
| Skills we use: `how` 1,418, `why` 560, `architect` 923, `blast-radius` 3,869, `interrogate` 2,535, `unslop` 2,420, `no-comments` 2,882, `technical-writing` 4,697, `show-me-your-work` 6,794, `figure-it-out` 4,326 | on demand |
Reading: pstack is cheap until called, then costs about 17.6 KB plus one playbook. The loop's own docs (about 32 KB at start) cost more than pstack. Audit says poteto-mode shrank 22,584 to 11,538 B (`pstack-update-audit.md`, "What changed").

**Topics described in two or more places (the real cost)**
| Topic | Places |
|---|---|
| One chat per item, no helper chats | `AGENTS.md:16`, `docs/loop.md:9,40`, `docs/loop-sessions.md:53`, memory "Two chats per item" (says two, stale) |
| Codex implements, offline only | `AGENTS.md:15`, `docs/agents.md`, `docs/loop.md:42,50`, house rules (Builder rule), memory "Codex does the work" |
| Offload to Codex, floor of 5 files | house rules (Offload rule), `docs/agents.md` "Lab pages and inventories", director playbook sec. 3, memory "Codex parallel runs" |
| Approve gate | house rules "Approval", `docs/loop.md:19`, `docs/playbook.md:14`, director playbook sec. 3 |
| Status card and reply style | output style, `docs/loop.md:35`, `docs/loop-sessions.md:7-21`, memory "Status card format" |
| ID rules | `AGENTS.md:7`, `docs/loop.md:58-69`, memory "Item ID + slug naming" |
| Merge and branch rules | `AGENTS.md:6`, `docs/loop.md:54,71`, `merge-task/branches.md:5-12`, memory x2 |
| Fable is user-only | house rules, memory "Fable is user-only" |
| Poteto start template and gate | `next-task/SKILL.md:42`, `docs/playbook.md:30`, director playbook sec. 2, `docs/claude-hooks.md:36` |
| Progress check (two samples) | `docs/loop.md:51`, `docs/agents.md:52`, memory "Progress needs evidence" |
Only the first of each group needs to stay; the rest can point to it. Memory entries are the cheapest to prune (5,328 B, 31 lines, about 14 of them restate repo docs).

## 3. Rule table
L = locked. Enforcement noted where a hook exists (scout and `docs/playbook.md:29-34`).
| Rule | Where it lives | Layer | Verdict | L | Why |
|---|---|---|---|---|---|
| Phase cards and status line | `docs/loop.md:35`, `loop-sessions.md:7-21`, output style | Frame | Keep as NeoStack | L | User sees it; pstack has no equivalent |
| Reply style (plain words, glosses, tables, one decision) | output style | Frame | Keep as NeoStack | L | pstack `unslop` and "Writing the reply" govern sentences only (house rules, Writing) |
| `<ID>-<slug>` names, prefixes, steps, `-rN` | `AGENTS.md:7`, `docs/loop.md:58-69` | Frame | Keep as NeoStack | L | pstack has no IDs |
| Item card per item | `docs/loop.md:5`, `.coord/templates/item.md` | Frame | Keep as NeoStack | L | pstack todolist is not a card |
| STATUS, roadmap, pending | `AGENTS.md:12,19`, `docs/loop.md:47,53` | Frame | Keep as NeoStack | L | User's plan view |
| Approve gate | `docs/loop.md:19`, house rules "Approval" | Frame | Keep as NeoStack | L | pstack `never-block-on-the-human` pushes the other way (conflict 1) |
| `/merge-task`, only a director merges, `--no-ff` per item | `AGENTS.md:6,18`, `merge-task/SKILL.md`, `branches.md` | Frame | Keep as NeoStack | L | pstack Shipping/Babysit are PR flows; house rules already override them |
| Typed-only `/next-task`, `/merge-task`, `/scan-backlog` | `loop-sessions.md:65` | Frame | Keep as NeoStack | L | User-typed go signal |
| Installed-copy safety, never `--quit` without data var | `AGENTS.md:10`, guard hook (log-only today, `docs/playbook.md:29`) | Frame | Keep as NeoStack | L | Safety block |
| `main` release-only, fast-forward on user go | `AGENTS.md:6`, `branches.md:5` | Frame | Keep as NeoStack | L | Safety block |
| No Computer Use without go | memory "No Computer Use" | Frame | Keep as NeoStack | L | Safety block; pstack silent |
| Tier (Low/Medium/High) and default gates | `docs/loop.md:27-33` | Frame | Keep as NeoStack | no | Decides what the user must hand test |
| Lab-first for visible design | `AGENTS.md:9`, `next-task/phases.md` | Frame | Keep as NeoStack | no | pstack `prototype` playbook is the engine for building the lab |
| Findings (evidence, repro before build) | `next-task/phases.md:3-16` | Engine | Replace by pstack `/pstack:how`, `/pstack:why`, `investigation` and `bug-fix` playbooks; keep the card section | no | Same job; the card heading stays |
| Plan: shape, "ask for 2 shapes" | `next-task/phases.md:24-37`, director playbook sec. 3 | Engine | Replace by `/pstack:architect` (one agent, two sketches) | no | Plan section content and "Files" stay frame |
| Plan wording check before Approve | director playbook sec. 3 | Engine | Replace by `/pstack:in-your-own-words` | no | Already used |
| Blast radius and review at Check | `review-task/SKILL.md:40-58`, director playbook sec. 3 | Engine | Replace by `/pstack:blast-radius` plus Codex review | no | Verdict wording and `## Check` stay NeoStack |
| Bug fix adds a `CONTRACTS` row | `docs/loop.md:39` | Engine | Keep as NeoStack | no | Repo-specific; pstack `tdd` and `bug-fix` do not know the table |
| Tests = small `--selftest` checks | `AGENTS.md:11` | Engine | Keep as NeoStack | no | pstack `tdd` suggests more; repo rule wins |
| Gate script `tools/gate.ps1` | `docs/loop.md:75` | Engine | Keep as NeoStack | no | Repo tooling; pstack has none |
| Codex implements, role by job | `AGENTS.md:15`, `docs/agents.md`, house rules Builder | Engine | Keep as NeoStack | no | pstack `feature` playbook delegates to Claude subagents (conflict 3) |
| Codex offline checks, no ports | `docs/agents.md:44-51`, memory | Engine | Keep as NeoStack | no | Sandbox fact |
| Offload reading to read-only Codex, floor 5 files | house rules, `docs/agents.md` | Engine | Keep as NeoStack | no | pstack "Guard the context window" agrees; ours names the runner |
| Progress needs two samples | `docs/loop.md:51`, `agents.md:52` | Engine | Keep as NeoStack | no | No pstack part |
| Comments style | `.claude/rules/coding.md` (product only) | Engine | Keep, and run `/pstack:no-comments` before review | no | pstack deletes comments; repo wants short guide comments (conflict 7) |
| Pre-commit cleanup | house rules (`deslop` user skill) | Engine | Replace by `deslop` | no | Already routed |
| Contested design review | `design-reviewer.md` agent (High tier) | Engine | Replace by `/pstack:interrogate`, second opinion via Codex review pass | no | Duplicate; keep agent only as the High-tier gate name |
| Second opinion model | house rules | Engine | Keep as NeoStack | no | pstack panels would use other Claude models |
| Never Fable unless user says | house rules, memory | Frame | Keep as NeoStack | no | pstack `poteto-mode:96` allows a two-failure path (conflict 5) |
| Model routing: Sonnet item chats, Haiku for repeatable | `loop-sessions.md:34-35,57-64`, `agents/*.md` | Engine | Keep as NeoStack | no | pstack models file is `inherit-parent` everywhere |
| Poteto start template, gate | `next-task/SKILL.md:42`, `tools/poteto-gate.ps1` (block) | Frame | Keep as NeoStack | no | The one hard block; only checks "You are the item chat" briefs |
| One chat per item, no child chats | `AGENTS.md:16`, `docs/loop.md:40` | Frame | Keep as NeoStack | no | Umbrella asks for a chat tree; Loop23d decides |
| Umbrella dispatch, board, crosstalk | `loop-sessions.md:1-5` | Frame | Keep as NeoStack | no | Needed for tree of chats |
| Status written down at once | memory, `docs/loop.md:53` | Frame | Keep as NeoStack | no | pstack `show-me-your-work` is not a tracker |
| Hot-file budgets, loop-lint | `docs/loop.md:56` | Engine | Keep as NeoStack | no | Cost control for the duplication in section 2 |
| Reflect, lessons file, rule changes after a miss twice | `docs/loop.md:55`, `phases.md` | Engine | Keep as NeoStack | no | pstack `reflect` lost its fan-out (audit); we do not use it |
| Opening a PR, Babysit, Shipping | pstack playbooks | Engine | Drop (house rules override) | no | No PRs; `merge-task` is the path (Loop23g studies PRs) |
| `worker.md` kickoff line | pstack `poteto-mode:SKILL` triggers | Engine | Keep for Claude helpers only; drop for Codex briefs | no | Codex sandbox may not read plugin path (audit, unverified) |
| Restate goal in first message and brief | pstack triggers | Engine | Keep, inside the status card's Goal line | no | Same content as our `**Goal:**` |
| Subagent defaults (background, model per role) | pstack `Subagents` | Engine | Replace the pstack text by house rules and models file | no | All roles `inherit-parent` |
| Principle leaves (laziness, prove-it-works, ...) | pstack | Engine | Keep as pstack, used by name | no | Steering words; no duplicate in our files |
| Memory index duplicates | `MEMORY.md` | n/a | Drop the lines that restate repo docs (section 2 table) | no | Cheapest saving |
| Rule overrides: name once, log in lessons | `docs/loop.md:52` | Frame | Keep as NeoStack | no | The user's override path |
| Hooks and guards (guard log-only, title-hint, loop-card) | `docs/playbook.md:26-36`, `docs/claude-hooks.md` | Frame | Keep as NeoStack; audit in Loop23b | no | Out of scope here |

## 4. Conflicts today
1. **Approve vs never block.** pstack 0.15.48 removed the sentence keeping gates with the operator; `worker.md` says make reversible choices and never ask. Only house rules "Approval" holds the chat at `## Approve` (audit, change table, "Approve-gate sentence removed").
2. **`worker.md` kickoff line vs Codex briefs.** The line needs a versioned plugin path; Codex may not read it (audit, row 1; not tested).
3. **Who builds.** pstack `feature` playbook step 4 says delegate code to a Claude subagent and arena is mandatory for multiple shapes (`playbooks/feature.md`); repo says Codex builds (`AGENTS.md:15`). House rules Builder rule resolves it, but only in user scope.
4. **Helper models.** Bare `pstack:poteto-agent` defaults to Opus 5.5 while our chats run Sonnet (audit, `poteto-agent` row; not tested).
5. **Fable.** pstack allows it after two Opus failures (`poteto-mode` Subagents); ours is user-only (memory, house rules).
6. **Tiny fixes.** House rules say a Haiku subagent for few-line fixes; `docs/loop.md:50` and `docs/agents.md` (`quick`) say Codex builds.
7. **Comments.** pstack `no-comments` removes comments, `coding.md:11` requires short guide comments in product code.
8. **Stale names and counts inside our own files.** `docs/playbook.md:4,22` and `loop-sessions.md:25-52` name Master 4 and Loop Hub 2; the live directors are Master 7 and Loop Hub 5 (MEMORY.md "Top-level chats"). Memory says "max two chats per item"; `AGENTS.md:16` says one. Poteto gate only checks briefs containing "You are the item chat" (umbrella card, Findings).

## 5. Unverified
- Token counts (bytes / 4 is a guess); skill description list and per-turn hook text not measured.
- Live behavior of 0.15.48: Approve stop, `poteto-agent` slug, Codex reading plugin cache (all from the audit, untested).
- Hook enforcement levels come from `docs/playbook.md` and the scout; I did not read `tools/*.ps1` or `~/.claude/settings.json`.
- The `loop-hub` worktree copy of `AGENTS.md` may differ slightly from main; I used main (3,475 B).
- Rows for `reflect`, `statechart`, `show-me-your-work` use are from the audit, not from a fresh read.
