# Loop51a-plan-quality: a planning process that turns a brief idea into a card worth approving

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · loop process and scripts
State: accepted
Branch: `chore/Loop51a-plan-quality` in `.claude/worktrees/chore/Loop51a-plan-quality` (created at Approve)
Overrides: none
Director: Loop Hub 8 local_bbeeb7d1-c673-4074-82ea-dfeb2de1c2be
Planned on: d9a5eba38bc88d8f64f622dfa174a507047df235

## Children
None. Part B, Loop51b-launch-check, is planned after the assess below.

## Request
- **Your words:** "a ticket is well planned out and written in Roadmap [...] when im ready, i launch the ticket, it checks against current codebase [...] plan out the ticket with me --> I approve" (2026-12-09). "Slop plan = Slop output. so lets work towards a process that results in a well thoughtout plan, pitfalls to avoid, etc, to approve and execute" (2026-12-10).
- **Change:** one planning process from idea to Approve, ending in a card with checkable examples and pitfalls that can wait until launched; a card check before Approve; staged delivery. · **Keep:** Approve is the user's word; one chat per item; ideas stay one-liners.
- **Never:** an unplanned idea gets built; a pstack step runs for show.
- **You will see:** your goal said back when you add an idea; one drafted interview sheet; pitfalls and examples before Approve.
- **Not in this item:** the launch change check (part B); intent library (Loop52); review stop rules; Roadmap page changes.

## Findings
- **Now:** planning lives in `/next-task` and lean rules 1-3; no planned-on commit; no card check before Approve; format faults surface at build.
- **Evidence:** sharpen changed both pilot Requests; Codex plan review caught 6 majors; 3 Loop50 builds stopped on card faults; stops: Loop49 about 10, Loop50 13.
- **Source:** `.coord/reports/Loop51a-plan-quality-audit.md`; decisions and advice in the other `Loop51a-plan-quality-*` reports.

## Plan
- **Current:**
  1. An idea becomes a one-line row, no playback.
  2. The item chat runs Findings, Plan, Approve; steps and questions vary by chat.
  3. -- Finish --
- **After:** one written planning process in `docs/planning.md` and a read-only card check
  - 1. Idea capture: `/pstack:in-your-own-words`; the row keeps the user's words, goal and problem. No sharpen, no card.
  - 2. Planning opens with in-your-own-words and `/pstack:sharpen` in one reply, one yes. That yes names model and effort for the read-only Findings and Plan review runs and covers both: each still gets its preview shown and its OK recorded quoting that yes, a changed brief too. Another model or effort needs a new yes.
  - 3. Steps: a `/pstack:how` walkthrough always (Medium, High: Codex; Low: the chat's own scout, as today); Codex `/pstack:interrogate` review on Medium and High; by need `/pstack:tdd` (bug), UI lab, `/pstack:reframe` (unclear words), `/pstack:architect` (new structure). The card names skipped steps and why.
  - 4. Interview after Findings: one sheet drafting works-example, never/keep, not included, UI look. A doubtful or extra question gets its own reply; extra only if the answer changes Files, a Never line or the Run table, code cannot answer, and a wrong guess costs over one fix round. The planner settles paths, sandbox, old names, formats and model defaults itself.
  - 5. Card adds `Planned on:` (dev commit), extra stop conditions and the pstack line; Scenarios are the examples, Failure rules the pitfalls.
  - 6. `tools/approve.ps1 -Task <ID> -Check` (no `-Prefix`; normal approval still requires it) writes nothing and accepts only exact forms, refusing everything else with the line named. `## Files`: blank, `Codex:`, a `Claude before launch...:` header, or `- ` plus one backticked path of letters, digits, `. _ -` and `/`, relative to the repo, no `.` or `..` segment; any `.claude`, `.codex` or `.agents` segment only under the Claude header. After block (up to the next `- **` label or heading): blank or `- N. text` lines, each cited by a Steps row. Also refused: no Steps rows; `Planned on:` missing or not an ancestor of dev; a refusing launch preview. Format only; plan quality stays with the Plan review.
  - 7. "wait" typed at the Approve question is not approval: `## Approve` stays unfilled, the card stays untracked, State and its pending row read `waiting to launch` (not counted in the cap). The user says "launch <ID>". The chat then runs `git merge-base --is-ancestor <Planned on> dev` (fails: redo Findings), `git log --first-parent --diff-merges=first-parent --name-status <Planned on>..dev -- <Files>` and `git status --porcelain -- <Files>`; a failed command stops. It reports "nothing changed" or the list, redoes affected Plan lines, only then updates Planned on, reruns the check and asks Approve (by hand until part B).
  - 8. Staging, offered at end of Plan inside split-or-linear: only if a later part depends on what the first shows and the first is useful alone. An assess line (what to look at, what result changes the next part) is written before the build; refuse without an observable one, for Low tier, or if parts share files.
- **Must not change:** normal Approve behavior; gate, merge and ready scripts; the launch preview.
- **Failure rules:**
  - The check creates no branch, moves no file, commits nothing.
  - A good card passes, header lines in Files included.
  - Old cards without Planned on still approve; only the check asks for it.
  - `docs/loop.md` ends no larger than today.
  - The check changes no file or git state on pass or on refusal.
- **Scenarios:** (a) a path in prose beside good items; (b) a restricted path outside the Claude header, also written with a drive letter, leading `/`, `./`, `..` or backslashes; (c) an uncited `- N.` line, and any other After line such as `2. x`, `* x`, an unnumbered bullet or a continuation line; (d) no or non-ancestor Planned on: each refused. (e) Loop50-style headers and this card pass, and `git status` is unchanged after pass or refusal.
- **Assess (before part B):** plan Loop52 with this; count decision stops (target 6 or fewer), faults the check caught, builds stopped by a card fault.
- **Test plan:** approve parser selftest for a-d; item chat runs e. UI: none.
- **Gates:** offline gate; separate Codex review.
- **Run table:**
  | Run | Model:effort | Notes |
  |---|---|---|
  | plan review | terra:medium | read-only, before Approve |
  | build | terra:medium | one run |
  | fix (max 2) | terra:high | by the step-up rule |
  | review | terra:medium | read-only |
- **Plan review** (Terra medium): rework, 8 majors and 3 minors, plan wording, fixed here by Claude; wiki pages become a pending row. Report: `.coord/reports/Loop51a-plan-quality-plan.review.md`.
- **Needs from you:** Approve.

## Files
Codex:
- `tools/approve.ps1`
- `docs/planning.md`
- `docs/loop.md`
- `docs/loop-sessions.md`
- `docs/agents.md`
- `docs/playbook.md`
- `.coord/templates/item.md`
Claude before launch:
- `.claude/skills/next-task/SKILL.md`
- `.claude/skills/next-task/phases.md`

## Contracts
None (loop-only).

## Approve
User, 2026-12-10: "Approve" (covers the Run table: build Terra medium, up to 2 fix runs Terra high, review Terra medium; Claude edits the two `.claude/` skill files before launch).

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 6: check mode and its parser cases | `pwsh -NoProfile -File tools/approve.ps1 -Task x -Prefix chore -ParserSelfTest` prints PASS with a-d |
| 1 | A | 2 | terra:medium | After 1, 2, 3, 4, 7, 8: new `docs/planning.md`; `docs/loop.md` lean rules 1-2, `docs/loop-sessions.md`, `docs/agents.md` (launch approval) and `docs/playbook.md` (Approve or wait) link to it | `wc -c docs/loop.md` is no larger than on dev |
| 1 | A | 3 | terra:medium | After 5: item template | the template's own example passes the parser selftest |

## For Codex
Role: terra, because it changes a loop script and loop docs (Medium). The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files; re-read before editing.
- Build exactly the After lines for the Codex Files; `.claude/` is Claude's. If the plan is wrong, stop and report.
- Reuse the Files pattern `tools/gate.ps1` Scope uses and the restricted-path rule in `.coord/tools/codex-preview.ps1`; edit neither.
- Read-only git that scripts run is fine; you cannot write `.git` or make temp git repos. Offline only. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task Loop51a-plan-quality -Offline`.
- Never launch or kill AntiNotepad, never edit `.coord/STATUS.md` or this card.
- Done means: each Pass scenario; every failure rule holds; gate passes.
- Order: scenario cases first, build, rerun, lens review once, fix proven majors, report. Post [STEP n START] and [STEP n DONE].

Report `.coord/reports/Loop51a-plan-quality.md`, short: Summary; change list (`file:lines | what | After line`); behavior changes; out-of-scope files; deviations; lens review; checks run.

## Check
- Counts: user decision stops 11 (9 to Approve, 2 in Check); Claude left at start: 5-hour 90%, weekly 18%; at ready: 5-hour 75%, weekly 16%. Codex runs: 10.
- Gate: PASS (build and r2). Real `-Check` on this card passes and changes nothing; parser selftest PASS.
- Review r1: rework, 4 majors (2 check holes, 2 skill wording by Claude, fixed). Of its pending rows, two rules restored in r2; the 5-line playback is replaced by After 2 (within plan).
- Re-review r2 (Terra high): rework, 2 majors, both in the check parser: an absolute `.claude/` path and an uncited `2.` ordered line pass. Same part, two rounds: stop rule; user answered "Re-plan it".
- Misses: found at review; cause plan (After 6 lists bad forms instead of allowed forms); caught by Codex review; should have caught by Plan review; lesson: specify a format check as what it accepts.
- User, 2026-12-10: "Re-plan it" (After 6 rewritten as an allow-list; fix run 2 of 2 at Terra medium, plan cause per the step-up rule).
- Gate r3: PASS; parser selftest and `-Check` PASS.
- Re-review r3 (Terra medium): rework, 1 major: an indented bold bullet ends the After block, so it is never checked. Third rework verdict; user answered "One more fix" (majors 4, 2, 1).
- Misses: found at re-review; cause code (block end matches any bold bullet); caught by Codex review; should have caught by parser selftest; lesson: test where a parsed block ends.
Rounds raised (user, 2026-12-10, up to -r4): "One more fix"
- Gate r4: PASS. Re-review r4 (Terra high): accept, no findings.
- Bounds: `codex-use-check` printed nothing. Differences: all within plan; the two dropped template rules were restored in r2.
- Noticed: wiki pages still describe the old planning route (pending row).
- Verdict: accepted

## Hand test
None needed: nothing visible in the app.
