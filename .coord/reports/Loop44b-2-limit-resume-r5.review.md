# Loop44b-2-limit-resume-r5 lens review

## Finding

1. **[major] A failed deletion can leave the earlier stop resumable.** At [codex-feed.ps1:391](<../../.coord/tools/codex-feed.ps1:391>), a deletion error aborts limit handling before the old record is invalidated. For example, Windows permissions can deny deletion while allowing the file to be read and written. The wrapper reports `LIMIT-ERROR`, but a later manual resume can still read the old record and pass its old reset and snapshot checks if the worktree matches ([lines 442–457](<../../.coord/tools/codex-feed.ps1:442>)). That can resume before the **second** limit resets. Invalidate the prior record before attempting deletion, and refuse resume if invalidation cannot be established.

## Earlier findings

- **Finding 1: partially fixed.** When deletion succeeds, the old record is removed before the new snapshot and save; a failed snapshot leaves no record ([codex-feed.ps1:389](<../../.coord/tools/codex-feed.ps1:389>), [line 418](<../../.coord/tools/codex-feed.ps1:418>)). The deletion-failure path above remains.
- **Finding 2: fixed.** The approval check uses the recorded settings, restores the process environment afterward, and compares the approved values with the record ([codex-feed.ps1:361](<../../.coord/tools/codex-feed.ps1:361>)).
- **Finding 3: documented with one exception.** The accepted first-snapshot failure is described correctly. The broader claim that *any* recording failure leaves no record is incorrect when deletion itself fails ([docs/agents.md:46](<../../docs/agents.md:46>)).

## Behavior and plan bounds

The r5 changes are within the approved files and serve the plan. The report’s behavior description matches the successful paths, but omits the deletion-failure case above. No other proven r5 defects were found.

This was a read-only source and diff review. No scripts, selftests, Git Bash, or Codex runs were executed.

VERDICT: rework
