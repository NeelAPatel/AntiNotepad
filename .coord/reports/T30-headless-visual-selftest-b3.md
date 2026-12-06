# T30-headless-visual-selftest-b3

## 1 Summary

Partial. The shown-window rail check covers equal row gaps, rest and hover pixels, and the real-clock exit fade; the existing edge check covers both chrome sizes. The hit and selected-pixel assertions were dropped after two unchanged-product failures. The margin and transition proofs are red then green; the tint proof cannot be claimed without a working hit check.

## 2 Change list

- `product/AntiNotepad/SelfTest/Visual.Rail.cs`: shown, non-activated Settings fixture; spacing, rendered pixels and exit fade; sample and timing output.
- `product/AntiNotepad/SelfTest/Contracts.cs`: visual rail contract; retains b1 readback contract.
- `product/AntiNotepad/SelfTest/Visual.Probe.cs`: b1 framebuffer readback helper retained.
- `.coord/reports/T30-headless-visual-selftest-b3.md`: this report.

## 3 Checks run

- Offline `dotnet build product/AntiNotepad/AntiNotepad.csproj --no-restore -o build/T30-headless-visual-selftest-check`, telemetry opted out: 0 warnings, 0 errors.
- Three final `--selftest` result lines, in order:
  1. `SELFTEST PASS` (rail 0.709 s; exit `[16:28, 47:18, 78:7, 109:0]`).
  2. `SELFTEST PASS` (rail 0.673 s; exit `[18:28, 49:18, 81:7, 112:0]`).
  3. `SELFTEST PASS` (rail 0.687 s; exit `[20:28, 51:17, 82:7, 113:0]`).
- Both design scripts: `TOKENS PASS`; `CONTRACT PASS` (two existing size notes).
- Edges, both 32 and 40 px: search, item and button each `22-192`.
- Rest pixel backdrop/expected/actual `#dbd7d5cf`; hover backdrop `#dbd7d5cf`, expected `#dfc1c0ba`, actual `#dfc3c2bc`.

## 4 Proofs

Scratch copy under `build/T30-scratch-proof`; changes were made only there. Local package cache restore, no network.

- A40k margin break red: `contract settings-rail-edges: settings rail edges: 32 px: search 12-202, item 22-192, button 12-202; 40 px: search 12-202, item 22-192, button 12-202`. Restore and force rebuild: `SELFTEST PASS`, all edges `22-192`. An initial restore replay accidentally reused an incremental build with old timestamps and remained red; force rebuild corrected it.
- Remove face transitions red: `contract visual-rail: visual rail: exit fade missing or invalid: check SettingsSidebar face Transitions and Win11Faster`; sample `[20:0]`. Restore and rebuild green: `SELFTEST PASS`, sample `[18:28, 49:18, 81:7, 113:0]`.
- Tint hit-testability: no red/green claim. The intended hit probe returned null on unchanged product, so no retained check can show this mutation.

## 5 Deviations

- Hit check dropped: two unchanged-product runs reported `hit inside=, outside=` using root then window coordinates. This was not a valid hit target probe and no conclusion about product input is claimed.
- Selected pixel check dropped: two unchanged-product runs expected `#e4ccb498`, read `#e4ceb89e` (channel differences 2, 4, 6); translucent composition or readback needs more investigation. The retained pixel helper currently renders separately for backdrop and face, rather than reading both from one bitmap; this is an additional limitation relative to the request.
- No enter fade assertion was added. The existing edge check has its original contract item and does not name a likely fix on failure. The user's requested selected and hit coverage therefore remains incomplete.
- Scratch and requested build folders are retained. No tracked product behavior was changed, no git write or installed-copy action was performed.
