# Loop44b-1-run-report-audit: findings for Loop44b-1-run-report

Card: .coord/tasks/Loop44b-1-run-report.md

Role: quick (gpt-6-luna medium), a read-only audit of a few loop scripts.
Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad`

You run in the main checkout on `dev`: never switch, merge, commit or write any file. Never launch or kill AntiNotepad. Never start another `codex` run.
Read `AGENTS.md`, the item card (its Request is what the user asked for), `.coord/reports/Loop44-g1-spike.md`, `.coord/research/loop44-sets-and-parts.md`, `docs/agents.md`, `.coord/tools/codex-run.sh` and `.coord/tools/codex-preview.ps1`.

## Answer these, each claim with file:line or command output
1. **Now**: for each Wanted point 1 to 4 and the remaining-usage rule, what the loop does today and what is missing.
2. **Log consumers**: the wrapper would add `--json` to `codex exec`. List every reader of `.coord/logs` files (logs, `.last.md`, `usage.tsv`, `codex-ok`) under `tools`, `.claude`, `docs` and `.coord/tools`, and what each would break on. Include the wrapper's own usage-limit text search and the failover.
3. **Event feed**: from `codex exec --help` and existing session records under the user's `.codex` folder, which event types and fields carry agent messages, command start and end, errors, subagent activity, token usage, and rate-limit percent used with reset times. Report field names only; never copy conversation text, paths of other projects, or secrets. Say what you could not confirm.
4. **Trouble detection**: where silent, crash and same-error-twice can be detected, and the false alarms each risks (a long build is silent between command start and end). Never propose stopping a run for silence.
5. **Preview table**: what turning the preview into a Markdown table would break (selftest assertions, the fingerprint, drift flags, docs that quote it).
6. **Where**: the smallest set of files to change or add, the offline tests that would prove each Wanted point, and whether your sandbox can run `codex-preview.ps1 -SelfTest`.
7. **Risk and recommendation**: the riskiest part, the smallest design that meets the card, open questions for the user, and whether to split.

## Final message: the report
Your final message is the report; never write it to a file. Sections 1 to 7, short. End with `READY: yes` or `READY: no - <what is missing>`.

Done means: sections 1 to 7 answered with evidence, no files changed.
