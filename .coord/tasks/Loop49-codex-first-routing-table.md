# Loop49-codex-first-routing: the routing table to put in docs/agents.md

**Cheaper rule:** use Codex only when writing the brief, running it and reading its report costs less than Claude doing the job itself, counted per finished item with redo rounds included. A question answerable from about 5 files stays with Claude.

**Automatic fixes:** inside an approved item, up to 2 fix runs happen without asking. Outside one, every launch needs the user's yes.

| Job | Worker, effort | Step up | Split | Basis |
|---|---|---|---|---|
| Talk, plan, decide, check, anything needing the app, a port or a browser | Claude Sonnet medium | Opus on request | none | documented |
| Findings, bulk search and retrieval | Codex `quick`, Terra low, read-only | Terra medium if the report misses files | none | measured (1 run) |
| Pitfall review of a Plan (Medium and High items) | Codex `terra`, Terra medium, read-only | High on High-tier items | none | measured (1 run) |
| Build, and writing and running offline tests | Codex `terra`, Terra medium | step-up rule | Luna medium workers for 2+ independent file sets | measured; split guessed |
| Standalone small fix, 1-2 known files | Codex `quick`, Terra low; Haiku only with a yes | step-up rule | none | guessed |
| Hard bug: timing, shared state, unclear cause | Codex `worker`, Terra High | Sol or xhigh on request | none | documented |
| Code review (in-run and separate) | Codex `terra` or `reviewer`, Terra medium | High per the step-up rule | read-only | measured (3 diffs) |
| Large item with parallel parts | Codex `director`, Terra medium | step-up rule | Luna medium workers | guessed |
| Design review (High tier) | Claude Sonnet high | Opus on request | none | documented |
| Backlog scouting | Codex `quick`, Terra low, read-only | none | none | guessed |
| Reading a long log inside a chat | one Claude Haiku background reader | none | 1 | guessed |
