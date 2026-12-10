# Loop47-lean-text review

- **Major — Handoff conflicts with the existing second-chat rule.** `docs/loop.md:64` calls for a fresh chat at 200k, while `docs/loop.md:40` allows a second chat only after an hour idle with a large context or on the user's word. Reaching 200k alone satisfies neither condition. The card's Plan **After** requires the 200k notice with the adopted answers applied.
- **Major — Preview approval is no longer recorded.** `docs/loop.md:58` retains showing the launch preview but omits recording the OK for each brief with the Approve yes. Stopgap build rule 1 requires both; the card's Plan **After** makes rules 1–12 permanent.
- **Major — The real-entry-point test loses its observable-result requirement.** `docs/loop.md:59` and `.coord/templates/item.md:36` require a test through the real entry point but do not require it to check what the user would see. Stopgap rule 9 requires both; the card's Plan **After** makes rules 1–12 permanent.
- **Major — Trial failure handling is missing.** `docs/loop.md:66` lists pass criteria and measurements but omits the adopted plan's section 7 instruction on failure: stop, record the failed number and cause in lessons, re-plan that rule with the user, and start no new loop items until it passes. The card's Request explicitly requires trial judging, and Plan **After** applies the interview answers.
- **Minor — The Codex brief's order omits the post-fix checks.** `.coord/templates/item.md:67` says to fix proven majors and report, without saying to rerun checks after a fix; the adopted plan's section 2 includes that rerun.

VERDICT: rework
