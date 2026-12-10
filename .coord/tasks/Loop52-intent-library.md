# Loop52-intent-library: named entries so intent travels by name

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · loop docs, template and one script
State: accepted
Branch: `docs/Loop52-intent-library` in `.claude/worktrees/docs/Loop52-intent-library` (created at Approve)
Overrides: none
Director: Loop Hub 8 local_bbeeb7d1-c673-4074-82ea-dfeb2de1c2be (user 2026-12-10, "Sheet is right": Loop Hub keeps it; entries only describe what Master's work decided)
Planned on: ab8fbc26217cd663016489c8d3d6c64b0c045cf5

## Children
None.

## Request
- **Your words:** "I am poor with words so i need a better, more robust way, to get my intent across better both for technical backend stuff and frontend UI / UX / motion design, apple HIG, etc. (Maybe some sort of resource library that we expand on so its easier to recall and refer to when we need it? Obsidian plugin? i dont know)" (2026-12-09)
- **Change:** a library of named entries in `docs/intent/`, one Markdown file each plus an index; a request says "like <name>". First entries come from rules and behavior already approved; a later one only by the grow rule: the same intent explained or misread in two tracked places (a request and its failed hand test or rework count as two). · **Keep:** lab-first for visible design.
- **Like:** `docs/glossary.md`: short, one meaning per name.
- **Never:** copied Apple or third-party text or images (link instead; public repo); copied glossary definitions; quotes of the user's messages in entries; local links to files that are neither tracked nor added by this item.
- **You will see:** (1) a folder you can browse with ten named entries; (2) "like <name>" is understood by a fresh reader; (3) the card's Like line takes an entry name.
- **Not in this item:** new UI work; a plugin; publishing `docs/research/`.

## Findings
- **Kind and why:** process; misread intent feeds rework.
- **Now:** nothing works as "say this name to ask for it". Names are spread over `docs/design-contract.md`, `docs/decisions.md`, glossary and labs. `.coord/templates/item.md:19` has a Like line for a file or lab page. `tools/loop-lint.ps1` does not scan `docs/intent/`. `.gitignore` has no `.obsidian/` line. `docs/research/` is untracked.
- **Where / Risk:** an entry that states a number or rule that later changes.
- **Source:** Codex Findings, `.coord/logs/Loop52-intent-library.quick.last.md` (2026-12-10). Only three things are proven by past rework (A20 scroll, A22 wrap, A23 paste).

## Plan
- **Current:**
  1. The user describes a look or behavior in sentences.
  2. Claude restates it on the card; the Like line names a file or lab page, if any.
  3. -- Finish --
- **After:** ten named entries in `docs/intent/` that requests and cards cite by name
  - 1. `docs/intent/README.md`: how to use ("like <name>"), the grow rule (the new entry's Source links both places), ten names grouped motion, layout and behavior, process; opening `docs/` as an Obsidian vault (lab links open from the editor or GitHub).
  - 2. Ten entries, each with exactly these headings: Problem, Example, Not this, Values, Say, Source. Neutral wording, no quotes of the user.
  - 3. Values names the tokens, settings or governing measurement and links their source; it copies no number. "None" when nothing applies.
  - 4. Meanings: overlay-in-out (panel entry and exit motion), hover-wash (hover and press fade), grow-to-fit (settings group height when rows appear or leave), follow-through (horizontal note paging, including commit and edge return), smooth-stop (vertical scroll with no overscroll or carry-over), wrap-under-text (wrapped list and indented lines align under the text), keep-pasted-shape (supported pasted lists keep nesting; not every clipboard format), row-highlight (selected tint under the pointer wash), instant-show (show speed must not get worse; the name promises no zero time), lab-first (a visible design change is shown in a lab and approved by the user before it is built).
  - 5. `.coord/templates/item.md` Like line: an entry written as its path under `docs/intent/` (the launch check watches only paths), or a file or lab page, plus which part.
  - 6. `docs/planning.md` gets one short note under "Plan and Approve": entries live in `docs/intent/`; the user may say just the name, the card's Like writes the entry's path and the part meant; add an entry only by the grow rule.
  - 7. `.gitignore` ignores `.obsidian/`. `tools/loop-lint.ps1` also scans `docs/intent/*.md`, and `tools/gate.ps1` runs loop-lint when `docs/intent/` or `docs/planning.md` changes.
- **Pstack:** in-your-own-words, sharpen, how (Codex), interrogate (Codex plan review). Skipped: tdd (no bug), lab (nothing visible in the app), reframe (done 2026-12-09, `.coord/research/north-star-reframe-2026-12-09.md`), architect (flat files).
- **Assess:** None (one stage).
- **Expected time:** under an hour from launch.
- **Must not change:** product code, glossary, design contract, decisions, labs.
- **Scope questions:** None.
- **Failure rules:**
  - An entry states only what its tracked source says; if a meaning in After 4 has no tracked source or disagrees with it, stop and report.
  - Every local link resolves to a tracked file or one this item adds; nothing links into `docs/research/` or the missing `docs/scroll-feel.md`.
  - No rejected behavior (vertical overscroll) appears as current.
- **Scenarios:** (each run before the build and shown failing)
  - a. `pwsh -NoProfile -Command "$r=Get-Content docs/intent/README.md -Raw; @(Get-ChildItem docs/intent/*.md -Exclude README.md | Where-Object { $x=Get-Content $_ -Raw; $r.Contains($_.Name) -and @('Problem','Example','Not this','Values','Say','Source' | Where-Object { $x -match ('(?m)^## '+$_) }).Count -eq 6 }).Count"` prints 10 (before: errors, no folder).
  - b. With `docs/intent/zz-broken.md` holding `[x](nothing.md)`, `pwsh -NoProfile -File tools/loop-lint.ps1` fails naming it (before: PASS); delete the file, it passes.
  - c. `Select-String -Path .gitignore -SimpleMatch '.obsidian/'` finds one line (before: none).
  - d. `Select-String -Path .coord/templates/item.md,docs/planning.md,tools/gate.ps1 -SimpleMatch 'intent'` finds each file (before: none).
- **Test plan:** Codex runs a to d. The item chat, after the files are added: `git check-ignore docs/.obsidian/app.json` prints it; every local link target is listed by `git ls-files`; fresh reader: given requests saying "Like: wrap-under-text", "Like: overlay-in-out", "Like: instant-show", a new read-only run states what is meant, what is not, and where values live, all matching. UI: none.
- **Gates:** offline gate (Files scope, loop-lint); separate Codex review checks each entry against its source and the Never lines (no script checks those). The gate edit only widens when lint runs, so dev's old gate still covers this item's merge.
- **Plan review** (Terra medium, 2026-12-10): rework, 5 majors and 3 minors, all plan wording, fixed here.
- **Run table:**
  | Run | Model:effort | Notes |
  |---|---|---|
  | plan review | terra:medium | read-only, before Approve |
  | build | terra:medium | one run |
  | fix (max 2) | terra:high | by the step-up rule |
  | review | terra:medium | read-only |
  | fresh reader | terra:low | read-only, scenario d |
- **Needs from you:** Approve; browse the folder at hand test.

## Files
Codex:
- `docs/intent/README.md`
- `docs/intent/overlay-in-out.md`
- `docs/intent/hover-wash.md`
- `docs/intent/grow-to-fit.md`
- `docs/intent/follow-through.md`
- `docs/intent/smooth-stop.md`
- `docs/intent/wrap-under-text.md`
- `docs/intent/keep-pasted-shape.md`
- `docs/intent/row-highlight.md`
- `docs/intent/instant-show.md`
- `docs/intent/lab-first.md`
- `.coord/templates/item.md`
- `docs/planning.md`
- `.gitignore`
- `tools/loop-lint.ps1`
- `tools/gate.ps1`

## Contracts
None (docs and loop text).

## Approve
User, 2026-12-10: "Approve" (to the launch-time Approve question).

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 7: scan, gate trigger, ignore line; first show scenarios a to d failing | scenarios b and c pass |
| 1 | A | 2 | terra:medium | After 2, 3, 4: write the ten entries from tracked sources | `pwsh -NoProfile -File tools/loop-lint.ps1` prints LOOP-LINT: PASS |
| 1 | A | 3 | terra:medium | After 1, 5, 6: index, template line, planning note | scenario a prints 10 and scenario d finds all three files |

## For Codex
Role: terra (`docs/agents.md`), because it is a small docs build with one script line. The branch is checked out: never switch, merge or commit; run no git commands yourself (scripts such as the gate may run read-only git). Read `AGENTS.md`, then the Files and their sources.
- Build exactly the Plan's After lines for the Files above; no drive-by changes.
- Run scenarios a to d and show them failing first; build; run them and `pwsh -NoProfile -File tools/gate.ps1 -Task Loop52-intent-library -Offline`.
- Post [STEP n START] and [STEP n DONE] as their own short updates.
- Stop if the Findings are wrong, a scenario cannot run offline, a change outside Files is needed, or a third major fix is needed.
Report `.coord/reports/Loop52-intent-library.md`, short: summary; change list; behavior changes; out-of-scope files; deviations; checks run.

## Check
Assessment (Loop51a): Claude left at start (2026-12-10): weekly 15%, 5-hour 69%. Decision stops so far: 2 (yes run both; sheet is right).
At Approve (2026-12-10): weekly 14% left, 5-hour 67% left. Decision stops to Approve: 3 (yes run both; sheet is right; this Approve), target 6. Faults the card check caught: 0 (passed first run; the Plan review before it found 5 majors, 3 minors). Builds stopped by a card fault: none (no build yet). Card is over the 4 KB budget.
Launch (2026-12-10): `-Launch` reported 1 change since 963f6f60, `docs/planning.md` from Loop51b (After 6, 7). After 6 and 7 still hold; After 5 and 6 now write the entry's path so later launch checks watch it.
Decision stops with the launch Approve: 4.

Verdict: accepted

### Build result (2026-12-10)
- Gate (offline, round r3): PASS. Review r2: rework (1 major, wrong measurement source in wrap-under-text); fix r3; re-review: accept.
- Fresh reader (Terra low): all three names understood, with limits and source of values. Item chat: `git check-ignore` prints the path; local links resolve to tracked files.
- Bounds: within plan. One blank line added to the planning note by the item chat (docs-only text).
- Misses: build run 1 ended after step 1 with no blocker (env; found at result; rerun as -r2). Gate first failed on a denied build-server pipe (env; passed with build servers off). Wrong source in one entry (code; caught by review).
- Counts: rework verdicts 1; fix runs 1; majors open 0; user decision stops 4; builds stopped by a card fault 0.
- Codex use check:  

## Hand test
User, 2026-12-10: "Looks right" (browsed from the index; not an app change).
Tidy-up: the wrap-entry fix folded into the build commit.
