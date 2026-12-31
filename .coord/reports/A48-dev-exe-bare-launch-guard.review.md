# A48-dev-exe-bare-launch-guard lens review

## Findings (proven)
1. [major] product/AntiNotepad/NotesSession.cs:41 - A folder move can write into the Production notes folder through the automatically chosen old-copy destination. After 4 and the Request's Never line protect the Production pointer's notes folder. If that pointer names a currently missing sibling such as `D:\notes (moved 2026-12-31 1234)`, a Developer session using `D:\notes` and moving to a separate safe target passes `CheckChange`: neither selected root overlaps the protected missing folder. `NotesLocation.Move` then calls `KeepOldCopy` (product/AntiNotepad/Platform/NotesLocation.cs:172-173), which constructs exactly that sibling name and, if it does not exist, renames the Developer source into it (lines 255-260). This creates and populates the Production notes folder, so a later Production start can load Developer data. Proof is the cited code path; it needs the pointer's missing target to match the minute-stamped backup name. Check the actual old-copy destination against protected roots before renaming, and cover this case with fake roots.
2. [minor] product/AntiNotepad/Program.cs:22 - The selftest does not cover the connection from the real startup path to the guard. `--selftest` returns before lines 26-31 and passes `Start` directly to `SelfTest.Run`; the spies call that delegate (SelfTest/App.cs:23, 93). Replacing the normal-path call at line 30 with a direct `RunApplication` would leave those guard checks passing while breaking After 3 and 4. The planned real-entry hand check remains necessary; add a safe check of the normal-path wiring so the automated guard contract detects its removal.

## Pending rows
- None.

## Behavior changes check
The latest implementer report describes the final test-only pass, rather than the whole diff: it omits the channel selection, startup refusal, path guard, and in-app folder-change behavior. Earlier implementation behavior is therefore not represented in that report.

## Scope and plan check
The reviewed hunks serve After 1-4; the later installer and documentation steps were explicitly excluded from this pass. Production startup selects no guard and does not run its scans. The source/target guard and the startup paths were traced through their callers; the old-copy destination is the exception described above. `TestJunction` is used only by selftest; the static `_start` seam is confined to `SelfTest` but does not cover normal startup wiring as described in finding 2.

## Unproven risks
- None beyond the untested rare cases below.

## Rare cases found
- The Developer pointer is read again by `NotesLocation.Resolve` after the guard (product/AntiNotepad/Program.cs:73 and Platform/NotesLocation.cs:104). A concurrent external writer replacing it between the reads could redirect startup to a different target; this needs a precisely timed pointer change and is unlikely during ordinary use. No concurrent-writer probe was run.
- `TestJunction.Create` invokes `cmd.exe /c` with temp paths passed as arguments (product/AntiNotepad/Platform/Native.cs:23-29). A temp path containing a command-shell metacharacter such as `&` without whitespace can be interpreted by `cmd.exe` rather than as a literal path; this requires an unusual TEMP path and could make selftest fail or execute unintended shell text. No shell probe was run.

## Checks run
- Read the card, stop rules, lens-review skill, implementer report, scoped diff, guard, startup, notes-location and folder-change callers, and selftest matrix. Findings are based on exact code paths; no product files were changed.
- No build, selftest, or live app launch was run in this review. The brief reports Developer and Production selftests passed outside the sandbox; that result was not independently rerun.

VERDICT: rework
