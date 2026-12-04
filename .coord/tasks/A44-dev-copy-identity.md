# A44-dev-copy-identity: every dev copy has one identity (slot color, tray icon, badge, tray tooltip, data folder)

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · dev launcher data path and its delete guard move; icon generator fix; product tray text; legacy code removal
State: accepted
Branch: `fix/A44-dev-copy-identity` in `.claude/worktrees/fix/A44-dev-copy-identity` (created at Approve)
Overrides: Claude builds instead of Codex (user, 2026-12-04, "Claude builds it now"; Codex at its usage limit until 2:15 PM); Codex review skipped (user, 2026-12-04, "Skip Codex review")
Director: Master 8 · app+design director local_980342ca-8f99-435b-85f1-919c7df01155

## Children
None (one linear item; launcher and app share one env contract).

## Request
User, 2026-12-04, via Master 8: "quick detour fix we need to make: We have set up antinotepad to allow testing multiple branches/worktrees at a time by changing the color and shortcut. 1. Sometimes the color and the badge in app are not synced. 2. Dev + worktrees need to have their own location for testing. I propose AntiNotepadDevelopment/dev/everything for dev, /red/ everything for red badge notepads, etc. 3. The system tray needs to have the exact badge name in the tooltip for me to isolate which thing im working on." Screenshot: tray tooltip `AntiNotepad (dev) · Ctrl+Alt+Shift+1`.
Later the same day: "delete AntiPad after you migrate it to the new prod once and for all"; "keep Prod exactly how it is now and in future deployments. Dev and Worktrees: Documents/AntiNotepadDevelopment/* for everything"; "App's icon must match its badge color"; "The tray tooltip does not need color, it can have AntiNotepad - dev or <Item/worktree name slug>-<time>- shortcut".

## Findings
- **Kind and why:** bug + polish (dev tooling). Parallel hand tests across worktrees are routine; the user cannot tell copies apart.
- **Main cause (measured):** every slot icon is blue. Dominant hue per frame: blue 210, red 240, green 230, purple 210, orange 220; tokens 209/0/134/261/26. `tools/make-dev-icon.ps1` converts HSL to RGB with only the 180-240 degree branch (`R=m, G=X+m, B=C+m`), so any hue lands in blue. Badge uses `DevSlotTokens`, so badge and tray never match except Blue.
- **Color moves:** `dev.ps1` picks the first free color per launch; `build/dev-slots.json` remembers main and A39a both as Blue, so a branch shows in different colors on different days.
- **Data:** each checkout uses its own `<checkout>/build/testdata` (`dev.ps1:145`), set before the slot is known. Nothing shared (no proof found). Prod: program `%LOCALAPPDATA%\Programs\AntiNotepad`, app home `%LOCALAPPDATA%\AntiNotepad` (log, `location.json`), notes `Documents\AntiNotepad` (`index.json` holds notes list and settings).
- **Tray:** tooltip `AppInfo.DisplayName` (`Tray.cs:43`), then `DisplayName · <hotkey status>` (`Program.cs:244`). No branch name.
- **Antipad legacy:** none left on this PC (checked 2026-12-04: no `%LOCALAPPDATA%\Antipad`, no `Antipad` Run value, no `antipad.json` in `D:\Users\Neel\Documents\AntiNotepad`). Code still carries it: `Platform/DefaultDataFolderMigration.cs`, `Startup.MigrateLegacy`/`LegacyValueName` (`Native.cs:142`), `antipad.json` reader (`Store.cs:61,165,567`), calls in `Program.cs`, checks in `SelfTest/Store.cs`.
- **Noticed, out of scope:** dev "Start with Windows" writes prod's Run entry by design (`Native.cs:143`).
- **Source:** own scout; mockup reviewed by the user.

## Plan
- **After (all locked by the user, 2026-12-04):**

  | # | Label | Who | Color | Show/hide | New note | Data folder |
  |---|---|---|---|---|---|---|
  | 1 | dev | main checkout, always | Blue `#6fa8dc` | Ctrl+Alt+Shift+1 | Ctrl+Alt+Shift+F1 | `<MyDocuments>\AntiNotepadDevelopment\dev` |
  | 2-6 | red, green, purple, orange, silver | worktrees, first free in this order; never Blue | tokens as today | Ctrl+Alt+Shift+2..6 | F2..F6 | `...\AntiNotepadDevelopment\<label>` |
  | - | installed | prod, unchanged | gold | Ctrl+Alt+Shift+S | setting | unchanged |

  - `<MyDocuments>` comes from `[Environment]::GetFolderPath('MyDocuments')` (today `D:\Users\Neel\Documents`), never hard-coded. Data follows the color: whichever worktree holds red uses red's folder. Folders start empty; old `build/testdata` stays untouched and unused. `-Fresh` clears only the selected slot folder and refuses any path outside `AntiNotepadDevelopment`.
  - Slot icons: `make-dev-icon.ps1` tints each frame from the `DevSlotTokens` hex: take the token's hue and saturation (pixel saturation x token S / base S, base = gold page `#F2B84B`), shift lightness by token L minus base L, keep ink (S < 0.1) and transparent pixels. Result: icon page color equals the token hex (prototype measured all six). Regenerate the six `.ico` files.
  - Tray tooltip and Quit item: `AntiNotepad - dev - <hotkey status>` for the main checkout; `AntiNotepad - <branch without prefix/>-<build h:mm> - <hotkey status>` for worktrees (e.g. `AntiNotepad - A40f-settings-kit-3:14 - Ctrl+Alt+Shift+2`). No color name, no branch glyph. Clipped to 127 chars at the hotkey end. Prod tooltip unchanged.
  - Remove the Antipad legacy code listed in Findings and its checks. Prod behavior otherwise unchanged.
- **Expected time:** about 1.5 hours.
- **Must not change:** prod paths, identity, hotkey, Run entry, behavior; show/hide path (label built once at startup); hotkeys 1..6/F1..F6.
- **Scope questions:** answered (see Approve).
- **Test plan:** selftest: each slot icon frame's main page color is within 10 degrees hue of its token; tooltip label for dev, worktree, no slot and a 200-char branch (<=127, identity kept); Blue maps to `dev`. `dev.ps1 -SelfTest`: main checkout gets Blue/dev, worktrees never Blue, each label maps to a distinct folder under the root, the Fresh guard refuses outside it. Hand: launch main and one worktree; tray icon colors match badges; tooltips read as above; a note typed in the worktree lands in `AntiNotepadDevelopment\<its label>`.
- **Gates:** build 0 warnings, `--selftest`, `pwsh tools/dev.ps1 -SelfTest`, `tools/gate.ps1 -Task A44-dev-copy-identity -Offline`.
- **Needs from you:** the hand test.

## Files
- `tools/make-dev-icon.ps1`
- `product/AntiNotepad/antinotepad-dev-blue.ico`
- `product/AntiNotepad/antinotepad-dev-red.ico`
- `product/AntiNotepad/antinotepad-dev-green.ico`
- `product/AntiNotepad/antinotepad-dev-purple.ico`
- `product/AntiNotepad/antinotepad-dev-orange.ico`
- `product/AntiNotepad/antinotepad-dev-silver.ico`
- `tools/dev.ps1`
- `docs/dev-loop.md`
- `product/AntiNotepad/AppInfo.cs`
- `product/AntiNotepad/Platform/Tray.cs`
- `product/AntiNotepad/Program.cs`
- `product/AntiNotepad/Platform/DefaultDataFolderMigration.cs` (delete)
- `product/AntiNotepad/Platform/Native.cs`
- `product/AntiNotepad/Model/Store.cs`
- `product/AntiNotepad/Model/Note.cs` (drop the v1-only `SetMigratedText`; added at build)
- `product/AntiNotepad/SelfTest/DevIdentity.cs` (new: icon color and tray text checks; added at build)
- `product/AntiNotepad/SelfTest/Run.cs` (drop the migration check call; added at build)
- `product/AntiNotepad/SelfTest/Store.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`

## Contracts
- New (bug): each slot icon matches its badge token color.
- New: dev tray tooltip names the copy (`dev` or branch slug and build time) and keeps it within 127 chars.
- New: a dev slot's data folder is fixed by its label under `Documents\AntiNotepadDevelopment`.
- Keep: installed instance stays `AntiNotepad` when `ANTINOTEPAD_SLOT` is set without custom data.
- Remove: rows that only covered Antipad migration.

## Approve
User, 2026-12-04: "A is best. lock it in." then "sounds good, lock it in, and start developing. toss out the localhost site obviously" (locks: dev = Blue/main checkout, worktrees Red..Silver, labels = lowercase color names, Documents root, icon method A, tooltip wording, Antipad code removal).

## For Codex
Role: terra (`docs/agents.md`), because it is a normal fix across a script, a few product files and selftests. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files; re-read before editing.
- Goal: every dev copy has one identity: its tray icon matches its badge color, its tooltip names it, and its data lives in one fixed folder per label. Build exactly the Plan's "After" for the Files above; no drive-by changes. If the Findings are wrong, stop and report that.
- `dev.ps1`: compute the data path after slot allocation; main checkout (the git common dir's parent, `$script:mainRoot`) always takes Blue and never enters the free-slot search; worktrees search Red..Silver. Move the `build/testdata` containment guard and `Clear-TestData` to the new root. The quit helper and printed `DATA` use the new path. Keep every existing link and reparse guard.
- Never write under the real `AntiNotepadDevelopment` or Documents from checks: selftests use temp folders.
- Regenerate icons by running `pwsh -NoProfile -File tools/make-dev-icon.ps1`; check the result with the new selftest.
- Build into `build/A44-dev-copy-identity-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`, delete the folder. Also run `pwsh -NoProfile -File tools/dev.ps1 -SelfTest`. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A44-dev-copy-identity -Offline`.
- Never launch or kill AntiNotepad, never run `--quit`, never run `tools/dev.ps1` without `-SelfTest`, never edit `.coord/STATUS.md` or this card. Offline checks only (no ports, servers, browser).
- Done means: the Plan's "After" holds; the Plan's tests exist and pass; build 0 warnings, `SELFTEST PASS`, `DEV-SLOTS SELFTEST PASS`, gate passes.

Report `.coord/reports/A44-dev-copy-identity.md`, short: 1 Summary; 2 Change list (`file:lines | what | Plan line`); 3 Behavior changes; 4 Out-of-scope files; 5 Plan deviations; 6 Contracts; 7 Lens review; 8 Checks run; 9 Hand checks for the user.

## Check
Claude, 2026-12-04: build 0 warnings; `SELFTEST PASS` (106 rows); `DEV-SLOTS SELFTEST PASS`; GATE PASS. Repro: old red icon failed `dev-slot-icon-matches-badge`, fixed icon passes. Report: `.coord/reports/A44-dev-copy-identity.md`. Commits e4669cb7 (launcher, icons, docs) and e431389f (tray text, Antipad removal, selftests).

- Verdict: accepted.
- Codex review: skipped by the user (override above).
- Tidy-up: launcher commit rebuilt to keep the migration file, so every commit builds; card commits folded; first commit built alone (0 warnings, SELFTEST PASS); gate PASS at 2464c4c8.
- Bounds check: WARN no successful Codex build run; WARN no successful Codex review run (both expected under the overrides).
- Differences: Note.cs, Run.cs, DevIdentity.cs added to Files at build (justified: needed by the removal and checks); icon check stricter than planned (justified).

## Hand test
User, 2026-12-04: "hand test passed".
