# A39d-padview-split-audit: findings for A39d-padview-split

Role: director (gpt-6.1-sol medium), read-only. Product `product/AntiNotepad`. You run in the main checkout on `dev`; `Editor/PadView.cs` is identical on dev and on the umbrella branch. Never switch, merge, commit, or write any files. Never launch or kill AntiNotepad. Read `AGENTS.md`, `.claude/rules/coding.md`, the item card `.coord/tasks/A39d-padview-split.md` (its Request), and the umbrella map `.claude/worktrees/refactor/A39-modularity-audit/.coord/tasks/A39-modularity-audit-target-map.md` section "Monolith 2". Then read all of `product/AntiNotepad/Editor/PadView.cs`.

## Answer these (Findings phase of `docs/loop.md`)
1. **Kind and why**: process/refactor; what justifies it now.
2. **Now, per responsibility in the map table**: exact current line ranges (the map's ranges may be stale), the fields each one reads or writes, which fields are shared between responsibilities, what is static vs instance, who calls it from outside PadView (file:line). Flag anything the map missed.
3. **Hot paths**: which methods run on typing, on switch-note, on show/hide. For the static document cache (`DocumentFor`, `Forget`, `Evict`): every caller across the codebase, its lifetime and eviction rules, undo history handling, threading, and what changes when it becomes an owned instance (who owns it, how callers reach it).
4. **Seams**: for each proposed class, the minimal constructor inputs and the pure functions that can be tested alone (no Avalonia control). Name the proposed checks that would fail before and pass after (selftest area, file under `SelfTest/`).
5. **Order**: a safe order of tidy commits (each builds), pure moves first, the cache last. Say whether the cache should be its own later step (A39d split) and why.
6. **Risk**: riskiest parts, gates that catch them (`.claude/skills/next-task/phases.md` Gates menu), layer rules (`SelfTest/Layers.cs`) the new files must satisfy, `tools/size-exceptions.tsv` line to remove, other files likely to conflict with A39c (Settings split) or A39b.
7. **Tier**: confirm or raise, with reason. **Recommendation**: the "After" state, file list, test plan, scope questions for the user.

## Final message: the report
Short, sections 1-7, each claim with file:line evidence. End with `READY: yes` or `READY: no - <what is missing>`.
