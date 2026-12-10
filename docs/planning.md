# Planning an item

## Capture and opening
The Skill tool refuses pstack skills except the first-line `/pstack:poteto-mode`. For any other pstack skill, find its `SKILL.md` under the versioned pstack plugin folder (look up the version; never hard-code it), read it and follow it.

For an idea, use `/pstack:in-your-own-words` to play back the goal and problem. Keep the user's words, goal and problem in the one-line pending row; do not sharpen or create a card yet. When planning starts, use in-your-own-words and `/pstack:sharpen` in one reply. One yes names the model and effort and authorizes both read-only Findings and Plan review runs. Show each preview and record its OK quoting that yes, including when its brief changes. A different model or effort needs a new yes.

## Findings and interview
Always run `/pstack:how`: Medium and High use Codex; Low uses the chat's own scout. Medium and High also use a Codex `/pstack:interrogate` Plan review. Use `/pstack:tdd` for a bug, a UI lab for visible design, `/pstack:reframe` for unclear words, and `/pstack:architect` for new structure when needed. Name skipped steps and why on the card. No step runs for show.

After Findings, draft one interview sheet with a works example, never/keep, what is not included, and UI look where relevant. A doubtful or extra question gets its own reply. Ask an extra question only when its answer changes Files, a Never line or the Run table, code cannot answer it, and a wrong guess costs more than one fix round. The planner settles paths, sandbox, old names, formats and model defaults.

Before Plan, search for old names and their callers. Check every never/always line against today's behavior and name the command that checks it. If a run edits `codex-run.sh`, launch a copy placed beside it so the running wrapper stays intact. Never write a bare "no git": say whether Codex or scripts it runs may use read-only git.

## Plan and Approve

Intent entries live in [docs/intent/](intent/README.md). The user may say just the name; the card’s Like line writes the entry’s path and the part meant. Add an entry only by the library’s grow rule.

Every card's Request includes Your words, Change, Never and You will see; include other fields, such as UI and motion, only when they apply. Only files listed under `## Files` may change; `tools/gate.ps1` reads that list, and any other changed files need an "Out-of-scope files" line in the report.

Write the card against current evidence, including checkable Scenarios as examples and Failure rules as pitfalls, the pstack steps and omissions, stop conditions, and `Planned on:` with the dev commit. The Plan review judges contradictions and weak scenarios. Before showing Approve, run `pwsh -NoProfile -File tools/approve.ps1 -Task <ID-slug> -Check`. It checks card format, coverage, ancestry and launch preview, not plan quality. In `## Files`, use blank lines, `Codex:`, a `Claude before launch...:` header, or `- ` followed by one backticked repo-relative path. Paths use letters, digits, `.`, `_`, `-` and `/`; no empty, `.` or `..` segments. Any `.claude`, `.codex` or `.agents` segment belongs under the Claude header. In the After block, use blank lines or `- N. text` lines (including numbers such as `2.a`); cite every number in a Steps row. Resolve refusals before asking. Approve remains the user's word. That yes covers all Run table runs, up to two fix runs and review. Before every Codex run show its brief's Steps table in the launch preview and record OK quoting that yes; do not ask again. Another model or effort, or work outside the Plan, needs a new yes except under the Step-up rule.

At the end of Plan, inside the split-or-linear offer, offer staged delivery only when the first part is useful alone and a later part depends on what it shows. Write an observable assess line before building: what to inspect and what result changes the next part. Do not stage Low items, overlapping file sets, or parts without such an assessment.

## Wait and launch
If the user says wait at Approve, leave Approve unfilled and the card untracked; set its State and pending row to `waiting to launch`, outside the active cap. When the user says `launch <ID-slug>`, run:

```
pwsh -NoProfile -File tools/approve.ps1 -Task <ID-slug> -Launch
```

A refusal stops the launch. If nothing changed, run the card check and ask Approve. Otherwise, redo the affected After lines, or reread the whole plan when no After line names a change. Set Planned on to current dev, run the card check and ask Approve. Approve remains the user's word.
