# A53-failed-save-retry: a change whose save failed is saved again by itself

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: High · save paths and timers (raised from Medium in Findings)
State: accepted
Branch: `fix/A53-failed-save-retry` in `.claude/worktrees/fix/A53-failed-save-retry` (created at Approve)
Overrides: none
Director: Master 9 · LPv6.1.0 · push-triage local_504091a6-02cc-4d97-b03e-4a4cd88d9495
Planned on: 04ac0e5773e4c35cba1b892d19d3856b27fe1d39

## Children
None.

## Request
Follow `docs/planning.md`; mark guesses and retain the user's words.
- **Your words (2027-01-01), verbatim:** "Start it, with a wider scope. Rename it failed-save-retry before giving it a number". Earlier, for the plan: "First prove the problem with a failing test: a move whose save fails is not saved again until the next edit or quit. Then fix it. Use the A46c test helper."
- **Advisor's probe, as relayed by the user:** "The Advisor ran this in a throwaway copy: index.json and the note's file were blocked for 1.5 s, then released, then a 4 s wait. Moving a note, deleting a note and changing a setting were never saved again. Typed text was. If the pad was hidden when the save failed, no warning showed."
- **Change (the user's list, verbatim):**
  1. Any change that isn't typing (move, delete, restore, slots, settings) is saved again by itself after a failed save. Prefer one shared fix, not one per action.
  2. Retries are gentle: they slow down if the file stays blocked, stop once saved, and don't repeat the warning each time.
  3. Typed-text saving and normal save speed stay as they are.
  4. If a save failed while the pad was hidden and is still failing when it opens, show the warning then.
  5. Check what happens when the notes folder is missing for a while. The code counts that save as successful, so these changes may not be retried either. Tell me at Approve whether to include it.
  6. Tests first, shown failing: move, delete and a setting, each blocked and then released. Use the A46c helper. Connect the settings event the way Program.cs does, or the settings test proves nothing.
- **Codex (user, 2027-01-01):** "one read-only plan review at Terra medium is approved now. List the build and code review as Terra medium for my Approve. Ask me before each fix run."
- **Computer rule (user, 2027-01-01), verbatim:** "Normal builds, tests, the gate, short repeats and the app's own background work are fine; don't stop to ask about them. Anything you start must have an end: a set number of runs or a time limit, and nothing left running when the step is done. Warn me with ⚠️⚠️ and wait for my yes only before something meant to strain the PC, or likely to keep it near full CPU or memory for more than a few minutes. This covers Codex and helpers too. The retry this ticket adds is part of the app, so this rule doesn't block it."

- **Never (planner's wording):** typed-text save timing changes; show/hide gets slower; a retry outlives the app; Windows shutdown gets a retry or prompt.
- **You will see (planner's wording):** (1) a move, delete or setting made while the file is blocked is there after release, with no further action; (2) one warning, and it is there when you open the pad.

## Findings
- **Kind and why:** bug, data safety. A change can be lost if the app or PC stops before another save.
- **Now** (read in code; not run, since nothing builds before Approve; Advisor probe agrees):
  - `UI/PadWindow.cs:495` clears the only deadline for non-typing changes before saving; `:556-558` on failure only shows a toast. Nothing re-arms it.
  - Typed text retries: its note stays dirty in `_saveSchedules` (`:480-490`), every save delay, with a new toast each time.
  - `:558` shows no toast when hidden, and `ShowResident` (`:171`) never checks for a past failure.
  - Folder missing: `Model/Store.cs:215`, `:230-231`, `:425` report success. Move, delete and settings are not retried; typed text stays dirty and retries with no warning.
  - **Found beyond the Request:** for the same reason Quit with the folder missing closes with no prompt (`UI/PadWindow.cs:280-287`), so unsaved typing is lost.
  - `PadHarness.Open` never subscribes `SettingsService.Changed`; `Program.cs:239` does.
- **Where / Risk:** `UI/PadWindow.cs` (timer, `QueueSave`, `Save`, show), `Model/Store.cs`. Riskiest: one write can end several awaiting calls, so the slow-down must count writes, not callers; the retry must not change note timing.
- **Source:** own scout; Codex plan review 2027-01-01 (`.coord/logs/A53-failed-save-retry-plan.terra.last.md`), 3 findings: typed retries and journeys accepted; notes-folder move (`NotesSession.cs:34`) not added, since the Settings save just before it (`NotesFolderPort.cs:12`) already wrote everything or armed the retry, and the move itself is a user action that reports its refusal. Codex audit skipped: only the plan review is approved.

## Plan
- **Current:**
  1. A change marks a save deadline.
     1.a. Typed text: per note, kept until the write succeeds.
     1.b. Anything else: one deadline, cleared when the save starts.
  2. The writer fails; a toast shows only if the pad is visible.
  3. -- Finish -- non-typing changes wait for the next edit, hide or quit.
- **After:** any failed save is tried again by itself until it works, with one warning.
  - 1. One shared retry state (new `Model/SaveRetry.cs`), fed by every `QueueSave` and `Save` result. Session end is untouched.
  - 2. Retry waits: the save delay, then double each failed retry, cap 5 s for typed text and everything else (if the chosen save delay is longer than 5 s, use that delay) (user, at Approve). Success clears it. Extra callers of one write do not double it.
  - 3. A failed typed-text save waits on the same shared retry, not every save delay. A new keystroke saves after its normal delay, as today.
  - 4. The warning shows once per run of failures, typed text included. Quit and Settings prompts are unchanged.
  - 5. Opening the pad while failing (show, or restore from minimized) tries a save at once, after the pad is up, and warns if it fails.
  - 6. A missing notes folder (available at start, gone now) counts as failed: retried and warned.
  - 7. Quit with that folder missing shows the existing Retry / Quit anyway prompt, also right after typing; once the folder is back, Retry saves the typed text (user, at Approve).
  - 8. Journeys first, shown failing: move, delete, setting. The harness subscribes the settings event as `Program.cs` does.
- **Pstack:** run: poteto-mode Bug fix, how (own scout), interrogate (Codex plan review), tdd (journeys). Skipped: architect (one small class), why (cause is visible in code), lab (the warning toast already exists), arena, swarm.
- **Assess:** None.
- **Expected time:** may be over an hour with the hand test (guess).
- **Must not change:** file format, atomic write, save delays, session-end single attempt, the startup "folder unavailable" mode (no retries or prompt there).
- **Scope questions:** include folder missing (After 6, 7)? My pick: yes. Without it, drop 6 and 7.
- **Failure rules:**
  - A retry must stop on success, quit and session end.
  - No retry or warning loop in the startup unavailable mode.
  - A hidden pad must not touch editors or show a toast.
  - A folder that returns gets the in-memory notes, as the next hide does today.
- **Scenarios:** journeys on the real pad: (a) move, (b) delete, (c) text size, each after startup saves settle, with `index.json` held, the failure warning seen, then released with no further action, with a bounded wait a little longer than the 5 s cap; (d) fail while hidden, open, warning shows; (e) folder renamed away and back; (f) folder renamed away, type, Quit at once: the prompt shows (today it closes and the typing is lost: Advisor report, confirm by the failing run), folder renamed back, Retry: the typed text is on disk. Show (f) failing before the fix. Selftest: delay steps, cap, reset, one warning, and fewer writes for a dirty note while blocked.
- **Test plan:** `CONTRACTS` row `failed-save-retry`; journey rows in `docs/testing.md`. Hand: dev copy, Claude holds its `index.json` for a set time; move, hide, open, see the warning; after release restart and check the move.
- **Gates:** gate (build, selftest, journeys); separate Codex review (saved data); design review (High); hand test (High).
- **Run table:** one Approve covers each row; ask before each fix run (user).
  | Run | Model:effort | Notes |
  |---|---|---|
  | Plan review | terra:medium | read-only, approved 2027-01-01 |
  | Build | terra:medium | |
  | Code review | terra:medium | user's pick; High is the loop's option for saved data |
  | Design review | Claude Sonnet:high | High tier |
  | Fix (max 2) | terra:high | step-up rule; ask first |
- **Needs from you:** Approve, and the folder-missing choice.

## Files
Codex:
- `product/AntiNotepad/Model/SaveRetry.cs`
- `product/AntiNotepad/Model/Store.cs`
- `product/AntiNotepad/UI/PadWindow.cs`
- `product/AntiNotepad/UI/PadWindow.Save.cs`
- `product/AntiNotepad/SelfTest/SaveRetry.cs`
- `product/AntiNotepad/UI/SaveTiming.cs`
- `product/AntiNotepad/SelfTest/Notes.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Store.cs`
- `product/AntiNotepad.Tests/PadHarness.cs`
- `product/AntiNotepad.Tests/NoteSafetyJourneys.cs`
- `docs/testing.md`
- `docs/architecture.md`

## Contracts
- new `failed-save-retry`; keep `save-delay-state-machine` and the store-unavailable rows passing.

## Approve
2027-01-01, typed as `/pstack:poteto-mode` arguments, verbatim:

> A53-failed-save-retry: Approve, including the missing-folder fix, with these changes. Put them on the card before the build.
>
> 1. Cap the retry wait at 5 seconds, not 30, for typed text and everything else. If my chosen save delay is longer than 5 seconds, use that delay.
> 2. The Advisor ran the missing-folder case in a throwaway copy: typing and then quitting closed the app with no prompt, and the typing was lost. Add that as a test, shown failing first. After the fix, the prompt must appear, and once the folder is back, Retry must save the typed text.
>
> Build and code review at Codex Terra medium, and the design review at Claude Sonnet high, are approved. Ask me before each fix run, saying what failed and why.
>
> Normal builds, tests, the gate, short repeats and the app's own background work are fine; don't stop to ask about them. Anything you start must have an end: a set number of runs or a time limit, and nothing left running when the step is done. Warn me with ⚠️⚠️ and wait for my yes only before something meant to strain the PC, or likely to keep it near full CPU or memory for more than a few minutes. This covers Codex and helpers too.
>
> When it's ready for my hand test, give me short steps in plain words. Don't merge.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 7, 8: journeys (with type-then-Quit) and harness event | `dotnet test product/AntiNotepad.Tests` shows the new journeys FAIL |
| 1 | A | 2 | terra:medium | After 1, 2, 3: shared retry | move, delete, setting journeys pass |
| 1 | A | 3 | terra:medium | After 4, 5: warning | hidden-then-open journey passes |
| 1 | A | 4 | terra:medium | After 6, 7: missing folder | folder journeys pass |
| 1 | A | 5 | terra:medium | After 1, 2: selftest, contract, docs | `pwsh -NoProfile -File tools/gate.ps1 -Task A53-failed-save-retry -Offline` passes |

## For Codex
**Fix 1 (2027-01-02; APPROVED by the user, who said "Run fix": do the work now, do not ask again; cause: plan):** the build stopped in step 5 because `SelfTest/Store.cs:399` still expects a disappeared folder to count as a successful save, which After 6 reverses. The partial change in the worktree stays; finish it. (a) Update only that check to expect failure, dirty text kept, nothing created; the startup-unavailable check stays unchanged. (b) Make the hidden-then-open journey depend on After 5: it passed without it, so keep the next automatic retry from being what raises the warning (for example a long save delay). (c) Finish step 5: contract, selftest, docs, gate. (d) Report which new journeys were seen failing before their code existed.

Role: terra (`docs/agents.md`), because it is a small build on known files. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files; re-read before editing.
- **Read first (links, not pasted text):** `.claude/rules/coding.md`, `docs/architecture.md` ("Save path"), `docs/testing.md`, `UI/SaveTiming.cs`, `BlockedSaveKeepsTextAndRetrySaves` in `product/AntiNotepad.Tests/NoteSafetyJourneys.cs`, `.coord/lessons.md`. Open these yourself and look up library details with Context7 or web search; never put project code or personal details in a search.
- **Computer rule (user, verbatim):** "Normal builds, tests, the gate, short repeats and the app's own background work are fine; don't stop to ask about them. Anything you start must have an end: a set number of runs or a time limit, and nothing left running when the step is done. Warn me with ⚠️⚠️ and wait for my yes only before something meant to strain the PC, or likely to keep it near full CPU or memory for more than a few minutes. This covers Codex and helpers too. The retry this ticket adds is part of the app, so this rule doesn't block it."
- Build exactly the Plan's "After" lines for the Files above; no drive-by changes. If the Findings are wrong, stop and report that.
- For app inputs, build into `build/<ID-slug>-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`, delete the folder. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task <ID-slug> -Offline`.
- Run every changed script before reporting, or name each script not run and why. The brief must name the steps Claude performs.
- Never open, type into or close AntiNotepad; running a build's `--selftest` with `ANTINOTEPAD_DATA` set to a disposable folder is allowed when the run mode permits a build and is not launching the app. Never run `--quit`, never edit `.coord/STATUS.md` or this card. Offline checks only (no bash, ports, servers or browser). Codex runs no git itself; scripts it runs may run read-only git.
- Done means: <observable result from the "After" parts>; the Plan's tests exist and pass; gate passes; app inputs require build 0 warnings and `SELFTEST PASS`, while loop-only checks may show SKIP - loop-only.
- Stop if Findings or plan are wrong, a scenario cannot run offline, out-of-scope changes are needed, or a third major fix is needed.
- Order: write the Scenarios and show them failing, build, run them and the gate, run the lens review once, fix proven majors, rerun the checks, report. Self-review: if a bulleted failure rule still happens, fix it, up to 2 majors; a very small fix is allowed if you first send a one-line text update. Post [STEP n START] before you begin step n and [STEP n DONE] when it passes its Pass scenario, each as its own short text update. Stop and hand back if the gate still fails after a fix, a change outside Files is needed, the Findings are wrong, a scenario cannot run offline, or a third major fix is needed.
- Director role: run the `lens_reviewer` agent on your diff and fix proven majors; workers apply the same checklist.

Report `.coord/reports/<ID-slug>.md`, short: 1 Summary; 2 Change list (`file:lines | what | Plan line`); 3 Behavior changes (public results, shared state, timing, defaults; "None" only if true); 4 Out-of-scope files; 5 Plan deviations; 6 Contracts; 7 Lens review; 8 Checks run; 9 Hand checks for the user.

## Check
- Gate (after plan fix): FAIL: selftest 2 rows, design contract 726/687; 70 tests pass.
- Codex review: rework, 5 majors (`.coord/reports/A53-failed-save-retry.review.md`).
- Misses: found at gate; cause plan; the Files list left out `SelfTest/Store.cs` and did not allow for `PadWindow.cs` being at its size limit; should have been caught at Plan.
- Misses: found at review; cause code; ordering and in-flight cases; caught by review.
- Fix round r1: gate PASS (75 tests, selftest).
- Codex re-review r1: rework, 1 major (shared batch keeps the first caller's schedules).
- Design review: accept-with-followup (major is local; sync failure keeps schedules; quiet show skips the retry; follow-up: save coordinator).
- Misses: first fix launch did nothing; cause: card wording asked Codex to wait for a yes.
- Fix round r2 (user yes, 2027-01-02): gate PASS (80 tests, selftest); the 16 A53 journeys passed 5 of 5 runs.
- Codex review r2: accept, no findings. Verdict: accepted.
- Leftovers (none can lose or damage notes, by reading): `HiddenInFlightFailureWarnsAfterOpening` passed before its fix, so that exact ordering is not proven by a test (`SharedHiddenBatchWarnsAfterOpening` covers the related fault); save logic still lives in `PadWindow` (idea: save-coordinator).
- Leftover seen at hand-test setup (by reading; older than this item): when the notes folder is the app's own folder (dev copies, or the fallback when notes could not be moved), the log recreates a renamed-away folder. The original folder is untouched.
- Tidy (2027-01-02): product commits folded into one after the card commit; the in-between states did not pass the gate.
- Verdict: accepted.

## Hand test
Setup (2027-01-02): dev copy `red`; its notes copied to `AntiNotepadDevelopment\red-a53-notes`, pointer `red\location.json`. Delete the pointer and that folder after the test.

**Result (2027-01-02, red dev copy): PASS.** The user's words, verbatim, with five screenshots:

> 1. yes i got the couldn't save message and passed by it self
> 2. got the couldn't save message as soon as i started typing
> 3. passed
> 4. passed
> 5. passed
>
> everything went well
