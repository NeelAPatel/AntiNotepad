# A45-release-e2e lens review

## Findings (proven)
1. [minor] .github/release-notes-template.md:12 - The broad reassurance that existing notes remain in their configured folder does not explain that legacy Antipad import was removed since v0.7.2. The old Store.Load tried MigrateV1 when no index loaded; the current Store.Load falls back to a new store (product/AntiNotepad/Model/Store.cs:101,125), and NotesLocation no longer identifies an antipad.json-only home (product/AntiNotepad/Platform/NotesLocation.cs:195). The card explicitly records the approved removal and excludes retesting those states (.coord/tasks/A45-release-e2e.md:44); clarify this limitation in the public notes so users with legacy-only data are not led to expect it to open automatically.

## Pending rows
- None.

## Behavior changes check
The r2 report matches the product diff: version metadata and a selftest contract were added, with no changed shared product method or product behavior. UpgradeChecks is called by the new contract, which runs from ContractsChecks in SelfTest/Run.cs:129. No changed shared method has product callers requiring contract review. The original report describes the earlier blocked draft; the r2 report describes the committed implementation.

## Scope and plan check
In plan: version, release notes, upgrade contract and register. The register matches the supplied table apart from its heading and introductory text. The fixture checks two stack bodies and their metadata, nine blank slots, selection and three non-default settings, using temporary default and pointer locations; independent negative cases check a missing body and changed font size. No import is invoked. The release notes accurately describe the refreshed controls and Experimental settings, with the legacy qualification noted above. No unrelated product hunks or unlisted deviations found. The r2 report discloses that failing-first execution was not demonstrated in the build run; the later gate reports a passing selftest but does not expose the individual negative-case output.

## Unproven risks
- None.

## Checks run
- Inspected committed and uncommitted product diffs, card and r2 brief and reports; compared fixture format with v0.7.2 Store, Note, Settings and save-delay defaults, and reviewed location and selftest call paths.
- Compared release notes with v0.7.2..HEAD product changes and compared the feature register with its source table.
- git diff --check dev...HEAD for product, release notes and register: passed.
- No build or selftest run in this review. Gate report records build with 0 warnings and errors and SELFTEST PASS at HEAD 900d4696; package and hand checks remain outside this review.

VERDICT: accept
