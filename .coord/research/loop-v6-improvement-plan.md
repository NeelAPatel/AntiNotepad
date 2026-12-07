# How to make loop v6.0.0 better: master plan (2026-12-07, written by Loop Hub 5 for Loop Hub 6)

Replaces the order in `loop-plan-2026-12-07.md` (its ticket detail still holds). Nothing here is built unless marked.

## 0. Goals (the user's words, 2026-12-07)
1. Use Codex better; today "Claude usage is almost 3:1 to codex" (user's reading; not measured by us).
2. Claude orchestrates and reasons; Codex does the scoped work.
3. Cut Claude usage: retries, UI/UX misunderstandings (no shared vocabulary), nobody testing optically before the user.
4. Reliability: hooks and lints enforce the cycle **without losing flexibility**.
5. Use pstack more. 6. Use Claude Code Desktop tools more.
North star (user): trust the agents the way the pstack author does; stop being the checker and the router.

## 1. Evidence
| Source | Finding |
|---|---|
| `chat-retro-2026-12-05.md` (79 chats) | (1) checks pass, user finds the visual or motion bug; (2) plans miss intent; (3) READY not ready; (4) long silent Codex runs; (5) user does the routing |
| `loop-waste-2026-12-07.md` | 74% of recent usage above 150k history; 65.5% re-reading; 37% in machine-woken turns; 28% two explorations; 18% directors; 48% of item-chat usage between first and last Codex run; new chat first call about 83k |
| Loop33 (parked) | 5 Codex runs, about 100 Claude calls; Codex could not run the key test; thin plan; every fix needed a new preview, yes and review; Sol named only in a grey block; advisor used against the user's preference |
| `chat-size-guard-test.md` | a hook can block; `/compact` passes; phone shows nothing; mid-turn growth needs a tool-time check; `autoCompactWindow` works headless |
| Loop map (`tools/playground/loop-map.html`) | rule conflicts and words-only rules. It shows the loop **as written**; its "plan next" box is stale |

**Already live:** Loop29 READY hook; Loop30 merge only in director chats; Loop31 launch preview and OK; Loop32 chat start/report/rename rules (text); T30 headless visual check (Settings rail only, flaky once). No git hooks; `guard-bash` logs only.

## 2. Principles
- **P1 Enforce, don't ask.** `.md`, memory and chat messages are requests. A rule that matters gets a hook, script refusal, permission rule or gate step.
- **P2 Flexible:** every block has a typed, logged override; new blocks run warn-only first unless the user says otherwise (Loop30 needed 4 rounds for false blocks); every hook has a self-test and fails loudly.
- **P3 Claude reads summaries, not logs.** Codex returns short structured results.
- **P4 One pass:** a brief is launched only when Codex can check its own work.
- **P5 Agents look before the user does.**
- **P6 No new chores for the user.** Anything written must be written by agents inside an existing step.
- **P7 Atomic:** one ticket at a time, each measured, the next adjusted.

## 3. Problems, fix, and what enforces it
### A. Claude usage
| ID | Problem | Fix | Enforced by | Ticket |
|---|---|---|---|---|
| A1 | Huge histories | warn 160k, block 200k, copy-ready `/compact`, override phrase, backstop setting | prompt + tool hooks | Loop39 (card) |
| A2 | One chat holds a whole item | parts p1 plan, p2 build, p3 check/hand test; card carries hand-over | hook: part owner may run its commands | chat-parts |
| A3 | 83k before work | measure what loads; switch off unused plugins, connectors, skills for this project | settings | light-chat-start |
| A4 | Directors grow too | director parts by size; notes file is the memory | A1 hook | with A2 |
| A5 | Advisor re-reads whole chat | turn `advisorModel` off or bar it in item/director chats; use Codex Sol for a second opinion | user setting | no code |
| A6 | Chats wake each other | message only READY, major done, block, or request | PreToolUse SendMessage hook | quiet-chats |
| A7 | Status upkeep (6.7%) | wrapper writes the STATUS row; fewer title/list calls | wrapper | Loop38 |
| A8 | Explorations with no limit (28%) | budget and stop point agreed before start; part split | director rule + A1 | habit |
| A9 | Cheap work on a costly model | mechanical parts on Haiku/lower effort (`set_session_model`, agent files) | agent configs | with A2 |

### B. Codex does more, better
| ID | Problem | Fix | Enforced by | Ticket |
|---|---|---|---|---|
| B1 | No common usage number | capture tokens per run from `codex exec --json`; compare with Claude per item | wrapper | codex-run-report |
| B2 | Silent runs, 45-min timeouts | `--json` events to a progress file, tailed in a Terminal tab (no tokens); end-of-run report: turns, commands, failures, retries, time, where stuck; short bounded runs | wrapper | codex-run-report |
| B3 | Claude reads logs and diffs | `--output-schema`: verdict, failing checks, files, open questions, in under 40 lines | wrapper | codex-run-report |
| B4 | Rework starts cold | `codex exec resume` for fix rounds; compare cost with a fresh run | wrapper | codex-resume-rounds |
| B5 | Rerun after rerun | refuse 3rd build run or 2nd review without the user's reason; model and run count in plain words | preview script | Loop37 (card) |
| B6 | Codex cannot run the checks | each check marked Codex or chat; keep sandbox-safe paths; fix flaky ones | preview refuses a brief without it | Loop34 + T31 |
| B7 | Claude does Codex-shaped work | default to Codex: Findings scouts, log triage, test writing, diff summaries, inventories, measurement scripts. Claude keeps talk, plan, judgment, screen work | nudge hook, then plan-field check | codex-first |
| B8 | Sol by accident | `next-task` hard-codes `director`; pick role by job | loop-lint compares skill text with `agents.md` | loop-rule-conflicts |
| B9 | Rules disagree on rework approval | one rule: user's yes per launch, preview shows the work (goal, files, done, model, risk) | wrapper (live) | loop-rule-conflicts |

### C. Intent and vocabulary
| ID | Problem | Fix | Enforced by | Ticket |
|---|---|---|---|---|
| C1 | Agent picks one reading | Plan has "In my own words" (`/pstack:in-your-own-words`) | card lint | Loop34 |
| C2 | Plan unclear to approve | "You will see": what changes, where, how to try it | card lint | Loop34 |
| C3 | Questions too many or none | at most 1-2, only when readings lead to different builds, each with a recommended answer | template | Loop34 |
| C4 | Thin briefs | `/pstack:sharpen` the For Codex section; edge cases field | preview refuses empty fields | Loop34 |
| C5 | User lacks the words | `docs/design-language.md`: your words, expert term, what you liked, how to check. Written by the item chat at hand test, read at Plan ("Your words → terms"), `/pstack:reframe` for new ones. Seeded by a read-only Codex pass over past hand tests | lint: UI plan missing the line fails | design-language |
| C6 | Decisions drift in long items | frozen "Current decisions" block before build | card section, carried across parts | chat-parts |
| C7 | Words fail for looks | show 2-3 clickable options or a mock first (lab-first already) | AGENTS.md rule + Plan field | Loop34 |

### D. Optical testing (agents look first)
| ID | Step | Detail | Limit |
|---|---|---|---|
| D1 | Fix the flaky rail check | name why no frames are drawn; tell "not measured" from "broken" | cause unknown |
| D2 | State sheets | headless render of each control: default, hover, pressed, focus, light/dark, to PNG | no Mica or translucency |
| D3 | Motion strips | frames over time for hover in/out and show/hide | feel stays the user's call |
| D4 | Hit areas, edges, gaps | scripted pointer and keyboard paths with numeric asserts | needs agreed values |
| D5 | Parity with the lab | image diff to approved references; no editing the baseline to pass (poteto `visual-parity` playbook) | needs references per control |
| D6 | Codex judges the sheet | `codex exec -i <png>` against a checklist, cheaper than Claude vision | untested |
| D7 | Contact sheet to the phone | `SendUserFile` before the hand test | - |
| D8 | Real window capture | dev copy only, Claude side; Computer Use only on the user's word | needs a monitor |
| D9 | Repo verification skill | `/pstack:create-verification-skill` drives the app as a user does | scope after D2 |
Enforced: preflight requires visual evidence for UI items. Tickets: T31, visual-sheets, visual-parity, look-pass.

### E. Reliability: words-only or weak today
| ID | Gap | Fix |
|---|---|---|
| E1 | merge-guard lets actions through when it cannot read the chat | block with override |
| E2 | guard-bash logs only | review `build/guard.log`, then switch to block |
| E3 | "start a chat only on the user's word" is text | PreToolUse start_session check |
| E4 | item card phases skippable | lint card at each phase change |
| E5 | STATUS and titles rest on memory | wrapper writes them (Loop38; title hook was parked as costly) |
| E6 | director-notes printed another director's notes | choose by this chat's title |
| E7 | worktree edit guard breaks "stay in main checkout" | find cause; reword the Loop32 rule |
| E8 | commits not building alone found late | already in preflight; run before READY (verify it is) |
| E9 | playbook and settings disagree on ask rules | align |
| E10 | loop files stay uncommitted | session-end warning; commit on the user's word |
| E11 | lessons repeat | `/pstack:correct` and `/pstack:no-prose`: turn repeated misses into lints, delete text |
| E12 | no git hooks | optional pre-commit/pre-push running the cheap checks |

### F. Routing and visibility
| ID | Problem | Fix |
|---|---|---|
| F1 | User asks "how much longer?" | progress tail (B2); `PushNotification` when something waits |
| F2 | "What is waiting on me?" | one list per chat with links (roadmap page or Atlas), built by script, no tokens |
| F3 | Chat sprawl | helper chats only on word; sidebar groups per item (`create_group`, `move_sessions`) |
| F4 | Agents never suggest | wrap-up carries at most one or two improvement notes, appended to `pending.md` |
| F5 | Stops and relays | keep per-launch yes (user's choice); remove other repeat asks |
| F6 | Catch-up after breaks | `/pstack:ketchup`; hand-over block in the card |

## 4. pstack: where each skill gets wired in (never user-picked)
| Moment | Skill or playbook |
|---|---|
| Plan | `in-your-own-words`, `reframe` (new UI words), `sharpen` (brief), `how`/`why` run by Codex |
| Before READY | `blast-radius` (shared state, Medium/High); `interrogate` only on High, through Codex |
| Bugs | `tdd` when a cheap test exists; `principle-attack-the-premise` after two failed fixes |
| Long runs | `autonomous-run` (checkable done first), `show-me-your-work` log |
| UI | `visual-parity`, `create-verification-skill`, later `maintain-verification-skill` |
| Hand-over | `ketchup`, `recall`, `session-pickup`, `pause-safely` |
| Monthly | `correct`, `reflect`, `no-prose`, `worktree-cleanup` |
Cost check: each adds tokens; wire one at a time and measure. pstack 0.15.51 is installed (restart the app to load it).

## 5. Claude Code Desktop tools to lean on
| Need | Tool |
|---|---|
| Next part with the right prompt | `start_session` (user's word) |
| Read another chat without waking it | `list_events`, `get_session` |
| Budget check before a launch, weekly scorecard | `get_usage`, scheduled task running the measure script |
| Progress without tokens | Terminal tab tailing the progress file |
| Waiting-on-you ping | `PushNotification` |
| Evidence on the phone | `SendUserFile` |
| One-tap answers (never merges) | `AskUserQuestion`, next-step box |
| Order the chats | sidebar sections and groups, `set_session_title`, `mark_chapter` |
| Cheaper model per part | `set_session_model`, `set_session_effort` |
| Labs and pages | browser pane |
| Hooks not yet used | `PreCompact`, `PostToolUse`, `SessionEnd`, `PermissionRequest` |

## 6. Order of work
| Wave | Tickets, one at a time | Moves | Done when |
|---|---|---|---|
| 0 today, no code | advisor off; `/compact` habit; restart for pstack; commit these files on your word; disable what is obviously unused | A | done |
| 1 usage | Loop39 → chat-parts → light-chat-start | 74%, 83k | under 30% above 150k; first call under 60k |
| 2 one pass | codex-run-report → Loop37 → loop-rule-conflicts → Loop34 | reruns, Codex share | Low 1 run, Medium 2; share measured and rising |
| 3 eyes | T31 → visual-sheets + contact sheet → design-language → visual-parity, look-pass | hand-test rounds | a UI item passes in 1-2 rounds |
| Prove | run `A41-motion-gap-audit`, then `A42-pin-inset`, on the new loop (Master 8) | everything | scorecard compared with a typical item |
| 4 flow | quiet-chats → waiting-on-you → codex-resume-rounds → codex-first | woken turns, routing | under 5% |
| 5 harden | E1, E2, E3, E6, E7, Loop38, git hooks, monthly correct/no-prose | drift | each has a test |
Change from the order agreed earlier today: `codex-run-report` is added before the run brake, because we cannot judge Codex use without numbers and progress. The user confirms.

## 7. Scorecard
| Measure | Today | Target (guess) |
|---|---|---|
| Claude : Codex | about 3:1 (user) | measure first, then about 1:1 |
| Usage above 150k history | 74% | <30% |
| First-call size | 83k | <60k |
| Codex runs per item | median 2, worst tenth 9 | 1-2 |
| Claude calls per item | median 58, worst tenth 170 | <40 |
| Hand-test rounds, UI item | 8-10 across A40 (retro) | 1-2 |
| Woken-turn share | 14.5% from other chats | <5% |
| Rules that are words only | not counted | count in Wave 2, then fall |

## 8. Risks
- Building the loop itself costs usage: one Codex run per ticket, no advisor, stop on a second fix round.
- More hooks add delay and can block good work: P2.
- Chat parts pay a start cost each time: do light-chat-start early.
- Visual diffs can be brittle; start with one control family.

## 9. Open decisions (ask one at a time)
1. Confirm this order (including codex-run-report).
2. Turn the advisor off?
3. Sub-chat reports: "nothing unless asked" (an earlier saved wish) or "one line at READY/major/block" (live Loop32 rule)?
4. Chat parts: next part starts on your go each time, or by itself?
5. May agents own pass/fail for pixel-checkable things, with you judging feel only?
6. Commit today's research, cards and map to dev?

## 10. Not covered or not verified
IDE-independent loop (parked), Codex live view beyond a progress line, Loop35, Loop36. Not tested: Codex resume cost,
Codex image judging, phone `/compact`, desktop `autoCompactWindow`, a hook opening a chat.
