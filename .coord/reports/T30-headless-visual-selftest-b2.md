# T30-headless-visual-selftest-b2

## 1 Summary

Partial. A shown Settings window reaches the hover wash after a synthetic pointer enter. The requested exit-fade check did not settle within the requested approximately 100 ms in two experiments, so the experimental row was removed and work stopped at step 1. The b1 pixel-readback helper and its contract remain intact.

## 2 Change list

- `.coord/reports/T30-headless-visual-selftest-b2.md`: this report.
- No rail check or product change retained. `Visual.Rail.cs` and its temporary contract were removed after the experiment. The existing b1 changes in `SelfTest/Visual.Probe.cs` and `SelfTest/Contracts.cs` remain.

## 3 Checks run

- `dotnet build product/AntiNotepad/AntiNotepad.csproj --no-restore -o build/T30-headless-visual-selftest-check`, with `AVALONIA_TELEMETRY_OPTOUT=1`: final build passed, 0 warnings, 0 errors.
- Shown-window experiment: synthetic enter yielded `IsPointerOver=True`, face alpha `0->28`. Two exit samples in elapsed milliseconds and alpha: `[34:28, 62:18, 92:8, 125:0]` and `[30:28, 62:17, 93:7, 124:0]`. Sampling used `Thread.Sleep(16)` and `Dispatcher.UIThread.RunJobs()`; each iteration took roughly 30 ms. A 100 ms endpoint assertion would fail these unchanged-product runs. The first experimental selftest run reported `SELFTEST FAIL` with one contract failure, but its failing detail was not captured; the second experimental run passed. No cause is claimed for that failure.
- Final `build/T30-headless-visual-selftest-check/AntiNotepad.exe --selftest`: `SELFTEST PASS`, 121 contracts, 119 pass, 1 manual, 1 deferred; readback `#ff1f7fdf`.
- `pwsh -NoProfile -File tools/check-design-tokens.ps1`: `TOKENS PASS`.
- `pwsh -NoProfile -File tools/check-design-contract.ps1`: `CONTRACT PASS`, with two existing size notes.
- New rail-row time: not applicable; no new row retained. The requested under-2-second timing was not established.

## 4 Proofs

Not run. The edge-margin, hit-testable tint, and removed-transition red/green proofs depend on completing step 1. No deliberate-break failures or green replays are claimed.

## 5 Deviations and what is still unreliable

The real-clock fade reached rest around 124–125 ms after exit, not by the requested approximately 100 ms. A strict deadline would fail unchanged product in these runs; extending the deadline or changing how frames are pumped would change the requested check and has not been verified. Intermediate samples were observed in both experiments, but long scheduling stalls could skip them. No rail edges/gaps, hit tests, composited pixel assertions, or tint-layer hit-test proof were completed. The window was closed in `finally`; the installed copy was not touched. The requested build folder was retained.
