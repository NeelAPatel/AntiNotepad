# A45-release-e2e-contract-audit: every rule in the design contract

Card: .coord/tasks/A45-release-e2e.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Role: terra (gpt-6.1-terra medium), read-only. Main checkout on dev: never switch, merge, commit or write files. Read-only git is fine. Never launch or kill AntiNotepad. Do not build or rerun tests (they pass).
A wider run stopped early and was rejected. Give every rule a verdict. Major means a control that does not work, slower show or hide, or visibly broken UI. Claim a violation only with file:line.

## Task
Read all of `docs/design-contract.md`. For every rule (group only rules that share one check): `section | rule | pass, fail or not checkable | evidence file:line | enforced by (script, selftest or nothing) | hand step`.

Final message is the report (never write a file): the table, then failures ranked Major first. End with READY: yes or READY: no - <what is missing>.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Design contract rules | every section has a verdict |
