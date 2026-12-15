# Loop54-item-numbering-r9

## Summary

Updated the round and subchat templates and stop rules to state the current numbering rules.

## Diff

```diff
diff --git a/.coord/templates/round.md b/.coord/templates/round.md
index 105216fe..7eb66603 100644
--- a/.coord/templates/round.md
+++ b/.coord/templates/round.md
@@ -1,6 +1,7 @@
 # <ID-slug>-rN: <what this round fixes>
 
 Card: .coord/tasks/<ID-slug>.md
+Round name: the first fix is `-r1`, then `-r2`; whole numbers only, no dots; never reuse an existing round name. A third fix (`-r3`) needs the card's `Rounds raised` line.
 
 Rework round of `<ID-slug>` (`docs/loop.md`). Read the item card `.coord/tasks/<ID-slug>.md` first: its Plan, Files,
 Contracts and "For Codex" section still apply unless this file says otherwise.
diff --git a/.coord/templates/subchat.md b/.coord/templates/subchat.md
index 84d8e327..664c5395 100644
--- a/.coord/templates/subchat.md
+++ b/.coord/templates/subchat.md
@@ -1,6 +1,7 @@
 /pstack:poteto-mode
 Your first action is a Skill tool call with skill `pstack:poteto-mode`. If it is refused, check your working directory first (it must be the main checkout, `<absolute path of the repo with dev checked out>`, not a worktree), then reply with one line and a code block holding `/pstack:poteto-mode <ID-slug>: work the brief above, Findings then Plan, stop at Approve`, then stop.
 ID: <ID-slug>
+ID source: a director ran `pwsh -NoProfile -File tools/item-id.ps1 next <prefix> <slug> -Said "<the user's words>"`; never pick a number yourself.
 Parent: <chat name and id>
 Level: <n>
 Goal: <goal>
diff --git a/docs/stop-rules.md b/docs/stop-rules.md
index 228c1c9f..30e336d6 100644
--- a/docs/stop-rules.md
+++ b/docs/stop-rules.md
@@ -2,7 +2,7 @@
 
 The first review lists every in-scope major it can prove, citing the card criterion or failure rule. A re-review checks the earlier findings' fixes and the lines and paths each fix changed; a proven new major there enters the stop rule. Elsewhere a new major counts only for data loss, acting without the user or a safety break. Findings outside the card criteria go under `## Pending rows` in the review report; the item chat copies them as unnumbered rows to `.coord/pending.md`. They never start a fix. A fault that only stops and waits is recorded, not fixed.
 
-Every fix, including a text fix, gets an `-rN` name and a separate review report. When a major comes from the plan, Claude fixes the card first; that is not a fix round. If the same part has majors in two consecutive rounds, or open majors are not shrinking, stop fixing and re-plan with a failing scenario for that part. Up to two fix runs are automatic under the approved Run table. A third rework verdict asks the user; only the user may raise the limit. After the user's message the item chat writes `Rounds raised (user, YYYY-MM-DD, up to -rN): "<user's words verbatim>"` on the card. It covers only rounds through that number.
+Every fix, including a text fix, gets the next whole `-rN` name (the first is `-r1`; no dots) and a separate review report. When a major comes from the plan, Claude fixes the card first; that is not a fix round. If the same part has majors in two consecutive rounds, or open majors are not shrinking, stop fixing and re-plan with a failing scenario for that part. Up to two fix runs are automatic under the approved Run table. A third rework verdict asks the user; only the user may raise the limit. After the user's message the item chat writes `Rounds raised (user, YYYY-MM-DD, up to -rN): "<user's words verbatim>"` on the card. It covers only rounds through that number.
 
 For READY with open findings, the user must first agree to the limits. After their message the item chat writes `Limits accepted (user, YYYY-MM-DD, <round>): "<user's words verbatim>"; findings: <numbers>` in Check, sets its verdict to `accepted (limits accepted: <round>)`, and sets STATUS to `accepted`. Answer an ask-user verdict first. Text cannot prove who spoke: the quote must match a user message in the chat; these lines prevent accidents, not deceit. High tier retains its separate review and design review.
 
```

## Lint output

```text
  WARN budget: docs/loop.md is 9636 bytes (budget 8192)
  WARN budget: .coord/lessons.md is 6783 bytes (budget 3072)
  WARN budget: .coord/tasks/Loop54-item-numbering.md is 11385 bytes (budget 4096)
LOOP-LINT: PASS (84 files)
```
