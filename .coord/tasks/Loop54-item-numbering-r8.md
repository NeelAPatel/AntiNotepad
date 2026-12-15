# Loop54-item-numbering-r8: the preview asks for a go at the third fix round

Card: .coord/tasks/Loop54-item-numbering.md

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop54-item-numbering
Tier: Medium, same as the card
Role: terra, because this is a build with offline tests

## Why this round
Fix rounds are now named `-r1`, `-r2`, `-r3` (before: `-r2` was the first fix). Rounds `-r1` and `-r2` run without
asking; `-r3` needs the card line `Rounds raised (user, YYYY-MM-DD, up to -rN): "<quote>"` with N at least 3.
`.coord/tools/codex-preview.ps1` still asks for that line only from `-r4` (in `Assert-LaunchBounds`, the test
`[long]$Matches[1] -ge 4`). This run moves it to 3 and nothing else.

## Change to the plan
None.

## Files
- `.coord/tools/codex-preview.ps1`

## Change
1. In `Assert-LaunchBounds`, change `-ge 4` to `-ge 3`.
2. Update the script's `-SelfTest` block (starts at `if ($SelfTest)`) and any other test text in the file, so each
   case still checks the same thing under the new limit: a round below the limit passes with no raise line, the
   limit round is refused without one and passes with a line covering it, and a round above the raise is refused.
   Each name and raise line shifts down by one (`-r2`/`-r3` pass-without-raise cases become `-r1`/`-r2`; the `-r4`
   cases become `-r3`; the `-r5` bounded-refusal case becomes `-r4`; raise lines `up to -r4` become `up to -r3`;
   stacked names such as `-r4-review` become `-r3-review`). Fixture file names such as `brief-r2.md` may stay when
   the case does not depend on the limit. Do not change what any case asserts.
3. Change nothing else, including messages and docs.

## Done means
- `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 -SelfTest` (find the real switch from the script) passes.
  Show its output.
- A short list of every case you shifted, as before and after names.
- Nothing else in the repo changed.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | limit 4 to 3 and shifted self-test cases | the self-test passes |

Report: `.coord/reports/Loop54-item-numbering-r8.md`: Summary; the change as `file:lines`; the shifted cases; the self-test output.
