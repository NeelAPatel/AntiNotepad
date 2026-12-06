# Loop30-merge-chat-guard-r3: close the three proven bypasses in the command parser

Rework round of `Loop30-merge-chat-guard` (`docs/loop.md`). Read the item card `.coord/tasks/Loop30-merge-chat-guard.md` first: its Plan, Files, Contracts and "For Codex" section still apply unless this file says otherwise. Work folder: this worktree. Never commit. Read `.coord/reports/Loop30-merge-chat-guard-r2.review.md` (the proof commands are there).

Tier: Medium (same as the card)
Role: terra, because three small fixes in one script plus selftest rows.

## Why this round
Codex review of r2: VERDICT rework, three proven majors in `tools/merge-guard.ps1` (an item chat slips through):
1. `echo ok & git push origin HEAD:dev` (single `&` separator), `... # user's merge` (apostrophe in a comment), and a push next to a multiline quoted string all exit 0 (the last two via `Unterminated quote`).
2. `git --no-optional-locks push origin HEAD:dev` and `git -C"<path>" merge ...` (attached value) exit 0.
3. `git merge --no-ff refs/heads/chore/<other-item>` exits 0 and escapes the item binding.

## Change to the plan
- Tokenizer: copy it into `merge-guard.ps1` and fix it there (do not touch `guard-bash.ps1`): split on a single `&`; a `#` that starts a word begins a comment to end of line; quotes may span lines.
- Git global options: consume value-free options (`--no-optional-locks`, `--no-pager`, `--paginate`, `-p`, `--bare`, `--no-replace-objects`, `--literal-pathspecs`, `--glob-pathspecs`, `--noglob-pathspecs`, `--icase-pathspecs`) and valued ones in both separate and attached forms (`-C`, `-c`, `--git-dir`, `--work-tree`, `--namespace`, `--exec-path`, `--super-prefix`, `--config-env`; attached `-C<path>`, `-c<k=v>`, `--git-dir=<p>`) before the subcommand.
- Normalize `refs/heads/` off merge, push and branch-delete refs before the item-branch pattern and the item binding.
- Parse failure: if the tokenizer throws and the raw command matches `\bgit\b.*\b(merge|push|branch)\b` and the chat is not a director, block with a message saying the command could not be parsed and to run it from the director chat. Every other error (unreadable transcript, bad JSON) still fails open and logs.
- Selftest rows for each proven case above (exit 2 for item chats, same-item and director controls still allowed).
- Proof: rerun `build/replay.py` (expect still 23 allowed of 40, no new false blocks), and the three proof commands from the review, before and after.

## Files
- `tools/merge-guard.ps1`
- `docs/claude-hooks.md` (only if the limits text needs the parse-failure rule)

## Done means
Offline checks only (`docs/agents.md`).
- The three review probes now exit 2 for an item chat; selftest passes; replay unchanged.
- Build 0 warnings, `SELFTEST PASS`, `pwsh -NoProfile -File tools/gate.ps1 -Task Loop30-merge-chat-guard-r3 -Offline` passes.
- Remove `build/Loop30-merge-chat-guard-review` if you can; if not, say so.

Report: `.coord/reports/Loop30-merge-chat-guard-r3.md`, in the card's report format.
