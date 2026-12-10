# Loop49-codex-first-routing: Claude orchestrates, Codex does the rest when cheaper

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · loop scripts and rules
State: accepted
Branch: `chore/Loop49-codex-first-routing` in `.claude/worktrees/chore/Loop49-codex-first-routing` (created at Approve)
Overrides: user, 2026-12-10, on the review skill shared with Loop33-review-one-command: "ignore it. this item will take priority"
Director: Loop Hub 8 local_bbeeb7d1-c673-4074-82ea-dfeb2de1c2be

## Children
None.

## Request
- **Your words:** "Save Claude usage % for the reasoning and orchestration prowess. Use Codex for others. Codex = Building, Testing, Basic reviewing, searching and retrieving large groups of files and sections of code, automatically fixing simple bugs, or proactively thinking about pitfalls. Condition: Provided that Invoking one or multiple codex runs with the right prompts and context for the task is overall cheaper than doing it yourself with Claude alone." (2026-12-09)
- **Change:** (1) reviews move from Sol to Terra medium; (2) usage and chat-size notices go; (3) one routing table: job → worker and effort → step-up trigger → when to split.
- **Evidence:** each table row marked measured, documented or guessed; at most 3 small experiments, each with a yes.
- **Proof:** a search finds no Sol default and no notice; Terra medium catches a known past bug in review; cost per job comparable before and after.
- **Keep:** the Approve gate; a yes on model and effort before a launch; Opus and Sol only on request.
- **Never:** a Codex launch without that yes; Sol or Opus as a default; Claude helpers writing product code.
- **Not in this item:** the Steps table rename, handover commands, a new measuring tool.

## Findings
- **Decided (user, 2026-12-10):** "yes we dont need a notice".
- **Decided:** "Let Sol and Opus be on my request only. Terra and Sonnet mediums are the defaults. for reviews and fixes, Terra can bump up to High on its own. Terra is also allowed to spawn Luna subagents if it needs to"
- **Decided:** "Per finished item": cheapest model likely to pass first time, counted per finished item.
- **Decided:** "for your contradiction section,  let this current chat determine everything and override all the past decisions."
- **Decided:** "I'll go with your pick for step-up, Keep High": one exception to the 2026-12-04 rule; only Terra, only reviews and fixes, only to High.
- **Decided, step-up rule, "Adopt it":** on a failed gate, a major in review (`docs/loop.md` rule 6) or a failed hand test, Claude first writes the cause (`.coord/lessons.md` codes) and cites what shows it. code or test: fix run starts at Terra High, no new yes. plan, judgment or conflict: Claude fixes the card, fix stays medium. env: resume once at the same effort, then treat as code; a usage limit never counts. Unsure: code. After 2 fix runs, stop and re-plan. Sol and xhigh on request only. Review at High only on High-tier items, re-checking a High fix, or a diff that touches saved notes or settings. (Review r1: "resume once" means one more run at the same effort; only a usage-limit stop can be resumed.)
- **Sources:** research `.coord/reports/Loop49-model-routing-research.html`; audit `.coord/reports/Loop49-codex-first-routing-audit.md`.

## Plan
- **Current:**
  1. Roles run quick Luna medium, terra Terra medium, worker Luna xhigh, director and reviewer Sol medium, backup older Luna xhigh; lens reviewer Sol medium.
  2. Launch preview and run result print Codex usage left; a hook asks for a chat-size line from 160k.
  3. Design review runs on Opus; backlog scouts on Haiku.
  4. Nothing says when to use a stronger setting.
  5. The run ledger records no effort.
- **After:** Codex-first routing with one table, Terra defaults and no notices
  - 1. quick Terra low; terra Terra medium; worker Terra high; director, reviewer, lens reviewer Terra medium; backup older Luna medium (manual only; xhigh only on request). `docs/agents.md` carries the routing table, cheaper rule and automatic-fix rule exactly as in `.coord/tasks/Loop49-codex-first-routing-table.md`.
  - 2. No usage or chat-size lines. A usage-limit stop shows reset times only. The size hook and its script are removed.
  - 3. Design review Sonnet high; backlog scouts are one read-only Codex quick run per scan after a yes; its final message is the report and the chat saves it.
  - 4. Step-up rule written once in `docs/loop.md`, cited elsewhere. A High fix gets its own High preview, and its OK is recorded quoting that standing yes; the approval check is unchanged.
  - 5. Ledger rows gain the effort as a last column.
  - 6. Luna workers run at medium and a brief that allows them says so. `/next-task` launches the card's role, not always `director`. Haiku fixes need a yes (`docs/agents.md`); the Haiku `auditor` is used only when the user asks. `docs/loop.md` rule 10 records Codex tokens per item. A High fix is a fresh run, not a resume.
- **Must not change:** the Approve gate; a launch without a recorded OK is refused; user-wide Claude and Codex settings; old mockups; the app.
- **Failure rules:**
  - An unrecorded launch is still refused.
  - Limit-stop and resume behavior stays exactly as today, automatic resume included; only usage-left lines go, reset times stay.
  - `.claude/settings.json` stays valid with every other hook intact.
  - The preview's run number still counts old and new ledger rows.
- **Scenarios:** (a) preview of each role shows the new model:effort, none Sol or Opus; (b) preview and result text have no usage line, and a search finds no size notice; (c) a High launch with no recorded OK is refused and one with a recorded High OK passes (item chat runs this on the real wrapper); (d) run number is right with old and new ledger rows.
- **Test plan:** the preview and feed scripts' selftests; offline gate. Hand check: none (read the next preview).
- **Run table:**
  | Run | Model:effort | Notes |
  |---|---|---|
  | build | terra:medium | one run |
  | fix (max 2) | terra:high or medium | by the step-up rule |
  | review | terra:medium | `terra` role, read-only; High only per the rule |
  Proof replay: done before the build (full plan, section 7). Before launch Claude sets the lens reviewer to Terra medium in the worktree.
- **Cost compare:** past records were measured first (research report). Codex tokens summed over all an item's runs, redos included, against the research medians per role, plus the Claude cost the item chat records (`docs/loop.md` rule 10). Review experiment run 2026-12-10; the other two skipped. The item chat records both at Check, and reads the effort column on the review run's ledger row.
- **Needs from you:** Approve. If Codex's sandbox refuses `.codex/` or `.claude/`, Claude makes those few lines.

## Files
- `.coord/tools/codex-run.sh`
- `.coord/tools/codex-preview.ps1`
- `.coord/tools/codex-feed.ps1`
- `.codex/agents/lens-reviewer.toml`
- `.claude/agents/design-reviewer.md`
- `.claude/agents/auditor.md`
- `.claude/settings.json`
- `tools/chat-guard.ps1`
- `.claude/output-styles/antinotepad.md`
- `.claude/skills/next-task/SKILL.md`
- `.claude/skills/next-task/phases.md`
- `docs/wiki/Backlog-Scans.md`
- `.claude/skills/review-task/SKILL.md`
- `.claude/skills/review-task/phases.md`
- `.claude/skills/scan-backlog/SKILL.md`
- `.coord/templates/findings.md`
- `.coord/templates/scan.md`
- `docs/agents.md`
- `docs/loop.md`
- `docs/loop-sessions.md`
- `docs/claude-hooks.md`
- `docs/playbook.md`
- `docs/wiki/Who-Does-What.md`
- `docs/wiki/Glossary.md`

## Contracts
None (loop-only).

## Approve
"Approve" (user, 2026-12-10), of the full plan (`.coord/reports/Loop49-codex-first-routing-full-plan.md`). Covers the Run table, Claude's lens-reviewer line before launch, and removing the merged, clean worktrees Loop44a-directors-table, Loop44b-1-run-report and Loop44b-2-limit-resume (gate reports copied out; branches kept). Account-wide files stay as they are.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Role defaults, lens and design reviewer (After 1, 3) | a |
| 1 | A | 2 | terra:medium | Remove notices and their selftests (After 2) | b |
| 1 | A | 3 | terra:medium | Effort in the ledger (After 5) | c, d |
| 1 | A | 4 | terra:medium | Routing table, step-up rule, matching docs (After 1, 3, 4) | a, b |

## For Codex
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop49-codex-first-routing
Role: terra, because the change crosses scripts and docs with known targets. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files; re-read before editing. Read the audit report for locations, `.coord/tasks/Loop49-codex-first-routing-table.md`, and section 5 of the full plan report.
- **This run (fix 1):** every `.claude/` and `.codex/` edit is already made; do not touch them. The role defaults in `codex-run.sh` are already changed. Finish all the rest: delete `tools/chat-guard.ps1`, usage lines and their selftests, ledger effort column, both templates, all docs. Name the new rule section in `docs/loop.md` exactly "Step-up rule"; `/scan-backlog` now uses one read-only Codex `quick` run, so match `scan.md` and `docs/loop-sessions.md` to it. A read-only folder is not a reason to stop.
- Build exactly the Plan's "After" lines for the Files; no drive-by changes. If the Findings are wrong, stop and report.
- Build in the worktree with the default workspace-write sandbox. Offline only (no bash, ports, browser, no git commands of your own; the gate's own git reads and report are fine). Never launch or kill AntiNotepad; never edit `.coord/STATUS.md` or this card. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task Loop49-codex-first-routing -Offline`.
- Order: show the Scenarios failing, build, rerun them and the gate, lens review once, fix proven majors (max 2), report. Post [STEP n START] and [STEP n DONE]. Stop if the gate still fails, a file outside Files is needed, or a third major appears.
- Done means: every After line is true, scenarios a-d pass, gate passes.

Report `.coord/reports/Loop49-codex-first-routing.md`, short: Summary; change list (`file:lines | what | After line`); behavior changes; out-of-scope files; deviations; lens review; checks run.

## Check
- Gate (offline): PASS; budget warnings only.
- Scenarios: (a) pass, six role previews show the new model:effort, no Sol or Opus; (b) pass, no usage line in preview or result, no size notice left outside history and the output style's ban; (c) pass, real wrapper with a stand-in `codex`: no OK refused, High OK ran at high; (d) pass, run number 2 then 3 over old and new ledger rows. Before-state: the pre-build preview still printed usage left and old roles; c and d were not run failing first.
- Selftests: preview and feed PASS (build run report).
- Review (separate, Terra medium): rework, 1 major (the step-up rule said "resume"); re-review: accept. Report `.coord/reports/Loop49-codex-first-routing.review.md`.
- Use check: WARN no `reviewer` run found (informational: the review ran as `terra`, per the Run table).
- Difference, justified: Claude made the `.claude/` and `.codex/` edits (allowed at Approve) and docs-only fixes after the build and review.
- Difference, justified: two files added to Files (`next-task/phases.md`, `docs/wiki/Backlog-Scans.md`), old scan wording that contradicted After 3.
- Difference, accepted limit: a limit stop saved before this change would need a new yes to resume; none was pending.
- Codex tokens, item runs (audit, plan review, 2 build runs, review, re-review): about 3.05M input (2.72M cached), 19k output. Six extra experiment reviews: 1.29M input, 8k output. Claude units: not recorded.
- Misses:
  - build run 1 | env: sandbox cannot write `.claude/`, `.codex/` | run report | Plan | make those edits before launch.
  - build run 1 | env: the run edited the wrapper that was running it | exit error | Plan | launch an untouched copy when the run edits `codex-run.sh`.
  - build run 1 | plan: failure rule said a limit stop never resumes | Claude | Plan review | check each "never" against today's behavior.
  - fix run 1 | plan: Files missed two docs with old scan wording; code: Findings launch line still said `director` | search, lens review | Findings | search the old role names before Plan.
  - review | plan: step-up rule said "resume", which the wrapper cannot do | Codex review | Plan review | name the command a rule relies on.
- Noticed: `tools/codex-use-check.ps1` counts only the `reviewer` role as a review.
- Tidy: no history rewrite; commits are card, scripts, rules and docs, check.
- Verdict: accepted

## Hand test
Not visible (loop-only): none needed.
