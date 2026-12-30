# T32-selftest-flake build 1

## 1 Summary

Cause **not proven**. Stopped on the ambiguous trace after 24 diagnostic runs: 22 passed, one failed `shortcut-map` (temporary file in use), and one failed `visual-rail`. Run 24 included:

```text
0ms before-exit pointer-over=True
0ms pointer-over=False
0ms after-exit pointer-over=False
25ms frame=7800.522ms
26ms frame=7801.7ms
27ms alpha=28 pointer-over=False
55ms alpha=28 pointer-over=False
...
1021ms alpha=28 pointer-over=False
contract visual-rail: visual rail: exit fade missing or invalid: check SettingsSidebar face Transitions and Win11Faster
```

There were no more independent frame callbacks after 26 ms and no renewed pointer-over change. This supports frame starvation, but does not prove the transition's clock stopped or exclude a transition initiation problem. Scenario 3 cannot yet force a *proven* cause; a controllable frame/clock stall is a candidate to investigate once the causal link is established, not a proven reproduction.

## 2 Change list

- Added refusal detail formatting and six initial cases in `tools/merge-preflight.ps1`.
- Added timestamped pointer, independent frame and alpha diagnostics to `Visual.Rail.cs`; existing assertions and bound are unchanged.

## 3 Behavior changes

Failed commit self-tests now carry all lines after `SELFTEST FAIL` in the refusal; without details they carry the exit code and first stderr line or a fallback. Missing executables and process-start errors have explicit reasons. Diagnostic trace prints when the rail check reports an error.

## 4 Out-of-scope files

None changed by this run. The existing untracked `.coord/tasks/T32-selftest-flake-b1.md` was left alone. The requested gate wrote its own ignored gate report.

## 5 Deviations

Neither step is complete. The new refusal cases exercise the shared failure helper and filtered bullet, but do not yet exercise the complete real preflight refusal path. The full preflight self-test fails at its existing director-fallback fixture: it expects `WARN: Director link missing` and `Loop Hub 77`, but current `Get-ReadyDirector` returns `WARN: No director owns this item prefix`. No unrelated director behavior or check was changed.

The diagnostic loop stopped after one ambiguous rail failure, as required; no rail fix was attempted. Avalonia 12.1.4 upstream source files were not available in the local package; the offline source discussion in the named audit was read instead. The gate uses its own fixed `build/T32-selftest-flake-gate` and `-gate-data` locations rather than the diagnostic build location; its failed build did not launch a self-test.

## 6 Contracts

`visual-rail` contract is unchanged; the cause and fix remain for a subsequent run.

## 8 Checks run

- Refusal cases written first: failed because the new helper did not exist; after implementation all six reached the later director fixture, where the full `-SelfTest` failed.
- Isolated offline build: PASS, 0 warnings, after sandboxed builds failed on a denied .NET named pipe. The successful build used elevated permissions.
- 24 isolated `--selftest` runs with distinct data folders and redirected stdout/stderr: 22 pass, 2 fail (one unrelated, one rail). No retries were used to mask either failure.
- `pwsh -NoProfile -File tools/gate.ps1 -Task T32-selftest-flake -Offline`: FAIL, sandboxed build denied a .NET compiler named pipe; selftest skipped. Seam, tokens, contract, format, scope, loop lint and size passed; loop lint reported existing budget warnings for `docs/loop.md`, `.coord/lessons.md` and the task card.

# Build 2

## Cause and proof

The shortcut failure was fixture cleanup: with an exclusive handle held in its temporary folder, the old check reported `contract shortcut-map: ... held-test ... being used by another process`; the same forced case passed after flushing and guarding the delete. The rail cause remains unproved: 60 diagnostic runs passed, so no stalled verdict occurred to exercise the new resume loop. Run 1's trace was `0ms pointer-over=False`, `26ms frame=7801.7ms`, then `1021ms alpha=28 pointer-over=False`; it does not establish that frames and alpha resume. No forced rail stall was demonstrated.

## Changes and behavior

The preflight fixture now expects the exact current director warning (introduced by 8c2b36cb), and six failure scenarios use the production process runner, problem collector and filtered refusal bullet. Shortcut cleanup flushes queued store writes before deleting and ignores an IOException from deletion. Rail failures retain pointer/frame/alpha tracing and, after a stalled verdict, observe a 200 ms dispatcher loop without changing that verdict. No product behavior or assertions were changed.

## Scope, deviations and contracts

No out-of-scope files were changed. The `visual-rail` contract row now describes its failure trace; its original promise remains. The 60-run stop condition prevented proving the cause, so the rail wait fix, both transition mutations, and the 100-run validation were not attempted. The check folder was removed. The gate used its own prescribed build/data paths; a temporary SDK selector was removed before scope checking.

## Lens review

Accept, no proven findings remain. The reviewer found that the first fixture bypassed the process runner; the revised fixture uses the production runner and was rechecked.

## Checks

- Preflight self-test: PASS after revision; six refusal scenarios, including real redirected processes and missing executable.
- Forced held-file case: old cleanup FAIL, fixed cleanup PASS (one run each).
- Rail diagnostic: 60 of 60 complete self-tests PASS, no stall or resume proof.
- Offline gate: final PASS including build (0 warnings), self-test and scope; loop lint retained three existing budget warnings. Earlier default SDK gate build failed on a sandbox-denied pipe; an intermediate SDK-selected run passed build/self-test but flagged the temporary selector in scope.
- Hand checks: none requested; no visible product change.

# Build 3

The proposed dispatcher wait was rejected and reverted: the normal check passed once, but both required mutations also passed. Removing the face transition produced `RAIL FADE [1569:0]`; zero duration produced `[1580:0]`. In each, the existing slow-frame allowance accepted the first sample after the 1 s bound. No assertion or bound was changed, and both mutations were reverted. Runs 1–2 remain intact.

The attempted wait used a `DispatcherTimer` to exit a nested `DispatcherFrame`, replacing sleeps and `RunJobs` in the rail and sidebar hit-test waits. Avalonia 12.1.4's audited path pulses the media clock during rendering and schedules further composition work through dispatcher timers; a real platform loop can process OS/composition events that `RunJobs` ignores. It does not guarantee timely frames: both mutation runs demonstrate the limitation. Upstream source was unavailable locally; this explanation uses the source analysis in the existing audit.

Checks: isolated build PASS, 0 warnings; 1 unmutated self-test PASS and 2 mutation runs, both unexpectedly PASS (failure to detect the mutation). The requested 30-run smoke was not run because the required mutation sensitivity failed. Offline gate FAIL: SDK 11 restore could not reach NuGet; build failed, self-test skipped; other checks passed, with existing loop budget warnings. Lens review of the attempted diff: accept, no proven findings; reviewer noted the dispatcher can still stall. The attempt was subsequently reverted on the mutation evidence. No hand check; no visible change.

# Build 4

Changed the rail check to pulse the existing Avalonia clock for settling and fixed fade samples, retain monotonicity, and report time:alpha and pointer state; updated the contract. The clock behavior in the real Settings window and its effect on later checks remain unverified.

The prescribed `--no-restore` build failed before compilation with NU1301 from the existing restore assets (NuGet unreachable); 0 warnings. Per brief, no restore was attempted. Runs: 1 build attempt, 0 self-tests; sampled values unavailable. Neither transition mutation was attempted. The check folder was removed. Step 1 is incomplete.

Lens review: accept after restoring the omitted monotonicity assertion; no proven findings remain. Review notes the unverified real-window behavior and mutations.

# Proof (item chat, outside the sandbox, after Build 4)

- Clean run: PASS. `RAIL FADE [0:28, 41.5:14, 78:2, 83:0] IsPointerOver=False`.
- Face transition removed: `visual-rail` FAIL, `[0:0, 41.5:0, 78:0, 83:0]`.
- Duration set to 0: `visual-rail` FAIL, same samples. Both mutations reverted byte for byte.
- `--selftest` 100 times in a row: 100 of 100 PASS.
