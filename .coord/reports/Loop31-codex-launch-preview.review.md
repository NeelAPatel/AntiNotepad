# Loop31-codex-launch-preview lens review

## Findings (proven)
1. **[major] `.coord/tools/codex-preview.ps1:38-43` — audit/review/plan tasks do not resolve their item card.** Only a trailing `-rN` is stripped; `<round>-review` and `<ID-slug>-audit` instead load their brief as the card. Existing callers use exactly these names (`.claude/skills/review-task/SKILL.md:42-43`, `.claude/skills/next-task/SKILL.md:57-59`; plan suffix also documented in `docs/agents.md:7`). Proof: `preview reviewer Loop27-one-ready-check-review .coord/tasks/Loop27-one-ready-check-review.md` and `preview director Loop25-doc-budgets-audit .coord/tasks/Loop25-doc-budgets-audit.md` both exit 3 with `Item card has no Files section.` This happens before checking the work folder or OK, so adding the required folder cannot fix it. The current Loop31 review brief happens to have Files, but its preview prints `Goal: Not found in Plan` and `Must not touch: Not found in Plan`; the hash also omits the actual parent card's Files. Smallest fix: resolve supported audit/plan/review and round suffixes to the parent item card, keeping brief bytes separate; account explicitly for Findings before the parent's Files are populated.

2. **[major] `.coord/tools/codex-preview.ps1:28-32,59` — an OK survives changes to effective launch permissions and failover effort.** `CODEX_NETWORK` becomes a Codex configuration argument at `codex-run.sh:11-12,65`, but is absent from the fingerprint. Also, only the initial role's effort is hashed: reviewer uses `CODEX_REVIEW_EFFORT`, while its approved backup uses `CODEX_EFFORT` (`codex-run.sh:34-37,57,79-80`). Proof: previewing the Loop31 card as terra with `CODEX_NETWORK=0` and `1` gives the identical fingerprint `959add78d51ae00b87767cbeb3de5c7ac858911b77f9f765d65bd03aee0017ab`. Previewing that card as reviewer with `CODEX_EFFORT=low` and `xhigh` gives the identical fingerprint `fe5292266d9567669e85392bad306b11870f918147ac08824312bb0cf8f18405`. Since check compares only that fingerprint (`:85-87`), the old OK still authorizes these changed settings. Smallest fix: include effective network configuration and every reachable failover model/effort in the fingerprint and preview; retain the planned single OK covering unchanged failover settings.

## Behavior changes check
The initial report describes the approval gate accurately, but its extra-argument and edit-race limitations were addressed by r2; no r2 report is present. Findings above remain unreported gaps.

## Scope and plan check
Source changes serve the Plan and r2 brief; protected role defaults, When Codex runs, Approve and Loop29 files are unchanged. Card/brief/report additions are coordination artifacts.

## Unproven risks
- Native Bash-to-PowerShell argument/path conversion and signal-time cleanup were not exercised. The snapshot is quoted, checked once, reused for all attempts, and removed by the EXIT trap; dry mode returns before Codex execution.

## Checks run
- `codex-preview.ps1 -SelfTest`: PASS, including changed extra args and copied-brief path independence. It does not execute the wrapper or test dry mode, failover, or the encoded-argument transport.
- Read-only preview probes above; normal Loop31 preview handles the Windows work folder with spaces.
- Real Loop24 r2 check: exit 3, `Missing Work folder: add an explicit Work folder path to the brief.`
- Inspected `git diff dev...HEAD` at HEAD `37656c2e01fa5360a7bf764440bbb0c719e8a4bb`. Supplied gate PASS is for older HEAD `ddee7b3`, so does not validate the final r2 changes.
- No Codex or wrapper launched; only this report written, apart from explicitly permitted selftest fixtures and cleanup.

VERDICT: rework
