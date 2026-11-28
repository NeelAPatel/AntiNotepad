# Loop23e-codex-use lens review

## Findings (proven)
1. [major] `tools/codex-use-check.ps1:30` - Normal Windows paths bypass the Claude subagent product-edit warning. Failing input: a subagent JSONL tool block with `name: "Edit"` (or `"Write"`) and JSON `file_path: "F:\\repo\\.claude\\worktrees\\chore\\A1-test\\product\\AntiNotepad\\Program.cs"`, with a Medium card and successful build/review ledger entries. After `ConvertFrom-Json` at line 27, each separator is one backslash. PowerShell's single-quoted `'\\'` at line 30 denotes two literal backslashes, so `.Replace('\\','/')` leaves this path unchanged. The slash-only pattern at line 31 cannot match; with both ledger checks satisfied, Check emits no warning. This defeats an explicitly planned check on the project's Windows platform. Smallest fix: replace single backslashes and cover a JSON-escaped Windows path in the selftest. The current fixture at line 49 uses forward slashes only. Proof is the exact code path above; no additional probe was run.

## Behavior changes check
The implementer report describes the intended ledger warnings, nudge and network opt-in. The Windows subagent-edit case above does not deliver its claimed warning.

- `tools/codex-use-check.ps1:15-18`: only `exit=0` counts; build roles are exactly quick, terra, worker, director and backup. Anchored task patterns accept the item or `-rN`, and reviewer accepts the item plus optional `-rN` followed by `-review`. Audit, scout and plan suffixes do not satisfy either check. Low skips.
- `tools/codex-nudge.ps1:9,21`: any recorded item run suppresses the nudge, including plan help; otherwise text user entries trigger at multiples of ten. This is distinct from the successful build/review qualification, as planned.
- Both scripts catch operational exceptions and end with exit 0. Neither prompts interactively or creates a blocking verdict. The hook has a 15-second timeout. This source inspection and the selftests do not establish a runtime upper bound for arbitrary filesystem or stdin stalls.
- `.coord/tools/codex-run.sh:11-12,44,49-51`: network arguments start as an empty array and are populated only for `CODEX_NETWORK=1`. Quoted array expansion preserves argument boundaries, including the zero-argument case under the intended modern Bash with `set -u`; existing extra-argument quoting and the ledger printf are unchanged. The default PLAN display gains a trailing space. No wrapper execution or online verification was performed.
- `.claude/settings.json:44-47`: valid JSON; the sole settings change appends one UserPromptSubmit command hook using the neighboring hooks' quoting convention and timeout.

## Scope and plan check
The new `docs/agents.md` section matches Plan After 1 and 4, including the optional plan partner, user-approved bulk handoff, role distinction and offline checks. No new contradiction with `AGENTS.md` or `docs/loop.md` was found. The Haiku exception is explicitly approved in this item's Plan.

The diff contains the six implementation files plus the added item card. Product code, `AGENTS.md`, `docs/loop.md`, `tools/gate.ps1`, STATUS, item template, and merge-task files have no changes. No unrelated implementation hunk was found. This review writes only this report; it does not update STATUS.

## Unproven risks
- The supplied PASS gate identifies `48769e34...-dirty` and five scoped files, whereas reviewed HEAD is `b10cad0` with seven changed files. It is historical gate evidence, not verification of this exact final snapshot. The permitted selftests were rerun; the gate was not.
- Network opt-in remains unverified in this review; the approved Plan assigns its online probe to the item chat.

## Checks run
- `pwsh -NoProfile -File tools/codex-use-check.ps1 -SelfTest`: exit 0; `INFO: codex-use-check selftest pass.`
- `pwsh -NoProfile -File tools/codex-nudge.ps1 -SelfTest`: exit 0; `INFO: codex-nudge selftest pass.`
- Read-only diff, caller, scope and source inspection; settings parsed successfully with `ConvertFrom-Json`. No additional executable checks, ports, servers, browser, network or AntiNotepad launch.

VERDICT: rework
