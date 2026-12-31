# A48-dev-exe-bare-launch-review: lens review of the whole item

Card: .coord/tasks/A48-dev-exe-bare-launch.md

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Work folder: `F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/fix/A48-dev-exe-bare-launch`
Branch: `fix/A48-dev-exe-bare-launch` (already checked out; never switch, merge, commit or edit product files).
Tier: High

## Inputs
- Item card (Request, Plan with "After" and "Must not change", Files, Approve, the "Changed" lines, Check).
- Report `.coord/reports/A48-dev-exe-bare-launch.md` (describes the last run only); earlier guard review `.coord/reports/A48-dev-exe-bare-launch-guard.review.md`.
- Gate report `.coord/reports/A48-dev-exe-bare-launch.gate.md`: build, selftest, seam, tokens, contract and scope pass; Format fails on `SelfTest/App.cs` 15-28. That failure is already recorded; do not report it.
- Diff: `git diff dev...HEAD -- product tools README.md docs`.
- Claude ran the installer and packaging scenarios on fake roots outside your sandbox: unmarked rejected; upgrade backups hash-equal; forced copy failure, sources gone, link in notes, bad pointer and overlaps stop; marked zip holds no selftest data.

## Where to look hardest
1. `tools/install.ps1`: can any path lose or damage notes, settings or the previous program, leave the user's app closed, or swap after a failed check? Order of refuse-before-quit; rollback; `-Test*` switches must be impossible outside test mode; test mode must not reach real folders; behaviour on the real PC (Documents redirected to OneDrive, app home holding logs or locked files, first install).
2. Can a Production build be refused, slowed or changed in identity, home, notes format, install path, shortcut or Run entry? Will the staged `--selftest` pass on a normal user PC without Developer Mode or admin rights?
3. `tools/package-release.ps1` and `tools/dev.ps1`.
4. The guard was already reviewed; check only what changed since that review and its test additions.
5. Docs against code.

## Already decided (do not report as findings)
Known limits the user accepted: another spelling of the same folder, a hard link to a note, a folder swapped or linked after a check, a pointer changed between check and use, the old-copy rename name. The folder-change check may follow the save of open notes. An upgrade stops when it finds a link inside app home or notes. A new unusual case goes under `## Rare cases found` with what it needs and how likely it is.

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. You may build into `build/A48-dev-exe-bare-launch-review` and run `--selftest` (with `ANTINOTEPAD_DATA` set to a new temp folder) or `--design-dump`, and run `tools/install.ps1` only with `-DryRun` or with `-InstallRoot` and all fake roots under `build/`. Never start the app any other way, never run `--quit`, never change files under `product/`.

## Severity
Follow [stop rules](../../docs/stop-rules.md). List every proven in-scope major and its card line. Off-card findings go under `## Pending rows`.

## Write: `.coord/reports/A48-dev-exe-bare-launch.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
