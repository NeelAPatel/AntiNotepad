# A46a-test-project-trial-audit: findings for A46a-test-project-trial

Card: .coord/tasks/A46a-test-project-trial.md

Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad`
Role: quick (Terra low), read-only, because headless startup is already shown by a probe and what is left is bulk reading of how a second project fits the build. Never launch or kill AntiNotepad, switch, merge, commit or write files.
Read `AGENTS.md`, then the item card. First check whether backlog, lessons or an existing report already covers this.
Read-only inspection of `dev`; read-only git is allowed. No builds and no network shell calls (Context7 lookups are fine). Versions: Avalonia and Avalonia.Headless.XUnit 12.1.4, xunit.v3 3.2.2, .NET SDK from `global.json`.

## Already shown (check only if something contradicts it)
`.coord/research/A46a-headless-probe.cs.txt` ran on 2026-12-31 against a copy of dev: the real `PadWindow` opens under Avalonia.Headless (stub and Skia drawing), a headless pointer click hits Delete and then Undo, and files on disk reload with the note back. With `DeleteCurrent` or `RestoreFromTrash` broken on purpose the outcome differs. It does not call `InstallHooks`, `Program.Main` or `App`.
Do not redo `.coord/logs/A46-living-test-coverage*-audit.terra.last.md`.

## Answer these (this is the Findings phase of `docs/loop.md`)
1. **Kind and why**: what about today's `--selftest` justifies a separate test project.
2. **Now**: how dev builds, tests and checks itself today (`tools/gate.ps1`, `.github/workflows/gate.yml` and `release.yml`, the channel rules in `docs/build-channels.md`), with file:line. Is there already any path where a test drives the pad with real pointer input?
3. **Isolation**: every route by which an in-process test that builds `PadWindow` could read or write the real data folder, registry, clipboard, hotkey or tray, or reach the installed copy, and what blocks each.
4. **Where**: a new `product/AntiNotepad.Tests` referencing the app, run as a program or by `dotnet test` (say which and why). Files that change: project file, `InternalsVisibleTo`, package versions, output folders, gate steps including `-Offline`, `-Ci` restore and loop-only detection, Format step, both workflows, Dependabot config, the `AGENTS.md` tests line.
5. **Risk**: the riskiest part (include test flakiness from motion, timers and shared static state), and which gate would catch it.
6. **Tier**: confirm or raise Medium, with the reason.
7. **Recommendation**: the smallest change that meets the Request, the "After" state, how to show the test fails with Delete broken and passes on the user's PC and on GitHub, open scope questions, and whether to split.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:low | Questions 1-3: today's tests and isolation | Each answered with file:line |
| 1 | A | 2 | terra:low | Questions 4-7: build wiring and smallest change | Files listed; report ends READY |

## Final message: the report
Your final message is the report; never write it to a file. Use sections 1-7 above, short, each claim with file:line, guesses marked. End with `READY: yes` or `READY: no - <what is missing>`.
