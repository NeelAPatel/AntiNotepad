# A45-release-e2e-r3: upgrade check covers slotted and trashed notes

Card: .coord/tasks/A45-release-e2e.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\A45-release-e2e

Fix round 1 of `A45-release-e2e`. Read the item card first: its Plan, Files and "For Codex" section still apply unless
this file says otherwise.

Tier: High
Role: worker, because this is the card's Fix row

## Why this round
Design review (accept-with-followup): all nine slots in the upgrade fixture are blank and Trash is empty, so losing a
slotted or trashed note would still pass.

## Change to the plan
None. Do not build if the sandbox denies the compiler pipe, and do not ask to leave the sandbox; Claude builds and runs
the selftest and gate afterwards.

1. `product/AntiNotepad/SelfTest/Upgrade.cs`: give slot 1 a body and title and add one trashed note with a body; assert
   both fully. Date its `Deleted` relative to now, because `Load` purges expired trash (check the v0.7.2 and current
   purge rule). Add one non-default `ShortcutOverrides` entry and assert it. Add negative cases showing a dropped slot
   body and a dropped trashed body each fail the check, beside the existing two. Keep the formats those of v0.7.2.
2. Same file: write the settings as one literal holding the final values and drop both string replacements used to patch
   it (the `SaveDelayMs` 500 to 400 one and the placeholder swap).

## Files
- `product/AntiNotepad/SelfTest/Upgrade.cs`

## Done means
Offline checks only.
- Both changes are written; the report says what was compiled or run and what was not.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | Strengthen the upgrade check | Slot, trash and shortcut losses are detected |
| 1 | A | 2 | main | Tidy its settings fixture | One literal, no string patching |

Report: `.coord/reports/A45-release-e2e-r3.md`, in the card's report format.
