# Loop54-item-numbering-r10

## Summary

Applied the exact requested numbering text. The loop.md growth limit is not met: the specified replacements require +274 bytes, exceeding +150 by 124 bytes while preserving every other line.

## Diff

```diff
diff --git a/AGENTS.md b/AGENTS.md
index aedcf976..a7904744 100644
--- a/AGENTS.md
+++ b/AGENTS.md
@@ -4,7 +4,7 @@ Windows 11 hotkey-summoned translucent scratchpad; Avalonia 12 + AvaloniaEdit 12
 
 ## Rules
 - GitHub NeelAPatel/AntiNotepad (origin); manager pushes after commits. main is releases only, fast-forwarded on user go and tagged semver; dev integrates each item as tidy commits plus one --no-ff merge commit per item; item branches are prefix/ID-slug, created at Approve in .claude/worktrees/prefix/ID-slug. Details: docs/loop.md and /merge-task.
-- Name items ID-short-slug everywhere, never bare IDs. Prefixes: A app, Loop loop/agents, D docs, T non-AI tooling, L Level 4/5 loop automation. Steps A1a; rework -r2. See docs/loop.md.
+- Name items ID-short-slug everywhere, never bare IDs. Prefixes: A app, Loop loop/agents, D docs, T non-AI tooling (L retired). Steps A1a; fix rounds -r1, -r2, -r3. A director runs `tools/item-id.ps1 next` for a number when you ask for the sub-chat; an old-era item is written `E0:<name>`. See docs/loop.md.
 - Product code follows .claude/rules/coding.md; Codex reads docs/coding.md, which points there.
 - Visible design changes are lab-first; user approves the lab before implementation.
 - Never type into or stop the installed copy (%LOCALAPPDATA%/Programs/AntiNotepad, real data). Upgrade only on request with tools/install.ps1; dev uses tools/dev.ps1 or tools/dev.sh (docs/dev-loop.md).
diff --git a/docs/glossary.md b/docs/glossary.md
index 38e66e10..543af2a1 100644
--- a/docs/glossary.md
+++ b/docs/glossary.md
@@ -8,9 +8,9 @@ UI region names (the parts of the window) come with `D1-ui-region-names`.
 - **ID prefix**: `A` app, `Loop` dev loop and agents, `D` docs, `T` non-AI tooling (`docs/loop.md`, "IDs and numbering").
 - **Slug**: the short kebab-case name after the ID; never written without its ID.
 - **Step**: a lettered part of a large item, `A1a`, `A1b`; each is its own loop run and commit.
-- **Round**: one more Build after a failure, `A1-list-commands-r2`.
-- **Idea**: an unnumbered plan row (`idea: <slug>`); it gets an ID only when the user confirms its scope.
-- **Era**: the time between two counter resets. Era one ran 2026-10-17 to 2026-10-29.
+- **Round**: one more Build after a failure, `A1-list-commands-r1`.
+- **Idea**: an unnumbered plan row (`idea: <slug>`); it gets an ID only when the user asks for its sub-chat.
+- **Era**: the time between two counter resets. Era 0 ran 2026-10-17 to 2026-10-29; Era 1 is current and untagged. An old-era item is written `E0:<name>`.
 - **Card**: the item's file `.coord/tasks/<ID-slug>.md`, filled phase by phase.
 - **Phase**: one of Request, Findings, Plan, Approve, Build, Check, Hand test, Merge.
 - **Approve**: the user's yes to a Plan; it creates the branch and worktree. Called "Go" before loop v3.
diff --git a/docs/loop.md b/docs/loop.md
index 43ea0a23..60977598 100644
--- a/docs/loop.md
+++ b/docs/loop.md
@@ -72,11 +72,10 @@ After a failed gate, a major review finding (rule 6), or a failed hand test, Cla
 | `Loop` | The dev loop and agent processes | `Loop1-process-v3` |
 | `D` | Documentation: comments, wiki, `.md` management | `D1-ui-region-names` |
 | `T` | Tooling and process that is not AI | `T1-<slug>` |
-| `L` | Level 4/5 loop automation | `L6-lv4-docs-diet` |
 - An item fitting several prefixes takes the one it affects most. Always write `<ID>-<slug>`, never a bare ID.
 - Item IDs cannot end in `-r<N>`; that ending is reserved for rounds.
-- A number is given only on the user's confirmation of an idea and scope; until then it is an unnumbered `idea: <slug>` row.
-- One ID = one idea; steps are lettered (`A1a-<slug>`), each with its own card, branch and commit; over about 8 steps: split. Rework rounds add `-r<N>`. Numbers are never reused within an era (`docs/decisions.md`); slugs are lowercase.
+- A number is given only when the user asks for the item's sub-chat: a director runs `tools/item-id.ps1 next <prefix> <slug> -Said "<the user's words>"`. Until then it is an unnumbered `idea: <slug>` row. `L` is retired; old `L` items keep their names.
+- One ID = one idea; steps are lettered (`A1a-<slug>`), each with its own card, branch and commit; over about 8 steps: split. Fix rounds add `-r1`, `-r2`, `-r3` (whole numbers; the third needs the user's go). Counters live per era in `.coord/directors.json`; the current era is the last in `tools/roadmap/eras.json`; an old-era item is written `E0:<name>`; numbers are never reused within an era (`docs/decisions.md`); slugs are lowercase.
 
 ## Branches and triggers
 One `<prefix>/<ID-slug>` per item, made at Approve, in a worktree. Tidy buildable commits plus one `--no-ff` merge commit per item (.claude/skills/merge-task/branches.md).
```

## Sizes

| File | Before (bytes) | After (bytes) | Change |
|---|---:|---:|---:|
| docs/loop.md | 9636 | 9910 | +274 |
| docs/glossary.md | 4852 | 4924 | +72 |
| AGENTS.md | 3899 | 4021 | +122 |

## Lint output

```text
  WARN budget: docs/loop.md is 9910 bytes (budget 8192)
  WARN budget: .coord/lessons.md is 6783 bytes (budget 3072)
  WARN budget: .coord/tasks/Loop54-item-numbering.md is 11386 bytes (budget 4096)
LOOP-LINT: PASS (84 files)
```

Exit code: 0
