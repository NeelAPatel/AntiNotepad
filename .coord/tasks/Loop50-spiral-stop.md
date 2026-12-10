# Loop50-spiral-stop: reviews judge only the card's criteria, then stop

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · loop scripts and rules
State: accepted
Branch: `chore/Loop50-spiral-stop` in `.claude/worktrees/chore/Loop50-spiral-stop` (created at Approve)
Overrides: none
Director: Loop Hub 8 local_bbeeb7d1-c673-4074-82ea-dfeb2de1c2be

## Children
None.

## Request
Drafted by the Hub from the user's north star (2026-12-09); terms from `.coord/research/north-star-reframe-2026-12-09.md` (evaluator loop with a stop rule, acceptance criteria as examples, jidoka, RFI, poka-yoke). This is the lean plan's "lean-checks" item (step 6) with the reframe's scope guard added.
- **Your words:** "hopefully self maintains and fixes itself until Merge (with room for big unexpected decisions to be discussed) without spending many many turns with review -> fix... which popped up another issue to review --> fix those... which props up another issue etc until completion." (2026-12-09)
- **Change:** (1) every "Done when" line is written so Codex can check it; (2) review findings count only if they break a card criterion, a failure rule, act without the user or lose data; anything else goes to `.coord/pending.md` as a new row, not a fix; (3) a written stop definition (user, 2026-12-10: "doesnt HAVE to be 2 fixes, this was a stale decision i made in the past and im open to keeping or refining. Overall a better definition of overall when to stop is a good idea for Loop50"): when the run stops, re-plans or asks; the "2 fixes" count is open, not a given; (4) a written RFI threshold: which surprises pull the user in, and the rest the build decides; (5) the lean-checks refusals: approve refuses empty ticket fields, a Plan line without a step, or no Run table; preview refuses sandbox-impossible briefs; files-overlap fix. · **Keep:** High tier keeps a fresh separate review.
- **Never:** a review finding outside the card's criteria starts a fix round; the stop limit raised by a chat (only the user).
- **You will see:** an item reaches READY within the written stop definition; extra findings show up as pending rows; you get pinged only for RFI-level decisions.
- **Not in this item:** Loop51's launch drift check; sets and parts (parked).
- **Sharpened** (user, 2026-12-10: "Yes, run Findings"): replay the Loop44, 46, 47, 49 reviews and say why each extra round happened; propose stop/re-plan/ask rules from that, no fixed count assumed (include: must the first review report every major, what may a re-review raise); script only refusals a past miss proves and today's rules don't cover. Replay settles what it can; preferences go to the user.

## Findings
- **Kind and why:** process; review → fix → review is the costliest symptom (Loop44b-2: 4 rework verdicts; Loop46 and Loop47: 3 each).
- **Root (verified):** `tools/merge-preflight.ps1:298-300` refuses READY unless the last review says accept, so a rework exits only by another round or the user; no written stop has an exit.
- **Replay** (`.coord/reports/Loop50-spiral-stop-audit.md`): Loop44b-2 rounds 2-4 all hit one part (stop-record recovery), one fault made by a fix; Loop47 majors went 4 → 2 → 2, with the user asked each round; Loop49 1 plan-caused rework. Loop46 findings and Loop47's first report are lost.
- **Classes seen twice:** failure paths and real inputs untested; Plan misses a behavior or contradicts a caller; rules drift across files; sandbox assumptions.
- **Refusals with a real failing case:** Plan line without a step (Loop44b-2 takeover); sandbox-impossible brief (Loop44b-2 Git Bash, Loop49 `.claude/`); overlap counting a merged worktree. **No case:** empty ticket field, missing Run table.
- **Fixed cap alone:** stops Loop44b-2 and Loop47 with real faults open; savings unproven.
- **Measure:** rounds per item are not comparable before/after (mixed kinds, lost records); Loop44z is not a review baseline.
- **Source:** Codex Findings (Terra low, then Terra medium), checked by Claude.

## Plan
- **Decided** (user, 2026-12-10: "Adopt it"), stop definition: (1) first review lists every in-scope major; re-review checks only those fixes and what they changed; (2) off-card findings become pending rows; only data loss, acting without the user or a safety break may start a fix; (3) a plan-caused major: Claude fixes the card first, not counted as a fix round; (4) same part with majors two rounds in a row, or open majors not shrinking: stop fixing, re-plan with a failing scenario for that part; (5) 3rd rework verdict pulls the user in; only the user raises it; (6) new READY path "accept with limits", only with the user's recorded yes (ready-check change).
- **Decided** (user, 2026-12-10: "Plan now"): no baseline or Trial A first; Loop46, 47, 49 are the written "before"; Loop50 records per item: rework verdicts, fix runs, majors open at a stop, user decision stops, Claude % used.
- **Decided** (user, 2026-12-10: "Adopt it"), ask-the-user list: scope outside Files or Plan; a card-vs-rule conflict the card doesn't settle; data loss, the installed copy or acting for the user; a Never or You-will-see line broken; a model or effort outside the Run table beyond step-up; a look differing from the lab; the stop rule. The build decides the rest.
- **Full plan** (Current, After 1-8, Must not change, Failure rules, Scenarios S1-S6, Run table): `.coord/reports/Loop50-spiral-stop-plan.md`. Summary: stop rules and ask list in new `docs/stop-rules.md`; ready check accepts a "Limits accepted" line naming the round, its open findings and the user's words, then the Check reads accepted; preview refuses `-r4`+ without a bounded "Rounds raised" line, and build briefs whose Files name `.claude/`/`.codex/`/`.agents/`; approve refuses an After line no step cites; overlap skips merged worktrees with no uncommitted work; review: every major first, re-review checks fixes and what they touched, pending rows; every fix gets an `-rN` name; template: numbered After, observable Pass scenarios, Check counts.
- **Plan review** (Terra medium, 2026-12-10): rework, 6 majors and 1 minor, all plan wording, fixed by Claude in the plan (stop rule 3): re-review scope, numbered After format, git tests run by the item chat, overlap needs a clean worktree, bounded raise and limits lines (text cannot prove the speaker), limits handoff to an accepted Check, observable Pass scenarios. Report: `.coord/reports/Loop50-spiral-stop-plan.review.md`.
- **Run table:** plan review Terra medium (read-only, done); build Terra medium; fix (max 2) Terra high; review Terra medium (`reviewer`).
- **Decided** (user, 2026-12-10: "drop it"): the preview refuses by Files paths only; no text matching for a shell name (free text can't tell a requirement from a mention); the written briefs rule still forbids it.
- **Decided** (user, 2026-12-10: "Reserve and fix"), after the r2 re-review tripped the stop rule (round names, two rounds in a row): item IDs may not end in `-r<N>` (reserved for rounds); approve refuses them; the preview drops its section-heading guess. Fix run 2 (r3), then one re-review.
- **Pstack in the loop:** `/pstack:tdd` (scenarios fail first), `/pstack:blast-radius` (each script's callers and safety fact, proven by its selftest), `/pstack:principle-prove-it-works` (real entry points), `/pstack:correct` (each refusal on a real past miss).

## Files
Codex:
- `tools/merge-preflight.ps1`
- `tools/approve.ps1`
- `tools/files-overlap.ps1`
- `.coord/tools/codex-preview.ps1`
- `docs/stop-rules.md`
- `docs/loop.md`
- `docs/loop-sessions.md`
- `docs/agents.md`
- `.coord/templates/item.md`
- `.coord/templates/review.md`
Claude before launch (sandbox cannot write `.claude/` or `.agents/`):
- `.agents/skills/lens-review/SKILL.md`
- `.claude/skills/review-task/phases.md`
- `.claude/skills/review-task/SKILL.md`
- `.claude/output-styles/antinotepad.md`

## Contracts
None (loop-only).

## Approve
User, 2026-12-10: "Approve" (covers the Run table: build Terra medium, up to 2 fix runs Terra high, review Terra medium).

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 3, 3.a, 4.a, 4.b, 7: new `docs/stop-rules.md`; `docs/loop.md` lean rules 4-6 and the step-up stop sentence become links; `docs/agents.md`, `docs/loop-sessions.md` wording | `rg -n "After 2 fix rounds" docs` finds nothing; `docs/loop.md` is smaller than on dev |
| 1 | A | 2 | terra:medium | After 1.a, 1.b, 2, 8: `.coord/templates/review.md`, `.coord/templates/item.md` (lens-review is Claude's, done) | the item template's own example passes the step 5 parser test |
| 1 | A | 3 | terra:medium | After 4: limits line in `tools/merge-preflight.ps1` plus its SelfTest cases (S1) | S1 cases written; preflight parses with no error (item chat runs S1) |
| 1 | A | 4 | terra:medium | After 3, 3.a, 6: `-r4` guard and the `.claude/`/`.codex/`/`.agents/` Files-path refusal in `.coord/tools/codex-preview.ps1`, skipping list items under the `Claude before launch` line (S2, S4, S6) | `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 -SelfTest` prints PASS with S2, S4, S6 cases |
| 1 | A | 5 | terra:medium | After 5, 5.a: After-to-Steps check in `tools/approve.ps1` as a git-free function with parser tests (S3); merged-and-clean skip in `tools/files-overlap.ps1` plus SelfTest cases (S5) | parser test on the S3 card prints the missing After line; S5 cases written (item chat runs S3 real run and S5) |

## For Codex
Role: terra (`docs/agents.md`), because it changes loop scripts and docs (Medium). The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, `.coord/reports/Loop50-spiral-stop-plan.md` (the full plan: build exactly its After lines), then the Files; re-read before editing.
- Files: only the Codex list above. `.claude/` and `.agents/` are Claude's; never edit `codex-run.sh`. If the Findings or plan are wrong, stop and report.
- Git: read-only git that scripts run (gate, preview SelfTest) is fine; you cannot write `.git` or make temp git repos, so write the S1, S3 (real run) and S5 cases but do not run them; run S2, S4, S6 and the S3 parser test. If a SelfTest needs a git write, say so and leave it for the item chat. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task Loop50-spiral-stop -Offline` (loop-only may show SKIP).
- Never launch or kill AntiNotepad, never edit `.coord/STATUS.md` or this card. Offline only (no bash, ports, servers, git writes, browser).
- Done means: each Steps Pass scenario; every failure rule in the plan holds; gate passes.
- Build run 2 left a partial `.coord/tools/codex-preview.ps1` diff: keep or redo it, and fix its three known gaps (report section 6): the guard must not run in `check`/resume for an unchanged OK'd brief; remove any text matching for a shell name (dropped, user 2026-12-10); a round brief must not dodge the round guard by being inferred read-only.
- Order: write the scenario cases first, build, run what you may, run the lens review once, fix proven majors, rerun, report. Post [STEP n START] and [STEP n DONE]. Stop and hand back if the gate still fails after a fix, a change outside Files is needed, or a third major fix is needed.

Report `.coord/reports/Loop50-spiral-stop.md`, short: 1 Summary; 2 Change list (`file:lines | what | After line`); 3 Behavior changes; 4 Out-of-scope files; 5 Plan deviations; 6 Lens review; 7 Checks run and the ones left for the item chat; 8 Hand checks.

## Check
- Verdict: accepted (limits accepted: Loop50-spiral-stop-r3).
- Limits accepted (user, 2026-12-10, Loop50-spiral-stop-r3): "Accept, card rX.Y.Z"; findings: 1
- Gate: full gate PASS on build, r2 and r3 (app build 0 warnings, SELFTEST PASS, Scope, LoopLint). Self-tests PASS: merge-preflight (S1), files-overlap (S5), codex-preview (S2, S4, S6), approve parser; S3 real run in a scratch clone: dev approve passes a Loop44b-2-shaped card, branch refuses the uncited takeover line, passes once cited.
- Reviews (Terra medium): review rework (3 majors: limits numbers, item named -r4, plan-cause triage wording); r2 re-review rework (1 major: heading guess, same part, stop rule fired, user "Reserve and fix"); r3 re-review rework (1 major: old "-review-r2" brief names refused; 3rd rework verdict, user "Accept, card rX.Y.Z"). Pending rows filed: wiki-plan-route, rxyz-round-names.
- Bounds: within plan, plus two user decisions (drop the shell-name text refusal; reserve -rN endings).
- Counts: rework verdicts 3; fix runs 2 (Terra high); build runs 4 (3 stopped on plan or card faults, not fix rounds); majors open at stop 1 (accepted); user decision stops 13; Claude 5-hour left 68% at start, 30% at end; weekly left 24% at start, 19% at end.
- Misses: Build run 1 | plan | Codex | Plan review | brief banned all git, and `.agents/` is read-only to the sandbox (3rd protected-folder miss).
- Misses: Build run 2 | plan | gate | Claude before launch | Files not in the gate's list-item format; check the card against the gate before Approve.
- Misses: Build run 3 | plan | Codex | Claude | a fix-wording line contradicted the plan (shell-name text match vs this card passing).
- Misses: Review | code | codex-review | selftest | limits numbers unchecked; item ID ending -r4 read as a round.
- Misses: r2, r3 re-reviews | code | codex-review | Plan | round names were ambiguous ("-rN" as item or round); naming fix is its own item.

## Hand test
Not visible (loop-only): none needed.
