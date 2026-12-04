# T27-roadmap-work-atlas

## 1 Summary
Implementation is incomplete and stopped for a source discrepancy and failed selftest. Do not treat as ready for review or hand test.

## 2 Change list
- `tools/atlas/model.py:13` | Discover checkout and session paths, watch sources | Plan 2.
- `tools/atlas/rebuild.py:10` | Checkout and output paths, configurable selftest output | Plan 2–3, 8.
- `tools/atlas/atlas_server.py:17` | Local root, watcher, status identity, static allowlist and offline selftest | Plan 2–3, 8.
- `.gitignore:2` | Ignore generated Atlas data and Python bytecode | Plan 4.
- `tools/roadmap/index.html:214` | Header link to Atlas | Plan 5.
- `tools/roadmap-serve.ps1:232` | Start Atlas for default Roadmap port | Plan 6.
- `.claude/skills/roadmap/SKILL.md:10`, `docs/wiki/Roadmap-Portal.md:27` | Port and stop note | Plan 7.

## 3 Behavior changes
Atlas is configured for port 47813, local generated files and an allowlist; Roadmap attempts to launch it and provides a link. These changes have not been live tested. Live preference remains persisted in ignored cache.

## 4 Out-of-scope files
No intentional edits. The failed selftest left inaccessible temporary directories in the system temp folder and `tools/atlas/tmpbbsyndnz`; Git warns about the latter.

## 5 Plan deviations
The copied `reuse-alloc.js` hash differs from the current scratch source; `index.html` matches. Both copies were left untouched. Stopped per brief. The selftest failed because Windows denied access to Python's temporary directory, including when TEMP was set under the worktree.

## 6 Contracts
None expected; no contracts added.

## 7 Lens review
Not run: the user approved one Codex run and explicitly reserved additional reviewer runs for a separate request.

## 8 Checks run
- `python -I tools/atlas/atlas_server.py --selftest`: failed with temporary-directory access denied.
- `git diff --check`: passed.
- Personal-path and secret pattern scan: no matches for the selected patterns.
- UI file hashes: page matches source; reuse script differs.
- Offline gate failed scope: the on-disk card's `## Files` contains no backticked paths. Other gate checks passed. The prescribed gate also ran a .NET build and product selftest despite the brief saying these were unnecessary; both passed.

## 9 Hand checks for the user
After the discrepancy and offline failures are resolved, open Roadmap, follow Work Atlas, and check Refresh and Live. The item chat should first run the planned spare-port and browser checks.

## Item chat follow-up (Claude, 2026-12-04)
- The `reuse-alloc.js` "discrepancy" is line endings only: the scratch working copy is CRLF, the copy came from the scratch commit (LF); identical after stripping CR.
- The Scope failure was the card's `## Files` format (one line, not bullets); fixed on the card. Gate now PASS.
- Selftest run outside the sandbox: `PASS: atlas selftest` (4 s). The stray `tools/atlas/tmp*` folder was removed.
- Live checks on spare port 47821: status identity, allowlist (page 200; `.py` and cache 404), Refresh over SSE (building, then version 1, 3.1 MB map), Live on plus a file change gives a rebuild in 7 s, Live off. Page loads with no console errors. Roadmap on test port 47822 shows the "Work Atlas" link to `:47813/`.
