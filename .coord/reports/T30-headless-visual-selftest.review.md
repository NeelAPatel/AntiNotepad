# T30-headless-visual-selftest lens review

## Findings (proven)

None. The current diff contains no proven blocker or major defect. The archived r2 finding is resolved: Visual.Rail.cs:131 now guards the first-at-rest rejection with `!slowFrame`.

## Behavior changes check

Report's list vs the diff: matches the final retained coverage described by the card and b1-b5. The product/docs diff changes only SelfTest/Visual.Probe.cs, SelfTest/Visual.Rail.cs, SelfTest/Contracts.cs and docs/dev-loop.md. Product behavior/look implementation, runner implementation, exit codes, project files and packages are untouched. Contracts.cs:411-412 adds two checks through the existing RunExistingCheck wrapper; no shared signature changes. VisualPixel delegates to VisualPixels; the readback check and rail check are their only callers.

Determinism review:

- Visual.Rail.cs:63-67 polls using Stopwatch for up to 1 s, requiring the expected button or a visual descendant. A non-null unrelated hit no longer ends readiness polling. The outside point is then checked against every sidebar button.
- Lines 111-136 observe the exit fade until rest or 1 s. A normal run requires a positive hover alpha, non-increasing observations, an intermediate value and final rest. Gaps over 60 ms print SLOW FRAME and waive the first-at-rest/intermediate requirements. Source trace: hover=28, samples=[200:0], slowFrame=true passes the fade assertions and prints the skipped-intermediate diagnostic. On an adequately sampled snap, samples=[20:0], slowFrame=false fails with the transition repair hint. SLOW FRAME itself never sets an error. Increasing alpha or failure to reach rest still fails, including on a slow run.
- Lines 85-104 read backdrop and face from one render, apply the requested 8/255 per-channel tolerance, and separately require selected/rest to differ by at least 6 in one channel. The rounding rationale is documented. This is pilot coverage, not general validation of translucent pixel arithmetic.
- The 1 s readiness/fade bounds and fixed settling pumps cannot guarantee success under arbitrary scheduler starvation. The card's three PASS runs and timing/proof results are prior implementer evidence, not independently reproduced here.

Cleanup review: assertions, missing-control early returns and exceptions inside the try all reach Visual.Rail.cs:140-146. Both animation globals are restored before best-effort window close. The outer using disposes DataSafetyFixture afterward, including on exceptions. UI.cs:111-128 releases both editors, stops Pad dispatcher timers, restores the pre-fixture Reduced value and disposes the log; temporary-directory deletion is best effort. The inner saved Reduced value is the fixture's value, while fixture disposal restores the original caller value. NotesSession owns no disposable resource. Visual.Probe.cs:24-27 scopes bitmap, writable copy and framebuffer with using. Normal SettingsWindow close clears Content and releases its preview (SettingsWindow.cs:121). Exceptional construction/close limits are listed below; unconditional successful close cannot be claimed from this code.

Every explicit new assertion/setup failure text names a plausible repair: sidebar host, row face, gap token/spacing, hit bounds/inset/overlays, wash/tint/composition, transition/timing token, or framebuffer copy. Unexpected exceptions still flow through the unchanged wrapper's raw exception message (Contracts.cs:565-575).

## Scope and plan check

In plan: four product/docs files, 197 additions; no unrelated hunks, extra control family, package, product test hook, runner change or extra feature check. The readback capability check supports the planned helper. Existing settings-rail-edges remains unchanged and covers both chrome sizes; the new rail row adds gaps, hit area, exit fade and rest/selected/hover pixels.

The briefs document the shown non-activated window (b2), relaxed observation deadline (b3/b5), 8/255 tolerance and same-render readback (b4), and hit readiness/cleanup rework (b5). The card discloses Plan step 1's omission: there is no reusable host/press helper; hosting, pumping and enter/exit events live in Visual.Rail.cs, while Visual.Probe.cs supplies readback. No press or enter-fade assertion was added. The ineffective tint-only mutation was replaced by an overlay proof, also disclosed on the card. These are recorded omissions/refinements, with no additions outside the pilot scope.

## Unproven risks

- Visual.Rail.cs:27-33 constructs the fixture/window before the rail try; partial constructor failure has no rail-owned window cleanup. No concrete constructor failure was exercised.
- Visual.Rail.cs:144 suppresses Close exceptions and closes only a visible window; globals/fixture disposal proceed, but successful window release on a throwing close is unverified.
- Visual.Probe.cs:26-33 reads premultiplied RGB bytes as Color, while Visual.Rail.cs:90-92 composes as straight-alpha RGB; the reported pilot tolerance does not establish correctness for other translucent backgrounds.
- Visual.Rail.cs:41 uses SingleOrDefault, which throws for duplicate sidebars; indexing, casts and pixel readback can also bypass repair-specific messages through the existing exception wrapper.
- A stalled run may pass a missing transition when its only observation is rest; the explicit slow-frame exemption trades regression sensitivity for loaded-machine tolerance.

## Checks run

- Read the card, briefs/reports b1-b4 plus b5, review brief, lens-review skill, current changed files and relevant contract, fixture, window, sidebar, motion and existing edge-check source. Compared the archived r2 finding against current source.
- git diff dev...HEAD -- product docs: exactly the four planned test/docs files; 197 additions.
- git diff --check dev...HEAD -- product docs: passed.
- git branch --show-current: T/T30-headless-visual-selftest. Initial git status --short: clean.
- Source-path analysis only; no build, selftest, runtime probe, executable launch or input performed. No build outputs were present to inspect. Product files and git metadata were not edited.

VERDICT: accept
