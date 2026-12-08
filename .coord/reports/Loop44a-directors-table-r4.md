# Loop44a-directors-table-r4 report

Status: implemented and checked. No commit made.

## Changes

- `Get-Reason` now catches failures while reading an item card or selecting/formatting its director after deciding to block. A directory or unreadable card returns the generic refusal instead of reaching the outer fail-open catch. Retired-director refusal formatting has the same local fallback.
- The merge-guard selftest runs child processes for both a directory at `.coord/tasks/A2-test.md` and a card held with an exclusive file lock. Both assert exit 2 and the generic refusal.
- `Get-ReadyDirector` now resolves a stale numbered card director to that role's current title and drops its session ID. Prefix ownership applies only when the card names no listed role; the loop-common selftest covers stale Loop Hub 6 on an A item.
- Fixed the parse-failure branch indentation in `merge-guard.ps1`.

## Root cause

The guard had already identified a non-director action as blocked, then read the task card to choose refusal wording. A directory or locked file made `ReadAllText` throw; the outer catch logged the error and exited 0, allowing the guarded step. Separately, READY only retained a card director when its number was current, so a retired role fell through to the item-prefix owner.

## Upstream

The guard uses the transcript title, typed item and shared `.coord/directors.json` list to decide whether the chat may act. For a non-director, card access and director selection now run inside a local catch once refusal is required.

## Downstream

Merge-guard refusals now remain blocks when card lookup fails. READY uses the current title for a card's listed role and omits its retired session link; an unlisted role still falls back to the item-prefix owner.

## Checked

- `pwsh -NoProfile -File tools/merge-guard.ps1 -SelfTest` — pass, including child-process directory-card and exclusive-lock cases.
- `pwsh -NoProfile -File tools/loop-common.selftest.ps1` — pass, including the stale-role/current-title case.
- `pwsh -NoProfile -File tools/merge-preflight.ps1 -SelfTest` — pass. Git printed expected LF-to-CRLF working-copy notices for the temporary fixture card.
- `pwsh -NoProfile -File tools/start-card.ps1 -SelfTest` — pass.
- `pwsh -NoProfile -File tools/loop-lint.ps1` — pass; it reports the existing lessons and task-card size-budget warnings.
- `git diff --check` — pass.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop44a-directors-table-r4 -Offline` — pass, including build, executable selftest, source checks and lint. Offline mode disabled NuGet audit for this build.

## Not checked

- A live Claude hook-host run and an actual Git push were not performed; the guard cases ran against child processes with fixture transcripts and no push command execution.
- AntiNotepad was not launched, as instructed.
