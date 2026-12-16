# Loop54-item-numbering

## Summary
Incomplete. A preliminary failing test scaffold exists; allocation and name checking are not implemented. Do not use the new command for allocations.

## Change list
- `tools/item-id.ps1:1` | Preliminary scenario scaffold and explicit unimplemented-command failure | Plan lines 1–6.

## Behavior changes
The new command always fails outside its self-test. Existing loop behavior is unchanged.

## Out-of-scope files
None changed. Additional name checks found in `.coord/tools/codex-run.sh` and `tools/loop-common.ps1` (`Get-LoopCounts`); the former is outside the approved Files list.

## Plan deviations
Step 1 is incomplete: the scaffold does not yet test concurrency, tagged eras, real gate and preview fixtures, or inventory replay. Steps 2–5 have not started. The earlier report's claimed missing skill prerequisites is stale: the review and merge skills now include the new round and done instructions.

## Lens review
Not run; no implementation to review.

## Checks run
`pwsh -NoProfile -File tools/item-id.ps1 -SelfTest` fails the seven preliminary cases as expected against the stub. Gate not run.

## D and T next numbers
Not determined; the per-era inventory has not been completed.
