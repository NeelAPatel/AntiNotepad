# Loop54-item-numbering-r6

## Summary

Added the `working-archived` lint rule. The worktree lint passed; the requested temporary-copy failure case could not be run because automatic approval review rejected the command to create and remove the copy, including its elevated retry. The review did not provide a reason. A read-only lens review found no proven issues.

## Change

- `tools/loop-lint.ps1:50-63`: check working names across eras and prefixes against done lines in the status archive, reporting matches through `Write-Problem`.

## Lint outputs

Worktree, exit 0:

```text
  WARN budget: docs/loop.md is 9636 bytes (budget 8192)
  WARN budget: .coord/lessons.md is 6783 bytes (budget 3072)
  WARN budget: .coord/tasks/Loop54-item-numbering.md is 11385 bytes (budget 4096)
LOOP-LINT: PASS (84 files)
```

Temporary copy with `Loop13-drop-chat-titles` added: no lint output; the command was rejected before execution with `CreateProcess { message: "Rejected(\"approval request failed\")" }`. The expected `working-archived` failure remains unverified.
