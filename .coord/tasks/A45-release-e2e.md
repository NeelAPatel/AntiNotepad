# A45-release-e2e: full end-to-end test of dev, then release to main

Tier: High · release of the whole product
State: accepted
Branch: `chore/A45-release-e2e` in `.claude/worktrees/chore/A45-release-e2e` (created at Approve)
Overrides: user, 2026-12-10: this item chat (not the director) cuts the release once all tests pass; Codex Sol allowed for major bug fixes.
Director: Master 9 · LPv6.1.0 · push-triage local_504091a6-02cc-4d97-b03e-4a4cd88d9495
Planned on: 8ab7de0841a6a36cac23c983cdfa3fa77903a7ad

## Request
Follow `docs/planning.md`; mark guesses and retain the user's words.
- **Your words (2026-12-10):** "run a subchat that performs a full e2e test of all features and items on dev. That chat will be responsible for the full test and cut a release to main if and when all tests pass. Because this is for main release, you are allowed to use Codex sol for major bug fixes. The e2e test must cover all UI, UX, and motion design guidelines and practical automated tests, and ensure that our UI/UX/Motion libraries that we built in recent AXX tickets are well written and used."
- **Change:** test every feature and item on dev; fix major bugs; release to main when all tests pass.
- **Like:** `docs/feature-register.md`, `docs/design-contract.md`, `docs/design-fluent.md`, `docs/design-systems.md`, `docs/intent/`, the A40 UI library, `docs/speed-baseline.md`.
- **Never:** release with a failed or skipped check counted as passed; type into or stop the installed copy; Computer Use without the user's go; work around a hook.
- **You will see:** (guess) a test report marking each feature and guideline pass, fail or not checked; a short hand-test list; the release on main.
- **Trimmed (user, 2026-12-11):** about 10 hand steps; untested feature rows do not block this release. Lasting coverage is A46, the UI/logic split is A47.
- **Not in this item:** new features and redesigns; extras go to `.coord/pending.md`.

## Findings
- **Kind and why:** process; 47 product commits since v0.7.2 have no release-wide test.
- **Now:** full gate, Release build and `--selftest` PASS (120 contract rows pass, 1 manual, 1 deferred). 73 register features: 0 fully tested, 49 partly, 24 not at all; the register misses about 7 more.
- **Design:** no proven rule violation; most rules cannot be judged by reading code. Library review is incomplete.
- **Bugs:** no proven new Major. Minor: Reduce motion ignored by toast buttons, list check mark and row highlight. Unclear: with Reduce motion, a touchpad swipe that does not slow down returns instead of paging (unchanged since v0.7.2). Antipad import removal was approved in A44.
- **Speed:** hot files unchanged since A39d's run (28.4 ms vs 28.5 baseline).
- **Not checked:** packaging dry run (needs .NET 10 SDK; this PC has 11 only).
- **Source:** `.coord/reports/A45-release-e2e-audit.md`.

## Plan
- **Current:**
  1. main is v0.7.2; dev carries the new UI library, splits and dev-copy identity, version still 0.7.2.
  2. No test proves v0.7.2 data loads unchanged.
  3. The feature register lacks about 7 features.
  4. -- Finish --
- **After:** dev is versioned, upgrade-tested and ready to release as v0.8.0.
  - 1. The version is 0.8.0 and the release notes describe what is new since v0.7.2.
  - 2. A selftest with a CONTRACTS row (supporting scope) builds a v0.7.2 data set in temporary folders, with a listed inventory of notes, note metadata and non-default settings, and resolves it through `NotesLocation.Resolve` at the default place and through a `location.json` pointer. A dropped note and a changed setting each fail it on their own. It runs no import or migration step: a v0.7.2 folder needs none.
  - 3. `docs/feature-register.md` is replaced by `.coord/reports/A45-release-e2e-feature-table.md` (feature IDs, user's area grouping; supporting scope).
- **Then, by Claude:**
  - Library review: a verdict per library file and per use outside the library; each violation ranked.
  - `.coord/reports/A45-release-e2e-test-report.md`: pass, fail or not checked by area and design rule, with evidence. The feature table ships with its honest marks and is not a gate.
  - Hand walk of about 10 steps: show and hide speed; type and save; quit and restart keeps edits; copy of real notes opens complete; note navigation; Settings opens; A40-changed controls; Reduce motion. Then READY.
- **Release bar:** gate, selftest, Release build and packaged zip pass; no open Major (lost data, crash, broken feature, slower show, visibly broken UI); the hand walk passes; what is not checked is listed by area and the user accepts it before the tag.
- **Antipad upgrade states:** not retested; A44 removed that import on the user's word.
- **Release steps** (after the merge; `docs/dev-loop.md` Release, `docs/releasing.md`):
  1. Take the merged dev commit; gate, Release selftest and package it; check the zip checksum, unzip to a temporary folder and run its `--selftest`.
  2. `git merge-base --is-ancestor main dev`, then `git branch -f main <that commit>` and `git tag -a v0.8.0 <that commit> -m "AntiNotepad 0.8.0"`.
  3. The user runs `git push origin main v0.8.0` in their own terminal (hook). This publishes a public GitHub Release with a zip.
  4. Check `git ls-remote` shows both on that commit, the workflow is green and the release lists the zip and SHA256SUMS.
- **Pstack:** `/pstack:how` done by Codex audits; Plan review by Codex; `/pstack:tdd` for any Major fix; no lab (nothing visible changes); `/pstack:architect` not needed.
- **Assess:** None. Linear, no child chats.
- **Expected time:** over an hour.
- **Must not change:** app behavior (except a proven Major fix), saved data format, the installed copy.
- **Scope questions:** Minor findings stay out unless the user adds them.
- **Failure rules:**
  - The upgrade test passes against data v0.7.2 could not have written: build the fixture from v0.7.2 source.
  - The upgrade test or hand step touches real folders: temporary folders only; a copied notes folder must hold no `location.json` (the dev copy follows it).
  - Release notes claim something not on dev or name private details (public repo).
- **Scenarios:** upgrade check fails for a dropped note and again for a changed setting, then passes; the unzipped build prints `SELFTEST PASS`; user opens the new build on a copy of real notes and sees every note.
- **Test plan:** selftest and CONTRACTS row; hand walk of about 10 steps.
- **Gates:** gate (build, selftest, design checks); Codex review; design review (High); hand test.
- **Run table:** one Approve yes covers every row.
  | Run | Model:effort | Notes |
  |---|---|---|
  | Library review, 2 read-only halves | terra:medium | completes the audit |
  | Build | terra:medium | After 1-3 |
  | Fix (max 2) | terra:high | only if a check fails |
  | Major bug fix | sol:high | only for a proven Major |
  | Code review | terra:high | read-only |
  | Design review | Claude Sonnet high | High tier |
- **Needs from you:** install the .NET 10 SDK (`winget install Microsoft.DotNet.SDK.10`); confirm version 0.8.0; the hand walk; the push.

## Files
Codex:
- `product/AntiNotepad/AppInfo.props`
- `product/AntiNotepad/SelfTest/Upgrade.cs`
- `product/AntiNotepad/SelfTest/Run.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `docs/feature-register.md`
- `.github/release-notes-template.md`
- Fix round r4 only (user, 2026-12-13: "Fix both"): `product/AntiNotepad/UI/Controls/Buttons/RowButton.cs`, `product/AntiNotepad/UI/Controls/Settings/SettingsSidebar.cs`, `product/AntiNotepad/UI/PadMenu.cs`, `product/AntiNotepad/UI/Controls/Menus/SkinFlyout.cs`, `product/AntiNotepad/Editor/PadView.cs`

## Contracts
- New row: v0.7.2 notes and settings load unchanged.

## Approve
User, 2026-12-11: "Approve Trimmed, create A46 and 47 accordingly" (choices shown: the trimmed plan above; either choice creates the branch and starts the run table's Codex and design review runs).

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 2: upgrade selftest, shown failing first | `--selftest` prints `SELFTEST PASS` |
| 1 | A | 2 | terra:medium | After 1: version and release notes | `AppInfo.props` reads 0.8.0 |
| 1 | A | 3 | terra:medium | After 3: register rows | every new row names an existing file |

## For Codex
Role: terra (`docs/agents.md`), because this is a small build with tests. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files.
- Build exactly After 1-3. No product behavior changes. Read-only git is allowed (use `git show v0.7.2:<path>` for the old formats).
- Build into `build/A45-release-e2e-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`, delete the folder. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A45-release-e2e -Offline`.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or this card. Offline checks only.
- Done means: After 1-3 hold, the new check was shown failing then passing, gate passes with build 0 warnings and `SELFTEST PASS`.
- Stop if Findings or plan are wrong, a change outside Files is needed, or a third major fix is needed. Post [STEP n START] and [STEP n DONE].

Report `.coord/reports/A45-release-e2e.md`, short: Summary; Change list; Behavior changes; Out-of-scope files; Plan deviations; Contracts; Lens review; Checks run; Hand checks.

## Check
- Gate: PASS (2026-12-12). Local release package, unzipped selftest and checksum: pass.
- Codex code review (Terra high): accept; 1 minor (Antipad note), fixed in the release notes.
- Design review: accept-with-followup. Findings: (1) upgrade fixture has no slotted or trashed note, so their loss would pass; (2) fixture patches its settings with string replacements; (3) Antipad line sat under "Fixes", moved to "Upgrading".
- Findings 1 and 2: fixed in r3 (user 2026-12-13: "Yes, run the fix"); gate PASS after it, including the upgrade-v072 row.
- Misses: found at design review; cause: test (blank slots, empty trash); caught by design review; should have been caught by the card's inventory list; lesson: a data fixture names every container it must fill.
- r4 (2026-12-13): gate PASS. Row highlight changed (cause read from source, needs a drag hand test). Right-click reopen not fixed: Codex found no approach that keeps left-click and submenu behavior.
- r5 (2026-12-13): gate PASS; Codex re-review of r4 and r5 (Terra high): accept, no proven findings.
- Design review (r4, r5): accept. 2 notes, no change now: the reopened menu reuses its entries; a preview-only name.
- Misses: found at hand test; cause: code (sidebar wash read before the button state updated); caught by user; should have been caught by the library review; lesson: hover and pressed looks follow properties, not pointer events.
- Misses: found at hand test; cause: code (menu rebuilt without right-click reopen); caught by user; should have been caught by the menu item's hand test; lesson: a replaced control is compared with how Windows behaves, including a second right-click.
- Tidy-up: branch commits folded to one per change; gate re-run at the tip.
- Verdict: accepted.

## Hand test
User, 2026-12-13, verbatim: "Typical windows applications have a animation when they minimize or unminimize a window. I'm not sure how do deal with that considering the app minimizes into the system tray, but has an entry in the task bar when visible. Right now it just pops in and out with no animation. Test 1 - feedback. 2 - passed. 3 - launch script doesnt work"
- 1: feedback only; show/hide animation code is unchanged since v0.7.2 (idea row `show-hide-animation`).
- 2: passed.
- 3: not yet run. The chat's command started the exe without the dev variables, so it took the installed copy's identity and exited (installed copy running; real notes last written 2026-12-11, unchanged). Command replaced by `tools/dev.ps1`.

Full walk, user, 2026-12-13, verbatim:
> 1. passed 2. passed 3. passed 4. passed
> 5. really hard to describe: be on position #2 going to #1, swiping somehow skips the animation with #2 sliding away to the right and #1 sliding in at the same time (this animation works fine when sliding from #3 to 2 for example). The animation exists if i do the scrolling slowly but i have to be much slower than i normally do it. The same issue happens from being on the last now for example #8/8 --> swiping for a new note to the right
> 6. 90% Passed. Everything works as expected, but i noticed the tabs are behaving strangely: If i click and drag any of them, its hover wash (and i think two washes??) gets left behind until i move my mouse over them. (screenshot: hovering over Editor after the click drag over the other entries)
> 7. Passed. Everything works, i coudln't find a number field so i used experimental. unsure why the experimental field's numberfield is stretched though. Bug?
> 8. passed
> 9. Passed.. almost. Right click menu in all apps if you right click in the same place it just clears the old one and relaunches quickly. here you cant. Rightclick --> opened --> rightclick in same exact spot; nothing happens; right click in a different spot, old one closes thats it
> 10. passed

Chat's reading (from code, not reproduced):
- 5: swipe code unchanged since v0.7.2, so not new. Likely leftover touchpad input cuts the slide at either end of the list. Idea row `swipe-end-slide`.
- 6: Settings sidebar is new since v0.7.2. Likely the hover wash is refreshed only on enter/exit and press/release events, which go stale in a drag.
- 7: the number field is only on the developer "Control preview" page, not in a release build. Idea row `preview-number-width`.
- 9: the menu was rebuilt since v0.7.2 (now a flyout). Whether v0.7.2 did the same is not checked.
User, 2026-12-13: "Fix both" (steps 6 and 9; Codex Terra medium). Fix brief: `A45-release-e2e-r4.md`.
Rounds raised (user, 2026-12-13, up to -r4): "Allow up to r4"
Rounds raised (user, 2026-12-13, up to -r5): "Yes, up to r5"
Retest after r4/r5, user, 2026-12-13: "rightclick passed. run the review". Step 9: pass. Step 6: pass ("Tabs pass").

## Release
v0.8.0, published 2026-12-13: `main` and the tag on 63e2fd65 (same as dev); release workflow passed; zip and SHA256SUMS on the GitHub Release. The user upgraded the installed copy the same day.
