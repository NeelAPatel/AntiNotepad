# Loop52-intent-library-plan-review: pitfall review of the Plan

Card: .coord/tasks/Loop52-intent-library.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Role: terra (gpt-6.1-terra medium), read-only. Main checkout on `dev`: write nothing, never switch, merge or commit; read-only git commands are fine. Never launch or kill AntiNotepad.

Read the card, then the sources its Plan relies on. Attack the Plan (`/pstack:interrogate` style). Judge only:
1. Contradictions inside the card, or with `docs/planning.md`, `AGENTS.md`, the gate or loop-lint as they are today. Name the command each rule relies on and whether it enforces it.
2. Each "Never" and "only/every" line against today's behavior and files.
3. After 4: for each of the ten names, the tracked source (file:line) and whether the meaning matches it. List any with no tracked source.
4. Weak or unrunnable scenarios (they must be runnable in a Codex sandbox without ports or a browser).
5. Files missing from the list (other places that define the Like line or card fields).

## Final message: the report
Never write a file. Findings as `major` or `minor`, each with file:line and the smallest wording fix. End with `VERDICT: accept` or `VERDICT: rework`.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Review the Plan on points 1 to 5 | report ends with a VERDICT line |
