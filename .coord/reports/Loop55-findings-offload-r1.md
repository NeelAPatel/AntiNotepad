# Loop55-findings-offload-r1 report

## Summary
Fixed the four review majors in scout and split guidance.

## Change list
- Clean up scout-created briefs and repro worktrees on failure, reporting the failure and any cleanup error.
- Give repro briefs separate, numbered names; preserve existing briefs.
- Include the absolute source scan path and scan-delta output before preview; refuse on delta failure.
- Align split guidance for independently shippable goals and Build extras.
- Extend the isolated self-test for cleanup, repro naming and scan success/failure, including repro scan paths.

## Behavior changes
Failed setup can be retried after cleanup. Repro can follow read mode without replacing its brief. Scan inputs are fingerprinted with the brief. Cleanup failures are reported with the affected path.

## Out-of-scope files
None. The gate and this report are generated/requested artifacts.

## Deviations
None. Lens review found the initial repro scan path was relative to the detached worktree; fixed with an absolute source path and a self-test.

## Checks run
- `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 -SelfTest`: PASS; worktree creation is stubbed and no `.git` is written.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop55-findings-offload-r1 -Offline`: PASS; loop-only checks skipped, existing budget warnings reported.
- One independent lens review; its one major was fixed and the checks rerun.

## Hand checks
No UI change. The real repro worktree run and desktop comparison remain assigned to the item chat under the card; not run here.
