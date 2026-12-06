# T30-headless-visual-selftest lens review

## Findings (proven)

1. [major] product/AntiNotepad/SelfTest/Visual.Rail.cs:131 - A slow first observation still fails a correct fade. Lines 117-126 pump before observing alpha, print `SLOW FRAME` for a gap over 60 ms, and append the delayed observation. If scheduling skips the fade and the first observation is rest, line 127 stops sampling and line 131 unconditionally rejects `samples[0].Alpha == 0`, even with `slowFrame == true`. Exact assertion trace: hover=28, samples=[200:0], slowFrame=true prints `SLOW FRAME 200 ms` and then reports `exit fade missing or invalid`; the stall exemption at lines 133-136 is unreachable. An 83 ms transition (SettingsSidebar.cs:59, MotionTokens.cs:14) can finish between observations; this trace does not establish a missing transition. This violates the requested loaded-machine reliability and diagnostic-only slow-frame rule. b5 fixes late completion and skipped later intermediates, but retains this first-observation case. Smallest fix: treat a first rest observation following a slow gap as insufficient sampling, and retry a bounded number of times; preserve failure for an immediate snap observed with adequate sampling. If all attempts stall, report scheduling insufficiency rather than blaming the product transition. This is a source-path proof, not a reproduced runtime failure.

## Behavior changes check

Report's list vs the diff: matches the final retained checks described in b1-b5 and the card. Product behavior/look code, runner implementation, exit-code handling, project files, and packages are untouched. The only new contract entry points are the two `RunExistingCheck` registrations at Contracts.cs:411-412. `VisualPixel` calls `VisualPixels` for the opaque readback check; the rail calls `VisualPixels` for both pixels from one render. No existing shared signature changed.

The 1 s hit poll uses `Stopwatch` and waits for the expected button or its descendant, not just a non-null hit (Visual.Rail.cs:63-67). It remains a bounded readiness check, not a guarantee under arbitrary load. Pixel comparisons use the requested 8/255 per-channel tolerance and a separate selected/rest difference threshold (lines 94-104). Every explicit assertion message names a plausible repair; missing sidebar/face cases now have actionable diagnostics. Exceptions are still reported as raw messages by Contracts.cs:565-575.

For assertion failures, early returns, and exceptions inside the rail try, the finally restores `Anim.Reduced` and `FrameDriverForTesting` before attempting window close (lines 140-145). The outer using disposes the fixture afterward: UI.cs:111-128 releases editors, stops Pad timers, restores the pre-fixture Reduced value, disposes the log, and attempts temporary-folder deletion. SettingsWindow.cs:121 clears content and releases preview resources on normal close. Constructor failures before the rail try and swallowed close exceptions prevent claiming unconditional window cleanup; see risks.

## Scope and plan check

In plan: `git diff dev...HEAD -- product docs` changes exactly SelfTest/Visual.Probe.cs, SelfTest/Visual.Rail.cs, SelfTest/Contracts.cs, and docs/dev-loop.md (197 additions). No unrelated checks, extra control family, new dependency, product hook, or runner change. Existing settings-rail-edges coverage remains unchanged and checks both chrome sizes; the new rail row adds gaps, hit area, exit fade, and rest/selected/hover pixels.

The briefs record the shown non-activated window (b2), longer observation period (b3/b5), and tolerance/same-render readback refinements (b4). The card discloses that the reusable host/press helper in Plan step 1 was not delivered: hosting and enter/exit pumping live in Visual.Rail.cs, while Visual.Probe.cs supplies readback only. No press check was added. These are documented omissions, not unrelated additions. The card also discloses the overlay proof replacing the ineffective tint-only mutation and excludes enter-fade and startup-stall coverage. b5's report claims the rework applied, but the timing guarantee remains incomplete as finding 1 shows.

## Unproven risks

- Visual.Rail.cs:29-33 constructs SettingsWindow before entering its try; partial constructor failure has no rail-owned window cleanup. No concrete throwing constructor path was reproduced.
- Visual.Rail.cs:144 suppresses Close exceptions and closes only a visible window; globals and fixture restoration still proceed, but successful window/resource release is not verified on those paths.
- Visual.Probe.cs:26-33 returns premultiplied RGB bytes as Color, while Visual.Rail.cs:90-92 composes as straight-alpha RGB. The tolerance covers reported pilot samples; it does not validate the arithmetic generally for translucent backgrounds.
- Visual.Rail.cs:41 still uses SingleOrDefault, which throws on duplicate sidebars; other setup/cast/readback exceptions also bypass the explicit repair messages. Those paths were not exercised.

## Checks run

- Read the card, briefs/reports b1-b5, review brief, archived r1 review, lens-review skill, all changed hunks, and relevant fixture, sidebar, window lifecycle, motion-token, existing edge-check, and contract-wrapper source.
- `git diff --stat dev...HEAD -- product docs` and full diff: four planned files, 197 additions.
- `git diff --check dev...HEAD -- product docs`: passed.
- `git status --short` before writing this report: clean. No product files or git metadata edited.
- No build, selftest, executable, window launch, input, or runtime probe run. No build artifacts were present under build to inspect. Card/report runtime results are prior implementer evidence and were not independently verified here.

VERDICT: rework
