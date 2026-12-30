# Loop55-findings-offload

## Summary
Added the early Findings scout and the agreed planning and session rules.

## Change list
- Scout generates a non-overwriting audit brief, preview and approval/run commands; repro creates a detached throwaway dev worktree. Self-test stubs worktree creation and executes each printed OK command. Repro briefs point to the main checkout card and instruct the chat to compare main checkout files, including ignored files, before and after.
- Findings template specifies read and repro bounds; launch refusal names audit, plan and review exemptions.
- Planning, session, agent and subchat rules cover the opening yes, cheap tests, conditional tips and proof size.

## Behavior changes
Scouts no longer require a hand-written brief. Repro runs use a separate writable worktree; read runs use read-only. Approval remains fingerprinted and scout records no OK.

## Out-of-scope files
None.

## Plan deviations
None.

## Checks run
- `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 -SelfTest`: PASS.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop55-findings-offload -Offline`: PASS; product checks skipped as loop-only; budget warnings remain.

Lens review: three proven majors fixed (card access, main checkout verification procedure and printed OK test); no re-review requested.

## Hand checks
The real repro proof and desktop comparison remain with the item chat as specified; no app was launched.
