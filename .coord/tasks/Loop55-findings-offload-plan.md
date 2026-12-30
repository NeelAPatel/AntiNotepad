# Loop55-findings-offload-plan: review the Plan before Approve

Card: .coord/tasks/Loop55-findings-offload.md

Role: terra (gpt-6.1-terra medium), read-only, because this is the Plan pitfall review of a Medium item.
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad
Main checkout on `dev`. Never switch, merge, commit or write any file. Never launch or kill AntiNotepad.

Read `AGENTS.md`, the card, `.coord/research/findings-offload-plan-2026-12-30.md`,
`.coord/reports/Loop55-findings-offload-audit.md`, then only the files you need to prove a claim.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Challenge the Plan's After lines against today's scripts and rules | Each finding names an After line and file:line |
| 1 | A | 2 | terra:medium | Weak scenarios, missing files, smaller alternative | Report ends with READY |

## Answer
Challenge, do not praise. Find: After lines that contradict each other or existing rules; files missing from `## Files`;
scenarios that would pass on a broken build; how `scout`, the early yes, `repro` or the two recommendations would fail
in real use; anything that can be cut and still meet the Request. Mark each finding MAJOR or MINOR with evidence and the
one-line fix. Say what you did not verify.

## Final message: the report
The final message is the report; never write it to a file. Short. End with `READY: yes` or `READY: no - <what>`.
