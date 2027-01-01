## 1. Kind and why

**Process, with a tooling bug to verify.** The request addresses missed formatting, ambiguous self-test instructions, unverified planning claims, and a reported `dotnet test` invocation that exits successfully without running tests. The backlog already covers all four changes and both absorbed ideas ([pending.md:11](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/pending.md:11>)). Lessons record the self-test wording ambiguity and missed script/format checks ([lessons.md:12](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/lessons.md:12>), [lessons.md:21](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/lessons.md:21>)).

## 2. Now

- The wrapper’s `finish_run` writes an exit event and result; it does not check formatting ([codex-run.sh:88](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tools/codex-run.sh:88>)). The gate separately checks changed product C# lines, discounting matching lines moved into new files ([gate.ps1:419](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/gate.ps1:419>)).
- `global.json` has no test-runner selection ([global.json:1](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/global.json:1>)). The gate already builds and runs the test executable directly and rejects zero tests ([gate.ps1:366](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/gate.ps1:366>)).
- The item template both requires `--selftest` and says never to launch AntiNotepad ([item.md:81](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/templates/item.md:81>)); the findings template has the same unqualified ban ([findings.md:6](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/templates/findings.md:6>)). `docs/agents.md` also places the ban beside its self-test instruction ([agents.md:90](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/docs/agents.md:90>)).
- Planning requires cheap checks for unshown behavior, but its Plan review instruction does not explicitly require each platform or library claim to cite a probe or say “guess” ([planning.md:15](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/docs/planning.md:15>), [planning.md:23](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/docs/planning.md:23>)).

This item changes the development process; no visible app change is requested.

## 3. Reproduction

**Zero-test `dotnet test`: not reproduced in this read-only audit.** The card records a prior throwaway-copy observation, but source alone does not establish the CLI’s execution path or exit status. The item chat should capture the exact pre-change command, output and exit code in a disposable copy, then repeat after the configuration change, including a filter that matches nothing. No user action is needed if that probe is available to the chat.

The wrapper omission is established by the code path: a normal or failed completed run calls `finish_run`; `finish_run` writes the wrapper exit event, then calls `write_result`, with no format check ([codex-run.sh:88](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tools/codex-run.sh:88>), [codex-run.sh:141](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tools/codex-run.sh:141>)). Some limit-handling exits bypass it.

## 4. Where

Likely changes: [.coord/tools/codex-run.sh](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tools/codex-run.sh>), a shared extraction of the format classification currently in [tools/gate.ps1](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/gate.ps1:432>), [global.json](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/global.json>), the two templates, and [docs/agents.md](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/docs/agents.md>) and [docs/planning.md](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/docs/planning.md>). Supporting script checks may also need files.

The wrapper calls `codex-feed.ps1` for results and uses a pre-run file snapshot ([codex-run.sh:66](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tools/codex-run.sh:66>)). Format classification reaches both product and test C# projects and compares against the base and removed-line set ([gate.ps1:435](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/gate.ps1:435>)). No app timer or UI state is implicated. `global.json` already falls through as an app input, though its explicit self-test lacks that case ([app-inputs.ps1:8](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/app-inputs.ps1:8>)).

## 5. Risk

The highest risk is **changing files or masking failures after a Codex run**, particularly when a new file contains moved lines, a run fails, or a formatter fails. Extraction could also change the gate’s existing Format results. Use the **gate’s Format and Scope checks**, regression probes for the shared classification, and the **Medium-tier fresh Codex review** for coupling and missed paths ([phases.md:50](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/skills/next-task/phases.md:50>)). CI skips Format, so it cannot replace the local comparison ([gate.ps1:422](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/gate.ps1:422>)).

## 6. Tier

**Raise Low to Medium**, as the card anticipates: the wrapper affects Codex runs and can mutate work after execution, while shared gate logic affects subsequent checks. Medium adds the separate Codex review and its associated time and cost ([loop.md:23](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/docs/loop.md:23>)).

## 7. Recommendation

Keep the four requested changes together if the user accepts a linear item; they are independently shippable, so offer split or linear at Plan as required by [planning.md:23](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/docs/planning.md:23>). Extract and reuse the existing classification, constrain automatic whitespace fixes to eligible new files, and report all other outcomes without changing Codex’s exit code. Clarify the disposable-data self-test exception and add the requested planning rules.

Prove the after state with disposable fixtures covering new, old and moved-line files; read-only and failed formatter runs; unchanged gate Format results; pre/post `dotnet test` counts and empty-filter exit; `global.json` app-input classification; the local gate, release packaging without publishing, and CI after merge. Review the old A51 “capture loss means off” claim against the new Plan rule. No UI hand check is needed for these process changes.

Resolve at Plan whether “any run” includes usage-limit and other early exits that currently bypass `finish_run`, and define how to detect changes made by the run versus pre-existing work. The current request’s pass cases do not settle those boundaries.

**READY: no -** The pre-change zero-test behavior and exact invocation need a disposable probe before treating that bug as reproduced.