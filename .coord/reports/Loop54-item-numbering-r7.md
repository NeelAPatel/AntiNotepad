# Loop54-item-numbering-r7

## Summary

The gate treats `-r1` and later rounds as rework for scope checking.

## Change

- `tools/gate.ps1:467` | Changed the rework threshold from 2 to 1.

## Checks

`pwsh -NoProfile -File tools/gate.ps1 -SelfTest` exited 1: `A parameter cannot be found that matches parameter name 'SelfTest'.` The gate has no self-test switch or separate gate self-test fixture.

An in-memory execution of the scope-check code from `gate.ps1`, using existing briefs and a simulated changed file `tools/gate.ps1`, produced:

```text
Fixture Loop54-item-numbering-r1
[PASS] Scope: 1 changed file(s); all are allowed by 2 rework brief(s)
  read .coord/tasks/Loop54-item-numbering.md
  read .coord/tasks/Loop54-item-numbering-r1.md
Fixture Loop54-item-numbering-r2
[PASS] Scope: 1 changed file(s); all are allowed by 3 rework brief(s)
  read .coord/tasks/Loop54-item-numbering.md
  read .coord/tasks/Loop54-item-numbering-r1.md
  read .coord/tasks/Loop54-item-numbering-r2.md
```

This exercises the extracted scope check, not a full gate run.
