---
name: ui-ux-pro-max
description: Apply Relay web UI/UX guidance when designing, implementing or reviewing ASP.NET Core MVC, Razor, CSS, JavaScript and Tailwind interfaces, including accessibility, responsive layouts and virtual office previews.
---

# UI UX Pro Max — Relay web profile

This repository-local profile adapts the owner-supplied Gapalytics guidance to Relay. It is a standalone guidance document, not a bundled or pinned upstream search engine. Discovery in the actual execution environment must be verified; agents with repository access may read this file directly.

## Start with the approved system

Read root AGENTS.md, the owning work item or approved scope, the affected Razor views and src/Relay.Web/Styles/README.md. Reuse Views/Shared, the shared layout, site.css, agents.css, team-directory.css, operational-status.css and existing browser scripts where relevant. Preserve Relay's light workspace, dark green navigation, existing typography, spacing, icons, status indicators and semantic CSS variables. Existing approved patterns take precedence over generic advice.

Keep MVC controllers thin, preserve authorization and antiforgery, and do not change API contracts or persistence for presentation work. Use synthetic data only for explicitly approved previews, label it clearly, and never imply simulated execution is real. Do not introduce frameworks, paid dependencies or a replacement theme.

## Design and implementation

- Identify the primary user goal and information hierarchy before choosing a layout. For Office, prioritize the workspace and make activity and employee details secondary; keep Office distinct from Team Directory and Agent Studio.
- Use semantic HTML, meaningful headings, accessible names, native buttons and links, visible focus, logical tab order, and keyboard-operable dialogs. Restore focus after closing dialogs.
- Aim for 44px touch targets where practical, including adequate spacing around compact icons. Do not rely on color alone for status; provide accessible text.
- Design mobile-first, allow wrapping and reflow, and keep intentional canvas scrolling within its own region. Avoid page-wide horizontal overflow. Respect reduced motion.
- Reuse existing Razor partials and CSS conventions; scope new styles to the feature. Keep Tailwind Preflight disabled and follow the styles guide for utility generation.
- Use explicit empty, loading, error and success states where applicable. Preserve form values and actionable validation feedback.
- Keep static previews separate from real service behavior. Do not invent operational rules, live metrics, or agent capabilities.

## Optional local search guidance

The supplied profile references scripts/search.py, datasets, SOURCE.md and references/quick-reference.md. These assets are not currently bundled in Relay. Do not claim upstream search was executed or fabricate its results. If the owner installs those assets, resolve paths relative to this SKILL.md and verify provenance and supported arguments before running Python 3 locally. Prefer UX and html-tailwind guidance relevant to Razor; ignore React, Next.js and shadcn-specific advice. Never include private data or credentials in queries. Report missing assets or empty results honestly.

## Verify implementation

Review desktop and mobile layouts, keyboard navigation, focus, dialogs, labels, contrast, reduced motion, overflow and affected flows. Compare actual browser output with the approved design when available. For previews verify that all displayed data is clearly synthetic. Run required .NET restore/build/test per AGENTS.md and Tailwind generation when applicable. Report actual results and limitations in the PR; a successful build does not establish visual acceptance.

## Delivery

Follow AGENTS.md and the approved scope. Keep changes atomic, use a focused branch and PR, and do not merge or deploy without authorization. Document material design decisions in the appropriate authoritative source.
