# Dev loop (per item)

Who does what, and what each phase leaves behind. Start/resume: .coord/STATUS.md; roadmap: /roadmap (http://localhost:47811).

Every item has one **item card**, `.coord/tasks/<ID-slug>.md` (from `.coord/templates/item.md`) that grows phase by phase.

**Loop version: v6.0.0** (LP<vX.Y.Z> in director names). Bump rules: `docs/loop-sessions.md` § Loop version.

**One chat per item.** The director writes the Request, starts the item chat (trusted main checkout, `use_worktree: false`) and steps back; that chat runs Findings through Hand test and the user answers it. The director merges.

## Phases
`Request → Findings → Plan → Approve → Build → Check → Hand test → Merge`

| # | Phase | Who | Leaves on the card | STATUS state |
|---|---|---|---|---|
| 1 | **Request**: the user's words, verbatim; starts the item chat | director | `## Request` | `request` |
| 2 | **Findings**: why, where it lands, what it does **now** with evidence; bugs need a reproduction | item chat: own scout (Low), read-only Codex audit in the same chat (Medium, High) | `## Findings`, audit report | `findings` |
| 3 | **Plan**: **after** against "now", scope questions, test plan (code and UI), gates and what each catches, Files, tier | item chat | `## Plan` | `plan ready` |
| 4 | **Approve**: the user answers "Approve?" in the item chat; it runs `tools/approve.ps1` (branch and worktree) | user | `## Approve` (verbatim) | `approved` / `dropped` |
| 5 | **Build**: Codex implements; Codex spawns `lens_reviewer` before reporting | item chat runs Codex | code on `<prefix>/<ID-slug>`, report | `building` / `rework rN` |
| 6 | **Check**: planned gates, then the bounds check (request vs plan vs done) | item chat (`/review-task`) | `## Check` | `checking` / `accepted` / `ask-user` |
| 7 | **Hand test**: the chat opens its build; the user runs the UI checks | user, item chat | `## Hand test` (verbatim) | `hand test` / `hand-tested` |
| 8 | **Merge**: commit review, rebase onto dev, `--no-ff` merge commit with STATUS edits, gate on dev, push, clean up | director (`/merge-task`) | merge commit on dev | `done` |

The Approve cap is 3 active items (building, rework, checking, or a running Codex); 6 waiting on the user warns. Only the user may allow a one-off `-Cap` bypass. `paused` (after Approve): a started item set aside; branch, worktree and card stay; not counted in the cap.

## Tiers
Set by the item chat in Findings; when unsure pick the higher. Raising it: tell the user at once what changes, why, the extra cost.
| Tier | Touches | Findings | Default gates |
|---|---|---|---|
| Low | UI text, theme tokens, docs/tools, Calc rules with selftests, moves | own scout | gate; hand test if visible |
| Medium | Editor features, Settings sections, a new setting or shared state, any bug without a proven cause | Codex audit | gate + separate Codex review (lean rule 9); hand test if visible |
| High | `Store`/`NotesSession`/notes folder, startup and quit, `Platform/` window styles and taskbar, timers, save paths, memory | Codex audit | gate + Codex review + design review; hand test always |

## Status card
Every reply about an item opens with the status line and phase bar: `.claude/output-styles/antinotepad.md`.

## Rules
- Every bug fixed adds a `CONTRACTS` row.
- Split-or-linear is offered once at Plan; children start only on the user's yes; a second chat only if the first sat idle over an hour with a large context, or on the user's word (`docs/loop-sessions.md` § Split or linear).
- **Umbrellas:** on the user's go, follow `docs/loop-sessions.md` § Umbrellas.
- Codex runs are background runs in the item chat; the director never launches Codex. Item chat titles: `docs/loop-sessions.md` § Item chat titles.

- **One asker:** the user answers the item chat; the director asks only about merges, releases, rule changes and cross-item matters (`docs/loop-sessions.md` § One asker).
- **STATUS:** the item chat edits only its own row in the main checkout's `.coord/STATUS.md` (absolute path), never other rows; branches never edit it. The director edits Now and finished moves.
- Move `main` only on the user's go (`dev-loop.md`, "Release"). Design changes are lab-first (`AGENTS.md`).
- **Side tasks** (`T`): fast lane; `Loop` and `D` items keep a short card and a branch (`docs/loop-sessions.md` § Side tasks).
- **Who builds:** Codex (`docs/agents.md`, `docs/pstack.md`, `docs/loop-sessions.md` § Who builds); the item chat may write docs-only text itself and says so in the report.
- **Overrides:** name the rule once; on the user's go proceed and log it in `.coord/lessons.md`.
- **Proposals** go into `.coord/pending.md` at once as unnumbered rows; Approve moves the row to STATUS, Merge to `.coord/status-archive.md`.
- **Merging:** READY means the item-side preflight passed; the director adds no other item-side requirement. Only directors merge, deepest child first, then umbrella into dev. Never offer a merge, release or main move as a button or yes/no. Say READY and give the exact `/merge-task <ID-slug>` to type; a click or yes is not the go. Any command the user must type: one line saying what it does, alone in a fenced code block, with the chat linked as `[title](#local_<id>)`.
- Loop rules change only when `.coord/lessons.md` shows the same miss twice or the user asks.
- **Hot-file budgets** (`tools/loop-lint.ps1` warns): STATUS 8 KB, this file 8 KB, lessons 3 KB, cards 4 KB; history goes to `-archive.md` files.

## Lean rules
Priority when goals clash: right first time, fewer user messages, less Claude usage, bigger Codex share. Card format: `.coord/templates/item.md`.
1. **Ticket:** Claude drafts it from the user's words, marks each guess, plays it back in at most 5 lines; the user corrects or approves.
2. **Two yeses:** the reply to the playback also approves the read-only Findings run (model, effort shown). The Approve yes covers every Run-table run, up to 2 fix runs and the review; no Codex run starts until the user has seen its brief's Steps table in the launch preview; record that OK quoting this yes; do not re-ask. Another model or effort, or work outside the Plan, needs a new yes except as specified in the Step-up rule.
3. **Before build:** failure rules (bullets of the major failure points; self-review fixes any that still happens, up to 2 majors; a very small fix only after a one-line Codex text update), scenarios shown failing first, one test through the real entry point that checks what the user would see, a step with "done when" per Plan line. The Plan is no bigger than the Request; extras go to `.coord/pending.md`.
4-6. Review scope, stop and re-plan: [stop rules](stop-rules.md).
7. Briefs ask only for offline sandbox work: no bash, ports, git or browser.
8. A second item chat starts only under One chat per item.
9. The separate review stays until two trials (a loop item, then a UI item) each pass (rule 10) and find no major the self-review missed; High keeps the design review.
10. Trial pass: 0 misses from plan or sandbox; at most 3 build or fix runs; 1 review plus at most 1 re-review; at most 6 typed messages; UI trial 0 hand-test fails. Record Claude units and Codex tokens per item across all runs, including redos. On a fail: stop, record the number and cause in `.coord/lessons.md`, re-plan that rule with the user, start no new loop items until it passes.

## Step-up rule
After a failed gate, a major review finding (rule 6), or a failed hand test, Claude first records the cause using `.coord/lessons.md` codes and cites the evidence. For code or test causes, a fresh fix run starts at Terra High; show its High preview and record the standing Approve yes as its OK, without asking again. For plan, judgment or conflict, Claude fixes the card and the fix stays medium. For environment causes, run once more at the same effort (a new run; the wrapper resumes only usage-limit stops), then treat another failure as code. A usage limit never counts. If unsure, treat the cause as code. Stop and re-plan under the [stop rules](stop-rules.md). Sol and xhigh are on request only. Review at High only for High-tier items, re-checking a High fix, or a diff touching saved notes or settings.

## IDs and numbering
| Prefix | Covers | Example |
|---|---|---|
| `A` | App: product code and behavior, refactors and splits | `A1-list-commands` |
| `Loop` | The dev loop and agent processes | `Loop1-process-v3` |
| `D` | Documentation: comments, wiki, `.md` management | `D1-ui-region-names` |
| `T` | Tooling and process that is not AI | `T1-<slug>` |
| `L` | Level 4/5 loop automation | `L6-lv4-docs-diet` |
- An item fitting several prefixes takes the one it affects most. Always write `<ID>-<slug>`, never a bare ID.
- Item IDs cannot end in `-r<N>`; that ending is reserved for rounds.
- A number is given only on the user's confirmation of an idea and scope; until then it is an unnumbered `idea: <slug>` row.
- One ID = one idea; steps are lettered (`A1a-<slug>`), each with its own card, branch and commit; over about 8 steps: split. Rework rounds add `-r<N>`. Numbers are never reused within an era (`docs/decisions.md`); slugs are lowercase.

## Branches and triggers
One `<prefix>/<ID-slug>` per item, made at Approve, in a worktree. Tidy buildable commits plus one `--no-ff` merge commit per item (.claude/skills/merge-task/branches.md).
- `/next-task` (Request: director; Findings to Build: item chat), `/review-task <ID-slug>` (Check; item chat), `/merge-task <ID-slug>` (Merge; director). The user answers at Approve, reports the hand test, then types `/merge-task <ID-slug>` in the director chat.
- The item chat launches Codex and runs `/review-task` on exit (`docs/loop-sessions.md` § Item chat after Build); never launch during review; a rework round launches only from its own brief.
- Any time: `pwsh -NoProfile -File tools/gate.ps1 -Task <ID-slug>`; CI (manual): Actions `gate`.

## Where the detail lives
See `docs/loop-sessions.md` for the file map.
