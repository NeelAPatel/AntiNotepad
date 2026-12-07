# Loop39-chat-size-guard findings (2026-12-07)

2026-12-07, from this project's chat logs (14 days). Size = last reply's input + cached tokens.
- **Numbers:** fresh chat median 84k; first call after compaction median 99k; growth per turn p50 5k, p90 27k. Keep warn 160k, block 200k, tool check 220k, override +40k.
- **Auto-compaction already fires near 202-246k** (Sonnet, 12-05 to 12-07), near 367k before. User settings now say `auto` per model (old: Sonnet 500k, Opus 400k). So the desktop app honors the window (inferred). It would beat the guard's tool check: set `autoCompactWindow: 340000` in `.claude/settings.local.json` (fires about 250k, ratio 0.71-0.74; Opus not measured).
- **Keep/drop text:** item from the chat title or the brief's `ID:` line, then its card; director from `.coord/directors/<slug>.md`; neither: a generic keep/drop list.
- **Recommendation:** new-chat prompt if the chat was compacted once, or the card's newest section is Plan, Check or Hand test (a phase is done). Otherwise `/compact`.
- **Machine tags in logs:** `<task-notification>`; `Another Claude session sent a message:` then `<cross-session-message>` or `<agent-message>`; bare tag when queued; a leading `<system-reminder>` may precede. Exact hook text for other chats: not tested.
- **Switch:** silent unless `ANTINOTEPAD_LOOP=1`.
- **Merge guard clash:** a handed-back `/merge-task` is not a typed command, so after the phrase the user retypes slash commands.
- **Open the new chat for me:** test not run (needs a chat start). Left out.
