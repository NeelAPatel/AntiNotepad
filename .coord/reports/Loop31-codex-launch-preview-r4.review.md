# Loop31-codex-launch-preview-r4 lens review

## Findings (proven)
1. **[major] `.coord/tools/codex-preview.ps1:59-68` — an existing round brief shadows its parent item card.** Lookup stops at any existing Markdown file, without distinguishing a brief from an item card. The real `preview director Loop25-doc-budgets-audit .coord/tasks/Loop25-doc-budgets-audit.md` exits 0 but prints `May touch: none listed (read-only task)` despite the parent's Files section. Context confirms it selected the audit brief itself, with empty Files and Plan. Likewise, the real Loop31 review preview selects `.coord/tasks/Loop31-codex-launch-preview-review.md` (which explicitly names its parent card at line 7), substitutes its report-only Files section for the parent's approved scope, and falls back to `Goal: Read-only task; see brief`. This also affects approval: lines 87-90 hash the selected brief's Files instead of the parent card's Files. An in-memory Section probe appending `tools/new-approved-file.ps1` only to the parent Files changes the actual r3 Context fingerprint loaded from `499b6c2a`, but leaves r4's fingerprint unchanged (`2106f6e8334b04d8a1a96b3608798028a946cc25d1cc6c08f7333acb09062a31`). Thus a parent scope change no longer invalidates approval for this review. Smallest fix: distinguish item cards from round briefs before accepting a candidate; preserve genuine suffixed cards while continuing past briefs to their parent. Cover an existing audit/review brief alongside its parent, including parent Files fingerprint invalidation.

## Original finding: fix proof
- Real `preview director A39-modularity-audit .coord/tasks/A39-modularity-audit.md` exits 0. Read-only Context probes confirm both `A39-modularity-audit` and `A39-modularity-audit-review` select the actual A39 umbrella card. That card exists in this worktree.
- Absent exact-name briefs, Loop31 `-audit`, `-plan`, and `-r99-review` resolve the parent Files correctly. Existing `-review` and `-review-r99` instead select the review brief: the regression above.

## Behavior changes and scope check
The r4 lookup and new suffixed-card selftest cases serve the brief, but accepting briefs as cards is an unintended behavior change. The existing implementation report does not describe it. Earlier closed focus items were not reopened.

## Checks run
- Reviewed `git diff dev...HEAD -- .coord/tools`, r4 brief, r3 review, parent card, and affected audit/review briefs at HEAD `2fc2f7165351a2ee983f3859a5da457544840632`.
- Three real preview commands above (A39, Loop25, Loop31): exit 0; exit success alone misses the regression.
- Extracted actual functions for read-only, in-memory probes. Masking only the worktree A39 candidate via Test-Path confirms main-checkout fallback; unmasked lookup chooses the worktree first. Identical selected content produces identical fingerprints across those locations and repeated calls.
- A nonexistent `Loop999-r4-missing-audit-review` with an existing brief refuses with `Item card not found`, terminating after suffix exhaustion.
- PowerShell AST parse and `git diff --check dev...HEAD -- .coord/tools`: PASS.
- Did not run `-SelfTest`: it writes fixtures and approval records outside this run's report-only permission. Supplied r4 gate reports PASS at older HEAD `51d2a65c`, not the reviewed tip. No wrapper, Codex, product, or approval-record writes performed.

VERDICT: rework
