import json
import os
import queue
import subprocess
import sys
import threading
import time
import traceback
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
from urllib.parse import urlsplit

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import model
import rebuild as rebuilder

ROOT = HERE
MAP = ROOT / "graph" / "map.json"
LIVE_FILE = HERE / "cache" / "live.json"
POLL = 1.5
QUIET = 2.0
KEEPALIVE = 15
CODE_FILES = (HERE / "atlas_server.py", HERE / "model.py", HERE / "rebuild.py")


def code_stamp():
    result = []
    for path in CODE_FILES:
        try:
            st = path.stat()
            result.append((st.st_size, st.st_mtime_ns))
        except OSError:
            result.append(None)
    return tuple(result)


def log(*parts):
    print(time.strftime("%H:%M:%S"), *parts, file=sys.stderr, flush=True)


def watched_files():
    yield from model.project_transcripts()
    yield from model.session_files()
    yield from (model.HOME / ".codex/sessions").glob("*/*/*/rollout-*.jsonl")
    git = model.GIT_COMMON
    yield git / "HEAD"
    yield git / "packed-refs"
    for base, _, names in os.walk(git / "refs"):
        for name in names:
            yield Path(base) / name
    yield model.COORD / "STATUS.md"
    yield model.COORD / "tasks"
    yield model.COORD / "reports"


def snapshot():
    state = {}
    for path in watched_files():
        try:
            st = path.stat()
        except OSError:
            continue
        state[str(path)] = (st.st_mtime_ns, st.st_size)
    return state


class Atlas:
    def __init__(self):
        self.port = 47813
        self.lock = threading.Lock()
        self.subscribers = set()
        self.building = False
        self.pending = False
        self.last_error = None
        self.build_seconds = None
        try:
            mtime = int(MAP.stat().st_mtime)
        except OSError:
            mtime = 0
        self.version = mtime
        self.last_built = mtime or None
        self.live = self.load_live()
        self.stopping = False
        self.restart_intent = False
        self.explicit_stop = False
        self.server = None
        self.code_stamp = code_stamp()

    def load_live(self):
        try:
            return bool(json.loads(LIVE_FILE.read_text("utf-8")).get("on"))
        except FileNotFoundError:
            return True
        except (OSError, ValueError, AttributeError):
            return False

    def save_live(self):
        try:
            LIVE_FILE.parent.mkdir(parents=True, exist_ok=True)
            tmp = LIVE_FILE.with_suffix(".tmp")
            tmp.write_text(json.dumps({"on": self.live}), encoding="utf-8")
            tmp.replace(LIVE_FILE)
        except OSError as error:
            log("could not save live setting:", error)

    def status(self):
        with self.lock:
            return self._status()

    def _status(self):
        return {
            "app": "antinotepad-atlas",
            "port": self.port,
            "pid": os.getpid(),
            "version": self.version,
            "building": self.building or self.pending,
            "lastBuilt": self.last_built,
            "lastError": self.last_error,
            "live": self.live,
            "buildSeconds": self.build_seconds,
        }

    def subscribe(self):
        q = queue.Queue()
        with self.lock:
            self.subscribers.add(q)
        return q

    def unsubscribe(self, q):
        with self.lock:
            self.subscribers.discard(q)

    def publish(self):
        with self.lock:
            body = json.dumps(self._status())
            targets = list(self.subscribers)
        for q in targets:
            q.put(body)

    def request_build(self, reason):
        with self.lock:
            if self.stopping:
                return
            if self.building:
                self.pending = True
                return
            self.building = True
        log("rebuild:", reason)
        self.publish()
        threading.Thread(target=self.run_builds, daemon=True).start()

    def run_builds(self):
        while True:
            start = time.time()
            error = None
            try:
                rebuilder.rebuild()
            except Exception as exc:
                error = f"{type(exc).__name__}: {exc}"
                traceback.print_exc(file=sys.stderr)
            seconds = round(time.time() - start, 1)
            with self.lock:
                self.build_seconds = seconds
                if error is None:
                    self.version += 1
                    self.last_built = int(time.time())
                    self.last_error = None
                else:
                    self.last_error = error
                again = self.pending
                self.pending = False
                if not again:
                    self.building = False
            log(f"rebuild {'failed' if error else 'done'} in {seconds}s, version {self.version}")
            self.publish()
            if not again:
                return

    def set_live(self, on):
        with self.lock:
            changed = self.live != on
            self.live = on
        if changed:
            self.save_live()
            log("live", "on" if on else "off")
        self.publish()

    def watch(self):
        last = None
        changed_at = None
        while not self.stopping:
            time.sleep(POLL)
            if code_stamp() != self.code_stamp:
                self.shutdown(restart=True)
                return
            if not self.live:
                last = None
                changed_at = None
                continue
            try:
                current = snapshot()
            except Exception as exc:
                log("watch error:", exc)
                continue
            if last is not None and current != last:
                changed_at = time.monotonic()
            last = current
            if changed_at is not None and time.monotonic() - changed_at >= QUIET:
                changed_at = None
                self.request_build("files changed")

    def shutdown(self, restart=False):
        with self.lock:
            if not restart:
                self.explicit_stop = True
                self.restart_intent = False
            if self.stopping:
                return
            if restart and self.explicit_stop:
                return
            self.stopping = True
            self.restart_intent = restart
        if restart:
            while True:
                with self.lock:
                    if not self.building:
                        break
                time.sleep(0.1)
        self.server.shutdown()


atlas = Atlas()


STATIC_PATHS = {"/", "/index.html", "/reuse-alloc.js", "/graph/map.json"}


def static_allowed(path):
    return path in STATIC_PATHS


class Handler(SimpleHTTPRequestHandler):
    extensions_map = {
        **SimpleHTTPRequestHandler.extensions_map,
        ".html": "text/html; charset=utf-8",
        ".js": "text/javascript; charset=utf-8",
        ".mjs": "text/javascript; charset=utf-8",
        ".css": "text/css; charset=utf-8",
        ".json": "application/json",
        ".svg": "image/svg+xml",
        ".png": "image/png",
        ".md": "text/plain; charset=utf-8",
        ".txt": "text/plain; charset=utf-8",
    }

    def __init__(self, *args, **kwargs):
        super().__init__(*args, directory=str(ROOT), **kwargs)

    def log_request(self, code="-", size="-"):
        try:
            failed = int(code) >= 400
        except (TypeError, ValueError):
            failed = True
        if failed:
            super().log_request(code, size)

    def route(self):
        return urlsplit(self.path).path

    def end_headers(self):
        if self.route() == "/graph/map.json":
            self.send_header("Cache-Control", "no-store")
        super().end_headers()

    def send_json(self, payload, code=200):
        body = json.dumps(payload).encode()
        self.send_response(code)
        self.send_header("Content-Type", "application/json")
        self.send_header("Cache-Control", "no-store")
        self.send_header("Content-Length", str(len(body)))
        super().end_headers()
        self.wfile.write(body)

    def read_json(self):
        length = int(self.headers.get("Content-Length") or 0)
        if not length:
            return {}
        return json.loads(self.rfile.read(length).decode("utf-8"))

    def do_GET(self):
        path = self.route()
        if path == "/api/status":
            return self.send_json(atlas.status())
        if path == "/api/events":
            return self.events()
        if path.startswith("/api/"):
            return self.send_json({"error": "not found"}, 404)
        if not static_allowed(path):
            return self.send_error(404)
        return super().do_GET()

    def do_HEAD(self):
        if self.route().startswith("/api/"):
            return self.send_json({"error": "use GET"}, 405)
        if not static_allowed(self.route()):
            return self.send_error(404)
        return super().do_HEAD()

    def do_POST(self):
        path = self.route()
        if path == "/api/stop":
            with atlas.lock:
                atlas.explicit_stop = True
                atlas.restart_intent = False
            self.send_json({"stopping": True})
            threading.Thread(target=atlas.shutdown, daemon=True).start()
            return
        if path == "/api/refresh":
            atlas.request_build("refresh button")
            return self.send_json(atlas.status())
        if path == "/api/live":
            try:
                on = self.read_json().get("on")
            except (ValueError, UnicodeDecodeError, AttributeError):
                return self.send_json({"error": "bad JSON"}, 400)
            if not isinstance(on, bool):
                return self.send_json({"error": "on must be true or false"}, 400)
            atlas.set_live(on)
            return self.send_json(atlas.status())
        return self.send_json({"error": "not found"}, 404)

    def events(self):
        q = atlas.subscribe()
        self.close_connection = True
        try:
            self.send_response(200)
            self.send_header("Content-Type", "text/event-stream; charset=utf-8")
            self.send_header("Cache-Control", "no-store")
            self.send_header("X-Accel-Buffering", "no")
            super().end_headers()
            self.wfile.write(f"event: status\ndata: {json.dumps(atlas.status())}\n\n".encode())
            self.wfile.flush()
            while not atlas.stopping:
                try:
                    body = q.get(timeout=KEEPALIVE)
                    chunk = f"event: status\ndata: {body}\n\n"
                except queue.Empty:
                    chunk = ": keepalive\n\n"
                self.wfile.write(chunk.encode())
                self.wfile.flush()
        except (BrokenPipeError, ConnectionResetError, ConnectionAbortedError, OSError):
            pass
        finally:
            atlas.unsubscribe(q)


class Server(ThreadingHTTPServer):
    daemon_threads = True

    def handle_error(self, request, client_address):
        error = sys.exc_info()[1]
        if isinstance(error, (BrokenPipeError, ConnectionResetError, ConnectionAbortedError)):
            return
        super().handle_error(request, client_address)


def selftest():
    import tempfile
    global LIVE_FILE
    with tempfile.TemporaryDirectory() as folder:
        saved_live_file = LIVE_FILE
        try:
            LIVE_FILE = Path(folder) / "live.json"
            assert Atlas().live is True
            LIVE_FILE.write_text('{"on": false}', encoding="utf-8")
            assert Atlas().live is False
        finally:
            LIVE_FILE = saved_live_file
        out = Path(folder) / "map.json"
        rebuilder.rebuild(out, transcripts=False)
        data = json.loads(out.read_text(encoding="utf-8"))
        assert "chats" in data and "items" in data
        for path in ("/index.html", "/reuse-alloc.js", "/graph/map.json"):
            assert static_allowed(path), path
        for path in ("/model.py", "/cache/transcripts.json"):
            assert not static_allowed(path), path
    print("PASS: atlas selftest")


def main():
    if sys.argv[1:] == ["--selftest"]:
        selftest()
        return
    port = int(sys.argv[1]) if len(sys.argv) > 1 else 47813
    atlas.port = port
    deadline = time.monotonic() + 10
    while True:
        try:
            server = Server(("127.0.0.1", port), Handler)
            break
        except OSError:
            if time.monotonic() >= deadline:
                raise
            time.sleep(0.25)
    atlas.server = server
    if not MAP.exists():
        atlas.request_build("first start")
    threading.Thread(target=atlas.watch, daemon=True).start()
    log(f"Work Atlas at http://127.0.0.1:{port}/index.html (live {'on' if atlas.live else 'off'})")
    try:
        server.serve_forever(poll_interval=0.5)
    except KeyboardInterrupt:
        pass
    finally:
        atlas.stopping = True
        server.server_close()
        with atlas.lock:
            if atlas.restart_intent:
                try:
                    subprocess.Popen([sys.executable, "-I", str(HERE / "atlas_server.py"), str(port)],
                                     creationflags=getattr(subprocess, "CREATE_NO_WINDOW", 0))
                except OSError as error:
                    log("restart failed:", error)


if __name__ == "__main__":
    main()
