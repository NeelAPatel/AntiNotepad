# Loop44b-2-limit-resume: stop and alert on a Codex limit, wait it out, resume

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · restarts Codex runs without a fresh question (proposed)
State: accepted
Branch: `chore/Loop44b-2-limit-resume` (created at Approve)
Overrides: user, 2026-12-07: Loop44 uses a grouped interview chat plus one build chat per item (overrides "one chat per item"); no umbrella branch; items land on `dev` one by one in letter order; loop version 6.1.0. One-time files-overlap override (user, 2026-12-08, typed in Loop Hub 7: "Override the files-overlap check once for Loop44b-2: the Loop44b-1 worktree it flags is already merged. Keep all worktrees.").
Director: Loop Hub 7 local_1ff250bf-1e9d-4c1e-bc09-a2814ac43300

Status row (interim, user 2026-12-08, until Loop44k lands): never ask the user about the `.coord/STATUS.md` row and never move checkouts for it. If the ready check fails only on that row, send Loop Hub 7 one line `<ID-slug>: ready except status row` and stop; the Hub sets the row, reruns the check and gives READY.

## Children
None.

## Request
Split from Loop44b-codex-run-report (user, 2026-12-07, in Loop Hub 7: "Yes, split"; in the G1 chat: "Split 44b into two. its safer that way. 44c can only start when 44b's both parts are done").

User, 2026-12-07, verbatim: "What's best is a smart decision to check when codex refreshes. If its <= than 2 hours from now, wait." "You set a timer for yourself to check after <xyz minutes> + 10 min to check if codex has resumed and you restart automatically." "I can therefore still retain an override to pause with some other model" "can codex not resume on refresh? or pick up as close to possible as it left off" "Move it in" (resume). Over 2 hours: "Wait for me". "i care for accuracy the first time, than how long it takes."

Wanted:
0. **Usage limit** (user: "Stop and ask is better"; "i care for accuracy the first time"): stop, no model switch. Alert: "Codex expired, waiting for refresh @ <time> | Current time: <time> | resets <left> from now"; table done / remaining / how much left; recommendation whether Claude takes over, with model and effort, accuracy first.
1. Reset within 2 h: timer at reset + 10 min, check, resume by itself (same model, effort, brief). Over 2 h: report and wait. The user can pause or pick another model. Claude takeover always needs a yes.
2. Resume the interrupted session instead of starting over, only if the spike works. Fix-round resume stays in Loop44l.

- **Usage is always shown as REMAINING**, with reset times (rule on Loop44b-1; user, 2026-12-08). Show the 5-hour limit first, weekly second (user, 2026-12-08, Loop44b-1 build: "more concerned about the 5h usage").
- **Until this lands:** the wrapper's current automatic model switch on a limit stays as it is.
- **Must not change:** model and effort approval before any launch; sandbox limits.
- **Spike / Findings must prove:** `codex exec resume <id>` keeps sandbox and folder (it has no `--sandbox` or `-C`), also after a limit stop; files changed while waiting are noticed. If resume fails, ship points 0 and 1 with a fresh restart. Seen: Codex session files record `resets_at` (5-hour and weekly).
- **Told to the user:** timers may not fire if the app is closed or the PC sleeps.
- **Done when:** each point is shown on a real or simulated run.

- From Loop44b-1 (merged 2026-12-08): Codex's own output lines are still searched for limit words, so text like "quota" there can trigger model failover on any failure.

## Findings
Spike 2026-12-07 (`.coord/reports/Loop44-g1-spike.md`): resume worked after a forced stop and stayed read-only when told again; the last unrecorded step was redone. Not tested: a real usage limit, changed files.
Audit and resume test 2026-12-08: resume keeps sandbox and folder, also for a real limit-stopped session. On merged b-1 code (detail: `.coord/reports/Loop44b-2-limit-resume-findings.md`): real limit stops carry `usage_limit_exceeded`; the merged result shows usage `unknown` at a real stop; model switch on a limit is a word search; `workspace-write` resume not proven.

## Plan
- **After:** a usage limit stops the run with no model switch, prints reset time, time left, 5h then weekly remaining, and done/remaining steps; reset within 2 h: the chat sets a timer for reset + 10 min and resumes the same session once; otherwise it waits for the user.
- **Limit detection:** `usage_limit_exceeded` in that thread's session record, else a `turn.failed`/`error` event saying "usage limit". Never command output. Reset = latest reset of the exhausted windows, else the error's "try again at", else unknown (wait).
- **Resume:** `codex-run.sh resume <role> <task> <brief>`; same approval check, model, effort, sandbox, network, folder. State kept in `<task>.<role>.limit.json` (thread, snapshot, HEAD, reset). Refuses and asks if files or HEAD changed, extra args were used, or no thread id. A second limit stops and waits. The log is appended, so step ticks stay.
- **Takeover:** the chat adds a recommendation (model, effort); it never takes over without a yes.
- **Also:** fix usage `unknown` at a real stop.
- **Expected time:** about 1 hour plus the hand test.
- **Must not change:** model and effort approval; sandbox limits; timeout; non-limit failure handling.
- **Scope questions:** capacity/busy errors: user, 2026-12-08: "Stop and ask". No automatic model switch for any error; replaces the Loop31 "wrapper's failover" line (2026-12-06).
- **Test plan:** `-SelfTest` fixtures plus a fake `codex` run of stop, wait, resume, changed files, over 2 h, second limit. UI: none; hand test shows those outputs.
- **Gates:** offline gate (scripts, selftests); Codex review, terra medium (logic).
- **Needs from you:** Approve; hand test. Timers do not fire if the app is closed; after PC sleep they fire on wake.

## Files
Only these files may change.
- `.coord/tools/codex-run.sh`
- `.coord/tools/codex-feed.ps1`
- `.coord/tools/codex-preview.ps1`
- `docs/agents.md`

## Contracts
None (loop tools only).

## Approve
User, 2026-12-08, in the item chat, to "Approve the plan for Loop44b-2-limit-resume?": "Approve"

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | limit detection, stop, alert, usage fix | fixture stop shows reset and steps, no switch |
| 1 | A | 2 | main | resume mode and wait timer | fake run resumes same thread and settings |
| 1 | A | 3 | main | refusals, selftests, docs | changed files, second limit, over 2 h all stop |

## For Codex
Role: terra (gpt-6.1-terra medium), because it is a state change across three scripts.
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop44b-2-limit-resume
Never switch, merge or commit. Read `AGENTS.md`, `.coord/reports/Loop44b-2-limit-resume-findings.md`, then the Files.
- Build the Plan's "After" through "Also"; no drive-by changes. Offline only; use a fake `codex` on PATH, never the real one.
- Wait command: `codex-feed.ps1 wait <task> <role>` sleeps by wall clock to reset + 10 min and exits; it never launches Codex.
- Remove the failover chain (`next()`) entirely; usage limit, rate limit and capacity errors all stop. Only a usage limit gets the timer. Preview Fallbacks row says none; update the selftests and `docs/agents.md` that expect failover.
- Done means: both `-SelfTest` pass, `bash -n`, gate `pwsh -NoProfile -File tools/gate.ps1 -Task Loop44b-2-limit-resume -Offline` passes.

Report `.coord/reports/Loop44b-2-limit-resume.md`, short: summary; change list; behavior changes; out-of-scope files; deviations; checks run; hand checks.

## Check
- Run 1 (terra): usage fix only; stopped after its sandbox escape for `bash -n` was refused (committed c57c6cf2).
- Run 2 (worker, luna xhigh, 2026-12-08): `bash -n`, both `-SelfTest`, offline gate pass. Item chat fake-`codex` run of the real wrapper: stop, wait, early refusal, resume settings, changed file, new commit, over 2 h, second limit, no switch on a crash all behave.
- Rework: (1) the limit alert and `LIMIT:` line never print (`limit` mode consumes the output); (2) a limit seen only in the feed is missed (real `--json` events have no timestamps); (3) the stop snapshot hashes every file: 147 s and 18,580 files in the main checkout, 7 s in a worktree; (4) resume replays extra args instead of refusing; (5) a crash during resume deletes the record.
- Run 2's own result file is empty: the old in-memory wrapper passed `-Failovers`, which the new feed script rejects (one-time, from editing the running tools).
- Round r3 (terra): the five faults fixed; item chat: fake-`codex` scenarios, one real recorded stop, snapshot 0.2 s, selftests, gate pass.
- Review (terra, read-only): VERDICT rework, 5 major (`.coord/reports/Loop44b-2-limit-resume-review.review.md`): stale reading from another session can resume early; resume does not check the model against the approval; feed errors read as "not a limit"; unknown reset cannot be resumed even on request; an old timer can resume a second time.
- Round r4 (terra): the five majors and the date fixed. Item chat: `bash -n`, selftests, offline gate; fake-`codex` run of each new rule (real timer wait, cancel on manual resume and newer stop) and all earlier scenarios behave. Open: resume needs the launch's `CODEX_*` settings but the printed command and docs omit them (refuses, safe); a failed snapshot with no earlier stop leaves no record to resume. Not re-reviewed yet.
- Re-review r2 (terra, read-only): VERDICT rework, 3 major; the five earlier majors and the date are fixed. Item chat: (1) a failed snapshot on a second stop keeps the old record, manually resumable on the old reset: real; (2) printed resume command lacks the launch settings: real; (3) failed first snapshot leaves no record: rated minor, nothing can resume wrongly. Stopped before a third fix round for the user.
- Round r5 (terra): re-review faults 1 and 2 fixed; fault 3 documented as a limit. Item chat: `bash -n`, selftests, offline gate, all fake-`codex` scenarios incl. second-stop snapshot failure, timed read-only resume with no launch settings, widened sandbox refused. A different setting typed at resume is now ignored, not refused. No third review (user, "Yes, preview it": item chat's check only).
- Gate (r5, at 1787a074): PASS. `codex-use-check`: "WARN: no successful Codex review run found."
- Difference, within plan: limit detection, stop, alert, no model switch, 2 h timer, one resume, refusals, usage fix.
- Difference, justified: resume reads the launch settings from the record (plan: "same ... settings"); a failed stop record leaves nothing to resume (safer than the plan's wait); files within the Files list.
- Noticed: read-only run lists other chats' edits as changed; offline gate counts no uncommitted files; no early low-usage warning; card over its 4 KB budget; ready check wants a review of the last round even when the user chose none.
- Misses: Approve; env; approve.ps1; files-overlap counted a merged worktree; skip merged worktrees.
- Misses: run 1; plan; Codex; brief required Git Bash the sandbox cannot start; briefs forbid it.
- Misses: run 2; code; item chat fake run; selftests passed while the alert never printed; test the real wrapper.
- Misses: reviews; plan; Codex review; reset, approval and timer rules were not written in the brief; write failure-path rules up front.
- Misses: hand-over; plan; item chat; told the user no further review was needed, but the ready check requires one; read the ready check before offering to skip a gate.
- Review of r5 (terra, read-only): VERDICT rework, 1 major: if deleting the old record fails, it stays and a resume the user asks for could use the old reset. Item chat: real by reading, rare (needs a second limit, a delete failure, an unchanged worktree, an explicit request); no automatic resume results. Stopped before a fourth fix round for the user.
- Round r6 (terra): record retired before every launch, used records refused. Item chat: `bash -n`, selftests, all fake-`codex` scenarios behave except one regression: after a stop whose resume hit a second limit, a later fresh run's first limit waits for the user instead of setting the timer (the retired record's resume count is inherited). Fails safe. No review of r6 yet.
- Misses: r6; plan; item chat fake run; brief kept the old record on a fresh run without saying the next stop must ignore its resume count; state which reader trusts each kept field.
- r6 regression fixed by the item chat (user, "Yes, you fix it"): a stop inherits an older resume count only when it is itself a resume. New selftest case failed before, passes after; `bash -n`, both selftests, all fake-`codex` scenarios behave.
- Review of r6 (terra, read-only): VERDICT rework, 1 major: if the folder snapshot fails at a stop, no record is kept, so no timer and no resume. The r5 review's major is fixed; no other defect found. This is the documented limit from the r2 review. Asked the user whether to accept it.
- Accepted limit: user, 2026-12-08, in the item chat, to "Do you accept that limit instead of fixing it?": "Accept the limit". The limit: a failed folder snapshot at a stop keeps no record, so no timer and no resume; the alert still prints and the run waits for the user.
- Review of r6 after the accepted limit (terra, read-only): VERDICT accept, no new defect. The first r6 verdict (rework) is kept as `.coord/reports/Loop44b-2-limit-resume-r6-first.review.md`. Not run: a real limit stop, a real Codex resume through this script, a timer across app close or sleep.
- Difference, resolved (user, "Yes, add it"): the Plan's "Takeover" line (the chat adds a model and effort recommendation and never takes over without a yes) was in neither the guide nor the scripts; no review caught it; the guide now says it.
- Misses: hand-over; code; item chat; a Plan line for chat behavior had no step or "Done when" row; give every Plan line a step.
- Takeover rule added to `docs/agents.md` (user, "Yes, add it"), one sentence, after the accepted review; not reviewed by Codex. Gate rerun.
- Tidy-up: later commits folded into one tools commit and one records commit; older hashes in this card resolve on local branch `backup/Loop44b-2-limit-resume-pre-tidy`.
- Verdict: accepted.

## Hand test
2026-12-08, user, to "Do these simulated outputs pass your hand test?": "Pass". Shown: limit stop alert, timer and same-session resume, reset over 2 h, changed file (fake `codex`). Not shown: a real limit with a real resume; timer after app close or sleep.
