# Loop27-one-ready-check: one ready check prints READY and names the chat to type in

Item card (`docs/loop.md`).

Tier: Medium · tools and loop skills (no product code)
State: accepted
Branch: created at Approve (`approve.ps1`)
Overrides: none
Director: Loop Hub 5 local_ab8dc5f2-7905-4613-990f-8f8cb1ff8abd

## Request
User, 2026-11-28 (to Loop Hub 5): "the one thing that bugs me is the chaotic dance between chats and review-task and merge-task. It's never consistent. sometimes it will say okay merge is ready --> goes to merge --> no pls review first or no pls do oen more thing and then you do that extra step and try to merge again and sometimes it works after or sometimes theres one more thing missing etc." Then: "not to mention its never clear which chat i should run it in". Then: "Yes, start it".
- **Goal:** READY means one mechanical check passed, the same check the director runs at `/merge-task`, and the READY line always names and links the one chat to type the merge in.
- **Seen today:** T23-ci-gate-warn failed `/merge-task` twice (no `## Check`, then no `## Hand test`); Loop24-loop-check-fixes said READY but had skipped the Medium-tier Codex review, which preflight does not test; READY lines are hand-written and only sometimes name the chat.
- **Shape to weigh in Findings:**
  - One ready check (extend `merge-preflight.ps1 -Check` from Loop24, or a wrapper) that tests everything the director looks at: card sections filled (Request, Plan, Approve, Check with `Verdict: accepted`, Hand test), `State: accepted`, tier gates done (Codex review report for Medium and High, design review for High), gate report at the branch tip and clean tree, a STATUS row, branch not behind its base.
  - The check prints the READY line itself, in the command format (what it does, the command alone in a code block, the chat named and linked). The chat comes from the card's Parent (subchat template) or the director for the item's prefix.
  - `/review-task` step 6 and `/merge-task` step 1 both call that one check; the director adds no other requirement at merge time.
  - `Loop15-preflight-stale-head` (preflight failing on "stale Head") may be the same root; check and fold in or close it, telling Loop Hub 5.
- **Must not change:** the merge stays the director's on the user's typed `/merge-task`; never a button; locked list (phase cards, status line, output style, ID rules, item card, STATUS and roadmap, Approve, `/merge-task`). Checks warn by default; the ready check may refuse to print READY, which blocks nothing else.
- **Sequencing:** Findings and Plan now; build only after Loop24-loop-check-fixes is merged (it changes `merge-preflight.ps1` and `loop-common.ps1`).
- **Constraints:** Codex builds scripts with `-SelfTest`, offline; every Codex brief names its work folder (Loop24 r2 ran in the main checkout by mistake).

## Findings
- **Kind and why:** process plus tools; READY is hand-judged, so each merge finds a new missing item.
- **Why it ping-pongs (read from `tools/merge-preflight.ps1`, `/review-task`, `/merge-task`):**
  - Preflight tests: card sections Request, Plan, Approve, Check, Hand test filled; no open `ask the user`; clean checkout; caught up with dev; no merge commits; newest gate PASS at the tip; per-commit builds and `--selftest`.
  - Preflight does not test what the director also looks at: `State: accepted` and `- Verdict: accepted.` in `## Check`; the STATUS row state; the Codex review report for Medium and High and the design review for High (Loop24 said READY without its review); the tidy-up (no `fixup!` commits, subjects start `<ID-slug>:`); `.coord/` files outside the item's own.
  - `/review-task` step 6 ends "tell the director it is ready to merge": prose, no check run, no chat named. `/merge-task` step 1 runs preflight, so each gap surfaces there, one throw at a time (it stops at the first).
  - Chat to type in: nothing in the repo records the director's chat. `Parent:` lives only in the dispatch prompt (`.coord/templates/subchat.md`), not on the card, and chat ids are per session, so the READY line cannot link it today.
- **Loop24 dependency (read on its branch, not merged):** moves `Test-UnfilledSection` into `loop-common.ps1`, adds `Get-CardSectionProblems` (returns every section problem, not just the first) and `merge-preflight -Check` (WARN lines, exit 0, reads the card on disk). Loop27 builds on both; same files, so build waits for the Loop24 merge.
- **Loop15-preflight-stale-head (corrected after Codex run 2):** already merged to dev before this card; the dirty-Head message and the clean-tree-before-gate lines are in dev. Nothing to fold or close. Original note, now void: same root, not a separate fix. Its Plan (commit card and reports before the gate; a `-dirty` Head gets its own message) belongs to the ready check. Its row is not built; fold it in here (text rule in `/review-task` steps 2 and 6, one message in preflight) and close the row at merge. Tell Loop Hub 5.
- **Source:** own read of the scripts and skills; Loop24 branch diff; no Codex scout (under the 5-file floor in house rules).

## Plan
- **Shape (one check, one engine):** keep `tools/merge-preflight.ps1` as the only check. Add a `-Ready` switch. `-Ready` runs every item-side check from the item's own worktree (no "run from the main checkout" and no "base checkout on dev" tests, which only the director's merge needs) and, on PASS, prints the READY block. The director's plain run executes the same functions plus those two main-checkout tests. No second script, no wrapper.
- **New checks (added to the shared body, so the director's run fails on them too):**
  1. Card `State: accepted` and a `Verdict: accepted` line in `## Check`.
  2. STATUS row for the item is `accepted` or `hand-tested`, read from the main checkout's `.coord/STATUS.md` (the common-dir root; STATUS never lives on item branches). The item chat sets its own row to `accepted` there before running `-Ready`.
  3. Medium or High: newest round's `.coord/reports/<round>.review.md` exists; its `VERDICT` is printed; High also needs the design review report named by `.claude/agents/design-reviewer.md`. Missing report fails; a `rework` verdict with no later round fails.
  4. Tidy-up: no `fixup!` or `squash!` commits; every subject starts `<ID-slug>:`.
  5. Changed files are only the card's Files plus the item's own `.coord/tasks` and `.coord/reports` (the merge-task step 2 test, so the director need not do it by hand).
  6. (dropped: Loop15 already shipped the dirty-Head message and the `/review-task` clean-tree lines.)
  7. `Get-CardSectionProblems` from Loop24 reports all section problems at once, so a failing run lists every gap in one go (Loop24 returned one throw at a time in the merge path; use the full list here).
- **Failure output:** `READY: no` then every failing check, one per line, each with what to do. Never prints READY with a gap. Blocks nothing else (no hook, no gate change).
- **READY block (printed by the check, copied verbatim by the item chat):** one line what it does, the command alone in a fenced block, then the chat to type it in, named and linked `[title](#local_<id>)`.
- **Which chat:** new card field `Director: <chat title> <local_id>`, written by the director in the Request (add to `.coord/templates/item.md`; `Parent:` accepted as a fallback name). Without it the check warns and prints the title from a prefix table in `loop-common.ps1` (Loop, T, L: Loop Hub 5; A, D: Master 8; roadmap: Roadmap Hub 2) with "ask Parent for the link", so READY never goes out unnamed.
- **Text changes:** `/review-task` step 6 ends: run `pwsh -NoProfile -File tools/merge-preflight.ps1 -Task <ID-slug> -Ready`, paste its output as the READY line, say nothing else is needed; `docs/loop.md` merge line gets one sentence: READY means this check passed and the director adds no other requirement. `/merge-task` is on the locked list and keeps its text (step 1 already runs preflight).
- **Files:** `tools/merge-preflight.ps1`, `tools/loop-common.ps1`, `tools/loop-common.selftest.ps1`, `.claude/skills/review-task/SKILL.md`, `.coord/templates/item.md`, `docs/loop.md`.
- **Must not change:** the merge stays the director's on a typed command; no button; locked list untouched; gate behavior; per-commit build logic.
- **Test plan:** `-SelfTest` cases on a throwaway repo (not pushed): a complete card passes and prints the READY block with the chat link; each of checks 1 to 6 fails alone with its own line; two gaps list both; missing `Director:` warns and prints the table title. Then run `-Ready` on Loop24's branch after its merge (should state its Codex review rework verdict) and the gate.
- **Gates:** `tools/gate.ps1`, `loop-lint.ps1`, selftests. Codex builds offline in `.claude/worktrees/chore/Loop27-one-ready-check` (named in the brief).
- **Cost:** `-Ready` runs the per-commit builds like the director's run (minutes on a big item); that is the price of "same check". `-SkipBuilds` stays for local tries but then the READY block says "builds skipped" and the director's run still builds.
- **Expected time:** about 40 minutes after Loop24 merges (Codex build about 20).
- **Needs from you:** Approve; and Loop24 merged first.

## Approve
- User approved the plan as written, 2026-11-28 ("Approve plan"). Loop24-loop-check-fixes merged to dev (3579db5), so the build may start.
- User re-approved the corrected plan, 2026-11-28 ("Approve, relaunch").

## Files
Only these files may change (exact paths; `tools/gate.ps1` reads this list).
- `tools/merge-preflight.ps1`
- `tools/loop-common.ps1`
- `tools/loop-common.selftest.ps1`
- `.claude/skills/review-task/SKILL.md`
- `.coord/templates/item.md`
- `docs/loop.md`

## Contracts
- None (loop tools and text; no product code).

## For Codex
Role: terra, a few scripts and one skill text that need reasoning across files. Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop27-one-ready-check` (branch `chore/Loop27-one-ready-check`, already checked out): run and edit only there, never in the main checkout. Never switch, merge or commit. Read `AGENTS.md`, then the Files; re-read before editing.
- Build exactly the Plan's "After" (Shape, New checks 1 to 7, Failure output, READY block, Which chat, Text changes) for the Files above; no drive-by changes. Loop24 is on dev: `Get-CardSectionProblems` and `Test-UnfilledSection` are in `tools/loop-common.ps1`; reuse them. If the Findings are wrong, stop and report that.
- `-Ready` runs from the item's worktree; the director's plain run keeps the main-checkout tests. One shared check body, no second script. Checks warn by default except that `-Ready` refuses to print READY on any failure.
- Extend `-SelfTest` with the Test plan cases on a throwaway repo under the temp folder (never pushed). Find the design review report name in `.claude/agents/design-reviewer.md`.
- `/merge-task` text stays unchanged (locked). Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or this card. Offline checks only (no ports, servers, browser).
- **Corrections after Codex run 2 (item chat, 2026-11-28; plan fix, user to re-approve):** check 2 reads STATUS from the main checkout, not the branch; check 6 and every Loop15 item are dropped (already on dev). Everything else in the Plan stands.
- **Clarifications after Codex run 1 (item chat, 2026-11-28; no scope change):** (1) Leave `Test-GateHead` and the gate-Head rule exactly as they are; only the `-dirty` Head message changes (New check 6). The plan never asked for Head to equal the tip. (2) The design reviewer writes no report file. Check 3 for High therefore reads the design review from `## Check`: a line starting `- Design review` (or `Design review:`) containing `accept` or `accept-with-followup`; `rework` or a missing line fails. The Codex review check stays as planned (`.coord/reports/<round>.review.md`). Update `/review-task` step 3 with one line telling the item chat to record that `## Check` line.
- **Clarifications after Codex run 3 (item chat, 2026-11-28; no scope change):** keep the existing clean-checkout test exactly as it is (tracked files only, STATUS and settings drift allowed); the Plan adds no new tree rule, and "clean tree" in the Findings means that existing test. Do not stop for wording differences between the Findings and the code. Stop only when a Plan step cannot be built as written; otherwise build, and list any difference under "Plan deviations" in the report. Start editing now.
- Done means: `pwsh -NoProfile -File tools/merge-preflight.ps1 -SelfTest` prints PASS with the new cases; `tools/loop-common.selftest.ps1` passes; `loop-lint.ps1` passes; `pwsh -NoProfile -File tools/gate.ps1 -Task Loop27-one-ready-check -Offline` passes.

Report `.coord/reports/Loop27-one-ready-check.md`, short: 1 Summary; 2 Change list (`file:lines | what | Plan line`); 3 Behavior changes; 4 Out-of-scope files; 5 Plan deviations; 6 Contracts; 7 Lens review; 8 Checks run; 9 Hand checks for the user.

## Check
Item chat review (2026-11-28), read the full diff; Codex checks were offline:
- Gate PASS (offline, run in the worktree); `merge-preflight.ps1 -SelfTest`, `loop-common.selftest.ps1`, `loop-lint.ps1` PASS (card-size WARN only).
- Within plan after three Codex stops that corrected the Plan (Loop15 already on dev; STATUS read from the main checkout; design review read from this `## Check`): `-Ready` and the director's plain run share one check body; `/merge-task` text untouched; Files respected.
- One manager fix: restored the plain run's "NEXT: move the row to the archive" line that the build dropped.
- Codex review (reviewer, `.coord/reports/Loop27-one-ready-check.review.md`): VERDICT rework, two proven findings (umbrella commit-prefix check; title-only Director became a bogus link). Fixed in round r2 (`.coord/reports/Loop27-one-ready-check-r2.md`), regression cases added, self-tests and gate PASS.
- Round r2 review (`.coord/reports/Loop27-one-ready-check-r2.review.md`): VERDICT accept, both findings fixed, no new bug. The new ready check itself caught the missing r2 review before READY.
- Tidy-up: history folded into card and tools commits; every subject starts `Loop27-one-ready-check:`.
- Misses: none new; the Plan's wrong assumptions (Loop15 merged, STATUS location, design review report) were caught by Codex stopping, cause `plan`, lesson: read the base's archive and STATUS rules before listing a Plan.
- Noticed: none.
- Verdict: accepted.

## Hand test
None needed (not visible; loop tools).
