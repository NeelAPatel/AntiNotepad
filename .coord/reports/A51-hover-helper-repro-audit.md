The toast action retained a visible wash after press, drag away, and release in the headless probe. The shared button and row button returned to transparent in all four cases.

| Control | Drag, release | Hide, show | Capture taken | Remove, add |
|---|---|---|---|---|
| Shared button | Not stuck | Not stuck | Not stuck | Not stuck |
| Toast action | **Stuck** | Not stuck | Not stuck | Not stuck |
| Row button | Not stuck | Not stuck | Not stuck | Not stuck |

All hover and press samples differed visibly from rest. The toast’s hover and press samples were identical, so the probe did not distinguish those two states. Transparent brushes with different RGB values are treated as equivalent.

Raw [probe file](C:/Users/Neel/AppData/Local/Temp/A51-hover-helper-repro-1cef8d10bc7d48748433a287921d3233/.repro-temp/probe.txt):

```text
button drag-release rest=#002b2a27@1/over=False/pressed=False hover=#1c2b2a27@1/over=True/pressed=False press=#3d2b2a27@1/over=True/pressed=True after=#002b2a27@1/over=False/pressed=False
button hide-show rest=#002b2a27@1/over=False/pressed=False hover=#1c2b2a27@1/over=True/pressed=False press=#3d2b2a27@1/over=True/pressed=True after=#002b2a27@1/over=False/pressed=False
button capture-loss rest=#002b2a27@1/over=False/pressed=False hover=#1c2b2a27@1/over=True/pressed=False press=#3d2b2a27@1/over=True/pressed=True after=#002b2a27@1/over=False/pressed=False
button remove-add rest=#002b2a27@1/over=False/pressed=False hover=#1c2b2a27@1/over=True/pressed=False press=#3d2b2a27@1/over=True/pressed=True after=#002b2a27@1/over=False/pressed=False
toast drag-release rest=Transparent@1/over=False/pressed=False hover=#fffbf8f1@0.14/over=True/pressed=False press=#fffbf8f1@0.14/over=True/pressed=True after=#fffbf8f1@0.28/over=False/pressed=False
toast hide-show rest=Transparent@1/over=False/pressed=False hover=#fffbf8f1@0.14/over=True/pressed=False press=#fffbf8f1@0.14/over=True/pressed=True after=#fffbf8f1@0/over=False/pressed=False
toast capture-loss rest=Transparent@1/over=False/pressed=False hover=#fffbf8f1@0.14/over=True/pressed=False press=#fffbf8f1@0.14/over=True/pressed=True after=#fffbf8f1@0/over=False/pressed=False
toast remove-add rest=Transparent@1/over=False/pressed=False hover=#fffbf8f1@0.14/over=True/pressed=False press=#fffbf8f1@0.14/over=True/pressed=True after=#fffbf8f1@0/over=False/pressed=False
row drag-release rest=Transparent@1/over=False/pressed=False hover=#1c2b2a27@1/over=True/pressed=False press=#3d2b2a27@1/over=True/pressed=True after=#002b2a27@1/over=False/pressed=False
row hide-show rest=Transparent@1/over=False/pressed=False hover=#1c2b2a27@1/over=True/pressed=False press=#3d2b2a27@1/over=True/pressed=True after=#002b2a27@1/over=False/pressed=False
row capture-loss rest=Transparent@1/over=False/pressed=False hover=#1c2b2a27@1/over=True/pressed=False press=#3d2b2a27@1/over=True/pressed=True after=#002b2a27@1/over=False/pressed=False
row remove-add rest=Transparent@1/over=False/pressed=False hover=#1c2b2a27@1/over=True/pressed=False press=#3d2b2a27@1/over=True/pressed=True after=#002b2a27@1/over=False/pressed=False
```

Headless tests exercise Avalonia input and brush state, but do not establish how native Windows capture, window hiding, or animation timing behaves on screen. The toast transition was disabled for measurement. The requested runner flag was unsupported; the probe passed using xUnit’s `-class` filter after a successful single-worker build.

**Bug:** the toast’s face remains at 0.28 opacity after drag and release even though the pointer is away and `IsPressed` is false.

READY: yes