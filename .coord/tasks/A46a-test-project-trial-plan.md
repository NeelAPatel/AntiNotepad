# A46a-test-project-trial-plan: review the plan for A46a-test-project-trial

Card: .coord/tasks/A46a-test-project-trial.md

Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad`
Role: terra (Terra medium), read-only, because a second reader should attack the plan before Approve. Never launch or kill AntiNotepad, switch, merge, commit or write files.
Read `AGENTS.md`, the card, and `.coord/logs/A46a-test-project-trial-audit.quick.last.md`. No builds; read-only git allowed; Context7 allowed.

## Task
Try to break the Plan (pstack interrogate): gaps, contradictions, weak scenarios, risks and a simpler shape. Check in particular:
1. Can the test reach real notes, registry, clipboard, hotkey or the installed copy?
2. Can the test or gate step pass while Delete or Undo is broken, or with zero tests run?
3. Will it build and run on a clean GitHub Windows runner (`tools/gate.ps1 -Ci`, restore, SDK, headless drawing)? Does anything break the existing app build, `--selftest`, `tools/dev.ps1` or packaging once a second project sits under `product/`?
4. Is `## Files` complete?
5. xUnit v3 3.2.2 with Avalonia.Headless.XUnit 12.1.4: setup the plan misses?

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Attack the plan on questions 1-5 | Each answered; findings ranked with file:line |

## Final message: the report
Never write it to a file. Ranked findings, each with severity (major or minor), evidence and a concrete fix; guesses marked. Under 60 lines. End with `READY: yes` or `READY: no - <what is missing>`.
