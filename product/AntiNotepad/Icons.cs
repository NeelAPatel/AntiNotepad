// Names each UI icon and binds its code to the font that draws it (root namespace so Editor menu data can hold icons).
using Avalonia.Media;

namespace AntiNotepad;

/// <summary>The font family that owns an icon code.</summary>
internal enum IconFont
{
    Fluent,
    FluentFilled
}

/// <summary>An icon code, its source glyph name when available, and the meaning shown by the UI.</summary>
internal sealed record Icon(string Name, IconFont Font, int Code, string? FontGlyphName, string Meaning)
{
    /// <summary>Returns the Unicode character used to draw this code.</summary>
    public string Character => char.ConvertFromUtf32(Code);
}

/// <summary>The single registry for icons used by application chrome and Settings.</summary>
internal static class Icons
{
    private static readonly FontFamily FluentFamily = new($"{AppInfo.ResourceUri}Assets/Fonts#FluentSystemIcons-Regular");
    private static readonly FontFamily FluentFilledFamily = new($"{AppInfo.ResourceUri}Assets/Fonts#FluentSystemIcons-Filled");

    public static readonly Icon Delete = Fluent("Delete", 0xF34C, "ic_fluent_delete_20_regular", "Delete a note or selection");
    public static readonly Icon NewNote = Fluent("New note", 0xF109, "ic_fluent_add_20_regular", "Create a note");
    public static readonly Icon Back = Fluent("Back", 0xF15B, "ic_fluent_arrow_left_20_regular", "Go to the previous note or leave trash");
    public static readonly Icon Forward = Fluent("Forward", 0xF181, "ic_fluent_arrow_right_20_regular", "Go to the next note");
    public static readonly Icon Search = Fluent("Search", 0xF68F, "ic_fluent_search_20_regular", "Search notes");
    public static readonly Icon Split = Fluent("Split", 0xEB60, "ic_fluent_split_vertical_20_regular", "Toggle split view");
    public static readonly Icon KeepOnTop = Fluent("Keep on top", 0xF601, "ic_fluent_pin_20_regular", "Keep the window on top");
    public static readonly Icon KeepOnTopFilled = FluentFilled("Keep on top fill", 0xF60B, "ic_fluent_pin_20_filled", "Fill for the pinned window icon");
    public static readonly Icon Settings = Fluent("Settings", 0xF6A9, "ic_fluent_settings_20_regular", "Open Settings");
    public static readonly Icon Hide = Fluent("Hide", 0xEBD0, "ic_fluent_subtract_20_regular", "Hide the app");
    public static readonly Icon List = Fluent("List", 0xF4ED, "ic_fluent_list_20_regular", "Show the stack or list view");
    public static readonly Icon Grid = Fluent("Grid", 0xF462, "ic_fluent_grid_20_regular", "Show the slots or grid view");
    public static readonly Icon Slots = Fluent("Slots", 0xE870, "ic_fluent_note_pin_20_regular", "Show the slotted notes");
    public static readonly Icon Stack = Fluent("Stack", 0xF792, "ic_fluent_stack_20_regular", "Show the stack view");
    public static readonly Icon Close = Fluent("Close", 0xF369, "ic_fluent_dismiss_20_regular", "Close an overlay or window");
    public static readonly Icon Undo = Fluent("Undo", 0xF199, "ic_fluent_arrow_undo_20_regular", "Undo an edit");
    public static readonly Icon Redo = Fluent("Redo", 0xF16E, "ic_fluent_arrow_redo_20_regular", "Redo an edit");
    public static readonly Icon SelectAll = Fluent("Select all", 0xEA86, "ic_fluent_select_all_on_20_regular", "Select all text");
    public static readonly Icon Cut = Fluent("Cut", 0xF33A, "ic_fluent_cut_20_regular", "Cut selected text");
    public static readonly Icon Copy = Fluent("Copy", 0xF32B, "ic_fluent_copy_20_regular", "Copy selected text");
    public static readonly Icon Paste = Fluent("Paste", 0xF2D5, "ic_fluent_clipboard_paste_20_regular", "Paste text");

    public static readonly Icon ThemeTab = Fluent("Theme tab", 0xF2F5, "ic_fluent_color_20_regular", "Open Theme settings");
    public static readonly Icon Accent = Fluent("Accent", 0xF2F5, "ic_fluent_color_20_regular", "Set the accent color");
    public static readonly Icon UiTab = Fluent("UI tab", 0xF592, "ic_fluent_paint_brush_20_regular", "Open UI settings");
    public static readonly Icon Background = Fluent("Background", 0xF592, "ic_fluent_paint_brush_20_regular", "Choose the window background");
    public static readonly Icon EditorTab = Fluent("Editor tab", 0xF386, "ic_fluent_document_edit_20_regular", "Open Editor settings");
    public static readonly Icon FeelTab = Fluent("Feel tab", 0xEC8D, "ic_fluent_tap_single_20_regular", "Open Feel settings");
    public static readonly Icon System = Fluent("System", 0xF359, "ic_fluent_desktop_20_regular", "Open System settings");
    public static readonly Icon TaskbarIcon = Fluent("Taskbar icon", 0xF359, "ic_fluent_desktop_20_regular", "Choose the taskbar icon");
    public static readonly Icon Keyboard = Fluent("Keyboard", 0xF4B8, "ic_fluent_keyboard_20_regular", "Open keyboard shortcut settings");
    public static readonly Icon StorageTab = Fluent("Storage tab", 0xE466, "ic_fluent_database_20_regular", "Open Storage settings");
    public static readonly Icon NotesFolder = Fluent("Notes folder", 0xF418, "ic_fluent_folder_20_regular", "Open the notes folder");
    public static readonly Icon About = Fluent("About", 0xF4A3, "ic_fluent_info_20_regular", "Open About settings");
    public static readonly Icon FieldSearch = Fluent("Field search", 0xF68F, "ic_fluent_search_20_regular", "Search a text field");
    public static readonly Icon FieldDismiss = Fluent("Field dismiss", 0xF369, "ic_fluent_dismiss_20_regular", "Clear a text field");
    public static readonly Icon SettingsSearch = Fluent("Settings search", 0xEA7C, "ic_fluent_search_16_regular", "Search Settings");
    public static readonly Icon LightMode = Fluent("Light mode", 0xF8A1, "ic_fluent_weather_sunny_20_regular", "Choose the light palette");
    public static readonly Icon DarkMode = Fluent("Dark mode", 0xF87D, "ic_fluent_weather_moon_20_regular", "Choose the dark palette");
    public static readonly Icon CaretGlide = Fluent("Caret glide", 0xE0CD, "ic_fluent_arrow_fit_20_regular", "Glide the caret between positions");
    public static readonly Icon SidePane = Fluent("Side pane", 0xE8BD, "ic_fluent_panel_right_20_regular", "Choose the side pane palette");
    public static readonly Icon Tint = Fluent("Tint", 0xF595, "ic_fluent_paint_bucket_20_regular", "Adjust background tint");
    public static readonly Icon Font = Fluent("Font", 0xF7E4, "ic_fluent_text_font_20_regular", "Choose the font");
    public static readonly Icon FontSize = Fluent("Font size", 0xF7E6, "ic_fluent_text_font_size_20_regular", "Choose the font size");
    public static readonly Icon LineSpacing = Fluent("Line spacing", 0xF7F6, "ic_fluent_text_line_spacing_20_regular", "Choose line spacing");
    public static readonly Icon PaperTone = Fluent("Paper tone", 0xF2F9, "ic_fluent_color_fill_20_regular", "Choose the paper tone");
    public static readonly Icon Backing = Fluent("Backing", 0xF462, "ic_fluent_grid_20_regular", "Choose the backing");
    public static readonly Icon Answers = Fluent("Answers", 0xF20A, "ic_fluent_calculator_20_regular", "Show inline calculation answers");
    public static readonly Icon CleanMarkdown = Fluent("Clean Markdown", 0xE7DB, "ic_fluent_markdown_20_regular", "Clean Markdown syntax while editing");
    public static readonly Icon Folding = Fluent("Folding", 0xE32F, "ic_fluent_chevron_up_down_20_regular", "Fold Markdown sections");
    public static readonly Icon ShortLinks = Fluent("Short links", 0xF4E4, "ic_fluent_link_20_regular", "Show shortened links");
    public static readonly Icon CodeLanguages = Fluent("Code languages", 0xF2EF, "ic_fluent_code_20_regular", "Choose code languages");
    public static readonly Icon VerticalScroll = Fluent("Vertical scroll", 0xE077, "ic_fluent_arrow_autofit_height_20_regular", "Choose vertical scrolling");
    public static readonly Icon HorizontalScroll = Fluent("Horizontal scroll", 0xF18D, "ic_fluent_arrow_swap_20_regular", "Choose horizontal scrolling");
    public static readonly Icon ReduceMotion = Fluent("Reduce motion", 0xF103, "ic_fluent_accessibility_20_regular", "Reduce motion");
    public static readonly Icon NewNoteHotkey = Fluent("New note hotkey", 0xF8BD, "ic_fluent_window_new_20_regular", "Open on a new note hotkey");
    public static readonly Icon OpenAt = Fluent("Open at", 0xEE77, "ic_fluent_window_location_target_20_regular", "Choose where the pad opens");
    public static readonly Icon FreshNote = Fluent("Fresh note", 0xF2DD, "ic_fluent_clock_20_regular", "Choose when a fresh note opens");
    public static readonly Icon KeepOnTopSetting = Fluent("Keep on top setting", 0xF601, "ic_fluent_pin_20_regular", "Keep the window on top");
    public static readonly Icon HideWhenClickAway = Fluent("Hide when I click away", 0xEBD0, "ic_fluent_subtract_20_regular", "Hide when I click away");
    public static readonly Icon StartWithWindows = Fluent("Start with Windows", 0xF60E, "ic_fluent_power_20_regular", "Start with Windows");
    public static readonly Icon RestoreDefaults = Fluent("Restore defaults", 0xF19F, "ic_fluent_arrow_reset_20_regular", "Restore default settings");
    public static readonly Icon SettingsChevron = Fluent("Settings chevron", 0xF2A2, "ic_fluent_chevron_down_16_regular", "Expand or collapse settings");
    public static readonly Icon RecoveredNotes = Fluent("Recovered notes", 0xF47E, "ic_fluent_history_20_regular", "Open recovered notes");
    public static readonly Icon AppData = Fluent("App data", 0xE542, "ic_fluent_document_settings_20_regular", "Open app data");
    public static readonly Icon OpenTrash = Fluent("Open trash", 0xEF12, "ic_fluent_recycle_20_regular", "Open trash");

    public static readonly Icon Info = Fluent("Info", 0xF4A3, "ic_fluent_info_20_regular", "Information message");
    public static readonly Icon Success = Fluent("Success", 0xF298, "ic_fluent_checkmark_circle_20_regular", "Success message");
    public static readonly Icon Warning = Fluent("Warning", 0xF869, "ic_fluent_warning_20_regular", "Warning message");
    public static readonly Icon ErrorCircle = Fluent("Error", 0xF3F1, "ic_fluent_error_circle_20_regular", "Error message");

    public static IReadOnlyList<Icon> All { get; } =
    [
        Delete, NewNote, Back, Forward, Search, Split, KeepOnTop, KeepOnTopFilled, Settings, Hide, List, Grid, Slots, Stack, Close,
        Undo, Redo, SelectAll, Cut, Copy, Paste, ThemeTab, Accent, UiTab, Background, EditorTab, FeelTab, System,
        TaskbarIcon, Keyboard, StorageTab, NotesFolder, About, SettingsSearch, LightMode, DarkMode, CaretGlide,
        SidePane, Tint, Font, FontSize, LineSpacing, PaperTone, Backing, Answers, CleanMarkdown, Folding, ShortLinks,
        CodeLanguages, VerticalScroll, HorizontalScroll, ReduceMotion, NewNoteHotkey, OpenAt, FreshNote,
        KeepOnTopSetting, HideWhenClickAway, StartWithWindows, RestoreDefaults, SettingsChevron, RecoveredNotes, AppData,
        OpenTrash, FieldSearch, FieldDismiss, Info, Success, Warning, ErrorCircle
    ];

    /// <summary>Returns the font family declared by an icon.</summary>
    public static FontFamily FontFamily(IconFont font) => font switch
    {
        IconFont.Fluent => FluentFamily,
        IconFont.FluentFilled => FluentFilledFamily,
        _ => throw new ArgumentOutOfRangeException(nameof(font))
    };

    private static Icon FluentFilled(string name, int code, string glyphName, string meaning) =>
        new(name, IconFont.FluentFilled, code, glyphName, meaning);

    private static Icon Fluent(string name, int code, string glyphName, string meaning) =>
        new(name, IconFont.Fluent, code, glyphName, meaning);
}
