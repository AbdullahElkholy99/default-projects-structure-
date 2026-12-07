# Color System — Bioverse

All colours in the app are derived from the single source of truth: `Client/src/index.css`.
Components must never hardcode colour values. Use semantic tokens defined below.

---

## 1. Palette Primitives (raw values — declared once in `:root`)

| Token | Value | Description |
|-------|-------|-------------|
| `--brand-navy` | `#033a64` | Primary brand navy |
| `--brand-blue` | `#067ab4` | Primary light blue |
| `--brand-orange` | `#f18921` | Accent orange |
| `--brand-red` | `#c93c35` | Status danger red |
| `--brand-green` | `#1f9d6b` | Status success green |
| `--brand-white` | `#ffffff` | White |
| `--brand-page` | `#f4f7fa` | Light page background |
| `--brand-border` | `#dce5ec` | Border colour |
| `--brand-ink` | `#0f2a3f` | Main text colour |
| `--brand-muted` | `#5b7083` | Muted text colour |
| `--orange-ink` | `#3d1e00` | Text placed ON orange |
| `--orange-text` | `#b35a00` | Orange used AS text on light surface |

---

## 2. Light Theme Roles (default, no `.dark` class)

| Token | Value | Description |
|-------|-------|-------------|
| `--color-primary-val` | `var(--brand-navy)` | Navy — page headers, active nav links |
| `--color-primary-hover-val` | `color-mix(in srgb, var(--brand-navy) 88%, transparent)` | Navy hover |
| `--color-primary-light-val` | `var(--brand-blue)` | Light blue — subtle backgrounds |
| `--color-primary-subtle-val` | `color-mix(in srgb, var(--brand-blue) 9%, var(--brand-white))` | Very subtle blue |
| `--color-primary-ring-val` | `color-mix(in srgb, var(--brand-blue) 25%, transparent)` | Focus ring shadow |
| `--color-secondary-val` | `var(--brand-blue)` | Secondary blue |
| `--color-secondary-hover-val` | `color-mix(in srgb, var(--brand-blue) 88%, transparent)` | Secondary hover |
| `--color-secondary-light-val` | `color-mix(in srgb, var(--brand-blue) 12%, var(--brand-white))` | Light secondary |
| `--color-accent-val` | `var(--brand-orange)` | Accent orange |
| `--color-accent-hover-val` | `color-mix(in srgb, var(--brand-orange) 88%, transparent)` | Accent hover |
| `--color-accent-light-val` | `color-mix(in srgb, var(--brand-orange) 14%, var(--brand-white))` | Light accent |
| `--color-accent-text-val` | `var(--orange-text)` | Orange-text (#b35a00) |
| `--color-surface-bg` | `var(--brand-page)` | Page background #F4F7FA |
| `--color-surface-card` | `var(--brand-white)` | Card background #FFFFFF |
| `--color-surface-border` | `var(--brand-border)` | Border #DCE5EC |
| `--color-surface-muted` | `color-mix(in srgb, var(--brand-navy) 5%, var(--brand-white))` | Muted surface |
| `--color-scrim-val` | `color-mix(in srgb, var(--brand-navy) 60%, transparent)` | Scrim for modals/dialogs |
| `--color-text-main-val` | `var(--brand-ink)` | Main text #0F2A3F |
| `--color-text-muted-val` | `var(--brand-muted)` | Muted text #5B7083 |
| `--color-text-inverse-val` | `var(--brand-white)` | Inverse text (on dark) |

### Text colours **ON** brand colours

| Token | Value | Used on |
|-------|-------|---------|
| `--color-on-primary` | `var(--brand-white)` | White text on navy primary |
| `--color-on-secondary` | `var(--brand-white)` | White text on secondary |
| `--color-on-accent` | `var(--orange-ink)` | Dark text #3D1E00 on orange |
| `--color-on-danger` | `var(--brand-white)` | White text on danger red |
| `--color-on-success` | `var(--brand-white)` | White text on success green |

---

## 3. Dark Theme Roles (`.dark` class on `<html>` or `<body>`)

| Token | Value | Description |
|-------|-------|-------------|
| `--color-primary-val` | `var(--brand-blue-light)` | `#5BB4E5` — navy fails on dark surfaces |
| `--color-primary-hover-val` | `color-mix(in srgb, var(--brand-blue-light) 88%, transparent)` | |
| `--color-primary-light-val` | `color-mix(in srgb, var(--brand-blue-light) 76%, var(--brand-white))` | |
| `--color-primary-subtle-val` | `color-mix(in srgb, var(--brand-blue) 22%, transparent)` | |
| `--color-primary-ring-val` | `color-mix(in srgb, var(--brand-blue-light) 35%, transparent)` | |
| `--color-secondary-val` | `var(--brand-blue-light)` | |
| `--color-secondary-hover-val` | `color-mix(in srgb, var(--brand-blue-light) 88%, transparent)` | |
| `--color-secondary-light-val` | `color-mix(in srgb, var(--brand-blue) 18%, transparent)` | |
| `--color-accent-val` | `var(--brand-orange)` | Orange stays the same in dark mode |
| `--color-accent-hover-val` | `color-mix(in srgb, var(--brand-orange) 88%, transparent)` | |
| `--color-accent-light-val` | `color-mix(in srgb, var(--brand-orange) 18%, transparent)` | |
| `--color-accent-text-val` | `var(--brand-orange)` | Orange text in dark mode |
| `--color-bg-val` | `var(--dark-page)` | `#071A2B` |
| `--color-card-val` | `var(--dark-card)` | `#0C2740` |
| `--color-border-val` | `var(--dark-border)` | `#17344F` |
| `--color-muted-val` | `color-mix(in srgb, var(--brand-blue) 10%, transparent)` | |
| `--color-scrim-val` | `color-mix(in srgb, var(--brand-navy) 72%, transparent)` | |
| `--color-text-main-val` | `var(--dark-text)` | `#FFFFFF` |
| `--color-text-muted-val` | `var(--dark-muted)` | `#8FA6BA` |
| `--color-text-inverse-val` | `var(--brand-white)` | |

### Dark: Text colours **ON** brand colours

| Token | Value | Used on |
|-------|-------|---------|
| `--color-on-primary` | `var(--dark-ink)` | `#04223A` — dark ink on primary (light blue) |
| `--color-on-secondary` | `var(--dark-ink)` | `#04223A` |
| `--color-on-accent` | `var(--orange-ink)` | `#3D1E00` |
| `--color-on-danger` | `var(--brand-white)` | White on danger |
| `--color-on-success` | `var(--brand-white)` | White on success |

---

## 4. Status Colour Pairs (background + foreground)

These are the four status pairs used throughout the app. Each pair has a `bg` (background) and `fg` (foreground) token.

| Status | Background (`bg`) | Foreground (`fg`) | Description |
|--------|-------------------|-------------------|-------------|
| **planned** | `--color-planned-bg-val` | `--color-planned-fg-val` | Light blue bg, dark navy fg |
| **done** | `--color-done-bg-val` | `--color-done-fg-val` | Light green bg, dark green fg |
| **pending** | `--color-pending-bg-val` | `--color-pending-fg-val` | Light amber bg, dark orange fg |
| **missed** | `--color-missed-bg-val` | `--color-missed-fg-val` | Light red bg, dark red fg |

### Light theme values (from `:root`)

| Token | Value |
|-------|-------|
| `--tone-planned-bg` | `#e6f0f7` |
| `--tone-planned-fg` | `#033a64` |
| `--tone-done-bg` | `#ddf3ea` |
| `--tone-done-fg` | `#0d5c3d` |
| `--tone-pending-bg` | `#fdebd3` |
| `--tone-pending-fg` | `#7a3d00` |
| `--tone-missed-bg` | `#fbe4e2` |
| `--tone-missed-fg` | `#8f2420` |

### Dark theme values (`.dark` block)

| Token | Value |
|-------|-------|
| `--tone-planned-bg` | `#12385a` |
| `--tone-planned-fg` | `#9fd0f0` |
| `--tone-done-bg` | `#0f3d33` |
| `--tone-done-fg` | `#7fe0b6` |
| `--tone-pending-bg` | `#4a2c0c` |
| `--tone-pending-fg` | `#f7c58a` |
| `--tone-missed-bg` | `#4a1a18` |
| `--tone-missed-fg` | `#f5a39e` |

### Mapped token names

| Status | `bg-val` maps to | `fg-val` maps to |
|--------|-----------------|-----------------|
| planned | `--color-planned-bg-val` | `--color-planned-fg-val` |
| done | `--color-done-bg-val` | `--color-done-fg-val` |
| pending | `--color-pending-bg-val` | `--color-pending-fg-val` |
| missed | `--color-missed-bg-val` | `--color-missed-fg-val` |

---

## 5. Map Tokens ( SVG map elements )

All map colours are defined as `color-mix()` of brand tokens. No raw hex values appear in component JSX/SVG.

| Token | Value (color-mix description) | Used for |
|-------|------------------------------|----------|
| `--map-surface` | `color-mix(in srgb, var(--brand-navy) 92%, var(--brand-blue))` | Map surface |
| `--map-block` | `color-mix(in srgb, var(--brand-navy) 74%, var(--brand-blue))` | Map blocks |
| `--map-road` | `color-mix(in srgb, var(--brand-blue) 62%, var(--brand-white))` | Roads |
| `--map-minor-road` | `color-mix(in srgb, var(--brand-blue) 38%, var(--brand-white))` | Minor roads |
| `--map-river` | `color-mix(in srgb, var(--brand-blue) 78%, var(--brand-white))` | Rivers |
| `--map-park` | `color-mix(in srgb, var(--brand-green) 22%, transparent)` | Parks |
| `--map-route` | `color-mix(in srgb, var(--brand-blue) 40%, var(--brand-white))` | Route base |
| `--map-route-done` | `color-mix(in srgb, var(--brand-orange) 78%, var(--brand-white))` | Completed route |
| `--map-pin-pending` | `color-mix(in srgb, var(--brand-navy) 55%, var(--brand-blue))` | Pending pin |
| `--map-pin-pending-ring` | `color-mix(in srgb, var(--brand-blue) 45%, var(--brand-white))` | Pending pin ring |
| `--map-pin-pending-ink` | `var(--brand-white)` | Pending pin text |
| `--map-pin-done` | `var(--brand-green)` | Done pin |
| `--map-pin-done-ring` | `color-mix(in srgb, var(--brand-green) 50%, var(--brand-white))` | Done pin ring |
| `--map-pin-done-ink` | `var(--brand-white)` | Done pin text |
| `--map-pin-target` | `var(--brand-orange)` | Target pin |
| `--map-pin-target-ring` | `var(--brand-white)` | Target pin ring |
| `--map-pin-target-ink` | `var(--orange-ink)` | Target pin text |
| `--map-geofence` | `var(--brand-orange)` | Geofence circle |
| `--map-geofence-fill` | `color-mix(in srgb, var(--brand-orange) 16%, transparent)` | Geofence fill |
| `--map-geofence-ok` | `color-mix(in srgb, var(--brand-green) 55%, var(--brand-white))` | Geofence OK (inside) |
| `--map-geofence-ok-fill` | `color-mix(in srgb, var(--brand-green) 22%, transparent)` | Geofence OK fill |
| `--map-label` | `color-mix(in srgb, var(--brand-white) 58%, var(--brand-navy))` | Map labels |
| `--map-label-ok` | `color-mix(in srgb, var(--brand-green) 32%, var(--brand-white))` | Labels on OK |
| `--map-connector` | `color-mix(in srgb, var(--brand-white) 70%, transparent)` | Connecting lines |
| `--map-rep-a` | `color-mix(in srgb, var(--brand-blue) 60%, var(--brand-white))` | Ambient rep A |
| `--map-rep-b` | `color-mix(in srgb, var(--brand-orange) 70%, var(--brand-white))` | Ambient rep B |
| `--map-pill-scrim` | `color-mix(in srgb, var(--brand-navy) 92%, transparent)` | Pill background |
| `--map-pill-badge-scrim` | `color-mix(in srgb, var(--brand-navy) 85%, transparent)` | Badge scrim |
| `--map-pill-ink` | `var(--brand-white)` | Pill icon text |
| `--map-pill-dot` | `color-mix(in srgb, var(--brand-blue) 60%, var(--brand-white))` | Pill dot |
| `--map-pill-dot-ok` | `color-mix(in srgb, var(--brand-green) 48%, var(--brand-white))` | Pill dot OK |
| `--map-pill-dot-warn` | `var(--brand-orange)` | Pill dot warn |

---

## 6. Login Panel Tokens (always navy, survives dark mode)

| Token | Value | Description |
|-------|-------|-------------|
| `--color-brand-panel-val` | `var(--brand-navy)` | Panel background — always navy |
| `--color-brand-panel-raised-val` | `color-mix(in srgb, var(--brand-navy) 82%, var(--brand-white))` | Raised elements |
| `--color-brand-panel-hover-val` | `color-mix(in srgb, var(--brand-navy) 72%, var(--brand-white))` | Hover state |
| `--color-brand-panel-border-val` | `color-mix(in srgb, var(--brand-blue) 45%, var(--brand-navy))` | Border colour |
| `--color-brand-panel-ink-val` | `var(--brand-white)` | Main icon/text colour |
| `--color-brand-panel-muted-val` | `color-mix(in srgb, var(--brand-white) 68%, var(--brand-navy))` | Muted text |

**Important:** These tokens are intentionally NOT overridden in the `.dark` block, so the login panel keeps its navy identity in both light and dark themes.

---

## 7. Derived Shades Policy

All derived colours **must** use `color-mix(in srgb, var(--token) X%, white|transparent)` and be defined as tokens in `index.css`. Never commit a raw hex as a derived shade.

Examples from the file:

```css
--color-primary-hover-val: color-mix(
  in srgb,
  var(--brand-navy) 88%,
  transparent
);

--color-primary-subtle-val: color-mix(
  in srgb,
  var(--brand-blue) 9%,
  var(--brand-white)
);
```

---

## 8. "Never Hardcode Colours" Rule

- ✅ **Allowed:** `var(--color-primary-val)`, `var(--color-status-done-bg)`, `color-mix(in srgb, var(--brand-blue) 80%, transparent)`, `text-primary`, `bg-surface-card`, `border-text-muted`
- ❌ **Forbidden:** `#033a64`, `rgb(3, 58, 100)`, `hsl(200 50% 15%)`, `bg-blue-600`, `text-gray-500`, `bg-[#1e3a8a]`, any literal colour string in JSX `style` props or SVG `fill`/`stroke` attributes

---

## 9. Exception List (allowed one‑line comment)

> // [exception reason]: logo/assets, third‑party embeds, `transparent`/`inherit`/`currentColor`

- Logo/image assets (`public/favicon.svg`, `public/icons.svg`, `src/assets/*.svg`)
- Third‑party embeds (maps, charts from external libraries where token conversion would require significant re‑work)
- `transparent`, `inherit`, `currentColor` in SVG or CSS

---

## Token Table Summary

| Category | Tokens |
|----------|--------|
| Primitives | `--brand-navy`, `--brand-blue`, `--brand-orange`, `--brand-red`, `--brand-green`, `--brand-white`, `--brand-page`, `--brand-border`, `--brand-ink`, `--brand-muted`, `--orange-ink`, `--orange-text` |
| Light roles | `--color-primary-val`, `--color-primary-hover-val`, `--color-primary-light-val`, `--color-primary-subtle-val`, `--color-primary-ring-val`, `--color-secondary-val`, `--color-secondary-hover-val`, `--color-secondary-light-val`, `--color-accent-val`, `--color-accent-hover-val`, `--color-accent-light-val`, `--color-accent-text-val`, `--color-surface-bg`, `--color-surface-card`, `--color-surface-border`, `--color-surface-muted`, `--color-scrim-val`, `--color-text-main-val`, `--color-text-muted-val`, `--color-text-inverse-val` |
| Dark roles (`.dark`) | Same light tokens with `.dark` overrides (see dark table above) |
| Status pairs | `--color-planned-bg-val`, `--color-planned-fg-val`, `--color-done-bg-val`, `--color-done-fg-val`, `--color-pending-bg-val`, `--color-pending-fg-val`, `--color-missed-bg-val`, `--color-missed-fg-val` |
| Map tokens | `--map-surface`, `--map-block`, `--map-road`, `--map-minor-road`, `--map-river`, `--map-park`, `--map-route`, `--map-route-done`, `--map-pin-pending`, `--map-pin-pending-ring`, `--map-pin-pending-ink`, `--map-pin-done`, `--map-pin-done-ring`, `--map-pin-done-ink`, `--map-pin-target`, `--map-pin-target-ring`, `--map-pin-target-ink`, `--map-geofence`, `--map-geofence-fill`, `--map-geofence-ok`, `--map-geofence-ok-fill`, `--map-label`, `--map-label-ok`, `--map-connector`, `--map-rep-a`, `--map-rep-b`, `--map-pill-scrim`, `--map-pill-badge-scrim`, `--map-pill-ink`, `--map-pill-dot`, `--map-pill-dot-ok`, `--map-pill-dot-warn` |
| Login panel | `--color-brand-panel-val`, `--color-brand-panel-raised-val`, `--color-brand-panel-hover-val`, `--color-brand-panel-border-val`, `--color-brand-panel-ink-val`, `--color-brand-panel-muted-val` |

---

**Maintained by:** Design System  
**Last reviewed:** 2026-11-14  
**Policy:** No hardcoded colours in `Client/src/` or `index.html` (outside `src/index.css`). All colours must come from the tokens above.