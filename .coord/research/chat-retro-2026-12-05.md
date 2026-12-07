# Chat retrospective, 2026-11-24 to 2026-12-05 (brainstorm input)

Read-only. Source: 79 chats since Loop v6 went live, digested locally (your messages verbatim, relays, key lines; `build/chat-digest/`, not committed), then 4 read-only Codex slice reviews (gpt-6-luna medium): directors, A40 family, app items, Loop/T tools. Slice reports: `.coord/logs/Retro-<slice>.quick.last.md`. Counts are rough event counts, not hours.

## Five patterns that show up in every slice

| # | Pattern | Evidence | Your cost |
|---|---|---|---|
| 1 | **Checks pass, you find the visual or motion bug** | A40i hover snap and rail edges (both passed child checks), A40c selected-row hover, A40d spacing, A40f sections vanish, A39d undo hover area, A44 tray icon color, T26 bar, item-tree overlaps | 8-10 hand-test rounds in A40 alone; 15-20 in tools |
| 2 | **Plans miss what you meant** | T27 two ports ("one port, one site"), A39 layout re-planned 3 times, A39c re-oriented after A40, A44 too many decisions at once, ~35 lab vs principles mismatches | 10-20 re-explaining turns per slice |
| 3 | **READY is not ready** | T29 (6 preflight problems after you typed `/merge-task`), T23, Loop24, A44 (commits not building alone), T28/T29 reports missing sections | Extra merge round trips |
| 4 | **Long Codex runs with no visible progress** | A40f/A40l 45-minute timeouts (4+), item tree "42 minutes on the codex run", "how much longer", "why did this stop" (A41) | 8-10+ status turns per slice |
| 5 | **You route the work** | Hidden sub-chats ("if its not explicitly shown in my sidebar i wont be aware of it"), relays, typed commands, per-launch approvals, ~20 decision turns per slice | The biggest share of your involvement |

## What worked (keep)
- Labs you can click and lock (A40 Control lab); one family at a time.
- The final side-by-side umbrella check (it found what the child checks missed).
- Checks built around a real failure (Loop21 mock run with a deliberate break, A44 icon-color check, Loop27 ready check).
- Directors merge only on your typed command; your control stays intact.
- Familiar conventions kept (phase cards, IDs, output style); you pushed back when they were at risk.

## Options per pattern (to discuss, not decided)

| Pattern | Option | Trade-off |
|---|---|---|
| 1 Visual | Headless render + scripted pointer/keyboard paths in `--selftest` (hover in, hover out over time, hit areas, equal edges and gaps), compared to lab references | No real Mica/translucency; needs reference images per control |
| 1 Visual | Agent "look pass" before any hand test: screenshots of default/hover/pressed and a short frame strip, attached to the hand-test request | Costs some Claude vision tokens per item; you still judge feel |
| 1 Visual | Background window capture of a dev copy (UI Automation input, one-window capture) | Real compositor pixels; Claude-side only; window must exist on a monitor |
| 2 Plans | Plan template adds a "You will see" block (what changes, where, how to toggle) and fixed questions for tools (ports, one site, launch) | Slightly longer plans |
| 2 Plans | "Current decisions" block frozen before build (tree, owners, out of scope) | Must be kept current across umbrellas |
| 3 READY | READY printable only by `merge-preflight -Ready`; hook warns on hand-typed READY | Small; mostly enforcement of an existing rule |
| 4 Progress | Short bounded Codex runs (A40f split-runs trial) plus a zero-token progress line (status file from `codex exec --json`, shown in the Terminal panel or Atlas) | T26 showed the overlay mod is hard; a plain line is cheap |
| 5 Routing | One "waiting on you" panel in the Atlas, per chat with a link; batch approvals by milestone; one Codex model/effort default per role per day | Medium build; changes how you start your day |
| 5 Routing | `/merge-task` refuses outside the item's director; demo/helper chats only on your word | Small |

## Open questions for you
1. Which hurts most: visual bugs you catch (1), re-explaining intent (2) or routing (5)?
2. For visual checks, is "agent looks before you do" enough, or do you want agents to own the pass/fail call for some controls?
3. Are you open to batching approvals once per milestone instead of per step?
4. Should short Codex runs become the default (A40f trial), accepting more runs?
