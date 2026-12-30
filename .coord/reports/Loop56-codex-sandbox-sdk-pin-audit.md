## 1. Kind and why

**Process.** App-item Codex runs can be blocked from building in the sandbox, limiting their ability to check changes. Loop55 recorded a named-pipe denial with SDK 11.0.101 and a successful sandbox build and selftest with 10.0.405. The backlog already captures this request; Loop55 is the existing investigation. [Pending item](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/pending.md:27>), [Loop55 results](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tasks/Loop55-findings-offload.md:88>)

## 2. Now

This is a development-process issue, with no requested visible app change. The current checkout selects **11.0.101**: the read-only `dotnet --version` probe returned that version, and both 11.0.101 and 10.0.405 are installed.

The existing instructions pin **throwaway reproduction worktrees** to 10.0.405; ordinary item build runs are not given that instruction. The wrapper runs Codex in the selected work directory. [Repro instructions](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/skills/next-task/SKILL.md:59>), [wrapper](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tools/codex-run.sh:26>)

Loop55’s successful comparison used `codex sandbox`; it explicitly says **no real Codex model run with 10.0.405 has been done**. [Loop55 results](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tasks/Loop55-findings-offload.md:91>)

## 3. Reproduction

**Not reproduced in this read-only audit.** No build or app was run. The recorded Loop55 sequence is: sandboxed build → `MSB3883` named-pipe denial → selftest not run; a later sandbox comparison with 10.0.405 built and ran the deliberately failing selftest. That supports a workaround, but does not establish why SDK 11 fails or prove the complete model-run workflow. [Loop55 results](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tasks/Loop55-findings-offload.md:88>)

A throwaway, approved workspace-write model run is needed to confirm the proposed workflow end to end.

## 4. Where

The smallest likely change is to the app-item launch/build instructions, including [docs/agents.md](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/docs/agents.md:91>) and, if automation is chosen, the [Codex wrapper](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tools/codex-run.sh:26>) and its [preview](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/tools/codex-preview.ps1:66>). The exact files depend on whether the pin is manual or automated.

A `global.json` in an item worktree also affects other `dotnet` commands run from that worktree, including its [gate](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/gate.ps1:304>) and [dev build](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/dev.ps1:683>). A committed repository pin could reach [install publishing](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/tools/install.ps1:218>) and CI, whose workflows currently request `10.0.x`. No product timers or app state need change.

## 5. Risk

The main risk is a temporary pin leaking into a commit or affecting builds outside the Codex run. The **scope gate** can catch an unplanned tracked file, and the Medium-tier **fresh Codex review** can check cleanup, failure paths and behavioral coupling. Neither alone proves what SDK a real sandbox run selected; that needs an explicit probe. [Gates menu](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/skills/next-task/phases.md:50>)

## 6. Tier

**Confirm Medium, Small**, as recorded in the backlog. The change affects shared build workflow and requires checking isolation and cleanup; it does not require a product or UI change. [Pending item](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.coord/pending.md:27>)

## 7. Recommendation

Trial an **uncommitted, temporary 10.0.405 pin scoped to the item worktree**, with explicit cleanup and a check that it cannot overwrite an existing `global.json`. Do not commit a repository-wide pin. First prove the approach in one real Codex app-item run; automate it only if that proof supports doing so.

**After:** an app-item Codex run reports the selected SDK, builds and runs its offline selftest in the sandbox; the temporary pin is removed on success and failure, and ordinary checkout, install and CI SDK selection remain unchanged.

Prove it with a real workspace-write model run: check `dotnet --version`, offline build and `--selftest`; exercise cleanup on a failed run and refusal when a pin already exists; compare SDK selection outside the scoped run. Run the normal offline gate and Medium-tier review. No UI hand test is needed for this process-only change.

The plan should ask whether the user wants a **documented manual pin** or **automatic launch/cleanup**, and whether a missing 10.0.405 should stop the run with an actionable message. Keep this as one item.

READY: yes