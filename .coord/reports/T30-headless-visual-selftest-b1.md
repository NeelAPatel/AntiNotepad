# T30-headless-visual-selftest-b1

## 1 Summary

Partial: Avalonia framebuffer readback is proven. The Settings rail checks and the requested red/green proofs are not complete.

## 2 Change list

- `product/AntiNotepad/SelfTest/Visual.Probe.cs`: render a control into a bitmap and copy pixels to a locked `WriteableBitmap`; verify a known opaque color.
- `product/AntiNotepad/SelfTest/Contracts.cs`: register the readback check.
- `.coord/reports/T30-headless-visual-selftest-b1.md`: this report.

## 3 Checks run

- `dotnet restore product/AntiNotepad/AntiNotepad.csproj --source C:/Users/Neel/.nuget/packages -p:NuGetAudit=false`: passed using the local package cache only.
- `dotnet build product/AntiNotepad/AntiNotepad.csproj --no-restore -o build/T30-headless-visual-selftest-check` with `AVALONIA_TELEMETRY_OPTOUT=1`: passed, 0 warnings, 0 errors.
- `build/T30-headless-visual-selftest-check/AntiNotepad.exe --selftest`: `SELFTEST PASS`, 121 contracts, 119 pass, 1 manual, 1 deferred. Known color expected and read: `#ff1f7fdf`. Whole run 14.622 seconds; added seconds were not measured separately.
- `pwsh -NoProfile -File tools/check-design-tokens.ps1`: `TOKENS PASS`.
- `pwsh -NoProfile -File tools/check-design-contract.ps1`: `CONTRACT PASS` (two existing size notes).

## 4 Proofs

Not run: the A40k margin, hit-testable tint, and removed transition red/green replays require reliable rail checks first. No failing lines are claimed as deliberate-break proofs.

## 5 Deviations and what the probe could not do

An experimental off-screen sidebar check was removed after it produced unreliable results on unchanged product code. With a synthetic pointer enter, `IsPointerOver` was true but the face background alpha remained zero after 120 ms. The attempted centre pixel was `#ff92918b` at rest, hover, and selected instead of the canvas and expected composites; the cause was not established. The uncommitted experiment therefore cannot distinguish a product bug from a probe bug. Its measured run was 0.637 seconds, not a valid measurement of the final requested checks. The retained helper proves only bitmap readback; it does not yet host windows, drive input, hit-test, sample motion, or check rail pixels. No product code or installed copy was changed.

Cleanup remains: the attempt to remove `build/T30-headless-visual-selftest-check` and the escalated retry were rejected by automatic approval review (`approval request failed`).
