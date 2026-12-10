# Loop46-reply-format-lock: lock in the reply format as one source of truth

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · docs-text
State: accepted
Branch: `docs/Loop46-reply-format-lock` (created at Approve)
Overrides: user picks 2026-12-09 (gallery section 20-21), chat-size notice 200k (lean plan answer 8).
Director: Loop Hub 8 local_bbeeb7d1-c673-4074-82ea-dfeb2de1c2be

## Children
None.

## Request
User, 2026-12-09: "Lock in response formatting changes" (commit to dev). Picks: Codex status A2 now (A3 board page later), W2, F3, B3, P4, Ap2, H2; checklists and nested checklists by default, tables only to compare; "Yes, fold them in"; no usage or chat-size lines in replies; chat-size notice 200k.

Source of truth for every rule: `.coord/research/small-edits-job-2026-12-08.md` item 4 (frame, P4 bar with one strike span and ⏭, headings, B3, Ap2, F3, READY, no usage lines) and `.coord/research/chat-output-templates-2026-12-08.md` sections 15, 20, 21 and "Clashes found" (settle A-D, F-K, M-Q; L not adopted; E belongs to a later script item).

- **Change:** rewrite `.claude/output-styles/antinotepad.md` as the single place for the reply frame. `docs/loop.md`, `docs/loop-sessions.md`, and the `merge-task`, `review-task`, `next-task` skills link to it instead of restating the status card. Memory is outside the repo: leave it.
- **Not in this item:** lean-plan template text (Ticket block, Run table, stopgap rules into `docs/loop.md`), retiring the old guidebook header, and any script, hook or Codex file (usage lines in `codex-feed.ps1`, `chat-guard.ps1`, `settings.json`). Note them in the Plan as the next items; do not do them.
- **Never:** change a rule unrelated to reply format; edit scripts; start a chat or a Codex run; commit untracked research files.
- **You will see:** one reply-format file; the other docs point to it; the example in it matches your picks.
- **Done when:** the old status-card wording exists in one place; the gate passes; one tidy commit on the item branch; the user reads an example reply and says it works.

## Findings
Why: the status-card rule is stated in 6 places that disagree (clashes A, B, D, K, P, Q in the research file).
- **Now** (evidence, read 2026-12-09):
  - Line shape differs: `docs/loop.md` 38 vs `docs/loop-sessions.md` 7-21 (Status card block, with `✓ ● ○` strip) vs the style file's example.
  - "Every reply opens with the status card": `merge-task` 30, `review-task` 22, `next-task` 23, 76, 85; style file says one line by default.
  - `merge-task` 68 asks for the merge hash; the style file bans hashes. `next-task/phases.md` 58-61 and `docs/glossary.md` 23 repeat the card.
  - Style file has no Risk column, no phase bar, glosses every reply.
- Not in scope, still live: chat-guard prints a size line at 160k (`tools/chat-guard.ps1` 98, `docs/claude-hooks.md` 61-74, `docs/playbook.md` 54), `codex-feed.ps1` usage line.
- Tier Medium (shared rules text); no Codex audit needed, text only.

## Plan
**After:** `.claude/output-styles/antinotepad.md` is the only place that defines the reply frame; everything else links.
- Style file holds: frame slots in order; P4 bar (phase list is NOT copied: it reads `docs/loop.md` "Phases"); headings rule; checklists by default, tables only to compare; Your call B3 (Risk, My pick, verified/guess, Approve or Change, labels = "If you say"); Ap2 Approve block; F3 finished run; READY (sentence + plain code block, no decision); no hash after merge; no usage or chat-size lines (reset times stay at a limit stop); gloss once per chat; one-idea answer = status line + prose; raw output gets a plain sentence above; marks ✓ ✗ results, 🟢🟡🔴 risk/undo only; one example matching the picks.
- `docs/loop.md` Status card section becomes 2 lines linking the style. `docs/loop-sessions.md` Status card block is removed, leaving a link. Skills: "every reply opens with the status card" becomes "reply frame: style file"; `merge-task` step 9 drops the hash; `next-task` Approve points to the Ap2 block; `phases.md` and `glossary.md` link.
- Settled clashes: A B C D F G H I J K M N O P Q. L not adopted. E and all scripts: next items (model-rules, usage-line scripts, 200k guard, lean-plan text).
**Test plan:** gate; `rg` shows the old card wording only in the style file; links resolve; user reads one example reply.
**Gate catches:** loop-lint size budgets (loop.md 8 KB, cards 4 KB).

## Files
- `.claude/output-styles/antinotepad.md`
- `docs/loop.md`
- `docs/loop-sessions.md`
- `docs/glossary.md`
- `.claude/skills/merge-task/SKILL.md`
- `.claude/skills/review-task/SKILL.md`
- `.claude/skills/next-task/SKILL.md`
- `.claude/skills/next-task/phases.md`
- `.claude/skills/scan-backlog/SKILL.md`
- `.coord/tasks/Loop46-reply-format-lock.md`
One link line added to scan-backlog. No scripts, memory or research files.

## Contracts
No bug fixed; no CONTRACTS row.

## Approve
2026-12-09: "Approve"

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | Rewrite style file | one frame, one example |
| 1 | A | 2 | main | Link docs and skills | old card text only in style file |
| 1 | A | 3 | main | Gate, one commit | gate passes |
| 1 | A | 4 | user | Read example reply | user says it works |

## For Codex
No Codex run. Item chat edits the text itself and says so in the report.

## Check
- Verdict: accepted.
Gate PASS 2026-12-09; Terra medium review accepted in round 4 (rounds 1-3 rework, fixed) (Scope 9 files, LoopLint); old card wording only in the style file; text only, no Codex.

## Hand test
2026-12-09: "Works"
