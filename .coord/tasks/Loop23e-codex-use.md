# Loop23e-codex-use: one Codex-use rule, a Check warning, the no-internet answer

Item card (`docs/loop.md`). Child of `Loop23-dev-loop-neostack`.

Tier: Medium · docs-tools (new script plus shared docs; no product code)
State: pending (approved 2026-11-28; branch waits on the 3-item cap)
Branch: `chore/Loop23e-codex-use` in `.claude/worktrees/chore/Loop23e-codex-use` (`approve.ps1` has no `loop/` prefix, so `chore/` as Loop23c; merges into `chore/Loop23-dev-loop-neostack`)
Overrides: none

## Request
User, 2026-11-27 (via Loop Hub 5): "Codex usability is somewhat of a mess. I expect it to be used any time there is building or small reviews etc as dictated in our files." Must address: pstack's feature playbook builds with Claude subagents; we build with Codex. Checks warn, never block.

## Findings
- **Kind and why:** process. "Codex implements" appears in 5 places but never says when, and nothing notices a miss.
- **Now:**
  - `docs/agents.md` has roles and launch, no "when"; Claude `reviewer`/`builder` agents share names with Codex roles. House rules allow Haiku tiny fixes, pstack `feature` delegates to Claude subagents (`Loop23a` conflicts 3, 6).
  - `usage.tsv` (421 runs) feeds time estimates, failed-run titles (`title-hint.ps1`) and the roadmap; nothing checks that a build used Codex. Subagent edits are logged in `~/.claude/projects/<slug>/<session>/subagents/*.jsonl`; git cannot tell.
  - **No internet:** `workspace-write` has network off unless `sandbox_workspace_write.network_access` is set; the global config sets only `[windows] sandbox="elevated"`. The wrapper's `unelevated` changes how the sandbox is built, not the network. Seen: A35 test 2026-11-20; NU1900 in 129 logs. Untested: whether `unelevated` honors the key.
- **Source:** own scout; Codex-scouted `Loop23a`, `Loop23b` reports stand in for the Medium audit.

## Plan
- **After:**
  1. `docs/agents.md` top section "When Codex runs" (this item owns it; `Loop23c` and `Loop23d` only point to it): Codex writes or changes product code, tests, scripts, rework; Codex `reviewer` reviews Medium and High builds; read-only Codex scouts reading over about 5 files, test runs, inventories. **Plan partner (optional, never required):** during Plan the chat may send read-only Codex (`quick`) to fetch files, snippets and callers into a short report, and Codex `reviewer` (Sol) as an advisor on the plan draft (gaps, risks, a second shape), task suffix `-plan`; Claude decides, Approve is unchanged. **Long-run prompt:** on the 3rd feedback round on the same plan or lab, or 5 recorded decisions, or when the hook below fires, the chat asks YOU one question with buttons ("Hand the bulk to Codex?" / "Keep it here"). Nothing moves without your yes. On yes it keeps a `Decisions` list on the card and briefs Codex with it (labs: `terra` page, `quick` variants; Claude still serves and checks them). New `tools/codex-nudge.ps1` (UserPromptSubmit hook, one line in `.claude/settings.json`, info only, fail-open): after 10 of your messages in a chat with no Codex run for its item, it adds a note telling the chat to ask you; then silent for 10 more. Claude keeps user talk, plan, Approve, labs, anything needing ports, browser or screen, questions of about 5 files. Exceptions: docs-only text (said in the report); a few-line Haiku fix per house rules. In an item chat poteto-mode's build, delegate, swarm and arena-for-code steps mean "brief Codex". The one-line pointer in `AGENTS.md` is left to `Loop23d` (A39b holds that file in hand test, so overlap blocked it).
  2. New `tools/codex-use-check.ps1 -Task <ID-slug>`, run by `/review-task`, output under `## Check`. Medium and High only; WARN, exit 0, fail-open. Build run = role quick, terra, worker, director or backup, exit 0, task `<ID-slug>` or `-rN` (suffixes `-audit`, `-sN`, `-plan`, `-review` never count; no plan-help run is ever warned about). Review run = `reviewer`, task `…-review`. Subagent edit = Edit/Write whose path holds `/<ID-slug>/product/` in any session under the project slug. Not in `gate.ps1`.
  3. Network stays off. `codex-run.sh` gets opt-in `CODEX_NETWORK=1` (adds `-c sandbox_workspace_write.network_access=true`). Codex only adds the flag and shows it with a dry run; the item chat runs the one online probe itself after the build, and drops the option if it fails.
  4. Tidy `docs/agents.md`: name the two `reviewer`s apart, say why the wrapper overrides the sandbox, add the network paragraph, fix the `M9-` example id.
- **Expected time:** about 1 hour request to merge.
- **Must not change:** locked list (phase cards, status line, output style, ID rules, item card, STATUS and roadmap, Approve, `/merge-task`); `gate.ps1`, `docs/loop.md` (`Loop23c` owns its line); no block; roles and models; checks offline by default.
- **Scope questions:** none. Decided without you: network off by default, opt-in only.
- **Test plan:** replay `codex-use-check.ps1` read-only on past Medium and High items (predict by hand first); `codex-nudge.ps1 -SelfTest` on a fake transcript (9 messages silent, 10 nudges, 11 silent, 20 nudges again); `-SelfTest` fixtures (Low skips; build and review pass; none warns; scout-only run warns; subagent product edit warns; bad line or no transcripts exits 0); `CODEX_DRY=1 CODEX_NETWORK=1` shows the flag; `loop-lint.ps1`, `gate.ps1 -Task Loop23e-codex-use -Offline`. Not visible: no hand test.
- **Gates:** gate and Codex review.
- **Needs from you:** Approve. Optional: an online job you want Codex to do.

## Files
- `docs/agents.md`
- `.coord/tools/codex-run.sh`
- `tools/codex-use-check.ps1`
- `tools/codex-nudge.ps1`
- `.claude/settings.json` (one hook line)
- `.claude/skills/review-task/SKILL.md`

## Contracts
None (no product code).

## Approve
User, 2026-11-28: "approved"

## For Codex
Role: terra (`docs/agents.md`), because seven files, two new scripts with self-tests. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files; re-read before editing.
- Build exactly the Plan's "After" for the Files above; no drive-by changes. If the Findings are wrong, stop and report that.
- Scripts: PowerShell 7, `Set-StrictMode`, UTF-8, fail-open (exit 0), each with `-SelfTest` on fixtures and `-Root` for fixtures; WARN or info output only; ASCII output.
- `.claude/settings.json`: add one UserPromptSubmit hook line for `codex-nudge.ps1` beside the existing ones; change nothing else.
- Do not edit `docs/loop.md` (Loop23c owns its line) or the card. Keep `docs/agents.md` rules short; no new block anywhere.
- Offline checks only (no ports, servers, browser, network); do not run a network probe, the chat does that. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task Loop23e-codex-use -Offline`; also `tools/loop-lint.ps1` and both `-SelfTest`s. `CODEX_DRY=1 CODEX_NETWORK=1 .coord/tools/codex-run.sh quick Loop23e-codex-use <card>` must print the network flag. Never run AntiNotepad.
- Done means: the Plan's "After" items 1-4 plus the long-run prompt exist; tests listed in the Plan pass; gate passes.

Report `.coord/reports/Loop23e-codex-use.md`, short: 1 Summary; 2 Change list (`file:lines | what | Plan line`); 3 Behavior changes; 4 Out-of-scope files; 5 Plan deviations; 6 Checks run; 7 Hand checks for the user.

## Check
`/review-task`, 2026-11-28. Runs: terra build (46 s stop: card findings wrong, fixed; 218 s build), Codex `reviewer`, quick r1.
- **Gate:** PASS after r1 (build 0 warnings, SELFTEST PASS, scope 5 files within Files; lint warns only: card 7,250 B vs 4,096, `lessons.md`).
- **Selftests:** `codex-use-check.ps1` and `codex-nudge.ps1` pass; r1 adds a Windows-path case. Dry run shows the network flag only with `CODEX_NETWORK=1`. Prompt hook: 1.5 s worst case on a 44 MB transcript. Replay on A18, A19 (warn once) and A21 (silent) matched predictions (Codex report).
- **Codex review:** `VERDICT: rework`; its one major finding (Windows paths bypass the subagent-edit warning) is wrong: a real JSON-escaped path fires the warning (chat proof, 2026-11-28). Valid part (no selftest case) fixed in r1. Rest of its checklist passed; no scope or locked-rule change.
- **Network probes (Codex `quick`):** no flag: dead proxy 127.0.0.1:9; flag: HTTP 200; HTTPS fails (curl schannel `SEC_E_NO_CREDENTIALS`, .NET SSL error). Recorded in `docs/agents.md`.
- **Bounds check:** within plan; `AGENTS.md` and `docs/loop.md` left to Loop23d and Loop23c (overlap); plan-prompt hook and settings line as planned. Noticed: `approve.ps1` cap counts STATUS states (proposed to Loop Hub 5); the elevated sandbox is untested and may fix HTTPS.
- **Misses:** the card said `usage.tsv` is read only for time estimates (title-hint and roadmap read it), and the brief asked for an online probe under "offline only". Caught by Codex's stop; lesson: the brief's Done means must match its constraints.
Verdict: accepted.

## Hand test
None (not visible).
