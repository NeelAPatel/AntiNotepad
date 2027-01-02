# T33-release-runs-gate: a release needs the full gate and a tried download

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · release scripts and docs, no product code
State: accepted
Branch: `chore/T33-release-runs-gate` in `.claude/worktrees/chore/T33-release-runs-gate` (created at Approve)
Overrides: every fix run needs the user's yes (user, 2027-01-02)
Director: Master 9 · LPv6.1.0 · push-triage local_504091a6-02cc-4d97-b03e-4a4cd88d9495
Planned on: 044b8f9635b39f0169184fd490c0660ed2a0492b

## Children
None.

## Request
Follow `docs/planning.md`; mark guesses and retain the user's words.
The user's words (2027-01-02), verbatim:

> Goal: a version can't reach the public unless it passed the full gate and I tried the exact download.
>
> 1. A version tag runs the full gate on the tagged commit before anything is packaged. Any failure means no release.
> 2. Refuse a tag that isn't on main, with a plain message.
> 3. Run the self-test on the app extracted from the finished zip, not only on the folder before zipping.
> 4. Create the release as a draft. Only I publish it.
> 5. Refuse if the release notes haven't changed since the last release.
> 6. Only the step that creates the draft may write to GitHub. Everything else is read-only.
> 7. Give me short, safe steps for trying the draft download. It must not touch my real notes or clash with my installed app. Prove from the code how that is kept separate.
> 8. Put the checks in a script that can be tested on this PC, including a tag that isn't on main, a failed gate and old release notes. Show each one being refused.
> 9. Make docs/releasing.md and docs/dev-loop.md agree; they differ on release notes.
>
> Leave out: pull request checks, a required check on main, pre-release builds and the in-app updater. Add a backlog row for pull request checks.
>
> Tell me at Approve what can't be proven until the next real release.
>
> Don't push a tag, create a release or change GitHub settings without my yes. One read-only Codex run at Terra medium is approved for Findings. Ask me before each fix run.
>
> Normal builds, tests, the gate, short repeats and the app's own background work are fine; don't stop to ask about them. Anything you start must have an end: a set number of runs or a time limit, and nothing left running when the step is done. Warn me with ⚠️⚠️ and wait for my yes only before something meant to strain the PC, or likely to keep it near full CPU or memory for more than a few minutes. This covers Codex and helpers too.
>
> Stop at Approve.

Director note: the pull-request-checks backlog row is already in `.coord/pending.md`; do not add another.

## Findings
- **Kind and why:** process. A version tag packages and publishes at once; no gate, no main check, no notes check, no try.
- **Now:** `.github/workflows/release.yml` has one job with `contents: write`, self-tests the staged folder only, and creates a public release. `docs/dev-loop.md` says there is no notes file; `docs/releasing.md` says to edit one.
- **Where / Risk:** workflow, packager, two docs. Risk: the two-job workflow only runs on a real tag. The trial copy shares the "Start with Windows" Run value with the installed app.
- **Checked by this chat:** `gate.ps1 -Ci` is every app check; format and item paperwork check changes only, and a released commit has none. `-Ci` passed on the runner 2027-01-02. With `ANTINOTEPAD_DATA` a Production exe uses a dev identity and that folder, never Documents (`product/AntiNotepad/Program.cs:54-75`). Versions stamped since the workflow exists are 0.7.2 and 0.8.0, both released, so an old tagged workflow cannot publish anything new unless a release is deleted.
- **GitHub:** a tag runs the tagged commit's workflow; drafts are visible to push access only (docs.github.com); the only collaborator is the owner.
- **Source:** `.coord/reports/T33-release-runs-gate-audit.md`

## Plan
- **Current:**
  1. Push a `v*.*.*` tag on any commit.
  2. Package; self-test the staged folder.
  3. Publish the release publicly, with write access for the whole job.
  4. -- Finish --
- **After:** a tag makes a draft only after main, notes and gate pass; the owner tries it, then publishes
  - 1. New `tools/release-check.ps1` refuses, in plain words, a tag not on main, notes unchanged since the last published release (whitespace ignored, or no previous release found), or a failed `gate.ps1 -Ci`.
  - 2. `tools/package-release.ps1` extracts the finished zip to a fresh folder and self-tests that copy.
  - 3. `release.yml`: a read-only job runs 1 then 2; a second job, alone with write and running no repo code, rechecks the hash and that the tag has not moved, refuses an existing release, and creates a draft.
  - 4. New `tools/try-release.ps1` downloads the draft (or takes a local zip), checks the hash, extracts, and runs it with a fresh notes folder, the Silver slot and its hotkeys; after quit it restores the "Start with Windows" entry.
  - 5. `docs/releasing.md` is the one release procedure, with the try steps; `docs/dev-loop.md` and `docs/build-channels.md` agree with it.
  - 6. `try-release.ps1` takes `-Repo owner/name` (default `NeelAPatel/AntiNotepad`). No rehearsal mode. No test-only exception means the real release workflow can never skip or loosen a check: `-SelfTest` may pass in a temporary repo, a made-up previous release and a pretend gate result, and `release.yml` always uses the real ones. Workflow and scripts use the repo they run in, not a hard-coded name.
- **Pstack:** `/pstack:how` done by Codex. Codex `/pstack:interrogate` Plan review skipped: only one run was approved. tdd, architect, lab not needed (scripts; nothing visible).
- **Assess:** None
- **Expected time:** under 2 hours plus the hand try
- **Must not change:** product code, `gate.ps1`, GitHub settings; no tag pushed, no release created.
- **Scope questions:** picks accepted by Approve: "on main" means anywhere in main's history; the trial is kept apart by the launcher, not by app changes.
- **Failure rules:**
  - Any check error or unknown answer refuses; nothing is packaged after a refusal.
  - The launcher never runs the exe without its own data folder, and says so if Silver is already in use.
  - Local refusal tests use throwaway repos; no test touches this repo's tags or the real GitHub repo.
- **Scenarios:** today packaging succeeds on a commit that is not on main.
- **Test plan:** `release-check.ps1 -SelfTest`; one real failing gate in a throwaway clone; one local package run. No `CONTRACTS` rows.
- **Gates:** `gate.ps1` (packager is an app input); separate Codex review.
- **Run table:**
  | Run | Model:effort | Notes |
  |---|---|---|
  | Findings (done) | terra:medium | read-only |
  | Build | terra:medium | offline |
  | Review | terra:medium | read-only |
  | Fix | terra:medium | each only after a new yes |
- **Practice repo (Approve addition, Claude runs it, after the Codex review passes):** ask before creating it or pushing (name, contents, free build minutes). A private repo holds a copy of this branch as both its main and its dev (`gate.ps1` compares with dev and fails without it). Real tags prove: off-main tag, unchanged notes and failed gate each refused; a good tag makes a draft; the owner downloads it, tries it and publishes it. Version bumps, the fake earlier release and deliberate failures stay there, never on this branch. Ask again before deleting it. Then update "Not proven".
- **Needs from you:** yes to the practice repo, later yes to delete it; download, try and publish the practice draft at Hand test.
- **Not proven until the next real release:** the workflow running on GitHub (two jobs, permissions, file hand-off, finding the last release, gate on a tag checkout), draft creation, downloading the draft, publishing. GitHub cannot force that you tried it.

## Files
Codex:
- `.github/workflows/release.yml`
- `tools/release-check.ps1`
- `tools/package-release.ps1`
- `tools/try-release.ps1`
- `docs/releasing.md`
- `docs/dev-loop.md`
- `docs/build-channels.md`

## Contracts
None.

## Approve
User, 2027-01-02, verbatim:

> T33-release-runs-gate: Approve, with one addition. Put it on the card before the build. If you already have an approval that asks for a rehearsal mode in release.yml, this replaces it: no rehearsal mode.
>
> Before merge, test the real release flow in a throwaway private GitHub repo that holds a copy of this branch as its main. Don't add any test-only exception to the release checks. try-release.ps1 may take a repo name so it can download from there.
>
> Prove there, with real tags:
> 1. A tag that isn't on main, unchanged release notes and a failed gate are each refused.
> 2. A good tag creates a draft, not a public release.
> 3. I can download that draft, try it safely and publish it.
>
> Any version bump, fake earlier release or deliberate failure needed for this stays in the practice repo and never reaches this branch.
>
> After the Codex review passes, ask me before you create the private repo or push anything. Tell me its name, what goes in it and whether my free GitHub build minutes cover it. Ask me again before deleting it. Update the "not proven until the next real release" list with what this proved.
>
> In the real repo, don't push a tag, create a release or change GitHub settings.
>
> Build and review at Codex Terra medium are approved. Ask me before each fix run, saying what failed and why.
>
> Normal builds, tests, the gate, short repeats and the app's own background work are fine; don't stop to ask about them. Anything you start must have an end: a set number of runs or a time limit, and nothing left running when the step is done. Warn me with ⚠️⚠️ and wait for my yes only before something meant to strain the PC, or likely to keep it near full CPU or memory for more than a few minutes. This covers Codex and helpers too.
>
> Stop at the hand test and give me short steps in plain words. Don't merge.

User, 2027-01-02, after the first build stopped, verbatim:

> T33-release-runs-gate: Run it again at Codex Terra medium, after two wording fixes on the card:
>
> 1. "No test-only exception" means the real release workflow can never skip or loosen a check. The self-test may pass in a temporary repo, a made-up previous release and a pretend gate result. release.yml must always use the real ones.
> 2. If the sandbox blocks any local check, including the package run, Codex reports "could not run", finishes the other steps, and you run that check yourself.
>
> Then read the whole card once more for lines that contradict each other, and fix the wording only. If a fix would change the plan, ask me first.
>
> This yes covers this one build. If it stops again, tell me why before another run. Everything else in my Approve still applies, including asking me before you create the practice repo.

User, 2027-01-02, after the review, verbatim:

> T33-release-runs-gate: Fix and re-review. One fix run at Codex Terra medium, then the Codex review at Terra medium. Fix your two findings, plus these:
>
> 1. release-check.ps1 accepts unchanged notes that contain a non-plain character. The Advisor ran Check-Release in a throwaway repo: notes with a long dash were refused under UTF-8 but accepted under code page 437, which this PC uses by default. Make the comparison independent of the console's text encoding. Add that case to -SelfTest under code page 437, shown failing first.
> 2. When you restore the move-main steps in docs/releasing.md, also restore the other steps dropped from docs/dev-loop.md that still apply: checking that GitHub's main and tag show the same commit, and recording the release in STATUS.
> 3. Give both jobs in release.yml a time limit of about 30 minutes.
>
> Add release-check.ps1 to the fix brief's Files list.
>
> For the practice repo later: copy this branch to both main and dev there. gate.ps1 needs a dev branch to compare with, or it fails.
>
> If the review passes, ask me about the practice repo. If anything still fails, stop and tell me what failed and why before another fix. Everything else in my Approve still applies.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 1: release check | `release-check.ps1 -SelfTest` prints REFUSED for off-main tag, old notes, failed gate, then PASS |
| 1 | A | 2 | terra:medium | After 2, 3: zip test, workflow | local package run prints `Extracted zip self-test: PASS` |
| 1 | A | 3 | terra:medium | After 4, 6: trial launcher | `try-release.ps1 -SelfTest` prints PASS |
| 1 | A | 4 | terra:medium | After 5: docs | `gate.ps1 -Task T33-release-runs-gate -Offline` prints `GATE: PASS` |

## For Codex
Role: terra, because scripts, a workflow and docs. Never switch, merge, commit, tag or call GitHub. Read `AGENTS.md`, then the Files.
- **Read first:** the Findings report above; `tools/gate.ps1`; `product/AntiNotepad/AppInfo.cs`; `product/AntiNotepad/Platform/Native.cs` (Startup). Pin `actions/download-artifact@d3f86a106a0bac45b974a628896c90dbdf5c8093 # v4.3.0`.
- Build exactly the After lines. Selftest switches use throwaway repos and a fake registry key, never the real Run value.
- Never open, type into or close AntiNotepad except `--selftest` with a disposable `ANTINOTEPAD_DATA`. Offline only. Do not run `try-release.ps1` against a real exe.
- Done means: the four pass scenarios. The selftests create and write their own throwaway repos under temp; that is allowed and expected. "Never commit or tag" means this repo. Claude runs the real failing gate. If the sandbox blocks any local check, including the package run, report "could not run", finish the other steps, and Claude runs that check.
- Stop if the plan is wrong or a file outside Files is needed (your report is the one exception).

Report `.coord/reports/T33-release-runs-gate.md`, short: summary, change list, behavior changes, out-of-scope files, deviations, lens review, checks run, hand checks.

## Check
Build, 2027-01-02 (before the separate review):
- PASS: `release-check.ps1 -SelfTest` (three refusals); `try-release.ps1 -SelfTest` (run by Claude; the sandbox blocked it); local package run with extracted-zip self-test and offline gate (Codex).
- PASS: real failing gate. In a throwaway clone with a deliberately bad test, `release-check.ps1` ran `gate.ps1 -Ci` and refused (failed on the test build warning). Clone removed.
- Open 1 (Claude): the draft job looks for an existing release with the by-tag call, which returns published releases only, so a re-run would add a second draft.
- Open 2 (Codex, judged minor): Silver can be taken between the launcher's check and the launch; it would then report a finished trial that never ran.
- Open 1 and 2 fixed in r1; gate PASS, both self-tests PASS.
- Review, 2027-01-02: rework. (a) Confirmed: `releasing.md` and `dev-loop.md` now point at each other for moving main, and the ancestor check and `git branch -f main dev` are gone. (b) Silver can still be taken in the instant between check and launch; Claude judges it minor (the launcher then says the trial did not run).
- Reproduced before r2 (Claude, this PC, default code page 437): `Check-Release` refused unchanged notes holding a long dash under 65001 and accepted them under 437.
- r2 verified by Claude: the repro now refuses under 437 and 65001; the new self-test case fails against the old comparison and passes now; both self-tests and the offline gate PASS.
- Re-review, 2027-01-02: **accept**. Left, minor: Silver taken between the check and the launch is reported as "did not run", with a hint, not detected.
- Practice repo: user said "Create it" (2027-01-02). The push guard (`tools/guard-bash.ps1`) blocks a push to any `main` or `dev` from this worktree, so the user runs `build/t33-practice/rehearse.ps1` (untracked; dry run PASS).
- Accepted (Codex): write access covers the whole draft job, including the download step. GitHub grants permissions per job, not per step.
- Practice run on GitHub: unchanged notes, off-main tag and failed gate each refused (runs 53321879350, 53322172677, 53322268349). The gate failed on the deliberate test (81 run, 1 failed: `DeliberateFailure.Fails`), not a warning.
- Advisor read (2027-01-02), fixed by Claude on the user's yes, in `docs/releasing.md` only (not Codex reviewed): step 1 named `AppVersionLabel` instead of `AppVersion`; no recovery step for a refused tag.
- Also not proven (Advisor): a stranger's browser download, unsigned-app warning and double-click first run under the normal identity; upgrading the installed app over real notes; in the real repo, finding v0.8.0 as the last release and pushing main forward.
- Codex use check: no warnings printed.
- Differences from the plan: the user ran the practice script (push guard), justified; the two release-step fixes were made by Claude on the user's yes and not Codex reviewed, justified; practice repo kept until the user says.
- Noticed (not fixed): a downloaded release trial's tray hover reads "detached" with the normal icon, not the slot name.
- Tidy-up: 17 commits folded to 7, tree unchanged.
- Verdict: accepted.

## Hand test

Practice run PASS (2027-01-02, run 53322672839): good tag made a draft with the zip and checksum; refused tags made nothing; re-running the draft job stopped with "A release already exists". Gate and extracted-zip self-test passed on GitHub.
Proved on GitHub: two jobs, permissions, file hand-off, finding the last release, gate on a tag checkout, draft creation. Still open until the user does it: download, try, publish (practice); see the Advisor line under Check for what no practice run covers.
Steps: run `tools/try-release.ps1 -Tag v9.0.3 -Repo NeelAPatel/AntiNotepad-release-practice`; empty notes on Ctrl+Alt+Shift+6; installed notes unchanged; quit the Silver trial from its tray; publish the practice draft.
Hand test (user, 2027-01-02): downloaded draft started under the Silver hotkey with its own notes folder; practice release published (GitHub confirms). Tray hover read "AntiNotepad - detached - Ctrl+Alt+Shift+6" with the usual yellow icon, not "Silver" (Claude's steps were wrong; a release build has no branch name). Open: installed copy running and real notes unchanged, not yet reported.
Hand test PASS (user, 2027-01-02): "Notes are fine". Practice repo NeelAPatel/AntiNotepad-release-practice kept until the user says to delete it.
