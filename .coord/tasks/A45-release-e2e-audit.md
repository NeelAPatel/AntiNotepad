# A45-release-e2e-audit: feature and item coverage before release

Card: .coord/tasks/A45-release-e2e.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Role: terra (gpt-6.1-terra medium), read-only. You run in the main checkout on `dev` (8ab7de08): never switch, merge, commit or write files. Read-only git is fine. Never launch or kill AntiNotepad. Read `AGENTS.md`, then the card. Already run by Claude, do not repeat: full gate PASS, Release build 0 warnings, Release `--selftest` PASS (122 contract rows: 120 pass, 1 manual, 1 deferred).

A **Major** problem is: lost or wrong note or settings data, a crash, a feature that does not work, slower show or hide, or visibly broken UI. Everything else is Minor. Claim a bug only with a quoted code path; otherwise label it "suspected".

## Answer these
1. **Features:** one row for every row of `docs/feature-register.md`: `feature | auto, partial or none | check (file:line) | what is not proven | hand step (one line)`. A check counts only if it would fail when the feature breaks.
2. **Merged work:** for each product item in `git log v0.7.2..HEAD -- product` (group by item ID): what it promised (card in `.coord/tasks/`), which check covers it, what is not proven.
3. **Upgrade safety:** from `git diff v0.7.2..HEAD -- product`, every change to saved notes, settings keys or defaults, folders, instance identity, startup, quit and save timing. Would a user on v0.7.2 data lose or see anything change on upgrade?
4. **Missing:** user-facing features in code but not in the register; name the `manual` and `deferred` rows in `product/AntiNotepad/SelfTest/Contracts.cs`.
5. **Bugs:** Major first, then Minor.

## Final message: the report
Your final message is the report; never write it to a file. Sections 1-5, short, tables preferred, each claim with evidence. End with `READY: yes` or `READY: no - <what is missing>`.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Coverage of every register feature (question 1) | report has one row per register row |
| 1 | A | 2 | terra:medium | Merged items and upgrade safety (questions 2, 3) | report has sections 2 and 3 with file:line |
| 1 | A | 3 | terra:medium | Gaps and ranked bugs (questions 4, 5) | report ends with a READY line |
