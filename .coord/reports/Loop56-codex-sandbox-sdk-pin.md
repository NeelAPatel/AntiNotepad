# Loop56-codex-sandbox-sdk-pin

Summary: select a released .NET 10 SDK for repository builds.

Changes: added `global.json`; run installer and release packaging dotnet commands from the repository root with location restoration.

Behavior changes: repository builds select the latest installed released .NET 10 feature band; these scripts select it regardless of the caller's folder. App behavior is unchanged.

Out-of-scope files: none edited by Codex.

Deviations: none.

Checks: `dotnet --version` returned 10.0.405; offline full gate passed Build, Selftest, Scope and all other checks (LoopLint reported existing budget warnings). Lens review accepted with no findings. Installer and packaging probes and setup check are assigned to Claude; no installer or packaging script was run by Codex.
