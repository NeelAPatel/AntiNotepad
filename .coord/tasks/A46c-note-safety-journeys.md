# A46c-note-safety-journeys: robot tests for the ways a note could be lost

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · test coverage
State: checking
Branch: `chore/A46c-note-safety-journeys` in `.claude/worktrees/chore/A46c-note-safety-journeys` (created at Approve)
Overrides: none
Director: Master 9 · LPv6.1.0 · push-triage local_504091a6-02cc-4d97-b03e-4a4cd88d9495
Planned on: 34b87ba384587ab57e7bc87e6bf5bcb54764f885

## Children
None.

## Request
Follow `docs/planning.md`; mark guesses and retain the user's words.
- **Your words:** "we need to start making some sort of test coverage that can be used even when the app evolves in terms of features and design" (2026-12-10); Split A46b into lettered steps, "Living test coverage" names the whole A46 family (2027-01-01); "we wanted to ensure that future development doesnt' somehow disrupt a feature or UI layout, but still be flexible for changes here and there" (2026-12-28).
- **Change:** one shared helper opens a pad on a disposable folder; then one test each, through real keys and clicks:
  - type, wait for autosave, reload without quitting;
  - delete, restart, restore from Trash in Search;
  - delete forever removes only the chosen note;
  - move earlier and later survives a reload;
  - keep in a slot, clear it, undo;
  - a blocked save keeps the text and asks; Retry saves it.
  - `docs/testing.md`, one page in plain words: the two kinds of test, the journeys, how to add one, what stays by hand. `AGENTS.md` links to it.
- **Keep:** app behavior and look; every existing check; the test program under 30 seconds (about 9.4 s today).
- **Never:** touch real notes; start or stop the installed app; register a hotkey, tray icon or clipboard watcher. Never call an app action directly where the user would press something.
- **You will see:** no change in the app; a short testing page; the gate listing more tests.
- **Pass:** each journey fails once with its own action disconnected, then passes; the finished set passes 10 runs in a row.
- **If a journey finds a real app bug:** report it and stop that journey. Do not fix the app here.
- **Stays by hand:** global hotkey, tray, clipboard, the Windows folder picker, and typing just before a Windows restart.
- **Not in this item:** old notes sample (A46d), feature map (A46e), moving code (A47), release changes, screenshot comparison, layout rules.
- **Waiting:** a journey waits for the result with a time limit (e.g. until the file holds the text), never one fixed sleep.
- **Guide also says:** step fades by hand where possible, otherwise wait for a result; the row and toast hover tests still use real time (250 ms stall passes, 300 ms fails).
- **Who builds:** Codex was unavailable on 2027-01-01 (user, for A46b: "Codex is not available till 5pm so you'll have to self manage"). Until it is back this chat does its own Findings, rechecking the facts against current dev. At Approve ask who builds, with exact model and effort; no Codex run before that answer.
- **Facts:** `.coord/research/A46b-refresh-2027-01-01.md`.

## Findings
- **Kind and why:** process (test coverage); nothing tests most ways a note can be lost, and A43 and A47 will change that code.
- **Now** (rechecked 2027-01-01 on dev 34b87ba3):
  - 58 tests, all pass, 9.5 s. Only one journey reloads notes: delete, Undo button (`product/AntiNotepad.Tests/DeleteUndoJourney.cs:24`).
  - App code is unchanged since the facts file's probes (`git diff 6c6c2c6e HEAD -- product/AntiNotepad` is empty), so its six tried journeys and traps still apply.
  - Autosave waits 400 ms; its timer fires only with a real `await`, not the current `WaitFor` loop.
  - Move, keep in slot and Trash have no default key. The disposable settings can assign the first two; Trash has a button.
  - A failed autosave shows a toast; the Retry prompt appears only on Quit (`product/AntiNotepad/UI/PadWindow.cs:283`).
  - Both pad tests copy the same setup (`product/AntiNotepad.Tests/HoverJourney.cs:23`).
- **Where / Risk:** test project and docs only. Risk: a journey that passes without testing; one plant per journey covers it.
- **Source:** own scout (Codex unavailable, per Request); `.coord/research/A46b-refresh-2027-01-01.md`.

## Plan
- **Current:**
  1. Each pad test builds its own pad on a temp folder and clicks through Avalonia input.
  2. Waiting is a loop with a 5 s limit that never lets a timer fire.
- **After:** six robot journeys protect notes; one page explains the tests.
  - 1. One shared helper opens and restarts a pad on a disposable folder, clicks, presses keys and waits with a time limit. The two existing journeys use it; their checks are unchanged.
  - 2. Type; autosave puts it on disk; a second load reads it, without quitting.
  - 3. Delete, restart, Search, Trash button, Enter: the note is back after reload.
  - 4. Ctrl+Delete on one of two Trash notes: only that one is gone from disk.
  - 5. Move earlier, then later: the order survives a reload.
  - 6. Keep in slot, Clear slot button, Ctrl+Z: the text is back after reload.
  - 7. With `index.json` held by another handle, Quit keeps the text and asks; release, Retry: saved.
  - 8. `docs/testing.md`, one plain page: two kinds of test, journeys, how to add one, what stays by hand. `AGENTS.md` links to it.
- **Added at Approve** (tightens the tests):
  - After 5: reload and check the order after move earlier, and again after move later; break each direction once, the test fails both times.
  - After 2-7: new journeys never call `Store.Save()` or `Store.Flush()` before checking disk; they wait (time limit) for the app's own save or a normal quit, then read with a new Store. Setup before the pad opens may save.
  - After 7: while held, check the prompt shows, the new text is still in the pad and disk has the old text; after Retry, disk has the new text.
- **Pstack:** poteto-mode feature playbook. Run: own scout in place of `/pstack:how`. Skipped: `/pstack:architect` (no new structure), `/pstack:tdd` (no bug), `/pstack:interrogate` (needs Codex).
- **Assess:** None.
- **Expected time:** under an hour from Approve to READY if Claude builds.
- **Must not change:** app code, behavior and look; every existing check; test program under 30 s.
- **Scope questions:** None. Starting notes and shortcut keys are test setup; every user action is a real key or click.
- **Failure rules:**
  - A journey passes with its action disconnected: rewrite it; each asserts the state before and after.
  - A journey finds a real app bug: report it, stop that journey, no app fix.
  - A fixed sleep or a random failure: wait on the result; 10 clean runs in a row.
  - A plant survives: `git diff -- product/AntiNotepad` is empty before every commit.
- **Scenarios:** for each After 2-7, disconnect that action in the app for a moment (autosave write, restore, remove, swap, slot undo, Retry): the journey fails; restore: it passes. The gate lists 64 tests.
- **Test plan:** six plants, then the test program 10 times in a row, then the gate. No hand test (nothing visible).
- **Gates:** format, build with 0 warnings, self-test, test program (catches a broken journey), loop-lint (the new link).
- **Run table:** one Approve yes covers every row.
  | Run | Model:effort | Notes |
  |---|---|---|
  | build and check | claude-sonnet-5-6:medium | this chat writes tests and docs |
  | review | claude-sonnet-5-6:medium | fresh read-only `reviewer` agent; replaces the Codex review (override) |
- **Needs from you:** Approve, or name another builder.

## Files
- `product/AntiNotepad.Tests/PadHarness.cs`
- `product/AntiNotepad.Tests/NoteSafetyJourneys.cs`
- `product/AntiNotepad.Tests/DeleteUndoJourney.cs`
- `product/AntiNotepad.Tests/HoverJourney.cs`
- `docs/testing.md`
- `AGENTS.md`

## Contracts
None: test-only, no app promise changes.

## Approve
2027-01-01, the user, verbatim:
> /pstack:poteto-mode A46c-note-safety-journeys: Approve, with the three additions below.
> Re-read the card first. Claude Sonnet 5.6 medium builds and checks in this chat. A fresh read-only Claude Sonnet 5.6 medium reviewer replaces the Codex review. No Codex runs.
>
> Add these to the Plan, then build. They only tighten the tests, so don't ask me to approve again:
> 1. After 5 (move): reload and check the order after the move earlier, and again after the move later. Moving there and back ends in the starting order, so a final check alone proves nothing. Break each direction once; the test must fail both times.
> 2. After 2-7 (saving): the new journeys never call Store.Save() or Store.Flush() themselves before checking the disk. They wait, with a time limit, for the app's own save or a normal quit, then read the folder with a new Store. Setup before the pad opens may save.
> 3. After 7 (blocked save): while the file is held, check that the prompt shows, the new text is still in the pad, and the disk still has the old text. After Retry, check that the disk has the new text.
>
> If a journey finds a real app bug, stop that journey and tell me; don't fix the app here. Ask me again only if the scope, files or models change. When the checks pass, show READY with the merge command.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | sonnet:medium | After 1: shared helper | existing 58 tests pass |
| 1 | A | 2 | sonnet:medium | After 2, 3, 4: autosave, restore, delete forever | each plant fails, then passes |
| 1 | A | 3 | sonnet:medium | After 5, 6, 7: move, slot, Retry | each plant fails, then passes |
| 1 | A | 4 | sonnet:medium | After 8: testing page and link | 10 clean runs; gate PASS |

## For Codex
Role: terra (`docs/agents.md`), used only if the user picks Codex at Approve. Then: build the After lines in Files; temporary plants in app code are allowed and must be removed; follow `docs/coding.md`; offline checks; gate `pwsh -NoProfile -File tools/gate.ps1 -Task A46c-note-safety-journeys -Offline`; report in `.coord/reports/A46c-note-safety-journeys.md`.

## Check
- Misses (2027-01-01; found at Check, by the user; should have been caught by the item chat; lesson pending, user will run `/pstack:correct`): the Claude reviewer ran one busy loop per core (`nproc` = 16, `timeout` 120 to 540 s) in 7 runs from 13:46 to about 14:18, PC at 100% CPU, without asking or saying. The brief asked it to hunt flaky waits and set no resource limit. Log: subagent `agent-a361171bd56b14c44`.

- Re-review (2027-01-01, normal load): accept-with-followup. The three follow-ups are done; no second re-review (user: no new subagents). Retry plant and 10 runs rerun at normal load.

- Gate: PASS (warnings: card and loop docs over size budget).
- Codex use check: warns that no Codex build or review ran; expected, Approve set Claude to build and review.
- Difference, justified: the blocked save also holds the note's body file, otherwise "disk still has the old text" is false.
- Difference, justified: Reload loads a copy of the folder, so a read cannot block the pad's own save.
- Difference, within plan: the three re-review follow-ups.
- Noticed (proposal, not fixed here): a failed move save is not retried until the next edit or quit (read in code, not run).
- Tidy-up: the two follow-up code commits folded into the earlier test-fix commit; code unchanged by the fold.
- Verdict: accepted.

## Hand test
None (nothing visible).
