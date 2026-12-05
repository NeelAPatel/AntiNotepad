# A39d-padview-split-b2-r2 report

## Changes
- `product/AntiNotepad/Editor/Parts/LoadHint.cs`: no longer subclasses TextBlock. Added `public TextBlock View { get; } = new TextBlock();` (lines 11-14). Constructor (line 19+) and `ApplyLook`, `ApplyMargin`, `Update` now set the same properties on `View`. `HintText` unchanged. File kept as ISO-8859 with CRLF (byte-safe edit).
- `product/AntiNotepad/Editor/PadView.cs` line 137: `Children.Add(_hint.View);`.
- `product/AntiNotepad/SelfTest/PadParts.cs` line 30: casts `_hint` to `LoadHint` and takes `.View`.
- PadBoundaries, PadAnalysis, PadFolding: no edits needed (no hint reflection there).

## Checks
- Build (`dotnet build -o ../../build/A39d-r2-check`): 0 warnings, 0 errors.
- DESIGN line: `DESIGN dump 614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf 25400` (hash matches). `DESIGN-TOKENS 253656 values, 0 allowed`. No FAIL.
- SELFTEST: FAIL, not PASS. Only failing check: `contract pad-paste-pipeline`: "pad paste: The calling thread cannot access this object because a different thread owns it." This is in `SelfTest/PadPaste.cs` (untracked b2 file, not in this round's Files), not in the hint code. Not fixed here (out of scope). Not verified against the base tree, since switching branches is not allowed.
- Build dir `build/A39d-r2-check` deleted. Selftest output: `C:/Users/Neel/AppData/Local/Temp/claude/s/759675921457/scratchpad/r2-selftest.txt`.

## Paste test fix

- File: `product/AntiNotepad/SelfTest/PadPaste.cs` (test-only). Added `using Avalonia.Threading;`, removed the SynchronizationContext null/restore try/finally, added local `Wait(Task)` that pumps `Dispatcher.UIThread.RunJobs()` for up to 5 s, and replaced the five paste-task `GetAwaiter().GetResult()` calls and the `Task.WhenAll` wait with `Wait(...)`. Assertions and report text unchanged.
- Build: `dotnet build -o ../../build/A39d-r3-check`, 0 warnings, 0 errors.
- Selftest runs (fresh ANTINOTEPAD_DATA each): run 1, 2 and 3 all exit 0 and print `SELFTEST PASS`.
- `pad paste:` line: the harness prints a contract detail only on failure, so no `pad paste:` line appears on a pass. Evidence instead: no `contract pad-paste` failure line in any run, and `SELFTEST PASS`.
- Deleted `build/A39d-r3-check`.
