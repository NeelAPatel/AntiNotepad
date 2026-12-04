// Identifies focus before a Settings rebuild and selects its replacement.
using Avalonia.Automation;
using Avalonia.Controls;

namespace AntiNotepad.UI.Settings;

/// <summary>Restores focus identity across Settings rebuilds.</summary>
internal static class FocusRestore
{
    internal readonly record struct FocusIdentity(bool HadFocus, string? Name, int Index, bool KeyboardVisible = false);

    /// <summary>Captures a control's accessible name or its position before a rebuild.</summary>
    internal static FocusIdentity IdentifyFocus(IReadOnlyList<Control> controls, Control? focused)
    {
        var index = -1;
        for (var i = 0; i < controls.Count; i++)
            if (ReferenceEquals(controls[i], focused)) { index = i; break; }
        return new FocusIdentity(focused is not null, focused is null ? null : AutomationProperties.GetName(focused), index, focused?.Classes.Contains(":focus-visible") == true);
    }

    /// <summary>Finds the named or indexed control, choosing the first only when nothing had focus.</summary>
    internal static Control? FocusTarget(IReadOnlyList<Control> controls, FocusIdentity focus)
    {
        if (!focus.HadFocus) return controls.FirstOrDefault();
        if (!string.IsNullOrEmpty(focus.Name))
        {
            var name = StableFocusName(focus.Name);
            return controls.FirstOrDefault(control => StableFocusName(AutomationProperties.GetName(control)) == name);
        }
        return focus.Index >= 0 && focus.Index < controls.Count ? controls[focus.Index] : null;
    }

    /// <summary>Ignores the selected suffix when restoring focus after a picture choice changes.</summary>
    private static string? StableFocusName(string? name) => name?.EndsWith(", selected", StringComparison.Ordinal) == true ? name[..^10] : name;

}
