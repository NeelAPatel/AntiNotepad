# Loop31-codex-launch-preview: every Codex launch shows the user the exact work, and runs only that brief

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · loop tools, no product code; the check gates every Codex launch
State: accepted
Branch: `chore/Loop31-codex-launch-preview` in `.claude/worktrees/chore/Loop31-codex-launch-preview`
Overrides: none
Director: Loop Hub 5 local_ab8dc5f2-7905-4613-990f-8f8cb1ff8abd

## Children
None.

## Request
User, 2026-12-05/06 (to Loop Hub 5): "this isn't an issue [per-launch approval clicks], id rather you check with me by evaluating the exact work that will be sent to codex"; then, after a mock-up of the preview: "okay launch Loop 31, i approve of the changes".
- **Problem:** before a Codex run the item chat asks "OK to launch Codex <role> at <effort> on this job?" with a description it wrote itself. The text varies per chat and can differ from the brief Codex really gets. The user approves settings, not the work.
- **Goal:** a standard launch preview built from the brief and the card by a script, pasted unchanged by the chat. The launch script then starts a run only if the user's OK is recorded for that exact brief.
- **Preview fields (the approved mock-up):** Goal (one line, from the approved plan); May touch (card Files); Must not touch (card "Must not change"); Done when (checks and gates); Model and effort with the role's one-line reason; Work folder; Time estimate; Risks and unknowns; Drift flags (anything in the brief not in the approved plan: extra files, extra scope, extra steps), plus brief path and where log and report land.
- **Enforcement:** `.coord/tools/codex-run.sh` refuses to start without a recorded OK whose fingerprint matches the brief file; a changed brief needs a new OK. The OK is recorded by the item chat only after the user's own "yes" in that chat; a peer message or a button is not the OK. Local and offline.
- **Approach:** `/pstack:correct` levels: structure (script plus launch-script check), then a message that names the fix, then a test, docs last. Prove the check fails on a real past launch (a brief that drifted from its plan, or one with no work folder: Loop24 r2).
- **Open for Plan (item chat decides, tells the user in the plan):** whether the preview also lists Codex's steps; whether one OK can cover a small repeat run (failed check retry) of the same brief.
- **Must not change:** the Codex roles and models table, role choice rules, `docs/agents.md` "When Codex runs", the Approve step, locked list (phase cards, status line, output style, ID rules, item card, STATUS and roadmap, `/merge-task`). Never edit `~/.claude/settings.json` without the user's yes.
- **Out of scope:** Loop29 (READY check, own files), Loop30/32/33, Codex run visibility research (last item), any change to how Codex runs.
- **Nearby:** Loop29-ready-hook is building now (files: `tools/ready-check.ps1`, `tools/merge-preflight.ps1`, `.claude/settings.json`, `docs/claude-hooks.md`). Loop31 must avoid those; if a hook entry in `.claude/settings.json` is needed, say so in Findings and wait for Loop29 to merge.
- **Constraints:** Codex builds (house rules); checks offline; every Codex brief names its work folder; the user approves each Codex launch after seeing the preview. Sub-chat reports to the parent only at READY or a major task done.

## Findings
- **Now:** `codex-run.sh <role> <ID-slug> <brief>` starts at once; no OK, no work-folder check. `docs/agents.md` Launch only says tell the user one line afterward. Role and effort are the only thing shown.
- **Real past launches:** `Loop24-loop-check-fixes-r2.md` (brief): "Work in this worktree", no folder path; its run could have started in the wrong checkout. Original Loop24 brief is a section of a card whose `Branch:` still said "created at Approve", so no folder either.
- **Where / Risk:** `.coord/tools/codex-run.sh` (one shared script, every role); `docs/agents.md` Launch; no `.claude/settings.json` change needed. Riskiest: a false refusal blocking a legitimate run, so DRY mode (`CODEX_DRY=1`) skips the check.
- **Honest limit:** a script cannot prove the user said yes. The OK command takes the user's words verbatim and logs them next to the fingerprint; a chat could still lie, but the record makes it visible and a missing or stale OK always refuses.

## Plan
- **After:** new `.coord/tools/codex-preview.ps1` with 3 modes. `preview <role> <ID-slug> <brief>` prints the approved fields: Goal (card Plan "After", first line), May touch (card `## Files`), Must not touch (Plan "Must not change"), Done when (brief "Done means"), Model and effort (from the wrapper's table, one-line role reason from the brief), Work folder, Time estimate (median of that role in `usage.tsv`), Risks (xhigh, no offline check, failover chain, sandbox), Drift flags, brief, log and report paths, and the fingerprint. `ok <role> <ID-slug> <brief> -Said "<user's yes>"` writes `.coord/logs/codex-ok/<ID-slug>.<role>.ok` (fingerprint, time, quote). `check` is what `codex-run.sh` calls.
- **Fingerprint:** sha256 of brief bytes + card Files section + role + model/effort + sandbox + work folder. Any change needs a new OK.
- **Work folder rule:** the brief must be the card (its `Branch:` line gives the worktree) or contain `Work folder: <path>`; it must equal the run's real folder, else refuse. Catches Loop24 r2.
- **Drift flags:** paths named in the brief but not in the card Files; "For Codex" bullets not in the Plan; reported, and a path-drift or missing folder also blocks the launch.
- **codex-run.sh:** after arg checks, before `attempt`, run `check`; exit 3 with the message naming the fix ("show the preview, get the user's yes, run ok"). `CODEX_DRY=1` skips. No other change to how Codex runs.
- **Open questions, decided:** preview does not list Codex's steps (too long to judge; Done when and May touch carry it). One OK covers an unchanged-brief retry and the wrapper's failover; any edited brief, even `-r2`, needs a new one.
- **Must not change:** roles table, role rules, "When Codex runs", Approve, locked list, `~/.claude/settings.json`, Loop29's files.
- **Test plan:** `codex-preview.ps1 -SelfTest`: missing OK refuses; matching OK passes; edited brief refuses; no work folder refuses (real `Loop24-loop-check-fixes-r2.md` as fixture copy); drift path flagged; dry mode skips. Proof run on the real r2 file pasted in the report.
- **Gates:** `tools/gate.ps1 -Offline`, `loop-lint.ps1`, `files-overlap.ps1`.
- **Expected time:** about 1 hour (one Codex `terra` run plus my check).
- **Needs from you:** Approve; then, before the build run, your yes on the exact preview it prints.

## Files
- `.coord/tools/codex-preview.ps1`
- `.coord/tools/codex-run.sh`
- `docs/agents.md` (Launch section only)
- `.coord/templates/review.md`
- `.coord/templates/round.md`
- `.coord/templates/findings.md`

## Contracts
None (loop tools, no product code).

## Approve
User, 2026-12-06: "Approve"

## For Codex
Role: terra, a PowerShell script with parsing plus a small bash change across 3 files. Work folder: F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop31-codex-launch-preview. Never switch, merge or commit. Read `AGENTS.md`, `.coord/tools/codex-run.sh`, `docs/agents.md` Launch, then build the Plan's "After" for `## Files` only.
- `codex-preview.ps1`: modes `preview`, `ok -Said`, `check`, `-SelfTest`, as in Plan. Fingerprint and work-folder rules as in Plan. OK files go in the main checkout's `.coord/logs/codex-ok/` (same MAIN logic as codex-run.sh). Role/model table: read it from codex-run.sh, do not duplicate values by hand if avoidable.
- `codex-run.sh`: call `check` before `attempt`; exit 3 with the fix message; `CODEX_DRY=1` skips. Nothing else changes.
- `docs/agents.md`: Launch section only, a short paragraph: preview, user's yes, `ok`, then run.
- Selftest fixtures: copy the real `.coord/tasks/Loop24-loop-check-fixes-r2.md` content into the test (no work folder must refuse). Never launch AntiNotepad, no ports, no git writes, offline.
- Done means: `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 -SelfTest` PASS; `CODEX_DRY=1` run of codex-run.sh still prints PLAN; a non-dry run with no OK exits 3; `pwsh tools/loop-lint.ps1` PASS; `git diff --stat` only the 3 Files.

Report `.coord/reports/Loop31-codex-launch-preview.md`, short: 1 Summary; 2 Change list; 3 Behavior changes; 4 Out-of-scope files; 5 Plan deviations; 6 Checks run (paste the r2 refusal); 7 Hand checks for the user.

Rework r2 note (first run stopped: it could not tell read-only paths from change paths, so it built nothing). Decided: **drift flags are warnings only and never block**. Blocking checks are only: no matching OK, edited brief, and missing or wrong Work folder. Drift flag = a backticked repo path in the brief that is not in `## Files`, ignoring `.coord/logs|reports|tasks/` and `build/`, plus lines containing "Read" or "never"/"do not" are skipped. Keep it simple; do not stop to ask, build the whole thing and list any doubt in report section 5.

## Check
- Verdict: accepted.
- Gate PASS (r6 tip). Codex re-reviews: r3 rework (name collision), r4 rework (brief shadows parent card), r5 rework (Card path escape), r6 accept. Design change after r4: briefs name their card on a `Card:` line, no name guessing (user, 2026-12-06). Rework rounds r2 (polish), r3 (review findings) and r4 (re-review: real `-audit` card names eaten by suffix stripping) fixed; r4 verified by me: selftest, A39 audit, Loop25 audit, Loop31 review previews exit 0. Codex review (sol): rework, 2 major findings (review/audit/plan briefs did not resolve their card; OK ignored CODEX_NETWORK and failover effort). Fixed in r3; I re-ran the review's own repros (suffix previews exit 0, fingerprint changes with network and effort).
- Live proof: the r2, review and r3 launches went through the real non-dry codex-run.sh with the check on; OK recorded after each user yes. Real Loop24 r2 brief refused: "Missing Work folder".
- Bounds: within plan. Drift flags warn only (shown to the user before the r1 relaunch). No second Codex review after r3.
- Noticed: approve.ps1 cannot take a committed card; preview draws rework-brief fields from the parent card; drift lists paths from Request text.
- Misses: code; caught by Codex review; r2 selftest should have covered every brief name form; lesson: test each name form the skills use.

## Hand test
Not visible (loop tooling). Needs no hand test; your next real launch preview is the live check.
