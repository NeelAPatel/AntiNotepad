# <ID-slug>: <one-line goal>

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: <Low | Medium | High> · <reason slug>
State: <pending | approved | building | checking | hand test | done> (one source of truth for the roadmap; STATUS row mirrors it)
Branch: `<feat|fix|refactor|docs|chore>/<ID-slug>` in `.claude/worktrees/<prefix>/<ID-slug>` (created at Approve)
Overrides: <none, or user-approved rule and date>
Director: <chat title> <local_id>
Planned on: <full dev commit>

## Children
<For an umbrella: list child ID-slugs and `.coord/tasks/<umbrella>-board.md` (queue, order, landed); otherwise none.>

## Request
Follow `docs/planning.md`; mark guesses and retain the user's words.
- **Your words:** <verbatim, with the date; screenshot paths>
- **Change:** <what changes> · **Keep:** <what must look or behave the same>
- **Like:** <entry path under docs/intent/, reference file or lab page> + WHICH PART (color, timing curve, spacing, wording)
- **Never:** <things that must not happen>
- **You will see:** <the 1-3 things you check at hand test, in your words>
- **Over time (UI, motion):** <duration, curve, exit and interrupt>
- **Not in this item:** <what may not be added; extras go to `.coord/pending.md`>

## Findings
- **Kind and why:** <bug | feature | polish | process>; <why today justifies it>
- **Now:** <what it does today, with evidence (file:line, probe, user description); bugs: how reproduced>
- **Where / Risk:** <files and callers reached; the riskiest part>
- **Source:** <own scout | `.coord/reports/<ID-slug>-audit.md`>

## Plan
- **Current** (everything that happens today, in order, like the life of a click; repeats the Findings' "Now"):
  1. <what happens first>
     1.a. <detail>
  2. <what happens next>
     2.a. <detail>
  3. -- Finish --
- **After:** <one-line summary; the preview reads it as the goal>
  - 2. <checkable change for 2>
  - 2.a. <checkable change for 2.a>
- **Pstack:** <steps run and skipped, with reasons>
- **Assess:** <observable result that changes a later stage, or None>
- **Expected time:** <request to merge; say so when over an hour>
- **Must not change:** <what stays as is>
- **Scope questions:** <asked and answered at Approve, or "None">
- **Failure rules** (the major ways this can fail; the build must handle each):
  - <failure point and what must happen instead>
- **Scenarios:** <one per "You will see" line, written first and shown failing before the build; at least one runs the real entry point and checks what the user would see>
- **Test plan:** <selftest checks and `CONTRACTS` rows; UI: the exact hand checks, or "None (not visible)">
- **Gates:** <each gate from `docs/loop.md` and what it catches here>
- **Run table:** one Approve yes covers every row; another model or effort, or work outside the Plan, needs a new yes.
  | Run | Model:effort | Notes |
  |---|---|---|
  | <Findings, build, fix (max 2), review> | <model>:<effort> | <role, anything else> |
- **Needs from you:** <decisions, live checks, or "Nothing">

## Files
Codex:
- `tools/approve.ps1`
Claude before launch:
- `.claude/skills/next-task/SKILL.md`

## Contracts
`CONTRACTS` rows touched (`product/AntiNotepad/SelfTest/Contracts.cs`): keep them passing, add one per new promise and per bug fixed.
- <row>

## Approve
<The user's answer, verbatim, with the date.>

## Steps
Every Codex brief needs this table, and the user sees it in the launch preview before any run. Scripts read it by position: keep the heading and six columns. Set and Part stay `1 | A`. Model:effort is who works the step; Each row cites its After lines in What it is about; Pass scenario names an observable command and expected output.
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | <model>:<effort> | After 2, 2.a: <work> | `<command>` prints PASS |

## For Codex
Role: <quick | terra | worker | director> (`docs/agents.md`), because <reason>. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files; re-read before editing.
- **Read first (links, not pasted text):** <rules; similar code as `file:line`; library names with exact versions; 1-3 docs URLs; past mistakes in `.coord/lessons.md` that apply>. Open these yourself and look up library details with Context7 or web search; never put project code or personal details in a search.
- **Visible change** (delete this line if nothing visible changes): read `docs/ui-checklist.md` before building; in the report's "Checks run", list each check that applies as `pass`, `fail` or `not checked`, with evidence.
- Build exactly the Plan's "After" lines for the Files above; no drive-by changes. If the Findings are wrong, stop and report that.
- For app inputs, build into `build/<ID-slug>-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`, delete the folder. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task <ID-slug> -Offline`.
- Run every changed script before reporting, or name each script not run and why. The brief must name the steps Claude performs.
- Never open, type into or close AntiNotepad; running a build's `--selftest` with `ANTINOTEPAD_DATA` set to a disposable folder is allowed when the run mode permits a build and is not launching the app. Never run `--quit`, never edit `.coord/STATUS.md` or this card. Offline checks only (no bash, ports, servers or browser). Codex runs no git itself; scripts it runs may run read-only git.
- Done means: <observable result from the "After" parts>; the Plan's tests exist and pass; gate passes; app inputs require build 0 warnings and `SELFTEST PASS`, while loop-only checks may show SKIP - loop-only.
- Stop if Findings or plan are wrong, a scenario cannot run offline, out-of-scope changes are needed, or a third major fix is needed.
- Order: write the Scenarios and show them failing, build, run them and the gate, run the lens review once, fix proven majors, rerun the checks, report. Self-review: if a bulleted failure rule still happens, fix it, up to 2 majors; a very small fix is allowed if you first send a one-line text update. Post [STEP n START] before you begin step n and [STEP n DONE] when it passes its Pass scenario, each as its own short text update. Stop and hand back if the gate still fails after a fix, a change outside Files is needed, the Findings are wrong, a scenario cannot run offline, or a third major fix is needed.
- Director role: run the `lens_reviewer` agent on your diff and fix proven majors; workers apply the same checklist.

Report `.coord/reports/<ID-slug>.md`, short: 1 Summary; 2 Change list (`file:lines | what | Plan line`); 3 Behavior changes (public results, shared state, timing, defaults; "None" only if true); 4 Out-of-scope files; 5 Plan deviations; 6 Contracts; 7 Lens review; 8 Checks run; 9 Hand checks for the user.

## Check
<`/review-task`: gate lines, review verdicts, bounds check, pending rows and misses; rework verdicts: <count>; fix runs: <count>; majors open at a stop: <count>; user decision stops: <count>; Claude % at start: <percent>, end: <percent>.>

## Hand test
<Sub-session: build checked (dev badge text) and the user's result, verbatim.>
