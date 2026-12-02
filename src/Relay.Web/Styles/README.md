# Tailwind in Relay.Web

The shared Razor layout uses local Tailwind utilities for sidebar navigation. The rest of the interface still uses `site.css`. Preflight is intentionally omitted to avoid resetting existing styles.

From this web project directory, run `npm ci` and then `npm run css:watch` while editing Razor classes. For a one-time production build, run `npm run css:build`. Keep the generated `wwwroot/css/utilities.css` alongside the sources so a normal .NET build or publish does not require Node.js. Use complete utility class names in Razor so the scanner can find them.