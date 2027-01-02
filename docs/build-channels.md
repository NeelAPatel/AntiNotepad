# Build channels

Production notes are the working copy. The channel is a build-time convention, not a security boundary against a deliberately modified build. Only the exact, case-sensitive MSBuild property `AntiNotepadChannel=production` marks Production. Missing or any other value, including `prerelease`, runs as Developer today. `--selftest` reports `CHANNEL: production` or `CHANNEL: developer`.

## The three kinds

- **Production:** `tools/install.ps1` and `tools/package-release.ps1` publish with `-p:AntiNotepadChannel=production`. A manual build for daily use also needs that property, for example `dotnet build product/AntiNotepad -c Release -p:AntiNotepadChannel=production`. Production uses the existing installed identity and, by default, `%LOCALAPPDATA%\AntiNotepad` for app home and `Documents\AntiNotepad` for notes, or the folder selected by its `location.json`. A Production mark deliberately allows access to real notes. Documents may be redirected by Windows.
- **Developer:** Ordinary IDE, `dotnet build`, Debug and Release builds are Developer unless explicitly marked Production. `tools/dev.ps1` (or `tools/dev.sh`) supplies a separate DATA folder and slot identity. Developer displays `(dev)` and the dev icon. Without a nonblank `ANTINOTEPAD_DATA`, normal startup, `--hidden` and `--quit` refuse with a message and exit 1. Diagnostics `--selftest` and `--design-dump` are separate entry paths.
- **Pre-release:** Reserved for a future installed exe with its own identity, install location, home, notes and integration, separate from Production and Developer. The `prerelease` value currently behaves as Developer; a separate Pre-release installer and its isolation are **not implemented**. The installer and updater, including Check for Updates and GitHub release selection, belong to app-updates.

## Developer protection today

Before starting the instance or accessing its notes, the Developer guard checks DATA and the target of its saved `location.json` against Production app home, Production's saved notes target and the default `Documents\AntiNotepad`. It rejects equal, parent and child paths, resolving existing links and appending missing path components; an unreadable Production pointer or a path that cannot be resolved causes refusal. The guard can read location pointers as metadata. It also rejects symbolic links and junctions inside the selected DATA or notes tree, without traversing them. Cloud placeholder files are not treated as links merely for being placeholders.

Both in-app folder choices check the current and target folders before listing, copying, renaming or writing the pointer, and reject links in the target tree. The existing save of open notes to the current, already checked folder happens before this folder-change check. Production builds do not use this Developer guard. The Developer Start with Windows toggle still shares the Production Run value; separate startup integration is not enforced yet.

## Install, packaging and recovery

The installer and stable release packaging run the staged executable's selftest and require both `SELFTEST PASS` and `CHANNEL: production`; otherwise installation stops before quitting the installed copy, and packaging stops before creating the zip. Packaging also requires a matching stable version and tests the executable extracted from the finished zip. The draft trial uses the isolated launcher described in [releasing](releasing.md). On upgrade, an unreadable or invalid pointer, an unavailable pointed-to notes folder, links in app home or the notes tree, or overlap between either data root and the install folder, an old program backup, or a new backup destination stops the installer. Existing path links are resolved for overlap checks. The upgrade also stops if the selected notes location changes during shutdown, if a backup source disappears, or if copying or SHA-256 verification fails; it does not swap program files on a backup failure.

After the installed app quits and before the swap, an upgrade copies app home and the actual notes folder separately, verifying each copied file by hash. The installer prints `Verified data backup: ...`; by default it is a timestamped `%LOCALAPPDATA%\Programs\AntiNotepad.data-backup-<timestamp>-<id>` beside the install, with `home` and `notes` subfolders. These data backups are never deleted automatically. The separate `AntiNotepad.previous-*` program backup is managed independently; only the latest successful previous program version is retained. A failed upgrade may leave an incomplete data backup: use a backup whose verification was reported as successful.

To restore, first exit Production and preserve copies of the current home and notes so newer work is not overwritten. Choose the verified backup and inspect its `home\location.json` to identify the notes destination at backup time (if no pointer exists, the installer chose app home when its backup contains `index.json` or a `notes` folder; otherwise it chose `Documents\AntiNotepad`). Copy the contents of `home` back to `%LOCALAPPDATA%\AntiNotepad`, and the contents of `notes` back to that notes destination, preserving directory structure. If home and notes overlap, restore the matching copies carefully to their original locations. Verify notes and recovered files before resuming use. Data restore is separate from restoring a previous program version; do not overwrite newer work without preserving it first. Perform real-data operations in a normal Windows Terminal, as described in [the dev loop](dev-loop.md).

## Known limits

- Different spellings of the same folder, such as a mapped drive or 8.3 short name, may evade path comparison.
- A hard link to a note file is not detected as a symbolic link or junction.
- A folder can be swapped for a link after a check, or a link added while a Developer build runs; the guard is not continuous.
- A pointer can change between its check and use.
- During a move, the old-copy rename can land on a missing Production notes folder with that exact name; this gap was accepted for this item.

