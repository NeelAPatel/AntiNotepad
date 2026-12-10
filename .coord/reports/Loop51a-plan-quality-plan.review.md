**Major findings**

1. **The early yes does not satisfy today’s plan-review launch rules.** After 2 says one yes covers both read-only runs, but lean rule 2 requires the user to see each brief’s Steps in `codex-preview.ps1 preview` before launch; [docs/agents.md:11](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/docs/agents.md:11>) also requires an OK for the fingerprinted brief, and changed briefs require a new preview and OK. The plan-review brief does not yet exist when planning opens. The proposed Files omit `docs/agents.md`. [Card:34](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tasks/Loop51a-plan-quality.md:34>), [loop:58](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/docs/loop.md:58>).
   
   **Fix:** Specify when each preview and fingerprinted OK is recorded, what the early yes authorizes, and how a changed review brief is handled; reconcile `docs/agents.md`.

2. **The waiting handoff does not define whether the plan is approved or when approval creates a branch.** After 7 treats “wait” as an answer at Approve, while [approve.ps1:96](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/approve.ps1:96>) checks only that the section is filled and then creates a worktree and commits the card. A literal `wait` could therefore satisfy the script without being approval. The plan does not say who resumes it or whether changed plan lines return to the user. [Card:39](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tasks/Loop51a-plan-quality.md:39>), [next-task:78](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/skills/next-task/SKILL.md:78>).
   
   **Fix:** Define `wait` as a non-approval, keep the card untracked, name the resume trigger and require the user’s approval of any materially changed plan before `approve.ps1` runs.

3. **The freshness procedure can silently bless stale work.** For `Planned on: <valid old commit>`, After 6 checks only that the commit exists; After 7 says to list commits touching Files and update the SHA, but does not require ancestry, handle a failed comparison, dirty or untracked inputs, deleted or renamed files, or explain how changed lines affect approval. A known commit is not proof that the plan is current. [Card:37](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tasks/Loop51a-plan-quality.md:37>), [audit:45](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/reports/Loop51a-plan-quality-audit.md:45>).
   
   **Fix:** Define the read-only Git commands, target dev revision, ancestry and dirty-file handling, and refuse to advance the SHA until the affected plan and approval are resolved.

4. **The Files check lacks a complete grammar, so mixed cards can still pass into a gate failure.** For example:
   
   ```text
   ## Files
   - `tools/a.ps1`
   Also change `tools/b.ps1`.
   ```
   
   Scope’s command in `tools/gate.ps1` recognizes the first entry only; if `b.ps1` is changed, Scope fails on the item branch. The planned check says it refuses a path the gate cannot read, but does not define how prose, multiple paths on one bullet, comments, headers or paths in descriptions are distinguished. A simple reuse of the gate’s matcher cannot discover the omitted second path. [Gate:475](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/gate.ps1:475>), [card:38](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tasks/Loop51a-plan-quality.md:38>).
   
   **Fix:** Define accepted Files-line syntax and reject ambiguous path-bearing lines; test mixed valid and invalid entries and report the offending line.

5. **The check does not establish that a cited step is executable or that preview will accept the build.** For example, an After line can be cited by `| 1 | A | 1 | terra:medium | After 1 | TBD |`; today’s `Get-UncoveredAfter` counts the citation without validating a runnable pass scenario. Likewise, a card can pass the proposed checks with `For Codex: never run git`, although the required gate reads Git. The preview also checks work folder, fingerprint and launch bounds beyond the proposed card checks. [Approve:32](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/approve.ps1:32>), [gate:227](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/gate.ps1:227>), [agents:11](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/docs/agents.md:11>).
   
   **Fix:** Add concrete pre-Approve preview and semantic-review steps, with examples for contradictory Git instructions and unusable Steps; describe the parser as a format check, not proof of build readiness.

6. **The specified check command cannot be implemented literally without changing the existing parameter contract.** `tools/approve.ps1 -Task <ID> -Check` omits `-Prefix`, which is currently mandatory before any mode runs. Normal approval must continue to require it. [Card:38](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tasks/Loop51a-plan-quality.md:38>), [approve:3](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/approve.ps1:3>).
   
   **Fix:** Specify a separate parameter set for `-Check`, or include `-Prefix` in its command and tests; preserve existing approval behavior.

7. **“Always” changes the Low-tier workflow without resolving the Request’s cost constraint.** After 3 mandates a Codex `/pstack:how` walkthrough for every item, whereas today Low uses the item chat’s own scout and Medium/High use the `codex-run.sh quick …-audit` run. A mandatory extra run for every small idea may be deliberate, but the card also says a pstack step must never run for show and does not give a Low-tier pass case or explain whether the walkthrough replaces the scout. [Card:18](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tasks/Loop51a-plan-quality.md:18>), [card:35](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tasks/Loop51a-plan-quality.md:35>), [next-task:45](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/skills/next-task/SKILL.md:45>).
   
   **Fix:** Decide whether Low requires a separate run or can satisfy the walkthrough in its scout, and add a concrete Low-tier scenario and launch command.

8. **Several changed rules have surviving instructions outside Files.** `docs/agents.md` retains the launch-approval contract and makes plan advice optional; `docs/playbook.md` says answering Approve leads directly to `approve.ps1`; the wiki describes the existing Findings route. The audit itself identifies these restatements, but the card neither includes them nor specifies which remain authoritative. [Agents:6](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/docs/agents.md:6>), [playbook:15](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/docs/playbook.md:15>), [wiki:44](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/docs/wiki/Who-Does-What.md:44>).
   
   **Fix:** Inventory the actual conflicting restatements and add necessary edits to Files, or explicitly preserve and reconcile their rules.

**Minor findings**

9. **Waiting cards are visible but not counted as waiting by the existing counter.** `roadmap-data.ps1` reads the card’s State text, including from an untracked card, but `Get-LoopCounts` recognizes a fixed list that excludes `waiting to launch`. Thus a card left for days can appear in Roadmap while being absent from the six-waiting warning. Whether it *should* count is not decided. [Roadmap:329](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/roadmap-data.ps1:329>), [loop-common:66](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/loop-common.ps1:66>).
   
   **Fix:** Define the row, card and counter behavior for this state and test it, or explicitly document that the warning excludes it.

10. **The historical Files examples need different expectations.** [Loop50’s list](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tasks/Loop50-spiral-stop.md:44>) has `Codex:` and a descriptive `Claude before launch` header and should pass the Files-format and protected-path portions. [Loop49’s list](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tasks/Loop49-codex-first-routing.md:64>) is gate-readable but places protected paths without that header, so the new rule correctly refuses it unless ownership is added. Both old cards also lack the new SHA, so neither should be expected to pass the whole new check unchanged.
    
    **Fix:** Add separate parser fixtures for header acceptance, protected-path ownership and legacy cards without `Planned on`.

11. **Read-only and offline verification are underspecified.** The proposed `-Check` must write nothing, but the existing full `tools/gate.ps1 -Offline` writes a report and may create build files; its Offline switch disables NuGet audit, not restore or network access generally. The proposed parser selftest covers only a–d, while the template example and real-card scenario do not prove the command never writes under failure paths. [Gate:265](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/gate.ps1:265>), [gate:285](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/gate.ps1:285>), [card:47](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tasks/Loop51a-plan-quality.md:47>).
    
    **Fix:** Test `-Check` success and refusal paths for filesystem and Git changes separately from the writing gate, and define an actually offline gate environment with dependencies already available.

This is a source review; I did not run the proposed check or writing selftests. The proposal is within the stated planning-process Request in broad terms, but the mandatory Low-tier run and staging restrictions need explicit justification and examples.

VERDICT: rework