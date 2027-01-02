# A46d-old-notes-check-review: lens review of A46d-old-notes-check

Card: .coord/tasks/A46d-old-notes-check.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\A46d-old-notes-check

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `chore/A46d-old-notes-check` (already checked out; never switch, merge, commit or edit product files).
Tier: Medium

## Inputs
- Item card (Request, Plan with "After" and "Must not change", Files, Contracts, Approve)
- Implementer report: `.coord/reports/A46d-old-notes-check.md`; gate report: `.coord/reports/A46d-old-notes-check.gate.md`
- Diff: `git diff a06b8763...HEAD -- product docs`

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. You may build into
`build/A46d-old-notes-check-review` and run `--selftest` once at a time with `ANTINOTEPAD_DATA` set to a new temp folder,
or add a temporary probe there to prove a finding; delete that folder after. Never change files under `product/`.
Load rule: no load or stress runs and no loops you start; if one seems needed, stop and say so with ⚠️⚠️. The app's own
`Store.Save` is normal and allowed. You are the approved run: do not check or switch models.

Look hard at:
- Can any loss of note text, order, slots, Trash, a setting or a custom shortcut still print `upgrade-v080 PASS`?
- `CompareV080` requires equal field counts everywhere except `Settings`: would a correct later app (a new field on a
  note or on the store) fail it, and does the card allow that?
- Does a sample value or expected route depend on the date, time zone or line endings?

## Severity
Follow `docs/stop-rules.md`: list every proven in-scope major and its card line. Off-card findings go under
`## Pending rows`; they never start a fix.

## Write: `.coord/reports/A46d-old-notes-check.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Lens review of the diff | report ends with a VERDICT line |
