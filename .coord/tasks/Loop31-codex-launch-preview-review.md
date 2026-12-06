# Loop31-codex-launch-preview-review: lens review of Loop31-codex-launch-preview

Role: reviewer (fresh run, read-only). Work folder: F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop31-codex-launch-preview
Branch: `chore/Loop31-codex-launch-preview` (checked out; never switch, merge, commit or edit any file except the report). Tier: Medium. No product code changed; the diff is loop tooling.

## Inputs
- Card `.coord/tasks/Loop31-codex-launch-preview.md` (Request, Plan, Files, Approve); round brief `-r2.md`
- Diff: `git diff dev...HEAD`
- Gate report `.coord/reports/Loop31-codex-launch-preview.gate.md`

## Do
Review `.coord/tools/codex-preview.ps1`, `.coord/tools/codex-run.sh` and the `docs/agents.md` Launch paragraph against the Plan and Must-not-change. Find real bugs only; prove each (read-only; offline; no launching Codex). Focus: (1) can any path start a Codex run without a matching OK, or refuse a legitimate run (failover, retry, `CODEX_DRY`, Windows paths, spaces in paths); (2) fingerprint covers brief bytes, Files, role, model and effort, sandbox, work folder, extra args; independent of path; (3) the brief temp copy and trap in codex-run.sh; (4) selftest honesty. You may run `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 -SelfTest` and `check`/`preview` modes; never run codex-run.sh without `CODEX_DRY=1`.

## Write: `.coord/reports/Loop31-codex-launch-preview.review.md`
Short findings with proof, then one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.

## Files
Only this file may be written:
- `.coord/reports/Loop31-codex-launch-preview.review.md`
