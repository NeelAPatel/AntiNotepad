# A45-release-e2e-guides-audit: Fluent, systems, intent and lab ground rules

Card: .coord/tasks/A45-release-e2e.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Role: terra (gpt-6.1-terra medium), read-only. Main checkout on dev: never switch, merge, commit or write files. Read-only git is fine. Never launch or kill AntiNotepad. Do not build or rerun tests (they pass).
A wider run stopped early and was rejected. Give every rule a verdict. Major means a control that does not work, slower show or hide, or visibly broken UI. Claim a violation only with file:line.

## Task
Read all of `docs/design-fluent.md`, `docs/design-systems.md`, every file in `docs/intent/` and `docs/research/control-library/rules/GROUND-RULES.md`. For every rule that applies to the shipped app (list lab-only procedure once as skipped): `source | rule | pass, fail or not checkable | evidence file:line | hand step`.

Final message is the report (never write a file): the table, then failures ranked Major first. End with READY: yes or READY: no - <what is missing>.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Guideline and intent rules | every listed file has verdicts |
