# A53-failed-save-retry-plan: adversarial review of the draft plan

Card: .coord/tasks/A53-failed-save-retry.md

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Role: terra (Terra medium), read-only. Read `AGENTS.md`, then the card. Do not edit files, build, test, or run git. Offline. Never open, type into or close AntiNotepad.

**Computer rule (user, verbatim):** "Normal builds, tests, the gate, short repeats and the app's own background work are fine; don't stop to ask about them. Anything you start must have an end: a set number of runs or a time limit, and nothing left running when the step is done. Warn me with ⚠️⚠️ and wait for my yes only before something meant to strain the PC, or likely to keep it near full CPU or memory for more than a few minutes. This covers Codex and helpers too. The retry this ticket adds is part of the app, so this rule doesn't block it."

Goal: a failed save of any change is tried again by itself until it works, with one gentle warning, so the user does not lose a change.

## Job
Try to break the plan against the current code. Trace real paths; quote `file:line`. Report only what the code shows will go wrong or stay unfixed; leave out style and naming. No findings is a valid result.
Check in particular:
1. Is any way a change can fail to reach disk still not retried after After 1-7 (including `Save()` callers, notes-folder move, restore, trash, slots, settings, window position)?
2. Can the shared retry double-count, never stop, loop on a hidden pad, or collide with typed-text timers, session end, quit or `SwitchFolder`?
3. Would each planned journey really fail today and pass after, on the `PadHarness` helper?
4. Any claim in Findings that is wrong?
5. Is there a smaller shape that meets the Request? Are Files missing or extra?
6. Any library or Windows behavior claimed without a probe or a "guess" label.

## Report
Your last message, under 60 lines: verdict (ready / change first), findings each with severity, `file:line` evidence and the smallest fix, then open questions.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Adversarial read-only review of the plan | Last message gives a verdict with `file:line` evidence |
