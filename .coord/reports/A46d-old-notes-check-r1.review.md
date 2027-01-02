# A46d-old-notes-check-r1 lens review

## Findings (proven)
None. The original renamed-ID case is fixed: `UpgradeV080.cs:43-44` requires the New Note action's definition to retain `new-note`, checks its label is empty, and rejects a Ctrl+N route to that action. `CompareStore` runs after load and after reload. The fix report records a failing renamed-ID plant and a passing restored run.

## Pending rows
- The first review's pending observation about additional saved note or store fields remains outside this re-review's scope.

## Behavior changes check
Matches: the selftest adds the cleared-shortcut checks; no normal app behavior or shared contract changes.

## Scope and plan check
The fix serves the card's cleared-shortcut criterion and changes only the selftest. `git show HEAD -- product` is empty because HEAD adds the re-review brief; the actual fix is in preceding commit `599a6026`, which was reviewed.

## Unproven risks
- None identified.

## Checks run
- Read the original finding, card, round report, fix diff, surrounding comparison and shortcut routing code, and stop rules. No build, selftest, or probe was run in this re-review.
- The round report records the rename plant failing after the fix and restored selftest passing; it also records a format warning. The gate report on disk says format passed, so those records differ.
VERDICT: accept
