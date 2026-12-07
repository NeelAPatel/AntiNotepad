# Loop30-merge-chat-guard-r2

## 1 Summary
Preserve the latest human command across intervening entries and bind guarded item refs to its item slug.

## 2 Change list
- `tools/merge-guard.ps1` | Transcript selection, item ref checks across command parts, selftest | Rework plan.
- `docs/claude-hooks.md` | Document command retention and item binding | Rework limits.

## 3 Behavior changes
Only a human entry with a command replaces the remembered command. Guarded item refs must have the same slug as the typed item; empty args do not bind. Non-item refs remain unaffected. Titles and origin metadata have the existing limitations; errors still fail open.

## 4 Out-of-scope files
This report and the gate report are requested generated deliverables. `build/replay.py` was adjusted to print all block reasons instead of only eight; build files are ignored. Existing round 1 changes in settings and its report were preserved.

## 5 Plan deviations
None. No commit or live hook test was performed.

## 6 Contracts
No product CONTRACTS rows changed.

## 7 Lens review
Self-reviewed command selection, multi-step tool calls, ref binding and fail-open behavior; independent review belongs to the item chat.

## 8 Checks run
- `pwsh -NoProfile -File tools/merge-guard.ps1 -SelfTest`: pass, including peer, host, SDK, task notification, plain human text, differing and same refs, and later review command.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop30-merge-chat-guard-r2 -Offline`: PASS; build 0 warnings, `SELFTEST PASS`. Loop lint warned about pre-existing budgets for lessons and the original card.
- `git diff --check`: pass.
- Real transcript replay: 40 cases, 23 allowed, 17 blocked. None of the blocks reports peer or host entries. Historical shorthand IDs do not match full item slugs, so these are blocked under the requested binding rule. The replay selects any later step after a merge command, including cases superseded by a newer human command; it is not a count of distinct merges. Blocks (transcript prefix and zero-based line):

| Transcript:line | Reason |
|---|---|
| 091e3ea5:1587 | `chore/Loop16-poteto-trigger` differs from typed `Loop16` |
| 091e3ea5:1963 | `chore/Loop17-chat-title-selfheal` differs from typed `Loop16` |
| 470b253b:535 | `chore/A36-version-rc4` differs from typed `A36` |
| 470b253b:732 | `chore/A37-version-0-7-0` differs from typed `A37` |
| 470b253b:744 | branch delete `chore/A37-version-0-7-0` differs from typed `A37` |
| 470b253b:923 | `chore/T20-install-selftest-root` differs from typed `T20` |
| 470b253b:931 | branch delete `chore/T20-install-selftest-root` differs from typed `T20` |
| 470b253b:2224 | `chore/A38-version-0-7-1` differs from typed `A38` |
| 470b253b:2241 | branch delete `chore/A38-version-0-7-1` differs from typed `A38` |
| 54bb89f3:3166 | `feat/A16-saved-label-fade` differs from typed `A16` |
| 54bb89f3:3189 | branch delete `feat/A16-saved-label-fade` differs from typed `A16` |
| 54bb89f3:3329 | `feat/A17-settings-toggle-animation` differs from typed `a17` |
| 54bb89f3:3414 | `feat/A18-settings-segment-animation` differs from typed `A18` |
| 54bb89f3:3531 | `feat/A19-settings-scroll-feel` differs from typed `a19` |
| 54bb89f3:3811 | `feat/A20-overscroll-speed` differs from typed `a19` |
| 54bb89f3:3823 | `feat/A20-overscroll-speed` differs from typed `a19` |
| 54bb89f3:3829 | `feat/A20-overscroll-speed` differs from typed `a19` |

## 9 Hand checks for the user
In Loop Hub 5 type `/merge-task Loop30-merge-chat-guard`, then confirm a peer or host reminder does not interrupt its steps. In the item chat, type the same command and confirm refusal names Loop Hub 5. Live hook behavior has not been verified.
