# Loop56-codex-sandbox-sdk-pin-plan: review the Plan before Approve

Card: .coord/tasks/Loop56-codex-sandbox-sdk-pin.md

Role: terra (gpt-6.1-terra medium), read-only, because this is the Plan pitfall review of a Medium item.
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad
Main checkout on `dev`. Never switch, merge, commit or write any file. Never launch or kill AntiNotepad. Run no build, install or publish.

Read `AGENTS.md`, the card, `.coord/reports/Loop56-codex-sandbox-sdk-pin-audit.md`, then only the files you need to prove a claim.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Challenge the Plan's After lines against today's scripts and rules | Each finding names an After line and file:line |
| 1 | A | 2 | terra:medium | Weak scenarios, missing files, smaller alternative | Report ends with READY |

## Answer
Challenge, do not praise. The user has already chosen a committed repo pin; do not reopen that. Find: After lines that contradict each other or existing scripts and rules; other places that run `dotnet` or assume SDK 11 or no `global.json` and are missing from `## Files`; scenarios that would pass on a broken build; how `rollForward` or a comment in `global.json` could fail for CI, setup, release or another PC; anything that can be cut. Mark each finding MAJOR or MINOR with evidence and a one-line fix. Say what you did not verify.

## Final message: the report
The final message is the report; never write it to a file. Short. End with `READY: yes` or `READY: no - <what>`.
