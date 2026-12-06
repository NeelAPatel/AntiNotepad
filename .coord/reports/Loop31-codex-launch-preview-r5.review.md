# Loop31-codex-launch-preview-r5 lens review

## Findings (proven)
1. **[major] `.coord/tools/codex-preview.ps1:59-66` — relative Card paths can escape both checkouts.** `IsPathRooted` rejects absolute paths, but `Join-Path` plus `Test-Path` accepts parent traversal without checking containment. An in-memory brief with `Card: ..\..\..\..\..\..\..\LocalProj\Monocode\README.md`, the correct Work folder, and task `Loop31-codex-launch-preview-review` successfully returns Context with Card exactly equal to `F:\LocalProj\Monocode\README.md`. This is an unrelated repository's README, not an item card in either checkout. The read-only exemption then permits its absent Files section. Thus an outside document becomes the authority for Goal, scope and the fingerprint instead of refusing the invalid Card reference. The equivalent absolute Card path correctly refuses. Smallest fix: resolve/canonicalize each candidate and require it to remain inside its checkout root before accepting it; test an existing outside file reached through `..`.

## Shadowing fix: proof
- The real r5 review brief selects the parent card, not its report-only Files. An additional in-memory report-only brief with the same Card line also selects the parent. Goal and Must not touch are read from that parent's Plan; the brief overrides were removed.
- With real review bytes unchanged, adding only `tools/new-approved-file.ps1` to the parent's Files result changes the fingerprint from `431c90a89964ab79d0b560245acd18661e8b537407660f748ac41ba301d520a6` to `5e7d89cc3536401f7e2ca17ea62a5317a2e035c04a44bcb639ebd8280ef8c162`. An in-memory approval record passes the original Run check, then fails with `Recorded OK does not match this brief or launch settings.`
- No suffix stripping or parent-name guessing remains. The suffix regex still classifies read-only tasks, as before; it does not select a card. A no-Card card ending in `-audit` uses its own Files.

## Other checks
- A non-read-only brief without Card or Files refuses with `add a Card: line naming the item card`. A read-only brief without either remains permitted by the stated exemption. A missing explicit Card refuses with the corrective message.
- Relative Card lookup selects the worktree first; masking only that candidate selects the main-checkout card. Running the extracted Context with the main checkout as root also resolves the relative Card correctly.
- The real r5 implementation preview exits 0 and shows parent Files. The real r4 review preview also exits 0: without Card it uses its own report-only Files, consistent with the new self-card rule, although r5's Done means sentence incorrectly expects refusal.
- All three templates contain the requested Card line. The docs edit is confined to Launch. The r5 implementation commit changes only its five allowed files. No additional proven template or docs bugs.
- PowerShell AST parse and `git diff --check dev...HEAD -- .coord/tools .coord/templates docs`: PASS. Reviewed the requested full diff and isolated r5 implementation diff at HEAD `fb5a2578c6ea66b8afe31ec13894018eca4f9254`.

Probes extracted the actual functions into memory. Fixture brief reads, a parent Files result, an approval record and one candidate's existence were substituted in memory; path validation, real card reads, fingerprint generation and approval comparison were exercised unchanged. The script-directory variable was bound explicitly for extracted functions. No SelfTest (it writes fixtures/OK records), wrapper, Codex launch, product execution or git writes. Only this report was written. Earlier focus items remain closed.

VERDICT: rework
