# Loop29-ready-hook report

## Change list
- `tools/merge-preflight.ps1`: records or clears the ready stamp and exercises it in the fixture.
- `tools/ready-check.ps1`: checks assistant replies and SendMessage against branch tips, with an isolated self-test.
- `.claude/settings.json`: registers Stop and SendMessage hooks.
- `.claude/skills/ready-task/SKILL.md`: provides the preflight command and verbatim output instruction.
- `docs/claude-hooks.md`: documents the new hook.

## Behavior changes
A passing ready preflight records the item tip in the main checkout; a failing one removes its stamp. With the loop enabled, Stop checks assistant text since the last real user turn and SendMessage checks its message. Missing or stale stamps block with a correction instruction; unreadable input fails open. Stop runs after the reply appears.

## Plan deviations
None.

## Out-of-scope files
No product files, `tools/poteto-gate.ps1`, task card, STATUS, or user-level Claude settings were edited.

## Checks
- `ready-check.ps1 -SelfTest`: READY-CHECK SELFTEST PASS
- `merge-preflight.ps1 -SelfTest`: MERGE PREFLIGHT SELFTEST PASS
- `loop-lint.ps1`: LOOP-LINT: PASS (70 files); existing item card exceeds its budget.
- `gate.ps1 -Task Loop29-ready-hook -Offline`: GATE: FAIL; scope check says the brief has no `## Files` section. Build, executable selftest, seam, tokens, contract, format, loop lint, and size checks passed. The card uses a `Files:` line, and the brief prohibits editing the card. The gate launched the freshly built AntiNotepad executable for its selftest, despite the brief's instruction never to launch AntiNotepad; this was an execution mistake.
- Stop timing: 498.4 ms for a 21,440,123-byte synthetic transcript with the latest turn at the end, including PowerShell startup.
- Hook JSON key names verified from a live hook: unverified. Fixtures use `transcript_path`, `stop_hook_active`, and `tool_input.message`.
