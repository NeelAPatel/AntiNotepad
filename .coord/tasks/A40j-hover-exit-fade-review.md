# A40j-hover-exit-fade-review: lens review of A40j-hover-exit-fade

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `refactor/A40j-hover-exit-fade` (already checked out; never switch, merge, commit or edit product files).
Tier: Medium

## Inputs
- Card `.coord/tasks/A40j-hover-exit-fade.md` (Findings F4c, Plan, Check), brief `.coord/tasks/A40j-hover-exit-fade-b1.md`, report `.coord/reports/A40j-hover-exit-fade.md`.
- Diff: `git diff refactor/A40-ui-library...HEAD -- product`.

## Do
Check that: (1) the UI-thread crash hook in `Program.cs` now runs in `AfterSetup`, logs the same way as before, and nothing in `Main`/`RunApplication` touches `Dispatcher` before the builder starts (also look for static initializers reached before `StartWithClassicDesktopLifetime` that touch `Dispatcher.UIThread`, e.g. in `Store`, `SingleInstanceService`, `NotesSession`, `RuntimeLog`, `AppLaunch`; report any you find); (2) crash logging for UI-thread exceptions still works for exceptions after setup, and say what is lost for any exception between process start and setup (there should be none on the UI dispatcher); (3) `SelfTest/Startup.cs` checks fail on the old code and pass on the new (the old `Program.cs` is `git show refactor/A40-ui-library:product/AntiNotepad/Program.cs`), restore every static they set, and are registered in `Contracts.cs`, not `Run.cs`; (4) no control, token or curve changed. Follow `.agents/skills/lens-review/SKILL.md`. You may build into `build/A40j-hover-exit-fade-review` and run `--selftest`; stop any process you start and delete the folder after. Never launch the app window. Never change files under `product/`.

## Write: `.coord/reports/A40j-hover-exit-fade.review.md`
In the skill's format. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
