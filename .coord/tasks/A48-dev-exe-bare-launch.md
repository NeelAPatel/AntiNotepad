# A48-dev-exe-bare-launch: Production, Pre-release and Developer builds stay apart; Production notes are safe

Tier: High · set by the item chat in Findings (startup, quit and notes folder; docs/loop.md "Tiers")
State: accepted
Branch: `fix/A48-dev-exe-bare-launch` in `.claude/worktrees/fix/A48-dev-exe-bare-launch` (created at Approve)
Overrides: none
Director: Master 9 · LPv6.1.0 · push-triage local_504091a6-02cc-4d97-b03e-4a4cd88d9495
Planned on: 01f2e6736f117ce71e8825769ff1a8b4974fd8ae

## Children
None.

## Request
Follow `docs/planning.md`; mark guesses and retain the user's words.
- **Your words:** "start A48-dev-exe-bare-launch" (2026-12-30). Pending row, from the A45-release-e2e hand walk (2026-12-13): "A dev build started without the dev variables takes the real app's identity and notes folder. Make a dev build refuse or isolate itself."
- **Keep:** the installed app behaves as today; `tools/dev.ps1`, `tools/dev.sh`, slot dev copies and self-tests keep working (guess, from docs/dev-loop.md use).
- **Never:** a dev build reads or writes the real notes folder, or signals or quits the installed copy. Reproducing the bug must never touch real data.
- **You will see:** to be agreed in the interview.
- **Not in this item:** the Pre-release installer and the updater (app-updates); idea: dev-start-with-windows. Tell the director at READY.

- **Scope change** (user, 2026-12-30, at Approve), verbatim: "i would rather fold all the different nuances into one ticket so this ticket becomes the defacto standard. Going forward we'll be creating and adding Check for Updates button within the app and self updating via github releases someday so we need proper isolation betewen Prod build i can use everyday, prerelease for a new version thats about to go live which is also an exe install, and all levels of developer builds. Only the Prod has notes that MUST be safe and isolated."
- **Change now:** three build kinds, isolated from each other: Production, Pre-release (installed exe), Developer (all levels, including plain IDE or `dotnet build`). Production notes are the ones that must be safe.
- **Later, not here:** the Check for Updates button and self-update from GitHub releases; this item must leave room for them.

- **Scope set** (user, 2026-12-30), verbatim: "Run both. When you write the Plan: define the standard for Production, Pre-release and Developer now, but build only the safe default, the Production mark and the block protecting my real notes. Leave the Pre-release installer for app-updates. Include a check that install and release builds carry the Production mark, and a safe upgrade of my installed copy."
- **Build now:** written standard for the three kinds; unmarked means Developer; Production mark in install and release builds; a block stopping non-Production builds from reaching real notes; a check that install and release builds carry the mark; a safe upgrade of the installed copy. **Leave to app-updates:** the Pre-release installer.

## Findings
Reports: `.coord/reports/A48-dev-exe-bare-launch-audit.md` (bare start) and `-channels-audit.md` (all three kinds), source only.
- Bare dev start takes the installed app's name (`Program.cs:41-47`); seen in the A45 hand walk.
- `AntiNotepadDev` defaults to false, so every unmarked build behaves as Production.
- A non-Production build can reach real notes through DATA, a `location.json` target, or an in-app folder move.
- `install.ps1` deletes old install folders without checking whether the notes folder is inside one.
- A dev build's Start with Windows toggle writes the installed Run value. Not notes; separate row.

## Plan
- **Interview** (user, 2026-12-30): "Refuse"; then the "Scope set" words above.
- **Current**:
  1. A build is Production unless built with `AntiNotepadDev=true`.
  2. A dev build shows "(dev)" only when so marked.
  3. With no DATA, any build takes the installed identity, home and notes.
  4. With DATA, a build opens whatever that folder or its pointer names, and can move notes anywhere.
  5. Install and release publish with no mark.
  6. Upgrading keeps the previous program files, not a copy of the notes.
  7. -- Finish --
- **After:** Only builds marked Production can reach the real notes; install and release carry the mark, and the upgrade keeps a copy of the notes.
  - 1. One property, `AntiNotepadChannel`. Only `production` is Production; missing or any other value is Developer. `prerelease` is reserved. It replaces `AntiNotepadDev`.
  - 2. Developer builds show "(dev)" and the dev icon; Production looks as today. `--selftest` prints `CHANNEL: production` or `CHANNEL: developer`.
  - 3. A Developer build without DATA shows "This is a development build. Start it with tools/dev.ps1." and exits 1, also with `--hidden` or `--quit`.
  - 4. A Developer build refuses any DATA, pointer target or folder-change source or target that equals, holds or sits inside the Production app home, its pointer's notes folder or `Documents\AntiNotepad`. It may read its own `location.json` as metadata, but checks the target before listing, logging, locking or signaling. Both in-app paths (move, and use folder next start) check in `NotesSession.cs` before list, copy, rename or pointer write. The workflow's earlier save of the open notes to the current folder, which already passed the startup check, stays as it is. Existing parts are link-resolved, missing tails appended; unsure means refuse. It also refuses a junction or symbolic link (file or folder, `LinkTarget` set) anywhere inside the DATA folder, its pointer's target, or a folder-change target, at startup and on both in-app paths; it compares the roots first, then scans without entering links. Cloud placeholder files are not links.
  - 5. `install.ps1` and `package-release.ps1` build with `production`, then run the staged exe's `--selftest` and stop unless it passes and prints `CHANNEL: production`; before quitting the running copy, or making the zip.
  - 6. Upgrade: an unreadable pointer stops it. After quit and before the swap it copies app home and the actual notes folder, separately, to a timestamped backup, and checks every file by hash; any failure stops it. A junction or symbolic link inside either stops it before the app is closed (cloud placeholders are not links). It also stops if app home or notes overlap, either way and links resolved, the install folder, any old-backup folder or the backup destination.
  - 7. `docs/build-channels.md` states the standard for all three kinds, marking what is not enforced yet, and lists the block's known limits (user: record, do not build): another spelling of the same folder (mapped drive, 8.3 short name), a hard link to a note file, and a folder swapped for a link just after the check, or a link added while a dev build runs, and a move whose old-copy rename lands on a missing Production notes folder of that exact name (guard review finding 1); `docs/decisions.md`, `docs/dev-loop.md` and README build steps match.
- **Pstack:** how (two Codex scouts), tdd (checks fail first), interrogate (plan and code review). Skipped: architect (one mark, one guard), reframe, UI lab (stock message box).
- **Assess:** None.
- **Expected time:** 1.5 to 2 hours to the hand test (guess). Smaller cut: items 1 to 5, leaving the upgrade copy out.
- **Must not change:** Production identity, app home, notes format, install path, shortcut, Run entry; dev slots, colors and data folders.
- **Not in this item:** see Request.
- **Scope questions:** upgrade the installed copy during the hand test, before READY (planned) or after merge?
- **Failure rules:**
  - A Production build must never refuse or be guarded.
  - A launcher start on `Documents\AntiNotepadDevelopment` succeeds when its resolved paths are separate and Production's location is readable (compare whole path parts).
  - Nothing signals, logs, creates, lists or moves before the guard passes; before that it only reads the two `location.json` pointers.
  - An unreadable Production pointer or unresolvable path refuses, with a message saying why.
  - Selftests use temp folders as fake Production roots, never the real ones.
- **Scenarios:** each shown failing before, passing after.
  - `--selftest`: unmarked and unknown marks are Developer; `production` is Production.
  - `--selftest`: `Program.Start` with spies over both kinds, DATA missing, empty, whitespace, path; args none, `--hidden`, `--quit`.
  - `--selftest`: guard matrix on fake roots: same, parent, child, DATA's pointer to fake Production notes (spies see no other effect), junction, case, relative, missing final folder, unreadable ancestor or pointer, name prefix, both folder-change paths.
  - Scripts, on fake roots with a nondefault pointer: each script rejects an unmarked staged build; test-mode upgrade leaves a hash-equal backup of home, nested notes and recovered files; a forced copy failure stops before the swap; overlap cases (parent, child, junction) stop.
  - Real entry (hand): installed running, double-click a new dev exe: message, no installed pad. Never double-click an old one.
- **Test plan:** rows below; `--selftest` on a Developer and a Production-marked build; `--design-dump` to a temp path still works. Hand: the real-entry scenario; `tools/dev.ps1` works; upgrade, then all notes present, no "(dev)", Start with Windows as before.
- **Gates:** gate.ps1; reproduction checks; Codex review (missed paths); design review (guard placement); hand test (real startup and upgrade).
- **Run table:** one Approve yes covers every row.
  | Run | Model:effort | Notes |
  |---|---|---|
  | Build | gpt-6.1-terra:medium | terra |
  | Fix (max 2) | gpt-6.1-terra:high | only after a failed gate, review or hand test |
  | Code review | gpt-6.1-terra:high | reviewer |
  | Design review | claude-sonnet:high | design-reviewer |
- **Needs from you:** the hand test and the upgrade in a normal terminal. Claude runs the test-mode install and packaging.

## Files
Codex:
- `product/AntiNotepad/AntiNotepad.csproj`
- `product/AntiNotepad/AppInfo.cs`
- `product/AntiNotepad/Program.cs`
- `product/AntiNotepad/NotesSession.cs`
- `product/AntiNotepad/Platform/Native.cs`
- `product/AntiNotepad/Platform/ProductionGuard.cs`
- `product/AntiNotepad/Platform/NotesLocation.cs`
- `product/AntiNotepad/SelfTest/App.cs`
- `product/AntiNotepad/SelfTest/Notes.cs`
- `product/AntiNotepad/SelfTest/Run.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `tools/dev.ps1`
- `tools/install.ps1`
- `tools/package-release.ps1`
- `docs/build-channels.md`
- `docs/decisions.md`
- `docs/dev-loop.md`
- `README.md`

## Contracts
- New: `unmarked-build-is-developer`, `dev-bare-start-refused`, `developer-cannot-reach-production-notes`.
- Keep passing: `installed-instance-id-stable`, `dev-no-slot-keeps-legacy-id`, `upgrade-v072`.

## Approve
Change (user, 2026-12-30): see "Scope change" and "Scope set" under Request.
Approved (user, 2026-12-31), verbatim: "A48 plan approved. proceed"
Changed (user, 2026-12-31), verbatim: "Check after save": After 4 no longer requires the check before the open-notes save; no files added.
Changed (user, 2026-12-31), verbatim: "Refuse links. Apply it everywhere a dev build picks a notes folder: at startup, through its saved location, and when changing folders in the app. Then finish steps 2 to 4 one at a time. If another rare case turns up, bring it to me with how likely it is before adding it to the build."
Changed (user, 2026-12-31), verbatim: "Record as limits. Finish all the planned step 2 tests before starting step 3, and have the reviewer check the block closely." A focused review of the block runs after the step 2 checks and before step 3, besides the full code review.
Changed (user, 2026-12-31), verbatim: "Stop the upgrade if a link is found. Also record the old-copy rename gap as a known limit, if I haven't already answered that." After 6 also stops on a link inside app home or notes. The old-copy limit is already recorded under Check.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | gpt-6.1-terra:medium | After 1, 2: the channel property, retire `AntiNotepadDev`, the CHANNEL line, checks | `--selftest` prints the right CHANNEL line for both builds |
| 1 | A | 2 | gpt-6.1-terra:medium | After 3, 4: `Program.Start`, the guard, matrix checks shown failing first | gate passes; the three new rows pass |
| 1 | A | 3 | gpt-6.1-terra:medium | After 5, 6: mark check, verified backup and overlap stops | test-mode runs (by Claude): unmarked rejected, backup hash-equal, forced failure stops |
| 1 | A | 4 | gpt-6.1-terra:medium | After 7: standard and docs | the files are in the diff |

## Misses
- The two build runs after the Files stop ended early with no blocker (`.coord/logs` results: incomplete, exit 0). Cause `env`, repeated, so the next run is treated as `code`: Terra High (step-up rule).

- Guard review, 2026-12-31: rework, 1 major (the old-copy rename destination is not checked against Production roots) and 1 minor (no check on the `Main` wiring). The major is a rare case, so it goes to the user before any change.

## Check
Limits accepted (user, 2026-12-31, A48-dev-exe-bare-launch-guard): "Record it. I accept the old-copy rename gap as a known limit."; findings: 1

- Step 3 build, 2026-12-31: stopped on its own review (source gone after preflight accepted as empty backup); Claude found `$Home` breaks `install.ps1`. Cause `code`; no script had been run past the channel check. Fix 1 of 2, Terra High.

Misses: full gate, 2026-12-31: FAIL on Format only (14 whitespace problems, `SelfTest/App.cs` 15-28); cause `code`; caught by gate; should have been caught by the build run. Fixed in the same fix run as the code review findings, so the review runs first.

- Code review, 2026-12-31: accept; 1 minor (stale rollback command, `docs/dev-loop.md`), fixed in fix 2.
- Design review: accept-with-followup (2026-12-31).
- Noticed (proposals for the director, not built): make the guard a required `NotesSession` argument and have one reader for the notes pointer; commit a fixture script for the installer test switches; no check covers `Main`'s wiring (the hand test does); app-updates must pin Production's folder names before Pre-release gets its own.

- Gate, 2026-12-31: PASS on 337ae37e. Contracts `unmarked-build-is-developer`, `dev-bare-start-refused`, `developer-cannot-reach-production-notes` pass in its selftest; `codex-use-check` exit 0, no warnings.
- Differences from the plan: link refusal inside DATA and in the upgrade (user); folder-change check after the open-notes save (user); known limits (user); two follow-up proposals left unbuilt. All **within plan** or decided by the user.
- Verdict: accepted (limits accepted: A48-dev-exe-bare-launch-guard)
- Noticed: `install.ps1 -DryRun` still describes the old upgrade (no Production mark, no notes backup).

## Hand test
- Step 1, upgrade (user, 2026-12-31, "I think it worked" with the pasted terminal output): `Verified data backup:` shown, staged `CHANNEL: production` and `SELFTEST PASS`, 0.8.0 installed, previous version and data backup kept, notes reported at the same folder under Documents. Installed app not yet checked (step 2).
- Step 2, installed app (user, 2026-12-31): "All good" (all notes present, no "(dev)", Start with Windows as before).
- Step 3, dev exe opened directly with the installed app running (user, 2026-12-31): "Message only", message "This is a development build. Start it with tools/dev.ps1."
- Step 4, dev copy from `tools/dev.ps1` (user, 2026-12-31): "all good" ("(dev)" shown, only its own notes, installed app unaffected). The item chat confirmed both processes and their exe paths, not the dev data folder or log. Hand test PASS.
- Tidy, 2026-12-31: folded into three commits (product and scripts; docs; card and reports), same files and content as 511c92ee.

## For Codex
Role: terra (`docs/agents.md`), a build with tests across app and scripts. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files.
- **Read first:** `.claude/rules/coding.md`; both Findings reports; `Program.cs:20-112`; `Platform/NotesLocation.cs:57-160`; `tools/install.ps1:186-303`; P/Invoke stays under `Platform/` (LAYERS).
- Build exactly the After lines. If the Findings are wrong, stop and report.
- **One step per run (user, 2026-12-31):** steps 1 to 4 are committed. This run is **fix 2**, only these two, nothing else:
  1. The gate's Format step fails on `product/AntiNotepad/SelfTest/App.cs` lines 15-28 (14 whitespace problems). Fix those lines only; do not reformat the rest of the file.
  2. `docs/dev-loop.md` about line 33: the installer rollback check no longer runs as written, because test mode now needs `-TestAppHome`, `-TestPointer` and `-TestDocuments` under `build/` and a fake notes folder. Document commands that work, and run them in your sandbox to show they do (no real paths).
  Then `tools/gate.ps1 -Task A48-dev-exe-bare-launch -Offline` must pass.
- **Rare cases (user, 2026-12-31):** if you find another unusual case the plan does not cover, do not build it in and do not stop for it; list it in the report under `## Rare cases found` with what it needs and how likely it is, and finish the step.
- Build into `build/A48-dev-exe-bare-launch-check` with `AVALONIA_TELEMETRY_OPTOUT=1`; delete it after. The gate's own folders are fine. Run a built exe only with `--selftest` or `--design-dump <temp path>` and `ANTINOTEPAD_DATA` set to a new temp folder; a Production-marked exe started any other way is the real app. Never run `--quit`; run install only as `-DryRun` or with a test `-InstallRoot` under `build/`, which must use fake data and notes roots and never read the real ones. Never run uninstall.
- Never edit `.coord/STATUS.md` or this card. Offline only. Codex runs no git itself; scripts may run read-only git.
- Done means: new checks fail first, then build 0 warnings, `SELFTEST PASS` on both builds, gate passes.
- Stop and hand back if the gate still fails after a fix, a change outside Files is needed, or a third major fix is needed. Post [STEP n START] and [STEP n DONE] as short updates.

Report `.coord/reports/A48-dev-exe-bare-launch.md`, short: Summary; Change list; Behavior changes; Out-of-scope files; Plan deviations; Contracts; Lens review; Checks run; Hand checks.
