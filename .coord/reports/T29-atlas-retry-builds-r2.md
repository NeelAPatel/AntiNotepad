# T29-atlas-retry-builds-r2 report

## 1 Summary
Implemented the three accepted restart and proxy rework findings. Atlas selftest remains blocked by Windows temporary-directory permissions.

## 2 Change list
- `tools/atlas/atlas_server.py:85` | Track restart intent and explicit Stop independently; cancel restart on Stop; spawn only after listener close | Plan steps 4-5.
- `tools/roadmap-serve.ps1:469` | Reject unmanaged `/atlas` routes before redirect or proxy | Plan step 6 and port rule.

## 3 Behavior changes
- Restart waits for builds, closes the old listener, then starts a replacement only if restart intent remains set. Bind retry remains.
- Stop received during the build wait clears restart intent, so no replacement starts.
- Unmanaged Roadmap ports return 503 with instructions to pass `-AtlasPort` for `/atlas` and `/atlas/...`; no Atlas request is forwarded.
- Start behavior and saved Live defaults are unchanged by this round.

## 4 Out-of-scope files
None changed by this round. The gate produced its own report.

## 5 Plan deviations
The requested Atlas selftest could not complete: Windows denied writing inside its newly created temporary directory and denied its cleanup. No retry was made after the denial. The scratch folder remains under `build/T29-atlas-retry-builds-r2-check/temp-5d39c39ec814412e9e3c28bd828dcb62`.

## 6 Contracts
None (tooling; as specified by the card).

## 7 Lens review
Not run in this implementation round; review remains for the item chat's Check phase.

## 8 Checks run
- `python -I tools/atlas/atlas_server.py --selftest` with TEMP and TMP in a new task scratch folder: failed with PermissionError writing `live.json`; temporary-directory cleanup also denied.
- PowerShell parser on `tools/roadmap-serve.ps1`: PASS, no parse errors.
- `pwsh -NoProfile -File tools/gate.ps1 -Task T29-atlas-retry-builds-r2 -Offline`: GATE: PASS; existing loop budget warnings.
- Offline thread-controlled Python probe: PASS, Stop clears restart intent during build wait and shutdown completes after build release.
- `git diff --check`: PASS. No ports, servers, browsers, graph or cache used.

## 9 Hand checks for the user
Item chat should run the planned spare-port lifecycle and proxy checks, including Stop while a restart waits for a build, and rerun Atlas selftest in a writable temporary directory. Live ports remain outside this run.
