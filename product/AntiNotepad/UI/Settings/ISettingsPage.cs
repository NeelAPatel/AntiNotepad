// Contract for a Settings page.
using Avalonia.Controls;
namespace AntiNotepad.UI.Settings;
/// <summary>Describes and builds a Settings page.</summary>
internal interface ISettingsPage
{
    string Id { get; }
    string Name { get; }
    Icon Icon { get; }
    void Build(StackPanel page, SettingsContext context, bool withPreview);
}
