# A40j-hover-exit-fade lens review

## Findings (proven)
None.

## Behavior changes check
Report's list vs the product diff: matches.

- `Program.cs:107` installs the same `Dispatcher.UIThread.UnhandledException` handler through `AfterSetup`, before the desktop lifetime starts (`:114`). Its body remains `log.LogCrash(e.Exception)`; it does not mark exceptions handled. After setup, dispatcher exceptions retain the same logging and termination behavior. `RuntimeLog.cs:40` still writes the crash and flushes it; the runtime-log selftest passed all five checks. This is source-path verification plus logger verification, not a live fatal-dispatcher exception experiment.
- From process start until this callback, the dispatcher-specific subscription is absent. No UI dispatcher work is started by the inspected pre-builder application path, so no dispatcher exception is expected in that interval. Synchronous startup/setup failures retain the AppDomain handler (`Program.cs:34`), once registered. Existing limits remain: failures before that registration lack this crash handler, and `RuntimeLog.Write` discards messages until the first `SetHome` (`Program.cs:57`). Moving the UI hook does not remove the AppDomain path or provide a new early-log destination.
- No early dispatcher access found in `Main`, `RunApplication`, or their inspected startup dependencies, including initializers: `Store`/`StoreData`, `SettingsService`, `Settings`, `Note`, search cache, `SingleInstanceService`, `NotesSession`, `RuntimeLog`/`BackgroundLog`, `AppLaunch`, `AppInfo`, migration/location helpers, Welcome and Showcase. Store initialization uses plain data, JSON, collections and file work; the other named services do not initialize an Avalonia dispatcher. `Timers` has an instance dispatcher timer, but startup does not construct it before the builder.
- Single-instance callbacks can arrive early, but `StartupRequestLatch.Request` only records pending flags while `_ready` is false (`Program.cs:161`). Dispatcher-posting delegates run after `Attach`, reached from framework initialization (`:246`), so these callbacks do not defeat the fix.
- Both checks are registered only in `SelfTest/Contracts.cs:46`; `Run.cs` is unchanged. `Startup.cs:75` restores both statics it sets (`Anim.Reduced`, `Anim.FrameDriverForTesting`) in `finally`, including failure paths. The startup guard fails against the old source and passes against the new. As explicitly planned, the hover capability check already passes on the old control code; it is not the startup regression guard.

## Scope and plan check
In plan. The complete product diff contains only the five-line hook relocation, six contract registration lines and the new 77-line `SelfTest/Startup.cs`. No control, token, curve, paint helper, Settings layout or motion implementation changed. No shared method signature or caller contract changed. The process-lifetime event subscription retains its existing lifetime and captured logger.

## Unproven risks
- The startup source guard does not recursively inspect dependencies or static initializers; the dependency review above covers the current code, not future additions.
- Fake animation frames verify interpolation, not real dispatcher cadence or elapsed button duration; list/menu durations are checked structurally. The card records separate live before/after cadence evidence and the user's hand-test pass; neither was repeated in this offline review.

## Checks run
- Confirmed branch `refactor/A40j-hover-exit-fade`; reviewed card F4c, Plan and Check, b1 brief, implementer report, full `git diff refactor/A40-ui-library...HEAD -- product`, surrounding code and startup callbacks.
- Offline build: `AVALONIA_TELEMETRY_OPTOUT=1 dotnet build product/AntiNotepad/AntiNotepad.csproj --no-restore -o build/A40j-hover-exit-fade-review/out -p:DirectoryBuildPropsPath=<absolute review.props> -nodeReuse:false` — succeeded, 0 warnings, 0 errors. Review-only props redirected intermediate outputs into the review folder, keeping product files read-only.
- `dotnet build/A40j-hover-exit-fade-review/out/AntiNotepad.dll --selftest` — exit 0; `RUNTIME LOG 5 checks`; `CONTRACTS: 100 rows, 98 pass, 1 manual, 1 deferred`; `SELFTEST PASS`.
- Replayed the guard's index/order logic and exact hook regex (extracted from `Startup.cs`) against `git show refactor/A40-ui-library:product/AntiNotepad/Program.cs` and the current source, without replacing any product file:
  - Old: `pass=False; early Dispatcher reference=True; AfterSetup crash hook=False; startup order=True`.
  - New: `pass=True; early Dispatcher reference=False; AfterSetup crash hook=True; startup order=True`.
- Checked installed Avalonia 12.1.4 XML documentation for `AfterSetupCallback` and `Dispatcher.UnhandledException`. No network lookup or window launch.
- `git diff --check` passed; no working-tree product diff. Review processes exited; the review build folder was deleted. Preserved the independently arriving item-card edit.

VERDICT: accept
