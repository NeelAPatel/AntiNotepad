# Loop44a-directors-table-r2 report

Status: complete for the approved Files and checks. No commit; no installed app launch.

## Changes

- Added `.coord/directors.json` as the shared source for director roles, current titles and prefix ownership. Roadmap Hub and PStack Manager own no prefixes.
- Made the list reader take a fixture root, prefer the primary checkout's working copy, recover from the committed copy with a warning, and refuse when neither copy is readable.
- Updated merge guard behavior for retired and higher-numbered directors, unparseable Git commands, embedded `/merge-task` mentions, and prompts that begin with the command.
- Routed READY output from the card's current director role or the item's prefix owner; stale card titles drop their session link.
- Updated list validation, start-card instructions, dirty-list allowances, and the listed docs, merge skill and output style.

## Root cause

The partial build still read the live checkout from its guard selftest, so it had no list fixture. Its embedded-command note went to stderr, and its parse-failure branch refused current directors while not checking retired titles. READY fallback titles were hardcoded.

## Upstream

The primary checkout's working `.coord/directors.json` is read first; its committed `HEAD` copy is the recovery source. I confirmed the primary checkout currently has no working or committed list. This is expected before this item merges: the old guard remains active for that merge, which introduces the list and the new guard together. No bootstrap code is needed. The working-copy-first sequence is intact.

## Downstream

Replacement directors update `.coord/directors.json` first. READY messages, merge refusals, lint validation, and the specified docs and skill now point to that list. The list can remain dirty in the primary checkout for the existing approve, catch-up, gate and preflight flow.

## Checked

- `pwsh -NoProfile -File tools/merge-guard.ps1 -SelfTest` — PASS. Fixture coverage includes current, retired, higher-than-current, non-director, prompt sentence, prompt-start command, missing working list, broken working list with a committed copy, neither readable, and parse-failure behavior.
- `pwsh -NoProfile -File tools/loop-common.selftest.ps1` — PASS.
- `pwsh -NoProfile -File tools/merge-preflight.ps1 -SelfTest` — PASS.
- `pwsh -NoProfile -File tools/start-card.ps1 -SelfTest` — PASS.
- `pwsh -NoProfile -File tools/loop-lint.ps1` — PASS; it reports existing size-budget warnings for `.coord/lessons.md` and the original task card.
- `git diff --check` — PASS.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop44a-directors-table-r2 -Offline` — `GATE: PASS`; build, app selftest, seam, contract, loop lint, scope and cleanup passed.

## Not checked

- A live Claude Code hook invocation and user hand test. The hook cases were exercised through the script selftest; no live chat or installed app was launched.
- No requested check was blocked by the sandbox.
