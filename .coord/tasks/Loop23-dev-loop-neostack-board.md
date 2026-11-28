# Loop23-dev-loop-neostack board

Umbrella branch `chore/Loop23-dev-loop-neostack`. Children merge here `--no-ff` on the user's typed `/merge-task`; the umbrella merges to dev once at the end.

| Order | Child | State | Landed |
|---|---|---|---|
| - | Loop23a-precedence-map | research done (report) | report copied before umbrella merge |
| - | Loop23b-hook-lint-audit | research done (report) | report copied before umbrella merge |
| - | Loop23f-ci-research | research done (report) | report copied before umbrella merge |
| - | Loop23g-pr-roadmap-research | research done (report) | report copied before umbrella merge |
| 1 | Loop23c-pstack-update | merged | 2026-11-28 |
| 2 | Loop23e-codex-use | merged | 2026-11-28 |
| 3 | Loop23d-chat-tree-template | plan ready (adds no-merge-button and command-format rules); next | |
| 4 | Loop23h-approve-cap-by-activity | plan ready; build after d | |

Parent gate runs `-LooseScope`: each child's own gate checks its Files.
