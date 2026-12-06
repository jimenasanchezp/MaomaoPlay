---
name: "Maomao Play Gaming Center"
description: "High-contrast obsidian esports operations and POS design system with Electric Violet structure, Cyber Lime actions, and monospaced telemetry."
---

## Overview

Maomao Play Gaming Center is an ASP.NET Core MVC (.NET 8) operational web application for managing a 16-station esports arena, LFPDPPP-compliant client registry, unified cafeteria and rental point-of-sale, RBAC governance, multi-DBMS Hot Swap, and immutable server-side audit logs.

The visual language is **High-Contrast / Tactical Dark**: pitch-black obsidian depth (`#000000`) frames crisp Dark Carbon (`#121216`) operational panels separated by 1px hairline borders (`#27272A`). Electric Violet (`#7D39EB`) anchors brand identity, active navigation, occupied station headers, and audit locks, while Cyber Lime (`#C6FF33`) is reserved strictly for critical primary actions and available station status.

## Colors

All colors are calibrated for WCAG 2.1 AA contrast in a dark operational control room environment. Never use color alone to convey status—always pair status hues with explicit badges, icons, or monospace labels.

- **Obsidian Black (`background`):** Base application canvas (`#000000`).
- **Dark Carbon (`surface`):** Primary panels, sidebar, cards, and modals (`#121216`) with 1px `outline` (`#27272A`) borders.
- **Electric Violet (`primary`):** Brand badge glow, occupied station headers, active sidebar indicators, and immutable audit borders (`#7D39EB`).
- **Cyber Lime (`accent`):** High-visibility primary CTAs ("INICIAR SESIÓN", "+ Iniciar Renta", "COBRAR TICKET", "REGISTRAR CLIENTE") and "DISPONIBLE" badges with pitch-black bold text (`#000000`).
- **Warning Amber (`warning`):** Low remaining station time (< 5 min) and low cafeteria stock alerts (`#F59E0B`).
- **Crimson Red (`error`):** Authentication failures, maintenance blocks, and out-of-stock states (`#EF4444`).

```yaml
colors:
  obsidian-black: "#000000"
  dark-carbon: "#121216"
  carbon-elevated: "#18181F"
  subtle-border: "#27272A"
  electric-violet: "#7D39EB"
  cyber-lime: "#C6FF33"
  warning-amber: "#F59E0B"
  crimson-red: "#EF4444"
  pure-white: "#FFFFFF"
  muted-gray: "#9CA3AF"
  background: "#000000"
  on-background: "#FFFFFF"
  surface: "#121216"
  on-surface: "#FFFFFF"
  surface-container: "#18181F"
  on-surface-variant: "#9CA3AF"
  outline: "#27272A"
  outline-strong: "#3F3F46"
  primary: "#7D39EB"
  on-primary: "#FFFFFF"
  primary-container: "#2A154D"
  on-primary-container: "#E9D8FD"
  accent: "#C6FF33"
  on-accent: "#000000"
  warning: "#F59E0B"
  on-warning: "#000000"
  warning-container: "#2D1E04"
  on-warning-container: "#FCD34D"
  error: "#EF4444"
  on-error: "#000000"
  error-container: "#2D0B0B"
  on-error-container: "#FCA5A5"
```

## Typography

A three-family technical pairing ensures instant scannability across 16-station grids, POS tickets, and server-sealed audit tables:
- **Space Grotesk (`headline`):** Geometric display and section headings.
- **Ubuntu (`body`):** Clean, legible UI labels, forms, navigation, and table cells.
- **Space Mono (`mono`):** Tabular monospace for countdown timers, MXN prices, barcodes, and UTC audit timestamps.

```yaml
typography:
  display-lg:
    fontFamily: "Space Grotesk"
    fontSize: 36px
    fontWeight: 700
    lineHeight: 42px
    letterSpacing: -0.5px
  display-lg-mobile:
    fontFamily: "Space Grotesk"
    fontSize: 28px
    fontWeight: 700
    lineHeight: 34px
    letterSpacing: -0.25px
  headline-lg:
    fontFamily: "Space Grotesk"
    fontSize: 24px
    fontWeight: 700
    lineHeight: 30px
    letterSpacing: -0.25px
  headline-md:
    fontFamily: "Space Grotesk"
    fontSize: 18px
    fontWeight: 600
    lineHeight: 24px
    letterSpacing: 0px
  headline-sm:
    fontFamily: "Space Grotesk"
    fontSize: 15px
    fontWeight: 600
    lineHeight: 20px
    letterSpacing: 0px
  body-lg:
    fontFamily: "Ubuntu"
    fontSize: 15px
    fontWeight: 400
    lineHeight: 22px
    letterSpacing: 0px
  body-md:
    fontFamily: "Ubuntu"
    fontSize: 13px
    fontWeight: 400
    lineHeight: 18px
    letterSpacing: 0px
  body-sm:
    fontFamily: "Ubuntu"
    fontSize: 12px
    fontWeight: 400
    lineHeight: 16px
    letterSpacing: 0.1px
  label-lg:
    fontFamily: "Ubuntu"
    fontSize: 13px
    fontWeight: 700
    lineHeight: 18px
    letterSpacing: 0.2px
  label-md:
    fontFamily: "Ubuntu"
    fontSize: 12px
    fontWeight: 500
    lineHeight: 16px
    letterSpacing: 0.2px
  label-sm:
    fontFamily: "Ubuntu"
    fontSize: 11px
    fontWeight: 500
    lineHeight: 14px
    letterSpacing: 0.3px
  mono-xl:
    fontFamily: "Space Mono"
    fontSize: 28px
    fontWeight: 700
    lineHeight: 34px
    letterSpacing: -0.5px
  mono-lg:
    fontFamily: "Space Mono"
    fontSize: 18px
    fontWeight: 700
    lineHeight: 24px
    letterSpacing: 0px
  mono-md:
    fontFamily: "Space Mono"
    fontSize: 13px
    fontWeight: 400
    lineHeight: 18px
    letterSpacing: 0px
  mono-sm:
    fontFamily: "Space Mono"
    fontSize: 11px
    fontWeight: 400
    lineHeight: 15px
    letterSpacing: 0px
```

## Layout & Spacing

Designed natively for `1440 x 900` desktop browser viewports. The authenticated shell (`_Layout.cshtml`) uses a fixed 64px top bar and a 240px left RBAC-filtered sidebar, leaving a fluid main workspace with 24px outer padding and 16px–20px grid gutters.

```yaml
spacing:
  gutter-xs: 4px
  gutter-sm: 8px
  gutter-md: 12px
  gutter-lg: 16px
  gutter-xl: 24px
  section: 32px
  page-margin: 24px
```

## Elevation & Depth

**Low-contrast hairline outlines** define hierarchy on dark surfaces: every card, panel, sidebar, and input uses a `1px solid` `outline` (`#27272A`) border on `surface` (`#121216`) over `background` (`#000000`). Ambient glow is strictly limited to the Electric Violet circular brand badge (`0 0 20px rgba(125, 57, 235, 0.55)`) and active focus rings.

## Shapes

Crisp, technical geometry with controlled corner radii: `12px` (`md`) for primary cards and panels, `8px` (`DEFAULT`) for buttons, inputs, and inner tiles, and `full` (`9999px`) for status pills and the circular brand emblem.

```yaml
rounded:
  sm: 4px
  DEFAULT: 8px
  md: 12px
  lg: 16px
  full: 9999px
```

## Motion & Micro-interaction

Snappy, deterministic state feedback suited for high-speed POS and station operations. Hover and active transitions complete in `120ms` using `ease-out`; no decorative looping animations except a subtle live indicator dot on the active database pill.

```yaml
motion:
  state-change:
    duration: 120ms
    delay: 0ms
    timingFunction: ease-out
  surface-enter:
    duration: 200ms
    delay: 0ms
    timingFunction: cubic-bezier(0.2, 0, 0, 1)
```

## Voice & Content Strategy

All interface copy is in **Mexican Spanish** (`es-MX`), concise, operational, and unambiguous:
- **Capitalisation:** Title Case for navigation and section titles; sentence case for form helper text and security notices; uppercase for critical Cyber Lime CTAs (`INICIAR SESIÓN`, `COBRAR TICKET`, `REGISTRAR CLIENTE`) and status badges (`DISPONIBLE`, `EN MANTENIMIENTO`).
- **Formatting:** Currency always in MXN (`$163.00 MXN`), timers in `HH:MM:SS` (`01:24:15`), and audit timestamps in `DD/MM/YYYY HH:mm:ss UTC`.

## Components

Component implementations live as individual HTML sticker sheet files in
`components/`. Each file contains the canonical, styled HTML components with
`<!-- COMPONENT: name -->` comment markers. Read each file before use.

- **Badge** → `@components/badge.html`: `badge-numeric`, `badge-dot`
- **Button** → `@components/button.html`: `button-primary`, `button-icon`, `button-with-icon`
- **Card** → `@components/card.html`: `card-elevated`, `card-action`, `card-interactive`, `card-interactive-2`
- **Input Field** → `@components/input-field.html`: `input-field-text`, `input-field-icon`
- **Table** → `@components/table.html`: `table-standard`, `table-interactive`, `table-selectable`
