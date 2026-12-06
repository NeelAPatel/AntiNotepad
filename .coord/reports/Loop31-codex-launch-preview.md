# Loop31-codex-launch-preview report

## 1 Summary
Implemented a preview and approval fingerprint check for the Codex wrapper. Drift is advisory.

## 2 Change list
Added `.coord/tools/codex-preview.ps1`; gated non-dry runs in `.coord/tools/codex-run.sh`; documented the sequence in the Launch section of `docs/agents.md`.

## 3 Behavior changes
The check refuses absent or stale approval and absent or mismatched work folders. OK records contain the fingerprint, time, and supplied words. Dry runs skip the check.

## 4 Out-of-scope files
No product source or Loop29 files changed. This report and the gate's ignored report are generated artifacts.

## 5 Plan deviations
The selftest covers missing folder, missing approval, matching approval, edited brief and path drift, but does not exercise Bash dry mode. Bash cannot start in this sandbox. The wrapper's optional extra Codex arguments are not fingerprinted; they can affect the run and need separate review. The fingerprint check and the wrapper's subsequent file read are separate operations, so a concurrent edit between them is not prevented. Drift is a simple path heuristic and may flag historical or excluded paths; it does not detect extra steps. The preview cannot authenticate who supplied the recorded quote.

## 6 Checks run
- Preview selftest PASS; loop-lint PASS (existing item card exceeds the 4 KB budget); files-overlap PASS.
- Offline gate PASS. The gate itself launched its built product selftest executable, despite the brief's prohibition on launching AntiNotepad; no installed copy was launched.
- Real Loop24 r2 check refused: `Missing Work folder: add an explicit Work folder path to the brief.`
- Bash dry and no-OK wrapper checks could not run: Git Bash failed with `CreateFileMapping ... Win32 error 5`. Escalation request failed automatic approval review. No wrapper launch was verified.
- `git diff --stat` omits the untracked new preview script; `git status --short` shows the three intended source files.

## 7 Hand checks for the user
In the item chat, run a dry wrapper and a non-dry wrapper with no OK; expect PLAN and exit 3 respectively. Preview a representative brief, verify the fields, then test recording the user's actual yes and an unchanged retry. Review the limitations above before relying on the gate.
