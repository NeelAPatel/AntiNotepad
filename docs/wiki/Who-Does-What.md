**In short**
The loop gives each person, chat and script one job. Claude coordinates the work; Codex implements and checks code; you approve the plan and test the visible result. Scripts carry the routine checks between them, so a chat's confidence alone does not move an item forward. These responsibilities come from `docs/loop.md`, "Phases" and "Sessions", and `docs/agents.md`.

# Who does what

A **sub-chat** is a visible Claude session in the sidebar. A **subagent** is a delegated agent inside a run. A **headless run** is Codex running through the command line without its own interactive chat. The distinction matters: the Claude builder can commit, while the Codex process it launches cannot (`docs/loop.md`, "Sessions"; `docs/agents.md`, "Briefs"). See [Glossary](Glossary).

## You and the main chat

### You

- **Kind/model:** person; no model or effort setting.
- **Started by/given:** you send a request or `/next-task`; the master shows Now → After, Files, tests and gates before asking Approve. Later the tester gives the exact UI checks.
- **Opening line:** no fixed user wording. The request and your decisions are recorded verbatim, with dates.
- **May/may not:** approve, change or drop the plan; decide unresolved scope and judgment questions; hand test; request Merge or a release. A release requires your explicit go.
- **Leaves:** Request, Approve and Hand test evidence on the item card.

Source: `docs/loop.md`, "Phases", "Triggers in practice"; `.claude/skills/next-task/SKILL.md`, steps 1 and 4; `.claude/skills/merge-task/SKILL.md`, opening conditions.

### Master

- **Kind/model:** a top-level Claude chat, one per area (the app; the loop and tooling); the rules do not fix its model or effort.
- **Started by:** the user's new-master prompt in `docs/loop.md`, "Sessions"; [Getting Started](Getting-Started) quotes it in full. Its opening is: "You are `Master <N+1> · Loop v<V> · <slug>` for AntiNotepad."
- **Given:** `AGENTS.md`, all of `docs/loop.md`, `.coord/STATUS.md`, then the user's request and the item card. `/next-task` is defined in `.claude/skills/next-task/SKILL.md`.
- **May/may not:** owns Request through Approve, its area's STATUS rows, the roadmap and Merge (only masters merge to dev and main); keeps its notes in `.coord/directors/<slug>.md`; does the short Low-tier scout; starts linked sub-chats. It does not launch Codex, build or launch the hand test itself. It cannot silently approve an idea's scope for the user.
- **Leaves:** the approved card, linked sessions, current STATUS, and the merged item plus lessons on dev through `/merge-task`.

Source: `docs/loop.md`, "Sessions"; `.claude/skills/next-task/SKILL.md`, steps 1–5; `.claude/skills/merge-task/SKILL.md`, steps 1–8.

Current top-level director roles, chat numbers and item-prefix ownership are in `.coord/directors.json`. That shared list is the source for routing; a replacement director updates it first. The Roadmap Hub and PStack Manager own no item prefixes.

Earlier masters are closed. Directors do not do item work themselves. They ask you how to route it, and the default is a Sonnet-or-lower sub-chat per change that runs Codex workers. After dispatch, a director steps back. Sub-chats talk with you directly about their item and suggest merges to their master.

## Claude sub-chats

The master uses `start_session` with `use_worktree: false`: the session works in the already selected checkout using absolute paths, rather than creating another worktree. Audit and backlog-scan launch instructions also specify `user_asked` and `wake_when_done`. The master waits for completion notes instead of polling (`.claude/skills/next-task/SKILL.md`, steps 2 and 5; `.claude/skills/scan-backlog/SKILL.md`, step 3).

### Scout

Backlog scouting uses one read-only Codex `quick` run at Terra low per scan after a user yes. The chat supplies `.coord/templates/scan.md` for all selected ideas and saves the final report sections. See `.claude/skills/scan-backlog/SKILL.md`.

### Auditor

- **Kind/model:** Medium and High Findings are one read-only Codex `quick` run (Terra low) in the item chat; there is no audit sub-chat. The Claude `auditor` agent (Haiku) is used only when you ask for it.
- **Does:** launches `CODEX_SANDBOX=read-only bash .coord/tools/codex-run.sh quick <ID-slug>-audit .coord/tasks/<ID-slug>-audit.md` in the background and copies only the report named by that run's `DONE via <role>. Report: <path>` line. No DONE line means no copy.
- **May/may not:** no product edits or commits before Approve; no report reuse from an earlier run.
- **Leaves:** the audit report path and its `READY:` line.

Source: `.claude/skills/next-task/SKILL.md`, step 2. The report stays untracked until Approve (`docs/loop.md`, "Sessions" and "Branches").

### Builder

- **Kind/model:** Claude sub-chat, Sonnet medium.
- **Started by:** master `start_session` after Approve.
- **Given:** the item path and the bullet brief in `.claude/skills/next-task/SKILL.md`, step 5. Its first role instruction is exactly: "your role is `builder`; show it on the status card's first line; use role `reviewer` at Check and `tester` at hand test;"
- **Does:** reads the card, launches Codex in the role picked for the job in that worktree, then runs `/review-task` when it exits; relaunches permitted rework, commits each round on the item branch and pushes.
- **May/may not:** works only in its assigned path, never edits dev or STATUS, never mints IDs. A docs change of a few lines may be made by the builder itself if its report says so.
- **Leaves:** item-branch commits, reports and the card's Build/Check/Hand test evidence.

Source: `.claude/skills/next-task/SKILL.md`, step 5; `docs/loop.md`, "Rules".

### Reviewer

- **Kind/model:** the same Claude sub-chat in phase `check`, Sonnet medium. A fresh reviewer chat is used only if the build session stalls.
- **Started by/given:** the completed Codex run triggers `/review-task <ID-slug>`; inputs are the approved card, current round report, planned gates and report summaries. A separate fixed opening prompt is not defined.
- **May/may not:** catches up, gates, commissions planned independent reviews, checks requested vs approved vs done, and triages failures. Never fixes product code in Check. Stops for missing Plan/Approve, an unanswered scope question or exhausted rework allowance.
- **Leaves:** Check result lines, bounds decisions, Misses and Noticed follow-ups on the card; acceptance or a routed failure.

Source: `docs/loop.md`, "Sessions"; `.claude/skills/review-task/SKILL.md`, steps 1–4a.

### Tester

- **Kind/model:** the accepted builder/reviewer chat in phase `hand test`, Sonnet medium. A separate test chat is only for a user-requested re-test.
- **Started by/given:** Check acceptance, the Plan's UI checks and any new checks in the report; no separate fixed opening prompt.
- **Does:** runs `tools/dev.ps1` immediately before hand checks, verifies EXE, DATA and log paths, and tells the user the expected dev badge. Records the user's result verbatim and reports to the master.
- **May/may not:** no launch during review or rework; no use of the installed copy. Hand tests take turns, oldest accepted first.
- **Leaves:** the committed Hand test section or a triaged failure. Nonvisible work can omit a hand test; High tier always requires one.

Source: `.claude/skills/review-task/SKILL.md`, step 5; `docs/loop.md`, "Tiers", "Sessions" and "Branches, worktrees and commits"; `docs/dev-loop.md`, "Dev copy".

## Codex runs and agents

### Shared launch and permissions

The Bash script `.coord/tools/codex-run.sh` is a launcher, not an AI agent. Its `attempt` function passes the entire brief file on standard input:

```bash
codex exec -m "$model" -c model_reasoning_effort="$effort" -c 'windows.sandbox="unelevated"' \
  -C "$WORKDIR" --sandbox "$SANDBOX" --output-last-message "$out" "${EXTRA[@]}" - < "$file" > "$log" 2>&1
```

The default sandbox is `workspace-write`; only `workspace-write` and `read-only` are accepted. Findings explicitly selects `read-only`. A fresh review uses the default sandbox but its brief forbids product edits. Codex never commits, switches branches, launches or kills AntiNotepad. Temporary build/selftest work uses the task's build folder and is cleaned up (`.coord/tools/codex-run.sh`, sandbox validation and `attempt`; `docs/agents.md`, "Briefs"; `.coord/templates/review.md`).

### Findings run

- **Kind/model:** headless Codex `quick` run, `gpt-6.1-terra` low.
- **Started by:** the item chat after the user's yes.
- **Given/opening:** filled `.coord/templates/findings.md` via stdin. Its role line starts exactly: "Role: quick (gpt-6.1-terra low), read-only. Product `product/AntiNotepad`."
- **May/may not:** reads the master checkout on dev and answers seven evidence questions; cannot write files, build probes that write, switch, merge or commit. The wrapper captures its final message outside the agent's file-writing work.
- **Leaves:** final-message audit ending `READY: yes` or `READY: no - <what is missing>`; the wrapper stores the last message, log and run-counter row.

Source: `.coord/templates/findings.md`; `.claude/skills/next-task/SKILL.md`, step 2; `.coord/tools/codex-run.sh`, `attempt`.

### Build director

- **Kind/model:** headless Codex run, `gpt-6.1-terra` medium, delegating to Luna medium workers.
- **Started by:** builder runs `bash .coord/tools/codex-run.sh director <ID-slug> .coord/tasks/<ID-slug>.md` from the item worktree.
- **Given/opening:** the whole card on stdin, including its For Codex instructions. The template role line asks for a role picked by the job with a one-line reason: "Role: <quick | terra | worker | director> (`docs/agents.md`), because <one-line reason>." The filled card selects the role; the template is not an additional hidden prompt.
- **May/may not:** implements only the approved After and Files; stops if Findings proves wrong; never edits STATUS or the card. Before reporting it spawns `lens_reviewer`, fixes proven issues or explains why not.
- **Leaves:** implementation plus the nine-section report requested by `.coord/templates/item.md`; wrapper last message and log.

Source: `.coord/templates/item.md`, "For Codex"; `docs/agents.md`, "Briefs"; `.coord/tools/codex-run.sh`.

### Codex workers

- **Kind/model:** Codex subagents delegated by the director, or a direct headless run in a role picked by the job: `quick` (Terra low), `terra` (Terra medium), `worker` (Terra high).
- **Started by/given:** the director delegates a bounded task; the rules fix neither a per-worker command nor an exact opening prompt. A direct worker run uses `bash .coord/tools/codex-run.sh worker <ID-slug> <brief-file>` and the same stdin mechanism.
- **May/may not:** obey the parent/card scope and Codex restrictions. A worker without spawning performs the same lens checklist itself and says so.
- **Leaves:** delegated results to the director, or the card-format report for a direct worker run.

Source: `docs/agents.md`, Launch table; `.coord/templates/item.md`, "Before you report"; `.coord/tools/codex-run.sh`, `tier` and `attempt`.

### In-run `lens_reviewer`

- **Kind/model:** Codex subagent, `gpt-6.1-terra` medium.
- **Started by/given:** director spawns project role `lens_reviewer` on its diff before reporting. It receives the card, reports and diff as defined by `.agents/skills/lens-review/SKILL.md`, "Inputs".
- **Exact opening:** "You are the lens reviewer for AntiNotepad. Read `.agents/skills/lens-review/SKILL.md` and follow it exactly."
- **May/may not:** no product edits, commits, app launches/kills or `--quit`. May build and run selftest in a temporary review folder to prove a finding, then deletes it. Findings require a failing test/probe or an exact code path; guesses remain Unproven risks.
- **Leaves:** the skill's review format as its final message; no report file unless asked.

Source: `.codex/agents/lens-reviewer.toml`; `.agents/skills/lens-review/SKILL.md`, "Proof rule" and "Output format". The nested-worktree rehearsal proved file visibility with no trust warning, not a live spawn (`.coord/reports/Loop2-loop-v3-1-rehearsal.md`, check 7).

### Fresh reviewer

- **Kind/model:** separate headless Codex run, `gpt-6.1-terra` medium by default; `CODEX_REVIEW_EFFORT` overrides effort. It did not implement this round.
- **Started by:** Claude reviewer runs `bash .coord/tools/codex-run.sh reviewer <round>-review .coord/tasks/<round>-review.md` for Medium/High or a planned extra gate.
- **Given/opening:** filled `.coord/templates/review.md` via stdin: "Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`." Inputs include card/round briefs, implementation and gate reports, committed and uncommitted product diffs.
- **May/may not:** follows the lens checklist; may use temporary proof builds, never edits product code, switches, merges or commits. This is a brief restriction within `workspace-write`, not the audit's `read-only` sandbox.
- **Leaves:** the requested round review Markdown report, ending `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.

Source: `.claude/skills/review-task/SKILL.md`, step 3; `.coord/templates/review.md`; `.coord/tools/codex-run.sh`, `tier`.

### Backup and limits

The `backup` role is older Luna medium and is selected manually. The wrapper never changes models automatically; usage limits follow the reset and resume procedure in `docs/agents.md`. The ledger and logs are under the main checkout's `.coord/logs/`, and each row ends with effort.

## Claude design reviewer

- **Kind/model:** Claude subagent, Sonnet high. Tools: Read, Grep, Glob, Bash.
- **Started by:** reviewer uses the Agent tool with `subagent_type: design-reviewer` and exactly "Design review of <ID-slug>, latest round <round>." High requires it; Medium can add it.
- **Given:** card/round briefs, implementation report, gate report, Codex review, then diff summary and only necessary hunks.
- **Exact opening:** "You review one finished AntiNotepad task for architecture and design."
- **May/may not:** reviews responsibility, boundaries, coupling, fit and future cost. Bash is only for read-only git and `rg`; never edits, builds, launches or commits. It does not repeat Codex's logic review.
- **Leaves:** under 300 words, `Verdict: accept | accept-with-followup | rework`, proven findings and follow-up proposals.

Source: `.claude/agents/design-reviewer.md`; `.claude/skills/review-task/SKILL.md`, step 3.

## Scripts and hooks

These entries have **no model, reasoning effort or agent opening prompt**. A command supplies parameters, not a conversational payload. The table names the caller, input and result; the named script is the source for each row.

| File / kind | Started by | Given | Allowed work and result |
|---|---|---|---|
| `.coord/tools/codex-run.sh` / Bash launcher | Builder, auditor or reviewer with role, task and brief arguments | Brief file on stdin to Codex; environment overrides | Validates sandbox/name, routes models and limit handling; writes logs, last message and ledger; never commits |
| `tools/scan-delta.ps1` / PowerShell script | `/next-task` Findings: `pwsh -NoProfile -File tools/scan-delta.ps1 -Slug <slug>` | Research scan SHA and Where paths, dev history | Read-only delta, related cards, WHERE/NEAR labels and RESCAN decision; no files written |
| `tools/approve.ps1` / PowerShell script | Master at Approve: `pwsh -NoProfile -File tools/approve.ps1 -Task <ID-slug> -Prefix <prefix>` | Untracked card, STATUS, worktrees; optional authorized `-NoWorktree` | Checks cap/overlap and checkout; creates branch/worktree and moves/commits planning files. `-DryRun` checks and prints without mutation |
| `tools/files-overlap.ps1` / PowerShell script | Approve calls `pwsh -NoProfile -File tools/files-overlap.ps1 -Task <ID-slug>` | Item Files and cards in other item checkouts | Reads and prints FAIL for shared non-hot paths; WARN only for hot paths |
| `tools/catch-up.ps1` / PowerShell script | Item's session before Check or Merge: `pwsh -NoProfile -File tools/catch-up.ps1 -Task <ID-slug>` | Item card/branch and local dev | Fetches origin, rebases onto local dev, pushes only with -Push (`--force-with-lease`); prints CLEAN/UP TO DATE, RETEST, or leaves conflicts open |
| `tools/gate.ps1` / PowerShell script | Reviewer and master: `pwsh -NoProfile -File tools/gate.ps1 -Task <round>` | Card Files, checkout changes, product project | Builds/selftests in isolated task folders; seam, format, scope, lint and size checks; writes disposable gate report with `Head:`; no commit |
| `tools/check-platform-seam.ps1` / PowerShell script | Gate's Seam step | Product source | Checks native-platform boundary; prints violations and exit status |
| `tools/loop-lint.ps1` / PowerShell script | Gate when loop files changed, or `pwsh -NoProfile -File tools/loop-lint.ps1` | Live loop files and `tools/loop-lint.allow` | Read-only consistency, file/link/script-reference checks; PASS/FAIL output |
| `tools/merge-preflight.ps1` / PowerShell script | Master: `pwsh -NoProfile -File tools/merge-preflight.ps1 -Task <ID-slug>` | Committed branch card, checkout state, newest gate, dev ancestry | Read-only refusal reason or PASS; does not perform the merge |
| `tools/dev.ps1` / PowerShell launcher | Accepted tester: `pwsh -NoProfile -File tools/dev.ps1` | Worktree's source and disposable dev data | Builds and launches the separate dev copy, safely hands off the prior dev instance, prints paths; installed copy is excluded |
| `tools/roadmap-serve.ps1` / PowerShell server | `/roadmap`: `pwsh -NoProfile -File tools/roadmap-serve.ps1 -Background -Open`; auto-started by `tools/loop-card.ps1` | Main checkout STATUS, item cards, Codex usage log, read-only Git | Serves the live overview at http://localhost:47811; `-Stop` stops it; stops itself after 12 idle hours ([Roadmap Portal](Roadmap-Portal)) |
| `tools/loop-card.ps1` / UserPromptSubmit hook | `.claude/settings.json`: `pwsh -NoProfile -File "$CLAUDE_PROJECT_DIR/tools/loop-card.ps1"` | Hook stdin (discarded) and live main-checkout STATUS | Adds the loop version, card reminder and in-flight list to Claude context; warns above 3 past Approve; changes no item files |

`tools/gate.ps1`, `Get-ChangedFiles`, excludes `.coord/` from Scope. Scope is strict on item branches but WARN on dev/base, `-Ci` or `-LooseScope`. `tools/merge-preflight.ps1` checks Request, Plan, Approve (or old Go), Check and Hand test content; it is not a separate natural-language audit of every phase. Both approval and merge checks permit specified STATUS changes, rather than requiring a completely empty working tree (named scripts' check blocks).

Hook wiring is explicit in `.claude/settings.json`: UserPromptSubmit has a 15-second timeout, and the same hook starts the roadmap server when it is down. The status hook reminds; it does not enforce reply wording. Approval's cap is the blocking check (`tools/loop-card.ps1`; `tools/approve.ps1`).

## Sources

- `docs/loop.md` — Phases, Tiers, Rules, Sessions, Branches and triggers.
- `docs/agents.md` — launch, models, permissions and brief/report contract.
- `.claude/skills/next-task/SKILL.md` — steps 1–5.
- `.claude/skills/scan-backlog/SKILL.md` — snapshot and scout dispatch.
- `.claude/skills/review-task/SKILL.md` — gates, bounds, triage and handover.
- `.claude/skills/merge-task/SKILL.md` — master merge responsibilities.
- `.coord/templates/item.md`, `.coord/templates/findings.md`, `.coord/templates/review.md`, `.coord/templates/scan.md` — exact payload openings.
- `.codex/agents/lens-reviewer.toml`, `.agents/skills/lens-review/SKILL.md` — in-run reviewer and proof rule.
- `.claude/agents/design-reviewer.md` — design-review role and restrictions.
- `.coord/tools/codex-run.sh` — actual stdin launch, roles, limit handling and outputs.
- `.claude/settings.json`, `tools/loop-card.ps1`, `tools/roadmap-serve.ps1` — hook wiring and outputs.
- `tools/approve.ps1`, `tools/files-overlap.ps1`, `tools/catch-up.ps1`, `tools/merge-preflight.ps1` — handoff checks.
- `tools/gate.ps1`, `tools/check-platform-seam.ps1`, `tools/loop-lint.ps1`, `tools/loop-lint.allow` — scripted validation.
- `tools/scan-delta.ps1`, `tools/dev.ps1`, `docs/dev-loop.md` — research delta and dev-copy boundary.
- `.coord/tasks/Loop2-loop-v3-1.md`, `.coord/reports/Loop2-loop-v3-1-rehearsal.md` — exception and limits of evidence.
