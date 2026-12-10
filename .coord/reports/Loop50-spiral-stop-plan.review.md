1. **Re-review can suppress a real card failure — major**
Probe: `rg -n 'new major|re-review|newly proven|loss' .coord/reports/Loop50-spiral-stop-plan.md .coord/reports/Loop50-spiral-stop-audit.md`
Output: plan:18 permits a new re-review major only for data loss, acting without the user or safety; audit:48 recommends allowing newly proven serious faults. A fix can introduce a new failure of a card criterion without meeting those exceptions.
Plan line: .coord/reports/Loop50-spiral-stop-plan.md:18; card Request: .coord/tasks/Loop50-spiral-stop.md:17.
Smallest change: allow proven new card-criterion or failure-rule majors found while checking fixes and affected paths; route them through the stop rule.

2. **The proposed coverage check misses its motivating case — major**
Probe: `rg -n 'After|Steps|takeover' .coord/tasks/Loop44b-2-limit-resume.md .coord/templates/item.md`
Output: the historical card has an unnumbered `**After:**` at :40 and its missing takeover step is recorded at :110; the current template also uses unnumbered `**After:**` at :37.
Plan lines: .coord/reports/Loop50-spiral-stop-plan.md:23,39,45. The check explicitly ignores cards with no numbered After lines, so S3 cannot both resemble that case and prove the proposed refusal catches it.
Smallest change: define a numbered, individually checkable format for new plans and migrate the template; specify an S3 fixture derived from the historical omission and show how it maps to that format.

3. **The planned Git fixtures cannot run in the Codex build sandbox as assigned — major**
Probe: `rg -n 'git|Temp|SelfTest|DryRun|untracked' tools/merge-preflight.ps1 tools/approve.ps1 tools/files-overlap.ps1 .coord/templates/item.md docs/agents.md`
Output: preflight SelfTest creates a temp Git repo and commits at tools/merge-preflight.ps1:134-176; approval requires an untracked card on `dev` at tools/approve.ps1:35,48-50; the build brief template says “no ... git” at .coord/templates/item.md:76, and Codex cannot write `.git` at docs/agents.md:89.
Plan lines: .coord/reports/Loop50-spiral-stop-plan.md:43-48.
Smallest change: assign Git-repo setup and S1/S3/S5 real-entry checks to the item chat outside the sandbox; give Codex pure parser fixtures inside its writable worktree and record the external results.

4. **Merged branch does not prove a worktree has no active edits — major**
Probe: `rg -n 'worktree|branch|Get-CardFiles|status' tools/files-overlap.ps1`
Output: :56-63 enumerate worktrees and read their cards; no worktree status is checked. A branch can be merged while its checkout has uncommitted overlapping work.
Plan line: .coord/reports/Loop50-spiral-stop-plan.md:23. Skipping solely on branch ancestry can miss active work.
Smallest change: skip only a proven landed worktree with no relevant uncommitted or untracked work; otherwise count it, and test that case.

5. **The stop and acceptance records have no provenance or bounded meaning — major**
Probe: `rg -n 'Rounds raised|Limits accepted|only the user' .coord/reports/Loop50-spiral-stop-plan.md .coord/tasks/Loop50-spiral-stop.md`
Output: plan:21-22 accepts formatted card text; card:18 reserves raising the limit to the user. No proposed check ties either quote to a user response, defines what limit is accepted, or bounds a raise to a particular further round.
Plan lines: .coord/reports/Loop50-spiral-stop-plan.md:21-22,35. A chat can write a syntactically valid line; the same raise can cover later rounds, and a quote need not identify the unresolved limitation.
Smallest change: require the item chat to record the actual user response, the specific findings accepted or the new round bound, and its source; check the exact round and bound. State that text validation alone cannot authenticate the speaker.

6. **New READY path conflicts with the existing handoff — major**
Probe: `rg -n 'rework|ask-user|accept' .claude/skills/review-task/SKILL.md docs/loop-sessions.md .claude/skills/merge-task/SKILL.md`
Output: review-task:62 routes rework to triage and :64 asks on `ask-user`; loop-sessions:82 permits handover only after acceptance; merge-task:28 requires an accepted Check.
Plan lines: .coord/reports/Loop50-spiral-stop-plan.md:22,51. Preflight alone passing a non-accept verdict does not define how these steps become accepted or how an unresolved `ask-user` is answered.
Smallest change: specify the item-chat transition after a specific user decision, retain the accepted Check requirement, and update the handoff wording where needed.

7. **Observable completion criteria are missing from the plan — minor**
Probe: `rg -n 'Done when|Pass scenario|Item template' .coord/tasks/Loop50-spiral-stop.md .coord/reports/Loop50-spiral-stop-plan.md .coord/templates/item.md`
Output: the Request asks for every “Done when” to be checkable at card:17; plan:26 changes only Check metrics, while the template’s Steps and Pass scenario appear at template:66-68.
Plan line: .coord/reports/Loop50-spiral-stop-plan.md:26.
Smallest change: add template instructions and an example requiring each pass scenario to name an observable result.

**Cleared**

- S2 and S4 use the existing preview SelfTest’s checkout-shaped fixture, which writes temporary files but does not itself need a Git commit; they need a writable build environment. S1, S3 and S5 need the external Git fixture described above. None was run in this read-only review.
- The current fingerprint includes brief and launch context; resume calls the preview approval check at .coord/tools/codex-feed.ps1:426. The plan preserves unchanged fingerprints, but does not yet specify an executable old-OK/resume regression fixture.
- The plan preserves High-tier separate and design review at .coord/reports/Loop50-spiral-stop-plan.md:29. The two-fix wording in docs/agents.md:29 remains consistent with the plan’s two automatic fix runs.
- The later Request refinement limits scripted refusals to proven misses, explaining the plan’s omission of empty-ticket and missing-Run-table refusals. No other missing writable file was established by the read-only probes.
- No implemented `-r4` guard exists to probe for alternate round names; the plan needs tests for aliases and suffixes before that bypass can be ruled out.

VERDICT: rework