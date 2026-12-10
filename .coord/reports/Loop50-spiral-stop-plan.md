# Loop50-spiral-stop: full plan (r2, after the plan review)

Card: `.coord/tasks/Loop50-spiral-stop.md`. Findings: `.coord/reports/Loop50-spiral-stop-audit.md`. Plan review: `.coord/reports/Loop50-spiral-stop-plan.review.md` (rework, 6 majors, all fixed below; marked PR1-PR7). User decisions 2026-12-10: stop definition ("Adopt it"), plan now ("Plan now"), the ask-the-user list ("Adopt it").

## Current
1. Build, then a review writes `<round>.review.md` with `VERDICT: accept | rework | ask-user`.
   1.a. Severity bar in `.coord/templates/review.md:21` and `.agents/skills/lens-review/SKILL.md:48`; nothing says the first review must list every major or what a re-review may raise.
   1.b. Off-card findings have no written destination.
2. A rework verdict goes back to Build as `-rN` (`.claude/skills/review-task/phases.md:30`). Claude's text-only fixes skip the round name, so the next review overwrites the last report (Loop46 lost three rounds).
3. Stop: `docs/loop.md:60-61` and the step-up rule say "after 2 fix rounds, stop and re-plan"; `.claude/skills/review-task/SKILL.md:63` says `-r4` needs the user's go; nothing enforces either.
4. READY: `tools/merge-preflight.ps1:298-300` refuses anything but `accept` on the latest round; `review-task` SKILL:62-66, `docs/loop-sessions.md:82` and `merge-task` SKILL:28 all require an accepted Check.
5. Approve: `tools/approve.ps1:52-54` checks only that Approve is filled; the template's After block numbers lines but nothing ties them to Steps (Loop44b-2's takeover line had no step). `tools/files-overlap.ps1:56-63` counts every worktree, merged or not.
6. Preview: accepts a build brief whose Files name `.claude/` or `.codex/` paths (Loop49) or that requires Git Bash (Loop44b-2).
7. When to ask the user: unwritten.
8. Pass scenarios and Check counts: free text.
9. -- Finish --

## After: reviews judge only the card, stop by a written rule, and READY has a user-decided exit
- 1.a. Review template and lens-review skill: the first review lists every in-scope major with the card line it breaks. A re-review checks those fixes and the lines and paths each fix changed; a proven new major there (breaking a card criterion or failure rule) counts and goes through the stop rule (PR1). Anywhere else, a new major counts only for data loss, acting without the user or a safety break.
- 1.b. Findings outside the card's criteria go in a `## Pending rows` section of the review report; the item chat copies them to `.coord/pending.md` as unnumbered rows. They never start a fix.
- 2. Every fix, including Claude's text fix, gets an `-rN` round name, so every review report is kept.
- 3. New `docs/stop-rules.md` holds the stop definition and the ask-the-user list; `docs/loop.md` lean rules 4-6 and the step-up rule's stop sentence become one link each (loop.md shrinks). Re-plan triggers: same part with majors two rounds in a row, or open majors not shrinking; a plan-caused major means Claude fixes the card first (not a fix round). Up to 2 fix runs stay automatic. `codex-preview.ps1` refuses a round brief `-r4` or later unless the card has a raise line covering that round (3.a).
  - 3.a. Raise line, written only by the item chat right after the user's own message in that chat (PR5): `Rounds raised (user, YYYY-MM-DD, up to -rN): "<user's words verbatim>"`. It covers rounds up to `-rN` only; a later round needs a new line. Round names are matched exactly by `^<ID-slug>-r(\d+)$` (other suffixes are not round briefs).
- 4. `merge-preflight.ps1` passes a non-accept verdict only when the card's `## Check` has `Limits accepted (user, YYYY-MM-DD, <round>): "<user's words verbatim>"; findings: <numbers>` naming that exact round and the open findings; it prints a WARNING line. Anything else is refused as today.
  - 4.a. Handoff (PR6): after the user's message, the item chat writes that line, sets the Check verdict to `accepted (limits accepted: <round>)` and STATUS `accepted`; `review-task` SKILL, `docs/loop-sessions.md:82` and the merge path keep requiring an accepted Check and read this as accepted. An `ask-user` verdict is answered by the user first, as today.
  - 4.b. Text alone cannot prove who said it: the lines stop a chat from passing by accident, not by deceit; `docs/stop-rules.md` says so, and the quote must match a user message in the chat.
- 5. `approve.ps1` refuses a card whose After block has no numbered lines, or a numbered After line (`N.` or `N.a.`) cited by no Steps row (`After N` or `After N.a` in "What it is about"), naming the missing line (PR2; approve runs only on new cards, so no old-card exception). The check is a function callable without git, so its parser tests run in the sandbox.
  - 5.a. `files-overlap.ps1` skips a worktree only when its branch is merged into `dev` and it has no uncommitted or untracked change in its card's Files (PR4); otherwise it counts; a git error counts as overlap.
- 6. `codex-preview.ps1` refuses, with the fix named, a build or fix brief (not read-only) whose Files list a `.claude/`, `.codex/` or `.agents/` path (build run 1 found `.agents/` read-only too), ignoring the list items under a `Claude before launch` line in Files (those are Claude's edits; the gate still reads them; the item template documents the line). (A text refusal for Git Bash was dropped, user 2026-12-10: free text cannot tell a requirement from a mention.)
- 7. `docs/stop-rules.md` lists what pulls the user in (scope, conflict, user data, Never or You-will-see broken, cost outside the Run table, look differs from the lab, the stop rule) and what the build decides alone.
- 8. Item template (PR7): numbered After lines; each Steps row cites its After lines; each Pass scenario names an observable result (a command and the output it must show), with an example; Check records rework verdicts, fix runs, majors open at a stop, user decision stops, Claude % at start and end.

## Must not change
- High tier keeps the separate review and design review.
- Recorded OK fingerprints of unchanged briefs stay valid (resume in `codex-feed.ps1:426` re-checks them).
- `codex-run.sh` is not edited.
- No empty-ticket-field or Run-table refusal (no recorded failing case; Findings section 4).
- `merge-task` is not edited; STATUS stays `accepted`.

## Failure rules
- READY never passes a rework or ask-user verdict without a limits line naming that exact round and its open findings; a malformed line is refused.
- A raise line never covers a round past its `up to -rN`.
- Every new refusal fails closed and names the fix; a script error refuses, never passes.
- Overlap never skips a worktree with unmerged commits or uncommitted work in its Files; a git error counts as overlap.
- The `-r4` refusal never blocks `-r2`, `-r3`, the Task itself, or read-only `-audit`, `-plan`, `-review` tasks.
- An unchanged brief's fingerprint is unchanged by the preview edits.

## Scenarios (each fails on dev first, then passes)
Who runs what (PR3): Codex cannot write `.git` or make temp repos, so it writes the test cases and runs only the sandbox-safe ones; the item chat runs the git-based ones outside the sandbox: before launch it runs dev's scripts on the same fixture inputs (the wrong result today), after the run the branch's selftests; it pastes both.
- S1 (item chat) `merge-preflight.ps1 -SelfTest`: rework verdict plus a valid limits line passes with WARNING (refused on dev); missing quote, wrong round or missing findings refused.
- S2 (Codex) `codex-preview.ps1 -SelfTest`: `X-r4` without a raise line refused (allowed on dev); `up to -r4` allows `-r4` but not `-r5`; `X-r3` and `X-r4-audit` allowed.
- S3 (Codex parser test; item chat real run) Loop44b-2's Plan rewritten with numbered After lines, its takeover line cited by no step: refused naming the line; then `approve.ps1 -DryRun` on that card in the main checkout (dev passes it today).
- S4 (Codex) `codex-preview.ps1 -SelfTest`: build brief with `.claude/skills/x/SKILL.md` in Files refused (Loop49 case; allowed on dev); the same path listed under the `Claude before launch` line allowed; this item's own card allowed; read-only brief allowed.
- S5 (item chat) `files-overlap.ps1 -SelfTest` with fixtures: merged clean worktree skipped (counted on dev, Loop44b-2), merged with uncommitted change in Files counted, active counted, git error fails.
- S6 (Codex) resume safety: the preview SelfTest checks an unchanged brief keeps its fingerprint across the edit.

## Claude does before launch (carry-forward rule 1)
`.agents/skills/lens-review/SKILL.md` (severity, re-review scope, Pending rows), `.claude/skills/review-task/phases.md` and `SKILL.md` (round names for every fix, pending rows, stop link, the limits handoff), `.claude/output-styles/antinotepad.md` (fix tag), docs-only text, said in the report. Also: run S1, S3 and S5 on dev and record the failing results.

## Run table
| Run | Model:effort | Notes |
|---|---|---|
| Plan review | Terra medium | done (rework, fixed here) |
| Build | Terra medium | `terra` |
| Fix (max 2) | Terra high | step-up rule for code or test causes |
| Review | Terra medium | `reviewer`, separate (Medium tier, lean rule 9) |
