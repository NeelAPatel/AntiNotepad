# T30-headless-visual-selftest-b4

## 1 Summary

Incomplete: probe changes are written but not compiled or verified. The offline build was blocked when Avalonia BuildServices attempted to write its local log outside the sandbox. An escalated build request was rejected by automatic approval review.

## 2 Change list

- `Visual.Rail.cs`: window-relative inside-face and outside-rail hit probes with raw types and conditional `GetVisualAt` diagnostics; selected pixel and visible-difference checks; 8/255 channel tolerance with rounding explanation; likely-fix messages.
- `Visual.Probe.cs`: reads both pixels from a single rendered bitmap.
- `Contracts.cs`: describes the expanded visual-rail check; the existing settings-rail-edges row is untouched.

## 3 Checks run

- `dotnet build ... --no-restore -o build/T30-headless-visual-selftest-check`: failed before compilation with `UnauthorizedAccessException` for `C:\Users\Neel\AppData\Local\AvaloniaUI\BuildServices\buildtasks.log`. The escalation request failed approval. No zero-warning build can be claimed.
- `tools/check-design-tokens.ps1`: `TOKENS PASS`.
- `tools/check-design-contract.ps1`: `CONTRACT PASS`; two existing size notes for Store.cs and UI.cs.
- `git diff --check`: passed for tracked changes.
- Three `--selftest` runs and timings: not run; no newly built executable.

## 4 Proofs

Not run. Raw unchanged-product hit types, selected pixels, and scratch tint or overlay red/green proof require a successful build and execution. Neither scratch folder was deleted or mutated in this follow-up.

## 5 Deviations

The requested completion criteria are unmet. The source is unverified, including the hit coordinates and selected composition. The fallback is diagnostic only and does not substitute for the required `InputHitTest` assertion. No claim is made about tint hit behavior. No git write or installed-copy action was performed.
