# A46d-old-notes-check lens review

## Findings (proven)
1. [major] `product/AntiNotepad/SelfTest/UpgradeV080.cs:43` - A renamed cleared shortcut can regain its default key and still pass. If the `new-note` definition is renamed while retaining its action and default Ctrl+N, `ShortcutMap.Refresh` looks up the new ID, misses the saved `new-note` override, and installs the default (`UI/Shortcuts.cs:98-100,126-132`). `GetLabel("new-note")` returns empty for the now-unknown ID (`UI/Shortcuts.cs:155-158`), so this check accepts it; the stored override still compares equal and the other routes do not test this action. The same happens on reload. This violates card lines 28 and 46: check custom shortcuts and ensure a cleared one has no key. Require the expected definition and action to exist and verify that the action has no effective route, including its default key.

## Pending rows
- `product/AntiNotepad/SelfTest/UpgradeV080.cs:100`: A later compatible saved field on a note or the store makes the comparison fail on object count even when every old value survives. Card line 46 explicitly requires equal count and exempts only new settings, so broadening this is outside the approved criteria.

## Behavior changes check
Matches: the added selftest runs a storage and shortcut check using disposable folders; no changed public product contract or visible behavior was found.

## Scope and plan check
In plan: all four diff files are listed on card lines 73-77. The cleared-shortcut check falls short of card line 46 as described above. No unrelated hunks or unlisted plan deviations found.

## Unproven risks
- None identified beyond the proven and pending items.

## Checks run
- Read the card, implementer and gate reports, complete product/docs diff, surrounding storage, note and shortcut code, and contract caller. Findings are based on the exact code paths; no build, selftest, or probe was run in this review.
- The sample uses explicit CRLF/LF body strings, offset-bearing dates compared as instants, and runtime-relative Trash dates; no date, time-zone or source-line-ending failure was proven.
- Gate report records build, selftest, tests, and format passing; these were not independently rerun.
VERDICT: rework
