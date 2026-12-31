# A51-hover-helper-audit: findings for A51-hover-helper

Card: .coord/tasks/A51-hover-helper.md

Work folder: C:\Users\Neel\AppData\Local\Temp\A51-hover-helper-repro-1cef8d10bc7d48748433a287921d3233
Role: terra (gpt-6.1-terra medium), workspace-write. Never launch or kill AntiNotepad, switch, merge or commit.
Read `AGENTS.md`, then the item card `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.coord\tasks\A51-hover-helper.md`. First check whether backlog, lessons or an existing report already covers this.
Repro mode: write only inside this throwaway worktree, including build output and your own data folder; wrapper logs are separate. Stop after two failures or a stated lower limit. A blocked sandbox build is "could not run"; if no failures occur, say "sandbox does not show it". Do not write in the main checkout.

## Answer these (this is the Findings phase of `docs/loop.md`)
1. **Kind and why**: bug, feature, polish or process. What about today's behavior justifies the request?
2. **Now**: what the app does today in the area, with evidence (file:line, a probe or selftest result). For anything
   visible, say in plain words what the user would see on dev today. If dev already does what the Request asks, say so first.
3. **Reproduction (bugs)**: give an exact code path quoted step by step and use the selected mode for probes. If you cannot, say "not reproduced"
   and what you would need from the user. Do not guess a cause.
4. **Where**: the files that would change, their callers, and shared state, timers or caches the change can reach.
5. **Risk**: the riskiest part, and which gate in .claude/skills/next-task/phases.md ("Gates menu") would catch it.
6. **Tier**: confirm or raise the card's tier, with the reason.
7. **Recommendation**: the smallest change that meets the Request, the "After" state, the code tests and UI checks that
   would prove it, open scope questions for the user, and whether to split the item.

## Final message: the report
Your final message is the report; never write it to a file. Use sections 1-7 above, short, each claim with its evidence.
End with `READY: yes` or `READY: no - <what is missing>`.

## Also read
- `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.coord\research\advisor-ticket-review-2026-12-31.md`, sections "1. hover-helper" (S2 to S6) and "Settled". It is advice; check its claims against the code.
- `docs/ui-checklist.md` 10-15, 18-20 and 23; `UI/Controls/Buttons/RowButton.cs` (already follows properties).

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | How hover, press and disabled are decided today, control by control | A table: control, the events or properties it uses, lost-capture handled or not, disabled check, timing, forced preview states, with file:line. Controls outside `UI/Controls` are listed separately |
| 1 | A | 2 | terra:medium | Does any highlight stick today | A throwaway headless test (in `product/AntiNotepad.Tests` of the work folder) runs press, drag away, release and press then hide or detach the window on `UiButton`, the toast action button, and each other control it can build; report stuck or not stuck per case, with raw test output. Also say which cases headless cannot show |
| 1 | B | 3 | terra:medium | The shape of one shared state helper | Data shape and call site sketched for at least two shapes, with one recommended; the moved controls, the ones left alone and why; how selected plus hover, forced preview states, 83 ms reversal, keyboard press, press-and-hold and slider drag keep working |
| 1 | B | 4 | terra:medium | The check against hand-made hover wiring, and the tests | Where the check lives (self-test, xUnit or gate) with its starting list of files that only shrinks and the permanent toast pause exception; the test per moved control and how each is made to fail; what to pull out of `DeleteUndoJourney.cs` into a shared helper |

## Build notes
Set `AVALONIA_TELEMETRY_OPTOUT=1` and `DOTNET_CLI_USE_MSBUILD_SERVER=0`; build and test with `-p:NuGetAudit=false -p:UseSharedCompilation=false`; no network. If packages are missing or the build is blocked, say "could not run" and paste the error.
