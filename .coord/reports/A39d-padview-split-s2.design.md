# A39d-padview-split Stage 2 design review

Verdict: accept (Claude design-reviewer, 2026-12-05, commit 8483cbd3). Cache logic identical to the removed static code; one cache per window shared by both panes; private pads isolated; no static cache left; cleanups behavior-neutral; new checks bite.

Minor, not blocking:
1. SelfTest/DocumentCache.cs:14 reads Note._live by reflection with `!`; a rename crashes instead of reporting. Null-check it.
2. UI/PadWindow.Navigation.cs:15 holds the window-wide Documents property only for the line limit; move it when PadWindow.cs is trimmed.
3. Private pads receive a cache they never use (MotionPreview, PadMotion, PadParts); harmless, as briefed.
