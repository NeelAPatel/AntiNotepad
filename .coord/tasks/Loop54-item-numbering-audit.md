# Loop54-item-numbering-audit: findings for Loop54-item-numbering

Card: .coord/tasks/Loop54-item-numbering.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Role: quick (Terra medium), read-only. Reason: bulk search over about 5 files; step-up after an incomplete Terra low run. You run in the main checkout on `dev`
(no item branch exists before Approve): never switch, merge, commit or write any files. Read-only git is allowed.
Never launch or kill AntiNotepad. Read `AGENTS.md`, then the card (its Request and Open points are what the user asked for).

## Goal
The repo tracks item numbers across eras: it hands out the next number per prefix, refuses repeats and malformed
names, restarts counters for a new era, and follows the user's round scheme (`rX`, `rX.Y`, `rX.Y.Z`).
Prefixes from now on: `A`, `D`, `T`, `Loop`. `L` takes no new numbers; old `L` names stay.

## Run 1 was incomplete
The first run stopped after 1 minute with all three steps unfinished. Finish all three. For counts, use an inline
read-only command (PowerShell or Python one-liner, output to the console only) over the sources; do not count by eye.
If something cannot be established, say which source is missing.

## Answer from raw sources
Start from cards in `.coord/tasks/`, `.coord/STATUS.md`, `.coord/pending.md`, `.coord/status-archive.md`, branch names,
tags and `git log --all`. Do not start from earlier proposals.

1. **Inventory:** per prefix and era, the highest number used, every repeated number (with both slugs), every gap, and
   every name shape in use (`-rN`, `-rN-review`, `-bN`, parts like `Loop44b-2`, step letters, anything else) with a count.
2. **Era boundary:** the exact rows, commits or tags where Era 1 starts, and what is ambiguous.
3. **Callers:** every script, hook, skill, template and doc that parses or builds an item name, with file:line and the
   pattern it uses. Include `tools/loop-common.ps1`, `tools/merge-guard.ps1` and what reads `.coord/directors.json`.
4. **Stored or computed:** compare (a) a stored counter in `.coord/directors.json`, the user's lead, with (b) computing the
   next number from the sources above. Try both on the real history with read-only commands (nothing written to disk),
   against these reported mistakes: A61 renumbered to A41, A81 renumbered to A45, A60 skipping a free A45. Say what
   breaks each (parallel chats, stale worktrees, renumbering). Recommend one from what you observed; leave pure
   preference choices to the user.
5. **Proof:** the offline check that would show the result is right using real repo history, not an author's say-so.
6. **Recommendation:** the smallest change, the files it touches, the round-name grammar, and open questions that only
   the user can answer.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Inventory of every item name and era boundary (questions 1, 2) | counts per prefix and era, with sources |
| 1 | A | 2 | terra:medium | Code and docs that read item names (question 3) | each caller has a file:line |
| 1 | A | 3 | terra:medium | Compare designs, proof and smallest change (questions 4-6) | one recommendation and a READY line |

## Final message: the report
Your final message is the report; never write it to a file. Sections 1-6 above, short, each claim with its evidence.
End with `READY: yes` or `READY: no - <what is missing>`.
