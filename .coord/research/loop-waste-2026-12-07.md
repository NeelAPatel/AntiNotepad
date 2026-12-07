# Where the usage goes (measured 2026-12-07, Loop Hub 5)

Source: saved Claude Code chat logs for this project (369 chats, 2026-10-16 to 12-07) and `.coord/logs/usage.tsv`.
Script: `.coord/research/loop-waste-measure.py` (read-only). Window below: since 2026-11-24 (loop v6) unless said.

**How to read it:** shares of an estimated cost: re-read history x0.1, new context x1.25, output x5, weighted by model
(Opus 5/3, Haiku 1/3). It is not your plan percentage and leaves out Codex's own usage. The shares overlap; do not add them.

## Ranked
| # | Finding | Number | Confidence |
|---|---|---|---|
| 1 | Usage spent while a chat's history was above 150k tokens | 74% | high |
| 2 | Usage that is re-reading history (vs 23.5% new context, 11% output) | 65.5% | high |
| 3 | Turns started by a machine: finished background run 23%, another chat 14.5% | 37% | medium: includes real check work |
| 4 | Two explorations outside the item loop: swim lanes / tree page 19%, control lab 9% | 28% | high |
| 5 | Director chats: Loop Hub 5 10%, Roadmap Hub 5%, Master 8 3% | 18% | high |
| 6 | Calls that only kept status (task list, titles, next-step box, tool loading) | 6.7% | high |
| - | A new chat's first call already carries about 83k tokens (median) | 83k | high |

## Master 8's items
A40 family 20% (17 chats, 62 Codex launches, 11 compacts), A39 family 8%, A44 2%, the Master 8 chat 3%.

## Item chats with Codex (all dates, approximate split)
| Stretch | Share |
|---|---|
| Before approve | 21% |
| Approve to first Codex run | 2% |
| First to last Codex run (reruns and the checks between them) | 48% |
| After the last run (check, hand test, ready) | 29% |

Typical item chat: 58 calls, history peaks at 183k, 2 Codex runs. Worst tenth: 170 calls, 367k, 9 runs.

## Codex runs since 11-24
237 runs; 26 failed (11%); 58 were rework rounds; 48 reviews; 104 terra, 63 quick, 36 reviewer, 27 worker, 4 director.
Most runs on one name: Loop31 12; A40c, A40d, A40f 8 each (A40f 188 minutes of Codex).

## What this means for the plan
| Ticket | Hits | Verdict |
|---|---|---|
| New: history-size limit (a script warns, then asks for a hand-over to a fresh chat) | 1, 2 | do first |
| New: lighter chat start (turn off unused plugins, connectors, skills) | 83k floor | cheap; measure before and after |
| New: quieter chats (no peer messages except READY and blockers, enforced) | 3 | worth doing |
| New: a budget and stop point for explorations | 4 | a rule for you and the director |
| Loop37-codex-run-brake, Loop34-intent-at-plan | the 48% rerun stretch | keep |
| T31-visual-rail-no-frames | false failures | keep, small |
| Loop38-run-updates-status | at most part of 6.7% | move down |

## Not measured
Your waiting and catch-up time; Codex token cost per item; whether a given rerun was avoidable; side effects of
cutting messages. Old chats cannot be split cleanly by phase.
