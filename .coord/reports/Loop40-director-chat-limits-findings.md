# Loop40-director-chat-limits findings (2026-12-07)

Sources: the app's context reading (`get_usage`) for this chat and Loop Hub 6; compaction markers in this project's
chat logs (last 21 days); user settings, read only. Size = input + cached tokens of the last reply.

## (a) Where auto-compaction fires
- **Now: about 368k.** Both chats read window 400,000, compacts at 92%. Matches the user's panel (400k less 33k).
- It has moved. Sonnet auto-compactions in the logs:

| When (log time, UTC) | Fired near |
|---|---|
| 12-01 21:09 | 467k (one case; old setting was 500k) |
| 12-02 to 12-05 05:38 | 355-373k (a 275k case on 12-04) |
| 12-05 05:52 to 12-07 18:30 | 203-246k (a 317k case on 12-05) |
| Today after 12-07 19:11 | none seen; one chat reached 327k |

- User settings say `autoCompactWindow: "auto"` for Sonnet and Opus (old: 500k and 400k). So the value behind `auto`
  can change without an edit here (inferred from the table). Opus's current point: not measured.

## (b) `autoCompactWindow: 340000`
Do not set it. Not applied today. It would fire below 400k (about 307k if the 33k buffer holds; Loop39 estimated 250k),
before the director warn at 320k. `docs/claude-hooks.md` still says it is applied: fix that line.

## (c) Can a 400k director block be reached?
**No, not with today's setting.** Compaction at about 368k fires first and the guard counts a compaction as size 0. The
420k tool check is above the 400k window. Only the 320k warning would ever show. To reach 400k the window must be about
460k or more; 500k gives compaction near 467k (seen once, 12-01), above both 400k and 420k.

## (d) Running chats
Yes. Each hook call starts `pwsh -File tools/chat-guard.ps1` afresh from the chat's project folder, so a merged script
applies at the next message or tool call. Chats start in the main checkout, so a worktree copy affects no live chat.
Whether a running chat picks up a changed `autoCompactWindow`: not tested.

## Director identification
The scanner already returns the last `custom-title` entry. All director chats found in the logs (Master 2-8, Loop Hub
1-6, Roadmap Hub 2, PStack Manager) carry it and match the existing pattern, with `[Closed]` stripped. One old title
(`Era0 - Master 0 - ...`) does not match; it is closed. The pattern is used only for advice today (line 116); limits are
fixed before the log is read (line 138), so the choice must move after `Read-Log`. A title is editable: any chat renamed
to `Loop Hub N` gets director limits.

## Side note
Loop Hub 6 read 193k during Findings, so it will meet the current 200k block before this item merges.
