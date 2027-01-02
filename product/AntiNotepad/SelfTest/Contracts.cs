// Regression promises and their focused selftest or manual checks.
namespace AntiNotepad;

internal static partial class SelfTest
{
    private sealed record ContractResult(bool Passed, string Detail);

    private sealed record ContractRow(
        string Id,
        string Promise,
        string Incident,
        Func<ContractResult>? Check,
        string? Manual);

    private delegate bool ExistingCheck(out string report);

    private static void ContractsChecks(List<string> failures)
    {
        var saveAndLog = Memoize(() => RunExistingCheck(BackgroundSaveAndLogChecks, "background save and log: "));
        var saveDelayUi = Memoize(() => RunExistingCheck(SaveDelayChecks, "save delay UI: "));
        var savedLabelClock = Memoize(() => RunExistingCheck(SavedLabelChecks, "saved label clock: "));
        var barInteraction = Memoize(() => RunExistingCheck(PinRingChecks, "bar interaction: "));
        var searchDeleteSafety = Memoize(() => RunExistingCheck(SearchDeleteSafetyChecks, "search delete safety: "));
        var slotClearUndoSafety = Memoize(() => RunExistingCheck(SlotClearUndoSafetyChecks, "slot clear undo safety: "));
        var saveFailureEnter = Memoize(() => RunExistingCheck(SaveFailureEnterChecks, "save failure Enter: "));
        var searchDeleteToast = Memoize(() => RunExistingCheck(SearchDeleteToastChecks, "search delete toast: "));
        var controlsButtons = Memoize(() => RunExistingCheck(ControlsButtonChecks, "button controls: "));
        var controlsTooltips = Memoize(() => RunExistingCheck(ControlsTooltipChecks, "tooltip controls: "));
        var controlsToggles = Memoize(() => RunExistingCheck(ControlsToggleChecks, "toggle controls: "));
        var controlsInputs = Memoize(() => RunExistingCheck(ControlsInputChecks, "input controls: "));
        var controlsDialogs = Memoize(() => RunExistingCheck(ControlsDialogsChecks, "dialog controls: "));
        var controlsStatus = Memoize(() => RunExistingCheck(ControlsStatusChecks, "status controls: "));
        var controlsLists = Memoize(() => RunExistingCheck(ControlsListsChecks, "list controls: "));
        var controlsSettings = Memoize(() => RunExistingCheck(ControlsSettingsChecks, "settings controls: "));
        var controlsSettingsWindow = Memoize(() => RunExistingCheck(ControlsSettingsWindowChecks, "settings window library: "));
        var settingsPictureMorph = Memoize(() => RunExistingCheck(SettingsPictureMorphChecks, "settings picture choices: "));
        var controlsMenus = Memoize(() => RunExistingCheck(ControlsMenusChecks, "menu controls: "));
        var controlsListsAndMenus = Memoize(() =>
        {
            var lists = controlsLists();
            var menus = controlsMenus();
            return new ContractResult(lists.Passed && menus.Passed, lists.Detail + "; " + menus.Detail);
        });
        ContractRow[] rows =
        [
            new("dev-bare-start-refused", "Developer startup refuses missing data before side effects.", "A48-dev-exe-bare-launch",
                () => RunExistingCheck(DeveloperStartupChecks, "startup guard: "), null),
            new("developer-cannot-reach-production-notes", "Developer paths are checked against Production.", "A48-dev-exe-bare-launch",
                () => RunExistingCheck(ProductionGuardChecks, "path guard: "), null),
            new("unmarked-build-is-developer", "Only the production mark selects Production.", "A48-dev-exe-bare-launch",
                () => new ContractResult(AppInfo.IsDeveloperChannel(null) && AppInfo.IsDeveloperChannel("unknown")
                    && !AppInfo.IsDeveloperChannel("production"), "Build channel defaults to Developer."), null),
            new("upgrade-v072", "Version 0.7.2 notes and settings load unchanged.", "A45-release-e2e", () => RunExistingCheck(UpgradeChecks, "upgrade: "), null),
            new("upgrade-v080", "Version 0.8.0 notes and settings survive load and save.", "A46d-old-notes-check", () => RunExistingCheck(UpgradeV080Checks, "upgrade: "), null),
            new("dispatcher-after-setup", "The UI dispatcher is accessed after platform setup and UI exceptions are logged.",
                "A40j-hover-exit-fade", () => RunExistingCheck(DispatcherAfterSetupChecks, "startup: "),
                "Dev copy: hover off a pad bar button and a Settings row; the wash fades out smoothly, side by side with lab out101."),
            new("hover-exit-fade", "Button, list and menu hover washes fade over the shared duration.",
                "A40j-hover-exit-fade", () => RunExistingCheck(HoverExitFadeChecks, "hover exit: "),
                "Dev copy: list, menu and Settings rows fade out over 83 ms, no snap."),
            new(
                "retired-ui-helper",
                "The retired UI helper file and its type references stay absent from product source.",
                "A40h-retire-kit",
                () => RunExistingCheck(RetiredKitChecks, "retired UI helper: "),
                null),
            new(
                "shared-button-recipe",
                "Plain, Outlined, Filled and Tonal buttons share the locked state steps, 83 ms wash and checked text contrast.",
                "A40c-button-tip",
                controlsButtons,
                "Dev copy: compare the button state grid in light and dark palettes; confirm pin-on uses a Tonal backwash."),
            new(
                "shared-tooltip-card",
                "Every tooltip uses the shared stock-popup card, 450 ms delay, disabled-anchor support and keyboard focus behavior.",
                "A40c-button-tip",
                controlsTooltips,
                "Dev copy: inspect all tooltip sites and confirm Tab opens a tip, blur and Esc close it."),
            new(
                "contrast-approved-roles",
                "Primary text, field borders, toast text, failure details and state marks meet their contrast minimums across palettes and accents.",
                "A35f-contrast",
                () => RunExistingCheck(ContrastChecks, "contrast: "),
                "Dev copy: check toast action, fields, toggle and pager states in light and dark palettes."),
            new(
                "recovered-folder-ensure",
                "Recovery storage is created idempotently only under an existing notes folder.",
                "A27-recovered-folder-always-open",
                () => RunExistingCheck(NotesLocationChecks, "notes location: "),
                "Dev copy: Settings Storage shows Open beside Empty and opens the recovered folder."),
            new(
                "installed-instance-id-stable",
                "The installed instance remains AntiNotepad even when ANTINOTEPAD_SLOT is set without custom dev data.",
                "T17-multi-dev-instances",
                () => RunExistingCheck(InstalledInstanceIdentityChecks, "installed instance identity: "),
                null),
            new(
                "dev-no-slot-keeps-legacy-id",
                "Custom data without a valid slot keeps the existing AntiNotepad-dev instance identity.",
                "T17-multi-dev-instances",
                () => RunExistingCheck(LegacyDevInstanceIdentityChecks, "legacy dev instance identity: "),
                null),
            new(
                "dev-slot-icon-matches-badge",
                "Every frame of each dev slot's tray and window icon shows that slot's badge color.",
                "A44-dev-copy-identity",
                () => RunExistingCheck(DevSlotIconColorChecks, "dev slot icon color: "),
                "Dev copies: each tray icon is the same color as its in-app badge."),
            new(
                "dev-tray-text-names-copy",
                "A dev slot's tray tooltip and menu name the copy (dev, or branch and build time) first and stay within 127 characters; other copies keep their text.",
                "A44-dev-copy-identity",
                () => RunExistingCheck(DevTrayTextChecks, "dev tray text: "),
                "Dev copies: hover the tray icon; the main checkout reads AntiNotepad - dev, a worktree reads its branch and build time."),
            new(
                "paste-list-structure",
                "Structured HTML lists upgrade plain clipboard text without changing already structured text.",
                "A23-paste-keep-structure",
                () => RunExistingCheck(PasteChecks, "paste: "),
                "Dev copy: paste three-level browser and AI lists, markdown, plain text and editor code; check one Undo and paste in checklist and numbered notes."),
            new(
                "hotkey-recorder-escape-routing",
                "Settings defers Escape only for event sources inside an active hotkey recorder; idle and outside sources keep the existing Settings command.",
                "A10-hotkey-recorder",
                () => RunExistingCheck(HotkeyRecorderEscapeChecks, "hotkey recorder Escape: "),
                "Dev copy: Esc cancels recording without clearing search or closing Settings; Ctrl+Esc records; outside recording Esc clears search, then closes Settings."),
            new(
                "hotkey-recorder-round-trip",
                "Every supported main key recorded with Ctrl, Alt or Shift round-trips through the hotkey parser; Windows-key combinations, modifier-only and unsupported keys record nothing, and unmodified Esc and Enter are commands.",
                "A10-hotkey-recorder",
                () => RunExistingCheck(HotkeyRecorderChecks, "hotkey recorder: "),
                "Dev copy: both rows capture, retain on release, Save, Cancel, focus-loss cancel, unsupported-key hint, refusal and optional Clear in light and dark."),
            new(
                "sliding-overlay-top-band",
                "Sliding bar modes reserve the top band above overlays and keep it a window-drag surface.",
                "A5-search-bar-overlap",
                () => RunExistingCheck(SlidingOverlayTopBandChecks, "sliding overlay top band: "),
                "Dev copy: Search and Help clear the bar in all modes and scales; drag the band with the bar hidden; save-prompt outside clicks still dismiss."),
            new(
                "dev-badge-build-stamp",
                "A dev build stamped with a branch and build time shows them in the badge (short form, full form on hover and in the tooltip); without the stamp it shows plain dev; release builds carry no stamp.",
                "A45-dev-build-badge",
                () => RunExistingCheck(DevBadgeBuildStampChecks, "dev badge build stamp: "),
                "Dev copy: short badge expands on hover; tooltip shows full branch and timestamp; release has no badge."),
            new(
                "store-unavailable-save-noop",
                "An unavailable store's QueueSave, Save, and Flush succeed as no-ops, set LastError, and write nothing.",
                "A30",
                saveAndLog,
                null),
            new(
                "store-folder-returns",
                "A missing folder that returns is saved to again without the store becoming unavailable.",
                "A30",
                saveAndLog,
                null),
            new(
                "startup-unavailable-store",
                "Startup with a missing notes folder does not throw and keeps a valid selection.",
                "A43b",
                () => RunExistingCheck(UnavailableStoreStartupChecks, "unavailable store startup: "),
                null),
            new(
                "fence-cache-bounds",
                "A fence cache hit requires matching body bounds as well as the document version.",
                "A28",
                () => RunExistingCheck(FenceCacheChecks, "A28-fence-cache: "),
                null),
            new(
                "settings-changed-notifies",
                "Changing a setting raises the Settings.Changed event for its consumers.",
                "A40",
                () => RunExistingCheck(SettingsChangedChecks, "settings Changed: "),
                null),
            new(
                "save-delay-settings-persist",
                "Fresh and invalid settings use 400 ms; all four delays survive a store restart; saved labels come from durable body times and stale or failed writes keep the prior time.",
                "A21-save-delay-setting",
                () => RunExistingCheck(SaveDelayStorageChecks, "save delay storage: "),
                null),
            SaveRetryContractRow(),
            new(
                "save-delay-state-machine",
                "The 400 ms default keeps its trailing-edge debounce; longer delays wait for a one-second idle gate, enforce per-note safety deadlines, and retry on a steady clock.",
                "A21-save-delay-setting-r3",
                () => RunExistingCheck(SaveTimingChecks, "save timing state: "),
                null),
            new(
                "saved-label-age-and-clock",
                "The saved label distinguishes never-saved notes, uses the requested age table and never goes negative; its clock aligns to saved-time seconds and runs whenever the pad is visible and not minimized, independent of bar visibility.",
                "A21-save-delay-setting-r3",
                savedLabelClock,
                null),
            new(
                "saved-label-future-clock-cadence",
                "A future durable timestamp refreshes the just-now label every second so a backward clock change cannot suspend the label clock.",
                "A21-save-delay-setting-r5",
                savedLabelClock,
                null),
            new(
                "notes-move-renames-old-folder",
                "Moving notes from a non-app-home folder renames the old folder even with trailing separators; if retention fails, the move succeeds and reports that the old path remains.",
                "A52-move-old-folder-rename-warning",
                () => RunExistingCheck(NotesMoveRenameChecks, "notes move old-folder rename: "),
                null),
            new(
                "window-style-bits",
                "The pad window's style flags are unchanged.",
                "A32/A34",
                null,
                "pad keeps rounded corners and shadow in all three bar styles"),
            new(
                "split-divider-above-pager",
                "The split divider ends just above the pager strip whether or not the pill shows, and the pager layers above it.",
                "A53-split-divider-height",
                () => RunExistingCheck(SplitDividerFullHeightChecks, "split divider full height: "),
                null),
            new(
                "split-pane-clipping",
                "In split view each pane is clipped at its own column edge by a stationary host; the right host hides in single view.",
                "A55-split-view-clip",
                () => RunExistingCheck(SplitPaneClippingChecks, "split pane clipping: "),
                "Dev copy: repeat sideways swipes toward the divider; no text, caret, selection, or decoration pixels cross it."),
            new(
                "shortened-link-opens",
                "Any URL opens on Ctrl+left-click once; plain text shows Hand only with Control, shortened glyphs always show Hand, and a plain click places the caret.",
                "A54-link-hover-click",
                () => RunExistingCheck(ShortenedLinkChecks, "shortened link: "),
                "In the dev copy, test short, shortened, caret-line and Shorten links off URLs: Ctrl+left opens once, plain click places the caret; plain text shows Hand only with Control, shortened glyphs always show Hand. Check wrapped/scrolled links and unchanged checkboxes/result chips."),
            new(
                "save-delay-empty-first-write",
                "Clearing a new note during its first queued or stale body write keeps the empty revision dirty until it reaches disk.",
                "A21-save-delay-setting-r5",
                saveDelayUi,
                null),
            new(
                "save-delay-split-active-switch",
                "Switching active notes by Ctrl+slot or pane focus saves the departing split note immediately.",
                "A21-save-delay-setting-r5",
                saveDelayUi,
                null),
            new(
                "save-delay-timer-and-boundaries",
                "Per-note deadlines save all dirty notes without exceeding their delay; pending settings changes save immediately; save completion changes only label text; note transitions, hide, minimize and quit save immediately.",
                "A21-save-delay-setting-r3",
                saveDelayUi,
                "Dev copy: new blank note, type at 5 s, nonstop typing, split notes, switch/hide/minimize, then check that a save leaves both bars still. Keep sign-out and Windows shutdown as the open A30 live check."),
            new(
                "wrap-indent-text-column",
                "Wrapped continuation lines begin at the measured first text column for list markers and indented text; unindented text, document contents, caret, selection, and hit-testing stay aligned.",
                "A22-wrap-hanging-indent",
                () => RunExistingCheck(WrapIndentChecks, "wrap indent: "),
                "Dev copy: check nested levels 1–3, top-level bullets, numbered items, checkboxes, plain indented and unindented lines at several widths and fonts; confirm the supplied example, caret movement, selection, and click-to-caret behavior."),
            new(
                "wrapped-result-chip-text-end",
                "Result chips use the indented visual end of a wrapped line.",
                "A22-wrap-hanging-indent-r2",
                () => RunExistingCheck(WrapIndentChecks, "wrap indent: "),
                "Dev copy: check result chips on wrapped indented lines do not overlap text."),
            new(
                "avaloniaedit-fork-documented",
                "PATCHES.md lists every AntiNotepad patch A22 source marker and the pinned AvaloniaEdit version; the app references the vendored project.",
                "A22-wrap-hanging-indent",
                () => RunExistingCheck(AvaloniaEditForkChecks, "AvaloniaEdit fork: "),
                null),
            new(
                "list-default-kind",
                "The list keyword follows ListDefault; todo always creates checkboxes.",
                "A31-list-default-type",
                () => RunExistingCheck(ListEditingChecks, "list defaults: "),
                "Dev copy: change New list lines, try list and each direct keyword, and check the popup default text."),
            new(
                "list-tab-text-start",
                "Tab changes list level only at text start; Ctrl+[ / Ctrl+] changes list levels from anywhere, including selected list lines.",
                "A26-tab-at-text-start",
                () => RunExistingCheck(ListEditingChecks, "list Tab: "),
                "Dev copy: check Tab at the marker, text start and mid-text; Shift+Tab, Ctrl+Tab and Ctrl+[ / Ctrl+] on bullets, checkboxes, numbers and selected lines."),
            new(
                "checkbox-indent-preserved",
                "Checkbox toggles and Tab/Shift+Tab indentation apply the same text edit and one Undo restores it; checkbox regex groups remain stable.",
                "A42c-checkbox-indent",
                () => RunExistingCheck(CheckboxIndentChecks, "checkbox indent: "),
                "Dev copy: click [ ]task, [X] task, - [ ] task and - task; confirm text, checkbox, strikethrough and one-step Undo. Click a box away from the caret and confirm caret/selection stay put. Ctrl+Enter has no default action; assign it to Checkbox or timer in Settings to check that binding, then clear it. Tab/Shift+Tab a bullet, checkbox and nested numbered list; confirm two-space steps, fresh nested numbering at 1, 9 -> 10, and one Undo for indent plus renumber. Tab on plain or selected text still uses the editor behavior."),
            new(
                "note-switch-settles",
                "A note switch never leaves its pane or content transformed or faded once settled; interrupting a departure does not lose or repeat navigation.",
                "A6-note-switch-instant-swap",
                () => RunExistingCheck(NoteSwitchChecks, "note switch: "),
                "Touchpad and Shift+wheel both ways, fast repeats, split slots, stack return and Settings preview; verify departure, arrival, clipping and final opacity. Offline checks cover no-frame completion, seeded departure interruption and handle cleanup; displayed frames and captured pixels require hand testing."),
            new(
                "horizontal-edge-pull-no-jump",
                "A horizontal edge pull never jumps in one frame; projected touchpad releases commit only when the projection reaches half a page.",
                "A20-overscroll-speed",
                () => RunExistingCheck(HorizontalScrollFeelChecks, "horizontal scroll feel: "),
                "Dev copy: at the first and last notes, pull with touchpad and wheel; the edge pull glides in, holds, and springs home without a snap."),
            new(
                "list-commands-preserved",
                "Enter continuation and Tab/Shift+Tab renumber preserve the same text and one Undo step; caret position and scrolling remain a dev-copy check.",
                "A42d-list-commands",
                () => RunExistingCheck(ListCommandsChecks, "list commands: "),
                "Dev copy: Enter at the end and in the middle of - ab, 9. ab, 9) ab and [x] ab; confirm the same markers, trailing text movement and caret after the new marker. Enter on an empty nested item outdents; Enter on an empty root item exits the list. Tab/Shift+Tab a numbered list across 9 -> 10 and confirm one Ctrl+Z per Enter or Tab. Check Shift+Enter, Enter with a selection and completion open, caret visibility at the bottom of a long note, and typing in a long list. In a timer note, Enter after the 10s test still starts the timer; Ctrl+Enter is unassigned by default."),
            new(
                "convert-list-undo-blanks",
                "Convert to list skips blank lines and is one undo step.",
                "A32-selection-convert-menu",
                () => RunExistingCheck(ListCommandsChecks, "convert to list: "),
                "Dev copy: select mixed lines with a blank, convert to each list kind and undo once; check submenu pointer and keyboard navigation."),
            // Keep these final: both checks initialize shared Avalonia state and construct a PadWindow.
            new("selftest-cleanup-drains-saves", "Self-test cleanup completes queued saves before removing the folder.", "A52-selftest-icon-fade-lock", () => RunExistingCheck(SelfTestCleanupChecks, "self-test cleanup: "), null),
            new("icon-disabled-fade", "Icon buttons settle at the disabled opacity and restore full opacity.",
                "A34-pill-bar-per-mode-r10", barInteraction, "Dev copy: enabled state fades in both directions."),
            new("chrome-pointer-hold", "Docked fading chrome stays visible under the bar or top row, including after swap.",
                "A34-pill-bar-per-mode-r10", barInteraction, "Dev copy: click swap while hovering and move away."),
            new("slot-navigation-cycle", "Navigation cycles slots, wraps and skips the other pane; stack and swap remain available.",
                "A34-pill-bar-per-mode-r10", barInteraction, "Dev copy: wheel, swipe and shortcuts cycle slots."),
            new("stack-bar-lazy-slot-titles", "Stack bar snapshots and rebuilds do not resolve slot titles; slot tooltips show titles for filled slots.",
                "A34-pill-bar-per-mode-r12", () => RunExistingCheck(BarChecks, "bar: "), null),
            new(
                "pinned-accent-ring",
                "Pinned window shows the accent ring with the window border geometry; pin changes leave chrome visibility unchanged.",
                "A9-pinned-accent-ring",
                () => RunExistingCheck(PinRingChecks, "pinned accent ring: "),
                "Dev copy: with Fade chrome on, pin button and Ctrl+T leave toolbar and pager visible while the ring fades; typing still fades the bars. Check both themes, custom accents, split view, rapid toggles, Reduce motion, dragging, resizing and top-bar clicks."),
            new("pad-corner-gap", "Pad top and bottom corner controls keep equal window-edge gaps and neighbor spacing derived from ButtonTokens.Box.", "A40f-settings-kit-r5", () => RunExistingCheck(PinRingChecks, "pad corner gaps: "), "Dev copy: compare top and bottom corner gaps at both chrome sizes."),
            new("pinned-border-geometry", "The pinned accent border shares the window border thickness, corner radius, inset and clipping.", "A40f-settings-kit-r5", () => RunExistingCheck(PinRingChecks, "pinned border geometry: "), "Dev copy: pin and unpin while resizing; the accent trace remains on the window border."),
            new(
                "shortcut-map",
                "One key resolves to one action per scope; defaults avoid text editing, Windows and development-slot keys, Help toggles through its active shortcut, and the checkbox/timer action stays bindable without a default.",
                "A29-shortcut-map",
                () => RunExistingCheck(ShortcutMapChecks, "shortcut map: "),
                "Dev copy: record, clear, reset one row, reset all, restart, take a conflicting key, and confirm F1 opens, closes and reopens Help with current bindings. Confirm Ctrl+Enter is unassigned by default and Checkbox or timer can be bound in Settings."),
            new("settings-labels-reset-search", "Dropdown names track their choices; shortcut resets can be undone; matched expanders show their rows; swap labels follow split view.",
                "A35g-labels-tooltips", () => RunExistingCheck(LabelsAndSettingsChecks, "labels and Settings: "),
                "Dev copy: check swap, dropdown names, Reset all Undo, and search for vertical."),
            new("targets-keyboard", "Settings targets, stable slot pitch, keyboard choices and the shared focus adorner are present.",
                "A35e-targets-keyboard", () => RunExistingCheck(TargetKeyboardChecks, "targets and keyboard: "),
                "Dev copy: Tab and pointer through controls, check focus rings and 320 px pager fit."),
            new("recorder-backspace", "Backspace clears optional shortcuts and preserves required ones.",
                "A35e-targets-keyboard", () => RunExistingCheck(HotkeyRecorderEscapeChecks, "recorder commands: "), null),
            new("menu-order", "Menu action specs keep Delete, Cut, Copy, Paste; the hero row puts Delete fourth after Cut, Copy, Paste.",
                "A40e-lists-menus", () => RunExistingCheck(ShortcutMapChecks, "shortcuts and menu: "), "Dev copy: verify the Cut, Copy, Paste, Delete hero cells and the matching menu commands."),
            new("settings-focus-restore", "Settings rebuilds restore rail focus and page focus by name or position, using the first control only when nothing was focused.",
                "A35e-targets-keyboard", () => RunExistingCheck(ShortcutMapChecks, "focus selection: "), "Dev copy: switch pages, clear search from the rail, change palette and reset shortcuts with the keyboard."),
            new("bar-reveal-cancel", "Bar mode changes cancel outstanding reveal and floating pager fades before resetting handles.",
                "A35e-targets-keyboard", () => RunExistingCheck(LabelsAndSettingsChecks, "reveal cancellation: "), "Dev copy: change bar modes during reveal and check the edge handles."),
            new("float-bar-groups-shadow", "Floating bar separators follow visible groups and popup padding leaves room for the pill shadow.",
                "A35e-targets-keyboard", () => RunExistingCheck(BarChecks, "bar: "), "Dev copy: check spacing, shadow and pointer pass-through in both views."),
            new("float-bar-ui-spacing", "Float bar actions and pager use shared icon buttons, 20 px glyphs, token-sized hit boxes, equal item gaps and equal pill padding.", "A40f-settings-kit-r5", () => RunExistingCheck(BarChecks, "Float bar UI: "), "Dev copy: hover, press, disable, tab through and compare each gap in Float Below."),
            new("pager-view-morph", "Switching stack and slots morphs the centered pill width with outgoing and incoming controls fading; Reduce motion settles instantly in Float and Docked.", "A40f-settings-kit-r5", () => RunExistingCheck(BarChecks, "pager morph: "), "Dev copy: switch both directions in Docked and Float, then repeat with Reduce motion."),
            IconRegistryContractRow(),
            new("timing-tokens-single-source", "Tooltip and toast timing values live only in TimingTokens, and the hover wash stays 83 ms.",
                "A40b-timing-tokens", () => RunExistingCheck(BarChecks, "bar: "), null),
            new(
                "search-delete-undo",
                "Delete edits the search query; Ctrl+Delete removes forever only at query end, Undo restores original trash positions, and saved text survives both saves and reload.",
                "A35a-data-safety",
                searchDeleteSafety,
                "Dev copy: in Trash, type abc, place the caret mid-query and press Delete and Ctrl+Delete; confirm Trash is unchanged. Move to the end, press Ctrl+Delete, then Undo; confirm the note returns in its original order."),
            new(
                "slot-clear-undo-withdrawal",
                "A cleared slot can be restored until it is edited; its withdrawn toast button cannot run during normal motion or overwrite later text.",
                "A35a-data-safety",
                slotClearUndoSafety,
                "Dev copy: clear a slot and Undo before editing; repeat, type new text, then confirm the toast is gone and the new text remains."),
            new(
                "save-failure-enter-focus",
                "Enter runs the focused save-failure button, and a repeated prompt refreshes the Quit action.",
                "A35a-data-safety",
                saveFailureEnter,
                null),
            new(
                "search-delete-toast-count",
                "Search deletion counts only notes moved to trash and says when slot results were skipped.",
                "A35a-data-safety",
                searchDeleteToast,
                "Dev copy: select only a slot and press Ctrl+Delete; confirm the editor hint. Select two notes and one slot; confirm the note count and skipped-slot count."),
            new("switch-slide-interruption", "Hover feedback cannot cancel a switch value slide.", "A40d-toggles-inputs", controlsToggles, "Click a switch then move away immediately; the knob reaches its endpoint."),
            new("segment-slide-destination", "Layout updates do not restart an unchanged segment slide destination.", "A40d-toggles-inputs", controlsToggles, "Change segments repeatedly and confirm the indicator settles."),
            new("segment-rebuild-arrow-focus", "Arrow navigation focuses the new option before Settings rebuilds its rows.", "A40d-toggles-inputs", controlsToggles, "Use Right twice on a row whose options rebuild dependent rows; focus and selection advance twice."),
            new("slider-tick-extent", "Sliders reserve layout space for their tick labels.", "A40d-toggles-inputs", controlsInputs, null),
            new("numeric-format-round-trip", "Grouped and fractional numeric edits commit without corrupting the value; nonfinite edits revert.", "A40d-toggles-inputs", controlsInputs, null),
            new("segment-stable-width", "Segments reserve semibold width so selection never shifts the group.", "A40d-toggles-inputs", controlsToggles, "Compare long and short labels beside the lab."),
            new("shared-control-hover", "Selection and field hover washes use the single 83 ms duration.", "A40d-toggles-inputs", controlsInputs, null),
            new("field-bottom-focus", "Text and number focus use a 2 px bottom accent line.", "A40d-toggles-inputs", controlsInputs, "Tab and click both fields in the dev preview."),
            new("control-disabled-opacity", "Disabled controls fade as a whole to .5 over 160 ms.", "A40d-toggles-inputs", controlsToggles, "Disable parent groups and compare the lab."),
            new("control-lab-colors", "Library controls use the lab's raw colors unless ControlContrast.Strict is on; the selected label never changes color when pressed.", "A40d-toggles-inputs", controlsToggles, "Compare a Paper and an Ink pad with the lab; press a selected segment."),
            new("experimental-defaults", "Experimental settings (control colors, chrome button size) default to lab and 32 px when absent.", "A40d-toggles-inputs", controlsToggles, null),
            new("experimental-persist", "Control colors and chrome button size save and load.", "A40d-toggles-inputs", controlsToggles, null),
            new("experimental-live", "Changing an experimental setting sets ControlContrast.Strict and the chrome button box at once.", "A40d-toggles-inputs", controlsToggles, "Open Settings, Experimental; switch both rows and watch the pad's top buttons."),
            new("settings-kit-structure", "Cards have hairlines, expanders animate open and are instant under Reduce motion, sidebar bar follows the selected row, page change rises 6 px in 167 ms, Settings pieces follow the chrome size.",
                "A40f-settings-kit", controlsSettings, "Open Settings, open an expander, click sidebar rows."),
            new("settings-row-morph-motion", "Stable rows keep their opacity and position; changed descriptions cross-fade, while added or removed rows and their card heights move smoothly. Tile selection colors fade without changing size; Reduce motion settles immediately.",
                "A40f-settings-kit-r2", controlsSettings, "Dev copy: select Blank then Dotted; change Pattern weight and watch Writing aids move; shrink back and repeat with Reduce motion."),
            new("settings-persistent-row-morph", "Across same-page rebuilds, stable rows keep their position and opacity, changed text cross-fades, and added or removed rows morph their height.",
                "A40f-settings-kit-r4", settingsPictureMorph, "Dev copy: switch Background between Acrylic and Solid; check the row stays put while Tint and the card height morph."),
            new("settings-picture-choice-morph", "Caret, background, Open at, palette-chip and accent-dot choices carry selection through SettingsWindow rebuilds and fade their rings and labels; the Background row persists as Tint appears and disappears.",
                "A40f-settings-kit-r3", settingsPictureMorph, "Dev copy: change Caret, Background, Open at, both palette chips and Accent; watch selection fades and the Background card resize."),
            new("settings-look-crossfade", "Palette, accent, material and chrome-size restyles fade the old Settings frame over the new look; Reduce motion and first show skip the overlay.",
                "A40f-settings-kit-r4", settingsPictureMorph, "Dev copy: change accent, palette and material; repeat with Reduce motion enabled."),
            new("swap-view-toggle", "The swap button is off for the note stack and toggles on for slotted notes, with one Slots glyph and matching destination names.",
                "A40f-settings-kit-r4", barInteraction, "Dev copy: switch between the stack and a slotted note; check the accent state, tooltip and accessible name."),
            new("settings-expander-motion", "The expander body animates open and is instant under Reduce motion.", "A40f-settings-kit", controlsSettings, "Check open and close animation in a dev copy."),
            new("pad-paste-pipeline", "Clipboard reads preserve paste ordering and stale selection checks.", "A39d-padview-split", () => RunExistingCheck(PadPasteChecks, "pad paste: "), null),
            new("document-cache", "Window-owned documents retain undo history and evict safely.", "A39d-padview-split", () => RunExistingCheck(DocumentCacheChecks, "document cache: "), null),
            new("pad-boundaries", "Pad jobs have separate homes.", "A39d-padview-split", () => RunExistingCheck(PadBoundariesChecks, "pad boundaries: "), null),
            new("pad-folding", "Fold selection and note switching preserve folding state.", "A39d-padview-split", () => RunExistingCheck(PadFoldingChecks, "pad folding: "), null),
            new("pad-link-edges", "URL hit boundaries remain exclusive.", "A39d-padview-split", () => RunExistingCheck(PadLinksChecks, "pad links: "), null),
            new("pad-analysis-boundary", "Long-note analysis preserves the scheduling boundary and bind reset.", "A39d-padview-split", () => RunExistingCheck(PadAnalysisChecks, "pad analysis: "), null),
            new("pad-menu-description", "Pad context menus reflect selection and undo state.", "A39d-padview-split", () => RunExistingCheck(PadMenusChecks, "pad menus: "), null),
            new("pad-key-routing", "Pad list and plain keys preserve their decisions.", "A39d-padview-split", () => RunExistingCheck(PadKeysChecks, "pad keys: "), null),
            new("pad-load-hints", "Pad hints reflect the note and load errors.", "A39d-padview-split", () => RunExistingCheck(PadPartsChecks, "pad parts: "), null),
            new("settings-section-order", "Settings shows its nine sections in order with matching headings.", "A39c-settings-split", () => RunExistingCheck(SettingsPagesChecks, "settings pages: "), null),
            new("shortcut-bindings-decisions", "Shortcut binding decisions and reset snapshots remain independent of UI.", "A39c-settings-split", () => RunExistingCheck(ShortcutBindingsChecks, "shortcut bindings: "), null),
            new("settings-shortcut-decisions", "Settings saves, refuses and resets shortcut bindings.", "A39c-settings-split", () => RunExistingCheck(SettingsShortcutChecks, "settings shortcuts: "), null),
            new("notes-folder-decisions", "Notes folder decisions preserve state and save before moving.", "A39c-settings-split", () => RunExistingCheck(NotesFolderWorkflowChecks, "notes folder: "), null),
            new("settings-notes-workflow", "Settings saves before moving notes and selects unavailable locations for next start.", "A39c-settings-split", () => RunExistingCheck(SettingsNotesWorkflowChecks, "settings notes: "), null),
            new("settings-sidebar-navigation", "The sidebar bar follows the selected row and Up/Down move focus.", "A40f-settings-kit", controlsSettings, "Use Up and Down and observe focus and the selection bar in a dev copy."),
            new("settings-page-motion", "Page changes rise 6 px in 167 ms; Reduce motion snaps the rise.", "A40f-settings-kit", controlsSettings, "Observe the page transition in a dev copy."),
            new("settings-fluent-icons", "Pad and Settings icons use Fluent; the filled pin uses the Filled font.", "A40f-settings-kit", () => RunExistingCheck(IconRegistrySelfTest, "icon registry: "), null),
            new("settings-chrome-box", "Settings close and text buttons and rows follow ButtonTokens.Box at 32 and 40.", "A40f-settings-kit", controlsSettingsWindow, "Check both chrome sizes in a dev copy."),
            new("settings-corner-gap", "Settings close and search retain the derived vertical corner gap at both chrome sizes.", "A40f-settings-kit-r5", controlsSettingsWindow, "Dev copy: compare the close and search vertical insets at both chrome sizes."),
            new("visual-rail", "Rendered sidebar rows preserve spacing, hit area, exit fades and rest, selected and hover colors; fade alpha is checked at clock-driven times and failures report samples and pointer state.", "T30-headless-visual-selftest", () => RunExistingCheck(VisualRailChecks, "visual rail: "), "none: checks only"),
            new("visual-readback", "Rendered pixels can be read back accurately.", "T30-headless-visual-selftest", () => RunExistingCheck(VisualReadbackChecks, "visual readback: "), "none: checks only"),
            new("settings-rail-edges", "The search face, sidebar item face and Control preview button share both rail edges at both chrome sizes.", "A40k-settings-rail-align", () => RunExistingCheck(SettingsRailEdgesChecks, "settings rail edges: "), "Dev copy: Settings at 32 px chrome; search box, sidebar items and Control preview button share both edges."),
            new("settings-control-sources", "Controls use shared button constructors and Settings and Navigation use palette color helpers.", "A40f-settings-kit", () => RunExistingCheck(ControlsSourceChecks, "control sources: "), null),
            new("settings-window-library", "Every Settings section builds library cards and expanders; search keeps nested rows and expander children; text buttons use UiButton.",
                "A40f-settings-kit-b3", controlsSettingsWindow, null),
            new(
                "choice-selected-row-hover",
                "A selected dropdown row keeps its accent tint under the pointer wash.",
                "A40e-lists-menus",
                controlsLists,
                "Dev copy: open each Settings dropdown and hover the selected option; both tint and wash stay visible."),
            new(
                "list-menu-hover-timing",
                "List and menu row washes and choice face press feedback fade over 83 ms.",
                "A40e-lists-menus",
                () => { var rows = controlsListsAndMenus(); var choice = RunExistingCheck(ChoicePressFadeChecks, "choice press fade: "); return new ContractResult(rows.Passed && choice.Passed, rows.Detail + "; " + choice.Detail); },
                "Dev copy: compare the 83 ms dropdown and menu row fades and press the choice face."),
            new(
                "stock-menu-keyboard",
                "The native flyout keeps Up, Down, Left, Right, and Escape menu navigation.",
                "A40e-lists-menus",
                controlsListsAndMenus,
                "Dev copy: move through menu rows with Up/Down, open and close the submenu with Right/Left, then close with Esc."),
            new(
                "lists-disabled-opacity",
                "Disabled choice fields and menu hero cells fade as a whole to .5 over 160 ms.",
                "A40e-lists-menus",
                controlsListsAndMenus,
                "Dev copy: compare disabled controls in the preview and confirm every hero cell's full face fades together."),
            new("progress-keeps-motion-reduced", "Progress motion continues when reduced motion is enabled.", "A40g-status-feedback", controlsStatus, null),
            new("badge-count-caps-99", "A count badge hides at zero and caps its display at 99+.", "A40g-status-feedback", controlsStatus, null),
            new("dialog-esc-dismisses-scrim-does-not", "Escape dismisses the dialog and the scrim does not dismiss by default.", "A40g-status-feedback", controlsDialogs, null),
            new("toast-press-clears", "The toast action shows press while held and clears after release away.", "A51-hover-helper", () => RunExistingCheck(ToastPressClearsChecks, "toast press: "), null),
            new("toast-warning-alert-closable", "Warning uses Alert and persistent toasts keep a close button.", "A40g-status-feedback", controlsDialogs, null),
            new("anim-ends-on-detach", "A real frame ends a detached control tween at its final state exactly once, while a window-owned tween continues.",
                "A40l-motion-teardown", () => RunExistingCheck(AnimEndsOnDetachChecks, "animation teardown: "), null),
            new("settings-close-tweens", "Closing Settings detaches its page so the next frame ends page-owned tweens exactly once.",
                "A40l-motion-teardown", () => RunExistingCheck(SettingsCloseTweensChecks, "Settings close motion: "), null),
            new("lookfade-render-throw", "Look snapshot bitmaps are disposed when rendering throws.",
                "A40l-motion-teardown", () => RunExistingCheck(LookFadeRenderThrowChecks, "look fade failure: "), null),
            new("settings-closed-callbacks", "After Settings closes, posted focus and morph callbacks do nothing.",
                "A40l-motion-teardown", () => RunExistingCheck(SettingsClosedCallbacksChecks, "Settings callback teardown: "), null),
            new("press-frame-fades", "Press fades advance and reverse from their current frame.", "A50-ui-guideline-fixes", () => RunExistingCheck(PressFrameChecks, "press frames: "), null),
            new("shared-mark-stroke", "Shared checks and chevrons use a 1 px stroke.", "A50-ui-guideline-fixes", () => { var toggles = controlsToggles(); var inputs = controlsInputs(); var rows = controlsListsAndMenus(); return new ContractResult(toggles.Passed && inputs.Passed && rows.Passed, toggles.Detail + "; " + inputs.Detail + "; " + rows.Detail); }, null),
            new("disabled-row-opacity", "Disabled list and menu rows fade as a whole to .5.", "A50-ui-guideline-fixes", controlsListsAndMenus, null),
            new("sidebar-gap-hit", "Sidebar gaps belong to the row above in normal and compact layouts.", "A50-ui-guideline-fixes", () => RunExistingCheck(SidebarGapChecks, "sidebar gap: "), null),
        ];

        var passed = 0;
        var manual = 0;
        var deferred = 0;
        foreach (var row in rows)
        {
            if (row.Id == "icon-font-glyph-names")
            {
                deferred++;
                continue;
            }
            if (row.Check is null)
            {
                manual++;
                continue;
            }

            ContractResult result;
            try
            {
                result = row.Check();
            }
            catch (Exception ex)
            {
                result = new ContractResult(false, ex.Message);
            }

            if (result.Passed)
            {
                passed++;
                continue;
            }

            var detail = string.IsNullOrWhiteSpace(result.Detail) ? "check failed" : result.Detail;
            failures.Add($"contract {row.Id}: {detail}");
        }

        Console.WriteLine($"CONTRACTS: {rows.Length} rows, {passed} pass, {manual} manual, {deferred} deferred");
    }

    /// <summary>Runs the icon contract after Avalonia's asset services are initialized by the design check.</summary>
    private static bool IconRegistryContractCheck(out string report)
    {
        var result = IconRegistryContractRow().Check!();
        report = result.Detail;
        return result.Passed;
    }

    /// <summary>Defines the A29 promise that icon codes and bundled glyph names remain tied to their fonts.</summary>
    private static ContractRow IconRegistryContractRow() => new(
        "icon-font-glyph-names",
        "Every icon code exists in its declared font, and each bundled Fluent code matches its post glyph name.",
        "A29-icon-codes",
        () => RunExistingCheck(IconRegistrySelfTest, "icon registry: "),
        null);

    /// <summary>Checks the vendored source markers and documented upstream pin.</summary>
    private static bool AvaloniaEditForkChecks(out string report)
    {
        const string expectedVersion = "12.0.0";
        const string markerPrefix = "// AntiNotepad patch A22:";

        string? FindRoot(string start)
        {
            var directory = new DirectoryInfo(start);
            while (directory is not null)
            {
                var sourceRoot = Path.Combine(directory.FullName, "third_party", "AvaloniaEdit");
                if (File.Exists(Path.Combine(sourceRoot, "UPSTREAM.txt")) && File.Exists(Path.Combine(sourceRoot, "PATCHES.md")))
                    return directory.FullName;
                directory = directory.Parent;
            }
            return null;
        }

        var root = FindRoot(AppContext.BaseDirectory) ?? FindRoot(Environment.CurrentDirectory);
        if (root is null)
        {
            report = "repository source files were not found";
            return false;
        }

        var sourceRoot = Path.Combine(root, "third_party", "AvaloniaEdit");
        var sourceMarkers = Directory.EnumerateFiles(sourceRoot, "*.cs", SearchOption.AllDirectories)
            .Where(path => !Path.GetRelativePath(sourceRoot, path)
                .Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.RemoveEmptyEntries)
                .Any(part => part is "bin" or "obj"))
            .SelectMany(File.ReadLines)
            .Select(line => line.Trim())
            .Where(line => line.StartsWith(markerPrefix, StringComparison.Ordinal))
            .Order(StringComparer.Ordinal)
            .ToArray();
        var patchDoc = File.ReadAllText(Path.Combine(sourceRoot, "PATCHES.md"));
        var documentedMarkers = patchDoc.Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.StartsWith(markerPrefix, StringComparison.Ordinal))
            .Order(StringComparer.Ordinal)
            .ToArray();
        var upstream = File.ReadAllText(Path.Combine(sourceRoot, "UPSTREAM.txt"));
        var upstreamVersion = System.Text.RegularExpressions.Regex.Match(upstream, @"AvaloniaEdit ([0-9]+\.[0-9]+\.[0-9]+),").Groups[1].Value;
        var appProject = File.ReadAllText(Path.Combine(root, "product", "AntiNotepad", "AntiNotepad.csproj"));
        var markerPass = sourceMarkers.Length > 0 && sourceMarkers.SequenceEqual(documentedMarkers, StringComparer.Ordinal);
        var versionPass = upstreamVersion == expectedVersion && patchDoc.Contains($"Upstream version: {expectedVersion}", StringComparison.Ordinal);
        var referencePass = appProject.Contains("../../third_party/AvaloniaEdit/AvaloniaEdit.csproj", StringComparison.Ordinal)
            && !appProject.Contains("PackageReference Include=\"Avalonia.AvaloniaEdit\"", StringComparison.Ordinal);
        var licensePass = appProject.Contains("AvaloniaEdit-LICENSE.txt", StringComparison.Ordinal)
            && File.Exists(Path.Combine(sourceRoot, "LICENSE"));
        report = $"markers={sourceMarkers.Length}/{documentedMarkers.Length}; pin={upstreamVersion}; reference={referencePass}; license={licensePass}";
        return markerPass && versionPass && referencePass && licensePass;
    }

    private static ContractResult RunExistingCheck(ExistingCheck check, string checkName)
    {
        try
        {
            var passed = check(out var report);
            return new ContractResult(passed, checkName + report);
        }
        catch (Exception ex)
        {
            return new ContractResult(false, checkName + ex.Message);
        }
    }

    private static Func<ContractResult> Memoize(Func<ContractResult> check)
    {
        ContractResult? cached = null;
        return () => cached ??= check();
    }
}
