# Loop44b-1-run-report lens review

## Findings (proven)

1. **[major]** [codex-run.sh](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop44b-1-run-report/.coord/tools/codex-run.sh:102>) — A task or work folder containing `quota` causes an unrelated nonzero exit to trigger failover. The wrapper writes the task, brief path, and work folder into the log’s start record, then [searches the entire log](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop44b-1-run-report/.coord/tools/codex-run.sh:112>) for `quota`. For example, a valid task named `Loop45-quota-report` whose run exits 1 for an unrelated error is classified as a limit failure and retried on the next model. Previously, the searched log contained the process output, not wrapper metadata. This breaks the plan’s unchanged-failover contract and can initiate an unintended retry. Exclude wrapper records from the limit search and add a fixture for a `quota` task with an unrelated failure.

## Behavior changes check

The reports describe the intended preview, progress, results, watcher, and remaining-usage changes. They do **not** identify the failover change above.

## Scope and plan check

The six changed tooling, template, and guidance files are in plan. Approval fingerprint inputs, model and effort routing, sandbox arguments, timeout, `.last.md`, `usage.tsv` format, and wrapper exit paths are retained by inspection. Failover classification is broken as described above. The post-r4 usage-reading, ended-status, and stacked-round-count changes are within the item’s requested scope.

## Unproven risks

- The preview selects the most recently modified session containing a usage reading; another session could contain a newer reading despite an older file modification time.

## Checks run

- Read the card, round briefs, design, reports, gate report, complete requested diff, and relevant callers.
- `git diff --check dev...HEAD -- .coord/tools .coord/templates docs/agents.md`: passed.
- No selftests or gate were run: they write fixture or report files, and this review was strictly read-only. No Codex or AntiNotepad process was launched.

VERDICT: rework