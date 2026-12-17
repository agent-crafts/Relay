# Tailwind in YuMes.Web

The shared Razor layout uses local Tailwind utilities for sidebar navigation. The rest of the interface still uses `site.css`. Preflight is intentionally omitted to avoid resetting existing styles.

From this web project directory, run `npm ci` and then `npm run css:watch` while editing Razor classes. For a one-time production build, run `npm run css:build`. Keep the generated `wwwroot/css/utilities.css` alongside the sources so a normal .NET build or publish does not require Node.js. Use complete utility class names in Razor so the scanner can find them.

## Compact dialogs

Use the shared native `dialog` styles and `--modal-*` tokens in `site.css` for form and confirmation dialogs. Default width is 460px, padding 16px, controls 34px (44px for coarse pointers), and gap 8px. Keep wide draft editors and the Playground workspace at their existing specialized dimensions. Avoid duplicating control sizing in individual features; keep feature CSS for layout and behavior only.

## Compact cards

Use the shared `studio-card-grid` and `studio-agent-card` catalog components. Card padding is 10px, grid gap 8px, icons 30px, and action controls 30px (44px on coarse pointers). The grid displays two columns at container widths of 600px or more and one column below 600px. Profile panels reuse the shared padding token. Specialized Office and organization chart layouts retain their own sizing.

## Icon palettes

Use the shared `_IconPicker.cshtml` partial with `IconPickerModel` for selectable avatar and connector icons. Common styling lives in `site.css`, and delegated interactions in `icon-picker.js` support dynamically loaded forms. Maintain member avatars and connector icon IDs and labels in the `YuMes.Domain/Catalogs` folder (`TeamMemberAvatars` and `McpServerIcons`); do not introduce separate per-page lists or picker scripts.
