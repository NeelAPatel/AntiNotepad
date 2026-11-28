# User complaints scan (2026-11-27)

## Summary
- Scanned 188 chat transcripts that hold user-typed text (about 2,230 messages, newest back to 2026-10-17). Codex scouts (read-only, 5 batches, `.coord/logs/Loop-scan-b0..b4.quick.last.md`) flagged about 270 complaint-type messages; I grouped them. Counts are approximate (scouts clipped long messages at 500 chars and skipped some).
- Biggest group by far: UI/motion defects in hand tests (about 110 flags, about 40% of all), mostly "still not fixed" repeats in the same chat.
- Second: status and tracker visibility ("is it done", "I don't see it on the roadmap") and confusing/overloaded explanations (about 35 each).
- Process rules the user keeps restating: one chat per item (no sprawl), need-to-know updates, Codex use, git hygiene, no Computer Use without go.
- Most rules exist as text; only git, installed-copy, merged-title and worktree rules are enforced by hooks (`tools/guard-bash.ps1`, `title-hint.ps1`, `worktree-check.ps1`).

## Table (counts approximate; chat = first 8 chars of the transcript file name, `.jsonl`)
| Theme | Complaint | Times | Example quote (chat) | Rule? | Enforced? |
|---|---|---|---|---|---|
| UI fix not done / repeated ("still") | Same defect reported again after a "fix": shadows, corners, selection, scroll, hover | ~60 | "still no shadow, messed up corners." (771b8d28) | partly: lab-first in AGENTS.md; carry-forward memory | no |
| Motion and animation feel | Snapping states, scroll momentum, page-swipe jarring, hover not animated | ~25 | "the states between active and dim isn't animated." (e2131ece) | partly: D2 research, motion tokens | no |
| Icon consistency and weight | Different glyph per control, faux-bold, wrong glyph (`||`) | ~10 | "iconography MUST be the same across the board" (248978e9) | memory: lab carry-forward habits | no |
| Fixes break other things | Adjusting one thing regresses another unseen | ~6 | "adjusting something breaks something else" (f7ba96c9) | partly: --selftest checks | partly |
| Reply too complex / hard to read | Wants structure, one sentence, visuals, no jargon | ~30 | "we're grossly over complicating this. Answer in one sentence" (c52753e0) | yes: output style, status card | no |
| Bare IDs / unexplained numbers | A## means nothing to the user | ~5 | "Blindly calling something A## is not useful." (c52753e0) | yes: AGENTS.md ID-slug | no (text only) |
| Status not visible or stale | "Is it done?", tracker/roadmap missing items, mixed statuses | ~35 | "I dont see p0 or anythign else on the tracker artifact." (6af88c24) | yes: STATUS.md, `/roadmap` | partly: title-hint, status-line hooks |
| Progress assumed, not shown | Chat says running with no evidence | ~8 | "ASK the chat to forcefully check on the progress" (65fb2031) | yes: memory progress-needs-evidence | no |
| Slow turnaround | "why has it taken so long" | ~5 | "No project should take THIS long" (65fb2031) | no | no |
| Chat sprawl / sub-chats | Chats spawning parallel chats | ~8 | "Subchats of Master chat still keep wanting to invoke a subchat" (c5840859) | yes: AGENTS.md one chat per item | no |
| Director does item work | Top-level should delegate, ask routing first | ~3 | "You shouldn't be handling tasks yourself" (83daf3d4) | yes: memory directors-ask-before-doing | no |
| Need-to-know crosstalk | Too many updates to other chats | ~3 | "crosstalk should be on a need to know basis." (3516b645) | memory only | no |
| Chat titles / [Merged] prefix | Prefix forgotten after merge or Codex run | ~4 | "You keep forgetting about htis" (84337b7b) | yes: docs/loop.md | yes: title-hint hook |
| Archive/delete chats | Archived chat vanished; wants it visible | ~4 | "Unarchive it ... i still want to see it" (07ab7993) | memory only | no |
| Codex usage and Findings | Findings should use Codex; Codex not monitored; Codex banned then back | ~8 | "why doesnt findings use codex?" (26ede1c0) | yes: AGENTS.md, docs/agents.md | no |
| Token and usage cost | Level 4 chats burn usage; wasted runs | ~10 | "far too many tokens across the three tasks" (c5840859) | partly: memory TokenEconomizer | no |
| Model choice | Fable off limits; Sonnet default expectation | ~3 | "Fable is off the table." (c1941485) | memory fable-user-only | no |
| Git hygiene | Per-feature commits, no bulk, no merge without go, no dev commits, tidy history, delete old branches | ~18 | "no more commits and merges onto dev without permission." (6f29204c) | yes: AGENTS.md, memory | yes: guard-bash (branch moves) |
| Computer Use without go | Desktop control only on explicit go | ~3 | "Computer Use will not be allowed ... until my explicit go ahead." (e6eeae28) | memory only | no |
| Installed copy / dev launch | Dev build must reflect current worktree; never touch installed copy | ~3 | "launch antinotepad ... whatever version exists on the current ... worktree" (ff7527a9) | yes: playbook, AGENTS.md | yes: guard-bash (`--quit`) |
| Testing hand-off | Sonnet must route through user before returning; too many open builds | ~4 | "Before sonnet returns to you, it must go through me for testing" (f7ba96c9) | partly: hand test phase | no |
| Scope creep / read-only | Out-of-scope work, features not wanted | ~15 | "Part c ... is OUT OF SCOPE tonight." (2f45f362) | partly: Plan/Approve step | no |
| Handover and compaction | Wants reliable handover; compact prompts; lost notes | ~4 | "i want a reliable /handover-orchestrator" (091e3ea5) | partly: memory | partly: director-notes hook |
| Overwhelm / lost | User confused by loop, "I'm overwhelmed", "very lost" | ~6 | "I'm overwhelmed ... I want a step by step list" (6aa4365f) | partly: docs/playbook.md | no |
| Visual quality of overviews | Wants rich diagrams showing chats, models, steps | ~6 | "that visual isn't good enough, i want one of those rich visuals." (c1941485) | no | no |
| Skill/command formatting | Skill names not shown as code | ~2 | "formatted the text that are explicitly skills" (6aa4365f) | yes: pstack house rules | no |
| Tooling limits | Cannot grant full access; screenshots blurry or full-screen | ~5 | "You capture the full screen ... output resolution really low" (ff7527a9) | memory computer-use tips | no |

## Confirmed from memory notes
- Chat sprawl, Computer Use, Fable, git hygiene, status, ID-slug, installed copy: all seen again in the transcripts above (dates 2026-10-25 to 2026-11-21). Memory notes match.
- Corrected: "Claude usage running out" shows as token-cost complaints (26ede1c0, c5840859, 8882c383), not as a run cap.
- Not found in user-typed text: a complaint about `--quit` itself (only a pre-build quit mention in 2f45f362). That rule came from an incident, not a typed complaint.

## Complaints with no rule yet
- Slow turnaround ("why has it taken so long", 65fb2031, 19ad9da2): no target time or alert.
- Rich overview visuals for loop explanations (c1941485, 65fb2031, 0098170f): no standard diagram.
- Regression on UI changes ("adjusting something breaks something else", f7ba96c9): no visual regression check.
- Settings changes silently changing the app icon (470b253b): reinforcement promised ("build reinforcements"), not found in the rules.
- Overwhelm: no "one next step only" mode in replies when the user says lost (416e6133, 6aa4365f).

## Top 5 themes with no enforcement
1. Repeated UI "still broken" after claimed fixes (no check proves the fix before hand test).
2. Motion/icon consistency across controls (text rules only).
3. Status staleness and "is it done" (hooks help titles, not liveness of Codex runs).
4. Chat sprawl and need-to-know crosstalk (rules, no guard).
5. Computer Use and Fable choice (memory only).

## Method notes and limits
- Only messages with origin "human" counted; system reminders, cross-session blocks and compaction summaries removed (extractor in scratchpad, not in repo).
- Scout reports: `.coord/logs/Loop-scan-b0.quick.last.md` to `b4`. Ledger rows were added to `.coord/logs/usage.tsv` by `codex-run.sh`.
- Chats beyond the first 70 by recency are included (all 260 files scanned); the oldest chats are from 2026-10-17.
