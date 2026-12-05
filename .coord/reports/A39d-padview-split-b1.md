# A39d-padview-split-b1

## 1 Summary

Partial characterization only; no product code changed. Four new check files pass, but coverage and gate are incomplete.

## 2 Existing coverage found

- SelfTest/Editor.cs:16 covers link activation, Ctrl-click rejection, URL hits and outside points, and handler wiring; :163 covers wrap indentation.
- SelfTest/Lists.cs covers list decisions and document commands, including conversion; SelfTest/Paste.cs covers paste analysis and formats.
- SelfTest/UI.cs:1394 covers note switching and motion cleanup; :193 covers shared document and slot undo.

## 3 Checks added

- SelfTest/PadAnalysis.cs:8 | 1500-line immediate analysis, 1501-line deferral and immediate Edited, bind to another note.
- SelfTest/PadMenus.cs:10 | menu order, selection choices and enablement, undo and redo.
- SelfTest/PadKeys.cs:11 | plain Enter and Tab routing, list Enter continuation.
- SelfTest/PadParts.cs:22 | plain and slot hints, hiding on text, load error text and color.
- SelfTest/Contracts.cs:392 | registers the checks after platform setup.

## 4 Gaps

- PadPaste.cs, PadFolding.cs and PadLinks.cs were not completed. Clipboard await serialization, staleness and fallback need a controllable clipboard; fold selection and precise link edges remain to be characterized.
- Analysis timer firing, full analysis after a second line-count change, and cancellation after the old timer would fire remain unverified. The bind assertion only checks the immediate new state.
- List Tab, timer keys, completion Enter, completion popup contents and closing, and edge-fade mask behavior remain unverified. A load error is covered; a separate load-text state was not established.
- These are unfinished coverage, not a claim that each requires product changes.

## 5 Checks run

- Offline restore from local package cache: passed.
- Build to build/A39d-padview-split-check: passed, 0 warnings, 0 errors.
- --selftest: SELFTEST PASS (113 contract checks pass; one manual, one deferred).
- dotnet format whitespace --include: failed twice: build-host named pipe access denied. Gate format check passed.
- tools/gate.ps1 -Task A39d-padview-split-b1 -Offline: FAIL; build, selftest, seam, tokens, contract, format and size passed; scope found 49 files outside the brief in its branch comparison. See .coord/reports/A39d-padview-split-b1.gate.md.
- Cleanup: the requested build folder remains; the sandbox rejected the recursive removal command.
