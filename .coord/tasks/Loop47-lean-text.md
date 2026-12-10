# Loop47-lean-text: lean plan text edits and retire the old guidebook

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · docs-text
State: accepted
Branch: `docs/Loop47-lean-text` (created at Approve)
Overrides: lean plan adopted 2026-12-08 (user: "Adopt it"; "Accept all"); interview answers 1-9 in the plan.
Director: Loop Hub 8 local_bbeeb7d1-c673-4074-82ea-dfeb2de1c2be

## Children
None.

## Request
User, 2026-12-09: "A and B together." (A = lean text edits, B = retire the old guidebook; plain names from Loop Hub 8's table.) Source: `.coord/research/loop-lean-plan-2026-12-08.md` (read the interview answers 1-9 at the top, sections 2, 3, 6, 7 and the stopgap rules at the end). It is untracked and lives only in the main checkout: read it by absolute path there.

- **Change A (text):**
  - `.coord/templates/item.md`: add the Ticket block (section 3 of the plan), Failure rules, Scenarios (tests written first, shown failing) and the Run table (run, role, model, effort). Fields not forced on non-UI or tiny items beyond Your words, Change, Never, You will see.
  - Review template (`.coord/templates/round.md` or the review brief): add the severity bar (stopgap rule 6).
  - `docs/loop.md`: stopgap rules 1-12 become permanent rules, adjusted by the answers: two yeses (ticket playback reply approves the read-only Findings; Approve covers the Run table), chat-size notice 200k not 150k, trial judging, separate review kept until both trials pass, Claude drafts the ticket from the user's words and marks guesses.
  - Where text names Sol as a default, do not change it here (that is a later script item).
- **Change B:** one first line on `.coord/research/loop-deep-assessment-2026-12-07.md`: "Retired 2026-12-08; replaced by loop-lean-plan". That file is untracked: the line goes on the file in the main checkout, outside the commit; state this in the Plan. Do not delete the file.
- **Never:** edit scripts, hooks, `settings.json`, Codex agent files or the reply-format file `.claude/output-styles/antinotepad.md`; start a chat or a Codex run; commit untracked research files; widen the Plan beyond this card (extras go to `.coord/pending.md`).
- **Kept worktrees** of merged items may claim `.coord/templates/*` and `docs/agents.md`: expect a files-overlap refusal at Approve; give the user the one-time override command the script names.
- **You will see:** the new item template, with a Ticket block and a Run table; `docs/loop.md` carrying the rules as permanent text; the old guidebook starting with the retired line.
- **Done when:** each plan line has a step with "done when"; the gate passes; tidy commits on the item branch; the Medium review runs once (user's yes on its model and effort first); the user reads the new template and says it works.

## Findings
- **Kind:** process (docs text); the plan is adopted, rules exist only as stopgap text in an untracked note.
- **Now:** `item.md` has no Ticket, failure rules, scenarios or Run table; `review.md` has no severity bar; `docs/loop.md` has no lean rules and says Medium needs a Codex review. Change B is already done: the old guidebook's first line says RETIRED 2026-12-08 (verified).
- **Risk:** `docs/loop.md` is 8082 of 8192 bytes (lint WARN only); a card is warned above 4096 bytes. Rules must be compact, or link out. No overlap found with kept worktrees (verified by diff).
- **Source:** own scout (docs only).

## Plan
- **After:** `item.md` carries the Ticket block (Your words, Change, Keep, Like+which part, Never, You will see, Over time, Not in this item; only the first, Change, Never, You will see forced for non-UI or tiny items), Failure rules, Scenarios (written first, shown failing) and a Run table (run, role, model, effort). `review.md` carries the severity bar. `docs/loop.md` carries rules 1-12 as permanent, with answers 1-9 applied: two yeses, 200k notice, Claude drafts the ticket and marks guesses, separate review kept until both trials pass. Model names stay as they are.
- **Must not change:** scripts, hooks, settings, Codex agents, reply-format file; Sol defaults; no chat or Codex run.
- **Scope questions:** budget fit. I trim existing wording in `docs/loop.md` to stay under 8 KB and keep the template terse; I do not raise any budget.
- **Test plan:** None (not visible); `tools/loop-lint.ps1` clean of new WARNs.
- **Gates:** `tools/gate.ps1 -Task Loop47-lean-text -Offline` (scope and link lint); Medium review once.
- **Change B:** the retired line is already on the untracked old guidebook; nothing to commit, nothing to do.
- **Needs from you:** Approve; the Medium review's model and effort later.

## Files
- `.coord/templates/item.md`
- `.coord/templates/review.md`
- `docs/loop.md`

## Contracts
None (docs only).

## Approve
User, 2026-12-09: "Plan approved, but ask questions to help smooth out the plan if needed"

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | item.md: Ticket, Failure rules, Scenarios, Run table | template shows all four; Ticket fields marked optional except the 4 |
| 1 | A | 2 | main | review.md: severity bar | bar text present, cites Plan line or failure rule |
| 1 | A | 3 | main | loop.md: rules 1-12 permanent, answers 1-9 applied; Medium gate wording; no pointer to the retired guidebook (file is untracked, repo is public) | each rule present; file under 8192 bytes |
| 1 | A | 4 | main | gate, lint, Medium review, tidy commits | gate passes; no new WARN; review verdict |
| 1 | B | 5 | main | confirm retired line on old guidebook | first line reads RETIRED (done) |

## For Codex
None: text-only item, no Codex run.

## Check
- Verdict: accepted.
- Reviews (terra:medium): r1 rework, r2 rework, r3 rework, r4 accept (`.coord/reports/Loop47-lean-text-r4.review.md`); each finding fixed. The user later chose to skip a final review; r3 and r4 were run at the user's go.
Gate PASS (lint WARN: loop.md 9296 B over 8 KB budget). Terra medium review: 4 majors, 1 minor, VERDICT rework; all fixed in text (hand-off vs second chat, preview OK, observable test, trial fail rule, rerun checks). Re-review (r2, Terra medium, user's go): 2 majors (hand-off vs loop-sessions.md second-chat rule; separate review tied to both trials passing), fixed in loop.md text; no third review per rule 5. User 2026-12-09 then asked for: Current as an ordered nested list, After matching numbers, Run table Model:effort, bulleted failure rules with self-review fixes (up to 2 majors), Steps columns renamed (positions kept: scripts parse them). Not re-reviewed. Final review skipped by the user, 2026-12-09 ("no its okay", then "finish up loop 47"); hand test passed ("eh lets try it"). Ready check lacks an accepted review, State/Verdict and the STATUS row: the director decides. `docs/loop-sessions.md` still states the second-chat rule: out of Files, noted for pending.

## Hand test
User, 2026-12-09: "eh lets try it. hwoever before any codex session, i need to have an associated table of steps otherwise how will i know what was expected and stuff?" Added: the Steps table is shown in the launch preview before any run. Live-update trial (terra:low): per-step updates appear in the run log between commands; live delivery to the chat untested.
