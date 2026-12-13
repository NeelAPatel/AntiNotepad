# A45-release-e2e-plan: pitfall review of the release plan

Card: .coord/tasks/A45-release-e2e.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Role: terra (gpt-6.1-terra high), read-only. Main checkout on dev: never switch, merge, commit or write files. Read-only git is fine. Never launch or kill AntiNotepad. Do not build or run tests.

## Task
Attack the card's Plan. Read the card, `.coord/reports/A45-release-e2e-audit.md`, `docs/dev-loop.md` "Release", `docs/releasing.md`, `.github/workflows/release.yml`, `tools/package-release.ps1` and `tools/guard-bash.ps1`. Answer only what would change the plan:
1. Ways a bad or broken public release could still ship with every planned check green.
2. Wrong or impossible steps: release order, hooks, tag and push, version stamping, the upgrade test as described.
3. Weak or contradictory scenarios and failure rules; anything in the Request the plan does not cover.
4. Anything in the plan bigger than the Request.

## Final message: the report
Never write a file. At most 10 findings, most severe first, each: problem, evidence file:line, the one-line plan change. End with READY: yes or READY: no - <what is missing>.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | Pitfall review of the release plan | ranked findings and a READY line |
