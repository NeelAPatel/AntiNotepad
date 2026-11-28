# Loop reflection (Loop Hub 5 side chat, read-only, 2026-11-25)

## Summary
1. The same few misses return: a **stale gate head**, a **missing Check or Hand test section at preflight**, an **untracked card copy** in the main checkout, and **number clashes**. Each is written down in a notes file; none is stopped by a check that runs before the mistake.
2. **Memory after compaction is the weakest link.** `tools/director-notes.ps1:20-21` falls back to the newest-written notes file, so directors got the wrong notes (10 of 10 compactions).
3. Items stall on **rework rounds** (A29 4, A34 4, A35 8, A23 4, A32 4) and on **Codex limits** (offline sandbox, 45-minute cap), not on the user.
4. What works: item card + Approve gate, gate/preflight, Codex-for-reading, lessons Scores, short director notes.
5. Top fix: make the notes hook right, give every item a STATUS row before the first turn, and run the card-section check before the item chat's final report.

Evidence rule: every claim names its file. Paths are under `.coord/` unless shown. "Research" files live in the worktree `.claude/worktrees/loop/loop-hub/.coord/research/` (not yet in the main checkout).

## 1. Repeat mistakes
| Miss | Times seen | Where written | Why it repeats |
|---|---|---|---|
| Preflight "stale Head" (item chat edits the card after the gate) | A2, A5, A7 (`lessons.md` 2026-11-06); A21, T16 (`lessons.md` 2026-11-17); T13, A14, Loop12 (Scores rows `lessons.md`) = 8+ | `lessons.md`; Loop15 fixed one `-dirty` case (`logs/Loop15-preflight-stale-head.quick.last.md`) | T5 and Loop15 each fixed one path; the cause (card edits after gate) is not a rule the item chat sees before it edits |
| Check / Hand test heading missing or misnamed at preflight | Loop10, T12, A13, T14, T16, A22, A24, Loop16 (`## Check (item chat, date)`) (`lessons.md` Misses and Scores) = 8 | `lessons.md`; `directors/loop-hub-4.md` "How the merge job actually goes" | Found only at Merge, the last step; nobody checks it at hand-test time |
| Untracked card copy in main blocks merge or approve | A21 merge (`lessons.md` 2026-11-17); Loop Hub 4, Loop Hub 5 and Master 8 notes each list it as a trap (`directors/*.md`) | `directors/`, `lessons.md` | Every director keeps their own copy of the warning; no one place |
| Director-notes hook shows wrong notes | 10 of 10 compactions (`research/handover-analysis.md` Q3) | Known trap in `directors/loop-hub-5.md`, `directors/master-8.md` | Fix waits for Loop22-handover-orchestrator, which the analysis says to shrink |
| Hand-over loss after compaction | Titles stopped changing in A35 item chat for 13 h; A35g, A35d, A35e/f never renamed (`research/A35-chat-family-audit.md` section 2) | Same audit | Rule lives in a 91-line doc (`docs/loop.md`), and summaries keep facts, not duties |
| Item with no STATUS row is invisible | A35 had no row; hook printed "In flight: none" (`research/A35-chat-family-audit.md` section 2); Loop21t chain: "5 items past Approve (cap 3)" (`research/Loop21t-friction.md`) | Audit | Brief says "don't edit STATUS"; the hook hangs on the row |
| Number clash | T17 twice, Loop14, Loop20 guess (`research/repeat-task-survey.md` #21; `directors/loop-hub-4.md`) | Notes of both Loop hubs | Manual grep of tasks, branches, worktrees |
| Briefs omit what Codex cannot do | no `dotnet format` before report (A32, A34); file outside `Files` (A34); eager read on hide path (A34); deep-nesting stress (A23) (`lessons.md`) | `lessons.md`, one line each | Lessons are per item; briefs are written fresh each time |
| Same-file edits by two chats | untracked `.codex.md`, blind delete of tracked files (`directors/loop-hub-4.md`) | Notes | Cleanup done by hand |
| Notes go stale | `directors/loop-hub-4.md` Peers still says 2026-11-15; `directors/master-8.md` points at `pstack-director-playbook.md`, which is missing in the main checkout (checked: no such file) | Notes | No refresh rule |

Scores quirks (evidence the table is not read): the Misses table has a stray `|---|` row mid-table and rows out of date order; Scores rows for A35, A39 and Loop21 are absent or merged; A35's misses (silent titles, untracked card, no STATUS row) are in the audit but not in the Misses table (`lessons.md`; `research/A35-chat-family-audit.md`). Misses by cause in the table: plan 9, code 5, env 3, other 5 (`lessons.md`). "Plan" is the largest, so cheap checks before Approve pay most.

## 2. Friction (where items stall)
| Stall | Evidence | Size |
|---|---|---|
| Rework rounds | Scores: A35 8, A29 4, A34 4 (11 build tries on one file, r11 on terra gave "no changes" twice), A23 4, A32 4, A10 4, A21 5 (`lessons.md`) | Biggest. Most rounds came from missing brief detail (format, Files, size/depth) |
| Codex offline sandbox | 128 of the logs mention NU1900 or a nuget failure (`grep` of `logs/*.log`); gate has `-Offline`; no network tested 2026-11-20 (`tasks/A35-ux-pass.md` Approve) | Constant background cost; item chats fall back to doing online runs |
| Codex time limit or hung selftest | A21 r3 hit 45 min with no report; A29 run 1 timed out (`lessons.md` 2026-11-17, 2026-11-19) | Fixed by asking for a draft report after the first green selftest (from A21 r4) |
| Codex cannot write `.git` | Loop15 dry run not done (`logs/Loop15-preflight-stale-head.quick.last.md`); `docs/agents.md` rule | Item chat does commits and dry runs |
| Hand test waits on the user | Loop21 (hand test, 11-23 onward), A39b (hand test), T15 paused (`STATUS.md`; `directors/loop-hub-5.md`) | Normal, but stays "waiting" without a reminder or due date |
| Start-a-chat refused | `start_session` refused twice for a session-given task; auto-mode denied the retry; "Unknown skill: pstack:poteto-mode" in all 3 chain items (`research/Loop21t-friction.md`) | Blocked the chain test; gate line still tells chats to run a skill they cannot find |
| Cap warnings count test rows | "5 items past Approve (cap 3)" from chain-test rows (`research/Loop21t-friction.md`) | Noise; umbrella rows are being handled by Loop21 |
| Gate Scope vs bare IDs | Gate looked for `Loop21t-c.md`; card needs `<ID-slug>` name (`research/Loop21t-friction.md`); A31 and A34: Files bullets (`lessons.md`) | Repeat: Files list and card name |
| Flaky per-commit selftest | A34 merge failed once, passed on retry (`lessons.md` 2026-11-20) | One-off; keep watching |

## 3. What works (keep)
| Keep | Evidence |
|---|---|
| Item card + Approve gate with Files list | `approve.ps1` caught A34 with no `## Files` before any code (`lessons.md`) |
| Merge preflight on per-commit build and selftest | Caught A34's flaky run and design-hash commit ordering (`lessons.md`) |
| Codex does reading, labs, inventories; Claude judges | `docs/agents.md`; Loop20 merged; A35: 43 Codex runs, 41 exit 0 (`research/A35-chat-family-audit.md` section 1) |
| Codex review "proven" findings | A21 3, A23 3, A29 5, A34 4 (`lessons.md` Scores); A23 and A21 found real defects |
| Draft-report-after-first-green rule | No timed-out run with no report since A21 r4 (`lessons.md`) |
| Director notes as short files, with the user's stated rules | Successors started working in about 12 calls (`research/handover-analysis.md` Q1) |
| Umbrella items (A35 worked; Loop21 now codifies it) | `research/A35-chat-family-audit.md` header note; `STATUS.md` A39 rows |
| One decision per reply, status card | `.claude/output-styles/antinotepad.md`; no rework traced to it |

## 4. Proposals (ranked; unnumbered ideas)
| # | Idea | Cost | Evidence | Tier |
|---|---|---|---|---|
| 1 | **Fix director-notes and add a 40-line refresh rule.** Match the notes file by the chat's title role when `ANTINOTEPAD_DIRECTOR` is unset (3-line change in `tools/director-notes.ps1:20-21`); one text rule: "rewrite your notes to 5 headings, 40 lines, drop done items" in `docs/loop-sessions.md`. Drop the full `/handover-orchestrator`. | Tiny script edit + 1 rule | 10 of 10 compactions printed the wrong file (`research/handover-analysis.md` Q3, Q5); stale notes in `directors/loop-hub-4.md` | Low |
| 2 | **Row at start.** Every item chat gets its STATUS or pending row from the director before its first turn; the poteto gate line refuses a brief that has no row. Loop21's title-hint reads the card too, so keep this to a text rule. | 1 doc line in `docs/loop.md`; optional 10 gate lines | A35 invisible 13 h, silent titles, "In flight: none" (`research/A35-chat-family-audit.md` section 2) | Low |
| 3 | **Card check before the last report.** The item chat runs the preflight card check (bare `## Approve`, `## Check`, `## Hand test` filled; gate head equals tip) as its last step before it says "hand test", and re-gates after any later card edit. Say it once in `docs/loop.md` and in the item brief. | 2 text lines; reuse `tools/merge-preflight.ps1 -Check` if it has that mode, else a doc line | 8 stale-head and 8 missing-section misses (`lessons.md`) | Low |
| 4 | **Brief checklist for Codex builds.** One block in `docs/agents.md`: run `dotnet format whitespace --include <file>`; one path per Files bullet; briefed files match Files; no new work on the show/hide path; stress sizes for parsers; draft report after first green. Item chat pastes it into every round brief. | 1 doc block | 7 lessons rows say "brief should have" (A23, A29, A31, A32, A34 x3, A21) | Low |
| 5 | **One trap list, not four.** Move the repeating traps (untracked card, CRLF STATUS script, blind-delete, number clash, auto-mode retry) from each director file into `docs/playbook.md` once; notes point to it. Add "next free number" as a printed `git`/`ls` one-liner, not a tool. | 1 doc section | Same traps in 3 director files (`directors/*.md`); T17 clash, Loop14/Loop20 (`research/repeat-task-survey.md` #21) | Low |
| 6 | **Keep the lessons table honest.** Directors copy the card's Misses lines at every Merge (already the rule) and also from side audits; fix the table's stray separator row and order once. Review it at each loop-version bump: any miss seen 3 times becomes a rule edit, not another row. | 1 cleanup + 1 rule line | Table defects and A35 misses missing (`lessons.md`); `lessons.md` header already promises this | Low |

Not proposed: `merge-run.ps1` and `wt-clean.ps1` from `research/repeat-task-survey.md` #4-#8 (real friction, but scripts and gates; wait for one more merge-day proof before building). Not proposed: more cap or title scripts; Loop21 already covers umbrella rows.

## Unverified
- Counts of stale-head and missing-section misses combine Misses rows and Scores notes; not re-read from each card.
- NU1900 count is a log grep, not a measure of delay.
- Whether `merge-preflight.ps1` has a `-Check` mode was not read; proposal 3 works as a doc rule without it.
- `.coord/status-archive.md` newest finished rows are from 2026-11-18 and earlier; items since then are in `STATUS.md` and `lessons.md` Scores, so "last 20 finished" came from Scores.
- Research files `handover-analysis.md`, `repeat-task-survey.md`, `Loop21t-friction.md` and `A35-chat-family-audit.md` exist only in the loop-hub worktree.
