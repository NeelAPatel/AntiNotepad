## Umbrellas

Planning, launch approval and waiting: [planning](planning.md).

Follow `docs/loop.md` "One chat per item" for child starts, reporting and depth, and its merging rule for who merges and typed commands. Start each chat from the trusted main checkout, never with its working directory in a worktree; use absolute paths for worktree files. Each dispatching parent prints `DISPATCHED: <ID-slug> ready`.

Start any child chat only on the user's explicit words; a brief or the chat's judgment is not permission. Dispatch requires a parent row and each child row (Scope starts `Child of <ID>:`; an `&nbsp;&nbsp;` indent on the item cell is allowed), plus `.coord/tasks/<umbrella>-board.md` for queue, order and landed. Children rebase when ready; the parent re-runs its gate after children land. Message only at READY, when a major task is done, when asked, or for a block only the parent can clear; keep it to one line. No turn-by-turn or phase reports. At review/merge ready print `READY: <ID-slug>` and follow the command format in `docs/loop.md` (or `/review-task` here).

## Status card

Reply frame, status line, phase bar, decision block and glosses: `.claude/output-styles/antinotepad.md` (single source). Phase list: `docs/loop.md` "Phases".

## Sessions: master, sub-sessions, names (user, 2026-10-29)

- **The picture** (user, 2026-10-30): the user is the CEO; masters are directors, one per area; sub-sessions are managers
  who hire Codex for one item or phase and let it go when done. Current director roles and chat numbers live in
  `.coord/directors.json`; earlier masters are closed. Prefixes indicate usual areas; any director may open any prefix. It is a guide,
  not a wall: the user talks to either level directly. Testing an item or changing its scope goes to its sub-session;
  backlog and cross-item matters go to the master. Assume the master always finds out; it may give
  its view through the sub-session but does not override what the user asked there.
- **A master** owns its area's STATUS (except an item chat's own row) and the roadmap, writes each Request, checks Files
  overlap before dispatching (`tools/files-overlap.ps1`), starts the item chat once, and merges. It never runs Codex,
  builds or hand-test launches itself, and does not scout or plan items (v5.4.0).
- **Routing:** directors do not do item work themselves. The default is one Sonnet item chat per change that runs Codex
  workers (user, 2026-11-06: "use sonnet"); Haiku only when the brief fully specifies a repeatable job.
- **Step back after dispatch.** Once a director dispatches, it steps back. User: "Assume that when top level delegates,
  i am traveling WITH that delegation to work together with Sonnet etc. Otherwise expect that it finishes what its
  working on and updates you periodically."
- **Need-to-know updates, after the task, or ask the user.** No in-process updates. A director finishes its task first,
  then decides whether others need an update, or asks the user. User: "Not everything needs to be told to them as ill
  ask them to self update and catch up, unless something im working on really impacts heavily on their domain."
- **Director register:** `.coord/directors.json` is the shared source for current director roles and chat numbers. A replacement director updates the list first; the working copy is read before its committed fallback.
- **Master notes:** each master keeps `.coord/directors/<slug>.md` (gitignored; slug from its name): its role, open
  threads, decisions waiting on the user, linked sub-sessions, and where it left off. It updates the file when a
  decision is made, not later. After a context compaction a `SessionStart` hook (`tools/director-notes.ps1`) prints only the active director's
  notes back into the chat, so the master resumes from its own notes rather than the summary alone.
- **Master name:** `<Role> <N> · LP<vX.Y.Z> · <slug>`, Role the chat's role (Master, Loop Hub, Roadmap Hub), N one
  higher than the last of its role (STATUS "Working rules" names the current one), vX.Y.Z the loop version above
  (written `LPv5.4.0` so it never reads as a `Loop` item ID), the slug the remaining work it was opened for. When a
  merged item bumps the loop version, the merging director updates STATUS and renames all three live director chats to
  the new `LP<vX.Y.Z>` (user, 2026-11-06: "propogate the versions to yourself, master4 and roadmap"). Example: `Master <number> · LPv5.4.0 · design-tokens`.
- **One item chat per item** (v5.4.0; user, 2026-11-12: too many hops and two sets of buttons): one item, one worktree,
  a brief that names its done condition. It does Findings through hand test, sets the tier on the item's row, and the
  user answers it. A second chat only if it sat idle over an hour with a large context, or on the user's
  word (yes to a qualifying sub chat recommendation is the user's word). It records the user's scope changes on the card in their words. Its **role** is shown in its status card.
  | Step | Role | When | Model | Does |
  |---|---|---|---|---|
  | `scan` | Codex `quick` | backlog scan after a yes | Terra low | one read-only run for all selected ideas; chat saves its final report |
  | `audit` | `auditor` | no longer a chat: the item chat runs the Codex audit itself | n/a | `.claude/agents/auditor.md` stays for an explicit ask |
  | `build` | `builder` | the item chat's role after Approve | Sonnet medium | runs Codex, then Check (`/review-task`) and the hand-test handover |
  | `review` | `reviewer` | Check; a fresh item chat only when it stalled | Sonnet medium | `/review-task` |
  | `test` | `tester` | the hand test; a separate one only for a re-test the user asked for | Sonnet medium | launches the build, gives the UI checks, records the result |
  Each role's model, effort and tools are fixed in `.claude/agents/<role>.md` (builder, reviewer, auditor); this table says when to use them. The Codex role for each run is picked by the job (`docs/agents.md`).
- **Typed-only commands** (Loop19): `/next-task`, `/merge-task` and `/scan-backlog` carry `disable-model-invocation`, so a chat cannot call them. A chat that needs one shows it in a `text` block and waits for the user to type it; it never offers a button for it. `/review-task` is callable: the item chat runs it.
- **Roadmap:** every master uses the same local server page `http://localhost:47811` (`/roadmap`), served live from STATUS
  and Git.
- **Handing over to a new master** (the chat grew long, or the loop version changed): no sub-session mid-step (or each one
  named in STATUS with its state), STATUS "Now" says where every item stands, dev clean and pushed. Retitle the old master
  `[Closed] <name>`, stop and archive it. The user opens the new master with:
  > You are `Master <N+1> · LP<vX.Y.Z> · <slug>` for AntiNotepad. Read `AGENTS.md`, the core `docs/loop.md` and the files it names, and
  > `.coord/STATUS.md`. Rename this chat to that
  > name, update STATUS "Working rules" with it, open `/roadmap`, then reply with the status card for the next plan item
  > and wait for my approval. Computer Use only when I say so.


### Moved from `docs/loop.md` (Loop25-doc-budgets, 2026-11-28; text unchanged)
#### Split or linear
- **One chat per item.** Directors start item chats. At Plan, if two goals can ship apart or about three or more independent paths touch different files, share no result and each merits a branch, offer once as the scope question: split into child chats with their own worktrees and branches, merged back by a director, or go linear? If Build turns up an extra, offer it as its own item first. Each child loads its own context; linear is the default. An item or umbrella starts any chat only on the user's explicit words; a brief or the chat's judgment is not permission. Allow up to three levels under a director; a fourth needs the user's word. Use `.coord/templates/subchat.md`. Start each chat from the trusted main checkout, never with its working directory in a worktree; use absolute paths for worktree files. Message the starting parent only at READY, when a major task is done, when asked, or for a block only the parent can clear; keep it to one line. Never send turn-by-turn or phase reports. The user may talk to any level. A second chat for an item only if the first sat idle over an hour with a large context, or on the user's word; yes to a qualifying sub chat recommendation is that word.

#### Compact or sub chat tip
Check only in the Approve request and after a failed build or fix run.

**In every Approve request** always print both lines, each with a short reason:
`Need post-approval Compacting?: Yes|No | <reason>`
`Need post-approval Subchat?: Yes|No | <reason>`
Compacting Yes: show the command and the lists below, to type before typing Approve. Subchat Yes: a separate approval; a plain "Approve" covers the task only and never opens a sub chat, and the user may approve the task and turn the sub chat down.

**After a failed run** give at most one recommendation; if neither fits, say nothing.

**When is it Yes.** The reading is `mcp__ccd_session_mgmt__get_usage` with `session_id: "self"` (deferred: load it with ToolSearch); if it fails, give no compact tip. Recommend compact only when the app's reading is over 200k, a build run plus check remain, the point is clean, decisions are on the card and losses can be named. Show keep and lose lists and the `/compact` line in a code block. Recommend a sub chat only for a named benefit: two failed fixes, separately shippable work, or heavy reading Codex cannot do; say what it would do, the benefit and what comes back to this chat. Not for a normal Codex run, or work that needs the user's approvals along the way. A yes to that recommendation is the user's word; never open the chat yourself without it.

#### Item chat titles
Item chats set or clear their own title in the same step as their STATUS row (pending row before Approve): `<me emoji> [Codex word] [dev word] <ID-slug> ◆ <phase>`, empty fields left out. The `title-hint` hook gives ASCII words at each user turn; the chat writes ⁉️, brackets and ◆ and sets the title first. Use ToolSearch for `mcp__ccd_session_mgmt__set_session_title` and call it with `session_id: "self"` at Codex start, Codex end, needs-you and each phase change. If refused, carry on; the director backstops the title. Codex words: Codexing, Codex failed, Codex stalled. Dev words: Merged, Dropped, Paused, Parked (Paused and Parked keep the phase; cleared on resume). Rework clears the me marker.

#### One asker
- **One asker:** the user answers the item chat; it shows next-step buttons only for its own item decisions. The director asks only about merges, releases, rule changes and cross-item matters. Decisions are recorded verbatim.

#### Loop version
**Loop version: v6.1.0** (LP<vX.Y.Z> in director names). Roles or ownership change: major; new checks, scripts or routes: minor; chat output only: patch. On a bump the merging director updates STATUS and the live director names recorded in `.coord/directors.json`; a replacement director updates that list first.

#### Side tasks
- **Side tasks** (`T`, tooling): fast lane, a few-line card or none, no audit, only the checks the change touches. `Loop` and `D` items keep a short card and a branch.

#### Item chat after Build
- The item chat launches Codex, runs `/review-task` on exit, relaunches rework, and only after acceptance (including a user-recorded limits acceptance under [stop rules](stop-rules.md)), when UI checks are planned, runs `tools/dev.ps1`, verifies the dev badge and EXE/DATA/log paths, and hands over the UI checks. Never launch during review or rework.

#### Who builds
- **Who builds:** Codex, role by the job (`docs/agents.md`); pstack's build, delegate and swarm steps mean "brief Codex" here (`docs/pstack.md`); the item chat may write docs-only text itself and says so in the report. Codex checks are offline only.

## File inventory
Phases: `.claude/skills/{next-task/phases.md,review-task/phases.md,merge-task/branches.md}`; chats and names: this file; coding: `.claude/rules/coding.md`; routing: `docs/agents.md`; build/install: `docs/dev-loop.md`; terms: `docs/glossary.md`; decisions: `docs/decisions.md`.
| File | For |
|---|---|
| `AGENTS.md` (loaded by `CLAUDE.md` and by Codex) | project rules; points here |
| `docs/coding.md` | comments, formatting, file and folder rules |
| `docs/glossary.md` | one line per term |
| `.editorconfig` | formatting rules the gate's Format step checks |
| `.coord/templates/item.md` | the item card: Request, Findings, Plan, Approve, Codex brief, Check, Hand test |
| `.coord/templates/findings.md` | brief for the Codex audit (read-only or throwaway repro) |
| `.coord/templates/scan.md` | brief for one read-only Codex backlog scan |
| `.coord/templates/review.md` | brief for the fresh Codex review |
| `.coord/templates/round.md` | brief for a rework round |
| `tools/gate.ps1` | build, selftest (LAYERS, CONTRACTS), seam, tokens, format, scope, loop-lint, size |
| `tools/check-design-tokens.ps1` | inventory and ratchet literal design values |
| `tools/loop-lint.ps1` | read-only consistency check of live loop files and their file references |
| `tools/loop-lint.allow` | path, rule and line-substring exceptions for historical mentions |
| `tools/catch-up.ps1` | rebase an item branch onto local dev, report conflicts and whether to repeat the hand test |
| `tools/files-overlap.ps1` | compare an item's Files with other item checkouts |
| `tools/scan-delta.ps1` | compare a backlog scan SHA and Where files with dev; flag rescans and cards to read |
| `tools/approve.ps1` | check the item cap and overlap, then create the branch and worktree |
| `tools/merge-preflight.ps1` | check the card, gate, branch and dev before Merge, and that every commit builds and passes `--selftest` |
| `product/AntiNotepad/SelfTest/Contracts.cs` | the `CONTRACTS` table of cross-feature promises |
| `.agents/skills/lens-review/SKILL.md` | Codex review checklist (logic, coupling, reliability, plan bounds, proof rule) |
| `.codex/agents/lens-reviewer.toml` | Codex role the director spawns before reporting |
| `.coord/tools/codex-run.sh` | Codex wrapper: roles by job, limit handling, ledger (`docs/agents.md`) |
| `.claude/agents/design-reviewer.md` | Claude design reviewer (Sonnet high, read-only) |
| `.claude/skills/next-task/SKILL.md` | `/next-task [ID-slug]`: Request, Findings, Plan, Approve, start Build |
| `.claude/skills/scan-backlog/SKILL.md` | `/scan-backlog [slug ...]`: snapshot scouts and proposed backlog order |
| `.claude/skills/review-task/SKILL.md` | `/review-task <ID-slug>`: Check (gates, bounds check, verdict), hand over |
| `.claude/skills/merge-task/SKILL.md` | `/merge-task <ID-slug>`: Merge |
| `tools/title-hint.ps1` | `UserPromptSubmit` hook: ASCII title hints from item rows, Codex logs and ledger |
| `tools/loop-card.ps1` | `UserPromptSubmit` hook: status-card reminder and the items in flight |
| `.coord/lessons.md` | misses (cause, caught by, should have caught) and per-item reviewer scores; master-owned |
| `.github/workflows/gate.yml` | CI gate, manual trigger |
| `tools/roadmap-data.ps1`, `tools/roadmap-serve.ps1`, `tools/roadmap/index.html`, `.claude/skills/roadmap/SKILL.md` | live roadmap from STATUS and Git (`/roadmap`); snapshot Artifact on request |
| `tools/director-notes.ps1` | `SessionStart` hook after compaction: prints only the active director's `.coord/directors/<slug>.md` (director chats only) |
| `.claude/settings.json` | hooks: status card plus roadmap auto-start (UserPromptSubmit), master notes after compaction (SessionStart); attribution off |
