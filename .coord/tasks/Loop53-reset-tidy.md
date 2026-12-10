# Loop53-reset-tidy: close the reset audit's real loose ends in one small batch

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Low · loop docs and small script lines
State: accepted
Branch: `chore/Loop53-reset-tidy` in `.claude/worktrees/chore/Loop53-reset-tidy` (created at Approve)
Overrides: none
Director: Loop Hub 8 local_bbeeb7d1-c673-4074-82ea-dfeb2de1c2be
Planned on: b6c92c968ac485322132fbbc6ee99a962812604e

## Children
None.

## Request
- **Your words:** "ask Opus Advisor to look at that list once again with both leftover audit things + post Loop52 things and help me plan out what to do" (2026-12-10); then "Start Loop53".
- **Change:** the batch in `.coord/research/reset-advice-2026-12-10.md`: planning carry-forwards, merge staging, dead pointers, lost pending rows, gate build servers off.
- **Keep:** Loop49-52 rules as merged.
- **Never:** touch `product/`; reopen Loop49-52.
- **You will see:** merges stage all four status files; the gate builds with build servers off; the five lost ideas have rows again.
- **Not in this item:** the advice's waits-for-evidence and drop lists, lessons trim, research commits, loop version.

## Findings
- **Kind and why:** process; each fix is paid on every item or merge.
- **Now** (own scout, dev b6c92c96):
  - `docs/planning.md` covers old names only as "the planner settles"; nothing on never/always vs behavior, the running wrapper, or git wording. `.coord/templates/item.md:80` still bans "git" outright. Usage and stop counts are already in the template.
  - Merge step 6 runs `git add` on STATUS and lessons only; step 5 writes `status-archive.md`.
  - `docs/agents.md` points to a playbook removed by D9 and keeps the "Hand the bulk to Codex?" paragraph; `tools/codex-nudge.ps1` (hooked in `.claude/settings.json`) still asks it every 10th message.
  - `docs/decisions.md` lines 22 and 31 name the missing `docs/scroll-feel.md`; values are in `product/AntiNotepad/Motion/MotionTokens.cs`.
  - Second-chat lines: **already fine**, Loop49 removed the conflicting rule. Missing pending cells: **already fixed**.
  - Loop44 m and p rows say "cancelled"; n, o, j have no row.
  - `tools/gate.ps1` sets neither build-server switch; `tools/merge-preflight.ps1` lacks only `DOTNET_CLI_USE_MSBUILD_SERVER=0`.
- **Risk:** `tools/gate.ps1` is an app input, so its gate runs a full build and self-test (test windows flash on screen).

## Plan
- **Current:**
  1. A chat plans, builds, merges; the director stages two status files.
  2. -- Finish --
- **After:** the loop's stale lines match what it does, and the gate builds with build servers off
  - 1. `docs/planning.md`: search old names before Plan; check each never/always line against today's behavior and name its command; a run that edits `codex-run.sh` launches a copy placed beside it; never write a bare "no git".
  - 1.a. Template line 80: Codex runs no git itself; scripts it runs may run read-only git.
  - 2. Merge step 6 adds STATUS, lessons, status-archive and pending.
  - 3. `docs/agents.md`: remove the button paragraph and the dead playbook sentence.
  - 4. `docs/decisions.md`: both scroll-feel mentions point to MotionTokens.
  - 5. Main checkout `.coord/pending.md` (not on the branch: it is dirty there): m and p rows back to proposed; add n, o, j rows; mark the three absorbed idea rows (gate servers, scroll link, second-chat) as in this item.
  - 6. Script yes only: gate sets both switches; preflight sets the MSBuild one.
  - 7. Script yes only: delete `tools/codex-nudge.ps1` and its hook entry.
- **Pstack:** in-your-own-words, sharpen, how (own scout, Low). Skipped: interrogate (Low), tdd, lab, architect.
- **Assess:** None. **Expected time:** under an hour.
- **Must not change:** `product/`, stop rules, routing table, merge steps other than 6.
- **Scope questions:** script yes (6, 7), asked after Approve.
- **Failure rules:**
  - A doc line contradicts a script or hook that stays: fix or report, never leave both.
  - No script edit without the script yes; if no, 3 still lands and 6, 7 go to pending.
- **Scenarios** (shown failing first): `rg` for the new planning phrases, the four-file `git add`, no "playbook", "Hand the bulk" or "scroll-feel.md" left, both switches present; real entry: `tools/gate.ps1 -Task Loop53-reset-tidy` prints GATE: PASS with Build and Selftest PASS.
- **Test plan:** those commands. UI: none.
- **Gates:** gate (scope, loop-lint, build, selftest). The access-denied failure is intermittent, so a pass is not proof it is gone.
- **Own merge:** dev still holds the old step 6, so the director adds `status-archive.md` and `pending.md` by hand once.
- **Run table:**
  | Run | Model:effort | Notes |
  |---|---|---|
  | build | terra:medium | Codex; `.claude/` edits and pending rows are Claude's |
  | fix (max 2) | terra:high | by the step-up rule |
  | review | terra:medium | read-only |
- **Needs from you:** the script yes before the build.

## Files
Codex:
- `docs/planning.md`
- `.coord/templates/item.md`
- `docs/agents.md`
- `docs/decisions.md`
- `tools/gate.ps1`
- `tools/merge-preflight.ps1`
- `tools/codex-nudge.ps1`
Claude before launch:
- `.claude/skills/merge-task/SKILL.md`
- `.claude/settings.json`

## Contracts
None (loop-only).

## Approve
User, 2026-12-10: "approved, codex is reset so we can resume our usual format". Codex now builds and reviews; the planned Claude build and Haiku review are dropped.
Script yes (After 6, 7), user, 2026-12-10: "Yes, launch". Worktree yes, user, 2026-12-10: "Yes, use worktree".

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 1, 1.a, 3, 4: text edits | the `rg` scenarios pass |
| 1 | A | 2 | terra:medium | After 6, 7: script lines and delete the nudge script | `pwsh -NoProfile -File tools/gate.ps1 -Task Loop53-reset-tidy -Offline` prints GATE: PASS |
| 1 | A | 3 | sonnet:medium | After 2, 5: Claude's, done before launch; Codex only reads | merge step 6 names four files |

## For Codex
Role: terra (`docs/agents.md`), because it is a small docs and script build. The branch is checked out: never switch, merge or commit. Run no git commands yourself (scripts such as the gate may run read-only git). Read `AGENTS.md`, then the Files.
- Build only After 1, 1.a, 3, 4, 6 and 7 for your Files. `.claude/` and `.coord/pending.md` are not yours.
- Already done by Claude, with the user's yes for 6 and 7: merge step 6 and the hook entry removal. `.coord/pending.md` is edited in the main checkout, so do not look for it here.
- Show the `rg` checks failing first: new planning phrases absent; "playbook", "Hand the bulk", "scroll-feel.md" present; `DOTNET_CLI_USE_MSBUILD_SERVER` absent from both scripts. Build, rerun them.
- 6: in `tools/gate.ps1` add the variable to the build's environment and `-p:UseSharedCompilation=false` to its arguments; in `tools/merge-preflight.ps1` set the variable beside its build.
- Then run the gate with `-Offline` and `AVALONIA_TELEMETRY_OPTOUT=1`. Never launch or kill AntiNotepad beyond the gate's own self-test.
- Post [STEP n START] and [STEP n DONE] for steps 1 and 2. Stop if Findings are wrong, a change outside Files is needed, or the gate still fails after a fix.
Report `.coord/reports/Loop53-reset-tidy.md`, short: summary; change list; behavior changes; out-of-scope files; deviations; checks run.

## Check
Claude left at planning end (2026-12-10): weekly 9%, 5-hour 25%. Decision stops to this Approve question: 0. Card-check faults: 0.
- Misses: build run 1 | plan | Codex | Claude before launch | launched before Claude's own edits and without the script yes on the card; the worktree write guard blocked those edits.
- Build run 2: edits in place; its gate failed in the sandbox (named pipe access denied). Gate rerun by the item chat outside it: GATE: PASS, build 0 warnings, SELFTEST PASS; ready-check selftest PASS.
- Off-card: `tools/playground/loop-map.html` still describes the removed nudge (pending row).
- Review (user: "Yes, review", 2026-12-10): VERDICT accept; one minor (report missed the merge staging change), fixed by the item chat. `codex-use-check`: no output.
- Bounds: within plan. Report's out-of-scope note: **within plan** (pending row). No product files.
- Noticed: the worktree write guard blocks an item chat's own `.claude/` edits; the app's safety check blocked recording a Codex OK from the earlier Approve yes (`docs/planning.md` says to do that). Build run 2's OK was recorded from "Yes, launch" without showing the new preview.
- Commit review: commits left as they are (this session may not rewrite history).
- Counts: rework verdicts 0; fix runs 0; user decision stops after Approve 3; Claude weekly left 9% at planning end, 8% at accept.
- Verdict: accepted.

## Hand test
None (not visible).
