# Loop23h-approve-cap-by-activity report

Implemented shared activity counting and branch validation. Active states and fresh unfinished Codex logs count toward the user-owned cap; six waiting items warn. Umbrellas and the task being approved are excluded. The existing default and explicit `-Cap` parameter remain unchanged.

- `tools/loop-common.selftest.ps1`: PASS, including state counts, task and umbrella exclusions, log/ledger freshness, prefix validation, and hook warnings.
- `tools/merge-preflight.ps1 -SelfTest`: PASS.
- Offline gate: FAIL only on scope: 11 files already present in `dev...HEAD` from the umbrella branch are outside this child card. Build, product selftest, seam, tokens, contract, format, loop-lint and size pass. See the gate report for details and budget warnings.
- Real `approve.ps1 -DryRun`: refused `run from the main checkout` before counting, as expected when invoked from this item worktree. The director must run the updated script from the main checkout after integration; the real STATUS count is not verified by this run.
- `git diff --check`: PASS. No STATUS or card edits; no commits or branch changes.
