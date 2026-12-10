# Loop51-plan-quality-audit: findings for Loop51-plan-quality

Card: .coord/tasks/Loop51-plan-quality.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Role: quick (Terra low), read-only, because this is Findings: bulk reading of loop docs, scripts and records. You run in the main checkout on `dev`. Never write, switch, merge or commit. Read-only git (log, show, diff, rev-parse) is allowed. Never launch or kill AntiNotepad. Offline only.
Read `AGENTS.md`, then the item card (its Request is what the user asked for). A "how does it work today" walkthrough (`/pstack:how` style), with `file:line` evidence.

Read: `.coord/research/planning-process-retro.md`, `.coord/research/north-star-reframe-2026-12-09.md`, `.coord/lessons.md`, `.coord/lessons-archive.md`, the Loop49-codex-first-routing and Loop50-spiral-stop cards in `.coord/tasks/` with their audit, plan and review reports in `.coord/reports/`, `docs/loop.md`, `docs/agents.md`, `docs/stop-rules.md`, `docs/loop-sessions.md`, `docs/pstack.md`, `.claude/skills/next-task/`, `.claude/skills/scan-backlog/`, `.coord/templates/`, `tools/approve.ps1`, `tools/scan-delta.ps1`, `tools/gate.ps1` (Scope step), `.coord/tools/codex-preview.ps1`, `tools/loop-lint.ps1`, `tools/roadmap-data.ps1`, `tools/files-overlap.ps1`.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:low | Replay plan-caused misses | a table row per miss with the check or step that catches it |
| 1 | A | 2 | terra:low | Which pstack steps changed a card | each step with evidence or "no record" |
| 1 | A | 3 | terra:low | Launch check and pre-Approve checks on today's scripts | each answer cites file:line or a command result |
| 1 | A | 4 | terra:low | Ready state, where the process lives, recommendation | report ends with READY yes or no |

## Answer these
1. **Replay:** every miss with cause `plan` (and `env` misses a plan could have avoided) for Loop44b-2, 46, 47, 49, 50. Per miss: the one-line fault; whether dev already stops it now (cite the script or rule); if not, whether a script can refuse it or only judgment can, and at which planning step. Say where records are lost.
2. **pstack steps:** from the records only, which pstack skills ran in the Loop49 and Loop50 planning (also Loop46, 47 if recorded), and what each changed on the card. Never infer an effect without evidence. Which item kinds (bug, feature, UI or motion, loop process) the evidence covers and which it does not.
3. **Launch check:** can `tools/scan-delta.ps1` work from an item card (Files plus a planned-at commit)? List what it needs: input format, first-parent behavior, Files not yet existing, `.claude/` entries, deleted or renamed files, uncommitted changes. Replay it by hand with read-only git: for the Loop49 and Loop50 Files lists, how many of those files changed between the commit each was planned against and its merge, or between two recent merges (noise level)?
4. **Pre-Approve checks:** can `.coord/tools/codex-preview.ps1 preview` run before the worktree exists (CODEX_WORKDIR)? What does `tools/gate.ps1` Scope parse in `## Files`, and can that be checked before an item branch exists? What does `tools/approve.ps1` already refuse? Which Loop50 card faults would each have caught?
5. **Ready state:** how do `tools/roadmap-data.ps1`, `tools/loop-lint.ps1`, `tools/approve.ps1`, `.coord/STATUS.md` and `.coord/pending.md` treat item states and untracked cards? What breaks if a planned card waits days with a "ready" state? The 4 KB card budget against real card sizes.
6. **Where the process lives:** the existing planning text (next-task skill and phases, lean rules 1-3, templates) and what it already asks. Name overlaps and contradictions. Name every other doc that restates planning steps (search the terms Findings, Plan, Definition of Ready, drift, scan). Note that the launch preview already uses "Drift flags" for another meaning.
7. **Risk, tier, recommendation:** the smallest change that meets the Request, what to reuse, what not to build, exact Files (mark `.claude/` ones), offline tests, open preference questions for the user.

## Final message: the report
Your final message is the report; never write it to a file. Sections 1-7, short, each claim with evidence. Mark guesses. End with `READY: yes` or `READY: no - <what is missing>`.
