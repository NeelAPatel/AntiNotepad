# Loop44a-directors-table-r3 report

Status: implemented and checked. No commit made.

## Changes

- Numbered director roles now match only when the title has a space, digits and a word boundary after the role. `PStack Manager` remains an unnumbered name match. Retired-director refusals include the item ID when known, or `<ID-slug>` otherwise.
- When the guard uses the committed list, allowed guarded actions and applicable merge prompts emit one stdout `systemMessage` JSON object. Blocks include the fallback warning in their stderr reason. Unguarded prompts and commands stay silent.
- `/merge-task` READY output continues when neither list copy is readable. It warns that the list cannot be read and marks the card's director title and session link unverified.
- The loop map points readers to `.coord/directors.json`; hook documentation describes fallback warning output.

## Root cause

The shared title matcher made the number optional for every role, so a title such as `Master list review` matched a numbered role without containing a director number. The list reader wrote its degraded-mode warning to stderr, which the hook host did not show. READY assumed a readable list and let that exception suppress the entire block. The loop map retained old hardcoded titles.

## Upstream

`.coord/directors.json` in the primary checkout remains the authoritative working list. Its committed copy remains the guard's recovery source. The shared reader now returns degraded state without printing; the guard decides whether the warning belongs in a system message or a block reason.

## Downstream

The merge guard and READY preflight share the stricter title matcher. Preflight preserves the card's director text only as explicitly unverified when neither list can be read. The hook docs and loop map now describe or point to the list instead of supplying stale titles.

## Checked

- `pwsh -NoProfile -File tools/loop-common.selftest.ps1` — pass, including healthy and degraded title matching and the unnumbered role.
- `pwsh -NoProfile -File tools/merge-guard.ps1 -SelfTest` — pass, including child-process stdout JSON, blocked stderr warning, ordinary refusal for bare role titles in both list states, and silence for unguarded requests.
- `pwsh -NoProfile -File tools/merge-preflight.ps1 -SelfTest` — pass, including READY with both list copies unavailable.
- `pwsh -NoProfile -File tools/start-card.ps1 -SelfTest` — pass.
- `pwsh -NoProfile -File tools/loop-lint.ps1` — pass. It reported the existing lessons and task-card size-budget warnings.
- `git diff --check` — pass.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop44a-directors-table-r3 -Offline` — final run passed; see `Loop44a-directors-table-r3.gate.md`. Build and app selftest passed; the gate reported that NuGet audit was disabled for offline mode. One intermediate rerun failed the unrelated `contract visual-rail: exit fade missing or invalid` selftest; the next run passed.

The preflight fixture emitted Git's LF-to-CRLF working-copy notices; the fixture and selftest passed.

## Not checked

- A live Claude Code hook-host run with a real session transcript was not performed; the guard contract was checked in child processes with fake transcripts.
- No interactive or installed AntiNotepad copy was launched.
