# Loop44b-2-limit-resume-r2

## Summary
Added structured usage-limit stops and same-thread resume with guarded state and a reset wait.

## Change list
- `.coord/tools/codex-feed.ps1`: structured limit detection, reset selection, alert and stop record; wait/resume modes; worktree and approval refusals; expanded selftest.
- `.coord/tools/codex-run.sh`: removed automatic model switching; added thin wait/resume-mode calls and same-thread Codex launch.
- `.coord/tools/codex-preview.ps1`: removed role-chain parsing; preview always reports `Fallbacks: none`.
- `docs/agents.md`: documented stop, wait, resume, and timer behavior.

## Behavior changes
- Any non-zero run stops on its selected model. Only a structured usage limit gets a timer.
- Resume preserves the thread, approved brief and arguments, model, effort, sandbox, network, work folder, and log. It refuses missing state/thread, extra resume arguments, approval drift, worktree changes, changed HEAD, or an early reset without `CODEX_RESUME_EARLY=1`.
- A second limit, unknown reset, or reset more than two hours away waits for the user.

## Out-of-scope files
No source files outside the card's Files list changed. This requested report is the only additional file.

## Deviations
None. `bash -n` and fake-Codex end-to-end checks are left to the item chat as instructed.

## Checks run
- `pwsh -NoProfile -File .coord/tools/codex-feed.ps1 -SelfTest` — PASS.
- `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 -SelfTest` — PASS.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop44b-2-limit-resume-r2 -Offline` — PASS. Gate skipped build and app checks for this loop-only change; it reported existing budget warnings for `.coord/lessons.md` and the parent card.
- `bash -n` — not run; item chat owns it.

## Hand checks
Not run here. The item chat owns the fake-Codex stop/wait/resume end-to-end run and hand checks.
