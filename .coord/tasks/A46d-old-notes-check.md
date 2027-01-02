# A46d-old-notes-check: notes and settings from v0.8.0 still load

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · data safety
State: accepted
Branch: `chore/A46d-old-notes-check` in `.claude/worktrees/chore/A46d-old-notes-check` (created at Approve)
Overrides: none
Director: Master 9 · LPv6.1.0 · push-triage local_504091a6-02cc-4d97-b03e-4a4cd88d9495
Planned on: a06b87630348b34f9a6185b986e04d4fd1daabe1

## Children
None.

## Request
- **Your words:** "we need to start making some sort of test coverage that can be used even when the app evolves in terms of features and design" (2026-12-10); Split A46b into lettered steps, "Living test coverage" names the whole A46 family (2027-01-01); "Yes, add it" (old notes and settings check, 2026-12-31).
- **Change:** a v0.8.0 sample with made-up notes, slots, Trash and every setting changed from its default loads, saves and loads again with nothing lost. It runs in `--selftest`, beside `upgrade-v072`. Add "make a new sample at each release" to `docs/testing.md`.
- **Keep:** app behavior and look; every existing check.
- **Never:** touch real notes; start or stop the installed app; register a hotkey, tray icon or clipboard watcher.
- **You will see:** no change in the app.
- **Pass:** dropping one note, or changing one setting in the sample, fails and names it.
- **Timing:** make the sample before A43 or A47 changes the saving code.
- **Not in this item:** journeys (A46c), feature map (A46e), release changes (release-runs-gate).
- **Added by the user (2027-01-01), verbatim:**
  1. Trash deletes notes after 30 days. The sample must not start failing just because time passed.
  2. Compare against the values written in the v0.8.0 sample, not the app's current settings list. A renamed or dropped setting must fail and be named.
  3. A setting added in a later version must not break the old sample. If a later version changes a saved setting on purpose, the test needs a clear place to record that.
  4. Check note text, order, slots, Trash, every setting and custom shortcuts, after loading and again after saving and reloading.
  5. Made-up text only. The repo is public.
- **Codex (user, 2027-01-01, replaces the earlier "no Codex" open question):** "Codex is back online, so use the normal Codex routing." "Approved now: one read-only review of the draft plan, Terra medium." "Build and code review: list them in the Run table as Terra medium, for my Approve. Nothing builds before that." "If Codex is not actually available, stop and tell me."
- **Load rule (user, 2027-01-01):** "No load or stress runs and no background loops, including by Codex or helpers. If one seems needed, stop and warn me with ⚠️⚠️ first."
- **Facts:** `.coord/research/A46b-refresh-2027-01-01.md`.

## Findings
- **Kind and why:** process (test); must exist before A43 or A47 changes saving.
- **Now:** `upgrade-v072` (`SelfTest/Upgrade.cs`) has a hand-written sample and compares 3 of 64 settings and 1 shortcut. No save-then-reload.
- **Format:** `git diff v0.8.0 a06b8763` shows no change in `Model/`, `ChromeTokens.cs` or `AppInfo.props` (all the save code uses from the app; other `Theme/` files and the SDK pin changed), so today's saving code writes what v0.8.0 wrote. Not produced by running the v0.8.0 package.
- **Where / Risk:** a new check can pass while data is lost: (a) an unreadable `index.json` loads as an empty pad (`Store.Load`); (b) a renamed setting is silently ignored; (c) a renamed shortcut action keeps its saved key but the key does nothing (`UI/Shortcuts.cs` reads only known ids); (d) saved dates carry a time zone and CI runs in another one.
- **Source:** own scout.

## Plan
- **Current:** 1. `--selftest` runs `upgrade-v072`. 2. It loads the sample and compares a few fields. 3. Nothing is saved back.
- **After:** `--selftest` proves that everything in a v0.8.0 sample survives load, save and reload.
  - 1. A v0.8.0 sample sits in the code: 3 stack notes (multi-line, non-ASCII, CRLF, list, math), 2 filled and 7 empty slots, 2 Trash notes, all 64 settings non-default and non-empty, custom shortcuts (changed including `help`, cleared, number family, Search-only). Made-up text. Same shape as the app's own saved file, dates with time zone, only values the loader keeps as they are (valid choices, in-range selections). A setting with no second choice in the app (`Swipe`) stores a stand-in such as `"other"`, which the loader keeps; the report names each one.
  - 2. New check `upgrade-v080`: load, compare, mark every non-empty note for rewriting without assigning its text, save, require success, compare the index and body files, load again, compare. It prints `upgrade-v080 PASS` or `FAIL <what>`.
  - 3. Expected values are taken from the untouched sample before anything else. Each must still be there under the same name, with equal value, order and count, including current note, viewed slot, note IDs and slot positions. Extra new settings are ignored. Dates compare as instants. Each custom shortcut must route its key to the scope and action written beside the sample (all nine for a number family); a cleared one has no key.
  - 4. A failure names the path (`Settings.Tint: missing`), or shows the load error.
  - 5. Trash deletion dates are set to "yesterday" at run time, and compared with the dates captured then.
  - 6. A deliberate later change is recorded in one method that edits the expected values, with date and reason. The sample is never edited.
  - 7. `docs/testing.md` says: make a new sample at each release, and how.
- **Pstack:** feature playbook; own scout for `how`; `architect` skipped (one check, shape above); plants as failing tests; one Codex plan review in place of `interrogate`; deslop and no-comments before review.
- **Assess:** None. **Expected time:** under an hour (guess).
- **Must not change:** app code, behavior and look; `upgrade-v072` and other checks.
- **Scope questions:** Medium tier normally has a Codex Findings audit. Approve accepts the own scout instead.
- **Not covered:** a setting whose saved text is kept but no longer understood (a removed palette or paper name).
- **Failure rules:**
  - Never read or write outside a new temp folder.
  - No result that depends on today's date, time zone or source line endings (note text uses explicit `\n`, `\r\n`).
  - An empty or partly loaded pad fails.
  - Expected values are never computed from the app's current `Settings` class.
- **Scenarios:** (1) `--selftest` prints `upgrade-v080 PASS`. (2) Built into the check: a dropped note body, a changed setting and a removed setting each fail and are named; only the throwaway files change, never the expected values. (3) Temporary product plants: `[JsonPropertyName("TintRenamed")]` on `Settings.Tint` (`Model/Settings.cs`), and shortcut id `help` renamed (`UI/Shortcuts.cs`). Each fails and names it. Both files are allowed for these plants only and must show no diff afterwards.
- **Test plan:** one `CONTRACTS` row `upgrade-v080`. One-time proof in the report: 64 settings in the sample, none equal to its default. No hand check (not visible).
- **Gates:** gate `-Task` (build, selftest, tests, Files bounds); Codex review (a check that passes when data is lost).
- **Run table:** one Approve yes covers every row.
  | Run | Model:effort | Notes |
  |---|---|---|
  | Plan review | terra:medium | read-only, already approved |
  | Build | terra:medium | includes lens review |
  | Code review | terra:medium | read-only |
  | Fix (max 2) | terra:medium | only if needed |
- **Needs from you:** Approve.

## Files
- `product/AntiNotepad/SelfTest/UpgradeV080.cs`
- `product/AntiNotepad/SelfTest/UpgradeV080.Sample.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `docs/testing.md`

## Contracts
- Add `upgrade-v080`; keep `upgrade-v072`.

## Approve
"Approve" (2027-01-01)
"Retry at High" (2027-01-01): one build run as `worker` (Terra High) from `A46d-old-notes-check-build.md`, after four stops at medium.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 1, 2, 3, 4, 5, 6: sample, check, contract row | `--selftest` prints `upgrade-v080 PASS` |
| 1 | A | 2 | terra:medium | Scenarios 2, 3: plants, revert | each plant prints `upgrade-v080 FAIL` naming it; plant files have no diff |
| 1 | A | 3 | terra:medium | After 7: testing page | gate passes |

## For Codex
Role: terra (`docs/agents.md`), because it is a small build of one check. You are that run: the wrapper already started you with the approved model and effort. Do not check or switch models and do not hand back for that; do the steps yourself. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files; re-read before editing.
- **Read first:** `docs/coding.md`; `SelfTest/Upgrade.cs`; `Model/Store.cs`, `Model/Settings.cs`, `Model/Note.cs`; `UI/Shortcuts.cs`; `.coord/lessons.md`. No new library. Never put project code or personal details in a search.
- Build exactly the Plan's "After" lines for the Files above; no drive-by changes. If the Findings are wrong, stop and report that.
- For app inputs, build into `build/A46d-old-notes-check-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`, delete the folder. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A46d-old-notes-check -Offline`.
- Run every changed script before reporting, or name each script not run and why. The brief must name the steps Claude performs.
- Load rule: no load or stress runs and no background loops. If one seems needed, stop and say so with ⚠️⚠️. This is about runs and loops you start. The app's own save writer (`Store.Save`, which ends when the queued write is done), one `--selftest` run at a time, the tests and the gate are normal and allowed.
- Never open, type into or close AntiNotepad; running a build's `--selftest` with `ANTINOTEPAD_DATA` set to a disposable folder is allowed when the run mode permits a build and is not launching the app. Never run `--quit`, never edit `.coord/STATUS.md` or this card. Offline checks only (no bash, ports, servers or browser). Codex runs no git itself; scripts it runs may run read-only git.
- Done means: `--selftest` prints `upgrade-v080` PASS and the three plants fail by name; the Plan's tests exist and pass; gate passes; app inputs require build 0 warnings and `SELFTEST PASS`, while loop-only checks may show SKIP - loop-only.
- Stop if Findings or plan are wrong, a scenario cannot run offline, out-of-scope changes are needed, or a third major fix is needed.
- Order: write the Scenarios and show them failing, build, run them and the gate, run the lens review once, fix proven majors, rerun the checks, report. Self-review: if a bulleted failure rule still happens, fix it, up to 2 majors; a very small fix is allowed if you first send a one-line text update. Post [STEP n START] before you begin step n and [STEP n DONE] when it passes its Pass scenario, each as its own short text update. Stop and hand back if the gate still fails after a fix, a change outside Files is needed, the Findings are wrong, a scenario cannot run offline, or a third major fix is needed.

Report `.coord/reports/A46d-old-notes-check.md`, short: 1 Summary; 2 Change list (`file:lines | what | Plan line`); 3 Behavior changes (public results, shared state, timing, defaults; "None" only if true); 4 Out-of-scope files; 5 Plan deviations; 6 Contracts; 7 Lens review; 8 Checks run; 9 Hand checks for the user.

## Check
Verdict: accepted
- Gate: PASS (build 0 warnings, SELFTEST PASS, 64 tests, format, scope, size). Codex review: rework (1 major: a cleared shortcut could return unnoticed); fixed in r1; re-review: accept.
- Proof: `Settings.Tint` and shortcut `help` plants failed by name in the build report; the `new-note` rename passed before r1 and failed after.
- Within plan: `Swipe` stores the stand-in `other`.
- Noticed: a new note or store field fails the count check (pending: upgrade-check-new-fields).
- Misses: build stopped (plan): After 1 asked for valid, non-default values and `Swipe` has one choice; caught by Codex; lesson: check choices before requiring non-default.
- Misses: three more Terra medium build stops (load-rule wording, model check, no reason given); Terra High with a short build brief finished.
- Review found (code): cleared-shortcut check passed on a rename; caught by Codex review; lesson: look up by action, not id.
- rework verdicts: 1; fix runs: 1; majors open: 0; user decision stops: 1; Claude %: not recorded.
- Tidy: branch folded to card, build and check commits.

## Hand test
Not visible; no hand test needed.
