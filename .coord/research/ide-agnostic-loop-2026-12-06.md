# Making the dev loop host-agnostic (research, 2026-12-06)

No ticket item; report only. Read: AGENTS.md, docs/loop.md, playbook, agents, claude-hooks, dev-loop, pstack, `.claude/settings.json`, skills, `tools/`, `.coord/tools/`.

## Short answer
Most of the loop is already portable: the rules are markdown, and the checks are PowerShell scripts (`gate.ps1`, `approve.ps1`, `merge-preflight.ps1`, `dev.ps1`) plus `codex-run.sh`. The Claude-only part is a thin shell: hooks that read Claude's JSON, six slash-command skills, four subagents, the output style, and the chat-to-chat messaging that directors and item chats use. Moving hosts means giving that shell a plain-script form, not rewriting the loop.

## Map: capability, host dependency, portable form
| Capability | Today's dependency | Portable form | Effort |
|---|---|---|---|
| Rules and startup text | `CLAUDE.md` is `@AGENTS.md`; AGENTS.md is read natively by Codex and Copilot (Cursor and Junie read it too) | Keep AGENTS.md as the one source. Zed ranks other rule files above it, so it may need a one-line `.rules` pointer | Low |
| Phase gates, branch, worktree, merge checks | Plain `tools/*.ps1` (the `gate`, `approve`, `merge-preflight` family) | Already portable. Needs `pwsh` and git only | None |
| Slash commands `/next-task`, `/review-task`, `/merge-task`, `/ready-task`, `/roadmap`, `/scan-backlog` | `.claude/skills/*/SKILL.md` with Claude-only frontmatter (`disable-model-invocation`, `allowed-tools`, `!` shell injection) | SKILL.md is now a cross-host format. Codex, Cursor (`.agents/skills`) and Copilot (`.github/skills`) read it. Move the steps into `tools/loop <cmd>` scripts; keep each SKILL.md as a 3-line wrapper | Medium |
| Subagents `builder`, `reviewer`, `auditor`, `design-reviewer` | `.claude/agents/*.md` | Codex roles already exist (`.codex/agents`, `codex-run.sh`). Make the role table in docs/agents.md the source, with each host's file a small adapter | Medium |
| Hooks: guard, ready-check, loop-card, title-hint, start-card, worktree-check, status line | `.claude/settings.json` events; scripts read Claude's hook JSON (`transcript_path`) and `CLAUDE_PROJECT_DIR`; 11 scripts check `ANTINOTEPAD_LOOP` or Claude env | Split each script: a host-neutral core (args in, text out, exit code) and a thin adapter that parses the host's JSON. Always-available fallback: run `tools/loop-check.ps1` by hand and from a git pre-commit hook | Medium-High |
| "READY" proof (`ready-check.ps1`) | Reads the Claude transcript file to catch a hand-typed READY | Core idea portable: a ready stamp tied to the branch tip. Transcript scraping is host-specific; drop it for hosts without transcripts | Medium |
| Output style and status card | `outputStyle: AntiNotepad` | Move the rules into AGENTS.md ("Reply style"); `tools/loop-card.ps1 -Item X` prints the card line | Low |
| Codex builds | `.coord/tools/codex-run.sh` via Claude's background Bash | Already a script. Any host that can run a shell and wait for exit can use it | Low |
| Multi-chat orchestration (director starts item chat, SendMessage, READY pings) | Claude desktop `start_session`, `SendMessage`, `list_sessions` | No standard exists. Portable form is files: card, STATUS, board, and a `.coord/inbox/` note per message. Hosts poll or the human relays | High |
| Hook-only automation (ask rules for docs/loop.md, `worktree.baseRef`) | `permissions.ask`, `worktree` settings | Replace with a `tools/check-protected-files.ps1` run by pre-commit and gate | Low |
| Roadmap page and `/roadmap` | Local server started by a hook | Server is plain; start it from `tools/loop start` instead of a hook | Low |

## Other hosts, in short
| Host | Instructions | Skills | Hooks | Notes |
|---|---|---|---|---|
| Codex CLI | AGENTS.md | SKILL.md (`$` or `/skills`) | Config-based, own format | Our builder already |
| Cursor | AGENTS.md and `.cursor/rules` | `.agents/skills`, `.cursor/skills` | Own JSON format (not verified here) | |
| VS Code Copilot | AGENTS.md, `.github/copilot-instructions.md` | `.github/skills` | Not verified | |
| JetBrains Junie | AGENTS.md | Not verified | Not verified | |
| Zed | `.rules` wins over AGENTS.md | Not verified | None known | |
| Orca | Wraps Claude/Codex terminals, so inherits their files | Own skills (`orca-cli`, `orchestration`) | Worktree and terminal control by CLI | The repo has no Orca references today |

What is shared: AGENTS.md, MCP servers, SKILL.md files. What is not shared: hooks, slash-command menus, subagent files, chat-to-chat messaging. Sources: [AGENTS.md compatibility](https://www.mintlify.com/agentsmd/agents.md/compatibility/overview), [Anthropic: Agent Skills standard](https://www.anthropic.com/news/donating-agent-skills-to-the-agentic-ai-foundation), [SKILL.md across tools](https://dev.to/nathanielc85523/skillmd-goes-multi-ecosystem-how-the-agent-skills-standard-jumped-from-anthropic-to-openai-and-3oeg), [cross-agent notes](https://codex.danielvaughan.com/2026/05/27/agent-instruction-files-agents-md-claude-md-cross-tool-portability-codex-cli/). Mostly secondary blogs; hook and Zed/Junie/Copilot-skills details need a check against official docs before any item relies on them.

## Smallest first steps (each one Loop-item sized, in order)
1. **Inventory:** list which `tools/*.ps1` read Claude env or JSON (11 found) and which are pure; mark each in a table. Docs only.
2. **Move reply style into AGENTS.md** (short section) so any host gets it; keep `outputStyle` as a bonus.
3. **`tools/loop.ps1 <cmd>`** entry point: `card`, `where`, `check`, `ready`, `merge-preflight` call the existing scripts with plain arguments. No behavior change.
4. **Neutral cores for loop-card and start-card:** args in, text out; the Claude hook becomes a 3-line adapter.
5. **Git pre-commit hook** running the guard rules (protected branches, protected files) so safety no longer needs a Claude hook.
6. **Slim the skills to wrappers:** each SKILL.md says "run `tools/loop.ps1 <cmd>`" plus the phase notes. Test by running the same wrapper from Codex CLI.
7. **Role table as source:** one `docs/agents.md` table that both `.claude/agents` and `.codex/agents` follow; add a selftest that checks names match.
8. **File-based messages:** `.coord/inbox/<chat>.md` for READY and answers; `SendMessage` stays as a shortcut on Claude.
9. **Trial run:** one Low-tier item driven end to end from a second host (suggest Codex CLI or Cursor), noting every gap.

## Must stay host-specific
- Hook wiring files (`.claude/settings.json`, Cursor and others' own config): one adapter per host.
- Live chat control: starting chats, titles, split view, sidebar. Orca or Claude desktop do this differently.
- Transcript-based checks (ready-check) and the status line.
- Browser, computer-use and screen checks for hand tests.

## Risks
- **Safety drops on a host without hooks:** the guard against touching the installed copy and `main` is the key one. Mitigate with step 5 and gate checks; the first trial must be Low tier.
- **Drift:** two adapters per feature can disagree. Selftests that compare names and rules are cheap insurance.
- **PowerShell dependency:** `pwsh` is already required; a host that cannot run it needs the `.sh` twin (only `dev.sh` and `codex-run.sh` exist).
- **Doc budgets:** loop.md and AGENTS.md have size limits; the new text must live in a new doc, not in the hot files.
- **Unverified host facts:** the web results were secondary sources; do not build on hooks or Zed/Junie claims without reading the official docs first.
- **Scope creep:** the multi-chat layer (step 8) is the big one; do it last and only if a second host really needs it.

---
# Part 2: your wish list vs the loop, end to end (added after the user's list)

Read extra: docs/loop-sessions.md, lessons, pending, Loop Hub review (12-05), Loop21t friction notes.

## Your five wants, mapped
| Want | Closest thing today | Gap | Portable shape |
|---|---|---|---|
| Sidebar of threads with worktree/branch | Claude desktop sidebar; `title-hint` words; roadmap/Atlas page (`tools/atlas`, `roadmap-serve`) | Sidebar shows no branch; ~23 chats hard to find (Loop Hub review) | One **session registry** file (`.coord/sessions.json`): id, parent, provider, model, worktree, branch, ID-slug, phase, state, waiting-on-you. Any host writes it; Atlas renders it as the sidebar |
| Nested threads | STATUS `Child of` rows, umbrella board, depth limit 3 | Tree lives in prose, not data | `parent` field in the registry; Atlas draws the tree |
| Thread starts a thread on another provider (Master claude → A40 claude → Codex thread, visible) | Codex runs headless via `codex-run.sh`, background Bash, wake on exit | Cannot watch or steer it mid-run; today's rule *requires* background so the exit wakes the chat | Launch Codex in a visible terminal or pane, log to the registry, and keep a **completion signal** (exit file or message). Needs a host that offers both panes and wake-on-exit; otherwise keep headless plus a live log tail in Atlas. Verify Codex's interactive/resume options in its docs first |
| Self rename/badge | Chats set their own title (`set_session_title`), `title-hint` hook supplies words | Needs a host rename API | Chat writes title and badge to the registry; a thin adapter pushes it to the host |
| Hooks, lints, browser, desktop control, progress bar | See Part 1; lints (`loop-lint`, `check-*`, `gate`) are plain scripts; browser and desktop control are host tools; progress bar is a Claude plugin | Hooks and desktop control are host-bound | Lints: pre-commit plus the manual CI `gate`. Progress: the status-card phase strip already carries it; make `loop-card` the single source. Browser/desktop: stay host tools, but T30 (headless visual selftest) shrinks the need |

## What you may be forgetting (found in the audit)
1. **Human gates.** Approve, typed-only `/merge-task`, "never a button" rely on Claude's `disable-model-invocation`. A new host needs its own "only a human can do this" primitive, or the script itself must check (merge-preflight refuses unless a human-stamped file exists).
2. **User-level rules live outside the repo.** pstack house rules, models and the Fable ban sit in `~/.claude/rules`. A second host would not see them. Mirror them into the repo (a `docs/policy.md` that AGENTS.md points to).
3. **Safety on the real machine.** Never touch the installed copy; AppData writes are redirected inside Claude's shells (a Claude-app quirk that another host would remove, and would change install steps). The guard is a Claude hook today; it needs the git-level twin.
4. **Session start and compaction recovery.** start-card, session-where and director-notes rebuild context after a restart. A host without these hooks needs "read the registry and card first" in AGENTS.md.
5. **Usage and approvals.** Codex model/effort approval (Loop31), the usage ledger, per-role model choices. These are the host-neutral part; keep them in scripts.
6. **Notifications and the "what waits on me" inbox.** READY pings and relays between chats are the biggest friction (Loop Hub review). The registry's waiting-on-you field plus a phone-reachable Atlas page (Tailscale rule) replaces most messaging.
7. **Worktree lifecycle.** `approve.ps1`, slot dev copies, cleanup, leftover worktrees: already scripts; add the weekly audit the review proposed.
8. **Plugin dependencies.** `/pstack:poteto-mode` is a Claude plugin and fails with "Unknown skill" in some worktrees (Loop21t friction). Decide which pstack habits become repo text.
9. **Browser launch rule.** The Chrome flag rule and phone access are user-level; move into the same policy doc.
10. **Child-start limits.** Hosts refuse sessions started by other sessions (Loop21t BLOCKER). A registry-based "start request" the human or director host approves is more robust.

## Suggested order after Part 1's steps
Registry file and writer script first (steps for sidebar, nesting, badges all hang on it), then the Atlas sidebar view, then the visible-Codex trial on one Low item. Everything else can wait.
