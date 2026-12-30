# Building with AI

AntiNotepad is a Windows scratchpad I use, and it is how I am learning to build software with AI agents. AI agents write the app's code. I decide what gets built, approve each plan, and test the result by hand.

This page tells that story: how a change gets made, one real bug from start to finish, and what I got wrong along the way. The rules themselves live in the linked files, so if this page and a linked file ever disagree, trust the file.

## The app, briefly

You press a hotkey, a translucent pad appears, you type, and it goes away again. Show speed is the top priority, so the pad is built once and kept ready instead of being created each time. It is written in C# on .NET 10 with Avalonia.

| If you want to see | Look at |
|---|---|
| How the code is divided and what each part may use | [Architecture](architecture.md) |
| Every feature, who owns it and how well it is tested | [Feature register](feature-register.md) |
| How fast it opens, and how I measure that | [Speed baseline](speed-baseline.md) |
| The code | [product/AntiNotepad](../product/AntiNotepad/) |
| Design choices I have settled | [Decisions](decisions.md) |

## Who does what

- **Me:** I ask for changes, approve plans, test by hand, and decide what gets merged and released.
- **Claude:** investigates, writes the plan, briefs Codex, checks the result and talks to me.
- **Codex:** writes the product code. A separate Codex run reviews riskier changes. [Agent roles](agents.md) has the current setup.
- **Scripts:** do the checks that should not depend on an agent's word. The [gate](../tools/gate.ps1) builds the app, runs its self-tests and fails if a change touched files outside the approved plan.

## How one change happens

```mermaid
flowchart LR
  A[Request] --> B[Findings] --> C[Plan] --> D{I approve}
  D --> E[Build] --> F[Check] --> G[Hand test] --> H[Merge to dev]
  F -. problem found .-> E
  G -. problem found .-> E
  H --> I{I release} --> J[main]
```

Each change has one [card](../.coord/templates/item.md) that grows as it moves: my request in my own words, what the app does today, the plan, my approval, the check results and my hand test. Riskier changes, such as anything that saves notes, get more review than a wording fix. The full process is in [the loop](loop.md).

`dev` is where finished changes collect. `main` is for releases only, and nothing reaches it without my go. A version tag then [builds, self-tests and publishes](../.github/workflows/release.yml) the download.

## One real example: the hover that snapped

In December I noticed that button highlights did not fade when the mouse left. They hung for a moment, then snapped off. The same controls looked right in the small test app where I had approved the design.

1. **Findings.** The easy guess was a bad animation curve, but the test app used the same curve and looked fine. Claude measured the time between frames and found gaps of 112 to 221 ms, even with nobody touching the app. It then switched parts of the startup off one at a time until the gaps went away.
2. **Cause.** One line that logs crashes ran too early, before the window system was ready. That slowed every animation in the app to about 5 to 9 frames per second. It had been there since at least October 23, so released versions had it too.
3. **Plan.** Move that line later. Add a self-test that fails on the old order. Change no colors, timings or curves.
4. **Build and check.** Codex made the change. The new test failed before the fix and passed after it. In the same measurement, slow frames went from 17 or 18 out of 40 to none.
5. **Hand test.** I compared the app with the test app side by side, and it passed.
6. **Release.** It shipped in v0.8.0.

You can read the originals: the [card](../.coord/tasks/A40j-hover-exit-fade.md), the [brief Codex received](../.coord/tasks/A40j-hover-exit-fade-b1.md), its [report](../.coord/reports/A40j-hover-exit-fade.md), the [independent review](../.coord/reports/A40j-hover-exit-fade.review.md), and the [startup test](../product/AntiNotepad/SelfTest/Startup.cs) that guards it now.

I like this one because the request was about a hover and the cause was nowhere near it. Without measuring, we would have adjusted the curve and kept the bug.

## What I learned

### Check what the app does today before planning

I asked for a [split view fix](../.coord/tasks/A53-split-divider-height.md), and only the hand test showed that `dev` already did what I wanted. Every card now has to record today's behavior first.

### Reproduce a bug before fixing it

A [link click fix](../.coord/tasks/A54-link-hover-click.md) was built without anyone seeing the bug happen, and the first round fixed nothing. Now a bug needs a reproduction before it gets a plan.

### Passing tests are evidence, not proof

The [save delay setting](../.coord/tasks/A21-save-delay-setting.md) passed its automated checks and still failed my hand test twice. A blank note claimed it was "Saved just now", and later the saved label stopped counting. I only saw that by using it.

### Compare the build with the design side by side

A screen can look right on its own and still be off. The hover bug above only became obvious next to the approved version. Visible changes now start as a small mockup that I approve before the real build.

### Know what an agent cannot do

On the [roadmap page](../.coord/tasks/T1-roadmap-overview.md), Codex kept trying to start web servers that its sandbox does not allow, and I had to stop it. Codex now gets offline work only, and anything needing a browser or the running app happens elsewhere.

### A cleanup needs as much care as a feature

During one [cleanup](../.coord/tasks/Loop4-retro-fixes.md), an agent deleted a folder of tracked reports. Git brought them back at once. That is a good reason to commit often and to look before deleting.

### "Ready" has to be checked by a script

A change was once called ready although its review had been skipped. A [single ready check](../.coord/tasks/Loop27-one-ready-check.md) now looks for the missing pieces, so I do not rely on a confident sentence in a chat.

### Decide when to stop reviewing

Each review found something, each fix gave the next review something new, and some work went around several times. [Stop rules](stop-rules.md) now say which findings count and when to go back to the plan instead of patching again.

### More process is not better process

I kept adding rules after mistakes until the process itself became work. Now a new rule has to name the repeated failure it removes. I also learned to write each rule in one place: this project had a wiki that repeated the main docs, and it went out of date within weeks. This page replaced it.

The raw list, including the small and embarrassing ones, is in [lessons](../.coord/lessons.md) and the [older lessons](../.coord/lessons-archive.md).

## How the process changed

| When (2026) | What changed |
|---|---|
| October 18 | First tagged version, v0.1 |
| October 22 to 23 | The app was rebuilt and renamed AntiNotepad |
| October 29 | [Loop v3](../.coord/tasks/Loop1-process-v3.md): written phases, a coding standard and a glossary. I also rewrote the project's Git history that day. |
| October 30 | [Loop v3.1](../.coord/tasks/Loop2-loop-v3-1.md): scripts began enforcing promises that had only been written down |
| November 12 | [One chat per change](../.coord/tasks/Loop11-one-chat-flow.md), instead of passing work between several |
| November 20 | v0.7.0 |
| December 10 | [Stop rules](../.coord/tasks/Loop50-spiral-stop.md) and [more of the work moved to Codex](../.coord/tasks/Loop49-codex-first-routing.md) |
| December 13 | v0.8.0, after a [full release test](../.coord/tasks/A45-release-e2e.md) that took four fix rounds |

## What is still not good enough

- The automated tests are one built-in self-test run. Many features in the [feature register](feature-register.md) are marked "Partly" or "Not audited".
- The [automatic check on GitHub](../.github/workflows/gate.yml) reports problems but does not block anything yet.
- Updating means downloading a new zip by hand.
- A self-test run has failed and then passed on a rerun without anyone finding out why.

## Look around

- [Cards](../.coord/tasks/) and [reports](../.coord/reports/): the working record of each change. They are written for the agents, so expect rough edges. [This guide](../.coord/README.md) explains the folder.
- [What is in progress](../.coord/STATUS.md) and the [backlog](../.coord/pending.md).
- [Planning rules](planning.md), the [playbook](playbook.md) I use day to day, and the [glossary](glossary.md) for the odd words.
- The agents' own setup: [Claude](../.claude/), [Codex](../.codex/) and [shared skills](../.agents/).
- [Contributing](../CONTRIBUTING.md), if you want to join in.
