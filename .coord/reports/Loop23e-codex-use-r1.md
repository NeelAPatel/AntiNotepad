# Loop23e-codex-use-r1

## Summary
Added a selftest for JSON-escaped Windows paths and documented the tested network behavior.

## Change list
- `tools/codex-use-check.ps1:51` | Added a `ConvertTo-Json -Compress` tool-use fixture with real Windows separators and an exactly-one-warning assertion; retained the forward-slash case | Rework Do 1
- `docs/agents.md:42` | Documented dead-proxy default, plain-HTTP opt-in, HTTPS failure, and offline checks | Rework Do 2

## Checks run
- `pwsh -NoProfile -File tools/codex-use-check.ps1 -SelfTest` — pass
- `pwsh -NoProfile -File tools/codex-nudge.ps1 -SelfTest` — pass
- `pwsh -NoProfile -File tools/loop-lint.ps1` — pass (existing budget warnings for `.coord/lessons.md` and `.coord/tasks/Loop23e-codex-use.md`)
