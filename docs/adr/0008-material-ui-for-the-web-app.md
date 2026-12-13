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

- **Component library.** The web app uses `@mui/material` with Emotion, and `@mui/icons-material` imported per icon. The theme lives in `web/src/theme.ts`.
- **Visual tokens.** The spec's visual language asks for a minimal, unobtrusive UI: the system font stack, one accent for Sessions, a second hue for breaks, everything else neutral, and motion under 300 ms. The theme restyles MUI to match, so it doesn't look like stock Material:
  - **Colour** (light / dark):
    - `primary` is tomato, the Session accent (`#D93A30` / `#FF6B5E`), taken from the pomodoro itself;
    - `secondary` is lagoon, the break hue (`#187A8C` / `#5CC4D6`), reserved for the timer;
    - text is `#1D1F24` / `#ECEDEF`, with `#5F636B` / `#A0A4AC` for secondary text;
    - backgrounds are `#F6F7F8` / `#1A1C20` with paper `#FFFFFF` / `#22252A`.

    Every text colour meets WCAG AA on its background.
  - **Type:** the system font stack, with no Roboto download. Page titles are 1.75rem, weight 600, slightly tightened. There's no uppercase: buttons use sentence case.
  - **Motion and focus:** ripples are off, because they run about 550 ms. A 2px focus ring in the accent colour marks keyboard focus. The segmented control's 150 ms transition respects `prefers-reduced-motion`.
  - **Chrome:** the top bar and the bottom tab bar are translucent, with a background blur and a hairline divider, echoing the iPhone app's system materials. The active section is the only coloured element in the chrome.
  - **Choices between a few options** (starting with appearance) use a segmented control, the iOS idiom, built on real radio inputs so they keep radio semantics.
- **Appearance.**
  - The theme has `colorSchemes` for light and dark and `cssVariables` with the `data` selector.
  - `ThemeProvider` keeps the System/Light/Dark mode in `localStorage` under `tempo.appearance` (the same key and values as before, so a stored choice carries over). `CssBaseline enableColorScheme` sets `color-scheme`.
  - Settings uses `useColorScheme()`. PA-180 syncs the choice through `ThemeProvider`'s `storageManager`, instead of rewriting the appearance code.
- **Layout.**
  - From MUI's `md` breakpoint (900px) up, a sticky top bar holds the wordmark and the navigation as link buttons, aligned to the content column. Below it, a fixed `BottomNavigation` shows icons and labels and leaves room for the safe area.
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
- The look depends on overriding MUI's defaults in the theme. Components added later need checking against the tokens rather than taking Material's styling as is.
- The navigation layout is chosen in JavaScript, not CSS.

### Risks
- MUI major versions change APIs (v9 at adoption). Dependabot opens the upgrade PRs, and the smoke test catches broken navigation or appearance.
