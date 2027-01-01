// Guards existing pointer wiring against unreviewed additions.
using System.Text.RegularExpressions;
using Xunit;

namespace AntiNotepad.Tests;

/// <summary>Ratchets control pointer subscriptions down to the approved sites.</summary>
public class HoverWiringGuard
{
    private static readonly (string File, string Line)[] Allowed =
    [
        ("Buttons/UiButton.cs", "button.PointerEntered += (_, _) => RefreshHighlight();"),
        ("Buttons/UiButton.cs", "button.PointerExited += (_, _) => RefreshHighlight();"),
        ("Dialogs/Dialog.cs", "scrim.PointerPressed += (_, e) =>"),
        ("Dialogs/Toast.cs", "pill.PointerEntered += (_, _) => Pause();"),
        ("Dialogs/Toast.cs", "pill.PointerExited += (_, _) => Resume();"),
        ("Inputs/TextField.cs", "AddHandler(PointerPressedEvent, (_, e) => { if (e.Source is Visual v && (v == _clear || _clear.IsVisualAncestorOf(v))) return; if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) Box.Focus(); }, RoutingStrategies.Tunnel, true);"),
    ];

    /// <summary>Requires every subscription to match its recorded source line.</summary>
    [Fact]
    public void PointerWiringMatchesAllowlist()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !Directory.Exists(Path.Combine(root.FullName, "product", "AntiNotepad", "UI", "Controls"))) root = root.Parent;
        Assert.NotNull(root);
        var controls = Path.Combine(root.FullName, "product", "AntiNotepad", "UI", "Controls");
        var pattern = new Regex(@"\bPointer(?:Entered|Exited|Pressed|Released|CaptureLost)(?:Event)?\b\s*(?:\+=|,)");
        var actual = Directory.EnumerateFiles(controls, "*.cs", SearchOption.AllDirectories)
            .Where(file => Path.GetRelativePath(controls, file) != "PointerState.cs")
            .SelectMany(file =>
            {
                var source = File.ReadAllText(file);
                return pattern.Matches(source).Select(match =>
                {
                    var start = source.LastIndexOf('\n', Math.Max(0, match.Index - 1)) + 1;
                    var end = source.IndexOf('\n', match.Index + match.Length);
                    if (end < 0) end = source.Length;
                    return (File: Path.GetRelativePath(controls, file).Replace('\\', '/'), Line: source[start..end].Trim());
                });
            })
            .OrderBy(site => site.File).ThenBy(site => site.Line).ToArray();
        Assert.Equal(Allowed.OrderBy(site => site.File).ThenBy(site => site.Line), actual);
    }
}
