# T32-selftest-flake-b2: finish the refusal line, fix both flaky checks, prove it

Card: .coord/tasks/T32-selftest-flake.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\fix\T32-selftest-flake

Role: worker (Terra high), because the faults are timing faults. The branch is checked out: never switch, merge or
commit. Read `AGENTS.md`, the card (never edit it), `.coord/reports/T32-selftest-flake.md` (run 1) and its audit.
Run 1 left uncommitted changes in `tools/merge-preflight.ps1` and `SelfTest/Visual.Rail.cs`: keep and finish them.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | After 2.a: fixture expectation, then finish Scenario 1 through the real refusal path | `pwsh -NoProfile -File tools/merge-preflight.ps1 -SelfTest` prints PASS |
| 1 | A | 2 | terra:high | After 3.b: `shortcut-map` cleanup | a held temp file no longer fails `shortcut-map` |
| 1 | A | 3 | terra:high | After 3: prove the stall cause | frames and alpha resume in a real dispatcher loop |
| 1 | A | 4 | terra:high | After 3.a: fix, mutations, 100 runs | 100 of 100 `--selftest` pass; both mutations fail |

## How
- Step 1: run 1's full `-SelfTest` stops at the director fallback fixture, which also fails on `dev`. Find the change
  that altered that message, then expect the current message exactly. Do not loosen or drop the assertion. Cover the
  card's refusal cases through the real refusal path and the `^- ` filter.
- Step 2: first confirm from code which operation throws (suspect: the unguarded `Directory.Delete` in the `finally` of
  `ShortcutMapChecks`, `SelfTest/UI.cs`, and any similar one it calls). Force it on demand, show it failing, then fix:
  flush queued writes, then delete; cleanup may ignore an IO error as other fixtures do. No assertion changes. If the
  error can come from product code instead, stop this step and report.
- Step 3: run 1's trace shows frame callbacks ending at 26 ms with no pointer change. After a stall is seen (verdict
  already decided, so pass/fail cannot change), pump a real dispatcher loop for a bounded 200 ms
  (`Dispatcher.UIThread.PushFrame` stopped by a timer, or the 12.1.4 equivalent) and trace callbacks and alpha. Proven
  only if they resume. Up to 60 runs. If not proven, skip step 4's fix, keep the trace, and report.
- Step 4: the check waits in a way that delivers frames, same assertions and 1 s bound, no retry. Force the old stall on
  demand if you can (old check fails, new passes); say if you cannot. Mutations in `SettingsSidebar.cs` (remove the face
  transition; duration 0) must each fail, then be reverted. Then 100 `--selftest` runs.
- Sandboxed `dotnet build` failed on a named pipe in run 1; `--no-restore -m:1 -nodeReuse:false
  -p:UseSharedCompilation=false` with `DOTNET_CLI_USE_MSBUILD_SERVER=0` worked. Do not ask for wider permissions.
- Build into `build/T32-selftest-flake-check` with `AVALONIA_TELEMETRY_OPTOUT=1`; give each run its own
  `ANTINOTEPAD_DATA` under it; capture output with `Start-Process` redirects; delete the folder at the end. Never
  `--quit`, never launch the app otherwise. Offline only.
- Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task T32-selftest-flake -Offline`; if it cannot build in the sandbox,
  say so.
- Update the `visual-rail` contract row. Spawn `lens_reviewer` on the diff before reporting. Post [STEP n START/DONE].

Append a "Build 2" part to `.coord/reports/T32-selftest-flake.md`, short: cause and proof with trace lines; change list;
behavior changes; out-of-scope files; deviations; contracts; lens review; checks run with run counts.
