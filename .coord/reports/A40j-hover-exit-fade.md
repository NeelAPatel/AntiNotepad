# A40j-hover-exit-fade

## 1 Summary
Moved UI-thread crash logging to Avalonia AfterSetup. Main and RunApplication have no Dispatcher reference before AppBuilder.Configure. The startup guard failed before the move and passes afterward; the hover exit check passes with driven frames. Hand test remains pending.

## 2 Change list
- `product/AntiNotepad/Program.cs` — move the exception subscription after setup.
- `product/AntiNotepad/SelfTest/Startup.cs` — startup order and hover exit checks.
- `product/AntiNotepad/SelfTest/Contracts.cs` — register both contract rows.
- `.coord/STATUS.md` — item status.
- `.coord/reports/A40j-hover-exit-fade.md` — this report.

## 3 Checks run
- `AVALONIA_TELEMETRY_OPTOUT=1 dotnet build product/AntiNotepad/AntiNotepad.csproj --no-restore -o build/A40j-hover-exit-fade-check` — pass, 0 warnings, before and after.
- `build/A40j-hover-exit-fade-check/AntiNotepad.exe --selftest` before fix — `SELFTEST FAIL`; `contract dispatcher-after-setup: startup: early Dispatcher reference=True; AfterSetup crash hook=False; startup order=True`.
- Same `--selftest` after fix — `CONTRACTS: 100 rows, 98 pass, 1 manual, 1 deferred`; `SELFTEST PASS`. Passing contract rows do not print individual output lines; both new rows are included in the 98 passes.
- `pwsh tools/check-design-tokens.ps1` — `TOKENS PASS`.
- `pwsh tools/check-design-contract.ps1` — `CONTRACT PASS`; `-Write` was not needed.
- `git diff --check` — pass.

## 4 Deviations
No app window or dev copy was launched. Live probe, speed baseline and hand test were not run under this brief; the item card records the earlier probe results. Cleanup of `build/A40j-hover-exit-fade-check` was rejected by the execution policy, so the folder remains.
