# Loop54-item-numbering-r11

## Summary
Counter-based registry and name checking implemented. The requested A5x-bad failure conflicts with the specified grammar: x is a step letter and A5 is issued, so it passes; this scenario is unresolved.

## Change list
- tools/item-id.ps1: counter-based checks and reservations, era locking, root handling, show, and self-test.
- .coord/directors.json: removed per-number era items and set latest slugs; director records remain unchanged.

## Checks run
- pwsh -NoProfile -File tools/item-id.ps1 -SelfTest: ITEM ID SELFTEST PASS.
- git diff --check: pass.
- Swept 452 task-card base names with check -Root against this worktree: 47 refusals below. The checker functions were loaded from the script and invoked in one PowerShell process.

## Sweep refusals

- A35d-spacing-tokens.build-1 | Malformed name.
- A35d-spacing-tokens.build-2 | Malformed name.
- A35d-spacing-tokens.build-3 | Malformed name.
- A35d-spacing-tokens.build-4 | Malformed name.
- A35d-spacing-tokens.build | Malformed name.
- A35d-spacing-tokens.fix-1 | Malformed name.
- A35d-spacing-tokens.fix-2 | Malformed name.
- A35d-spacing-tokens.fix-3 | Malformed name.
- A35d-spacing-tokens.fix-4 | Malformed name.
- A35d-spacing-tokens.lab3-common | Malformed name.
- A35d-spacing-tokens.lab3-core | Malformed name.
- A35d-spacing-tokens.lab3-fix-pad | Malformed name.
- A35d-spacing-tokens.lab3-fix-settings | Malformed name.
- A35d-spacing-tokens.lab3-help | Malformed name.
- A35d-spacing-tokens.lab3-pad | Malformed name.
- A35d-spacing-tokens.lab3-search | Malformed name.
- A35d-spacing-tokens.lab3-settings-a | Malformed name.
- A35d-spacing-tokens.lab3-settings-b | Malformed name.
- A35d-spacing-tokens.lab3-settings-c | Malformed name.
- A35d-spacing-tokens.review | Malformed name.
- A35e-targets-keyboard.build-1 | Malformed name.
- A35e-targets-keyboard.build-2 | Malformed name.
- A35e-targets-keyboard.lab2 | Malformed name.
- A35e-targets-keyboard.review | Malformed name.
- A35f-contrast.build | Malformed name.
- A52-move-old-folder-rename-warning-audit | Number was never issued.
- A52-move-old-folder-rename-warning-review | Number was never issued.
- A52-move-old-folder-rename-warning | Number was never issued.
- A53-split-divider-height | Number was never issued.
- A54-link-hover-click-r2 | Number was never issued.
- A54-link-hover-click-r3 | Number was never issued.
- A54-link-hover-click | Number was never issued.
- A55-split-view-clip-audit | Number was never issued.
- A55-split-view-clip-review | Number was never issued.
- A55-split-view-clip | Number was never issued.
- A59-design-ownership-audit | Number was never issued.
- C13-dev-loop-kit-r2 | Malformed name.
- C13-dev-loop-kit-r3 | Malformed name.
- C13-dev-loop-kit-review | Malformed name.
- C25-dev-instance-handoff-audit | Malformed name.
- C25-dev-instance-handoff-review | Malformed name.
- C25-dev-instance-handoff | Malformed name.
- C26-item-card-loop | Malformed name.
- C27-session-naming | Malformed name.
- C28-loop-cheap-checks | Malformed name.
- C30-loop-docs-v22-plan | Malformed name.
- P1-project-reevaluation-plan | Malformed name.
