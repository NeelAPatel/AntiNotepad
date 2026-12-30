## Summary
Stopped before implementation: the required real repro proof needs a throwaway detached dev worktree, but creating one writes shared Git metadata and Codex is instructed never to write .git.

## Change list
None.

## Behavior changes
None.

## Out-of-scope files
None changed. Creating the required worktree would change shared Git metadata outside the listed Files.

## Plan deviations
Steps 1 and 2 not started beyond reading and investigation; stopped under the card's outside-Files stop rule. No lens review was run because there is no implementation diff.

## Checks run
Read-only `git worktree list --porcelain`: no suitable throwaway detached dev worktree exists. Planned self-test and gate not run.

## Hand checks
Required real repro comparison not run; blocked by the worktree and Git metadata conflict.
