# A39b-speed-baseline-arch-doc: speed baseline, architecture doc, feature register

Tier: Low (docs and one tool script; no product code) · docs-tools
State: approved
Branch: refactor/A39b-speed-baseline-arch-doc (child of umbrella A39-modularity-audit; made at Approve off the umbrella branch, merges back with `--no-ff`, never to dev, never pushed)

## Request
User, 2026-11-24, via Master 8: the safety net before any code moves. (1) A repeatable hotkey-to-focus speed baseline recorded before any split lands. (2) `docs/architecture.md`, the first form of the umbrella target map. (3) A feature register: every user-facing feature, its owning file or type, whether it can be switched off today. Done: numbers committed with the exact offline re-run method (dev copy only, never the installed copy, never `--quit` without `ANTINOTEPAD_DATA`); doc and register match the code (paths checked); no behavior change.

## Findings
Scout: own (Low). Nothing was built or launched.
- **Timing already exists.** `PadWindow.ShowResident` (`UI/PadWindow.cs:171-205`) takes the hotkey timestamp from `GlobalHotkey.cs:74` and writes `hotkey-to-focus ms=<n> sync=<n> focused=<bool> open-at=<mode>` to `<app home>/antinotepad.log` once the dispatcher confirms focus. In a dev copy the app home is `build/testdata`. **No timing hook is needed, so no product code.**
- Not measured today: hide, and render of the first frame. Hide has trace lines only (`TracePadAction`), no ms. Adding hide timing would be product code (Medium plus selftest): left out, offered as a later idea.
- Prior number: prod 14 ms (A8-prod-perf-gap, 2026-11-06), single sample, no method recorded.
- `tools/press-hotkey.ps1 -Slot <color>` already sends the slot hotkey system-wide; the first press after launch may only prewarm (`Prewarm`, `PadWindow.cs:230`). `OpenAt` changes the path (`dropdown` adds a slide), so the baseline pins `open-at=remember`.
- No `docs/architecture.md`, no register today. Settings flags that already switch a feature off: `InlineMath`, `ShortenLinks`, `CleanMarkdown`, `IndentGuides`, `Folding`, `EdgeFade`, `DisabledLanguages`, `ShowDeleteButton`, `ShowNewNoteButton`, `CaretBlink`, `CaretGlide`, `DimWhenPinned`, `ReduceMotion`, `HideOnBlur`, `NewNoteHotkey` (null = off). Others (clipboard capture and OCR, math notes, timers, search, split, slots) have no switch: the register says so.

## Plan
After: three docs and one script, all offline-checkable; the user runs only the live capture.
- **Step 1, script:** `tools/speed-baseline.ps1`. `-Run -Slot <color> [-Count 20]` presses the slot hotkey to show, waits, presses to hide, repeats, then reads the dev log (`build/testdata/antinotepad.log` of that slot's run) and prints a markdown row: build commit, date, count, min, median, p95, max of `ms`, plus `sync` median and `focused=False` count. `-Parse <logfile>` does only the reading. `-Check` parses a built-in sample and asserts the numbers (offline, no app). Drops the first press as prewarm. Refuses any path under `%LOCALAPPDATA%\AntiNotepad` and never calls `--quit`.
- **Step 2, `docs/speed-baseline.md`:** what is measured and what is not, exact steps (`tools/dev.ps1`, hands off the keyboard and mouse during the run, `open-at=remember`, pad idle 30 s first, 20 runs, three sessions), the table of numbers, and the re-run rule for later A39 steps (median and p95 within 10 percent or 3 ms of baseline, whichever is larger; otherwise stop and report). Numbers are filled after the live run.
- **Step 3, `docs/architecture.md`:** short. Layers and folders as they are today, the show/hide and save paths with file and method names, where the umbrella target map is going (summary and link, not a copy), how to add or remove a feature today. Max about 120 lines. Links the register and baseline.
- **Step 4, `docs/feature-register.md`:** one table: feature, owner file or type, setting key, can it be off today (yes with how, or no), notes. Built from a read-only Codex run (`quick`, `CODEX_SANDBOX=read-only`; a file inventory over many files), then spot-checked by me.
- **Step 5, checks:** a path checker (a few lines in the script's `-Check`, or Codex-run) confirms every backticked path in the three docs exists on the branch. Links resolve.
- Also: one line in `AGENTS.md` pointing to `docs/architecture.md`.
- **Live capture (user):** after build and check, I run `tools/dev.ps1` (verify badge, EXE, DATA), you run the one script command I give you and tell me done. I commit the numbers. Computer Use stays off.
- **Gates:** gate (docs, tools, Scope, Format for the script), `-Check` of the script, path check. No Codex review needed for docs; hand test is the live run above.
- **Tier:** Low. If you want a hide timing line, that is a separate Medium step.

## Files
- `.coord/tasks/A39b-speed-baseline-arch-doc.md`
- `.coord/reports/A39b-speed-baseline-arch-doc.md`
- `docs/architecture.md`
- `docs/feature-register.md`
- `docs/speed-baseline.md`
- `tools/speed-baseline.ps1`
- `AGENTS.md`

## Contracts
None.

## Approve
User, 2026-11-24: "Approve"

## Check
- Gate against the umbrella base (`-Base refactor/A39-modularity-audit`): PASS (build 0 warnings, selftest, seam, tokens, contract, scope, size). A plain gate against dev fails Scope only because A39a is not on dev yet.
- Within plan: `tools/speed-baseline.ps1 -Check` PASS; every backticked path in the three docs exists; register by read-only Codex `quick` (66 rows), spot-checked for paths and switches. No product code changed.
- Noticed: card is over the 4 KB budget (WARN only).

## Hand test
User, 2026-11-28: "done" (ran the script in the Red slot dev copy). Session 1: 19 runs, median 24.1 ms, p95 27.9 ms, max 27.9 ms, all focused. Session 2: 19 runs, median 23.5 ms, p95 31.2 ms, all focused. Session 3: 19 runs, median 23.2 ms, p95 31.7 ms, all focused. Median of medians 23.5 ms; worst p95 31.7 ms.
