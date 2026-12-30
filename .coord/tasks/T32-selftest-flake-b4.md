# T32-selftest-flake-b4: test the sidebar fade with a test-driven clock

Card: .coord/tasks/T32-selftest-flake.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\fix\T32-selftest-flake

Role: worker (Terra high), because this is a timing fault. Last fix run. The branch is checked out: never switch, merge
or commit. Read `AGENTS.md`, the card (never edit it), `.coord/reports/T32-selftest-flake.md`. Keep earlier runs'
uncommitted work in the other files.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | After 3.a: drive the fade with pulsed clock times | `--selftest` passes; both transition mutations fail |

## Why the old check stalls
Avalonia 12.1.4 `MediaContext.RenderCore` skips `_clock.Pulse` while `_animationsAreWaitingForComposition` is true,
which clears only when the render side reports the last batch processed. No UI-thread wait can fix that.

## Method (proved on a bare window that was never shown, not yet on the real sidebar)
Reflection: static `MediaContext.Instance` -> field `_clock` -> method `Pulse(TimeSpan)`. `IClock` is not public, so
pulse the existing clock. The first pulse after a property change is the start time. On a 83 ms fade from alpha 28,
pulses at 0/41/83/100 ms read 28/14/0/0; duration 0 reads 0 from the first pulse; no transition reads 0 at once.

## Build
- `SelfTest/Visual.Rail.cs`, exit fade: raise `PointerExited`, then pulse fixed times and read alpha. No
  `Thread.Sleep`, `RunJobs` or `PushFrame` between the exit and the last reading.
- Assert: full hover alpha at 0; strictly between 0 and hover at about half of `MotionTokens.Win11Faster`; above 0
  shortly before the end; 0 at the end. Take the duration from that token.
- The selected and hover settles before it wait 8 real frames each: settle them by pulsing past the duration, and keep
  their pixel checks unchanged.
- Delete the slow-frame excuse, `fade intermediate skipped by stall`, the resume loop and the frame-callback trace. On
  failure print the sampled time:alpha pairs and `IsPointerOver`.
- Pulse times must not break later checks that use the same clock.
- A missing reflection member fails the check with a message naming it. Never skip.
- Update the `visual-rail` contract row to match.
- Mutations in `SettingsSidebar.cs` (remove the face transition; duration 0) must each fail `visual-rail`; revert both.
- If the method fails in the real Settings window, restore `Visual.Rail.cs` to how you found it and report.

## Run
Build and run `--selftest` as far as the sandbox allows: `build/T32-selftest-flake-check`,
`AVALONIA_TELEMETRY_OPTOUT=1`, `DOTNET_CLI_USE_MSBUILD_SERVER=0`, `--no-restore -m:1 -nodeReuse:false
-p:UseSharedCompilation=false`, own `ANTINOTEPAD_DATA` per run, `Start-Process` redirects; delete the folder after.
Do not add a `global.json` or spend time on a package restore failure. Never `--quit`, never launch the app otherwise.
Offline only; do not ask for wider permissions. Spawn `lens_reviewer` on the diff.

Append "Build 4" to the report, short: change, sampled values, mutations, runs counted, lens review.
