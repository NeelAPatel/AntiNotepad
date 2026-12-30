# T32-selftest-flake: reproduction on dev 0c7e7f8e (2026-12-30)

Method: Debug build into `build/T32-repro`, then `AntiNotepad.exe --selftest` 40 times in a row, each with its own
`ANTINOTEPAD_DATA`, stdout and stderr captured. About 15 s per run.

Result: **4 of 40 failed** (runs 10, 15, 34, 40). All four printed only:

```
SELFTEST FAIL
contract visual-rail: visual rail: exit fade missing or invalid: check SettingsSidebar face Transitions and Win11Faster
```

Sidebar row alpha after the pointer leaves (`ms:alpha`):

| Run | Result | `RAIL FADE` |
|---|---|---|
| 9 | pass | `25:28, 55:18, 86:7, 117:0` |
| 10 | fail | 33 samples from 25 ms to 1021 ms, every one `28` |
| 15, 34, 40 | fail | same as run 10 |

Hit test and the rest, selected and hover pixels matched in the failing runs as in the passing one.

## The A45 failure (2026-12-13)
The old chat ran preflight as
`merge-preflight.ps1 -Task A45-release-e2e -Ready 2>&1 | grep -E "^(CHECK|SKIP|READY|FAIL|- |PASS|Go|/merge)|merge-task"`.
Preflight prints the last 15 output lines, then `- commit eee061c7 "..." fails --selftest`. The filter kept the refusal
and dropped `SELFTEST FAIL` and the `contract ...` line. Which check failed that day is unrecoverable.
