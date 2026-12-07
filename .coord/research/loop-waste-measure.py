import json, os, re, glob, collections

BASE = os.path.expanduser('~/.claude/projects')
import tempfile
OUT = os.path.join(tempfile.gettempdir(), 'loop-waste-chats.json')
ITEM = re.compile(r'\b((?:A|Loop|L|T|D)\d+[a-z]?(?:-[a-z0-9]+)+)\b')
WEIGHT = {'opus': 5 / 3, 'sonnet': 1.0, 'haiku': 1 / 3, 'fable': 10 / 3}
seen = set()
SINCE = '2026-11-24'
CER = {'mcp__ccd_turn__wrap_up','mcp__ccd_turn__update_plan','mcp__plan-progress__plan_progress','mcp__ccd_session_mgmt__set_session_title','ToolSearch','mcp__ccd_session__mark_chapter'}
G = collections.Counter(); N = collections.Counter(); FIRST = []

def model_weight(m):
    for k, v in WEIGHT.items():
        if k in (m or ''):
            return v
    return 1.0

def text_of(content):
    if isinstance(content, str):
        return content
    return '\n'.join(b.get('text', '') for b in content or [] if isinstance(b, dict) and b.get('type') == 'text')

def units(u, model):
    return (u.get('input_tokens', 0) + 1.25 * u.get('cache_creation_input_tokens', 0)
            + 0.1 * u.get('cache_read_input_tokens', 0) + 5 * u.get('output_tokens', 0)) * model_weight(model)

def read(path, s, sub=False):
    msgs = {}
    mt = collections.defaultdict(set); trig = {}; cur = 'start'; mtext = collections.Counter()
    for line in open(path, encoding='utf-8', errors='replace'):
        if line.startswith('{"type":"api-request'):
            continue
        try:
            e = json.loads(line)
        except Exception:
            continue
        t = e.get('type')
        if t == 'custom-title':
            if not sub:
                s['title'] = e.get('customTitle')
        elif t == 'system' and e.get('subtype') == 'compact_boundary':
            s['compacts'] += 1
        elif t == 'user':
            c = e.get('message', {}).get('content')
            results = [b for b in c if isinstance(b, dict) and b.get('type') == 'tool_result'] if isinstance(c, list) else []
            for b in results:
                if b.get('is_error'):
                    body = json.dumps(b.get('content'))[:600]
                    if "doesn't want to" in body or 'rejected' in body[:120]:
                        s['denied'] += 1
                    elif 'hook' in body.lower():
                        s['hookblock'] += 1
                    else:
                        s['toolerr'] += 1
                    if 'worktree' in body and ('isolated' in body or "another session's" in body):
                        s['wtblock'] += 1
            if not results and not sub and not e.get('isCompactSummary'):
                y = text_of(c).strip()
                o0 = e.get('origin') or {}; k0 = o0.get('kind') if isinstance(o0, dict) else o0
                if y.startswith('<task-notification') or k0 == 'task-notification': cur = 'background run finished'
                elif k0 == 'peer' or y.startswith('Another Claude') or '<cross-session' in y[:300] or '<side-sessions' in y[:100]: cur = 'another chat messaged'
                elif k0 == 'human' or (k0 is None and not e.get('isMeta') and y and not y.startswith('<system-reminder')): cur = 'you'
            if results or sub or e.get('isMeta') or e.get('isCompactSummary'):
                continue
            x = text_of(c).strip()
            o0 = e.get('origin') or {}; k0 = o0.get('kind') if isinstance(o0, dict) else o0
            if x.startswith('<task-notification') or k0 == 'task-notification': cur = 'background run finished'
            elif k0 == 'peer' or x.startswith('Another Claude') or '<cross-session' in x[:200]: cur = 'another chat messaged'
            elif k0 == 'human': cur = 'you'
            if not x:
                continue
            if s['first'] is None:
                s['first'] = x[:1500]
                s['start'] = e.get('timestamp')
            origin = e.get('origin') or {}
            kind = origin.get('kind') if isinstance(origin, dict) else origin
            if kind not in (None, 'human') or re.match(r'<(task-notification|cross-session|ci-monitor|agent-message|local-command|side-sessions|system-reminder)', x) or x.startswith('[Request interrupted'):
                s['auto_turns'] += 1
            else:
                s['human'] += 1
                s['human_texts'].append(x[:300])
        elif t == 'assistant':
            m = e.get('message', {})
            mid = m.get('id') or e.get('uuid')
            if not sub:
                s['end'] = e.get('timestamp')
            trig.setdefault(mid, 'helper agent' if sub else cur)
            for b in m.get('content') or []:
                if isinstance(b, dict) and b.get('type') == 'tool_use': mt[mid].add(b.get('name'))
                if not isinstance(b, dict):
                    continue
                if b.get('type') == 'server_tool_use' and b.get('name') == 'advisor':
                    s['advisor_calls'] += 1
                if b.get('type') != 'tool_use' or b.get('id') in seen:
                    continue
                seen.add(b.get('id'))
                n = b.get('name'); i = b.get('input') or {}
                s['tools'][n] += 1
                cmd = i.get('command', '') if n in ('Bash', 'PowerShell') else ''
                ev = None
                if re.search(r'codex-run\.sh\s+(quick|worker|terra|director|reviewer|backup)\b', cmd): ev = 'codex'
                elif re.search(r'(-File\s+|\./|&\s*)["\']?[^"\'\s]*approve\.ps1', cmd): ev = 'approve'
                if re.search(r'(-File\s+|\./)["\']?[^"\'\s]*gate\.ps1', cmd): s['gate'] += 1
                if re.search(r'--selftest', cmd): s['selftest'] += 1
                if re.search(r'merge-preflight\.ps1', cmd) and '-File' in cmd: s['preflight'] += 1
                if cmd and re.search(r'\bsleep\b|Start-Sleep|tail -f', cmd): s['sleeps'] += 1
                if n == 'Read':
                    s['reads'][str(i.get('file_path', '')).replace('\\', '/').lower()] += 1
                p = str(i.get('file_path', ''))
                if n in ('Edit', 'Write'):
                    if re.search(r'(STATUS|pending)\.md', p): s['status_edits'] += 1
                    elif re.search(r'[\\/]\.coord[\\/](tasks|reports)', p): s['card_edits'] += 1
                if ev:
                    s['events'].append((len(s['order']), ev))
            u = m.get('usage')
            if u and mid:
                msgs[mid] = (u, m.get('model'), sub)
                if mid not in s['order']:
                    s['order'][mid] = len(s['order'])
    for mid, (u, model, is_sub) in msgs.items():
        if mid in seen or model == '<synthetic>':
            continue
        seen.add(mid)
        w = units(u, model)
        s['calls'] += 1
        mw = model_weight(model)
        recent = (s['end'] or '') >= SINCE
        if recent:
            ctx0 = u.get('input_tokens', 0) + u.get('cache_read_input_tokens', 0) + u.get('cache_creation_input_tokens', 0)
            G['total'] += w
            G['re-reading history'] += .1 * u.get('cache_read_input_tokens', 0) * mw
            G['writing new context'] += 1.25 * u.get('cache_creation_input_tokens', 0) * mw
            G['output'] += 5 * u.get('output_tokens', 0) * mw
            G['trigger: ' + trig.get(mid, '?')] += w
            N['trigger: ' + trig.get(mid, '?')] += 1
            N['calls'] += 1
            if ctx0 > 150000: G['calls above 150k context'] += w; N['calls above 150k context'] += 1
            if mt[mid] and mt[mid] <= CER: G['status-keeping-only calls'] += w; N['status-keeping-only calls'] += 1
            if 'opus' in (model or ''): G['opus'] += w
            if not is_sub and s['order'][mid] == 0: FIRST.append(ctx0)
        s['units'] += w
        s['models'][model] += w
        for k, f in (('cr', 'cache_read_input_tokens'), ('cw', 'cache_creation_input_tokens'), ('out', 'output_tokens'), ('inp', 'input_tokens')):
            s[k] += u.get(f, 0)
        if is_sub:
            s['sub_units'] += w
        else:
            ctx = u.get('input_tokens', 0) + u.get('cache_read_input_tokens', 0) + u.get('cache_creation_input_tokens', 0)
            s['ctx_max'] = max(s['ctx_max'], ctx)
            s['per_call'].append((s['order'][mid], w))
        for it in u.get('iterations') or []:
            if 'advisor' in str(it.get('type')):
                a = units(it, it.get('model') or 'opus')
                s['units'] += a; s['advisor_units'] += a

chats = []
files = glob.glob(os.path.join(BASE, 'F--LocalVSProj-Visual-Studio-Apps-AntiQuickPad*', '*.jsonl'))
for f in sorted(files, key=os.path.getmtime):
    s = collections.defaultdict(int)
    s.update(id=os.path.basename(f)[:-6], title=None, first=None, start=None, end=None, tools=collections.Counter(), reads=collections.Counter(),
             models=collections.Counter(), events=[], order={}, per_call=[], human_texts=[], units=0.0)
    read(f, s)
    for g in glob.glob(f[:-6] + '/**/*.jsonl', recursive=True):
        read(g, s, sub=True)
    if not s['calls']:
        continue
    title = s['title'] or ''
    first = s['first'] or ''
    if re.search(r'\b(Master \d|Loop Hub|Roadmap Hub|PStack Manager)\b', title) and 'LP' in title or re.match(r'\s*(Master|Loop Hub|Roadmap Hub)', title):
        role = 'director'
    else:
        m = re.search(r'(?m)^ID:\s*`?([A-Za-z0-9-]+)', first) or ITEM.search(title) or ITEM.search(first[:300])
        s['item'] = m.group(1) if m else None
        role = 'item' if m else 'other'
    pm = re.search(r'(?m)^Parent:\s*(.+)$', first)
    s['parent'] = pm.group(1)[:60] if pm else None
    s['role'] = role
    marks = dict()
    codex_at = [i for i, e in s['events'] if e == 'codex']
    approve_at = next((i for i, e in s['events'] if e == 'approve'), None)
    seg = collections.Counter()
    for i, w in s['per_call']:
        if approve_at is not None and i <= approve_at: seg['1 plan'] += w
        elif codex_at and i <= codex_at[0]: seg['1 plan' if approve_at is None else '2 to first build'] += w
        elif codex_at and i <= codex_at[-1]: seg['3 build rounds'] += w
        elif codex_at: seg['4 after last run'] += w
        else: seg['0 no codex'] += w
    s['seg'] = seg
    s['codex_launches'] = len(codex_at)
    s['rereads'] = sum(v - 1 for v in s['reads'].values() if v > 1)
    s['top_reads'] = s['reads'].most_common(5)
    s['asks'] = s['tools'].get('AskUserQuestion', 0)
    for k in ('order', 'per_call', 'events', 'reads'):
        s.pop(k)
    chats.append(dict(s))

json.dump(chats, open(OUT, 'w', encoding='utf-8'), default=dict)

M = 1e6
tot = sum(c['units'] for c in chats)
print(f"chats={len(chats)} total_units={tot/M:.0f}M  from {min(c['start'] or 'z' for c in chats)[:10]} to {max(c['end'] or '' for c in chats)[:10]}")
for role in ('director', 'item', 'other'):
    cs = [c for c in chats if c['role'] == role]
    u = sum(c['units'] for c in cs)
    print(f"{role}: n={len(cs)} units={u/M:.0f}M ({100*u/tot:.0f}%) calls={sum(c['calls'] for c in cs)} human={sum(c.get('human',0) for c in cs)} auto={sum(c.get('auto_turns',0) for c in cs)}")
def S(k, cs=chats): return sum(c.get(k, 0) for c in cs)
print('tokens  cache_read=%.0fM cache_write=%.0fM output=%.1fM input=%.1fM' % (S('cr')/M, S('cw')/M, S('out')/M, S('inp')/M))
print('weighted share: cache_read=%.0f%% cache_write=%.0f%% output=%.0f%%' % (10*S('cr')/tot, 125*S('cw')/tot, 500*S('out')/tot), '(unweighted by model)')
print('advisor calls', S('advisor_calls'), 'advisor units %.0fM' % (S('advisor_units')/M), 'subagent units %.0fM' % (S('sub_units')/M))
for k in ('compacts','toolerr','hookblock','denied','wtblock','gate','selftest','preflight','sleeps','status_edits','card_edits','rereads','asks','codex_launches'):
    print(k, S(k), end='; ')
print()
tools = collections.Counter(); models = collections.Counter()
for c in chats:
    tools.update(c['tools']); models.update(c['models'])
print('models', {k: round(v/M) for k, v in models.most_common(6)})
print('tools', tools.most_common(30))
big = sorted([c for c in chats if c['calls']], key=lambda c: -c['units'])
print('top10 share %.0f%%, top30 share %.0f%%' % (100*sum(c['units'] for c in big[:10])/tot, 100*sum(c['units'] for c in big[:30])/tot))
print('units by max context: ', {lbl: (len([c for c in chats if lo <= c['ctx_max'] < hi]), round(sum(c['units'] for c in chats if lo <= c['ctx_max'] < hi)/M)) for lbl, lo, hi in (('<80k',0,80000),('80-150k',80000,150000),('150-300k',150000,300000),('300k+',300000,10**9))})
def row(c):
    return f"{(c['start'] or '')[:10]} | {(c['title'] or c['id'])[:55]:55} | {c['role'][:4]} | {c['units']/M:6.1f}M | calls {c['calls']:4} | you {c.get('human',0):3} | auto {c.get('auto_turns',0):3} | ctx {c['ctx_max']//1000:4}k | cx {c['codex_launches']:2} | gate {c.get('gate',0):2} | adv {c.get('advisor_calls',0)} | err {c.get('toolerr',0)}"
print('\nTOP 25')
for c in big[:25]: print(row(c))
items = [c for c in chats if c['role'] == 'item' and c['calls'] > 10]
seg = collections.Counter()
for c in items:
    if c['codex_launches']: seg.update(c['seg'])
t = sum(seg.values()) or 1
print('\nitem chats with codex, share by segment:', {k: f'{100*v/t:.0f}%' for k, v in sorted(seg.items())})
import statistics as st
if items:
    for k in ('calls','units','human','ctx_max','codex_launches','gate','toolerr','card_edits','status_edits'):
        v = sorted(c.get(k, 0) for c in items)
        print(f"item median {k}={st.median(v):.0f} p90={v[int(.9*(len(v)-1))]:.0f}")
    print('item chats', len(items), 'parent Master 8:', len([c for c in items if 'Master 8' in (c['parent'] or '')]))

import statistics as st
print('=== SINCE', SINCE, '(share of usage, calls)')
for k, v in sorted(G.items(), key=lambda kv: -kv[1]): print(f"{k:35} {100*v/G['total']:5.1f}%  {N.get(k,'')}")
print('calls', N['calls'], 'median first-call context', int(st.median(FIRST)))
rc = [c for c in chats if (c['end'] or '') >= SINCE]
def fam(c):
    t = (c['title'] or '') + ' ' + str(c.get('item'))
    for key, lab in (('Master 8', 'Master 8 chat'), ('Loop Hub 5 ·', 'Loop Hub 5 chat'), ('Roadmap Hub', 'Roadmap Hub chat'), ('A39', 'A39 family'), ('A40', 'A40 family'), ('A44', 'A44'), ('swim lanes', 'swim lanes/tree page'), ('Item tree', 'swim lanes/tree page'), ('Control lab', 'control lab')):
        if key.lower() in t.lower(): return lab
    if re.search(r'Loop\d', t): return 'Loop items'
    if re.search(r'T\d', t): return 'T items'
    return 'rest'
F = collections.defaultdict(collections.Counter)
for c in rc:
    f = F[fam(c)]; f['chats'] += 1
    for k in ('units','calls','human','auto_turns','codex_launches','gate','compacts','advisor_calls'): f[k] += c.get(k, 0)
tot = sum(f['units'] for f in F.values())
print()
for k, f in sorted(F.items(), key=lambda kv: -kv[1]['units']):
    print(f"{k:22} chats {f['chats']:3} usage {100*f['units']/tot:4.0f}% calls {f['calls']:5} you {f['human']:3} auto {f['auto_turns']:4} codex {f['codex_launches']:3} gate {f['gate']:3} compact {f['compacts']:2} advisor {f['advisor_calls']}")
