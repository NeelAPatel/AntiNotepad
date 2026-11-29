# Loop25-doc-budgets-audit: findings for Loop25-doc-budgets

Role: quick (gpt-6-luna medium), read-only: a read-and-grep inventory over more than 5 files. You run in the main checkout on `dev` (no item branch exists): never switch, merge, commit, or write any files. Never launch or kill AntiNotepad. Offline only.
Read `AGENTS.md`, then the item card `.coord/tasks/Loop25-doc-budgets.md` (its Request is what the user asked for; ignore its Findings and Plan, they are being redone).

Goal: `docs/loop.md` under 8192 bytes and `.coord/lessons.md` under 3072 bytes with no rule lost or changed. Locked and not to be changed: phase cards, status line, output style, ID rules, item card, STATUS and roadmap, Approve, `/merge-task`.

## Answer these
1. **Now**: exact byte sizes of `docs/loop.md`, `.coord/lessons.md`, `.coord/lessons-archive.md`, `docs/loop-sessions.md`, `docs/playbook.md`, `docs/agents.md`. Count rows in `.coord/lessons.md` (Misses, Scores), flag malformed lines (stray separator, blank line inside a table). Quote `tools/loop-lint.ps1` budget code (file:line) and run `pwsh -NoProfile -File tools/loop-lint.ps1` only if it writes nothing.
2. **Readers of lessons.md and lessons-archive.md**: every script, skill, hook or doc under `tools/`, `.claude/skills/`, `.claude/agents/`, `.claude/settings*.json`, `docs/`, `.coord/templates/` (not worktrees under `.claude/worktrees/`) that reads, parses, appends to or links the files, with file:line and whether it depends on row structure, row order or heading names.
3. **loop.md duplication map**: for each paragraph or bullet in `docs/loop.md` over about 300 bytes, list its size and whether the same rule is stated (word for word or close) in another tracked file outside `.claude/worktrees/` (`docs/loop-sessions.md`, `docs/playbook.md`, `docs/agents.md`, `.claude/skills/*`, `AGENTS.md`, `.coord/templates/*`). Cite file:line for each copy. Mark which paragraphs could move to an existing doc with a pointer and no rule lost.
4. **Inbound pointers**: files that cite a `docs/loop.md` section name or line (for example "Triage, lessons, scores", "Status card", "Rules", "One chat per item") so a move does not break a reference. Note that "Triage, lessons, scores" is cited but may not exist as a heading in `docs/loop.md`; say where it really lives.
5. **Overlap risk**: whether open item cards (`.coord/tasks/Loop22*`, `Loop24*`, `Loop26*`, `T23*`, `Loop27*`) list `docs/loop.md`, `docs/loop-sessions.md`, `.coord/lessons.md` or `.coord/lessons-archive.md` under `## Files` or Request.
6. **Tier**: confirm Low or raise it, with the reason.
7. **Recommendation**: the smallest set of moves that gets both files under budget with margin, with byte math for each move; which lessons rows to keep; a way to keep lessons.md from climbing again at the next merges (do not change merge rules, only suggest); open scope questions.

## Final message: the report
Your final message is the report; never write it to a file. Use sections 1-7, short, each claim with its evidence (file:line, byte counts). End with `READY: yes` or `READY: no - <what is missing>`.
