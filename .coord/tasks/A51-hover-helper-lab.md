# A51-hover-helper-lab: preview page of the controls, today and after

Card: .coord/tasks/A51-hover-helper.md

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad
Role: terra (gpt-6.1-terra medium), a new lab page. Never launch or kill AntiNotepad, switch, merge or commit.
You are in the main checkout, which other chats share: create only `tools/playground/a51-hover-lab.html`.
Read `AGENTS.md`, the card, `docs/ui-checklist.md`, `docs/design-contract.md`,
`.coord/reports/A51-hover-helper-findings-run2.md` (control map) and `.coord/reports/A51-hover-helper-probe.txt` (measured).

## What the page is for
The user wants to see, before any product code, exactly which controls get tested and moved to the shared hover helper,
how each behaves today, and how it should behave after. The user is new to testing: plain words, short labels, US spelling.

## Page
- One self-contained HTML file: no network, no external fonts or scripts. Light and dark switch. Fits a narrow side pane
  (about 500 px) and a wide window.
- Top: one short note that this is a browser imitation, not the app. Then a summary table: control, where the user meets
  it in the app, "stuck highlight today?", what changes, and evidence: "measured" (only shared button, toast action, row
  button: see the probe) or "read from code, not run".
- One card per control with two live copies side by side, **Today** and **After**: shared button, toast action button,
  toggle, segmented control, chips, text field with its clear button, number stepper buttons, slider, dropdown (choice
  field), list and menu-style rows, and the row button as "already right, the model to follow".
- Looks come from the token files under `product/AntiNotepad` (colors, alphas, radii, sizes); do not invent values. Hover
  and press fade 83 ms; disabled fade 160 ms.
- Each copy works with a real mouse and shows its current state word under it: rest, hover, pressed, disabled.
- Buttons per card to replay: press then drag off and release; hide the window mid-press; a disabled switch. Replays
  move a drawn pointer slowly enough to follow.
- **Today** must copy the code's real behavior, quirks included. Toast today: holding shows the hover shade (alpha .14),
  drag off and release leaves .28 until the pointer comes back and leaves. **After** toast: pressed shade while held,
  clear on release. For other controls Today and After should look and act the same unless the code shows otherwise;
  say "no visible change" on those cards instead of inventing a difference.
- Bottom: "Left alone" (editor hover, the pad's bar reveal and expanding chip, the toast's pause timer, look changes) and
  "How each will be tested" in one line per control: press, drag off, release; hide mid-press; turn off the parent;
  plus keyboard press, hold-to-repeat, slider drag, selected plus hover where they apply.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Read the real controls and tokens | Every card's Today behavior and colors trace to a file |
| 1 | A | 2 | terra:medium | Build the page | All cards work with a mouse and by replay, in light and dark, with no console error |

## Done means
The file exists, has no external reference, and its script has no syntax error (check offline). You cannot open a
browser; the chat checks it on screen. Final message: short, what each card shows and anything you had to guess.
Never write a report file.

## Files
- `tools/playground/a51-hover-lab.html`
