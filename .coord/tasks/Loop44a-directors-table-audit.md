# Loop44a-directors-table-audit: findings for Loop44a-directors-table

Card: .coord/tasks/Loop44a-directors-table.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Role: quick, a read-only inventory of director names and the merge guard. You run in the main checkout on `dev`
(no item branch exists before Approve): never switch, merge, commit, or write any files. Never launch or kill AntiNotepad.
Read `AGENTS.md`, then the item card (its Request is what the user asked for). Other chats have uncommitted and
untracked files here; leave them alone. Done means: every question below answered with file:line evidence.

## Answer these (Findings phase of `docs/loop.md`)
1. **Kind and why**: what about today's behavior justifies the request?
2. **Now**:
   - Every place that hardcodes or states a director name, number or title pattern: scripts in `tools/` (start with
     `merge-guard.ps1`, `merge-preflight.ps1`, `director-notes.ps1`, `start-card.ps1`, `title-hint.ps1`,
     `chat-guard.ps1`, `poteto-gate.ps1`, `loop-common.ps1`, `ready-check.ps1`, `roadmap-*.ps1`, `atlas/*.py`),
     `.claude/` (hooks in settings, skills, agents, output style), `.codex/`, `.coord/templates/`, `AGENTS.md`,
     `docs/` and `.coord/STATUS.md`. Separate: code that decides something, current docs, history (leave as is).
     Ignore the word "director" when it means the Codex `director` role or a file folder.
   - Current number per role as each source states it. Live per the user's director: Loop Hub 7. PStack Manager has
     no number.
   - Exactly how `merge-guard.ps1` decides who may merge, every refusal message and when it appears, what a
     `/merge-task` inside a sentence gets, and its fail-open paths.
   - How a linked worktree could read the one list in the main checkout (existing helpers).
   - Tracked or ignored: how `approve.ps1`, `catch-up.ps1`, `gate.ps1`, `merge-preflight.ps1` and `ready-check.ps1`
     treat an uncommitted edit to a new tracked list file in the main checkout (the allowed-dirty list).
   - `.claude/settings.json` ask rules: what it takes for Claude to ask the user before editing the list, and which
     routes (terminal commands) bypass it.
3. **Reproduction**: quote the code path that lets a retired director number merge, and the one behind the wrong
   refusal wording (`.coord/pending.md`, `idea: merge-guard-refusal-wording`). Run no builds or writing probes.
4. **Where**: files that would change, their callers, existing selftests that cover them.
5. **Risk**: the riskiest part, including how a lock-out of every director could happen, and which gate in
   `.claude/skills/next-task/phases.md` ("Gates menu") would catch it. Also name overlaps with other Loop44 cards in
   `.coord/tasks/Loop44*.md` and `.coord/research/loop-deep-assessment-2026-12-07.md` (known candidate: a later item
   makes the merge guard fail closed, while this card says a missing or broken list lets any director-titled chat
   merge with a loud warning).
6. **Tier**: confirm or raise Medium, with the reason.
7. **Recommendation**: the smallest change that meets the Request: list file location and format, who reads it, how
   items map to a director, "After" state, code tests and hand checks, open scope questions, whether to split.

## Final message: the report
Your final message is the report; never write it to a file. Use sections 1-7 above, short, each claim with its
evidence. Plain facts; mark guesses as guesses. End with `READY: yes` or `READY: no - <what is missing>`.
