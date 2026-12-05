# A39d-padview-split-b1-r2

## 1 Summary

Partial characterization; no product code changed. Checks exercise the current code; remaining gaps are listed below.

## 2 Checks added

- SelfTest/PadFolding.cs:11 | innermost fold, outside ranges, switching notes.
- SelfTest/PadLinks.cs:12 | URL last character and text-line hit boundaries.
- SelfTest/PadAnalysis.cs:11 | driven timer callback, pending full-analysis flag and bind cancellation.
- SelfTest/PadKeys.cs:11 | list Tab and Shift+Tab; timer start and pause.
- SelfTest/PadParts.cs:23 | no fade mask without fade or backdrop; unchanged backdrop mask reference.
- SelfTest/Contracts.cs:392 | registers folding and URL checks.

## 3 Gaps

- Glyph box edges and plain URL cursor modifiers remain untested; synthesizing the required pointer/layout path was not completed.
- Timer completion reset remains untested; start and pause are covered.
- Completion popup items, caret closure and Enter acceptance remain untested; the completion window requires a top-level host and no windowless route was established.
- The full-analysis test observes the pending full flag and resulting mode, rather than independently proving the analysis traversal. Timer delivery is driven directly because the selftest dispatcher pump did not fire the timer. Bind cancellation checks the stopped timer and state after the delay.

## 4 Checks run

- Offline restore and build to build/A39d-padview-split-check: passed, 0 warnings and 0 errors. --selftest: SELFTEST PASS.
- dotnet format whitespace: build-host named pipe access denied by sandbox.
- tools/gate.ps1 -Task A39d-padview-split-b1-r2 -Base refactor/A39-modularity-audit -Offline: GATE PASS, including format.
- Requested build-folder cleanup: sandbox rejected the recursive removal command; build/A39d-padview-split-check remains.
