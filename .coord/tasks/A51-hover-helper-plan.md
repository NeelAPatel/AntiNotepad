# A51-hover-helper-plan: review the Plan before the user approves it

Card: .coord/tasks/A51-hover-helper.md

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad
Role: terra (gpt-6.1-terra medium), read-only. You are in the main checkout on `dev`: never write, switch, merge or commit.
Never launch or kill AntiNotepad. Read `AGENTS.md`, the card, and `.coord/reports/A51-hover-helper-findings-run2.md`.

## The job
Adversarial review of the card's Plan (pstack interrogate): try to make it fail on the real code. Report only problems you
can show with file:line. No style notes and no bigger scope.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Can one helper keep every control's behavior | Each control in After 4 is checked for something the helper would break: existing self-tests that raise events or reflect private members (`SelfTest/Controls*.cs`, `Startup.cs`, `Bar.cs`, `Visual.Rail.cs`), forced preview states, handler order (tunnel against the control's own class handlers), keyboard press, hold-to-repeat, slider drag, toast pause |
| 1 | A | 2 | terra:medium | Are the Files, guard and tests enough | Missing files or callers named; ways the per-file count guard can be passed wrongly; scenarios or tests that would pass with the behavior broken |

## Final message: the report
Never write it to a file. A short numbered list, worst first: problem, proof (file:line), smallest change to the Plan.
End with `READY: yes` or `READY: no - <what must change>`.

## Files
- `.coord/reports/A51-hover-helper-plan.md`
