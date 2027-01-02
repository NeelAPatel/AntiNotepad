# T33-release-runs-gate-r1

- The draft job checks the paginated release list for the tag, including drafts, and refuses list errors or malformed results.
- The launcher checks Silver immediately before starting the trial. An exit within five seconds is reported as a failed trial; the Start with Windows value is restored in the existing cleanup path.
- Checks: pagination JSON fixture, trial duration decision, PowerShell parse, and `git diff --check` passed. The lens review found no proven blocker or major.
- `try-release.ps1 -SelfTest`: could not run; the sandbox denied access to its temporary registry key. Claude should run it outside the sandbox. No app or GitHub operation was run.
- Limitation: the five-second check is a heuristic and cannot prove that a process which stays alive longer acquired the slot.
