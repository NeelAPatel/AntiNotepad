# Loop44b-1-run-report: see Codex's position and catch halts

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · changes how Codex runs are launched and watched
State: accepted
Branch: `chore/Loop44b-1-run-report` in `.claude/worktrees/chore/Loop44b-1-run-report` (created at Approve)
Overrides: user, 2026-12-07: Loop44 uses a grouped interview chat plus one build chat per item (overrides "one chat per item"); no umbrella branch; items land on `dev` one by one in letter order; loop version 6.1.0. Order: interview, walkthrough/spike demo, rethink, finalize, user approves, interview chat starts build chats.
Director: Loop Hub 7 local_1ff250bf-1e9d-4c1e-bc09-a2814ac43300

## Children
None.

## Request
Split (user, 2026-12-07): everything about usage limits, the timed restart and resume moved to `Loop44b-2-limit-resume`; running parts, set review, approval per set and save points to `Loop44b-3-sets-and-parts` (user, to Loop Hub 7: "Yes, own item").
User, 2026-12-07, verbatim:
- "Only when I ask." "Before invoking codex, present codex's plan of action in a table that summarizes how it will work, including subagents' work criteria where possible... just enough for us to know its position in space. Level 1 check: Show the table back in chat... Level 2 check logs/changes over time... Level 3 check in chat directly. One of these levels must be used to figure out if its crashed or halted, preferably Level 1/2"
- "Alert and keep running. Idea is for claude to be proactive with alerts to avoid wasting token % usage"
- "Script records it." "i will ask for a planned demo before i approve"

Wanted:
1. **Before launch:** one headed "Plan for approval" table (absorbs Loop37 part 3, Hub 2026-12-07): Codex's steps and each subagent's criteria, model, effort, run count, fallbacks; with **Set** and **Part** columns (design: `.coord/research/loop44-sets-and-parts.md`); rendered outside a code block; the recorded OK still matches.
2. **During:** the wrapper (not Codex) writes progress from Codex's event feed, using numbered step markers that our prompt asks for, taken from the plan table; progress shown only when asked. Levels 1 to 3 as above. No finish hook. Unticked steps: result says "incomplete".
3. **After:** short result (under 40 lines): verdict, failing checks, files, open questions; time, retries, usage.
4. **Alerts, unprompted, only for trouble:** silent (about 10 min, a guess), crash, same error twice (limit alerts: Loop44b-2). Never stop a run for silence.

- **Usage is always shown as REMAINING** (all of Loop44; user, 2026-12-08, relayed from the 44a chat: "ensure thats built into Loop44"; "I personally prefer Remaining statistics"). Percent left = 100 - used, with reset times. Codex session records and Claude's page give percent used, so convert.
- User, 2026-12-08, this chat: "If its about  usage alerts, im more concerned about the 5h usage than weekly". Show the 5-hour limit first; weekly second.
- **Must not change:** model and effort approval before any launch; sandbox limits.
- **Spike / Findings must prove:** to-do list appears in `codex exec --json`; an alert can wake the chat without ending the run (if not, ask, do not switch to stopping); read-only audits work.
- **Done when:** each of 1 to 4 is shown on a real or simulated run.

## Findings
Spike 2026-12-07 (`.coord/reports/Loop44-g1-spike.md`): no built-in to-do list in the feed. A checklist printed in Codex's messages did appear, read-only too. Point 2 needs that instead: step markers come from our prompt.
Alert-while-running, 2026-12-08, fake run, no Codex: a second background watcher exited on 20 s silence, woke the idle chat, and the run kept going. One alert per watcher (start it again to keep watching). Not tested: real Codex run, app closed or PC asleep.

Audit 2026-12-08 (`.coord/reports/Loop44b-1-run-report-audit.md`):
- **Kind:** process. **Now:** preview prints plain lines; the wrapper saves a text log, no progress, no short result, no silence or repeat alerts, no usage left.
- **Risk:** the limit search that triggers failover reads the log; other log readers use only name and write time. The feed has warnings typed `error` and a noisy line on every command, so repeats count failed commands, not text.
- **Conflict:** `docs/agents.md` (Loop4, 2026-10-31, user "fix these and merge") says stop a run on a repeated environment error; the Request (2026-12-07) says alert and keep running. User, 2026-12-08: "Alert, keep running". The old rule is replaced.

## Plan
Detail: `.coord/reports/Loop44b-1-run-report-design.md`.
- **After:** a headed "Plan for approval" Markdown table with Set, Part, Step; progress from the event feed on request; a short result after each run; a watcher that alerts on silence or a repeated failure and never stops a run; usage shown as left.
- **Expected time:** over an hour (one build, one review, hand test).
- **Must not change:** model and effort approval, fingerprint inputs, sandbox, failover, timeout, `.last.md`, `usage.tsv`, exit codes.
- **Scope questions:** none open (conflict answered above). `docs/agents.md` drops "stops the run" for "alert and keep running".
- **Test plan:** selftests of preview and the new feed script (table, unchanged fingerprint, ticks, incomplete, each alert, no false alarm on warnings, remaining = 100 - used). Not visible in the app.
- **Gates:** gate -Offline (loop-lint on the wrapper and docs); both selftests run by hand (the gate does not run them); Codex review, which also is the first real run through the new wrapper.
- **Needs from you:** approval; OK for each Codex run; planned demo if wanted.

## Files
- `.coord/tools/codex-run.sh`
- `.coord/tools/codex-preview.ps1`
- `.coord/tools/codex-feed.ps1`
- `docs/agents.md`
- `.coord/templates/item.md`
- `.coord/templates/round.md`

## Contracts
None (tooling).

## Approve
User, 2026-12-08, after the demo, to "Approve the Loop44b-1 plan as shown?": "Approve"

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | `codex-feed.ps1`: status, result, watch, fixtures | its `-SelfTest` passes |
| 1 | A | 2 | main | wrapper: event feed, step request, result on exit | `CODEX_DRY=1` works; failover unchanged |
| 1 | A | 3 | main | preview becomes the approval table | its `-SelfTest` passes, fingerprint inputs unchanged |
| 1 | A | 4 | main | `docs/agents.md` and the two templates | matches the design |
| 1 | A | 5 | main | checks | both selftests and offline gate pass |

## For Codex
Role: terra, because it is a normal build across a few loop scripts. Work folder: the Branch line's worktree. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, this card, then `.coord/reports/Loop44b-1-run-report-design.md`.
- Build the design for the Files above only. Never run `codex`; test with fixture feeds. Never launch or kill AntiNotepad; offline only.
- Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task Loop44b-1-run-report -Offline`.
- Done means: the five Steps' "Done when" hold.

Report `.coord/reports/Loop44b-1-run-report.md`, short: 1 Summary; 2 Change list; 3 Behavior changes; 4 Out-of-scope files; 5 Plan deviations; 6 Checks run; 7 Not checked.

## Check
- Runs: terra (ended early, 3 of 5 steps not started); r2 gpt-6-luna xhigh (built the rest); r3 gpt-6.1-terra medium (user's choice; fixed five bugs found by probing r2 with a real recorded feed: no silence alert, usage always unknown, times off by the UTC offset, repeat alert on every restart, watcher quitting on an older log).
- Item chat, 2026-12-08, after r3: `bash -n`, both `-SelfTest`, offline gate pass; probes on the real recording and on watcher cases pass; wrapper run end to end with a fake `codex` (silence alert while the run continued, ticks, "incomplete", one result per tier on limits).
- Known gaps: a watcher started after its run ended waits for the next run instead of exiting; status marks print garbled when piped. `/deslop` not run; folded into the review.
- Codex review (user: "Yes run review"; gpt-6.1-terra medium, read-only, first real run of the new tools): table, step ticks 3/3, short result and quiet watcher exit worked on real output. Findings: failover log has no exit record (high); missing feed reports "finished", restored file not listed, watcher never exits after a finished run (medium); state files left, garbled marks (low). Item chat adds: run number counts only the exact task name; goal cell cut off. Fix round r4 (user: "Yes, fix them"; terra medium): all eight fixed. Item chat after r4: `bash -n`, both `-SelfTest`, offline gate, real-recording and watcher probes, fake-`codex` end to end all pass; run number reads 7.
- Left after r4: preview usage reads "unknown" when the newest Codex session file has no reading yet (seen once); a watcher gives up on a relaunch of a finished task if the new log takes over 5 s (launch check measured 0.5 s); with no log at all it waits.
- No second review of r4.
- Usage "unknown" gap: fixed by the item chat (user: "Yes, you fix it", cheaper than a Codex round). Root cause: the preview read only the newest session file, and a just-started session has no reading (inferred; reproduced by a fixture, which failed before and passes after). Upstream: any Codex session starting. Downstream: the usage line shown before approval. Checked: both selftests, offline gate, live preview. Not checked: the live empty-file moment; no separate review.
- Status now says whether the run ended (user: "Yes, add it", done by the item chat). Root cause: status showed only the age of the last event, so an ended run read as halted. Upstream: the wrapper's exit record. Downstream: the user's Level 1 and 2 checks. Checked: new selftest case (failed before, passes after), both selftests, offline gate, the real review log. Not checked: no separate review.
- Run number for a round review counted only that round (user: "Fix, then review", done by the item chat). Root cause: only one name suffix was stripped. Upstream: names like `-r4-review`. Downstream: the preview's run number. Checked: new selftest case failed before, passes after.
- Final review (user: "Fix, then review"; terra medium): VERDICT rework. Major: the wrapper's own start record is searched for limit words, so a task or folder named with "quota" turns any failure into model failover. Item chat reproduced it with a fake `codex` (crash: two retries, exit 4 instead of 101). Fixed by the item chat (user: "Fix and re-review"): the limit search skips the wrapper's own records. Root cause: the new start record put task name and paths into the searched log. Upstream: item names and folder paths. Downstream: model failover, usage spent, exit code. Checked: fake `codex` crash in a quota-named task now exits 101 with no failover, a real limit message still fails over, selftests, gate. Note: the older plain-text log already echoed the prompt and work folder, so the wrapper could do this before too; Codex's own output lines are still searched (for Loop44b-2).
- Simulated runs with a fake `codex` (2026-12-08): silence alert, repeated-failure alert (run kept going), crash (verdict failed, exit 101), incomplete, limit failover.

- Re-review (terra medium, read-only): no proven findings, VERDICT: accept (`.coord/reports/Loop44b-1-run-report-r4.review.md`). Gate offline: PASS.
- `codex-use-check`: "WARN: no successful Codex review run found." (it looks for the `reviewer` role; reviews ran as `terra`, not Sol).
- Plan bounds: the six changed files are in Files; usage reading, "run ended" line, run count and limit-search fixes are **within plan**. Claude wrote those four small fixes with the user's OK each time.
- Noticed (proposals): preview takes the newest-modified session with a reading, which may not hold the newest reading; Codex's own output lines can still trip the limit search (Loop44b-2); no early warning for low 5-hour usage (not asked yet).
- Not checked: an alert on a real Codex run; an alert with the app closed; a real usage limit.
- Verdict: accepted
- Open, not READY: `merge-preflight -Ready` fails only on the STATUS row (main checkout still says "building"). The item chat sits in the worktree and cannot edit it; user, 2026-12-08: "no, just finish working on the task at hand for now. I'll talk to loophub about how to handle this specific discrepancy".

## Hand test
User, 2026-12-08, after seeing the four views on real and simulated runs (and the added "run ended" line), to "does the hand test pass, for all four asks?": "Passes"
