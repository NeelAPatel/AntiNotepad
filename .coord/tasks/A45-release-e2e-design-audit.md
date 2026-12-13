# A45-release-e2e-design-audit: design rules and UI/motion library before release

Card: .coord/tasks/A45-release-e2e.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Role: terra (gpt-6.1-terra medium), read-only. You run in the main checkout on `dev` (8ab7de08): never switch, merge, commit or write files. Read-only git is fine. Never launch or kill AntiNotepad. Read `AGENTS.md`, then the card.

A **Major** problem is: lost or wrong data, a crash, a control that does not work, slower show or hide, or visibly broken UI. Everything else is Minor. Claim a violation only with file:line.

## Answer these
1. **Rules:** every rule in `docs/design-contract.md`, `docs/design-fluent.md`, `docs/design-systems.md`, `docs/intent/` and `docs/research/control-library/rules/GROUND-RULES.md`: `rule | pass, fail or not checkable offline | evidence | hand step if not checkable`. Group rules that share one check. Say which are enforced by `tools/check-design-contract.ps1`, `tools/check-design-tokens.ps1` or `--selftest`, and what `tools/design-exceptions.tsv` excuses.
2. **Library quality:** review `product/AntiNotepad/UI/Controls/`, `product/AntiNotepad/Motion/` and their token files: leaks, timers or tweens that outlive their window, reduced motion not honored, keyboard or focus gaps, work added to the show path, dead code, duplicated values.
3. **Adoption:** every place outside the library that hand-rolls what it provides (buttons, toggles, dropdowns, rows, menus, dialogs, tooltips, toasts, badges, animations, timers used for motion, literal colors, sizes or durations). Table: `place | what it duplicates | library type to use | Major or Minor`.
4. **Ranked list:** Major first, then Minor.

## Final message: the report
Your final message is the report; never write it to a file. Sections 1-4, short, tables preferred. End with `READY: yes` or `READY: no - <what is missing>`.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Rule-by-rule verdicts (question 1) | report has the rule table |
| 1 | A | 2 | terra:medium | Library quality and adoption (questions 2, 3) | report has sections 2 and 3 with file:line |
| 1 | A | 3 | terra:medium | Ranked problems (question 4) | report ends with a READY line |
