# T32-selftest-flake-b1: refusal line, then prove why `visual-rail` sticks

Card: .coord/tasks/T32-selftest-flake.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\fix\T32-selftest-flake

Role: worker (Terra high), because the fault is timing with an unproven cause. The branch `fix/T32-selftest-flake` is
checked out: never switch, merge or commit. Read `AGENTS.md`, the card (read it all, never edit it) and the reports its
Findings name, then the card's Files.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | After 2: tests first, then the refusal line | `pwsh -NoProfile -File tools/merge-preflight.ps1 -SelfTest` prints PASS |
| 1 | A | 2 | terra:high | After 3: trace, loop up to 60 runs, name the cause | a failing run prints the trace |

## This run
- Do only steps 1 and 2. Do **not** fix `visual-rail` (After 3.a is the next run).
- Step 1: write the Scenario 1 cases first and show them failing, then fix.
- Step 2: the trace changes no assertion, bound or pass/fail result. Run `--selftest` up to 60 times, stopping after 2
  failing runs whose trace decides the cause. Capture stdout and stderr with `Start-Process` redirects: the exe is a
  GUI-subsystem program.
- No failure in 60 runs, or an ambiguous trace: stop and report that. Never guess.
- In the report, propose how to force the proven cause on demand, for card Scenario 3.
- Build into `build/T32-selftest-flake-check` with `AVALONIA_TELEMETRY_OPTOUT=1`; give each run its own
  `ANTINOTEPAD_DATA` under it; delete the folder at the end. Never `--quit`, never launch the app otherwise. Offline only.
- Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task T32-selftest-flake -Offline`.
- Post [STEP n START] and [STEP n DONE].

Report `.coord/reports/T32-selftest-flake.md`, short: 1 Summary (cause, with the trace lines that prove it; runs and
failures counted); 2 Change list; 3 Behavior changes; 4 Out-of-scope files; 5 Deviations; 6 Contracts; 8 Checks run.
