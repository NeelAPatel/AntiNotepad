# Loop54-item-numbering-plan: pitfall review of the Plan

Card: .coord/tasks/Loop54-item-numbering.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Role: terra (Terra medium), read-only. Reason: independent review of a Medium item's Plan. You run in the main
checkout on `dev`: never switch, merge, commit or write any files. Read-only git is allowed. Never launch or kill
AntiNotepad. Read `AGENTS.md`, then the card, then the files it names as needed.

## Review
Judge the Plan against the card's Request and today's code. Report only what would change the Files, a Never line, a
Scenario or the Run table, each with file:line evidence.
1. After lines that contradict each other, the Request, or current behavior.
2. Name checks or callers the Files list misses (search `tools/`, `.coord/tools/`, `.claude/`, `docs/`, `.coord/templates/`).
3. Scenarios that are weak, cannot run offline, or would pass while the feature is broken.
4. A simpler design that meets the Request. In particular: the name list inside `.coord/directors.json`.
5. Whether rounds `r1`-first collide with existing round cards, the round cap, or `gate.ps1` scope reading.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Read the card and code, run the five checks | findings ranked, each with evidence |

## Final message: the report
Never write it to a file. At most 8 findings, ranked, each with evidence and a proposed card change.
End with `PLAN: ok` or `PLAN: change - <what>`.
