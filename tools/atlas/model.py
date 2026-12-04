import datetime as dt
import functools
import hashlib
import json
import os
import re
import subprocess
import time
from collections import defaultdict
from pathlib import Path

HOME = Path.home()
GIT_COMMON = Path(subprocess.check_output(
    ["git", "-C", str(Path(__file__).resolve().parent), "rev-parse", "--path-format=absolute", "--git-common-dir"],
    text=True, encoding="utf-8").strip()).resolve()
REPO = GIT_COMMON.parent
COORD = REPO / ".coord"
CLAUDE_DATA = Path(os.environ.get("ATLAS_CLAUDE_DATA", HOME / "AppData/Local/Claude-Data"))


def session_files():
    return CLAUDE_DATA.glob("*/claude-code-sessions/*/*/local_*.json")


def project_transcripts():
    return (HOME / ".claude/projects").glob(f"*{REPO.name}*/*.jsonl")
ID = re.compile(r"(?<![a-z0-9])((?:Loop|[A-Z])\d+[a-z]?)(?![a-z0-9])", re.I)


def item(value):
    match = ID.search(value or "")
    return match[1][0].upper() + match[1][1:].lower() if match else ""


SLUG = re.compile(r"(?<![a-z0-9])((?:Loop|[A-Z])\d+[a-z]?)-([a-z0-9]+(?:-[a-z0-9]+)*)(?![a-z0-9])", re.I)
WINDOW = 14 * 86400


def lane(value):
    match = SLUG.search(str(value or ""))
    return item(match[1]) + "-" + match[2].lower() if match else item(value)


def distance(a, b, c, d):
    if not a or not c:
        return float("inf")
    return max(0, c - (b or a), a - (d or c))


def nearest(key, start, end, spans):
    if not key or "-" in key:
        return key
    candidates = [(distance(start, end, *span), -span[1], name) for name, span in spans.items()
                  if "-" in name and item(name) == key]
    best = min(candidates, default=None)
    return best[2] if best and best[0] <= WINDOW else key


def stamp(value):
    if isinstance(value, (float, int)):
        return int(value / 1000 if value > 10**11 else value)
    try:
        return int(dt.datetime.fromisoformat(str(value).replace("Z", "+00:00")).timestamp())
    except (ValueError, OSError):
        return 0


def under(path):
    s = str(path).replace("/", "\\").lower().rstrip("\\")
    root = str(REPO).lower()
    return s == root or s.startswith(root + "\\")


def active_processes():
    if __import__("os").name != "nt":
        return ""
    script = r"Get-CimInstance Win32_Process | Where-Object { $_.Name -match '^(claude|codex)(-cli)?(\.exe)?$' } | Select-Object ProcessId,Name,CommandLine | ConvertTo-Json -Compress"
    try:
        result = subprocess.run(["powershell", "-NoProfile", "-Command", script], capture_output=True, text=True, timeout=3)
        records = json.loads(result.stdout) if result.returncode == 0 and result.stdout.strip() else []
        if isinstance(records, dict):
            records = [records]
        return "\n".join(str(p.get("CommandLine") or "") for p in records)
    except (OSError, subprocess.TimeoutExpired, ValueError):
        return ""


def read(path):
    return path.read_text("utf-8-sig", errors="replace")


def cached(fn):
    cache = {}

    @functools.wraps(fn)
    def load(path):
        stat = path.stat()
        key = stat.st_size, stat.st_mtime_ns
        if path not in cache or cache[path][0] != key:
            cache[path] = key, fn(path)
        return cache[path][1]
    return load


@cached
def record(path):
    return json.loads(read(path))


def lines(path):
    with path.open("rb") as stream:
        for line in stream:
            try:
                yield json.loads(line)
            except (ValueError, UnicodeError):
                continue


transcript_state = {}
open_replies = {}
transcript_cache = Path(__file__).parent / "cache" / "transcripts.json"
try:
    saved_transcripts = json.loads(transcript_cache.read_text("utf-8"))
    for name, value in saved_transcripts.items():
        transcript_state[Path(name)] = [value[0], value[1], value[2], set(value[3]), set(value[4]), value[5], value[6], value[7] if len(value) > 7 else "", value[8] if len(value) > 8 else -1]
except (OSError, ValueError, TypeError, IndexError):
    pass


def save_transcripts():
    try:
        transcript_cache.parent.mkdir(parents=True, exist_ok=True)
        temporary = transcript_cache.with_suffix(".tmp")
        temporary.write_text(json.dumps({str(k): [v[0], v[1], v[2], sorted(v[3]), sorted(v[4]), v[5], v[6], v[7], v[8]] for k, v in transcript_state.items()}, separators=(",", ":")), encoding="utf-8")
        temporary.replace(transcript_cache)
    except OSError:
        pass


def transcript(path):
    stat = path.stat()
    state = transcript_state.get(path)
    offset = state[0] if state else 0
    fingerprint = ""
    if offset:
        with path.open("rb") as stream:
            first = stream.read(min(4096, offset))
            if offset > 4096:
                stream.seek(max(0, offset - 4096))
            last = stream.read(min(4096, offset))
        fingerprint = hashlib.sha256(first + last).hexdigest()
    same_size_rewrite = state and state[0] and state[8] == stat.st_size and state[1] != stat.st_mtime_ns
    if not state or state[0] > stat.st_size or state[1] != stat.st_mtime_ns and state[0] == 0 or same_size_rewrite or state[0] and fingerprint != state[7]:
        state = [0, stat.st_mtime_ns, [], set(), set(), "", False, "", stat.st_size]
        transcript_state[path] = state
    offset, _, events, files, questions, model, skipping, _, _ = state
    deadline = time.monotonic() + .12
    with path.open("rb") as stream:
      stream.seek(offset)
      while time.monotonic() < deadline:
        raw = stream.readline()
        if not raw:
            break
        if skipping:
            offset = stream.tell()
            skipping = not raw.endswith(b"\n")
            continue
        if not raw.endswith(b"\n"):
            break
        offset = stream.tell()
        try:
            e = json.loads(raw)
        except (ValueError, UnicodeError):
            continue
        t = stamp(e.get("timestamp"))
        if not t:
            continue
        msg = e.get("message") or {}
        def add(kind, detail):
            events.append([t, kind, str(detail)[:640]])
        if e.get("subtype") == "compact_boundary":
            add("compact", "Context compacted")
        m = msg.get("model")
        if m and m != "<synthetic>":
            if model and model != m:
                add("model", m)
            model = m
        blocks = msg.get("content", [])
        if isinstance(blocks, str):
            blocks = [{"type": "text", "text": blocks}]
        if e.get("type") == "assistant":
            body = " ".join(" ".join(b.get("text", "") for b in blocks or [] if isinstance(b, dict) and b.get("type") == "text").split())
            if body:
                open_ = open_replies.get(path)
                if open_ and open_[0] is events:
                    open_[2] = (open_[2] + " " + body).strip()
                    open_[1][2] = open_[2][:300] + ("…" if len(open_[2]) > 300 else "")
                else:
                    event = [t, "reply", body[:300] + ("…" if len(body) > 300 else "")]
                    events.append(event)
                    open_replies[path] = [events, event, body]
        for b in blocks or []:
            if not isinstance(b, dict):
                continue
            kind, name, args = b.get("type"), b.get("name", ""), b.get("input") or {}
            if kind == "text" and e.get("type") == "user" and not e.get("isMeta"):
                s = b.get("text", "").strip()
                if s and not s.startswith(("<system-reminder", "<local-command", "<task-notification")):
                    open_replies.pop(path, None)
                    add("decision" if re.search(r"^(?:approved?\b|proceed\b|go ahead\b|/merge-task\b|yes,?\s+(?:go ahead|merge|ship|start|proceed)\b)", s, re.I) else "message", s)
            if kind == "tool_result" and b.get("tool_use_id") in questions:
                add("decision", b.get("content"))
            if name == "AskUserQuestion":
                questions.add(b.get("id"))
            if name in ("Write", "Edit", "MultiEdit"):
                file = args.get("file_path", "")
                files.add(file)
                written = str(args.get("new_string") or args.get("content") or "")
                if "tasks" in file and re.search(r"(?im)^## Approve[^\n]*\n+Approved by", written):
                    add("decision", written.split("## Approve",1)[-1].split("\n## ",1)[0].strip())
                if ".coord" in file and re.search(r"[/\\](tasks|reports)[/\\]", file):
                    add("report" if "reports" in file else "brief", file)
            if name in ("Agent", "Task"):
                add("agent", args.get("description", name))
            cmd = args.get("command", "") if name == "Bash" else ""
            if re.search(r"codex(?:\.exe)?\s+exec|tools[/\\]codex", cmd, re.I):
                add("launch", cmd)
    with path.open("rb") as stream:
        first = stream.read(min(4096, offset))
        if offset > 4096:
            stream.seek(max(0, offset - 4096))
        last = stream.read(min(4096, offset))
    fingerprint = hashlib.sha256(first + last).hexdigest() if offset else ""
    state[:] = [offset, stat.st_mtime_ns, events, files, questions, model, skipping, fingerprint, stat.st_size]
    return sorted(events), sorted(files)


@cached
def merge_commands(path):
    found = []
    for e in lines(path):
        t = stamp(e.get("timestamp"))
        if not t:
            continue
        blocks = (e.get("message") or {}).get("content", [])
        if isinstance(blocks, str):
            blocks = [{"type": "text", "text": blocks}]
        for b in blocks or []:
            if not isinstance(b, dict):
                continue
            if e.get("type") == "user" and not e.get("isMeta") and b.get("type") == "text":
                for m in re.finditer(r"(?im)^\s*/merge-task\s+([\w.-]+)(?:\s+into\s+([\w./-]+))?", b.get("text", "")):
                    if item(m[1]):
                        found.append((t, item(m[1]), m[2] or "dev", m[1]))
            if b.get("name") == "Bash":
                cmd = str((b.get("input") or {}).get("command") or "")
                for m in re.finditer(r"\bgit\s+(?:-C\s+\S+\s+)?merge\s+(?:--?[\w-]+(?:=\S+)?\s+)*[\w.-]+/([\w.-]+)", cmd, re.I):
                    if item(m[1]):
                        target = re.search(r"\bgit\s+(?:checkout|switch)\s+([\w./-]+)", cmd)
                        found.append((t, item(m[1]), target[1] if target else "dev", m[1]))
    return found


@cached
def rollout(path):
    it = lines(path)
    meta = next(it, {}).get("payload", {})
    if not under(meta.get("cwd", "")):
        return
    t = stamp(meta.get("timestamp"))
    run = dict(id=meta.get("id", path.stem), title=path.stem, cwd=meta["cwd"], start=t, end=t,
               model="", effort="", ticks=[], complete=False, stages=[])
    for e in it:
        p = e.get("payload") or {}
        at = stamp(e.get("timestamp")) or t
        run["end"] = max(at, run["end"])
        if e.get("type") == "turn_context":
            run.update(model=p.get("model", ""), effort=p.get("effort", ""))
        k = p.get("type")
        if k == "user_message" and run["title"] == path.stem:
            run["title"] = str(p.get("message", ""))[:160]
        if k in ("function_call", "custom_tool_call", "task_started", "task_complete", "turn_aborted"):
            run["ticks"].append([at, k, p.get("name", k)])
        if k in ("task_complete", "turn_aborted", "task_started"):
            run["complete"] = k != "task_started"
    return run


def git_read(*args):
    p = subprocess.run(["git", "-c", "safe.directory=" + REPO.as_posix(), "-C", str(REPO), *args],
                       capture_output=True, encoding="utf-8", errors="replace", check=True)
    return p.stdout.splitlines()


@functools.lru_cache(maxsize=512)
def git_cached(signature, args):
    return git_read(*args)


@cached
def evidence(path):
    with path.open("rb") as stream:
        stream.seek(max(0, path.stat().st_size-12000))
        tail = stream.read().decode("utf-8", errors="replace")
    gate = re.findall(r"(?im)^\s*(?:gate|checks?)\s*:\s*(pass(?:ed)?|fail(?:ed)?)\b", tail)
    return dict(name=path.name, gate=gate[-1].upper() if gate else "")


def build(progress=None, transcripts=True):
    now = int(time.time())
    processes = active_processes().casefold()
    index = {p.stem: p for p in project_transcripts()}
    raw = [record(p) for p in session_files()]
    allowed = {j.get("sessionId") for j in raw if any(under(j.get(k, "")) for k in ("cwd", "originCwd"))}
    chats = []
    return_commands = []
    records = [j for j in raw if j.get("sessionId") in allowed or any(s in str(j.get("cwd") or "") for s in allowed if s and "side-session-notes" in str(j.get("cwd") or ""))]
    total = len(records)
    for j in records:
        cwd = str(j.get("cwd") or "")
        if j.get("sessionId") not in allowed and not any(s in cwd for s in allowed if s and "side-session-notes" in cwd):
            continue
        title = j.get("title") or "Untitled chat"
        path = index.get(j.get("cliSessionId"))
        partial = False
        try:
            events, files = transcript(path) if path and transcripts else ([], [])
            partial = bool(path and transcripts and transcript_state[path][0] < path.stat().st_size)
        except (OSError, ValueError, TypeError):
            events, files, partial = [], [], True
        if path and transcripts:
            try:
                return_commands.extend((j["sessionId"], *command) for command in merge_commands(path))
            except (OSError, ValueError, TypeError):
                pass
        events = list(events)
        history = []
        for previous in j.get("previousTitles") or []:
            if isinstance(previous, dict):
                old_title = previous.get("title") or previous.get("name") or ""
                at = stamp(previous.get("timestamp") or previous.get("time") or previous.get("setAtMs"))
            else:
                old_title, at = str(previous), 0
            if old_title:
                history.append(dict(title=old_title, time=at))
        start, end = stamp(j.get("createdAt")), stamp(j.get("lastActivityAt"))
        for previous in history:
            if previous["time"]:
                events.append([previous["time"], "chapter", previous["title"]])
        if history and stamp(j.get("titleSetAtMs")):
            events.append([stamp(j["titleSetAtMs"]), "chapter", title])
        summary = j.get("postTurnSummary") or {}
        is_director = bool(re.match(r"(?i)^\s*(?:master\s+\d+|loop\s+hub(?:\s+\d+)?|roadmap\s+hub(?:\s+\d+)?|pstack\s+manager|manager)\b", title))
        title_item = lane(title)
        path_item = lane(cwd.split("worktrees")[-1])
        key = (title_item if "-" in title_item else path_item if "-" in path_item and (not title_item or item(title_item) == item(path_item)) else title_item) or ("Directors" if is_director else path_item)
        assignment_source = "title" if title_item else "director" if is_director else "path" if path_item else "none"
        if not key and not re.search("master|hub|manager|director", title, re.I):
            early = next((e[2] for e in events if e[1]=="message"), "")
            key = lane(early)
            if key:
                assignment_source = "first message"
        if key and key.lower().startswith("v"):
            key = ""
            assignment_source = "none"
        archived = bool(j.get("isArchived"))
        process_match = bool(not archived and any(str(value).casefold() in processes for value in (j.get("sessionId"), j.get("cliSessionId")) if value))
        state = "archived" if archived else "needs" if summary.get("needs_action") or summary.get("status_category") == "blocked" else "running" if process_match else "idle"
        chats.append(dict(id=j["sessionId"], title=title, cwd=cwd, item=key, assignmentSource=assignment_source,
                          itemConfidence=1 if assignment_source in ("director", "title") else .8 if assignment_source == "path" else .35 if key else 0,
                          processActive=process_match, stateConfidence=1 if archived or process_match or summary.get("needs_action") or summary.get("status_category") == "blocked" else .6,
                          stateEvidence="archive flag" if archived else "needs-action summary" if summary.get("needs_action") else "blocked summary" if summary.get("status_category") == "blocked" else "matching live process" if process_match else "no matching live process",
                          start=start, end=end,
                          parent=(j.get("spawnedFrom") or {}).get("sessionId"), state=state, model=j.get("model"),
                          effort=j.get("effort"), history=history, titleSetAt=stamp(j.get("titleSetAtMs")), detail=summary.get("status_detail"),
                          action=summary.get("needs_action"), events=events, files=files, partial=partial))
        if progress and (len(chats) % 20 == 0 or len(chats) == total):
            progress(dict(now=now, chats=list(chats), runs=[], items={}, merges=[], tags=[], releases=[], branches={}), len(chats), total)
    spans = {}
    for c in chats:
        key = c["item"]
        if key and "-" in key and c["start"]:
            old = spans.get(key, (c["start"], c["end"] or c["start"]))
            spans[key] = (min(old[0], c["start"]), max(old[1], c["end"] or c["start"]))
    for p in (COORD / "tasks").glob("*.md"):
        key = lane(p.stem)
        if "-" in key and key not in spans:
            modified = int(p.stat().st_mtime)
            spans[key] = (modified, modified)
    for c in chats:
        c["item"] = nearest(c["item"], c["start"], c["end"], spans)
    items = {}
    status_time = int((COORD / "STATUS.md").stat().st_mtime)
    for line in read(COORD / "STATUS.md").splitlines():
        cells = [s.strip().replace("&nbsp;", "") for s in line.strip("|").split("|")]
        if line.startswith("|") and len(cells) >= 3 and item(cells[0]):
            k = nearest(lane(cells[0]), status_time, status_time, spans)
            parent = re.search(r"Child of (\w+)", cells[1], re.I)
            items[k] = dict(id=k, title=cells[0], scope=cells[1], state=cells[-1], parent=parent[1] if parent else "")
    for p in (COORD / "tasks").glob("*.md"):
        k = nearest(lane(p.stem), int(p.stat().st_mtime), int(p.stat().st_mtime), spans)
        if k:
            row = items.setdefault(k, dict(id=k, title=p.stem, state="", scope="", parent=""))
            approval = re.search(r"^## Approve[^\n]*\n(.*?)(?=^## |\Z)", read(p), re.M | re.S)
            if approval:
                row["approval"] = approval[1].strip()[:1600]
    for c in chats:
        key = c["item"]
        if key and key != "Directors":
            items.setdefault(key, dict(id=key, title=key, state="", scope="", parent=""))
    lane_spans = dict(spans)
    for c in chats:
        key = c["item"]
        if key and c["start"]:
            old = lane_spans.get(key, (c["start"], c["end"] or c["start"]))
            lane_spans[key] = (min(old[0], c["start"]), max(old[1], c["end"] or c["start"]))
    for key, row in items.items():
        match = re.fullmatch(r"((?:Loop|[A-Z])\d+)[a-z]", item(key), re.I)
        parent_id = item(match[1]) if match else ""
        span = lane_spans.get(key)
        candidates = [(distance(*span, *other), -other[1], name) for name, other in lane_spans.items()
                      if span and parent_id and item(name) == parent_id]
        best = min(candidates, default=None)
        row["parent"] = best[2] if best and best[0] <= WINDOW else ""
    merges, tags, commits = [], [], defaultdict(list)
    signature = tuple(git_read("show-ref", "--heads", "--tags"))
    def git(*args):
        return git_cached(signature, args)
    for line in git("log", "dev", "--first-parent", "--merges", "--format=%ct%x09%h%x09%s"):
        t, sha, s = line.split("\t", 2)
        merges.append(dict(time=int(t), sha=sha, title=s, item=nearest(lane(s), int(t), int(t), spans)))
    for director_id, t, key, target, slug in sorted(return_commands, key=lambda x: x[1]):
        key = nearest(lane(slug), t, t, spans)
        candidates = [c for c in chats if c["item"] == key and c["id"] != director_id and c["start"] <= t]
        if not candidates:
            continue
        chat = max(candidates, key=lambda c: (c["start"], c["end"]))
        result = dict(chat=chat["id"], director=director_id, time=t, target=target)
        matches = []
        for line in git("log", target, "--first-parent", "--merges", "--format=%ct%x09%h%x09%s"):
            parts = line.split("\t", 2)
            if len(parts) == 3 and nearest(lane(parts[2]), int(parts[0]), int(parts[0]), spans) == key and int(parts[0]) >= t - 300:
                matches.append(parts)
        if matches:
            mt, sha, title = min(matches, key=lambda m: abs(int(m[0]) - t))
            result["commit"] = dict(time=int(mt), sha=sha, title=title)
        chat["return"] = result
    for line in git("log", "--all", "--no-merges", "--format=%ct%x09%h%x09%s"):
        t, sha, s = line.split("\t", 2)
        if item(s):
            commits[nearest(lane(s), int(t), int(t), spans)].append([int(t), "commit", sha+" "+s])
    for line in git("for-each-ref", "--merged=main", "--format=%(creatordate:unix)%09%(refname:short)", "refs/tags"):
        t, name = line.split("\t")
        tags.append(dict(time=int(t), title=name))
    refs = git("for-each-ref", "--format=%(refname:short)", "refs/heads")
    for ref in refs:
        key = lane(ref)
        if key in items:
            items[key].setdefault("branches", []).append(ref)
        if key and "/" in ref and any(c["item"]==key for c in chats):
            seen = {event[2].split(" ",1)[0] for event in commits[key]}
            for line in git("log", "--no-merges", "--format=%ct%x09%h%x09%s", "dev.."+ref):
                t, sha, subject = line.split("\t", 2)
                if sha not in seen:
                    commits[key].append([int(t), "commit", sha+" "+subject])
                    seen.add(sha)
    unlinked = []
    for key, events in commits.items():
        for event in events:
            matches = [c for c in chats if c["item"] == key and c["start"] <= event[0] <= c["end"]]
            if len(matches) == 1:
                matches[0]["events"].append(event)
            else:
                unlinked.append(event)
    for c in chats:
        c["events"].sort()
    runs = [dict(r) for p in (HOME / ".codex/sessions").glob("*/*/*/rollout-*.jsonl") if (r := rollout(p))]
    for line in read(COORD / "logs/usage.tsv").splitlines():
        cells = line.split("\t")
        if len(cells) < 7:
            continue
        batch, started, role, model, task, result, seconds = cells[:7]
        t = stamp(started)
        duration = re.search(r"\d+", seconds)
        matches = [r for r in runs if not r.get("usage") and r["model"] == model and abs(r["start"]-t)<90]
        r = min(matches, key=lambda r:abs(r["start"]-t)) if matches else dict(id=batch+started+role+task, start=t, end=t+int(duration[0] if duration else 0), model=model, cwd="", ticks=[], complete=True, effort="")
        if not matches:
            runs.append(r)
        r.update(title=task, usage=result)
    launches = [(e,c) for c in chats for e in c["events"] if e[1]=="launch"]
    artifacts = defaultdict(list)
    for directory, pattern in (("reports","*.md"), ("logs","*.log")):
        for path in (COORD / directory).glob(pattern):
            artifacts[lane(path.stem)].append(path)
    task_events = defaultdict(list)
    for chat in chats:
        for event in chat["events"]:
            if event[1] in ("brief", "report"):
                name = re.split(r"[/\\]", event[2])[-1]
                if name.lower().endswith(".md"):
                    task_events[name[:-3].casefold()].append((event, chat))
    claimed_launches = set()
    for r in runs:
        r["processActive"] = bool(r["id"].casefold() in processes)
        cwd = str(r.get("cwd") or "").replace("/", "\\").rstrip("\\").casefold()
        direct = [(i,c) for i,(e,c) in enumerate(launches) if i not in claimed_launches and r["id"].casefold() in e[2].casefold()]
        options = sorted((abs(e[0]-r["start"]), i, c) for i,(e,c) in enumerate(launches)
                         if i not in claimed_launches and cwd and c["cwd"].replace("/", "\\").rstrip("\\").casefold()==cwd
                         and abs(e[0]-r["start"]) <= 120)
        task = r["title"].casefold()
        briefs = [(e, chat) for e, chat in task_events.get(task, []) if e[1] == "brief" and e[0] <= r["start"]]
        brief, c = max(briefs, key=lambda pair: pair[0][0]) if briefs else (None, None)
        source = "task brief" if c else ""
        if not c:
            c = direct[0][1] if len(direct)==1 else options[0][2] if not direct and options and (len(options)==1 or options[1][0]-options[0][0]>=60) else None
            if c:
                source = "launch id" if direct else "launch time and worktree"
                claimed_launches.add(direct[0][0] if direct else options[0][1])
        if not c:
            key = nearest(lane(r["title"]) or lane(r["cwd"]), r["start"], r["end"], spans)
            candidates = [chat for chat in chats if key and chat["item"] == key and chat["start"] <= r["start"] <= chat["end"]]
            if len(candidates) == 1:
                c = candidates[0]
                source = "active item chat"
            elif len(candidates) > 1:
                source = "ambiguous active item chats"
        r["parent"] = c["id"] if c else ""
        r["linkConfidence"] = 1 if source in ("task brief", "launch id") else .65 if source == "launch time and worktree" else .4 if c else 0
        title_key, cwd_key = (nearest(lane(v), r["start"], r["end"], spans) for v in (r["title"], r["cwd"]))
        conflict = bool(title_key and cwd_key and title_key != cwd_key)
        k = (title_key if "-" in title_key else cwd_key if "-" in cwd_key else c["item"] if c and c["item"] else title_key or cwd_key) if not conflict else ""
        r["item"] = k
        r["assignmentSource"] = "launching chat" if c and c["item"] else "title" if title_key and not conflict else "worktree" if cwd_key and not conflict else "unassigned"
        r["itemConfidence"] = 1 if direct and c else .85 if c and c["item"] else .8 if k else 0
        r["linkSource"] = source or "unlinked"
        r["assignmentConflict"] = conflict
        r["state"] = "complete" if r.get("complete") else "running" if r["processActive"] else "unconfirmed"
        r["stateEvidence"] = "rollout completion event" if r.get("complete") else "matching live process" if r["processActive"] else "no matching live process"
        r["stateConfidence"] = 1 if r.get("complete") or r["processActive"] else .25
        stages = [[r["start"], "started", "Run started"]]
        if c:
            if brief:
                stages.insert(0, brief)
            reports = [e for e, chat in task_events.get(task, []) if chat["id"] == c["id"] and e[1] == "report" and e[0] >= r["start"]]
            if reports:
                stages.append(min(reports))
            for kind in ("commit",):
                stages.extend([e for e in c["events"] if e[1]==kind and r["start"]<=e[0]<=r["end"]+900][:1])
        matching = [p for p in artifacts.get(k, []) if r["title"].lower() in p.name.lower()]
        r["artifacts"] = [evidence(p) for p in matching]
        for proof in r["artifacts"]:
            if proof["gate"]:
                stages.append([r["end"], "checks", proof["name"]+" | "+proof["gate"]+" (run end time)"])
                break
        if r.get("usage"):
            r["ticks"] = [*r["ticks"], [r["end"], "exit", r["usage"]]]
        for proof in r["artifacts"]:
            if proof["name"].endswith(".md") and not any(e[1]=="report" for e in stages):
                stages.append([r["end"], "report", proof["name"]+" (run end time)"])
                break
        landed = sorted(m["time"] for m in merges if k and m["item"]==k and m["time"]>=r["end"])
        if landed:
            stages.append([landed[0], "merged", "Item merged into dev"])
        r["stages"] = sorted(stages)
    for entry in [*runs, *merges]:
        key = entry.get("item")
        if key:
            items.setdefault(key, dict(id=key, title=key, state="", scope="", parent=""))
    branches = {}
    for branch in ("main","dev"):
        dates = git("log", branch, "--first-parent", "--format=%ct")
        branches[branch] = [int(dates[-1]), int(dates[0])] if dates else []
    releases = []
    for line in git("log", "main", "--first-parent", "--merges", "--format=%ct%x09%h%x09%s"):
        t, sha, title = line.split("\t", 2)
        releases.append(dict(time=int(t), sha=sha, title=title))
    if transcripts:
        save_transcripts()
    return dict(releases=releases, branches=branches, now=now, chats=chats, runs=runs, items=items, merges=merges, tags=tags, unlinked=sorted(unlinked))


if __name__ == "__main__":
    data = build()
    print({k:len(v) for k,v in data.items() if isinstance(v,(list,dict))})

