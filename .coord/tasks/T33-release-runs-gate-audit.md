# T33-release-runs-gate-audit: findings for T33-release-runs-gate

Card: .coord/tasks/T33-release-runs-gate.md

Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad`
Role: terra (gpt-6.1-terra medium), read-only, because release safety spans workflow, scripts, app startup and docs. Never open, type into or close AntiNotepad. Do not write files or run builds; describe probes for the chat. Never switch, merge or commit. Read-only git is fine.
Read `AGENTS.md`, then the card. Check whether backlog (`.coord/pending.md`), lessons or an existing report (A45-release-e2e) already covers this. The repo is public; never put project code or personal details in a web search.

Read first: `.github/workflows/release.yml`, `.github/workflows/gate.yml`, `tools/package-release.ps1`, `tools/gate.ps1` (with `tools/app-inputs.ps1`), `.github/release-notes-template.md`, `docs/releasing.md`, `docs/dev-loop.md`, `docs/build-channels.md`, `docs/testing.md`, `tools/install.ps1`, and in `product/AntiNotepad` the startup, single-instance, app-home, notes-pointer, settings, autostart (Run key), Start menu, hotkey, tray and any registry or Documents/LocalAppData code.

## Answer these (Findings for the card's nine numbered asks)
1. **Kind and why**: what in today's release path lets a bad or untried version reach the public.
2. **Now**: for each of asks 1-6 and 9, what happens today, with file:line. State what "full gate" is on CI (`gate.ps1` switches: what `-Ci`, `-Full`, `-Offline` run or skip, what needs dev history, `.coord` files or a desktop session, and whether a detached tag checkout works). Say whether `gate.yml` has actually exercised that on a runner.
3. **Trying a draft download (ask 7)**: prove from code every shared surface between an extracted release zip (Production channel, no env vars) and the installed copy: instance mutex or pipe id, app home, `location.json`, notes folder and Documents default, settings, first-run or identity migration, registry writes, autostart, shortcuts, global hotkeys, tray, log, temp files. Which environment variables fully isolate it (e.g. `ANTINOTEPAD_DATA`, `ANTINOTEPAD_SLOT`, `ANTINOTEPAD_HOTKEY`), what they do NOT isolate for a Production build, what happens if the user double-clicks the exe with the installed copy running, and what a Settings toggle inside the trial copy could change for the installed one. Propose the shortest safe trial steps; say whether they need a small launcher script or a product code change.
4. **Where**: files that would change and their callers, including anything that parses the workflow or these docs.
5. **Risk**: failure modes of a design where job 1 (read-only) checks the tag is on main, checks notes changed, runs the gate, packages, self-tests the extracted zip; job 2 (only one with `contents: write`) creates a draft from the uploaded artifact. Cover: how "on main" and "previous release" are determined on a tag checkout (fetch depth, annotated tags, `-rcN` tags, main moving later, re-pushed or moved tags, a tag commit whose own workflow file differs), first release, whitespace-only note edits, artifact hand-off integrity, rerun of a failed job, an existing draft or release, `gh release create --verify-tag`, and what a draft does to asset download URLs and to who can see it. Give an alternative shape if better. Label each claim about GitHub behavior "checked <URL>" or "guess".
6. **Tier**: confirm Medium or raise it, with the reason.
7. **Recommendation**: the smallest change that meets all nine asks; the script's interface so each refusal (tag not on main, failed gate, old notes) can be shown offline on this PC with disposable git repos; tests; what cannot be proven until the next real tag push; open questions only the user can answer.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | gpt-6.1-terra:medium | Read release path and answer Now (asks 1-6, 9) | Each ask has file:line evidence |
| 1 | A | 2 | gpt-6.1-terra:medium | Prove trial-copy separation from code (ask 7) | Every shared surface listed with evidence |
| 1 | A | 3 | gpt-6.1-terra:medium | Design, risks, script interface, unprovable items | Report sections 4-7 filled |

## Final message: the report
Your final message is the report; never write it to a file. Use sections 1-7, short, each claim with its evidence.
End with `READY: yes` or `READY: no - <what is missing>`.
