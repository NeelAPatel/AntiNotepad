# A40d-toggles-inputs-r2: review (Claude reviewer, Sonnet, read-only)

Own Release build 0 warnings, `--selftest` PASS (70 rows, 68 pass, 1 manual, 1 deferred), strict contrast 4.520:1 text and 3.001:1 marks.
- r1 finding 1 fixed (`TogglePaint.cs:34-39`: label judged on the resting tint only; callers pass no wash). r1 finding 2 fixed (no `decorative: false` left in `UI/Controls`; `Anim.Run` default snaps under reduced motion).
- Strict off equals the lab raw values for field border, slider track, placeholder, readonly text, tick labels, segment labels, switch border and knob, accent marks (file:lines in the reviewer message); direct `EnsureOn` calls that bypass `ControlContrast` are lab-identical (tick lines, focus underline, stepper chevrons, field icon, focus rings). Not compared: the `NumberField.cs:49` error hint.
- Experimental page: defaults lab and 32, clamping, persistence, live apply at both `Anim.Reduced` sites, last in the list, library controls, nothing in ShowResident/HideResident; no ordering hazard; 40 px fits the 40 px top row.
- Plan bounds: out-of-Files edits small and declared; no change to show/hide, SearchOverlay, palettes, other settings keys.
Minors: two style slips (a missing space in `SettingsService.cs:80`, two statements on one line at `PadWindow.cs:77,644`); preview TextField left aligned, not pinned to the lab width; 40 px `_meta` shrink and ring clipping unverified live; open preview controls do not recolor until rebuilt.
VERDICT: accept
