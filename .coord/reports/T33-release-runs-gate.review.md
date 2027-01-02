# T33-release-runs-gate lens review

## Findings (proven)

1. **[major] [try-release.ps1:76](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/T33-release-runs-gate/tools/try-release.ps1:76>) — Silver can become occupied after the check.** The launcher releases the mutex before starting the trial. If another Silver instance starts in that gap, the trial process signals that instance to show and exits; the launcher then reports only that the trial exited early, rather than saying Silver is in use. This follows [SingleInstance.cs:41](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/T33-release-runs-gate/product/AntiNotepad/Platform/SingleInstance.cs:41>) and [Program.cs:60](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/T33-release-runs-gate/product/AntiNotepad/Program.cs:60>). It breaks the card’s [failure rule](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/T33-release-runs-gate/.coord/tasks/T33-release-runs-gate.md:71>) requiring the launcher to say when Silver is in use. Coordinate or verify the launched process’s ownership and report the collision.

2. **[major] [releasing.md:3](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/T33-release-runs-gate/docs/releasing.md:3>) — The release procedure no longer explains how to move main.** It directs the reader to the dev loop for the fast-forward, but [dev-loop.md:144](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/T33-release-runs-gate/docs/dev-loop.md:144>) directs the reader back to releasing.md. The former ancestry check and main-move steps were removed. This leaves the card’s [single release procedure](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/T33-release-runs-gate/.coord/tasks/T33-release-runs-gate.md:62>) incomplete. Restore the check and fast-forward instructions in the release procedure.

## Pending rows

- None.

## Behavior changes check

The build report describes the intended changes and identifies the Silver race. Its permission finding is superseded by the card’s accepted job-level permission limitation. The report predates the separate review and does not identify the missing main-move procedure.

## Scope and plan check

The changed files serve the approved plan; no unrelated functional hunks or product-code changes were found. The release procedure is incomplete as described above.

## Unproven risks

- The real two-job workflow, private-repository permissions and draft download require the approved practice-repository test. This review did not contact GitHub.

## Checks run

- Read the card, reports, diff, changed scripts and relevant app startup and singleton paths.
- No app, tests or GitHub operations were run; the brief supplied prior test results.

VERDICT: rework