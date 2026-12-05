# T29-atlas-retry-builds report

## 1 Summary
Implemented the approved Atlas retry, default Live, restart and Roadmap stop changes. Live process behavior still requires the item chat's spare-port checks.

## 2 Change list
- `tools/atlas/index.html:160,652` | Request a build for a missing map and from Retry after build failure | Plan 2
- `tools/atlas/atlas_server.py:27,88,113,187,211,309,362,385` | Live default, code stamp, shutdown/restart, stop route, PID, bind retry and selftest | Plans 3–5, 8
- `tools/roadmap-serve.ps1:194,241,270,437` | Manage Atlas on the selected ports and stop both services | Plan 6
- `docs/wiki/Roadmap-Portal.md:29` and `.claude/skills/roadmap/SKILL.md:9` | Document stopping both | Plan 7

## 3 Behavior changes
A missing map triggers a build and Retry can request another. Fresh Live state defaults on; saved off is retained. Atlas restarts after Python code changes, waiting for a build, and reports its PID. Roadmap stop checks and stops Atlas on its selected port, including when Roadmap is absent.

## 4 Out-of-scope files
None edited. The gate generated its normal ignored report and build artifacts.

## 5 Plan deviations
The Atlas selftest could not pass: Windows denied access to the temporary directory created under the specified scratch folder. The cleanup command was rejected by execution policy. Live checks and the separately approved reviewer run belong to the item chat's Check phase.

## 6 Contracts
None, tooling.

## 7 Lens review
Not run in this build; the approved independent reviewer run remains at Check.

## 8 Checks run
- `python -I tools/atlas/atlas_server.py --selftest` with TEMP and TMP under `build/T29-atlas-retry-builds-check`: failed with PermissionError writing inside Python's temporary directory.
- PowerShell Parser ParseFile on `tools/roadmap-serve.ps1`: clean.
- `pwsh -NoProfile -File tools/gate.ps1 -Task T29-atlas-retry-builds -Offline`: PASS; existing loop-lint budget warnings.
- `git diff --check`: PASS.

## 9 Hand checks for the user
After the item chat completes the approved spare-port and review checks and the item is merged, launch Roadmap and confirm Work Atlas loads live without clicks.
