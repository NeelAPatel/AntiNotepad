# Loop28-main-checkout-start: make repeat loop mistakes impossible, starting with chats started in a worktree

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · loop tools and hooks (no product code)
State: plan ready
Branch: created at Approve (`approve.ps1`)
Overrides: none
Director: Loop Hub 5 local_ab8dc5f2-7905-4613-990f-8f8cb1ff8abd

## Children
None.

## Request
User, 2026-11-30 (to Loop Hub 5): "maybe this skill can help?" (screenshot of `/pstack:correct`), then "yes start loop28 with pstack:correct".
- **Trigger:** the A40 manager started child chat A40d with `cwd` = its worktree; pstack did not load there (plugins load per project folder), `/pstack:poteto-mode` failed, the user lost a turn. The rule already exists (`docs/loop.md` line 9: start in the main checkout, `use_worktree: false`) but nothing enforces it and `.coord/templates/subchat.md` does not repeat it.
- **Approach:** `/pstack:correct`: fix each repeated mistake class at the highest level that works (structure, then a check whose message names the fix, then a test, docs last); prove each check fails on a real past mistake.
- **Scope:** first the wrong-folder chat start (candidate: the existing PreToolUse `start_session` hook `tools/poteto-gate.ps1 -Mode Brief` warns or refuses a `cwd` under `.claude/worktrees/`). Then the repeat classes in `.coord/lessons.md` and `.coord/lessons-archive.md` (seen at least twice), e.g. Codex brief without a work folder (Loop24 r2), Plan built on wrong base assumptions (Loop27, Loop23e), missing card sections at merge (T23, now covered by Loop27).
- **Must not change:** locked list (phase cards, status line, output style, ID rules, item card, STATUS and roadmap, Approve, `/merge-task`); checks warn by default and block only safe invariants; never edit `~/.claude/settings.json` without the user's yes.
- **Constraints:** Codex scouts the history and builds the checks (house rules: correct sweeps go to Codex); offline; every Codex brief names its work folder.

## Findings
Scout: read-only Codex `quick` (work folder = main checkout); full report in the shared notes folder (`Loop28-scout-report.md`). Tier Medium holds.

| Class | Cases (evidence) | Enforced today? |
|---|---|---|
| A wrong start folder | A40d 2026-11-30 (no pstack in worktree cwd); Loop24 r2 2026-11-28 (Codex run edited main checkout, no work folder) | no: `docs/loop.md` l.9 only; `poteto-gate.ps1 -Mode Brief` checks brief shape and same repo, not cwd; `subchat.md` silent |
| B plan on wrong base | Loop27 (assumed Loop15 unmerged, STATUS on branch, missing design file); Loop23e (misread `usage.tsv`, online probe); T1 r2 (wrong base in brief) | no: `loop-lint` checks links/budgets only |
| C empty sections reach Approve/merge | T23 (Check, Hand test; twice); A22 (same); Loop23 (Files, Children); A34 (no Files at Approve) | merge: yes (`-Ready`, Loop27). Approve: `approve.ps1` checks no Plan or Files |
| D READY too early | Loop24, Loop23d | covered by `-Ready` since Loop27; a hand-typed READY stays possible |
| E substantive plan errors | A53, A54, A4b (no reproduction, "now" unchecked) | judgment; no check can decide it |

Unknown: whether the real `start_session` hook JSON carries `cwd` or `use_worktree` (no fixture, log keeps verdicts only). The gate already hooks `start_session` in `~/.claude/settings.json`, so no settings edit is needed.

## Plan
Order = level picked; a higher level failed where noted.

| Class | Level and fix | Why not higher |
|---|---|---|
| A start | **L2 warn.** `poteto-gate.ps1 Brief`: if the effective cwd (`tool_input.cwd`, else `Hook.cwd`) is under `.claude/worktrees/`, warn "start the chat in <main checkout> with use_worktree: false; it works in its worktree by absolute path". Step 0: log the hook JSON key names once (names only) to learn the real fields; handle `use_worktree` if present. **L2 block** in `codex-run.sh`: a `workspace-write` run from the main checkout while the card has a worktree branch and `CODEX_WORKDIR` is unset exits 2 naming `CODEX_WORKDIR=<worktree>`. | L1: we cannot change the `start_session` tool or Claude's cwd default. Block only for Codex writes (safe: wrong target edits real files); chat start stays a warn. |
| B base | **L2 warn.** `approve.ps1` prints, for each ID-slug in Plan, its STATUS state and any Files path missing on the base ("Loop15-... is done"). | L1 impossible: needs a reader to compare plan to repo; only the listed facts are checkable. |
| C Approve | **L2 warn** in `approve.ps1`: Plan lacks Files, Test plan or Expected time. | A block would stop emergency approvals; merge side already blocks. |
| D, E | none new. D has `-Ready`; E stays docs (`docs/playbook.md`). | |

Proof (each fails on a real case before the fix, passes after): A: selftest fixture with a real temp `git worktree` and the A40d hook JSON shape → warn; Loop24 r2 command line (`CODEX_DRY=1`, no `CODEX_WORKDIR`, card with branch) → exit 2. B/C: run `approve.ps1 -Check` (dry mode, or add one) on the pre-merge Loop27 and A34 cards from git history → prints the Loop15 state and the missing Files.
Docs last: one line in `subchat.md` and a rule-to-enforcer table in `docs/loop.md` (net lines 0 within the 8 KB budget).
Files: tools/poteto-gate.ps1, tools/approve.ps1, .coord/tools/codex-run.sh, tools/loop-common.ps1 (shared helper), .coord/templates/subchat.md, docs/loop.md. No product code.
Test plan: `poteto-gate.ps1 -SelfTest`, `loop-common.selftest.ps1`, `tools/gate.ps1 -Offline`; the replays above, output pasted in the report. The new checks run on one command locally and in CI.
Expected time: Codex `terra` about 40 min, Claude check 15 min.

## Approve
