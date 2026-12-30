---
name: next-task
description: Start the AntiNotepad loop by preparing, planning, and approving an item.
disable-model-invocation: true
shell: powershell
allowed-tools: PowerShell(git *)
argument-hint: "[ID-slug]"
---

# /next-task [ID-slug]

Phase detail: `.claude/skills/next-task/phases.md`.
Planning process (idea capture, step order, interview, card check, wait, staging): `docs/planning.md`. Follow it.

## Live facts

!`git branch --show-current`
!`git rev-list --count dev..HEAD`
!`git status --short`

Branch, commits ahead of dev and changed files are above; steps below need not re-run them.

Phase 1 (Request) runs in the director chat, which then starts the item chat (section 1a). Phases 2-5 (Findings, Plan, Approve, Build) run in that **item chat**, which the user answers; the director steps back.
Reply frame: `.claude/output-styles/antinotepad.md`. Keep the plan row's State cell current. At Approve the row moves from `.coord/pending.md` to STATUS Pending work. Widgets: `.claude/skills/next-task/phases.md`.

The director sets the item chat title to `[Dropped]` or `[Paused]` when it drops or pauses the item; see `docs/loop.md` for the item title rule.

## 1. Request
- The item is the user's request, the named item, or the first plan row not done (`.coord/STATUS.md`, .claude/skills/next-task/phases.md, 3. Plan). Stop and
  ask if the next row is a release marker, a `Decision:` row, `proposed`/`needs you`, or lab-first design. An unnumbered
  `idea:`/`step:` row needs the user to confirm its scope first; on that confirmation assign the next free number
  (`docs/loop.md`, "IDs and numbering").
- No branch yet: it is created at Approve. Until then the card and any audit files live untracked in the master
  checkout (on dev); STATUS stays on dev, edited but uncommitted.
- Pick the prefix (`A`, `Loop`, `D`, `T`; the area it affects most) and the branch prefix it will get (`feat/`, `fix/`,
  `refactor/`, `docs/`, `chore/`), and write both on the card's `Tier:`/`Branch:` lines.
- Create `.coord/tasks/<ID-slug>.md` from `.coord/templates/item.md`. Fill `## Request` with the user's
  words verbatim (and screenshot paths). A plan row's Scope cell counts as the request only if the user wrote or confirmed it.
- STATUS: `request`.

## 1a. Start the item chat (director, once)
Write the Request and the pending/STATUS row, then start one linked **Sonnet medium** chat `<ID> · <slug>`
(start_session, user_asked, `use_worktree: false`, working directory = the trusted main checkout `<repo root>`, never a worktree, so no "Trust this workspace?" popup; the chat works in its worktree by absolute path and Codex runs from the worktree's own `.coord/tools/codex-run.sh`) and step back. Use `.coord/templates/subchat.md` for the prompt. Then: you are the item chat for `<ID-slug>`; read the
card, `AGENTS.md`, `docs/loop.md`; run sections 2-5 below and `/review-task`; the user answers you, not the director; edit only your own row in the main checkout's `.coord/STATUS.md` by absolute path; follow `docs/loop.md` for child starts; start any chat only on the user's explicit words, from the trusted main checkout (never a worktree working directory); never merge. Message the director only at READY, when a major task is done, when asked, or for a block only the director can clear; one line, no turn-by-turn or phase reports. The director asks the user only about merges, releases and cross-item matters.

## 2. Findings (item chat)
Open first, before any digging: `/pstack:in-your-own-words` and `/pstack:sharpen` in one reply and, on Medium and High, the
`scout` preview below, with one yes that names both runs (`docs/planning.md`: what that yes covers).
Then answer the card's Findings lines with evidence. Never skip this, whatever the tier.
- **Scan first:** if `.coord/research/<slug>.md` exists (slug = the item name without its leading `<ID>-`), run
  `pwsh -NoProfile -File tools/scan-delta.ps1 -Slug <slug>`. On failure, resolve the missing input or Git error before
  using the scan. Read the scan, the delta's cards and its `WHERE`/`NEAR` files (deleted files: read the relevant diff).
  Write Findings from them, including one line: "Since the scan (<short sha>): <unchanged | changed: ... | new code to use: ...>".
  `RESCAN: yes` requires a fresh scout or audit as below. A Medium/High audit still runs and its brief includes the scan
  and delta as inputs. With no scan, follow the existing scout/audit path below.
- **Low:** your own scout: a few `rg` and targeted reads, at most about ten tool calls. If that is not enough, or the item
  is a bug whose cause you cannot prove, raise it to Medium and use the audit.
- **Medium, High:** in the main checkout run `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 scout <ID-slug>`
  (`-Repro` to reproduce a bug in a throwaway worktree, `-Unclear` for a timing, shared-state or unclear cause). It writes the
  brief and prints the preview with the exact `ok` and run lines; use those, as a background run in this chat (no audit
  chat). With `-Repro`, first add a `## Named check` section to the brief (the command, when to stop, what to report) and
  preview again. If the answer is no, run the printed worktree removal. To compile the app there, first write
  `global.json` `{ "sdk": { "version": "10.0.405" } }` in the throwaway worktree and run `dotnet restore` in it: the sandbox
  denies SDK 11.0.101 a named pipe (tested 2026-12-30). "could not run" is no evidence either way. On exit copy the report named on the final `DONE via <role>. Report: <path>`
  line to `.coord/reports/`, under the brief's name. No `DONE` line: stop and report the wrapper's last lines; never reuse an
  earlier run's output. Tell the user in one line: folder, brief, log, report. Do not poll.
- Stop and ask the user, with the card, when: dev already does what was asked; a bug did not reproduce (`READY: no`); the
  findings show the request means something else.
- Tier: set it here and send the director one line (tier, reason). If findings raise it, tell the user at once: what changes, why, the extra cost.
- STATUS: `findings`.

## 3. Plan (item chat)
Interview first (`docs/planning.md`). Fill the card's `## Plan`, `## Files` (exact paths; the gate reads them), `## Contracts`, `Tier:` and "For Codex" (role
picked by the job with a one-line reason, `docs/agents.md`; Done means with offline checks only). Write "Expected time"
from similar runs in `.coord/logs/usage.tsv`; over an hour, say so and offer a smaller cut. Side tasks (`T`, tooling
that does not ship) take the fast lane in `docs/loop.md` "Rules" instead of this skill. Pick gates from the menu in .claude/skills/next-task/phases.md: the tier's defaults plus what this item needs, each with what it
catches here. Put every open scope question in "Scope questions" now. Over about 400 lines of product code: split into
lettered steps (.claude/skills/next-task/phases.md, 3. Plan). A touched file over 600 lines: answer the "one job?" check from
`docs/coding.md`.
Set `Planned on:` and name any skipped pstack step. Then, in order: on Medium and High run the Codex plan review of the
filled card (`docs/planning.md`) and apply its findings; run `pwsh -NoProfile -File tools/approve.ps1 -Task <ID-slug> -Check`
and fix what it refuses. STATUS: `plan ready (<tier>)`.

## 4. Approve (item chat)
Show the user the Approve block exactly as the style file defines it (Ap2), with the test plan and gates inside it.
Always add the two post-approval lines (compacting, sub chat; `docs/loop-sessions.md` § Compact or sub chat tip).
Ask one question: Approve or Change; "drop" and "wait" are typed. "wait" is not approval: leave `## Approve` unfilled and follow `docs/planning.md` "Wait and launch".
Record any other answer verbatim under `## Approve`. Change: back to Plan. Drop: STATUS `dropped`, delete the untracked card on their word.
On approval, from the main checkout (this chat's start folder), run
`pwsh -NoProfile -File tools/approve.ps1 -Task <ID-slug> -Prefix <prefix>` (add `-NoWorktree` only when the user said so).
FAIL: stop and tell the user the reason. PASS: the script created the branch and committed the card and audit files.
STATUS: `approved` (your own row only).

## 5. Build (same chat)
Continue in this chat; no new chat. Reply in the style file's frame, role `builder`.
- Work only in `.claude/worktrees/<prefix>/<ID-slug>` with absolute paths.
- Launch `bash .coord/tools/codex-run.sh <role> <ID-slug> .coord/tasks/<ID-slug>.md` there, with the role the card's For Codex names, as a tracked background call you own (`docs/agents.md` "Launch": end the turn, resume on the exit notice, never ask the user to check), run `/review-task <ID-slug>`
  when it exits, relaunch rework yourself, commit each round on the item branch.
- Ask the user, with the card, whatever the bounds check marks "ask the user". Never touch dev or other STATUS rows;
  never mint IDs; follow `docs/loop.md` for child starts.
- After Check accepts, when UI checks are planned: run `tools/dev.ps1` from the worktree, verify your slot's dev badge, EXE, DATA and log paths, give the user
  the Plan's UI checks, record their result under `## Hand test`, tell the director it is ready to merge.
STATUS: `building`.
