# T32-selftest-flake-audit: findings for T32-selftest-flake

Card: .coord/tasks/T32-selftest-flake.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Role: terra (Terra medium), read-only, because the cause is a timing fault and unproven. Product `product/AntiNotepad`.
You run in the main checkout on `dev`: never switch, merge, commit, or write any files. Never launch or kill AntiNotepad.
Read `AGENTS.md`, the card, and `.coord/reports/T32-selftest-flake-repro.md`.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Why `visual-rail` sometimes holds alpha 28 for 1 s | Each candidate cause is ruled in or out with file:line or source-doc evidence, or marked unproven with the diagnostic that would decide it |
| 1 | A | 2 | terra:medium | How a failing check reaches the merge refusal | Every path that fails without naming a check is listed with file:line |

## Answer these
1. Read `SelfTest/Visual.Rail.cs`, `UI/Controls/Settings/SettingsSidebar.cs`, `UI/Controls/Buttons/RowButton.cs` and
   Avalonia 12 (exact version in the csproj): how does a `BrushTransition` get its clock and frames, and can
   `Thread.Sleep` plus `Dispatcher.UIThread.RunJobs()` leave it at the start value for 1 s? Can a real mouse over the
   shown window set `IsPointerOver` again after the synthetic exit? Look up docs or source; do not guess.
2. The smallest diagnostic that tells the candidates apart on a failing run.
3. Which other self-tests depend on the same real-time frames or real window, so could fail the same way?
4. A fix that keeps the check failing when the fade is really missing: no retry, no skip, no looser assertion. Say how
   to show that (what to break, what must fail).
5. `tools/merge-preflight.ps1`: the smallest change so the refusal line itself names the failing
   checks, including a crash with only stderr, and how to test it with the script's `-SelfTest`.

## Final message: the report
Never write it to a file. Short sections 1-5, each claim with evidence. End with `READY: yes` or
`READY: no - <what is missing>`.
