# Loop23b-hook-lint-audit (research, 2026-11-27, report only)

Method: 4 read-only Codex scouts (`.coord/logs/Loop23b-hook-audit-s1..s4.quick.last.md`, static reads; none ran a script). I re-checked their key claims against files and ran `tools/loop-lint.ps1` (read-only) and read the hook logs `build/guard.log`, `build/poteto-gate.log`, `.coord/logs/worktree-check.log`, `.coord/logs/usage.tsv`. Where a scout was wrong I say so.

## 1. Summary
1. The loop has about 30 checks; only **gate, merge-preflight, approve, loop-lint and the poteto gate** really stop anything. Every hook script in `tools/` is advisory and fails open (exit 0 on error).
2. The branch-prefix list `feat|fix|refactor|docs|chore` is hard-coded in 5 scripts (`approve.ps1:6`, `merge-preflight.ps1:13`, `files-overlap.ps1:19`, `worktree-check.ps1:22`, `catch-up.ps1:22`), while `AGENTS.md` says `prefix/ID-slug` with A/Loop/D/T/L and live branches include `loop/loop-hub` and `D/D5-public-prep` (`git branch -a`). This is the most rigid and most stale item.
3. The Bash guard is in `log` mode (`tools/guard.mode`) and 74 of its 210 log lines are `guard-error ALLOW` (parser gave up); 44 lines are would-be BLOCKs, many from heredoc text or director merges (`build/guard.log`). Not ready to block.
4. `docs/playbook.md` says the poteto gate is "log-only until you say block"; the user-level hook runs it **without** `-LogOnly` (`~/.claude/settings.json` Brief and Stop), so it blocks. 1190 log lines, 40 clean first-turn passes, 6 blocks (`build/poteto-gate.log`).
5. Nothing checks the habits the user complains about most: Codex use, status liveness, repeat UI defects, Computer Use and Fable choice (`user-complaints-scan-2026-11-27.md` "Top 5 themes"). Add only WARN or text rules for those.

## 2. Inventory
Levels: B = BLOCK, W = WARN, L = LOG-only, I = informational context. "Works" means source read plus paths exist unless "ran" is stated.

| Check | Where | Trigger | Now | Works? (evidence) | Stale or duplicate? | Proposed |
|---|---|---|---|---|---|---|
| Bash guard | `tools/guard-bash.ps1`, `.claude/settings.json:18-29`, `tools/guard.mode`=`log` | PreToolUse Bash, needs `ANTINOTEPAD_LOOP=1` (set in `~/.claude/settings.json` env) | L (rules are B) | Logging works: 210 lines. 74 `guard-error`, 92 `unknown context` (fail open, `guard-bash.ps1:223-225`) | Installed-copy regex matches words inside heredocs (`guard-bash.ps1:79`); merge rule hits director merges in main checkout | Keep installed-copy and push-to-main as B only when the command is a plain git or app call; rest W |
| Poteto Brief | `~/.claude/settings.json` PreToolUse `start_session`, `tools/poteto-gate.ps1` | director starts a chat | **B** (no `-LogOnly`) | Log shows `bad-brief` 5, `missing-row` 2, 669 `unrelated` | Playbook line says log-only (stale text). Matches only prompts containing "You are the item chat" (`poteto-gate.ps1:36`) | W (exit 0 with message) except missing STATUS row = W |
| Poteto Stop | same, Stop hook | every Stop | **B** once (first turn) | 40 `first-turn-pass`; 415 `past-first-turn` runs of the hook are wasted work | Exact `Task:\n/pstack:poteto-mode` shape only (`poteto-gate.ps1` Stop branch) | W; widen to tree sub-chats (Loop23d) |
| Orca hook | `~/.claude/settings.json` 17 events, `orca-agent-hook.exe` | every event | I | Exe not inspected (scout s1) | Same command on every event; cost per tool call | Leave; not ours |
| plan-progress plugin | `~/.claude/plugins/cache/zycck-mods/plan-progress` | tool.call | B once on 4th edit without plan | Seen live in this session's prompt rules | Not loop-owned | Leave |
| TokenEconomizer | plugin cache `hooks/hooks.json` | 6 events | L/prune proposals | Enabled, trial since 2026-10-30 (memory) | n/a | Leave |
| env-vault, filetree | plugin cache | n/a | disabled | s1: disabled in settings | Dead weight | Remove from cache if unused |
| pstack hooks | not found in cache by scout | n/a | none | s1: no hooks manifest found | Enforcement is skill text only | n/a |
| `loop-card.ps1` | UserPromptSubmit | each prompt | W (cap 3 note) | Output seen in this chat ("In flight per STATUS") | Counts umbrella and test rows toward cap (`loop-reflection` 2.) | Keep W |
| `title-hint.ps1` | UserPromptSubmit | each prompt | W | Output seen in this chat; prints `WARN: real title differs` | Empty catch hides errors (`title-hint.ps1:195-216`); title rule only covers item chats | Keep W; log errors |
| `start-card.ps1` | SessionStart startup/resume/compact | session | I | Output seen at start of this chat (about 300 B) | New in v5.5.0; points to loop-sessions.md (exists) | Keep |
| `worktree-check.ps1` | SessionStart startup | session | L (writes log) | 5 log lines, all one stale worktree | Prefix list stale (line 22) | W, accept `loop/` `D/` prefixes |
| `director-notes.ps1` | SessionStart compact | after compaction | I | Picks newest file when `ANTINOTEPAD_DIRECTOR` unset (`director-notes.ps1:20-21`); notes dir has loop-hub-4/5, master-7/8, roadmap-hub-1/2 | Wrong-notes bug (`loop-reflection` Section 1, 10 of 10) | Fix match (proposal 3) |
| `session-where.ps1` | SessionStart startup/resume | session | I | Prints 0-4 lines; empty if no card | Overlaps start-card and title-hint | Merge into start-card or keep silent |
| `status-line.ps1` | statusLine | each render | I | s3 static read | Calls an optional global script (unverified) | Keep |
| `.claude/settings.json` ask rules | `permissions.ask` | Edit loop.md, AGENTS.md | W (prompt) | Present | STATUS and lessons not covered although playbook says they ask | Fix playbook text, not the rule |
| `gate.ps1` steps: build (warnings fail), selftest, platform seam, design tokens, design contract, scope vs `## Files`, format on changed lines, loop-lint, size ratchet 600/25, umbrella survival, cleanup | `tools/gate.ps1:260-634` | manual or `-Ci` | B on FAIL; format and size W | s2 static; I ran only loop-lint | CI manual only (`.github/workflows/gate.yml`). Size ratchet duplicates `size-exceptions.tsv` idea | Keep; scope step W when card has no Files (Low tier) |
| `loop-lint.ps1` + allow file | `tools/loop-lint.ps1`, `loop-lint.allow` | inside gate on loop-file change | B (budgets W) | **Ran: PASS 62 files**, 1 WARN `.coord/lessons.md` 12,655 B vs 3,072 budget | `stale-version` regex only knows v1/v2 (line 50); `feat-only` rule (line 51) contradicts prefix scheme. s3's "malformed regex" claim is **wrong** (lint ran) | Update rules; budget stays W |
| `merge-preflight.ps1` | `tools/merge-preflight.ps1:152-223` | `/merge-task` | B (`-SkipBuilds` bypass) | s4 static; `-SelfTest` writes temp repo, not run | Prefix list stale (13); `## Go` alias kept | Keep B (gate head, card sections); prefixes widen |
| `approve.ps1` | `tools/approve.ps1:6,28-69` | Approve | B (`-DryRun` exists, `-Cap`) | s4 static | ValidateSet prefixes: cannot create `loop/` or `D/` branches | Widen; cap stays W unless user says |
| `files-overlap.ps1` | `tools/files-overlap.ps1`, called by approve | Approve | B on shared non-hot file | static | Header says Loop v3.1; prefixes stale | Make W |
| `catch-up.ps1` | `tools/catch-up.ps1:2,22-23` | manual | B (rebase, `-Push`) | static; not run (mutates) | Header "Loop v5.3.0" (line 2) | Update text, widen prefixes |
| `scan-delta.ps1` | `tools/scan-delta.ps1` | Findings | read-only report | static | none | Keep |
| `survival.py` / `.coord/tools/a35-survival.py` | tools, .coord/tools | gate `-Umbrella` / manual | B on missing lines | static | A35 copy is an item-specific variant with default base `docs/A35-ux-pass` (unverified) | Remove the A35 copy after the umbrella ships |
| `umbrella-mock.ps1` | `tools/umbrella-mock.ps1` | manual test fixture | n/a | s4 could not verify | Used for Loop21 mock run only | Keep, label as test |
| `codex-run.sh` | `.coord/tools/codex-run.sh` | explicit | B on bad role/sandbox | `CODEX_DRY=1` ran fine for 4 scouts; ledger `usage.tsv` 421 runs (terra 159, worker 82, quick 67, director 65, reviewer 41, backup 7) | Example task id `M9-...` (line 9). No check that a build used Codex | Add W (proposal 2) |
| Roadmap data and server | `tools/roadmap-data.ps1`, `roadmap-serve.ps1` | `/roadmap`, loop-card | W on bad rows, partial output | `-Check` mode exists (not run) | Skips malformed rows quietly | W at "row missing" (proposal 5) |
| Skills text gates | `.claude/skills/*` | typed slash | text | files exist | `merge-task/SKILL.md:65` still names Master 4, Loop Hub 2, Roadmap Hub 1 | Update names |
| Agent frontmatter | `.claude/agents/*.md` | role pick | tool limits | s1: model aliases not verified | `next-task/SKILL.md:41` says "Sonnet medium" | Check at pstack update |
| CI | `.github/workflows/gate.yml`, `release.yml` | manual / tag | B | static | gate.yml manual only | Out of scope (Loop23f) |

## 3. Proposed checks (ranked)
| # | Check | Cost | Evidence | Tier | Level |
|---|---|---|---|---|---|
| 1 | One shared branch-prefix rule: accept any `<word>/<ID-slug>` where the word is a lowercase prefix; stop validating prefix lists in 5 scripts | one regex change in 5 files | Prefix lists above vs `git branch -a` (`loop/`, `D/`) | Low | fix, B stays where it was |
| 2 | Codex-use WARN: at Check (`/review-task`) or gate, warn when a Medium/High card has no `usage.tsv` row for its ID-slug | 15 lines in `gate.ps1` or `review-task` | "Codex use is a mess" (umbrella Request); `loop-reflection` 2. | Medium | W |
| 3 | Fix `director-notes.ps1` match plus 40-line notes rule | 3 lines + 1 text rule | 10 of 10 compactions wrong (`loop-reflection` 4. proposal 1) | Low | I/W |
| 4 | Card-section check before the last report (reuse `merge-preflight.ps1` card parser as `-Check`) | small wrapper | 8+ misses of missing Check/Hand test at Merge (`loop-reflection` 1.) | Low | W |
| 5 | STATUS row at dispatch: poteto Brief gate already checks it (`missing-row`); widen to sub-chats and make W | existing code | A35 invisible 13 h (`loop-reflection` 1.) | Low | W |
| 6 | Text rules (no script) for Computer Use go-ahead, Fable user-only and need-to-know crosstalk, put in `AGENTS.md` | 3 lines | memory-only today (`user-complaints-scan` rows Computer Use, Fable, crosstalk) | Low | text |
| 7 | UI-fix proof WARN: a visible-change card needs a `## Hand test` plan line naming the exact defect list before Build; no script | text in `docs/loop.md` | ~60 repeat "still broken" (`user-complaints-scan` Table row 1) | Medium | text then W |
| 8 | Hook error log: one shared `Write-HookError` appending to `build/hook-errors.log` in the empty catches | 10 lines | silent catches in 8 hooks; 74 guard-errors | Low | L |

## 4. Remove or relax
- Make `guard.mode` a per-rule setting: installed copy, push to `main` and `git merge` outside the director's checkout are the only BLOCK candidates; "rebase main dev" and "switch to main in worktree" go to WARN (`guard-bash.ps1:96-104`).
- Drop the `feat-only` lint rule (`loop-lint.ps1:51`) and rewrite `stale-version` to compare against `docs/loop.md` "Loop version".
- Remove `.coord/tools/a35-survival.py` once A35 is closed; keep `tools/survival.py`.
- Replace the poteto Stop hook's work on past-first-turn calls (415 log lines) with a quick exit before JSON parsing.
- `loop-card` cap count: ignore umbrella and test rows (`loop-reflection` 2.).
- Stale text: `docs/playbook.md:4,22-24` (Master 4, Loop Hub 2), playbook "log-only until you say block" for the poteto gate, `catch-up.ps1:2`, `files-overlap.ps1` header, `codex-run.sh:9` example.
- Unused plugins in the cache (env-vault, filetree) if disabled for good.
- `.coord/lessons.md` is 12,655 B against a 3,072 B budget (loop-lint WARN every run): archive or raise the budget.

## 5. Unverified
- No hook was fed real input; "works" is source plus logs only. `-SelfTest` of poteto-gate, guard-bash, merge-preflight and survival write temp files, so I did not run them.
- Orca hook binary, plugin event compatibility, pstack hook manifest (scout found none in the cache tree).
- Whether the 26 `merge` BLOCK lines in `build/guard.log` were false positives or real worktree merges (log lines are cut at 200 chars).
- `umbrella-mock.ps1` internals; model aliases in `.claude/agents/*.md`; `.coord/tools/a35-survival.py` default base ref.
- Model of the scouts: all four ran `quick` (gpt-6-luna medium), read-only; reports are long and partly guessed (see the two scout errors above).
