# Speed baseline: hotkey to focus

Show speed is the app's top priority. This is the number later A39 steps must not make worse. No product code is involved: the app already logs the timing.

## What is measured
`hotkey-to-focus ms=<n> sync=<n> focused=<bool> open-at=<mode>` in the app log, written by `ShowResident` (`product/AntiNotepad/UI/PadWindow.cs`).
- `ms`: from the hotkey message (`Platform/GlobalHotkey.cs`) to the dispatcher confirming focus after the first frames.
- `sync`: the same, up to the point `ShowResident` returns.
- Not measured: hide speed, first rendered frame, typing latency. Adding a hide timing is a separate item (product code, Medium).

## Re-run (offline, dev copy only)
Never use the installed copy and never run `--quit` without `ANTINOTEPAD_DATA`. The log is the slot's `Documents\AntiNotepadDevelopment\<label>/antinotepad.log` (see Known defect below).
1. Close other apps that take focus, set Settings > Open at to `remember`, leave the machine idle.
2. In the checkout: `pwsh -NoProfile -File tools/dev.ps1`. Check the dev badge, the printed EXE and DATA paths, and the slot color.
3. Let the pad sit hidden for 30 seconds.
4. Hands off keyboard and mouse: `pwsh -NoProfile -File tools/speed-baseline.ps1 -Run -Slot <Color> -Count 20`. It presses the slot hotkey (show, wait, hide) 20 times via `tools/press-hotkey.ps1`, drops the first press (prewarm), and prints one table row.
5. Repeat in two more dev launches (three sessions) and record each row.

`pwsh -NoProfile -File tools/speed-baseline.ps1 -Check` tests the reader offline. `-Parse <log>` reads an existing log.

## Rule for later steps
After a step touches `PadWindow`, `PadView`, the document cache or the save path, re-run the three sessions. Compare the median of medians and the worst p95 with the baseline. Stop and report if either is worse by more than 10 percent or 3 ms, whichever is larger. A step that does not touch those files needs no re-run.

## Baseline
Dev copy, Red slot, `open-at=remember`, 20 presses with the first dropped. Machine: the user's desktop (NeoRyzen), idle. Three sessions, each a fresh dev launch. Reference numbers for the re-run rule (current, 2026-12-04, after A40-ui-library): median of medians **28.5 ms**, worst p95 **39.7 ms**. The 2026-11-28 rows were taken while every animation ran at about 5-9 fps (bug fixed by A40j-hover-exit-fade); they stay below as history and are no longer the reference.

| date | commit | runs | min ms | median ms | p95 ms | max ms | sync median ms | not focused |
|---|---|---|---|---|---|---|---|---|
| 2026-11-28 | 57a6666 | 19 | 19.4 | 24.1 | 27.9 | 27.9 | 10.3 | 0 |
| 2026-11-28 | b7dae33 | 19 | 20.5 | 23.5 | 31.2 | 31.2 | 10.8 | 0 |
| 2026-11-28 | 6ddc0bf | 19 | 19.7 | 23.2 | 31.7 | 31.7 | 10.2 | 0 |
| 2026-12-04 | 5e45f80f | 20 | 16.0 | 27.8 | 33.0 | 33.8 | 11.8 | 0 |
| 2026-12-04 | 5e45f80f | 26 | 12.3 | 28.5 | 37.8 | 40.6 | 9.3 | 0 |
| 2026-12-04 | 5e45f80f | 22 | 18.3 | 30.6 | 39.7 | 39.8 | 13.0 | 0 |

2026-12-04 runs: Green slot (A44-dev-copy-identity colors), product code equal to dev `ed42b3b0`, three fresh launches, `open-at=remember`, run by the A39c-settings-split item chat. More than 19 samples in a session means the pad sometimes hid on its own between presses, so a "hide" press showed it again; each such sample is still a real hotkey-to-focus time. Old vs new (median of medians 23.5 to 28.5 ms, worst p95 31.7 to 39.7 ms) is not a regression verdict: the old numbers ran with broken animations, and A40 changed the chrome; cause of the gap not measured.

Known defect: since A44 the dev log lives in `Documents\AntiNotepadDevelopment\<label>/antinotepad.log`, but `tools/speed-baseline.ps1 -Run` still reads `build/testdata/antinotepad.log`. Until fixed, press with the same loop and read the slot log with `-Parse <log>`.

Earlier single sample: installed copy 14 ms (2026-11-06, no method recorded). The dev copy runs slower than the installed one (dev build, test data), so compare dev with dev only.
