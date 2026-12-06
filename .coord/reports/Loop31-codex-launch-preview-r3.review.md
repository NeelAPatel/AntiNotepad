# Loop31-codex-launch-preview-r3 lens review

## Findings (proven)
1. **[major] `.coord/tools/codex-preview.ps1:52-54` — suffix stripping consumes real item names.** The repeated suffix regex removes every trailing `-audit`, `-review`, or `-plan` before checking for a card. `A39-modularity-audit` is an existing accepted umbrella card (`.coord/tasks/A39-modularity-audit.md:1-5`, Files at line 67), but `preview director A39-modularity-audit .coord/tasks/A39-modularity-audit.md` refuses with `Item card not found: .../.coord/tasks/A39-modularity.md` (exit 3). A read-only Context probe for `A39-modularity-audit-review` reaches the same nonexistent path: stripping the review suffix also destroys the parent's name. All modes call Context, so these items cannot record or check approval either. Smallest fix: distinguish actual item cards from briefs and strip suffixes incrementally, stopping at the real parent card; preserve genuine item-name suffixes. Add coverage for both this card and a review of it.

## Previous findings: fix proof
- **Card lookup:** ordinary `-review`, `-audit`, `-plan`, `-r2-review`, and `-review-r2` resolve Loop31's parent Files in read-only Context probes. The two requested real previews (Loop25 audit as director; Loop31 review as reviewer) exit 0. Goal and Must-not-touch no longer print `Not found in Plan`. The remaining name collision is the new finding above.
- **Launch fingerprint:** lines 28-45 and 75-77 hash effective network access and the full reachable role/model/effort chain. Read-only probes confirm network 0 -> 1 and reviewer backup effort low -> xhigh both change the hash. All six parsed chains match `codex-run.sh:29-37`, including terra/director -> worker -> backup. The unchanged check at lines 103-105 rejects a recorded fingerprint differing from this hash.
- **Empty Files:** in-memory injection of an empty Files result confirms the read-only preview says `May touch: none listed (read-only task)` and its approval Context succeeds; a build Context rejects empty Files. Loop25's missing Work folder is explicitly marked unverified in preview and still rejected by check Context.

## Behavior changes check
The r3 brief's changes are implemented, subject to the name collision above. Read-only preview now tolerates a missing Work folder with an explicit warning; approval/check still require it. No r3 implementation report exists at the requested report path.

## Scope and plan check
The r3 tools diff changes only `codex-preview.ps1`; wrapper and role table are unchanged. Hunks serve the r3 brief.

## Unproven risks
- None beyond the verification limits below.

## Checks run
- Reviewed `git diff 37656c2e...HEAD -- .coord/tools` at HEAD `499b6c2aada7da09b4951a2396f8453e6cb33752`, parent card, r2/r3 briefs, earlier review, supplied gate, and wrapper callers/contract.
- Real preview commands and in-memory function probes above; PowerShell AST parse and `git diff --check 37656c2e...HEAD` pass. In-memory probes substitute the script directory literal so extracted functions retain their path context; empty Files is injected, not a disk fixture.
- Did not run `-SelfTest`: it creates fixtures and approval records, outside this run's report-only write permission. No wrapper/Codex or product launched; no approval record written.
- Supplied gate PASS names older HEAD `ddee7b3`, not the reviewed r3 tip.

VERDICT: rework
