import json
import re
import subprocess
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
import model

REPO = str(model.REPO)
OUT = Path(__file__).parent / "graph" / "map.json"


def git(*args):
    return subprocess.run(["git", "-C", REPO, *args], capture_output=True, text=True, encoding="utf-8").stdout.splitlines()


def umbrella_merges(items):
    spine = set(git("rev-list", "--first-parent", "dev")) | set(git("rev-list", "--first-parent", "main"))
    out, seen = [], set()
    for line in git("log", "--all", "--merges", "--format=%H%x09%ct%x09%s"):
        h, t, s = line.split("\t", 2)
        if h in spine or s.startswith("Merge dev"):
            continue
        m = re.match(r"(?:Merge\s+)?([A-Z][A-Za-z]*\d+[a-z]?(?:-[A-Za-z0-9]+)+)", s)
        if not m:
            continue
        it = m.group(1).rstrip(":")
        it = next((k for k in items if k == it or it.startswith(k)), it)
        parent = (items.get(it) or {}).get("parent")
        if not parent or it in seen:
            continue
        seen.add(it)
        out.append(dict(item=it, into=parent, time=int(t), sha=h[:8], title=s[:120]))
    return out


def rebuild(out=OUT, transcripts=True):
    data = model.build(transcripts=transcripts)
    data["umbrellaMerges"] = umbrella_merges(data["items"])
    out.parent.mkdir(parents=True, exist_ok=True)
    tmp = out.with_suffix(".tmp")
    tmp.write_text(json.dumps(data, separators=(",", ":")), encoding="utf-8")
    tmp.replace(out)
    return data


if __name__ == "__main__":
    d = rebuild()
    replies = sum(1 for c in d["chats"] for e in (c.get("events") or []) if isinstance(e, list) and len(e) > 1 and e[1] == "reply")
    print(len(d["chats"]), "chats,", replies, "replies,", len(d["umbrellaMerges"]), "umbrella merges")
