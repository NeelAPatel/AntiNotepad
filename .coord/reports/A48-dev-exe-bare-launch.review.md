# A48-dev-exe-bare-launch lens review

## Findings (proven)
1. [minor] docs/dev-loop.md:33 - The documented installer rollback check no longer runs as written. It supplies only `-InstallRoot` and `-TestFailSelfTest`, but `tools/install.ps1:148-153` now also requires existing fake `-TestAppHome`, `-TestPointer` and `-TestDocuments` paths under `build/`, with the pointer at `location.json` in that home; `install.ps1:338` also requires the selected fake notes folder. The command therefore throws before publishing or testing rollback. After 7 requires the dev-loop documentation to match (card line 53). Document the required fake fixtures and arguments.

## Pending rows
- None.

## Behavior changes check
The report explicitly covers step 4 only, so its “None in this run” matches that documentation-only run but is not a whole-item behavior list. The full diff also changes build channel defaults and identity, Developer startup and folder refusal, staged install and release verification, upgrade data backup and failure recovery, and the dev launcher build property. `Program.Start` is called by normal startup and passed to selftest; `NotesSession` receives the guard in production startup and its other callers are isolated selftest fixtures. Production receives a null guard. No incompatible caller was established.

## Scope and plan check
The product and script hunks serve After 1–6 and the documentation serves After 7; changed files are within the card's Files. The prior guard review's old-copy destination finding is an explicitly accepted limit, and the only subsequent guard-related product changes are selftest fixture handling. The report lists the stale install DryRun plan as a deviation; the separate stale rollback command is finding 1. The stock startup refusal is a visible change: its code path and wording were inspected, but its appearance, accessibility and real-entry behavior require the planned hand check; the last-run report makes no visual pass claim.

## Unproven risks
- A staged selftest may fail on a PC with unusual filesystem or security policies; the ACL and file-symlink checks can be skipped, while junction creation remains required. No normal-user, non-Developer-Mode PC was independently tested here.

## Rare cases found
- The earlier guard review identified `TestJunction.Create` passing a temporary path containing a command-shell metacharacter to `cmd.exe /c` (product/AntiNotepad/Platform/Native.cs:23-29). This needs an unusual TEMP path and could cause the staged selftest to fail or interpret shell text; likelihood is low. No shell probe was run.

## Checks run
- Read the item card, stop rules, last-run report, earlier guard review, gate report, complete scoped diff, relevant installer, package, startup, location and test callers, and UI checklist. Inspected all changes after the guard review. No product files were changed.
- Relied on the supplied gate for build, selftest, seam, tokens, contract and scope results, and on the supplied fake-root installer and package scenario results. No build, executable, installer or packaging script was run in this review; real entry, visual hand check and real upgrade remain pending.

VERDICT: accept
