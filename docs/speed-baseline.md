# Speed baseline: hotkey to focus

Show speed is the app's top priority. This is the number later A39 steps must not make worse. No product code is involved: the app already logs the timing.

## What is measured
`hotkey-to-focus ms=<n> sync=<n> focused=<bool> open-at=<mode>` in the app log, written by `ShowResident` (`product/AntiNotepad/UI/PadWindow.cs`).
- `ms`: from the hotkey message (`Platform/GlobalHotkey.cs`) to the dispatcher confirming focus after the first frames.
- `sync`: the same, up to the point `ShowResident` returns.
- Not measured: hide speed, first rendered frame, typing latency. Adding a hide timing is a separate item (product code, Medium).

## Re-run (offline, dev copy only)
Never use the installed copy and never run `--quit` without `ANTINOTEPAD_DATA`. The log used is this checkout's `build/testdata/antinotepad.log`.
1. Close other apps that take focus, set Settings > Open at to `remember`, leave the machine idle.
2. In the checkout: `pwsh -NoProfile -File tools/dev.ps1`. Check the dev badge, the printed EXE and DATA paths, and the slot color.
3. Let the pad sit hidden for 30 seconds.
4. Hands off keyboard and mouse: `pwsh -NoProfile -File tools/speed-baseline.ps1 -Run -Slot <Color> -Count 20`. It presses the slot hotkey (show, wait, hide) 20 times via `tools/press-hotkey.ps1`, drops the first press (prewarm), and prints one table row.
5. Repeat in two more dev launches (three sessions) and record each row.

`pwsh -NoProfile -File tools/speed-baseline.ps1 -Check` tests the reader offline. `-Parse <log>` reads an existing log.

## Rule for later steps
After a step touches `PadWindow`, `PadView`, the document cache or the save path, re-run the three sessions. Compare the median of medians and the worst p95 with the baseline. Stop and report if either is worse by more than 10 percent or 3 ms, whichever is larger. A step that does not touch those files needs no re-run.

## Baseline
Dev copy, Red slot, `open-at=remember`, 20 presses with the first dropped. Machine: the user's desktop (NeoRyzen), idle. Three sessions, each a fresh dev launch. Reference numbers for the re-run rule: median of medians 23.5 ms, worst p95 31.7 ms.

| date | commit | runs | min ms | median ms | p95 ms | max ms | sync median ms | not focused |
|---|---|---|---|---|---|---|---|---|
| 2026-11-28 | 57a6666 | 19 | 19.4 | 24.1 | 27.9 | 27.9 | 10.3 | 0 |
| 2026-11-28 | b7dae33 | 19 | 20.5 | 23.5 | 31.2 | 31.2 | 10.8 | 0 |
| 2026-11-28 | 6ddc0bf | 19 | 19.7 | 23.2 | 31.7 | 31.7 | 10.2 | 0 |

Earlier single sample: installed copy 14 ms (2026-11-06, no method recorded). The dev copy runs slower than the installed one (dev build, test data), so compare dev with dev only.
