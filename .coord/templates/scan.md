# Backlog scan: <selected slugs>

Task: Loop0-backlog-scan-audit
Work folder: <absolute snapshot path>

Brief for one read-only Codex `quick` run (Terra low), covering all selected ideas. Work only in the detached snapshot
`<absolute snapshot path>` at `<full sha>`. Read each idea's Plan row and named screenshots in the snapshot; report missing screenshots as questions. Do not edit files, plan a fix, or commit. Return a short report with evidence for each idea in your final message; the chat saves each section to `.coord/research/<slug>.md`.

For each idea, use this format:

Scanned at: <full sha>

## Kind
<bug | feature | polish | process, and why>

## Now
<What the app does today, with repo-relative file:line evidence.>

## Where
One backticked repo-relative file path per bullet; put symbols after the path. No folders or globs.
- `path/to/file` — <symbols, callers or shared state>

## Size and tier
<Size guess; Low | Medium | High with a reason slug from docs/loop.md, Tiers.>

## Risk
<What is uncertain or likely to affect other behavior.>

## Links
<Other backlog slugs this overlaps, depends on, or would make easier; say how, or None.>

## Questions
<Questions for the user, or None. No plan and no fix.>
