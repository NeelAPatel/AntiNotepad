// Describes one navigation tab.
using Avalonia.Controls;

namespace AntiNotepad.UI.Controls.Navigation;

/// <summary>Content and availability of a tab.</summary>
internal sealed record TabSpec(string Title, Icon? Icon = null, bool Enabled = true, Func<Control>? Trailing = null);
