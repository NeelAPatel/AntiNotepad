# Loop52-intent-library-audit: findings for Loop52-intent-library

Card: .coord/tasks/Loop52-intent-library.md
Work folder: F:\\LocalVSProj\\Visual Studio Apps\\AntiQuickPad

Role: quick (gpt-6.1-terra low), read-only. You run in the main checkout on `dev`: never switch, merge, commit or write files. Read-only git commands are fine. Never launch or kill AntiNotepad. Read `AGENTS.md`, then the card.

## What the user wants (sharpened, user said "yes run both" 2026-12-10)
A small library of named entries so intent travels by name ("like <name>"). Mine the user's own past words and the rework they caused; name only what was needed twice. Each entry: name, problem, example or lab link, "not this", values if visual, phrase to ask for it. Reuse `docs/glossary.md`, never copy it. Link Apple and third parties, never copy them (public repo). Test entries on a fresh reader. Proposed store: `docs/intent/` (README index, one file per entry), `docs/` opened as an Obsidian vault, no plugin. This proposal is open to correction.

## Answer these
1. **Already there:** what in `docs/` (glossary, decisions, design-*.md, wiki/, playground/, research/control-library/), `tools/playground/` and the skills already names design or backend patterns? Overlap, and which are tracked by git. Is a new folder the right home, or does an existing one already do this?
2. **Candidates:** up to 20 seed entries needed or misread at least twice. For each: working name, group (motion, layout/behavior, backend/process), two evidence places (file:line: card "Your words", hand test results, rework reports, lab ledger), tracked or not, and whether exact values exist in product code or a lab (file:line).
3. **Wiring:** where "Like:" and card fields are defined and read (`.coord/templates/item.md`, `docs/planning.md`, `docs/loop.md`, `tools/approve.ps1 -Check`, skills, hooks). Which would need a change, and would any refuse the change?
4. **Checks:** what `tools/gate.ps1` and `tools/loop-lint.ps1` do with new files under `docs/` (links, paths, size rules). Does `.gitignore` cover `.obsidian/`? Do relative links from `docs/` to `tools/playground/` work in a plain Markdown reader?
5. **Risk:** the riskiest part (drift with glossary, public exposure of quoted words, links to untracked or ignored files, stale values) with evidence.
6. **Tier:** confirm or raise Medium.
7. **Recommendation:** smallest change meeting the request, exact Files list, offline checks that prove it, how to run the fresh-reader test, open questions only the user can answer (each with your drafted answer), and whether to split.

## Final message: the report
Your final message is the report; never write it to a file. Sections 1-7, short, each claim with evidence. End with `READY: yes` or `READY: no - <what is missing>`.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:low | Inventory what already names patterns (questions 1, 3, 4) | report has sections 1, 3, 4 with file:line |
| 1 | A | 2 | terra:low | Seed candidates from the user's words and rework (question 2) | report lists candidates with two evidence places each |
| 1 | A | 3 | terra:low | Risk, tier, recommendation (questions 5-7) | report ends with a READY line |
