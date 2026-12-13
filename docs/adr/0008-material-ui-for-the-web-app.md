# ADR-0008: Material UI for the web app's components and appearance

**Date**: 2026-12-13
**Status**: proposed
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-173

## Context

ADR-0007 built the web shell by hand: CSS variables for the themes, a `useAppearance` hook that stored the choice in `localStorage`, and one `<nav>` that a CSS media query moved from the top to the bottom at 768px. That covers the shell, but most of the remaining web work is components:
- the timer controls (PA-181), settings forms, tag menus and the thread picker (PA-180, PA-184);
- session dialogs and lists (PA-189) and statistics charts (PA-187).

Each of those needs keyboard support, accessibility and both colour schemes. Before PA-173 merged, the user chose to adopt Material UI (MUI) as the component library, so later screens are built on it rather than on hand-written CSS.

This ADR supersedes ADR-0007's **Layout** and **Appearance** sections, and the Vitest part of its **Tooling** section. Everything else in ADR-0007 still stands: Vite, React Router, Playwright, oxlint and Prettier, the Static Web App, and the deploy.

## Decision

- **Component library.** The web app uses `@mui/material` with Emotion, and `@mui/icons-material` imported per icon. The theme lives in `web/src/theme.ts`. It uses the system font stack instead of loading Roboto, to keep the UI quiet and avoid a web font. Beyond that it starts from MUI's defaults; visual design is left to later tickets.
- **Appearance.**
  - The theme has `colorSchemes` for light and dark and `cssVariables` with the `data` selector.
  - `ThemeProvider` keeps the System/Light/Dark mode in `localStorage` under `tempo.appearance` (the same key and values as before, so a stored choice carries over). `CssBaseline enableColorScheme` sets `color-scheme`.
  - Settings uses `useColorScheme()`. PA-180 syncs the choice through `ThemeProvider`'s `storageManager`, instead of rewriting the appearance code.
- **Layout.**
  - From MUI's `md` breakpoint (900px) up, an `AppBar` holds the navigation as link buttons. Below it, a fixed `BottomNavigation` shows icons and labels and leaves room for the safe area.
  - `useMediaQuery` with `noSsr` picks one of the two at render time. This replaces ADR-0007's single `<nav>`: MUI's bar and bottom navigation are different components, so they can't be one element restyled by CSS.
  - Both render `<nav aria-label="Sections">`, so the smoke test checks the same thing either way.
- **Links.** The theme makes `MuiButtonBase`'s `LinkComponent` a React Router `NavLink` (with `end`), as MUI's routing guide describes. A `Button` or `BottomNavigationAction` with an `href` therefore renders a real link with `aria-current="page"` when active, not `role="button"` or `role="tab"`.
- **Unit tests.** Vitest is removed for now. MUI owns the appearance logic it tested, so there's nothing unit-testable left in `web/`. The ticket that adds the first web logic (the timer, PA-181) brings it back. The Playwright smoke test is unchanged and still covers navigation, deep links, persistence and System following the OS.

## Alternatives Considered

### Alternative 1: Keep ADR-0007's hand-written CSS
- **Pros**: tiny bundle, a look fully our own.
- **Cons**: every later screen's controls, dialogs and lists need to be built and made accessible by hand.
- **Why not**: the user chose MUI for the component work ahead.

### Alternative 2: A headless library (React Aria, Radix) plus our own CSS
- **Pros**: accessible behaviour without the Material look, closer to the iPhone app.
- **Cons**: all visual styling is still ours to write.
- **Why not**: the user preferred a complete component library over owning all the styling.

### Alternative 3: MUI for theming only, keeping custom components
- **Pros**: smaller adoption.
- **Cons**: pays MUI's bundle cost for something the CSS variables already did.
- **Why not**: the value of MUI is its components.

## Consequences

### Positive
- Later web tickets use ready, accessible components in both colour schemes.
- Appearance needs no custom code, and PA-180's sync plugs into `storageManager`.

### Negative
- The production bundle grows to about 135 KB gzipped for the shell alone, most of it MUI and Emotion.
- The web app looks Material by default, which is further from the iPhone app's native style. Making it look minimal is theme work for later tickets.
- The navigation layout is chosen in JavaScript, not CSS.

### Risks
- MUI major versions change APIs (v9 at adoption). Dependabot opens the upgrade PRs, and the smoke test catches broken navigation or appearance.
