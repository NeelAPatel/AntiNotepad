# A40-ui-library board (queue, order, landed)

Umbrella branch `refactor/A40-ui-library`, cut 2026-11-28 from the A39 umbrella tip c9d3f4c (A39a and A39b in). Children branch from it and merge back `--no-ff`; the umbrella never goes to dev before the user says so. One writer at a time.

| Order | Child | Tier | State | Unblocks |
|---|---|---|---|---|
| 1 | A40b-timing-tokens | Low | landed 18e9b62 | all |
| 2 | A40c-button-tip | Medium | starting | rest |
| 3 | A40d-toggles-inputs | Medium | queued | A40f |
| 4 | A40e-lists-menus | Medium | queued | A39d |
| 5 | A40f-settings-kit | Medium | queued | A39c |
| 6 | A40g-status-feedback | Medium | queued | |
| 7 | A40h-retire-kit | Low | queued | |

Plan: `.coord/tasks/A40-ui-library.md` (main checkout).

Lab vs principles audit (A40c helper, 2026-11-29): about 35 disagreements for A40d-A40h in `lab-vs-principles-ALL-other-families.md` in the shared notes folder C:/Users/Neel/AppData/Local/Claude-Data/claude_pzs8sxrjxfjjc/side-session-notes/local_0e06edbe-a976-4d6f-bbef-dce84b52efb1/. Each brief for A40d-A40h must include its family rows (lab build wins unless the user says otherwise; ask at Plan).
