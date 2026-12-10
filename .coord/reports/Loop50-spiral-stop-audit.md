The records support a stop-and-re-plan trigger for repeated failures, but they do **not** support a hard round cap as a safe way to reach READY. Loop44b-2’s later rounds found real faults in the recovery path, including one introduced by a fix.

**1. Replay**

“Earlier” means present before the review that found it; “fix path” means caused or exposed by the preceding repair. Where the timing cannot be established, it is marked unknown.

| Item and round | Findings, cited requirement, and class |
|---|---|
| Loop44a r2 → r3 fix | Four probe findings, including a guard allowing a non-director and a warning invisible to the user; the r3 brief spells out the required behavior. Earlier checks missed them. .coord/tasks/Loop44a-directors-table-r3.md:13 |
| Loop44a r3 review → r4 fix | Unreadable card allowed a guarded command; retired card director resolved to the wrong role. The third major, dirty-list handling, was accepted by the item chat as within Plan. The wrong director violated the r2 brief; the guard violated the safety requirement. Earlier checks missed both accepted faults. .coord/reports/Loop44a-directors-table-r3.review.md:4; .coord/tasks/Loop44a-directors-table.md:110 |
| Loop44a r4 review | Accept; two faults fixed. .coord/reports/Loop44a-directors-table-r4.review.md:7 |
| Loop44b-1 r2 → r3 fix | Five faults appeared on a real recorded feed despite fixture tests: silence alert, usage, time offset, repeat alert and watcher behavior. The Plan required progress and alerts; earlier tests missed them. .coord/tasks/Loop44b-1-run-report.md:44; .coord/tasks/Loop44b-1-run-report.md:84 |
| Loop44b-1 first review → r4 fix | Six proven findings were scored; the card lists missing exit record, false “finished,” omitted restored file, watcher exit and two lower-severity findings, plus two item-chat findings. Plan required honest results and watcher behavior; the full individual review record is not in the records. .coord/tasks/Loop44b-1-run-report.md:87; .coord/lessons.md:38 |
| Loop44b-1 final review → fix | A task or path containing “quota” caused failover on a crash, breaking the unchanged failover contract. The new start record exposed the issue; related exposure predated it. .coord/tasks/Loop44b-1-run-report.md:93; .coord/tasks/Loop44b-1-run-report-review.md:18 |
| Loop44b-1 re-review | Accept. .coord/reports/Loop44b-1-run-report-r4.review.md:5 |
| Loop44b-2 first review | Five majors: stale reset evidence, unchecked model, swallowed handler errors, unknown-reset refusal and repeat timer. They broke same-model, wait-for-user or one-auto-resume bounds. Plan details for reset, approval and timers were missing from the brief; earlier checks missed the faults. .coord/reports/Loop44b-2-limit-resume-review.review.md:5; .coord/lessons.md:18 |
| Loop44b-2 re-review | Three majors: stale second-stop record, omitted launch settings and initial snapshot failure. The user later accepted the initial-snapshot limitation. The first two concern the preceding fix’s recovery and approval paths. .coord/reports/Loop44b-2-limit-resume-review-r2.review.md:3; .coord/tasks/Loop44b-2-limit-resume.md:92 |
| Loop44b-2 r5 review | Failed deletion left the old stop resumable: incomplete repair on the same record lifecycle, violating the second-stop wait rule. .coord/reports/Loop44b-2-limit-resume-r5.review.md:5 |
| Loop44b-2 r6-first review | The deletion fix could lose the stop on snapshot failure, breaking the timer-and-resume requirement; made by the fix, same component. Subsequent review accepted. .coord/reports/Loop44b-2-limit-resume-r6-first.review.md:3 |
| Loop46 reviews 1–3 | Rework and fixes recorded; individual findings, cited rules and causes are **not in the records**. .coord/tasks/Loop46-reply-format-lock.md:75 |
| Loop46 review 4 | Accept, no retained findings. .coord/reports/Loop46-reply-format-lock.review.md:3 |
| Loop47 review 1 | Card records four majors: handoff conflict, preview OK, observable test and trial failure rule; the first review report is not in the records. .coord/tasks/Loop47-lean-text.md:69 |
| Loop47 review 2 | Two majors: handoff conflicted with linked session rules outside Files; review could be retired before both trials passed. Both cite Plan After. The first was a cross-file continuation of review 1; timing of the second is unknown. .coord/reports/Loop47-lean-text-r2.md:3 |
| Loop47 review 3 | Two majors: fix-run permission conflicted with launch prohibition, and self-review permitted minor fixes against the severity rule. Both cited Plan stopgap rules; whether introduced by a fix is not established. .coord/reports/Loop47-lean-text-r3.md:5 |
| Loop47 review 4 | Accept. The card also contains older notes saying final review was skipped; its later review sequence and the r4 report record acceptance. .coord/tasks/Loop47-lean-text.md:68; .coord/reports/Loop47-lean-text-r4.review.md:5 |
| Loop49 review → wording fix → re-review | Plan’s environment-failure instruction said “resume,” but the wrapper resumes only limit stops. Plan review should have caught the mismatch; re-review accepted. .coord/reports/Loop49-codex-first-routing.review.md:5; .coord/lessons.md:14 |

**2. Repeated mistake classes**

- **Failure paths and real inputs missed by checks:** Loop44a unreadable card and stale director; Loop44b-1 real feed and quota path; Loop44b-2 deletion and snapshot failures. .coord/tasks/Loop44a-directors-table.md:112; .coord/lessons.md:23; .coord/reports/Loop44b-2-limit-resume-r5.review.md:5
- **Plan or brief omits a needed behavior or conflicts with its caller:** Loop44b-2 reset and takeover details; Loop49 resume instruction; Loop47 linked handoff rule. .coord/lessons.md:18; .coord/lessons.md:21; .coord/reports/Loop47-lean-text-r2.md:3
- **Related instructions drift across files:** Loop47 handoff and severity conflicts; Loop49 old role wording missed two docs. .coord/reports/Loop47-lean-text-r3.md:5; .coord/lessons.md:13
- **Sandbox assumptions break execution:** Loop44b-2 Git Bash; Loop49 protected directories. .coord/lessons.md:10; .coord/lessons.md:16

**3. Candidate stop rules**

Numbers below are *observed rounds potentially interrupted*, not proven net savings. A re-plan may need later fixes and reviews. Under today’s preflight, every stopped rework needs a subsequent accepted review—or an explicit user-directed change to that requirement—before READY.

| Item | (a) Two fix runs | (b) Stop if majors do not shrink | (c) First review exhaustive; re-review fixes and changed paths | (d) Plan cause fixes card | (e) Same component twice → re-plan |
|---|---|---|---|---|---|
| Loop44a | Could stop before r4 depending on whether earlier probe repairs count; guard and director faults remain. Net savings unknown. | No comparable sequence of major counts; unknown. | Could retain r4; no proven saving. | No demonstrated saving for the two code faults. | No demonstrated trigger across review rounds. |
| Loop44b-1 | Count depends on inclusion of small item-chat fixes; could stop before quota repair, leaving wrong failover. | Counts and severities differ; unknown. | Earlier contract review might find quota; cannot guarantee it. Excluding it later would leave real wrong failover open. | No demonstrated plan-cause saving. | Watcher findings recur, but whether consecutive reviews concern the same component is not established. |
| Loop44b-2 | Stops before part of recovery chain; stale or lost stop remains until re-plan and repair. | 5 → 3 → 1 → 1: triggers at r6-first, after snapshot-loss fault is found; no later recorded rework saved. | Recovery and fix-created faults remain eligible; no proven saving. | Better brief could avoid omissions, but code faults still need fixes. | Triggers on recovery in consecutive reviews; moves remaining work into re-plan, does not establish net savings. |
| Loop46 | Stops before at least one recorded fix round; faults and savings unknown because findings are lost. | Unknown. | Unknown; exhaustive discovery cannot be verified. | Unknown. | Unknown. |
| Loop47 | Could stop before later recorded fixes; conflicting rules remain until resolved. | 4 → 2 → 2: triggers at r3, with two real conflicts open. | Could prevent an unrelated late hunt only if all earlier faults were actually found; unknown. | Might route wording/Plan conflicts to card work, but conflicting shipped text still needs correction. | Handoff repeats in r1/r2; re-plan that linked rule, with no proven net round saving. |
| Loop49 | No trigger: one review rework and accepted re-review. | No trigger. | Matches the recorded re-review; no saving. | Correct the Plan and conflicting wording; no proven review saved. | No trigger. |

**Recommended definition:** First review reports every proven in-scope major found, with its criterion and evidence. Re-review checks those fixes, affected paths and any newly proven serious fault; never suppress a real fault merely because it was missed earlier. If consecutive rounds revisit the same failure path, or the same fault remains unresolved, stop automatic fixing and re-plan that path with a concrete failing scenario and ownership. Ask the user for a material scope, risk or authorization decision; otherwise carry out the approved re-plan.

Its weakness is that “same path” needs judgment, and a re-plan can add work. It does not promise a fixed number of rounds. READY still requires the latest accepted review and other existing gates; re-planning is a stop, not acceptance. tools/merge-preflight.ps1:294

**4. Fix level and refusal evidence**

- **Failure paths:** Prefer one owner and a clear lifecycle for stop records, followed by behavior tests for delete, snapshot and repeated-stop failures. Architecture alone cannot prove OS failure behavior. Failing case: Loop44b-2 r5 deletion failure, .coord/reports/Loop44b-2-limit-resume-r5.review.md:5.
- **Cross-file instruction drift:** Prefer one source of truth for repeated rules; test exact links and structured references. A script cannot reliably decide whether free-form instructions conflict, so semantic comparison remains a review rule. Cases: Loop47 handoff and fix-run conflicts, .coord/reports/Loop47-lean-text-r2.md:3; .coord/reports/Loop47-lean-text-r3.md:5.
- **Plan line without a step:** A structured Plan-to-step reference can be refused at approval; free-text semantic matching alone cannot prove coverage. Failing case: Loop44b-2 takeover line, .coord/tasks/Loop44b-2-limit-resume.md:109. Verify the historical card fails for the missing mapping before changing the script.
- **Sandbox-impossible brief:** Refuse known, structured incompatible requirements at preview; leave ambiguous prose for human judgment. Cases: Loop44b-2’s original Git Bash requirement and Loop49 protected-directory edits, .coord/lessons.md:10; .coord/lessons.md:16. The corrected r2 brief explicitly delegates Bash to the item chat: .coord/tasks/Loop44b-2-limit-resume-r2.md:16.
- **Overlap:** Exclude a worktree only after proving its item is landed; do not exclude all parked or stale trees. Failing case: merged worktree counted for Loop44b-2, .coord/lessons.md:15.
- **Empty Ticket field / missing Run table:** No recorded failing case found. Do not claim either refusal is justified by this replay.

**5. Blast radius**

These are proposed safety facts, **unproven**: no fixtures or selftests ran in this read-only audit.

| Change | Callers and safety fact to prove in Build |
|---|---|
| `merge-preflight.ps1` | Item READY: .claude/skills/review-task/SKILL.md:95 and .claude/skills/ready-task/SKILL.md:11; director and umbrella merge: .claude/skills/merge-task/SKILL.md:16, :41; fixture consumer: tools/umbrella-mock.ps1:105. Safety: re-plan never converts unresolved rework into acceptance, including umbrella and High cases. Build proof: extend and run `pwsh -NoProfile -File tools/merge-preflight.ps1 -SelfTest` and `pwsh -NoProfile -File tools/umbrella-mock.ps1`, with failing-before cases. |
| `approve.ps1` | .claude/skills/next-task/SKILL.md:80; docs/loop.md:19; .claude/skills/merge-task/branches.md:23. Safety: the new check rejects an actual missing mapping before any branch or worktree mutation, while valid and explicitly supported cards pass. Build proof: isolated fixture invoking `approve.ps1 -DryRun` on the historical missing mapping and valid cards. |
| `files-overlap.ps1` | tools/approve.ps1:63. Safety: landed worktrees are excluded without excluding active overlapping work; errors remain failures. Build proof: isolated Git-worktree fixture through `approve.ps1 -DryRun` and `files-overlap.ps1`, covering merged, active and Git-error cases. |
| `codex-preview.ps1` | Interactive preview and OK: docs/agents.md:11; launch check: .coord/tools/codex-run.sh:55; resume approval: .coord/tools/codex-feed.ps1:426. Safety: a refusal is applied consistently at preview, OK, launch and resume without invalidating a legitimate recorded approval. Build proof: extend and run `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 -SelfTest` plus an isolated wrapper/resume fixture. |
| `review-task`, `merge-task`, `next-task` | Item workflow invokes review via .claude/skills/next-task/SKILL.md:43; review invokes READY at .claude/skills/review-task/SKILL.md:95; director invokes preflight at .claude/skills/merge-task/SKILL.md:41. Safety: all three agree on stop, re-plan, authorization and accepted-review handoff. Build proof: scripted fixture walking those actual entry points and checking their output and verdicts; the exact fixture command is not yet defined. |

**6. Wording places**

- `docs/loop.md:58`, `:59`, `:60`, `:61`, `:62`, `:65`, `:66`, `:69`: authorization, fix limits, review count, severity, trials and step-up.
- `docs/agents.md:29`: two automatic fix runs; `docs/agents.md:11`: preview fallback.
- `.coord/templates/item.md:78`, `:79`: self-review and major limits; `.coord/templates/review.md:21`: severity.
- `.claude/skills/review-task/phases.md:30`: round counting and fourth-round approval; `.claude/skills/review-task/SKILL.md:62`: triage; `:87`: launch wording.
- `.claude/output-styles/antinotepad.md:32`: displayed `fix 1/2`.
- `.agents/skills/lens-review/SKILL.md:48`: severity labels.
- `AGENTS.md` names review and merge roles but does not itself state a numerical fix or review limit.

**7. Measure**

**Comparable as a controlled before/after measure? No.** The items are Medium but mix text and scripts, different review scopes, user-directed extra changes, and lost reports. Scores also mix fix runs and review rounds. A raw average could reward stopping with faults unresolved. .coord/lessons.md:31

Loop50 can honestly report the recorded per-item counts and missing records, then measure future items using a fixed definition: review verdicts, fix runs, unresolved majors at stop, accepted READY, and later misses. Checklist question 4 requires counting failed or incomplete runs; question 7 requires confirming each intended review and fix actually occurred. There is no valid post-Loop50 number yet.

**Is Loop44z-check-scope needed first for this measure? No, not from its card.** It addresses avoiding app builds for checking-script-only changes, not establishing a review-round baseline. The Loop50 card says it follows a baseline and Trial A; whether another named trial supplies that baseline remains unresolved. .coord/tasks/Loop44z-check-scope.md:21; .coord/tasks/Loop50-spiral-stop.md:31

**8. Skills by phase**

- **TDD — Plan/Build:** reproduce Loop44a’s unreadable-card refusal before its fix, then pass the same behavior check. .coord/reports/Loop44a-directors-table-r3.review.md:4
- **Blast radius — Findings/Plan:** trace Loop47’s linked session rule before changing handoff wording; test the actual linked workflow. .coord/reports/Loop47-lean-text-r2.md:3
- **Prove it works — Check:** run Loop44b-1’s actual wrapper against a real recorded feed; fixture selftests had passed while five faults remained. .coord/lessons.md:23
- **Correct — retrospective and Plan:** replace repeated copied rules with one owner or an enforceable check; Loop47’s handoff conflict and Loop49’s missed old role wording are concrete cases. .coord/reports/Loop47-lean-text-r2.md:3; .coord/lessons.md:13

**9. Questions only the user can answer**

- What material risk or scope change should require your decision rather than an item chat’s re-plan?
- Should a stopped item ever reach READY through an explicit user-accepted limitation, and what evidence should that acceptance require?

No files were written and no app or selftest was run. The remaining gaps are the lost findings, exact safe round savings, a complete caller/wording inventory, and executable proof commands for every proposed change.

READY: no - complete the caller and wording inventory and establish the unresolved per-rule counterfactuals where the records permit; lost findings remain unavailable.