# Loop54-item-numbering-r4

## Summary

`next` refuses a name with an existing card without changing the counter. Seeded Era 1 from cards added since 8d18f72, including deleted cards, and the current and Era 1 status sources. Director values are preserved; only Loop54 is working. Era 0 backlog rows and unnumbered ideas were excluded.

## Show output

```text
Era 1
A: latest 60; next 61; working:
D: latest 14; next 15; working:
T: latest 31; next 32; working:
Loop: latest 54; next 55; working: Loop54-item-numbering
```

## Latest assigned and source

- A60-version-0-7-2: card added in Era 1, dated 2026-11-23. A60 is also in `skip` as requested. Using the highest assigned number makes next A61; the card's earlier A48 example conflicts with that rule.
- D14-opt-in-loop-hooks: card path added in Era 1 history, later deleted; see uncertainty below.
- T31-visual-rail-no-frames: `.coord/pending.md`.
- Loop54-item-numbering: its card and `.coord/pending.md`.

## Unsettled entries

- D5: `D5-public-audit` is a Findings scout brief; the A60 card names the item worktree `D5-public-prep`. Seeded `public-prep`.
- D7: history contains `D7-history-scan-c1` through `c6`, apparently briefs, but no base card was found. Omitted because their base name and whether it was an item could not be established.
- D13: history contains `D13-setup-script-and-config-review`, and its report is a review. No base item was found; omitted.
- D15: history contains `D15-coord-public-audit`, but no separate base card or status row was found. It may be an audit brief rather than an item, so it was omitted. This means D15 is shown as next and requires resolution before allocation.
- D6, D9–D12 and D14: names come from subsequently deleted card paths; the available status rows do not independently identify their base cards. D11 ends in `-plan`, so it may be a plan brief; D14 may likewise be a brief. They are retained conservatively pending confirmation.
- Loop2: `Loop2-loop-v3-1` and `Loop2-loop-v3-1-wiki` both appear as finished names. Seeded the earlier base `loop-v3-1`; wiki may be a separate claimant.
- Loop51: no unlettered base was found. Seeded the first lettered step's slug `plan-quality` (Loop51a); Loop51b is `launch-check`.
- A30 is mentioned only by a bare number in current status; the existing evidence does not establish an Era 1 base name. It was not invented.

## Checks run

- `pwsh -NoProfile -File tools/item-id.ps1 -SelfTest`: `ITEM ID SELFTEST PASS`.
- `pwsh -NoProfile -File tools/item-id.ps1 show -Root <work folder>`: output above.
- `tools/roadmap/eras.json` was not edited. The broader gate belongs to a later run.

## Correction after the run (Claude, user 2026-12-13: "You fix it")
- `A.last` 60 -> 47: A60 is the skipped one-off release, so the next app number is A48. The r4 brief contradicted itself.
- `D.last` 14 -> 15, next D16. Added D7 `history-scan`, D13 `setup-script-and-config-review`, D15 `coord-public-audit`:
  each had an Era 1 card, so none may be handed out again.
