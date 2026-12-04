# A44-dev-copy-identity report

## 1 Summary
Every dev copy now has one identity. The main checkout is always Blue, labeled `dev`. Worktrees take Red, Green, Purple, Orange and Silver in that order. Each label has its own data folder, `Documents\AntiNotepadDevelopment\<label>`. Each slot icon's page color equals its badge token. The dev tray tooltip names the copy. The Antipad legacy code is gone. Built by Claude (user override; Codex was at its usage limit).

## 2 Change list
| File | What | Plan line |
|---|---|---|
| `tools/make-dev-icon.ps1` | tint from the token hex with a full six-sector HSL conversion (the old one had only the 180-240 branch) | Slot icons |
| six `antinotepad-dev-*.ico` | regenerated; each page color equals its token | Slot icons |
| `tools/dev.ps1` | main checkout gets Blue only; worktrees get Red..Silver; data path is computed after allocation from MyDocuments; `Clear-DevSlotData` refuses anything outside `AntiNotepadDevelopment\<label>`; self-test rewritten | After table, data |
| `docs/dev-loop.md` | app home, notes, tray, slots and -Fresh text | After table |
| `AppInfo.cs` | `FormatDevCopyLabel`, `FormatTrayText`, `TrayText` (127-char clip) | Tray tooltip |
| `Platform/Tray.cs`, `Program.cs` | tooltip, Show and Quit items use `TrayText`; migration calls removed | Tray tooltip; Antipad |
| `Platform/DefaultDataFolderMigration.cs` | deleted | Antipad |
| `Platform/Native.cs`, `Model/Store.cs`, `Model/Note.cs` | legacy Run value, `antipad.json` reader and `SetMigratedText` removed | Antipad |
| `SelfTest/DevIdentity.cs` (new), `Contracts.cs`, `Run.cs`, `Store.cs` | icon color and tray text checks; migration check removed | Test plan |

## 3 Behavior changes
- Dev copies store notes in `Documents\AntiNotepadDevelopment\<label>`, not `<checkout>\build\testdata` (old folders left untouched).
- A sixth worktree launch is refused; the main checkout never loses Blue.
- Dev tray: `AntiNotepad - dev - Ctrl+Alt+Shift+1`, or `AntiNotepad - <slug>-<h:mm> - Ctrl+Alt+Shift+N`.
- Prod: no change to paths, identity, hotkey, Run entry or tooltip. Antipad data is no longer migrated (none exists on this PC).

## 4 Out-of-scope files
`Model/Note.cs`, `SelfTest/Run.cs`, `SelfTest/DevIdentity.cs` were added to Files at build (needed by the removal and the checks).

## 5 Plan deviations
- Claude built instead of Codex (user override, 2026-12-04).
- Icon check compares RGB within 4 per channel to the token, stricter than the planned 10 degrees of hue.
- Prod tooltip keeps its existing `AntiNotepad · <status>` form (Plan: prod unchanged).

## 6 Contracts
- New `dev-slot-icon-matches-badge` (DevSlotIconColorChecks).
- New `dev-tray-text-names-copy` (DevTrayTextChecks).
- Data folder per label: covered by `dev.ps1 -SelfTest` (launcher, not the app selftest).
- Kept: `dev-no-slot-keeps-legacy-id`. Removed: the Antipad migration check.

## 7 Lens review
- Speed: tray text is built at startup and on hotkey status change only; show/hide untouched.
- Safety: the Fresh delete guard checks the root name, direct-child shape and reparse points; self-test uses temp folders only.
- Removal: no remaining reference to `Antipad`, `antipad.json`, `MigrateLegacy` or `MigrateV1` in product code.

## 8 Checks run
- Repro first: with the old red icon swapped back in, `--selftest` gave `SELFTEST FAIL` on `dev-slot-icon-matches-badge` (page `#4b4bf2`); with the regenerated icon it passes.
- Build: 0 warnings, 0 errors. `--selftest`: `SELFTEST PASS`, CONTRACTS 106 rows (104 pass, 1 manual, 1 deferred).
- `pwsh tools/dev.ps1 -SelfTest`: `DEV-SLOTS SELFTEST PASS`.
- `tools/gate.ps1 -Task A44-dev-copy-identity -Offline`: GATE PASS (warnings: card size, lessons file).

## 9 Hand checks for the user
1. In the main checkout run `tools/dev.ps1`: tray icon and badge both Blue; tooltip `AntiNotepad - dev - Ctrl+Alt+Shift+1`.
2. In a worktree (for example this one) run `tools/dev.ps1`: icon and badge Red; tooltip `AntiNotepad - A44-dev-copy-identity-<time> - Ctrl+Alt+Shift+2`.
3. Type a note in each; it appears under `Documents\AntiNotepadDevelopment\dev` and `...\red`.
4. The installed copy still shows its gold icon, its own tooltip and its notes.
