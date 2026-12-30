# T32-selftest-flake-b3: fix `visual-rail` at the proven cause

Card: .coord/tasks/T32-selftest-flake.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\fix\T32-selftest-flake

Role: worker (Terra high), because this is a timing fault. The branch is checked out: never switch, merge or commit.
Read `AGENTS.md`, the card (never edit it), `.coord/reports/T32-selftest-flake.md`. Keep runs 1-2's uncommitted work.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | After 3.a: make the check's waits deliver animation frames | `--selftest` passes; both transition mutations fail |

## Evidence (outside the sandbox, 63 runs, 2 failures)
Run 1: `24ms frame, 55ms frame, 55ms alpha=17`, then no frame callback and `alpha=17` until `1016ms`;
`1020ms resume-loop start`, `1027ms frame`, `1030ms frame`, `3166ms frame`, `3168ms resume alpha=0`.
Run 63 (`exit fade intermediate missing`): `25ms frame, 25ms alpha=28`, `56ms`/`87ms alpha=28`, `118ms frame, alpha=0`.
So frame delivery stalls while the check waits with `Thread.Sleep` + `RunJobs`. Note the honest limit: the real
dispatcher loop also went 2.1 s without a frame before alpha reached 0, so the waiting method may not be the whole
cause. The sandbox did not reproduce it in 60 runs; the chat will run the 100-run proof outside.

## How
- Replace the fade sampling's `Thread.Sleep` + `RunJobs` wait (and the earlier hover waits if they share it) with a
  wait that runs a real dispatcher loop, sampling alpha as before. Look up Avalonia 12.1.4's frame and timer path and
  say in the report why this delivers frames. Apply the same to the other check only where it has this exposure.
- Same assertions, same 1 s bound, no retry, no skip, no frame-time redefinition of the bound. If only a longer bound
  or a looser assertion would work, change nothing and report that with your reasoning.
- Keep the failure trace; drop the post-stall resume loop if the fix makes it redundant.
- Mutations in `SettingsSidebar.cs` (remove the face transition; duration 0) must each fail `visual-rail`; revert both.
- Then 30 `--selftest` runs as a smoke check. Build into `build/T32-selftest-flake-check` with
  `AVALONIA_TELEMETRY_OPTOUT=1`, `DOTNET_CLI_USE_MSBUILD_SERVER=0`, `--no-restore -m:1 -nodeReuse:false
  -p:UseSharedCompilation=false`; own `ANTINOTEPAD_DATA` per run; `Start-Process` redirects; delete the folder at the
  end. Never `--quit`, never launch the app otherwise. Offline only; do not ask for wider permissions.
- Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task T32-selftest-flake -Offline`. Spawn `lens_reviewer` on the diff.

Append "Build 3" to the report, short: change, why it delivers frames, mutations, runs counted, lens review.
