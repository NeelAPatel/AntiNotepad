# Loop44a-directors-table implementation report

Status: incomplete. Do not merge or activate this work.

Changes: added a proposed directors list, settings ask rule, dirty-file allowances, shared list reader and a draft merge guard. The implementation and its tests are not complete.

Root cause: the existing guard accepts any numbered title and routes unknown items to Roadmap. The shared READY fallback also contains stale numbers.

Upstream: the main checkout is the authoritative list location. The list does not exist in its current HEAD, so the approved committed-copy fallback cannot work until the list is introduced there. The first merge needs an explicit bootstrap procedure.

Downstream: retired-director enforcement, READY routing, list lint validation, start-card instructions and documentation need completion and review. The draft guard has not been validated and must not be used as a security boundary.

Checked: loop-common selftest, start-card selftest and loop-lint pass. Merge-guard selftest fails at director human because the fixture still relies on the main checkout, which has no list. The test must use a fixture list. No gate or merge-preflight selftest was run; no guard probes or hand test were run. No application was launched.
