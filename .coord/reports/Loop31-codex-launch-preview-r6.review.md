# Loop31-codex-launch-preview-r6 lens review

## Findings (proven)
none.

## Proof and checks
- At HEAD `9927f52a`, the requested `git diff HEAD~1...HEAD -- .coord/tools` is empty (HEAD adds the review brief). Reviewed the r6 implementation diff `git diff a0e4b1aa^ a0e4b1aa -- .coord/tools`: only `codex-preview.ps1` changes, within the r6 brief.
- Extracted the actual Section, Folder and Context functions into memory. Supplied brief bytes in memory and bound the script-directory variable explicitly; containment logic and card reads were unchanged. Both `Card: .coord/tasks/../../AGENTS.md` and its Windows-separator equivalent target an existing file outside tasks and refuse with `Card must be a file under .coord/tasks of this checkout; fix the Card: line.` The original r5 reproduction, `..\..\..\..\..\..\..\LocalProj\Monocode\README.md`, also targets an existing file and now refuses with that message.
- Normal `.coord/tasks/Loop31-codex-launch-preview.md`, its Windows-separator equivalent, and `.coord/tasks/../tasks/Loop31-codex-launch-preview.md` select the real worktree card. Masking only that candidate's existence selects the real main-checkout card; verified lookup order and returned card text. Absolute Card paths still refuse.
- Real command `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 preview quick Loop31-codex-launch-preview-r5 .coord/tasks/Loop31-codex-launch-preview-r5.md` exits 0 and displays the parent's Files, Goal and Must not touch.
- PowerShell AST parse and `git diff --check a0e4b1aa^ a0e4b1aa -- .coord/tools`: PASS. The added selftest exercises an existing outside-tasks file reached through `..`; inspected, not executed because SelfTest writes fixtures and approval records, prohibited by this review's report-only write scope.

## Behavior changes and scope
Matches r6: canonicalized candidates must have their checkout's `.coord/tasks/` directory prefix, including its trailing separator, before existence is checked. Worktree-first/main fallback remains intact. Both hunks serve the brief; no unrelated changes or new proven bugs. Earlier focus items remain closed. No unproven risks identified within r6 scope.

No wrapper, Codex launch, product execution, git writes or fixture files. Only this report was written.

VERDICT: accept
