# Codex agents

Planning, launch approval and waiting: [planning](planning.md).

## When Codex runs
Codex writes or changes product code, tests, scripts and rework; Codex `reviewer` reviews Medium and High builds. Use Codex for scouts reading over about 5 files, test runs and inventories; Findings may use read-only or a throwaway repro worktree. Claude keeps user conversation, Plan, Approve, labs, work needing ports, browser or screen, and questions involving about 5 files. Exceptions: docs-only text (say so in the report) and a few-line Haiku fix only with the user's yes. In item chats, poteto-mode build, delegate, swarm and arena-for-code steps mean brief Codex.

During Plan, optionally use read-only `quick` to fetch files, snippets and callers into a short report, or read-only Codex `terra` (Terra medium) to advise on a draft's gaps, risks and alternative shape; use task suffix `-plan`. Claude decides; Approve stays unchanged.

## Launch
Run `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 preview <role> <ID-slug> <brief>` and paste its Markdown unchanged, outside a code block. It starts with `## Plan for approval`, a two-column summary and the numbered Steps table; if the brief has no Steps table, it shows a whole-brief row with a warning. The summary includes the goal, role/model/effort, no automatic model changes, next run number for the item from `usage.tsv`, sandbox, network, time estimate and drift flags. After the user's own yes in this chat (including the opening yes for both named Findings and Plan review runs), record it verbatim with `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 ok <role> <ID-slug> <brief> -Said "<user's yes>"`, then run the wrapper below. An unchanged brief may reuse its OK for a retry; changes require a new preview and OK. Drift flags are warnings to resolve with the user. A brief that is not the item card names it on a `Card:` line.

**Rule: The chat that launches Codex owns that run: launch as a tracked background Bash call (`run_in_background: true`, bare command), end the turn, and resume on the exit notice; never detach, never ask the user to check.**
After the approval check, the wrapper adds a fixed request for `[STEP n START]` and `[STEP n DONE]` markers from the Steps table to its temporary brief copy. Only markers inside completed `agent_message` events count. This addition does not change the preview fingerprint.

Headless. Run it as one Bash tool call with `run_in_background: true` and the bare command below; the completion notice
of that call wakes the item chat when Codex exits. Never add `&`, `nohup`, `( ... )` or `> /dev/null`: that detaches Codex
from the call, which then reports done in seconds, so nothing wakes you and the run goes unwatched:

```bash
.coord/tools/codex-run.sh <role> <ID-slug> .coord/tasks/<ID-slug>.md
```

## Pick the role by the job
Every brief names its role and reason. Sol and Opus are on request only; xhigh is on request only. Luna subagents use medium and the brief must say so. The [Step-up rule](loop.md#step-up-rule) governs fixes and review effort.

**Cheaper rule:** use Codex only when writing the brief, running it and reading its report costs less than Claude doing the job itself, counted per finished item with redo rounds included. A question answerable from about 5 files stays with Claude.

**Automatic fixes:** inside an approved item, up to 2 fix runs happen without asking, subject to the [stop rules](stop-rules.md). Outside one, every launch needs the user's yes.

| Job | Worker, effort | Step up | Split | Basis |
|---|---|---|---|---|
| Talk, plan, decide, check, anything needing the app, a port or a browser | Claude Sonnet medium | Opus on request | none | documented |
| Findings, bulk search and retrieval | Codex `quick`, Terra low, read-only | Terra medium if the report misses files | none | measured (1 run) |
| Pitfall review of a Plan (Medium and High items) | Codex `terra`, Terra medium, read-only | High on High-tier items | none | measured (1 run) |
| Build, and writing and running offline tests | Codex `terra`, Terra medium | step-up rule | Luna medium workers for 2+ independent file sets | measured; split guessed |
| Standalone small fix, 1-2 known files | Codex `quick`, Terra low; Haiku only with a yes | step-up rule | none | guessed |
| Hard bug: timing, shared state, unclear cause | Codex `worker`, Terra High | Sol or xhigh on request | none | documented |
| Code review (in-run and separate) | Codex `terra` or `reviewer`, Terra medium | High per the step-up rule | read-only | measured (3 diffs) |
| Large item with parallel parts | Codex `director`, Terra medium | step-up rule | Luna medium workers | guessed |
| Design review (High tier) | Claude Sonnet high | Opus on request | none | documented |
| Backlog scouting | Codex `quick`, Terra low, read-only | none | none | guessed |
| Reading a long log inside a chat | one Claude Haiku background reader | none | 1 | guessed |


Role defaults: `quick` Terra low; `terra` Terra medium; `worker` Terra high; `director` and `reviewer` Terra medium; `backup` older Luna medium, manually selected only. `CODEX_EFFORT` overrides effort for a run; `CODEX_REVIEW_EFFORT` overrides reviewer effort. The ledger records effort in its final column.

- **No run caps.** Every non-zero exit stops; the wrapper never changes models or retries automatically. A usage limit is
  recognized from the current thread's structured session error or a `turn.failed`, `turn.error` or `error` event after the latest wrapper start or resume, never
  command output. Its alert shows the reset estimate and done/remaining steps. If
  the reset is within 2 hours, start `.coord/tools/codex-feed.ps1 wait <ID-slug> <role>` as a tracked background call;
  it exits at reset + 10 minutes and never launches Codex. When it reports ready, run the printed command with its `CODEX_RESUME_AUTO=<stop_id>` token
  (`.coord/tools/codex-run.sh resume <role> <ID-slug> <brief>`) to resume the same thread after approval and worktree
  checks, using the record's work folder, sandbox, network and role effort for the approval check without requiring those settings in the caller's environment. Over 2 hours, unknown reset times, extra Codex arguments, and a second limit wait for the user; a run with extra arguments cannot be resumed. A non-limit failed resume retains its record for a later manual resume. On any limit stop the earlier record is removed before recording the new stop; if recording fails, a used record can remain, but it cannot be resumed. A first snapshot failure leaves no new record. The snapshot tracks HEAD and Git's staged, unstaged and untracked paths; ignored files are not watched. The timer may not fire if the app
  closes or the PC sleeps; check again after reopening or wake. `CODEX_RESUME_EARLY=1` permits an early or unknown-reset resume only at
  the user's request. Every resume consumes the automatic authorization; an old timer cancels if the record changes or its authorization is cleared. Reset and resume times show the date when it is not today. Limit-handling errors stop with `LIMIT-ERROR`; nothing resumes by itself. At a usage-limit stop, the chat recommends who could take over (model and effort). It never takes over without the user's yes. `CODEX_TIMEOUT_MIN` (45) stops one run; `CODEX_DRY=1` prints the plan only.
- The wrapper overrides the global elevated sandbox because the elevated route failed on this machine; it uses the working route (`-c 'windows.sandbox="unelevated"'` with
  `--sandbox`, never full access). Read audits run `CODEX_SANDBOX=read-only`; repro audits use `workspace-write` in a throwaway worktree. Builds and reviews keep the default
  `workspace-write`.
- Network is off by default because the sandbox points to a dead proxy; `CODEX_NETWORK=1` opens plain HTTP only (tested 2026-11-28). HTTPS fails under the `unelevated` sandbox with schannel credentials even with the flag, so package restore stays with the Claude chat and Codex checks remain offline.
- Doc lookups are Codex's own (tested 2026-12-30, Terra low, read-only): Context7, plus web search on saved pages limited to the sites in `.codex/config.toml`. Both work without shell network. The brief gives links and exact library versions, not pasted docs; search results can include old versions.
- **Status, only when asked:** `pwsh -NoProfile -File .coord/tools/codex-feed.ps1 status <ID-slug>` shows Level 1: the Steps table, current command and minutes since the last event. `status <ID-slug> -Sample` reads it twice, 30 seconds apart (Level 2). Level 3 is reading the log in chat. Do not post progress automatically.
- **Watcher:** start `.coord/tools/codex-feed.ps1 watch <ID-slug>` as a second tracked background call beside the Codex run. It emits one `ALERT:` on silence over 10 minutes (including the command in progress) or the same failed command and exit code twice, or the same turn error twice. It ignores `item.type=error` warnings and output text, then exits; after an alert, start it again. It remembers alerts per run and uses log write time for timestamp-free feed activity; it waits 5 seconds past completed logs for a new launch or resume, then exits quietly. Completed attempts clear their watcher state. The wrapper's exit wakes the chat after a crash. The watcher never stops or signals the run.
- **Result:** after every run the wrapper writes and prints `.coord/logs/<ID-slug>.<role>.result.md`, under 40 lines: verdict, unticked steps, failed commands, changed files, open questions from the last message, time and tokens. `.log` keeps its name and contains the JSON event feed plus stderr; `.last.md` keeps its name. Limit records preserve the thread, brief, settings, HEAD and worktree file snapshot under `.coord/logs`; these files live in the main checkout, are ignored and are not part of item commits. The brief asks for a short report at `.coord/reports/<ID-slug>.md`. Existing tracked `.codex.md` reports stay as history.

## Lab pages and inventories
- Lab HTML (new page or about 150+ lines): `terra` for a new page, `quick` for a variant. Read-and-grep inventories over
  more than about 5 files: `quick` with `CODEX_SANDBOX=read-only`. Claude serves labs and checks them in the browser pane.

## What Codex can and cannot check
The sandbox cannot bind ports, open a browser, see the screen or open, type into or close AntiNotepad. A build's `--selftest` with `ANTINOTEPAD_DATA` set to a disposable folder is allowed when the run mode permits a build and is not launching the app. **A brief's "Done means" lists only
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
- Codex never opens, types into or closes AntiNotepad. For app inputs it may build into `build/<task>-check` and run `--selftest` with `ANTINOTEPAD_DATA` set to a disposable folder when the run mode permits a build; this is not launching the app. It then deletes the folder. Loop-only changes use the gate and may skip app checks.
- Builds need `AVALONIA_TELEMETRY_OPTOUT=1` inside the sandbox.

## Reporting to the user
When launching, tell the user in one line: working folder, brief file, log and report paths.
