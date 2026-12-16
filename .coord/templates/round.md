# <ID-slug>-rN: <what this round fixes>

Card: .coord/tasks/<ID-slug>.md
Round name: the first fix is `-r1`, then `-r2`; whole numbers only, no dots; never reuse an existing round name. A third fix (`-r3`) needs the card's `Rounds raised` line.

Rework round of `<ID-slug>` (`docs/loop.md`). Read the item card `.coord/tasks/<ID-slug>.md` first: its Plan, Files,
Contracts and "For Codex" section still apply unless this file says otherwise.

Tier: <same as the card, or raised: why>
Role: <quick | terra | worker | director>, because <one-line reason>

## Why this round
<Exactly what failed or changed: the failing gate lines, the proven review findings, or the user's scope change in their
own words with the date.>

## Change to the plan
<"None" for a fix within the plan. For a scope change: the new "After" and UI checks, approved by the user at Approve.>

## Files
Required, never "none": every file this round may change, even when all of them are already in the card's Files (the
gate allows the card's Files plus these; a round that leaves this empty fails gate Scope).
- `product/AntiNotepad/<path>`

## Done means
Offline checks only (`docs/agents.md`, "What Codex can and cannot check").
- <observable result>
- For app inputs, build 0 warnings and `SELFTEST PASS`; loop-only checks may show SKIP - loop-only. `pwsh -NoProfile -File tools/gate.ps1 -Task <ID-slug>-rN -Offline` passes.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | <work> | <observable result> |

Report: `.coord/reports/<ID-slug>-rN.md`, in the card's report format.
