# A50-ui-guideline-fixes-plan: check the Findings and try to break the Plan

Card: .coord/tasks/A50-ui-guideline-fixes.md
Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad`

Role: terra (Terra medium), read-only, because a Medium item gets Findings and a pitfall review of its Plan by Codex. Stay on `dev`: never write files, switch or commit. Never launch or kill AntiNotepad. No builds needed.
Read `AGENTS.md`, then the card, then `docs/ui-checklist.md`. This is `/pstack:how` on the four points plus `/pstack:interrogate` on the plan: find what would make the build fail, or pass while a point is still broken. Prove each finding from the current tree (file:line or command output). Leave out style, naming and unproven risks. Do not widen the plan beyond its four points; report other gaps separately.

Second pass. The first review asked for: editor marks and keyboard press settled as out of scope (point 1 is the shared `Marks` only, point 2 pointer press only, both by the user's card wording), and stronger S1-S4. Judge the card as it now reads; end `READY: yes` unless a major would still make the build fail or pass while one of the four points is broken.

Check in particular:
1. Is the card's "Now" true and complete? Name every place a check or chevron is drawn, every control whose press is instant (pointer and keyboard), every menu or list row that dims by color when disabled, and every gap between sidebar rows.
2. Is each After line implementable within `## Files`? Name any missing file (selftests, contract rows, token tables, preview code) and any existing selftest or contract that the change will break.
3. Are scenarios S1-S4 able to fail before and pass after in an offline `--selftest`? In particular how to observe a press fade mid-way under the headless or selftest animation driver, and whether a hit test proves the sidebar gap.
4. Traps: double dimming from the Fluent theme's disabled styles, a press stuck after drag-away or capture loss, a jumping quick click, a moved sidebar face or selection bar, the control gallery's ForcePreview states.
5. Other `docs/ui-checklist.md` lines that the current app misses: list each with file:line. Report only; mark lines you did not check.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Questions 1 and 2: facts, files, existing tests | Each answered with file:line |
| 1 | A | 2 | terra:medium | Questions 3 and 4: scenarios and traps | Findings listed with proof, or "none" |
| 1 | A | 3 | terra:medium | Question 5: other checklist gaps | A list with file:line and the unchecked lines |

## Final message: the report
Your final message is the report. For each finding: severity (major or minor), the proof, the card line to change. Say whether any fix needs work beyond the four points. Answer all five questions before finishing. End with `READY: yes` or `READY: no - <why>`.
