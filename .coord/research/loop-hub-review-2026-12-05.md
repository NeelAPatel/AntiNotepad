# Loop Hub 5 review for Master 8 (2026-12-05)

Read-only. Nothing changed. Facts checked in the main checkout on 2026-12-05.

## 1. Open deletions and cleanups (Loop area)

| Thing | Fact today | Proposal |
|---|---|---|
| T26-codex-live-row | Worktree + branch, 7 commits not on dev (last 12-01); mod folder `F:\LocalProj\Claude-Mod-Codex-Row` outside repo; item chat was still discussing a rebuild with the user on 12-04 | Confirm with the user once (conflicts with the live chat). Then tag `archive/T26-codex-live-row`, remove worktree, `branch -D`, row `cancelled`. Leave the mod folder (not installed anywhere) unless the user says delete |
| T15-ffmpeg-frame-capture-trial | Worktree + branch, 3 commits not on dev (last 11-15) | Tag `archive/T15-...`, remove worktree, `branch -D`, row `cancelled`. Tag keeps it revivable for topic 3 (d) |
| Loop22-handover-orchestrator | pending row `paused`, untracked card | Drop: row `dropped` to archive, card committed with the drop |
| Loop15-preflight-stale-head | pending row `request` (already fixed by an earlier merge) | Drop: row to archive as `dropped` |
| Loop26-pr-trial | parked row, untracked card | Keep parked; commit the card |
| Loop28-main-checkout-start | plan ready, never approved, untracked card | Keep; commit the card; offer Approve again or park |
| T24-survival-exceptions | proposed row | Keep proposed (A40 children still hit it) or drop if A40 is done |
| T28-atlas-first-build card | untracked, State dropped (folded into T29, Roadmap Hub 2's) | Roadmap Hub 2 commits or deletes it; not mine |
| loop/loop-hub branch | 1 commit (11-24): Loop23 research/cards, all children since merged | Drop after tagging (`archive/loop-hub`) |
| claude/pstack-update-audit-bc6148 | 1 audit commit (11-24); pstack 0.15.48 is live | Drop after tagging |
| `.coord/pending.md` | Uncommitted: T26, T24, Loop28 rows | Commit in the next Loop-area dev commit with the row changes above |
| `.coord/lessons.md` | 5044 bytes vs 3 KB budget | Move Misses/Scores older than 2026-11-25 to `lessons-archive.md` |
| `docs/research/` | untracked folder | Owner unknown; ask the user |

All of the above is one small cleanup pass (about 15 min), done on the user's single go.

## 2. Consistency: where it is sloppy, where it hurts

| Area | Sloppy (agents) | Frustrating (user) | Fix, at the highest level that works |
|---|---|---|---|
| READY | Said before preflight (A44, T29 x2) | Merge ping-pong | Make READY only printable by `merge-preflight -Ready` (Loop27); a hook warns on a hand-typed `READY:` |
| Codex reviews | Skipped under Codex limits | Unknown quality | Preflight `-Ready` already fails on a missing review for Medium+; record skips as an explicit `Overrides:` line instead of silence |
| Leftover worktrees | 4 found with uncommitted files | Cleanup audits | `/merge-task` step 7 already refuses `--force`; add a weekly `tools/worktree-audit.ps1` line to the STATUS hook output |
| Shared STATUS/pending | Directors stage by hand | Merges slow, mixups | One file per director for pending rows, or each director commits its own rows at once (no shared dirty state) |
| Umbrella catch-up | Rewrites child commits, children look unmerged | Cleanup doubt | Cleanup checks `git cherry` / patch-id, not ancestry |
| Lessons budget | Over 3 KB | none | Archive rule at merge (above) |
| Rework rounds | A39d several rounds on a "simple" split | Hours of waiting | Plan must name the risky seam and a reproduction; High tier splits into child steps |
| Relays and typed commands | Many cross-chat messages | User routes between chats, typed a child /merge-task in the wrong chat | One "inbox" view: the Atlas / roadmap lists what waits on the user per chat with a link; `/merge-task` refuses when the item's Director is not this chat |
| Chat sprawl | ~23 linked chats, demo chats per item | Hard to find the right one | Demo/helper chats only on the user's word (rule exists, was broken by T26 demos) |
| Codex model/effort approval | per launch | many clicks | Approve one default per role per day; ask only when it differs |
| Hand tests | nearly all visual items | user time | Topic 3 |

## 3. Toward self-managed development with visual checks

| Option | What it gives | Cost / risk | Verdict |
|---|---|---|---|
| (a) Avalonia.Headless in `--selftest` | Offscreen render of real windows to bitmaps, input injection, frame sequences for motion; runs in Codex's sandbox (no screen, no port) | Headless skips the real compositor: Mica/acrylic, DWM corners, true translucency and window show/hide timing are not real. Repo already renders with `RenderTargetBitmap` in motion selftests, so the path is proven | **Best first step**: covers layout, colors, control states, typing and click flows, motion curves |
| (b) Background window driving (UI Automation + one-HWND capture via Windows.Graphics.Capture) | Real compositor pixels of a dev copy, clicks and typing by UIA without the user's mouse | Needs the window visible on some monitor; Claude-side only (Codex cannot see the screen); flaky with focus-stealing hotkey windows | Second step, for translucency/DWM checks |
| (c) Separate desktop (RDP loopback user, Windows Sandbox, Hyper-V VM) | Full isolation, computer use never touches the user's input | Heavy: install per run, GPU/composition differs in Sandbox/RDP, setup the user must do | Later, only if (b) collides with the user's work |
| (d) Revive T15 ffmpeg capture | Real-screen frame sequences for motion | Needs the real screen; overlaps with (a) frames and (b) capture | Keep archived; fold into (b) if needed |
| (e) pstack by default | Consistent Findings/Plan/self-check | More tokens per item; the loop already has its own phases | Use `/pstack:correct` for repeat mistakes and interrogate on High only; not a default |

Judgment piece: every option still needs reference images. Use the approved lab outputs as references and a per-control tolerance (pixel diff plus a small Claude vision check on diffs only), so Claude looks at images only when the diff fails.

## Recommended first step
`T30-headless-visual-selftest` (Low-Medium; propose **Medium**: new test harness, no product behavior change): add Avalonia.Headless to the selftest build, render 3 controls from the A40 library and one typing flow, compare to lab references with a tolerance, save diff images to `build/` for review. Proof: one known past optical miss from A40 fails before the fix.
