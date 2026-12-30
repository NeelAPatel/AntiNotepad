# T32-selftest-flake-plan: review the Plan for T32-selftest-flake

Card: .coord/tasks/T32-selftest-flake.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Role: terra (Terra medium), read-only, because a Medium item needs a pitfall review of its Plan before Approve. Follow the
`interrogate` idea: try to break the Plan. Never write files, run the app, commit or switch branches.
Read `AGENTS.md`, the card and the two reports its Findings name, then the Files.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Gaps, contradictions, weak scenarios, ways a check could be silently weakened | Each finding cites a card line or file:line and gives the smallest card change |

## Look hard at
- Can a Codex workspace-write sandbox run `--selftest` 100 times with a real window, within the 45 minute run limit?
- Can the planned trace really separate frame stall from real-mouse re-hover?
- Does each Scenario fail before the fix, and would a wrong fix pass it?
- Is a needed file missing from Files?

Final message: short findings marked major or minor, then `READY: yes` or `READY: no - <what is missing>`.
