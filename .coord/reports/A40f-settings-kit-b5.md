# A40f-settings-kit-b5: icon remap

| icon | old Segoe code | new Fluent code | glyph name |
| --- | --- | --- | --- |
| Delete | `0xE74D` | `0xF34C` | `ic_fluent_delete_20_regular` |
| NewNote | `0xE710` | `0xF109` | `ic_fluent_add_20_regular` |
| Back | `0xE76B` | `0xF15B` | `ic_fluent_arrow_left_20_regular` |
| Forward | `0xE76C` | `0xF181` | `ic_fluent_arrow_right_20_regular` |
| Search | `0xE721` | `0xF68F` | `ic_fluent_search_20_regular` |
| Split | `0xE90D` | `0xEB60` | `ic_fluent_split_vertical_20_regular` |
| KeepOnTop | `0xE718` | `0xF601` | `ic_fluent_pin_20_regular` |
| KeepOnTopFilled | `0xE842` | `0xF60B` | `ic_fluent_pin_20_filled` |
| Settings | `0xE713` | `0xF6A9` | `ic_fluent_settings_20_regular` |
| Hide | `0xE921` | `0xEBD0` | `ic_fluent_subtract_20_regular` |
| List | `0xEA37` | `0xF4ED` | `ic_fluent_list_20_regular` |
| Grid | `0xF0E2` | `0xF462` | `ic_fluent_grid_20_regular` |
| Stack | `0xE81E` | `0xF792` | `ic_fluent_stack_20_regular` |
| Close | `0xE711` | `0xF369` | `ic_fluent_dismiss_20_regular` |
| Undo | `0xE7A7` | `0xF199` | `ic_fluent_arrow_undo_20_regular` |
| Redo | `0xE7A6` | `0xF16E` | `ic_fluent_arrow_redo_20_regular` |
| SelectAll | `0xE8B3` | `0xEA86` | `ic_fluent_select_all_on_20_regular` |
| Cut | `0xE8C6` | `0xF33A` | `ic_fluent_cut_20_regular` |
| Copy | `0xE8C8` | `0xF32B` | `ic_fluent_copy_20_regular` |
| Paste | `0xE77F` | `0xF2D5` | `ic_fluent_clipboard_paste_20_regular` |

## Verification

- Offline build after restoring the mutation: 0 warnings, 0 errors. Telemetry opt-out was set.
- Selftest completed within five minutes. The icon registry passed for all 64 icons; 74 contract rows passed, one was manual and one deferred. SELFTEST FAIL was solely the existing design-dump hash mismatch: `2dc9b71580dc48728a9821f20f0f6e19633668c999d2e6496072593c9ee2d745` (24224 bytes).
- Mutation proof: changing Delete from `0xF34C` to `0xF109` caused the icon contract to fail: the font returned `ic_fluent_add_20_regular`, not `ic_fluent_delete_20_regular`. The source was restored and rebuilt.
- The offline design-contract generator ran with `-Write`; its check passed. Menu glyph size and the default GlyphIcon size are 20 px; the other GlyphIcon call sites use 20 px tokens. Button box sizing was unchanged.
- Cleanup of `build/A40f-settings-kit-check` was refused by automatic policy before execution; the folder remains. No log files were written in `build/`.
