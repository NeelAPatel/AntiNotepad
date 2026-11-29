# Loop24-loop-check-fixes lens review

Reviewed `dev...HEAD` at `ce0eba2380838257449267486ea7a33b3caeb1b8` in the existing `chore/Loop24-loop-check-fixes` worktree. Read the item card, implementer report, gate report, changed scripts and relevant callers. Offline; only this report was written.

## Findings (proven)

1. [major] tools/poteto-gate.ps1:69 - The pre-scan counts valid but escaped metadata/tool-result records as another real user turn, bypassing first-turn enforcement. After the first item prompt, either of these JSON records increments `$turns` and returns `past-first-turn` at line 72:

   ```json
   {"type":"user","is\u004deta":true,"message":{"content":"Base directory for this skill"}}
   {"type":"user","message":{"content":[{"type":"tool\u005fresult","content":"result"}]}}
   ```

   Each was tested separately after `{"type":"user","message":{"content":"wrapper\nTask:\n/pstack:poteto-mode\nParent: director"}}`, followed by an assistant text record with no Skill call. An in-memory harness executed the actual `Get-Verdict` and `Get-Text` definitions, substituting only StringReader/line-array inputs for file reads. Both returned `past-first-turn`; the same definitions with only the new pre-scan removed returned `first-turn-missing`. JSON decodes the escaped key/value, so lines 80/84 correctly exclude these records. The new early return prevents that fallback and changes the hook result from exit 2 with the fallback command to silent exit 0. Smallest safe fix: treat escaped/otherwise uncertain records as requiring JSON fallback before counting them; conservatively abandon the fast scan on uncertain layouts. Add both cases as regression checks alongside the existing later-turn test.

2. [minor] tools/loop-lint.ps1:54 - `stale-version` also rejects legitimate historical statements unless explicitly allowlisted. An in-memory input substitution appended `History: Loop v5.5.0 introduced umbrella items.` to the lines read for `docs/loop.md`; the unchanged matching, allowlist and reporting logic emitted `stale-version` and `LOOP-LINT: FAIL (1 problems)`, exit 1. The normal checkout passes. The comparison has no history distinction, so an accurate account of an earlier release can fail lint and therefore the gate (`tools/gate.ps1:570`). The existing exact-line allow mechanism can exempt such text, but does not automatically cover this case. Smallest fix: define and test a narrow historical-reference exemption, or explicitly require exact allow entries for newly added historical references while retaining failures for stale current instructions. This is a demonstrated fixture limitation, not a claim that an existing checked-in history line currently fails.

## Behavior changes check

Report's list vs the diff: matches the intended changes; the Stop fast-path guarantee is incomplete as proven in finding 1. The report does not mention the historical-text limitation in finding 2.

- `Get-CardFiles` is used only by files-overlap's own-card and other-worktree reads. Empty sections now produce an empty array; absent cards remain null. Populated lists retain their shape.
- `Write-HookError` callers: loop-card, session-where, start-card, title-hint and guard-bash. All set ErrorActionPreference to Stop. The writer catches its filesystem failures and emits no success output; the four newly loading catches additionally protect loading/calling it. No changed exit/output path was found for those failures. Guard logging remains within its original error handler.
- `Get-CardSectionProblems` callers are merge-preflight's new Check path, its merge path and loop-common.selftest. Check warns and exits 0; merge still throws the first problem at tools/merge-preflight.ps1:174, reaching its existing exit-1 handler. Six comparisons against the original validation loop produced identical first failures. `Test-UnfilledSection` also has an existing local definition in approve.ps1 after its common-file import; that caller retains its local implementation.
- No new persistent state, product-layer dependency, or retained reader was found. The Stop reader is disposed through finally, including on early return.

## Scope and plan check

In plan: every implementation hunk maps to steps 1-7. Guard rules and tools/guard.mode are unchanged; guard-bash changes only its nested logging catch. No product files changed. loop-lint.allow needed no feat-only cleanup because it contains no such entries. The card documents the standalone final-report Check command, as permitted when no existing step exists.

The protected common-file imports replace the proposed inline logger copies; the implementer explicitly reports that choice. The item-card and implementer-report additions are reported coordination changes. No unrelated implementation hunks or unlisted scope deviations found.

## Unproven risks

- Live Claude hook execution and actual transcript serialization were not exercised; the Stop counterexamples use valid synthetic JSON layouts, not captured production failures.

## Checks run

- `git diff dev...HEAD` plus surrounding definitions/callers reviewed; `git diff --check dev...HEAD` passed. Guard-mode/product diff empty. Changed PowerShell files parse with zero errors.
- `pwsh -NoProfile -File tools/loop-lint.ps1`: PASS (67 files), exit 0; existing budget warnings only.
- `pwsh -NoProfile -File tools/files-overlap.ps1 -Task Loop24-loop-check-fixes`: PASS (7 other items, 0 hot-file warnings), exit 0.
- `merge-preflight.ps1 -Check -Task Loop24-loop-check-fixes`: exit 0. Invalid task with Check: WARN, exit 0. Invalid task without Check: FAIL, exit 1; this exits before merge/build operations.
- In-memory Stop probes: ordinary first turn, ordinary metadata, reordered metadata and reordered second turn matched JSON-only verdicts; escaped metadata and escaped tool-result records failed as detailed above.
- In-memory full lint probe with one historical input line: FAIL, exit 1, exactly one stale-version diagnostic.
- Actual shared logger with an unavailable drive, and with directory creation mocked to throw: both survived with zero output items and no filesystem writes.
- In-memory Files parser probes: missing section, empty section, populated section and missing card all passed. Shared section parser versus dev validation: PASS, six cases covering filled/missing sections, template placeholder, open/answered question and CRLF.
- Did not rerun filesystem-writing SelfTest modes or the product gate under this report-only brief. The supplied gate reports PASS; that is implementer evidence, not an independently rerun build. No network, ports, branch switches, Git writes, commits or merges were performed.

VERDICT: rework
