# Codex agents

## When Codex runs
Codex writes or changes product code, tests, scripts and rework; Codex `reviewer` reviews Medium and High builds. Use read-only Codex for scouts reading over about 5 files, test runs and inventories. Claude keeps user conversation, Plan, Approve, labs, work needing ports, browser or screen, and questions involving about 5 files. Exceptions: docs-only text (say so in the report) and a few-line Haiku fix under house rules. In item chats, poteto-mode build, delegate, swarm and arena-for-code steps mean brief Codex.

During Plan, optionally use read-only `quick` to fetch files, snippets and callers into a short report, or read-only Codex `reviewer` (Sol) to advise on a draft's gaps, risks and alternative shape; use task suffix `-plan`. Claude decides; Approve stays unchanged.

On the third feedback round on the same plan or lab, after 5 recorded decisions, or when the nudge hook fires, ask the user one question with buttons: "Hand the bulk to Codex?" / "Keep it here". Nothing moves without yes. On yes, keep a Decisions list on the card and include it in the Codex brief. For labs use `terra` for a page and `quick` for variants; Claude still serves and checks them.

## Launch
Run `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 preview <role> <ID-slug> <brief>` and paste its Markdown unchanged, outside a code block. It starts with `## Plan for approval`, a two-column summary and the numbered Steps table; if the brief has no Steps table, it shows a whole-brief row with a warning. The summary includes the goal, role/model/effort, every fallback and effort, next run number for the item from `usage.tsv`, sandbox, network, time estimate, remaining Codex usage, reset times, record age and drift flags. Remaining usage is `100% - used%`; show 5-hour first, weekly second. After the user's own yes in this chat, record it verbatim with `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 ok <role> <ID-slug> <brief> -Said "<user's yes>"`, then run the wrapper below. An unchanged brief may reuse its OK for a retry; changes require a new preview and OK. Drift flags are warnings to resolve with the user. A brief that is not the item card names it on a `Card:` line.

**Rule: The chat that launches Codex owns that run: launch as a tracked background Bash call (`run_in_background: true`, bare command), end the turn, and resume on the exit notice; never detach, never ask the user to check.**
After the approval check, the wrapper adds a fixed request for `[STEP n START]` and `[STEP n DONE]` markers from the Steps table to its temporary brief copy. Only markers inside completed `agent_message` events count. This addition does not change the preview fingerprint.

Headless. Run it as one Bash tool call with `run_in_background: true` and the bare command below; the completion notice
of that call wakes the item chat when Codex exits. Never add `&`, `nohup`, `( ... )` or `> /dev/null`: that detaches Codex
from the call, which then reports done in seconds, so nothing wakes you and the run goes unwatched:

```bash
.coord/tools/codex-run.sh <role> <ID-slug> .coord/tasks/<ID-slug>.md
```

## Pick the role by the job
Claude session roles (builder, Claude `reviewer`, auditor) are config files in `.claude/agents/`; the Codex `reviewer` below is a separate role.
Every brief names its role with a one-line reason ("Role: quick, a two-line rename"). There is no default role, and
xhigh is never the default. When unsure, start with the cheaper role.

| Role | Model / effort | Use for |
|---|---|---|
| `quick` | gpt-6-luna medium | small, surgical changes: a rename, a guard, a few lines in known places, docs |
| `terra` | gpt-6.1-terra medium | normal features and fixes that need reasoning across a few files; faster output than Luna |
| `worker` | gpt-6-luna xhigh | hard work: unclear cause, shared state, timing, many files |
| `director` | gpt-6.1-sol medium (delegates to Luna subagents) | High-tier items that split into parallel parts |
| `reviewer` | gpt-6.1-sol `CODEX_REVIEW_EFFORT` (medium) | fresh lens review (`docs/loop.md`) |
| `backup` | gpt-5.6-luna xhigh | failover only |

- `CODEX_EFFORT=<low|medium|high|xhigh>` overrides one run's effort. `.coord/logs/usage.tsv` records each run's seconds;
  compare roles there before changing a default (user, 2026-10-30: "We'll have to test this").
- **No run caps.** Only Codex's own 5-hour and weekly usage limits stop runs (user, 2026-10-30). On a usage, rate-limit
  or capacity error the wrapper fails over: quick, worker, reviewer -> backup; terra, director -> worker. Other failures
  are not retried. `CODEX_TIMEOUT_MIN` (45) stops one run; `CODEX_DRY=1` prints the plan only.
- The wrapper overrides the global elevated sandbox because the elevated route failed on this machine; it uses the working route (`-c 'windows.sandbox="unelevated"'` with
  `--sandbox`, never full access). Audits run `CODEX_SANDBOX=read-only`; builds and reviews keep the default
  `workspace-write`.
- Network is off by default because the sandbox points to a dead proxy; `CODEX_NETWORK=1` opens plain HTTP only (tested 2026-11-28). HTTPS fails under the `unelevated` sandbox with schannel credentials even with the flag, so package restore and doc lookups stay with the Claude chat; Codex checks remain offline.
- **Status, only when asked:** `pwsh -NoProfile -File .coord/tools/codex-feed.ps1 status <ID-slug>` shows Level 1: the Steps table, current command and minutes since the last event. `status <ID-slug> -Sample` reads it twice, 30 seconds apart (Level 2). Level 3 is reading the log in chat. Do not post progress automatically.
- **Watcher:** start `.coord/tools/codex-feed.ps1 watch <ID-slug>` as a second tracked background call beside the Codex run. It emits one `ALERT:` on silence over 10 minutes (including the command in progress) or the same failed command and exit code twice, or the same turn error twice. It ignores `item.type=error` warnings and output text, then exits; after an alert, start it again. It remembers alerts per run and uses log write time for timestamp-free feed activity; it waits 5 seconds past completed logs for a new launch or fallback, then exits quietly. Completed attempts clear their watcher state. The wrapper's exit wakes the chat after a crash. The watcher never stops or signals the run.
- **Result:** after every run the wrapper writes and prints `.coord/logs/<ID-slug>.<role>.result.md`, under 40 lines: verdict, unticked steps, failed commands, changed files, open questions from the last message, time, failovers, tokens and remaining usage (5-hour first, then weekly, with reset times; `unknown` when the session record is absent). `.log` keeps its name and contains the JSON event feed plus stderr; `.last.md` keeps its name. These files live in the main checkout, are ignored and are not part of item commits. The brief asks for a short report at `.coord/reports/<ID-slug>.md`. Existing tracked `.codex.md` reports stay as history.

## Lab pages and inventories
- Lab HTML (new page or about 150+ lines): `terra` for a new page, `quick` for a variant. Read-and-grep inventories over
  more than about 5 files: `quick` with `CODEX_SANDBOX=read-only`. Claude serves labs and checks them in the browser pane.
  Details: `.coord/research/pstack-director-playbook.md`, section 3.

## What Codex can and cannot check
The sandbox cannot bind ports, open a browser, see the screen or launch AntiNotepad. **A brief's "Done means" lists only
checks Codex can run offline:** build, `--selftest`, `tools/gate.ps1 -Offline`, a script's `-Check`, file contents and
diffs. Live servers, ports, browser pages, the dev copy and anything on screen are checked by the Claude session after
the run (T1-roadmap-overview: briefs asked for live server probes; every run hit "could not bind port" and kept working
around it).
- **Alert on a repeated failure; keep running.** The watcher alerts on the same command and exit code twice, or the
  same turn error twice. It ignores output text and `item.type=error` warnings (user, 2026-12-08).
- **Progress checks need evidence.** Only check when asked. Start with Level 1 `status`; use Level 2 `status -Sample` for two readings 30 seconds apart, or Level 3 by reading the log in chat. Report the current command, time since the last event, step markers and any repeated failure; do not infer progress from output text.

## Briefs
- One item card per item in `.coord/tasks/<ID-slug>.md`, from `.coord/templates/item.md`: the user's request, findings,
  the approved plan, the exact files in scope (`## Files`, read by `tools/gate.ps1`), contracts, the user's go, and a
  "For Codex" section (role and reason, constraints, "Done means", the fixed report sections). Codex reads the whole
  card, never edits it.
- Findings audits use `.coord/templates/findings.md`; rework rounds `.coord/templates/round.md` (`<ID-slug>-rN.md`),
  written by the item chat.
- Directors spawn the project role `lens_reviewer` (`.codex/agents/lens-reviewer.toml`) before reporting. Codex loads
  project `.codex/` only for trusted folders; a worktree outside the repo folder may need trusting once.
- Codex cannot write to `.git` in its sandbox: it never commits; the Claude session reviews and commits.
- Codex never launches or kills AntiNotepad; for app inputs it builds into `build/<task>-check`, runs `--selftest` there, then deletes that folder. Loop-only changes use the gate and may skip app checks.
- Builds need `AVALONIA_TELEMETRY_OPTOUT=1` inside the sandbox.

## Reporting to the user
When launching, tell the user in one line: working folder, brief file, log and report paths.
