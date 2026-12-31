# Dev loop

## Installed and dev copies
| | Installed user's copy | Repo dev copy |
|---|---|---|
| Build | `%LOCALAPPDATA%\Programs\AntiNotepad` (Release publish) | `build/dev` (Debug) |
| Instance id | `AntiNotepad` | `AntiNotepad-dev-<color>` (slot); `AntiNotepad-dev` only when no slot is set |
| Display name | `AntiNotepad` | `AntiNotepad (dev)` |
| Icon | Primary AntiNotepad icon | Distinct dev icon |
| App home | `%LOCALAPPDATA%\AntiNotepad` (log and `location.json`) | `Documents\AntiNotepadDevelopment\<label>` (log, pointer, notes and settings; label `dev` for the main checkout, else the slot color) |
| Notes folder | `Documents\AntiNotepad` by default; selected path is recorded in app home's `location.json` | the same `AntiNotepadDevelopment\<label>` folder initially; after an in-app move, the folder selected by its `location.json` (`ANTINOTEPAD_DATA` bypasses Documents and first-run migration, and follows its own pointer) |
| Hotkey | Ctrl+Alt+Shift+S (default; configurable in Settings) | Slot show/hide Ctrl+Alt+Shift+1 to 6; new note Ctrl+Alt+Shift+F1 to F6 |
| Tray icon and tooltip | Gold icon; `AntiNotepad · <hotkey>` | Icon in the slot's badge color; `AntiNotepad - dev - <hotkey>` (main checkout) or `AntiNotepad - <branch without prefix>-<h:mm> - <hotkey>` |
| Badge in the top bar | None | `A22-3:14` in the slot color; hover shows `A22 - name - 3:14 PM` |

The installed copy is the user's working copy. Never type into or stop it during development. Upgrade it only when the user
asks, through `tools/install.ps1`. Dev work uses the separate repo scripts below. There are no prod or Claude badges.

## Install, upgrade and uninstall
- **Run install, uninstall and any prod-data step from a normal Windows Terminal, never from a shell inside the Claude
  desktop app.** That app is MSIX-packaged: its shells (and the apps they launch) have writes under `%LOCALAPPDATA%` and
  `%APPDATA%` redirected into `%LOCALAPPDATA%\Packages\Claude_*\LocalCache`. A "moved" folder ends up only there, and a prod
  copy launched from there can save notes where Explorer and the real app never see them. Dev work under `build/` is unaffected.
- Preview safely: `pwsh -NoProfile -File tools/install.ps1 -DryRun`. This prints the plan without building, writing files,
  inspecting processes, accessing the registry or launching the app.
- Install or upgrade: `pwsh -NoProfile -File tools/install.ps1`. It publishes a Production-marked Release and verifies the staged channel and selftest before requesting the installed copy to save and
  quit. It verifies separate app-home and notes backups before moving the old install to a timestamped sibling backup and copying new files.
  It runs the installed `--selftest`, updates the Start menu shortcut `AntiNotepad`, preserves whether start with Windows is
  enabled while pointing an enabled entry at the installed exe, and starts the app. Any failure after the swap restores the
  old files; the old app is relaunched only if it was running before the upgrade. A failed first install removes its partial
  files. A successful upgrade keeps only the latest previous-version program backup; verified data backups are retained separately. A quit timeout aborts
  replacement; no force kill. An unreadable or invalid notes pointer stops installation. See [build channels](build-channels.md) for backup paths, checks and recovery.
- Installer rollback check: from the repo root, run the following in PowerShell. It creates unique, disposable fake install,
  app-home, Documents and notes folders under `build/`, publishes, and injects an installed-selftest failure after the swap.
  The expected installer exit code is 1; the final check must print `Rollback verified`. Keep the fixture and backup under
  `build/` for inspection. Test mode skips installed-process checks, `--quit`, shortcut and Run key access, and app launch.

  ```powershell
  $suffix = [guid]::NewGuid().ToString('N')
  $buildRoot = [IO.Path]::GetFullPath('build')
  $installRoot = Join-Path $buildRoot "A16-staged-upgrade-rollback-$suffix"
  $fixture = Join-Path $buildRoot "rollback-data-$suffix"
  $appHome = Join-Path $fixture 'home'
  $documents = Join-Path $fixture 'documents'
  $notes = Join-Path $fixture 'notes'
  New-Item -ItemType Directory -Path $installRoot, $appHome, $documents, $notes -Force | Out-Null
  Set-Content -LiteralPath (Join-Path $installRoot 'AntiNotepad.exe') -Value 'old executable fixture'
  Set-Content -LiteralPath (Join-Path $installRoot 'old.txt') -Value 'old files'
  Set-Content -LiteralPath (Join-Path $notes 'note.txt') -Value 'fake note'
  $pointer = Join-Path $appHome 'location.json'
  @{ NotesFolder = $notes } | ConvertTo-Json | Set-Content -LiteralPath $pointer
  pwsh -NoProfile -File tools/install.ps1 -InstallRoot $installRoot -TestAppHome $appHome -TestPointer $pointer -TestDocuments $documents -TestFailSelfTest
  if ($LASTEXITCODE -ne 1 -or (Get-Content -Raw (Join-Path $installRoot 'old.txt')).Trim() -ne 'old files' -or (Get-Content -Raw (Join-Path $installRoot 'AntiNotepad.exe')).Trim() -ne 'old executable fixture') { throw 'Rollback check failed.' }
  'Rollback verified'
  ```
- Publishing is framework-dependent to avoid shipping a duplicate runtime. The machine needs .NET 10; building needs the
  .NET 10 SDK. The installed exe and the Settings toggle always use the canonical install path for start with Windows.
- Uninstall: `pwsh -NoProfile -File tools/uninstall.ps1`. It quits the installed copy, removes previous-install backups,
  installed files, shortcut and Run-at-login entry. It reads `location.json`, prints the notes folder, and keeps it.
  `-RemoveData` removes only the app home (`%LOCALAPPDATA%\AntiNotepad`), never the notes folder.
- The first normal startup moves any app-home notes to `Documents\AntiNotepad`. The pointer in app home selects the notes folder; the product log always stays in app home.
  `Documents` is resolved with `SpecialFolder.MyDocuments`, including OneDrive redirection. If a pointer's target is unavailable,
  the app does not create it or save into it. `ANTINOTEPAD_DATA` uses the custom folder as app home, bypasses Documents and first-run migration, and follows that home's `location.json` after an in-app move.
- First transition: save and exit any old Antipad/AntiQuickPad or repo-built real-data copy through its own tray menu before
  installing. The old identity cannot be controlled by the new executable. Retire its old shortcuts/autostart entries and
  remove obsolete binary folders (such as `build/antipad` or `build/antinotepad`) manually after verifying the installed copy.
  Preserve real data and the repo dev copy. Do not launch old binaries against real notes again.

## Dev copy
- `pwsh -NoProfile -File tools/dev.ps1 [-Fresh]` or `bash tools/dev.sh [--fresh]` builds Debug into `build/dev` as Developer, then launches that executable with `ANTINOTEPAD_DATA=<Documents>\AntiNotepadDevelopment\<label>`
  (absolute path, Documents from `MyDocuments`), `ANTINOTEPAD_SLOT=<Color>`, `ANTINOTEPAD_HOTKEY`, `ANTINOTEPAD_NEWNOTE_HOTKEY`, `ANTINOTEPAD_DEV=1` and `ANTINOTEPAD_SHOTS=build/shots`.
  Both routes share the same implementation. The dev build displays as `AntiNotepad (dev)` and uses its distinct dev icon.
- The compile-time dev identity is separate from the runtime dev badge and dev-only UI. `AppInfo.IsDevBuild`,
  `AppInfo.DisplayName` and the selected `AppInfo.IconUri` follow the compile-time identity; stable `AppInfo.Name` remains
  `AntiNotepad`, even when the assembly's Product display name is `AntiNotepad (dev)`. The compile-time identity is independent
  of the runtime `ANTINOTEPAD_DEV=1` marker, which works with a custom data path to gate the dev badge and dev-only UI.
- Unmarked Debug and Release builds are Developer builds; only the exact compile-time property `AntiNotepadChannel=production` marks Production. The installer and release packaging set and verify that mark. See [build channels](build-channels.md).
- **Slots.** The main checkout always takes Blue, labeled `dev`. Each worktree's dev copy takes a color slot in the order
  Red, Green, Purple, Orange, Silver and never Blue (instance id `AntiNotepad-dev-<color>`, hotkeys Ctrl+Alt+Shift+1 to 6 and
  F1 to F6 in that color order). The launcher keeps its worktree's color if free, else the color it remembered
  (`build/dev-slots.json` in the main checkout, pruned against `git worktree list`), else the first free one. A slot is free
  when no process holds its instance mutex. A sixth worktree launch refuses before building and names who holds each color.
  Data follows the color: whichever worktree holds red uses `AntiNotepadDevelopment
ed`. Each slot icon's page color equals
  its badge token (`tools/make-dev-icon.ps1`; the selftest checks every frame). Relaunching replaces only this worktree's own slot copy, and per-slot records are `build/dev-<color>.pid`.
  `ANTINOTEPAD_SLOT` counts only with `ANTINOTEPAD_DATA`; the installed copy can never take a slot id. `tools/dev-list.ps1`
  shows the slots; `pwsh tools/dev.ps1 -SelfTest` checks the allocator offline.
- All worktrees share one launcher mutex for the entire transaction (120-second acquisition limit, released in finally).
  Manual/older launchers do not participate in this lock, so conflicting ownership fails verification instead of reporting
  success. A pre-slot dev copy (`AntiNotepad-dev`) from this checkout is upgraded in place; one from another worktree is left alone.
- Before replacing `build/dev`, the launcher builds a quit helper in `build/dev-handoff-helper` with the same dev identity.
  It runs exactly `--quit` with explicit `ANTINOTEPAD_DEV=1` and absolute, nonempty checkout `ANTINOTEPAD_DATA`.
  Exit 0 must be followed by a vacant mutex for the selected slot. The helper's normal graceful-quit timeout is about 5 seconds;
  a nonzero exit triggers force-close of only the published dev owner after verifying its process handle, start time,
  image, repository identity and unchanged singleton owner. Allowed images are this repository's main checkout or a
  `.claude/worktrees/<prefix>/<ID-slug>` (or direct `.claude/worktrees/*`) checkout's `build/dev/AntiNotepad.exe`; installed images are explicitly rejected. Ambiguous owners,
  inaccessible paths or redirected path ancestors abort. After force-close, a second helper must return 0 and the mutex
  must be vacant. No process-name enumeration or termination is used.
- A force-close may lose unsaved disposable dev edits. An unresponsive helper that has not exited after 8 seconds aborts
  without replacement: wait for it to exit before retrying, because a delayed Quit could otherwise target the replacement.
  Failure to close the verified owner within 5 seconds also aborts. A successful quit followed by an occupied mutex aborts.
- Only after confirmed vacancy does `-Fresh` empty the selected slot's `AntiNotepadDevelopment\<label>` folder with the
  containment/link guards (it refuses any folder that is not a direct child of `AntiNotepadDevelopment`), followed by the
  canonical Debug build and launch. Fresh never follows `location.json` or clears another slot's data. Old per-checkout
  `build/testdata` folders are no longer used and are left as they were.
  Build/helper paths and their ancestors/children are checked for reparse points before build; PID paths are also guarded.
- The launcher waits up to 5 seconds for its PID to be published as owner, then another 750 ms and checks owner, exact
  executable path and survival again before writing `build/dev.pid` last. Success prints PID, EXE, DATA, COLOR, HOTKEY and NEWNOTE.
  Legacy, stale and mismatched local PID records are ignored for discovery and removed after shutdown; they never authorize
  termination. Failed launch verification leaves the process for inspection and writes no new record. Helper output and
  bookkeeping stay under `build`; the installed copy is never targeted by dev quit or force-close.
- Before hand tests, verify that dev `location.json` pointers select disposable notes: dev DATA isolates app home and
  identity, but graceful shutdown still saves the old resident's selected notes folder, which could have been moved.
- When UI checks are planned and the round's gate and required reviews are accepted, the implementation sub-session runs `tools/dev.ps1` from its
  worktree immediately before handing the user the checks. It verifies the dev badge, printed EXE and DATA, and app log
  under that DATA before interacting or telling the user the build is ready. Never launch during review or rework.
- The explicit dev marker plus a custom data path enables the dev badge and dev-only UI. A custom data path alone still uses
  the separate instance and bypasses real-data/registry migration, but has no badge. Merely inheriting `CLAUDECODE` does nothing.
- Headless Codex must not run these launch scripts; build to `build/<task>-check` and use `--selftest` only.
- `pwsh tools/press-hotkey.ps1 -Slot blue [-NewNote]` presses that slot's hotkey (the first press after launch may only prewarm); `-Key S` is the installed copy's.
- Dev-only switches: `ANTINOTEPAD_DEBUG_SETTINGS_CYCLES=n` opens/closes Settings n times and logs memory; F12 / Shift+F12 /
  Ctrl+F12 write captures to `ANTINOTEPAD_SHOTS` (captures miss the Acrylic backdrop).
- App log: `<app home>/antinotepad.log` (hotkey timings, memory lines, crashes as `crash ...`).

## Checks
- `AVALONIA_TELEMETRY_OPTOUT=1 dotnet build product/AntiNotepad -c Debug -o build/<task>-check`: 0 errors, 0 warnings.
- `<build>/AntiNotepad.exe --selftest` prints `SELFTEST PASS` (exit 0). Selftest never touches real data.
- **Visual checks** (`SelfTest/Visual.Probe.cs`, `Visual.Rail.cs`; pilot: Settings rail): the check shows a real, non-activated window and pumps frames (the compositor needs about 0.5 s before hit tests answer, so poll, never one sleep). It reads drawn pixels from one render, hit-tests with `InputHitTest`, and samples fades on the real clock (a slow frame is printed, never failed). It cannot see Mica or acrylic, the GPU compositor, startup-order stalls (A40j), real input timing or tray icons. A new control family adds a `Visual.<Family>.cs` beside the rail one.
- Delete only the task's check output after verification.

## Other tools
- `tools/make-icon.ps1` rebuilds `product/AntiNotepad/antinotepad.ico`.
- `tools/make-dev-icon.ps1` derives every size in the distinct dev icon from the primary icon. Rerun it whenever the primary
  icon changes.
- Token playground (live redraw of the pad with adjuster cards): `pwsh tools/playground-serve.ps1 -Background -Open`
  opens `http://localhost:47812`; `-Stop` ends it.
- Roadmap page (`/roadmap`, `http://localhost:47811`): stops by itself after 12 idle hours. After changing its scripts, stop and
  start it (`pwsh tools/roadmap-serve.ps1 -Stop`). `pwsh tools/roadmap-data.ps1 -Check` finds bad STATUS or card data;
  `-Snapshot <file.html>` saves a copy that opens without the server.
- Computer use: only act in the dev copy; the installed copy holds real user data.
- `.coord/STATUS.md`, `pending.md`, `lessons.md`, `status-archive.md` and `.coord/directors.json` may be dirty (uncommitted) in the main checkout at approve, catch-up, gate and preflight; the director commits them in the merge commit. The working director list is read first; a replacement director updates it before other changes. Any other dirty file still stops those tools.

## Release (dev to main)
Only on the user's go; the director does it (`docs/loop.md`, "Rules"). Habit from `v0.7.0-rc1` to `rc3`.
1. **Bump:** a Low item (`A12-version-rc3` is the model) sets `AppVersionLabel` in `product/AntiNotepad/AppInfo.props`; the loop merges it to dev.
2. **Gate on dev** passes (`tools/gate.ps1`), plus a Release build and selftest: `dotnet build product/AntiNotepad -c Release -o build/<task>-check`, then `<build>/AntiNotepad.exe --selftest` prints `SELFTEST PASS`.
3. **Check dev is ahead of main:** `git merge-base --is-ancestor main dev` must succeed (main only ever fast-forwards).
4. **Move main:** `git branch -f main dev` from the main checkout on dev (main is never checked out).
5. **Tag, annotated:** `git tag -a v<version>-<label> -m "v<version>-<label>"`; `-rcN` until hand-tested, then plain `v0.7.0`.
6. **Push:** `git push origin main <tag>`; `git ls-remote origin main <tag>` must show the same commit.
7. **Record:** note the release in STATUS (Now), then archive it. No release notes file; the tag message and merge commits are the notes.
8. **Installing is the user's step**, in a normal terminal (`tools/install.ps1`, above); never run it for them. After it, `(Get-Item "$env:LOCALAPPDATA\Programs\AntiNotepad\AntiNotepad.exe").VersionInfo.ProductVersion` shows the new label.

## Product identity
- `product/AntiNotepad/AppInfo.props` owns the name, version, pre-release label, description and copyright. Runtime identity
  comes from generated assembly attributes through `AppInfo`.
- The default data folder migrates once from the previous identity at normal startup. Custom `ANTINOTEPAD_DATA` bypasses
  migration; failed migration retains the old folder.
- A name change updates runtime identities and assembly naming from props. Source namespaces and checked-in project/tool
  paths remain source layout choices.

## Mods and settings scope
Enable mods in user scope or the local settings file, never project scope: the app rewrites tracked `.claude/settings.json` and dirties the checkout (`tools/approve.ps1` now ignores that drift).
