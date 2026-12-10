# Loop51b-launch-check report

Summary: Added the read-only launch check and its planning instructions.

Change list: `tools/approve.ps1` gains `-Launch` and parser fixtures; `docs/planning.md` and `.coord/templates/subchat.md` document launch and pstack skill handling.

Behavior changes: Launch compares watched card paths with dev and the main checkout, reports relied-on files, changed paths, commit subjects and affected After numbers, and refuses invalid inputs or git failures.

Out-of-scope files: `.coord/reports/Loop51b-launch-check.md` and the gate-generated `.coord/reports/Loop51b-launch-check.gate.md` are reports requested by the brief and gate.

Deviations: None. Planted scenarios and separate review are assigned to the item chat and remain pending.

Checks run: ParserSelfTest PASS; offline gate PASS (existing budget warnings); real Loop52 launch listed docs/design-contract.md, docs/decisions.md and docs/glossary.md as relied on and reported nothing changed; SKILL.md found in both documents. No application build or launch.
