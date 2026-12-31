# A46a-test-project-trial: a separate test project drives the real pad with Avalonia.Headless and xUnit

Tier: Medium · test regime
State: accepted
Branch: `chore/A46a-test-project-trial` in `.claude/worktrees/chore/A46a-test-project-trial` (created at Approve)
Overrides: none
Director: Master 9 · LPv6.1.0 · push-triage local_504091a6-02cc-4d97-b03e-4a4cd88d9495
Planned on: 2cd00f823ac13dd1f2e29523006270b381a9bec9

## Request
Follow `docs/planning.md`; mark guesses and retain the user's words.
- **Your words (2026-12-30):** "Use standard tools"; "split it out, or cancel A46b if A47 is not assigned/planned or whatever" (A47 is planned, so split).
- **Change:** a separate test project (not shipped in the app) with Avalonia.Headless and xUnit; one trial journey, delete and undo, through real key or pointer input; it runs in the GitHub gate.
- **Keep:** app behavior and look; the existing `--selftest` checks.
- **Never:** touch real notes; change app behavior; weaken an existing check.
- **You will see:** (guess) the trial journey passing locally and on GitHub, or a plain reason why the pad cannot run headless.
- **Not in this item:** feature map, other journeys, screenshot comparison, FlaUI, moving code (A47).
- **Reuse (read, do not edit):** the re-planned `.coord/tasks/A46b-living-test-coverage.md` and its audits in the main checkout.
- **Also in this item (user, 2026-12-30: "agreed"):** update the AGENTS.md line "Tests are small --selftest capability checks" to cover the new test project; add GitHub Dependabot for NuGet packages.
- **Lookup result (2026-12-30, checked on NuGet):** `Avalonia.Headless.XUnit` 12.1.4 exists, matches the app, and depends on `xunit.v3.extensibility.core` 3.2.2, so xUnit v3. The newest `xunit.v3` is 4.0.4; whether 12.1.4 works with 4.x is untested. Test attribute `[AvaloniaFact]`; setup: https://docs.avaloniaui.net/docs/testing/headless-xunit
- **Order:** before A46b-living-test-coverage, which is paused until this merges.
- **Teaching (user, 2026-12-28):** the user is new to testing at this scale; explain choices plainly with an example.

## Findings
- **Headless probe (2026-12-31): works.** Throwaway program built from a copy of dev in the session scratch folder; source kept in `.coord/reports/A46a-test-project-trial-probe.md`. Package `Avalonia.Headless` 12.1.4 from nuget.org. Disposable notes folder; installed copy untouched.
  - The real `PadWindow` opened with no screen (stub and Skia drawing), no app change beyond test access to internal types (`InternalsVisibleTo`).
  - A headless pointer click on Delete moved the note to trash; a click on Undo restored it; reloaded files matched.
  - Delete broken on purpose: nothing was deleted and no Undo appeared. Undo broken on purpose: the note stayed in trash.
  - Not covered: xUnit, `Program`/`App` startup, hotkey, clipboard, tray, GitHub runner.
- **Kind and why:** process; `--selftest` calls handlers directly and never shows that a click reaches Delete or Undo.
- **Now:** the gate builds the app, runs `--selftest` and three script checks; nothing gated clicks the pad.
- **Where / Risk:** new test project, app project file, `tools/gate.ps1`. Riskiest: a test that reaches real data or passes while missing a failure.
- **Source:** `.coord/logs/A46a-test-project-trial-audit.quick.last.md` (READY: yes).

## Plan
- **Current:**
  1. The gate builds the app into `build/<task>-gate`.
  2. It runs `--selftest`, then the Seam, Tokens, Contract and Format checks.
     2.a. Format looks only at the app project.
  3. -- Finish --
- **After:** a test project clicks Delete then Undo on the real pad, and the gate fails if either stops working.
  - 1. `product/AntiNotepad.Tests` (xUnit v3 program, `Avalonia.Headless.XUnit` 12.1.4, `xunit.v3` 3.2.2) holds one `[AvaloniaFact]`: pointer click Delete, click Delete and check the note left the stack and is in trash, click Undo and check the same note and text are back, then reload from disk and check again. `TestApp.cs` registers `[assembly: AvaloniaTestApplication]` with a test `Application`, headless drawing and the app's Fluent styles.
  - 2. The app grants the test project access to its internal types; app behavior is unchanged.
  - 3. The gate gets a `Tests` step after Selftest, in normal, `-Offline` and `-Ci` modes; it is skipped for loop-only changes.
  - 4. Format checks test files against the test project.
  - 5. `.github/dependabot.yml` checks NuGet monthly, one grouped pull request per project, aimed at `dev`.
  - 6. `AGENTS.md` and `docs/architecture.md` describe the new test project.
- **Pstack:** `how` (Codex audit) and `interrogate` (Codex Plan review) run. `architect` skipped (one project, one test), `tdd` skipped (no bug), no lab (nothing visible). Blocking first: package restore. One Codex worker, no fan-out, shared gate file.
- **Assess:** None.
- **Must not change:** app behavior and look, every `--selftest` check, `release.yml`, the shipped package.
- **Scope questions:** None.
- **Failure rules:**
  - The test passes one new temporary folder as both the store and the session path, leaves the log unset, then closes the window and finishes pending writes before deleting it; never `Program.Main`, `App`, `InstallHooks`, clipboard or the Settings window.
  - The gate runs the test program directly and reads its result file: zero tests, any failure, a missing program or a run over 120 seconds (process killed) fails the step.
  - Waits end on a condition with a time limit, not on a fixed sleep; reduced motion on; shared static state restored.
  - A click must hit the real button by position, never call its handler.
- **Scenarios:**
  - Delete broken on purpose, then Undo broken on purpose (two separate temporary runs): each makes the test fail; restored, it passes.
  - With the test attribute removed (zero tests), and with a temporary endless wait, the gate step fails; both restored.
  - On your PC: the gate prints `Tests PASS` with 1 test.
  - On GitHub: the `gate` run on the item branch is green and shows the Tests step.
- **Test plan:** the journey itself; no `CONTRACTS` row. UI: none (not visible).
- **Gates:** local gate (build, selftest, Tests, format, scope); GitHub gate (clean PC); separate Codex review (fixture isolation).
- **Run table:**
  | Run | Model:effort | Notes |
  |---|---|---|
  | Plan review | terra:medium | read-only |
  | Build | terra:medium | `terra` |
  | Fix (max 2) | terra:medium | only if a check fails |
  | Review | terra:medium | `reviewer`, read-only |
- **Claude steps:** before Build, download `Avalonia.Headless.XUnit` 12.1.4, `xunit.v3` 3.2.2 and their dependencies from nuget.org (Codex has no network). After commit, push the item branch to the public GitHub repo and start `gate.yml` on it.
- **Needs from you:** Approve; at hand test, run one gate command.
- **Known limit:** GitHub reads Dependabot settings from `main`, so item 5 starts working only after the next release.

## Files
Codex:
- `product/AntiNotepad.Tests/AntiNotepad.Tests.csproj`
- `product/AntiNotepad.Tests/TestApp.cs`
- `product/AntiNotepad.Tests/DeleteUndoJourney.cs`
- `product/AntiNotepad/AntiNotepad.csproj`
- `tools/gate.ps1`
- `.github/dependabot.yml`
- `AGENTS.md`
- `docs/architecture.md`

## Contracts
None touched.

## Approve
"Approve" (user, 2026-12-31)

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 1, 2: test project and journey; show it fail with Delete broken and with Undo broken, then pass | test program exits non-zero for each break, 0 restored |
| 1 | A | 2 | terra:medium | After 3, 4: gate Tests and Format steps; show zero tests and a hang fail | `tools/gate.ps1 -Task A46a-test-project-trial -Offline` prints Tests PASS |
| 1 | A | 3 | terra:medium | After 5, 6: Dependabot file and docs | gate passes; files read as planned |

## For Codex
Role: terra, because this is a normal build with offline tests. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files.
- **Read first:** `docs/build-channels.md`; `.coord/reports/A46a-test-project-trial-probe.md` (working journey; it needed Skia with HarfBuzz or stub drawing); `product/AntiNotepad/SelfTest/UI.cs:28-80` (pad fixture); https://docs.avaloniaui.net/docs/testing/headless-xunit . SDK from `global.json`. Packages are already in the NuGet cache. Set `TESTINGPLATFORM_TELEMETRY_OPTOUT=1` wherever the test builds or runs.
- Temporary breaks: you may edit `DeleteCurrent` and `RestoreFromTrash` in `product/AntiNotepad/UI/PadWindow.Navigation.cs`, and the test files, only to prove the failure scenarios. Restore each; the final diff must not contain them.
- Build exactly the After lines. Never launch or kill AntiNotepad. Offline checks only. Do not edit `release.yml`, this card or STATUS.
- Done means: the Scenarios that run offline pass, the four failure outputs are in the report, gate passes with 0 warnings and `SELFTEST PASS`.
- Stop if the Findings are wrong, a change outside Files is needed, or a third major fix is needed.
- Post [STEP n START] and [STEP n DONE] as short updates. Run the `lens_reviewer` once and fix proven majors.
Report `.coord/reports/A46a-test-project-trial.md`: summary, change list, behavior changes, out-of-scope files, deviations, lens review, checks run, hand checks.

## Check
- Gate on the user PC (not sandboxed), after -r1: PASS; build 0 warnings, SELFTEST PASS, Tests 1, Format, Scope.
- Delete broken on purpose, rerun by the item chat: test fails (1 failed). Undo, zero tests and hang: Codex report only.
- Codex review: rework (1 major Dependabot grouping, 1 minor Format). -r1 fixed both; re-reviewed below. Dependabot `directories` and group order checked against GitHub docs (Context7).
- Diff read before commit: nothing to remove. Fix runs: 1. GitHub gate: PASS, Tests 1, run 53010003274 on 9a59bc71.

- Codex use check: no warnings (no output, exit 0).
- Within plan: all After lines. Justified: third_party/AvaloniaEdit added to Dependabot so Avalonia versions move together (-r1).
- Tidy: commits kept, each with one purpose; no lab or debug code. 

- Codex re-review of -r1: VERDICT: accept, no findings.
Verdict: accepted

## Hand test
Ran the gate command from the item worktree (nothing visible to check). "Passed" (user, 2026-12-31).
