# A53-failed-save-retry-r1 lens review
## Findings (proven)
1. [major] product/AntiNotepad/UI/PadWindow.Save.cs:176 - A shared batch retains only the first caller's `schedules`, although a later caller replaces the batch snapshot (`Model/Store.cs:303-310`). For example, queue a save, edit a note and immediately queue another save within the coalescing window: the second call updates the note schedule and shares the task (`PadWindow.Save.cs:179-183`). If that batch fails, the first caller's captured schedule cannot match the newer state, so lines 193-194 leave it armed. Its normal note deadline then causes another write before the shared retry's backoff deadline, and failure advances the backoff again. This violates card lines 53-54 (failed typed-text saves share retry backoff; extra callers do not count as additional writes). Update the observation's captured schedules when its snapshot is replaced, preserving edits made after the last captured snapshot, and cover a failed coalesced batch containing a later note edit.
## Pending rows
- None proven outside the card.
## Behavior changes check
The report describes the changed Flush result, ordered retry results, warning visibility, and startup-unavailable behavior. Store.QueueSave callers are the pad's save paths; Store.Save is used by the pad, session-end and NotesSession's folder move, which refuses failure; Store.Flush is used by Store.Save and quit cleanup, which ignores its return. Selftests exercise the Store methods. The shared-batch schedule interaction above is missing from the report.
## Scope and plan check
The moved methods match their prior bodies except the disclosed ordering and warning changes; the partial file and selftest extraction are authorized by the round brief. Hunks serve the approved plan or round requirements; no unrelated hunks identified. The supplied gate report says size and contract PASS. The report discloses the initially passing hidden-in-flight test and both requested mutation runs.
## Unproven risks
- HiddenInFlightFailureWarnsAfterOpening does not synchronize on an in-flight write before opening; it passed before the fix, so it does not independently prove that exact regression is covered. SharedHiddenBatchWarnsAfterOpening failed before the fix and covers the related shared-batch visibility defect, but does not establish the no-prior-failure in-flight ordering deterministically.
## Checks run
- Read the card, round brief, both reviews and supplied gate report; compared round diff and moved save methods, traced Store and pad callers, both stale-result directions, visibility and shared scheduling.
- Supplied offline gate: PASS, build 0 warnings, selftest PASS, 75 tests PASS, size and contract PASS. The gate report says format PASS; the implementer report instead says format WARN. No build, tests or gate rerun in this review.
VERDICT: rework
