# A51-hover-helper-r5

| Control | Scenario | Coverage and failure evidence |
|---|---|---|
| Toggle | Click/stay, selected hover, keyboard away/over | Covered; forced-rest mutation failed the combined test at selected-hover assertion, so individual click and keyboard failures are not proved. |
| Segmented | Click/stay, selected hover, keyboard away/over | Covered; forced-rest mutation failed the combined test at selected-hover assertion, so individual click and keyboard failures are not proved. |
| Chips | Click/stay, selected hover, keyboard away/over | Covered; forced-rest mutation failed the combined test at selected-hover assertion, so individual click and keyboard failures are not proved. |
| All three | Release, drag off, capture loss on/away, removal | Covered; forced-rest mutation failed at initial hover, before these assertions. Individual failure proofs remain. |
| Toggle | Parent disable while hovered/pressed | Covered; both failed before the product fix (expected rest, actual hover/pressed). |
| Segmented, chips | Parent disable while hovered/pressed | Covered; individual failure proofs remain. |
| All three | Forced preview and mid-fade reversal | Covered; forced-rest mutation failed both tests but does not isolate preview or reversal behavior. Individual failure proofs remain. |

Product change: allow the switch to reset its wash and knob after effective disable. The previous enabled guard left the hovered or pressed paint behind.

Verification: offline test build succeeded with -m:1; all 52 tests passed. The forced-rest mutation produced failures in the new pointer, click/keyboard, preview and fade tests for all three controls; it was restored and PointerState has no diff.

Untested: individual mutation proofs listed above; native input, real screen rendering and hand testing. The segmented check uses the initially selected first segment and does not prove changing selection while hovered. The requested step is incomplete.
