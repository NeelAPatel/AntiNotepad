# Loop54-item-numbering-r8

## Summary

The preview requires a bounded user raise for the third fix round and later. Existing self-test assertions use the corresponding shifted rounds.

## Change

- `.coord/tools/codex-preview.ps1:23` — change the raise threshold from `-r4` to `-r3`.
- `.coord/tools/codex-preview.ps1:216` — shift launch-bound cases and raise fixtures.
- `.coord/tools/codex-preview.ps1:261` — shift stacked review and previously approved round cases.
- `.coord/tools/codex-preview.ps1:289` — shift explicit card, raise and stacked review cases.

## Shifted cases

- No raise: `Loop1-example-r2` → `Loop1-example-r1`; `Loop1-example-r3` → `Loop1-example-r2`.
- Audit suffix: `Loop1-example-r4-audit` → `Loop1-example-r3-audit`.
- Refusal without raise, success with raise, read-only refusal, and explicit card checks: `Loop1-example-r4` → `Loop1-example-r3`.
- Bounded refusal: `Loop1-example-r5` → `Loop1-example-r4`; raise limit `up to -r4` → `up to -r3`.
- Missing round card: `Loop1-example-r2` → `Loop1-example-r1`.
- Review suffix: `Loop1-example-r4-review` → `Loop1-example-r3-review`; `Loop24-loop-check-fixes-r4-review` → `Loop24-loop-check-fixes-r3-review`.
- Previously approved round: `Loop24-loop-check-fixes-r4` → `Loop24-loop-check-fixes-r3`.

## Self-test

`pwsh -NoProfile -File .coord/tools/codex-preview.ps1 -SelfTest` — exit 0:

```text
PASS: folder and approval checks, drift, explicit cards, network and role fingerprints
```
