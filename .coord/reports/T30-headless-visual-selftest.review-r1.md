# T30-headless-visual-selftest lens review

## Findings (proven)
1. [major] product/AntiNotepad/SelfTest/Visual.Rail.cs:102 - Slow scheduling can fail a correct fade despite the diagnostic-only slow-frame requirement. Each Pump sleeps and runs dispatcher jobs before sampling (line 70); lines 108-109 print SLOW FRAME and retain the delayed sample, then lines 113-115 reject a skipped intermediate value or a final observation after 300 ms. Exact assertion trace: with hover=28, samples [30:28,61:18,360:0] are non-increasing, contain an intermediate value, and finish at rest, but print SLOW FRAME 299 ms and fail solely because the last observation is late. A delay that skips directly to rest also fails the first-sample/intermediate assertions. Neither observation establishes a broken 83 ms transition (SettingsSidebar.cs:59; MotionTokens.cs:14). Suggested smallest fix: distinguish insufficient sampling caused by a slow gap from an observed transition defect, and retry the exit measurement a bounded number of times when sampling is inadequate. Keep missing-transition failures on adequately sampled attempts; report exhausted scheduling retries explicitly instead of blaming Transitions. Three normal reported passes do not establish loaded-machine reliability.
2. [minor] product/AntiNotepad/SelfTest/Visual.Rail.cs:43 - Not every failure names a plausible fix. If a rail refactor removes the Border with Height == SettingsTokens.SidebarRow, First throws "Sequence contains no matching element"; Contracts.cs:565-575 catches it and returns only "visual rail: " plus that exception message. The intended capability failure therefore lacks the requested repair hint. The Single lookup at line 41 has the same diagnostic gap. Suggested smallest fix: explicitly validate the sidebar and face lookups and report which structure to restore/check.

## Behavior changes check
Report's list vs the diff: matches the retained test-only changes described across b1-b4 and the card's final Check. No product behavior/look implementation, runner implementation, exit-code handling, or package/project file changed. Contracts.cs adds only visual-rail and visual-readback registrations; their sole entry paths are RunExistingCheck wrappers. VisualPixel calls VisualPixels for the opaque readback check; the rail uses VisualPixels directly for two pixels from one render. No shared signature changed.

Cleanup on ordinary assertion failures and exceptions inside the try is present: the rail finally closes a visible window and restores Anim.Reduced and FrameDriverForTesting. The using fixture then restores the pre-fixture Reduced value, releases editors/stops timers, disposes its log, and attempts temporary-folder deletion (SelfTest/UI.cs:110-127). NotesSession owns no disposable resource. This does not prove unconditional cleanup if window.Close itself throws; see risks.

All explicit errors.Add messages and the readback result include a plausible fix; setup exceptions are the exception identified in finding 2.

## Scope and plan check
In plan: dev...HEAD -- product docs contains exactly SelfTest/Visual.Probe.cs, SelfTest/Visual.Rail.cs, SelfTest/Contracts.cs, and docs/dev-loop.md. No unrelated hunks, extra control family, new dependency, product hook, or runner change. Existing settings-rail-edges coverage remains unchanged and covers both chrome sizes; the new row adds gaps, hit area, exit fade, and three pixel states.

The briefs document the implementation refinements: a shown non-activated window instead of an off-screen host (b2), 300 ms fade observation instead of the original short deadline (b3), and 8/255 channel tolerance plus same-render backdrop and selected/rest separation (b4). Tint-only mutation cannot change the hit result; the card discloses the substituted overlay proof. The reusable host/input helper and press path described in Plan step 1 were not delivered: hosting and enter/exit pumping are local to the rail check, and Visual.Probe.cs supplies readback only. These are omissions, not unrelated additions. Enter-fade coverage was optional in b3 and is explicitly excluded in the card's Check.

## Unproven risks
- Visual.Rail.cs:53-54 polls only while the inside hit is null, using UTC rather than a monotonic timer; a stale non-null ancestor stops polling before the expected button is ready. Loaded-machine behavior was not exercised here.
- Visual.Rail.cs:122 closes before restoring globals, and only when IsVisible; a throwing Close can bypass FrameDriverForTesting restoration, while failure before visibility can skip Close. No concrete throwing close path was reproduced.
- Visual.Probe.cs:26-33 reads premultiplied RGB bytes into Color, while Visual.Rail.cs:78-80 composes as straight-alpha RGB; the documented 8/255 allowance covers the reported pilot samples but is not a general validation of translucent readback arithmetic.

## Checks run
- Read the item card, briefs b1-b4, reports b1-b4, review brief, lens-review skill, all changed hunks, SettingsSidebar and relevant fixture, animation, window lifecycle, and contract-wrapper code.
- git diff --stat / git diff dev...HEAD -- product docs: four planned files, 177 additions; no behavior implementation or package change.
- git diff --check dev...HEAD -- product docs: passed.
- git status --short before writing this report: clean.
- No build, executable, selftest, window launch, input, or runtime probe run. Assertions above are source-path proofs. Earlier selftest/proof results are attributed to the reports/card and were not independently rerun. No build output was available under build to inspect.

VERDICT: rework
