# AntiNotepad

Windows 11 hotkey-summoned translucent scratchpad; Avalonia 12 + AvaloniaEdit 12 on .NET 10, in product/AntiNotepad. Speed of show/hide is the priority; US spelling in UI. It is a Windows app but not WinUI: of the winui-* skills, only winui-ui-testing fits (any Windows desktop app; never the installed copy). AntiQuickPad spikes are retired and only in git history.

## Rules
- GitHub NeelAPatel/AntiNotepad (origin); manager pushes after commits. main is releases only, fast-forwarded on user go and tagged semver; dev integrates each item as tidy commits plus one --no-ff merge commit per item; item branches are prefix/ID-slug, created at Approve in .claude/worktrees/prefix/ID-slug. Details: docs/loop.md and /merge-task.
- Name items ID-short-slug everywhere, never bare IDs. Prefixes: A app, Loop loop/agents, D docs, T non-AI tooling (L retired). Steps A1a; fix rounds -r1, -r2, -r3. A director runs `tools/item-id.ps1 next` for a number when you ask for the sub-chat; an old-era item is written `E0:<name>`. See docs/loop.md.
- Product code follows .claude/rules/coding.md; Codex reads docs/coding.md, which points there.
- Visible design changes are lab-first; user approves the lab before implementation.
- Never type into or stop the installed copy (%LOCALAPPDATA%/Programs/AntiNotepad, real data). Upgrade only on request with tools/install.ps1; dev uses tools/dev.ps1 or tools/dev.sh (docs/dev-loop.md).
- Tests include small --selftest capability checks and a separate headless xUnit project for input journeys (what each kind covers and how to add a journey: docs/testing.md). Prefer first-party libraries; add maintained, documented dependencies only for a concrete need.
- Update .coord/STATUS.md at dispatch, milestone and completion; keep it minimal and link details.

## Roles and startup
- Codex implements; when, roles and launch: docs/agents.md ("When Codex runs"); pstack precedence: docs/pstack.md. Codex checks run offline only.
- One chat per item: it does Findings, Plan, Approve, build, check and hand test, and the user answers it; Codex runs in it. It starts a child chat only on the user's explicit word, including yes to a split-or-linear offer or a qualifying sub chat recommendation (docs/loop.md "One chat per item"); every chat it starts uses .coord/templates/subchat.md. A second chat only if it sat idle over an hour with a large context, or on the user's word.
- Umbrellas may start children on the user's go (tree, depth and reporting: docs/loop.md; the parent prints `DISPATCHED: <ID-slug> ready`): add parent and child rows (Scope starts `Child of <ID>:`; an `&nbsp;&nbsp;` indent on the item cell is allowed), track queue/order/landed in `.coord/tasks/<umbrella>-board.md`, rebase children when ready, merge into the parent. Crosstalk only for coordination, a parent-requested major result or the user's request; no acks or progress FYIs. Print `READY: <ID-slug>. Go to <chat> and run /merge-task <ID-slug>` (or `/review-task` here) at review/merge ready.
- Masters are area directors: write the Request, start the item chat, own STATUS (except an item's own row) and alone merge to dev/main. The item chat owns the item's phases, briefs/checks Codex and commits on its branch; Codex cannot write to .git. Only directors merge; never offer a merge as a button or yes/no: say READY and give the typed /merge-task command.
- Start/resume: .coord/STATUS.md, docs/loop.md, then /roadmap (http://localhost:47811). Phase steps: skill files named by docs/loop.md; build/install: docs/dev-loop.md; terms: docs/glossary.md; locked choices: docs/decisions.md. Habit guide (steps, slash commands, blocked hooks): docs/playbook.md.
- Product folders and what each may use: docs/architecture.md ("Areas today"); features: docs/feature-register.md; show speed rule: docs/speed-baseline.md.
- Each worktree has its own slot dev copy for side-by-side hand tests (docs/dev-loop.md).
