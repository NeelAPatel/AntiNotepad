# Loop45-remove-phone-tailscale: remove phone and Tailscale wording from the live loop files

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Low · docs-text
State: accepted
Branch: `chore/Loop45-remove-phone-tailscale` (created at Approve)
Overrides: user, 2026-12-09: phone and Tailscale are no longer a project consideration; pages are localhost only.
Director: Loop Hub 8 local_bbeeb7d1-c673-4074-82ea-dfeb2de1c2be

## Children
None.

## Request
User, 2026-12-09: "Phone usage and tailscale considerations need to be removed from the project. theres no reason for them to exist. Tailscale url will be on case by case basis otherwise its localhost only." Also: "phone usage is irrelevant", and "disable and remove whatever keeps triggering for the tailscale and phone considerations --> commit to dev".

Wanted: live loop text and tools stop mentioning, requiring or checking phone use, mobile layout, touch targets for the loop's own pages, or Tailscale addresses. A Tailscale address is made only when the user asks, for one page.

- **Known hits (director's quick sweep, not complete):** `.claude/skills/roadmap/SKILL.md` line 16 ("Only when the user asks for it elsewhere (phone)"); `.coord/roadmap.html` line 11 (comment: "stacks to two lines on phones"); `tools/playground/loop-map.html` line 112 ("SendUserFile: reports to your phone"). Findings must sweep `docs/`, `AGENTS.md`, `.claude/` (rules, skills, output styles, settings), `.coord/templates/`, `tools/` and `tools/playground/` for more.
- **Leave alone:** historical task cards, reports and archives; `docs/research/` and design docs where "touch target" or "phone" is about the app's own UI or a Fluent/Material measurement; the lab pages' "phone rubber band" wording (it is about overscroll, not phone use).
- **Do not touch:** other chats' Tailscale serve entries on this machine; `tools/playground-serve.ps1` (it already accepts localhost only); the app's own code.
- **Must not change:** any rule unrelated to phone or Tailscale; the roadmap page's content; behavior of any tool.
- **Done when:** a sweep of the live files above finds no phone or Tailscale requirement left (a one-line list of what was kept and why); the roadmap and loop-map pages still open on localhost; the gate passes; the change is one tidy commit on the item branch.

## Findings
Sweep of docs/, AGENTS.md, CLAUDE.md, .claude/ (rules, skills, settings), .coord/templates/, tools/ and tools/playground/ (2026-12-09):
- **Live hits to edit (2):**
  - `.claude/skills/roadmap/SKILL.md` lines 16-17: the "publish a snapshot elsewhere (phone)" paragraph.
  - `tools/playground/loop-map.html` line 112: card text "SendUserFile: reports to your phone".
- **Not tracked, so not committable:** `.coord/roadmap.html` line 11 is gitignored (a local generated copy). The tracked page `tools/roadmap/index.html` has no phone wording.
- **Clean:** docs/*.md, AGENTS.md, CLAUDE.md, .claude/rules, other skills, settings.json, .coord/templates, tools/*.ps1 have no phone or Tailscale text.
- **Kept on purpose:** `tools/roadmap/index.html` narrow-width `@media` rule (layout, no phone requirement; removing it changes behavior); a20 lab "phone rubber band" (overscroll); old cards, reports, research.
- **Belongs to the sibling item `Loop46-reply-format-lock`:** untracked `tools/playground/reply-*` files and `.coord/research/*` mention phone/Tailscale; they are not committed, so left alone here.
- **Outside the repo:** the memory note "No phone or Tailscale" is a reminder, not a trigger; no hook or setting here fires on either word.

## Plan
1. Roadmap skill: delete the "elsewhere (phone)" paragraph. Snapshot publishing is dropped from the skill; `roadmap-data.ps1 -Snapshot` stays as a tool.
2. Loop-map: change the card text to "SendUserFile: files shown in the app" (same card, no phone).
3. Re-sweep the two files, run the gate, one commit.
Risk: low, text only. Undo: revert one commit.

## Files
- `.claude/skills/roadmap/SKILL.md`
- `tools/playground/loop-map.html`

## Contracts
None: no code, no tool behavior changes.

## Approve
Approve (user, 2026-12-09)

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | Remove phone paragraph from roadmap skill | sweep of file finds no phone |
| 1 | A | 2 | main | Reword loop-map card line 112 | sweep finds no phone; page opens |
| 1 | A | 3 | main | Gate, one commit, hand test both pages | gate green; pages open on localhost |

## For Codex
No Codex run: docs-only text, edited by the item chat.

## Check
- Verdict: accepted.
- Gate PASS (loop-only). Re-sweep of both edited files finds no phone or Tailscale text. Approve overlap on loop-map.html with Loop44a-directors-table overridden by the user (2026-12-09).

## Hand test
Roadmap and loop-map pages open on localhost; user: "Look fine" (2026-12-09).
