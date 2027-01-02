# Releasing

Only the owner authorizes a release; the director performs it on the user's go.

1. In `product/AntiNotepad/AppInfo.props`, set `AppVersion` to `X.Y.Z` and leave `AppVersionLabel` empty (the packager refuses a labeled version), and update `.github/release-notes-template.md` with the release's highlights and fixes. Merge through the normal process to dev.
2. On dev, pass `tools/gate.ps1`, then build Release with `dotnet build product/AntiNotepad -c Release -o build/<task>-check` and confirm `<build>/AntiNotepad.exe --selftest` prints `SELFTEST PASS`.
3. Check `git merge-base --is-ancestor main dev` succeeds; main only fast-forwards.
4. From the main checkout on dev, move main with `git branch -f main dev`. Never check out main.
5. Create an annotated stable tag on that commit: `git tag -a vX.Y.Z main -m "vX.Y.Z"`.
6. Push with `git push origin main vX.Y.Z`. Check `git ls-remote origin refs/heads/main 'refs/tags/vX.Y.Z^{}'` shows the same commit for main and the peeled annotated tag. If the tag's release run is refused or fails, re-run it only for a GitHub or network fault. Otherwise fix on dev and repeat these steps with the next version number; never move, delete or reuse a pushed tag.
7. Record the release in STATUS (Now), then archive it.
8. The user upgrades the installed app on request with `tools/install.ps1` in a normal terminal. Afterward, `(Get-Item "$env:LOCALAPPDATA\Programs\AntiNotepad\AntiNotepad.exe").VersionInfo.ProductVersion` shows the new version.

The tag workflow checks that the tagged commit is in main's history, compares the notes with the last published release ignoring whitespace, and runs `tools/gate.ps1 -Ci` before packaging. Missing history, a missing previous release, unchanged notes, or a failed gate refuses the release. The packager requires the stamped stable version and tests the extracted finished zip. A separate job verifies the artifact and tag and creates a draft. Only the owner publishes it. The zip is unsigned.

To try the draft, open a normal PowerShell terminal in this checkout, with GitHub CLI signed in to an account that can see the draft. Run (use the actual tag; add `-Repo owner/name` for a practice repository):

```powershell
pwsh -NoProfile -File tools/try-release.ps1 -Tag vX.Y.Z
```

The launcher downloads the zip and checksum, verifies SHA-256, extracts it, and launches with a new disposable notes folder and the Silver slot. It refuses if Silver is occupied. Use Ctrl+Alt+Shift+6 to show it and Ctrl+Alt+Shift+F6 for a new note. Try only disposable notes; do not change Storage or Start with Windows. Quit the trial from its own tray; keep the terminal open until it reports that the startup entry was restored. Review the same draft and publish it yourself when satisfied. Do not double-click the downloaded exe for this trial.

For a previously downloaded zip and checksum, use `-Zip <path> -Checksum <path>` instead of `-Tag`. The launcher preserves and restores the shared Start with Windows registry value after the process exits. A forced launcher termination can prevent restoration; avoid changing that setting. An app's Storage setting can select other folders, so leave it alone. `Program.cs` selects a separate instance and bypasses Documents migration when `ANTINOTEPAD_DATA` is set; `AppInfo.cs` maps Silver to the distinct `AntiNotepad-dev-silver` identity. `Native.cs` shows the startup setting is shared. These are process safeguards, not an enforcement that the owner tried the download or that an authorized publisher cannot change assets.

A local package check is `pwsh -NoProfile -File tools/package-release.ps1 -OutDir build/release-check`. It prints `Extracted zip self-test: PASS` after testing the extracted Production executable. Output is disposable and repeat runs replace the same version's zip and checksum.
