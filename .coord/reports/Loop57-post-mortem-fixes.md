# Loop57-post-mortem-fixes: build report

- Summary: Incomplete. Extracted the gate's changed-line calculation into `tools/format-lines.ps1` and made the gate call it; the planned fixture comparison has not been run.
- After lines: 1.a partially implemented; 1, 1.b–4.a not implemented.
- Behavior changes: The gate now loads the extracted function for changed C# files; equivalent results have not been established. The wrapper has not changed.
- Out-of-scope files: None beyond this requested report; `.codex/agents/lens-reviewer.toml` was already modified before this run.
- Deviations: Steps 1–5 are incomplete. The fixture comparison, wrapper self-test and app-input checks remain. Real format, dotnet test, packaging and the rule check are assigned to Claude.
- Lens review: No proven findings in the partial extraction; the reviewer noted the shared function depends on gate helper functions and the fixture remains untested.
- Checks: `format-lines.ps1` loaded in PowerShell; `git diff --check` passed. Offline gate failed at Tests: the test build reported `Build FAILED`, 0 warnings and 0 errors. Build and selftest passed; Format passed only because no product C# files were changed, so this did not validate the extraction.
