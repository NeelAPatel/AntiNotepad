---
name: scan-backlog
description: Scan backlog ideas in a dev snapshot and propose their priority order.
disable-model-invocation: true
argument-hint: "[slug ...]"
---

# /scan-backlog [slug ...]

Master-session research before an item exists; no IDs, plans or fixes. Use the reply frame (`.claude/output-styles/antinotepad.md`) and widgets from
`docs/loop.md`. The scout is one read-only Codex `quick` run (`docs/agents.md` routing table), launched only after the user's yes.

1. Read `.coord/STATUS.md`, Plan. Select the named idea slugs, or all `idea:` rows whose State is `needs you` or
   `planned`. Validate each slug against its row; if none match, ask the user. If more than about 10, ask the user
   to choose the batch before starting. Resolve the main checkout's absolute path.
2. Create one snapshot from the main checkout:
   `git worktree add --detach .claude/worktrees/scan/<YYYY-MM-DD> dev`.
   Record its full SHA with `git -C <absolute snapshot path> rev-parse HEAD`. If the path already exists, stop and
   report it; never reuse or remove an unknown snapshot. Create `.coord/research/` in the main checkout if needed.
3. Fill `.coord/templates/scan.md` once, covering every selected idea, with the absolute snapshot path and SHA.
   Show the launch preview and get the user's yes (`docs/agents.md`), then run it once with `CODEX_SANDBOX=read-only`
   in the snapshot. All reads are in the snapshot. Its final message is the report; save each idea's section to
   `.coord/research/<slug>.md` in the main checkout yourself, replacing an older report only with a complete one.
   Tell the user in one line: snapshot path, SHA, brief and log.
4. When the run is back, verify each report exists with the snapshot SHA. Show one table: idea, kind,
   tier/size guess, Where files, overlaps and links, open questions. Propose an order and ask for the user's choice;
   put the order into STATUS only on the user's word. Research files remain untracked in the main checkout until
   their item is approved; do not stage or commit them here.
5. Once every scout has finished reading, run `git worktree remove <absolute snapshot path>` (never `--force`).
   On a failed scout, report the gap and wait for all others before cleanup. On a failed removal, report the path
   and reason; never delete it recursively. Keep all completed research files.
