# Loop54-item-numbering lens review

## Findings (proven)

1. **[major] Existing cards bypass number and era validation** — [tools/item-id.ps1:131](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/tools/item-id.ps1:131>) returns success for any matching card before checking the era or number owner. A read-only probe of `check E9:A44-dev-copy-identity -Root .` returned exit 0 even though Era 9 does not exist. The same shortcut lets a newly created card bypass the held-slug check, including through [approve.ps1:249](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/tools/approve.ps1:249>). This violates Plan lines 4 and 6. Preserve acceptance of historical names through era-aware inventory or explicit historical exceptions, then validate other cards against their reservation.

2. **[major] Any slug is accepted for an issued number when a step letter is present** — [tools/item-id.ps1:133](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/tools/item-id.ps1:133>) returns immediately for any lettered step without checking its identity. `check A45z-anything -Root .` returned exit 0, although A45 is held by `release-e2e`. Plan line 4 requires steps to be checked under their item’s number and another slug to be refused. Validate step names against recorded or explicitly accepted steps.

3. **[major] Existing retired-L names are refused** — [tools/item-id.ps1:125](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/tools/item-id.ps1:125>) excludes `L` before the existing-card exception runs. `check L6-lv4-docs-diet -Root .` returned `Malformed name`, exit 1, despite its existing card. Plan line 4 and the failure rule require existing names to remain accepted. Permit historical L names without making L an allocatable prefix.

4. **[major] Loop lint does not enforce issued names** — [tools/loop-lint.ps1:50](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/tools/loop-lint.ps1:50>) adds only the working-versus-archive check; its remaining name rule at line 72 checks a different set of stale prefixes. It never invokes the new checker or validates names against counters. Thus malformed, unissued, or conflicting names in the files it scans are not refused as Plan line 4 requires. Integrate era-aware name validation into the relevant lint inputs.

5. **[major] Changing eras is outside the allocation lock** — `next` takes the lock before reading the current era at [tools/item-id.ps1:72](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/tools/item-id.ps1:72>), but `new-era` reads and replaces `eras.json` at [line 141](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/tools/item-id.ps1:141>) without that lock. A `next` call can read Era 1, then `new-era` can make Era 2 current before `next` records and returns its Era 1 reservation. The returned untagged name then denotes the current era under Plan line 6, although its reservation is in the previous era. Serialize the era transition with allocation using the same lock.

## Pending rows

These are outside the card’s Files or expressly excluded roadmap-page scope; they should not trigger a fix in this item.

- [.claude/skills/next-task/SKILL.md:31](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/.claude/skills/next-task/SKILL.md:31>) still directs the director to assign the next free number on scope confirmation, potentially before the sub-chat request.
- [docs/playbook.md:27](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/docs/playbook.md:27>) presents L as a current prefix with a current owner.
- [docs/wiki/Triage-and-Lessons.md:24](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/docs/wiki/Triage-and-Lessons.md:24>) says the two automatic fixes are `-r2` and `-r3`, with approval at `-r4`.
- [docs/wiki/Glossary.md:17](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/docs/wiki/Glossary.md:17>), [tools/playground/loop-map.html:61](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/tools/playground/loop-map.html:61>), and [tools/roadmap/index.html:560](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/tools/roadmap/index.html:560>) associate numbering with scope or idea confirmation.
- [docs/wiki/images/loop-v5-flow.svg:79](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/docs/wiki/images/loop-v5-flow.svg:79>) shows rework as `-r2, -r3`. The corresponding [v3.1 image:79](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/docs/wiki/images/loop-v3-1-flow.svg:79>) and [worked example:26](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/docs/wiki/Worked-Example-Loop2.md:26>) describe historical workflow and should be assessed as history before changing them.
- [docs/decisions.md:153](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/docs/decisions.md:153>) records the historical addition of L; it is not a current-prefix instruction. The dotted-round wording in [.coord/pending.md:20](<F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop54-item-numbering/.coord/pending.md:20>) records the earlier request and is outside the review diff.

The search found the in-scope round template and review skill using `-r1` first. Historical cards, briefs, and reports contain old names and are preserved by the card.

## Behavior changes check

The base implementer report says the command is an unimplemented stub and existing behavior is unchanged; that no longer matches the diff. Round reports describe portions of the implementation, but the base report does not provide a current consolidated behavior-change list. The r4 report records the inventory uncertainties and its subsequent A and D counter corrections.

## Scope and plan check

The scoped diff changes 15 files, all named in the card’s Files list. The changes serve the numbering plan; no unrelated product changes were found in that diff. The gate report records a pass at `48bdf3c`, while the reviewed HEAD is `58d6f44`, so that report does not establish a gate pass for the reviewed HEAD.

`.coord/directors.json` parses as JSON. Its Era 1 counters are A47 with A60 skipped, D15, T31, and Loop54, as requested. The r4 report lists unsettled inventory entries. The file records Loop54 as working; A46 and A47 appear as planned in pending rather than working.

## Unproven risks

- Concurrent allocation itself has a shared exclusive file lock in source, but I could not run its parallel fixture in this sandbox.
- Atomic replacement and failure cleanup were inspected in source; a partial-write failure was not induced.
- The instructions say not to reuse a round name, but this review did not establish whether every operational path checks existing round cards and reports before creating one.

## Checks run

- `pwsh -NoProfile -File tools/item-id.ps1 -SelfTest` — **not completed**: the read-only sandbox denied creation of its temporary fixture under `%TEMP%`. No escalation was requested because this review was explicitly restricted to read-only work.
- Read-only `check` probes using the current worktree as `-Root` — results documented above; `A45-other` was refused and `E1:A44-dev-copy-identity` passed.
- Parsed `directors.json`, inspected the scoped diff, card, round reports and gate report, and searched repository guidance. No files were edited; no gate was run.

VERDICT: rework

