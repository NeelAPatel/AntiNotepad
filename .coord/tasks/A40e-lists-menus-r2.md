# A40e-lists-menus-r2: finish the build (r1 hit the 45 min limit before the report)

Role: worker (gpt-6-luna xhigh), finishing and verifying work, not a rewrite. Read `.coord/tasks/A40e-lists-menus.md` (card, plan, "For Codex" rules apply unchanged), `.coord/reports/A40e-lists-menus-findings.md`, `.coord/reports/A40e-lists-menus.gate.md`. The r1 code is in the working tree (uncommitted): build passes, `--selftest` passes. Branch is checked out: never switch, merge or commit; never launch AntiNotepad; offline only; `AVALONIA_TELEMETRY_OPTOUT=1`.

Do, in this order, and write the report FIRST as a draft, then keep it current:
1. Write `.coord/reports/A40e-lists-menus.md` now (sections: Goal, What changed, Files, Tests, Gate results, Deviations, then section 10 "Lab match": `constant | product (file:line) | lab (file:line) | match`, one row per row of the findings table, re-read from `.coord/scratch/a40e-lab/proposed`). Mark rows not yet verified as "open".
2. Fix the gate's Tokens failure (`pwsh -NoProfile -File tools/check-design-tokens.ps1`; read why) with the smallest change that follows `.claude/rules/coding.md` (token constant, not a literal).
3. Confirm: `SettingsParts.Dropdown` is a thin caller of `ChoiceField`; no `PadMenu.MenuButton`/`AddHover` left; selected row shows hover wash (selftest); hero cells .5 when disabled; no duration literal under `Controls/`; every Spec builds.
4. Re-run build (0 warnings), `--selftest`, `tools/gate.ps1 -Task A40e-lists-menus -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline`; list Survival lines and why each changed. Fix real problems; do not re-architect. Fix any lab mismatch you find in step 1.
5. Delete your `build/` check folder when done.
Done means: report complete with all section-10 rows match or explained, gate green except Survival. Stop by 40 minutes: if short on time, finish the report and say what is left.
