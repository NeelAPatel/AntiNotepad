# Loop25-doc-budgets-check: no-rule-lost scout

Role: quick (gpt-6-luna medium), read-only: never write, commit or switch. Offline only. Work folder: this worktree (`.claude/worktrees/loop/Loop25-doc-budgets`).
Goal: confirm no rule in `docs/loop.md` or `.coord/lessons.md` was lost or changed by commits after `52bef8d` on this branch (`git diff 52bef8d HEAD`).
1. For `docs/loop.md`: list every sentence removed or shortened in the diff. For each, say where the full text now lives (file, heading) and whether the new `loop.md` wording keeps its meaning. Flag any rule sentence that exists nowhere now, and any pointer (`docs/loop-sessions.md` § ...) whose heading does not exist in `docs/loop-sessions.md`.
2. Confirm `docs/loop-sessions.md` changed only by added text (no removed lines) and the moved blocks equal the removed `loop.md` text word for word (ignore CRLF).
3. For `.coord/lessons.md` and `.coord/lessons-archive.md`: confirm every table row from `git show 52bef8d:.coord/lessons.md` appears exactly once across both files, and the definitions of Cause and Caught-by values survive. Count rows.
4. Check that the byte sizes are `docs/loop.md` <= 8192 and `.coord/lessons.md` <= 3072.
Final message is the report, short, evidence with file:line. End with `READY: yes` or `READY: no - <what is missing>`.
