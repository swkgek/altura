# Task 3 — SEO, Accessibility, Performance & Mobile
## Technical Handover & Implementation Report

**Project:** Altura Risk & Compliance Ltd — marketing website (ASP.NET Core, .NET 10, Razor Pages)
**Branch:** `feature/seo-accessibility-performance` (off `main` @ `693278f`)
**Date:** 30 December 2026
**Status:** Implemented, built (Debug + Release) and locally tested — 77/77 functional regression checks pass. **Not merged, not deployed.** Awaiting review, plus the manual visual verification listed in §9.

> **Visual scope.** Fonts, font sizes, font weights, colours, backgrounds, spacing, desktop layouts,
> buttons and card styling are unchanged. The only authorised visual changes are the three mobile
> defect corrections in §5 and the favicon replacement in §6. One focus-styling addition was drafted
> and then **reverted** before completion — see §8.1.

---

## 1. Executive summary

| Area | Outcome |
|---|---|
| SEO | Per-page title/description, canonical, Open Graph, Twitter Card and Schema.org JSON-LD on all 11 pages; config-driven `robots.txt` and `sitemap.xml`; one `<h1>` per page; indexing held closed until launch |
| Accessibility (non-visual) | `<main>` landmark, keyboard skip link, accessible names and state on the menu controls, Escape-to-close, duplicate icon links removed from the a11y tree, meaningful `alt` text, article heading order corrected |
| Performance | Home page **24.83 MB → 1.91 MB**; the other four main pages **1.73 MB → 0.30 MB** each; text assets **1.05 MB → 0.20 MB** on the wire |
| Mobile | Three measured defects fixed (phone header inset, stranded tablet hamburger, oversized card images); zero horizontal overflow across 70 page/viewport combinations |
| Favicon | Template placeholder replaced with the Altura brand chevron; broken `site.webmanifest` repaired |
| Deferred | Colour-contrast and section-tagline heading-order findings — both need visual change, so both are documented rather than applied (§8) |

Measurement was entirely programmatic: headless Edge driven by `puppeteer-core` for DOM geometry and computed styles, `axe-core` 4.14.1 for WCAG rules, `sharp` for image work and PSNR fidelity checks, and a PowerShell HTTP suite for functional regression. No screenshots were taken or analysed.

---

## 2. Starting position

The branch already carried uncommitted work: per-page `ViewData` titles and descriptions, `h2 → h1` promotion on the page-header banners, and four new (untracked) SEO service files wired into `Program.cs` and `_Layout.cshtml`. That work is retained as-is; this report covers finishing it and the remaining accessibility, performance and mobile items.

Measured baseline, captured before any change in this sweep:

```
### /            total 24.83 MB   (image 23,796 KB, stylesheet 710 KB, script 668 KB, font 239 KB)
### /about       total  1.73 MB
### /services-1  total  1.73 MB
### /faq         total  1.73 MB
### /contact     total  1.73 MB
GRAND TOTAL across 5 pages: 31.75 MB
```

No `Cache-Control` and no `Content-Encoding` were present on any asset.

---

## 3. SEO

### 3.1 What the pre-existing services already did
`Services/SeoOptions.cs`, `SeoService.cs`, `ISeoService.cs` and `SeoEndpoints.cs` build all SEO metadata from the `Seo` configuration section. Canonical, Open Graph and sitemap URLs are derived from `Seo:ProductionBaseUrl` plus the local request path, **never** from the `Host` or `X-Forwarded-*` headers, which a caller can spoof.

Indexing is gated three ways, all of which must be true: `Seo:AllowIndexing` is `true`, the app is in the `Production` environment, and the request host is in the `Seo:IndexableHosts` allow-list. The temporary SmarterASP.NET hostname is deliberately absent from that list, so the staging domain cannot be indexed even after launch.

### 3.2 Completed in this sweep

| Change | File |
|---|---|
| `og:type = "article"` on the three article pages (the layout already supported the override) | `Pages/articles/*.cshtml` |
| JSON-LD script tag emitted raw, because Razor was HTML-encoding the `+` in the type attribute as `application/ld&#x2B;json` | `Pages/Shared/_Layout.cshtml` |
| `favicon.ico` added to the icon set with `sizes="any"` (pre-existing in the branch) | `Pages/Shared/_Layout.cshtml` |

The JSON-LD encoding was functionally harmless — HTML parsers decode attribute character references, and the DOM reported `application/ld+json` correctly — but the served markup now reads as expected for a reviewer or a regex-based crawler. The JSON itself is still serialised by `System.Text.Json`, whose default encoder escapes `<`, `>` and `&`, so no value can break out of the `<script>` element.

### 3.3 Verified state

All 11 pages return exactly one `<h1>`, plus a title, a description of 60+ characters, a canonical link, Open Graph tags and parseable JSON-LD (regression checks 13.1–13.10).

```
robots.txt   ->  User-agent: *
                 Disallow: /                     (pre-launch; sitemap deliberately not advertised)
sitemap.xml  ->  10 <loc> entries, all https://alturarisk.co.uk/...
                 blocked template pages and /Error excluded
X-Robots-Tag ->  noindex, nofollow                (on every response, every environment, until launch)
```

### 3.4 Go-live switch

At launch, set `Seo:AllowIndexing=true` in production configuration (or `Seo__AllowIndexing=true` as an environment variable) **and** confirm the live host matches `Seo:IndexableHosts`. `robots.txt` then flips to `Allow: /` and advertises the sitemap automatically; no code change and no redeploy of markup is needed.

---

## 4. Accessibility — implemented (non-visual only)

| # | Change | Rationale |
|---|---|---|
| 4.1 | `<main id="main-content" tabindex="-1">` wraps `@RenderBody()` | Landmark navigation for assistive technology |
| 4.2 | Skip link `Skip to main content` as the first focusable element | WCAG 2.4.1. Zero size and clipped until focused, so it occupies no layout space and is invisible to pointer users |
| 4.3 | Menu toggler given `role="button"`, `aria-label="Open navigation menu"`, `aria-controls="mobile-nav"`, `aria-expanded` | It was an `<a href="#">` containing only an icon, so it had no accessible name at all |
| 4.4 | Off-canvas close control converted from `<span>` to `<button type="button">` with `aria-label="Close navigation menu"` | A `<span>` is not focusable or operable by keyboard. `altura-brand.css` zeroes the user-agent border and padding so it renders identically |
| 4.5 | `aria-expanded` kept in step with the panel, plus Escape-to-close returning focus to the toggler | Appended to `assets/js/altura.js`; it observes the `.expanded` class the template's own handler toggles rather than duplicating the toggle logic |
| 4.6 | Scroll-to-top link given `aria-label="Back to top"` | Icon-only link with no accessible name |
| 4.7 | 17 duplicate icon-only links marked `aria-hidden="true" tabindex="-1"` (8 service cards × 2, 7 sector cards, 2 on the error page) | Each duplicates an adjacent titled link to the same destination. Removing them from the a11y tree and the tab order eliminates the unnamed-link failures and the redundant tab stops |
| 4.8 | Meaningful `alt` text on the four content photographs (hero, two About images, the consultant portrait) | They carried `alt=""`. Decorative shapes correctly keep `alt=""` |
| 4.9 | `.mobile-nav__container` changed from `<div>` to `<nav aria-label="Mobile">`; decorative icons given `aria-hidden="true"` | All template CSS and JS selectors are class-based, so nothing else is affected |
| 4.10 | Article body headings `h3 → h2` (5 per article, 15 total); the `.altura-article__cta` heading stays `<h3>` | The documents ran `h1 → h3`, skipping a level. `.altura-article h3` is Altura's own fully-specified rule, so extending the selector to `h2` preserves rendering exactly |
| 4.11 | Mobile menu LinkedIn link pointed at the real profile instead of `href="#"` | Dead link |

The contact form needed no change: it already had programmatic labels, `aria-describedby`, `role="alert"` on the validation summary, `aria-live` status banners, and a honeypot that is `aria-hidden` with `tabindex="-1"`.

### 4.12 axe-core result

11 pages scanned at 1440px and 390px, rules `wcag2a, wcag2aa, wcag21a, wcag21aa, best-practice`:

| | Before | After |
|---|---|---|
| Total violation findings | 36 | **30** |
| `color-contrast` | 96 nodes | 96 nodes (deferred — §8.2) |
| `heading-order` | 24 nodes | 18 nodes (article pages now clean; remainder deferred — §8.3) |
| All other rules | 0 | **0** |

Every rule other than those two passes on every page at both viewports. The two remaining rule families both require colour or markup changes outside the authorised visual scope.

---

## 5. Mobile defect corrections

All three were found by DOM measurement, not by eye, and the measurements are reproducible.

### 5.1 Phone header had no vertical breathing room

At ≤767px the bar collapsed to exactly the 60px logo height, so the logo sat flush against both the top edge and the 1px bottom rule. Tablet and desktop give it a 20px inset.

| Viewport | Header height | Logo image `y` |
|---|---|---|
| 320 / 360 / 390 / 414 — before | 60px | 0 (flush) |
| 320 / 360 / 390 / 414 — after | 80px | 10 |
| 768 / 1024 / 1440 — unchanged | 100px | 20 |

Fix: `.main-header--one .main-header-one__bottom { padding: 10px 0; }` at ≤767px.

### 5.2 Hamburger stranded mid-bar on tablets

`.main-menu__inner` is a `justify-content: space-between` flex row and the toggler is its **second** child. Between 768px and 1199px — where the desktop menu list is hidden but the phone-number block is not — space-between placed the hamburger between the logo and the menu area instead of at the right edge.

| Viewport | Toggler `x`..`right` before | After |
|---|---|---|
| 768 | 255..281 | **742..768** |
| 900 | — | 874..900 |
| 1024 | 310..336 | **998..1024** |
| 1199 | — | 1173..1199 |
| ≤767 | 274..300 (already right) | 274..300 (unchanged) |
| ≥1200 | `display: none` | `display: none` |

Fix: `order: 1` on the toggler below 1200px, making it the last flex item, plus the same 20px right inset the phone layout already had. The phone-number block keeps its 1px left divider and now sits between the logo and the toggler.

### 5.3 Service card images were double the intended height on phones

The mobile polish block sets `.feauters-two__single .img-holder .inner img { height: 130px }` at ≤767px. A later block in the same stylesheet re-declared the **same selector at the same specificity** with `height: 260px`, so the later rule won and the mobile override was dead. On a 144px-wide card that produced a 260px-tall portrait crop.

| Viewport | Card before | Card after | Image height |
|---|---|---|---|
| 320 | 144×355 / 144×376 | **144×225 / 144×246** | 260px → **130px** |
| 360 | 164×355 / 164×376 | 164×225 / 164×246 | 260px → 130px |
| 390 | 179×355 / 179×376 | 179×225 / 179×246 | 260px → 130px |
| 414 | 191×355 / 191×376 | 191×225 / 191×246 | 260px → 130px |
| 768 / 1024 / 1440 | 330×364 / 210×364 / 270×364 | **unchanged** | **unchanged at 260px** |

Fix: the mobile rule restated after the conflicting declaration so the cascade resolves the way the design intended.

### 5.4 Card descriptions on touch devices

The card hides its title and slides a description panel up on `:hover`. A hover-less device can never settle into that state deliberately — touch browsers apply `:hover` on tap and keep it applied — so on a phone the description was either unreachable or, once tapped, shown as an absolutely-positioned panel measured at **333–555px tall anchored to the bottom of a 225px card**, covering the photo and spilling out of the card.

Where there is no hover, the panel now stops being a hover reveal and becomes the card body, laid out in normal flow under the photo. **Its own styling is untouched** — verified by computed style: background `rgb(255,255,255)`, padding `22px 30px 20px`, description `17px / 32px / rgb(116,120,124)`. The `.title-holder` above it is hidden because the panel repeats the same title and link verbatim.

Verified with CDP media emulation (`hover: none`, `pointer: coarse`):

| Device | Description | Panel | Spill (top/bottom/right) |
|---|---|---|---|
| 320 touch | **visible** on all 8 cards | 461–555px | 0 / 0 / 0 |
| 390 touch | **visible** on all 8 cards | 367–491px | 0 / 0 / 0 |
| 768 touch | **visible** on all 8 cards | 175–239px | 0 / 0 / 0 |
| 1440 mouse | hidden at rest, revealed on hover | unchanged | n/a — original behaviour intact |

Under emulated `hover: hover`, hovering a card still sets the title to `opacity: 0` and the overlay to `visibility: visible`, exactly as designed.

> **Trade-off to review.** The approved phone layout is a two-up grid, so each card is 144–191px wide. Showing the description there gives a narrow text column and a longer scroll (the first card is 655px tall at 320px). If that reads poorly on a real handset, the follow-up option is a single-column grid below 576px — that is a layout change and is **not** included here.

### 5.5 Wider responsiveness sweep

10 pages × 7 widths (320, 360, 390, 414, 768, 1024, 1440) = **70 combinations, zero horizontal overflow**. `document.scrollWidth` equals `clientWidth` in every case.

Tap targets under 24×24 CSS px are all inline text links inside prose or the footer legal row (18–22px tall; width is not the constraint). WCAG 2.5.8 exempts links inline in a sentence; the standalone footer links are recorded in §8.4.

---

## 6. Favicon and web app manifest

The site shipped the purchased template's placeholder favicon, and `site.webmanifest` contained empty `name`/`short_name` with icon paths pointing at the site root (`/android-chrome-192x192.png`) rather than the favicons folder — so neither manifest icon resolved.

The icon set was regenerated from the Altura brand chevron, taking the two path definitions and the two brand hex values (`#0b54ce`, `#ffc400`) **verbatim** from `assets/images/Layout/Logo_tran_1.svg`. No new artwork was created. The mark sits on the same white field as the header logo, rendered at 4× and downsampled with a Lanczos kernel so the diagonals stay clean at 16px.

| File | Size | Mark fill | Bytes |
|---|---|---|---|
| `favicon-16x16.png` | 16×16 | 92% | 0.4 KB |
| `favicon-32x32.png` | 32×32 | 88% | 0.7 KB |
| `favicon-48x48.png` | 48×48 | 86% | 1.3 KB (new — the `.ico` is built from it) |
| `apple-touch-icon.png` | 180×180 | 78% | 2.9 KB |
| `android-chrome-192x192.png` | 192×192 | 78% | 3.1 KB |
| `android-chrome-512x512.png` | 512×512 | 76% | 10.0 KB |
| `favicon.ico` | 16 + 32 + 48 | — | 14.7 KB |

Verified by pixel sampling rather than by eye: every PNG contains both brand colours on a white field (blue 3.9–5.6%, yellow 2.0–3.2%, white 78.9–91.2%, the balance being anti-aliased edges), and the `.ico` header reports type 1 with three entries at 16×16, 32×32 and 48×48. The 512px icon is also the `logo`/`image` value in the Organization JSON-LD.

`site.webmanifest` was rewritten with the Altura name, `short_name: "Altura"`, corrected icon paths, `theme_color: "#0B54CE"`, `background_color: "#ffffff"` and `start_url: "/"`. No `<meta name="theme-color">` was added, because that tints the mobile browser chrome and would be a visual change.

---

## 7. Performance

### 7.1 Photography re-encoded in place

Nineteen stock photographs plus the shared page-header background were re-encoded with mozjpeg: longest edge capped at 1600px, quality 82 (88 for the grainier images), progressive, EXIF stripped. **Filenames, formats and aspect ratios are unchanged**, so no markup or CSS change was required and nothing moved on the page.

Every one of these images renders at 600 CSS px or less, so 1600px still leaves more than 2× headroom for high-DPI screens.

**20 files: 23.26 MB → 4.78 MB (−79.4%, 18.48 MB saved).**

Fidelity was checked numerically, not visually: each shipped file was compared pixel-for-pixel against the pre-optimisation original pulled from git and downscaled to identical dimensions with a Lanczos reference encode.

| File | Dimensions | Size | PSNR |
|---|---|---|---|
| `Hosp.jpg` | 1600×1067 | 322 → 107 KB | 42.7 dB |
| `ShakingHands.JPG` | 1600×1069 | 4943 → 105 KB | 42.5 dB |
| `Qual.jpg` | 1600×1067 | 328 → 92 KB | 42.3 dB |
| `Audit.jpg` | 1600×1067 | 382 → 80 KB | 41.1 dB |
| `Train.jpg` | 1600×893 | 181 → 114 KB | 40.5 dB |
| `Image2.jpg` | 1280×1600 | 869 → 176 KB | 40.0 dB |
| `Proffesional.jpg` | 1600×1067 | 384 → 139 KB | 39.1 dB |
| `Jen.jpg` | 1581×1600 | 3655 → 189 KB | 38.7 dB |
| `Retail.jpg` | 1600×1067 | 487 → 186 KB | 38.7 dB |
| `Manufact.jpg` | 1600×1065 | 568 → 221 KB | 37.7 dB |
| `fire.jpg` | 1600×1600 | 1016 → 460 KB | 36.7 dB |
| `Risk.jpg` | 1600×898 | 588 → 229 KB | 36.6 dB |
| `Construction.jpg` | 1600×1067 | 381 → 166 KB | 36.4 dB |
| `page-header-bg.jpg` | 1920×413 (unchanged) | 176 → 93 KB | 35.8 dB |
| `Office.jpg` | 1600×1067 | 836 → 377 KB | 34.3 dB |
| `Asbest.jpg` | 1600×1200 | 1094 → 510 KB | 33.9 dB |
| `Cosh.jpg` | 1600×1067 | 859 → 413 KB | 33.6 dB |
| `Civils.jpg` | 1600×1067 | 1023 → 429 KB | 33.5 dB |
| `Image1.jpg` | 1085×1600 | 4782 → 354 KB | 33.5 dB |
| `waste.jpg` | 1600×1048 | 948 → 457 KB | 31.7 dB |

Above 40 dB is visually indistinguishable; 35–40 dB is excellent at normal viewing size. The low-30s results are the grainiest photographs, where part of the measured difference is the resampling-kernel difference in the reference rather than JPEG loss. Eight images were re-encoded a second time at quality 88, from the git original rather than the q82 output, so no loss is compounded.

`page-header-bg.jpg` keeps its exact 1920×413 dimensions and is referenced the same way, so its positioning and `background-size` behaviour are unaffected.

### 7.2 Lazy loading

`loading="lazy"` added to the 15 below-the-fold photographs on the home page (8 service cards, 7 sector cards, 2 About images). The hero image stays eager.

### 7.3 Response compression

Brotli and Gzip at `CompressionLevel.Optimal`, registered before `UseStaticFiles` so the template's CSS and JS are covered. `application/xml`, `application/manifest+json`, `image/svg+xml` and `application/ld+json` were added to the default MIME list.

`EnableForHttps` is **on**, deliberately. The usual caution is the BREACH attack, which needs a secret in the response, attacker-controlled input reflected into that same response, and observable response sizes. The only secret served here is the contact form's anti-forgery token, and the page carrying it (`GET /contact`) reflects no caller-supplied input — the form POST redirects before re-rendering. There is no authenticated session and no state-changing action beyond a rate-limited enquiry email, so the reflection condition does not hold. The reasoning is recorded in `Program.cs` alongside the registration.

Measured on the wire:

| Asset | Identity | Brotli | Saving |
|---|---|---|---|
| `/` (home document) | 60,012 | 7,412 | 88% |
| `altura.css` | 232,588 | 27,671 | 88% |
| `bootstrap.min.css` | 154,881 | 24,172 | 84% |
| `swiper.min.js` | 140,942 | 36,807 | 74% |
| `jquery-3.5.1.min.js` | 89,478 | 31,935 | 64% |
| `animate.min.css` | 87,493 | 5,007 | 94% |
| `bootstrap.bundle.min.js` | 80,433 | 23,087 | 71% |
| `all.min.css` (FontAwesome) | 59,348 | 12,903 | 78% |
| `bootstrap-select.min.js` | 57,752 | 17,818 | 69% |
| `altura-responsive.css` | 48,788 | 6,786 | 86% |
| `altura-brand.css` | 44,329 | 13,405 | 70% |
| `altura.js` | 26,681 | 6,098 | 77% |
| `altura-fonts.css` | 18,664 | 984 | 95% |
| `sitemap.xml` | 834 | 221 | 74% |
| **Total** | **1,102,249** | **214,336** | **81%** |

JPEGs are correctly left alone (no `Content-Encoding`). Gzip is also negotiated and was confirmed separately — the table shows Brotli because PowerShell transparently decompresses gzip, which makes its reported length unusable.

### 7.4 Static asset caching

Nothing under `wwwroot` sent `Cache-Control` at all, so every repeat visit re-downloaded the whole template.

| Request | Header |
|---|---|
| Has the `v` cache-busting query that `asp-append-version` adds | `public,max-age=31536000,immutable` |
| Everything else (vendor bundles, images, fonts) | `public,max-age=604800` |
| Development environment | no header, so edits appear immediately |

The immutable year is safe only for fingerprinted URLs, because the URL changes whenever the file does. Everything else gets a week so an asset swap is picked up quickly.

### 7.5 Net result

| Page | Before | After |
|---|---|---|
| `/` | 24.83 MB | **1.91 MB** |
| `/about` | 1.73 MB | **0.30 MB** |
| `/services-1` | 1.73 MB | **0.30 MB** |
| `/faq` | 1.73 MB | **0.30 MB** |
| `/contact` | 1.73 MB | **0.30 MB** |
| **5-page total** | **31.75 MB** | **3.12 MB** |

Repeat visits drop further, since the 1.05 MB of text assets and the fonts now carry cache headers.

---

## 8. Deferred: accessibility items that require visual change

None of the following were applied. Each needs a change to colour, type or layout and therefore needs approval first.

### 8.1 Site-wide keyboard focus ring — drafted, then reverted

A `:focus-visible` brand ring for links and buttons was added during this sweep and then **removed** before completion, because it is a styling addition outside the approved visual design. The contact form's pre-existing focus ring is untouched.

**Implication.** Links and buttons outside the contact form rely on the browser's default focus indicator. On the dark page-header band, the navy closing CTA and the navy off-canvas menu panel, that default renders at well under the 3:1 contrast WCAG 2.4.11 expects, so a keyboard user can lose track of where focus is. This affects the main navigation, the off-canvas menu, the footer links and the CTA buttons.

A marker comment at the end of `altura-brand.css` records that the rule was deliberately not applied and points back to this section. **Proposed remediation** — the exact rule that was reverted:

```css
a:focus-visible,
button:focus-visible,
[role="button"]:focus-visible,
summary:focus-visible {
    outline: 3px solid var(--alt-blue);
    outline-offset: 2px;
}
.mobile-nav__content a:focus-visible,
.mobile-nav__close:focus-visible,
.footer-one a:focus-visible,
.altura-cta a:focus-visible,
.altura-map-card a:focus-visible {
    outline-color: var(--alt-yellow);
}
```

`:focus-visible` matches only keyboard focus, so a mouse click shows nothing and the site's appearance for pointer users is unchanged. This is the single highest-value remaining accessibility item.

### 8.2 Colour contrast — 96 nodes, WCAG 1.4.3 (AA)

Measured pairs, lowest first. All need 4.5:1.

| Foreground | Background | Ratio | Type | Where |
|---|---|---|---|---|
| `#aaacae` | `#ffffff` | **2.27** | 17px normal | Phone-number link on `/contact` |
| `#919497` | `#ffffff` | **3.04** | 17px normal | Email and phone links in the contact info cards |
| `#74787c` | `#f1f1f1` | **3.93** | 17px normal | Footer copyright line — **every page** |
| `#ffc400` | `#0b54ce` | **4.14** | 15px bold | `.altura-cta__tagline` on `/faq` (brand yellow on brand blue) |
| `#74787c` | `#fafafa` | **4.26** | 16–17px normal | Home body copy and the consultant qualification list |
| `#74787c` | `#ffffff` | **4.44** | 17px normal | Body copy on white — most pages |

Notes for whoever picks this up:

- `#74787c` on white is 4.44:1 — **0.06 short**. Darkening the body grey to roughly `#727579` clears AA across the three `#74787c` rows at once and is a change most readers would not notice.
- The two contact-link greys (`#aaacae`, `#919497`) are the worst offenders and are the least justifiable, since they are the primary call-to-action details on the contact page.
- The yellow-on-blue tagline is a genuine brand tension: `#ffc400` on `#0b54ce` cannot reach 4.5:1 without altering one of the two brand colours. Raising that text to 18.66px bold (or 24px normal) would qualify it as large text, where the AA threshold drops to 3:1 and the existing 4.14:1 already passes. That is a type-size change, not a colour change.

### 8.3 Heading order — 18 nodes, WCAG 1.3.1

The article pages were fixed (§4.10). The remainder all come from two shared template components:

- `.section-title__tagline h4` — the small eyebrow label above each section title ("About Altura", "How We Can Help", "Our Consultants"). It is an `<h4>` immediately after the page `<h1>`, so every page reports an `h1 → h4` jump. It appears nine times across the public pages (`Index` ×5, `about`, `contact`, `faq`, `services-1`).
- `h5.about-one__right-tagline` — the sub-tagline inside the About and consultant blocks, producing `h2 → h5`.

Both are decorative labels, not document structure, so the correct fix is to stop them being headings. That was **not** done here because `.section-title__tagline h4` inherits `letter-spacing: -0.03em` from the global heading reset and a `<p>` would also pick up Bootstrap's `margin-bottom: 1rem`. Converting the element therefore means re-declaring a font property and a spacing property across a component used on every page — outside the authorised scope.

**Proposed remediation:** change the markup to `<p class="section-title__tagline-text">` (and `<p class="about-one__right-tagline">`), then extend the existing selectors and add `margin: 0; letter-spacing: -0.03em;` so rendering is byte-identical. Verifiable by comparing computed styles and element rects before and after.

### 8.4 Tap-target size — WCAG 2.5.8 (AA)

The footer legal row (`Privacy Policy`, `Cookie Policy`, the company name) renders at 18–22px tall. WCAG 2.5.8's inline exception does not clearly cover a standalone footer link row. Remediation is vertical padding on `.altura-footer-legal a`, which changes footer spacing.

### 8.5 Not assessed

Keyboard focus **order** through the off-canvas menu, screen-reader walkthroughs with NVDA/JAWS/VoiceOver, and reflow at 400% zoom were not tested. axe-core and DOM measurement cannot substitute for these.

---

## 9. Manual visual verification required

Visual regression testing is **deferred to the client** by agreement. Automated checks confirmed geometry, computed styles and asset integrity, but nothing in this sweep looked at a rendered page. Please confirm on real devices:

1. **Phone header** (≤767px) — the logo should now have a 10px gap above and below instead of touching the bar edges. Bar height 80px.
2. **Tablet header** (768–1199px) — the hamburger should sit at the far right with a 20px inset; the phone-number block sits between it and the logo, keeping its 1px left divider.
3. **Service cards on a phone** — images at 130px, two per row, with the white description panel below each one. Check the narrow text column reads acceptably (see the trade-off note in §5.4).
4. **Service cards on a desktop with a mouse** — hover should still hide the title and slide the description panel up, unchanged.
5. **Photography** — all 20 re-encoded images at normal viewing size, particularly `waste.jpg`, `Civils.jpg`, `Cosh.jpg`, `Image1.jpg` and `Asbest.jpg` (the lowest PSNR results), plus `page-header-bg.jpg` as a background on every page header.
6. **Favicon** — browser tab, bookmark bar, iOS "Add to Home Screen" and Android install prompt.
7. **Keyboard pass** — Tab from the top of the page: the skip link should appear first, jump to the content, and the off-canvas menu should open, trap nothing, and close on Escape. Note where focus becomes hard to see (that is §8.1).

---

## 10. Files created and modified

**New**

```
src/Altura.Web/Services/ISeoService.cs
src/Altura.Web/Services/SeoOptions.cs
src/Altura.Web/Services/SeoService.cs
src/Altura.Web/Services/SeoEndpoints.cs
src/Altura.Web/wwwroot/assets/images/favicons/favicon-48x48.png
docs/TASK3-seo-accessibility-performance-handover.md
```

**Modified — code and markup** (478 insertions, 100 deletions across 21 text files)

```
src/Altura.Web/Program.cs                        SEO registration, X-Robots-Tag middleware,
                                                 response compression, static cache headers, SEO endpoints
src/Altura.Web/appsettings.json                  new "Seo" configuration section
src/Altura.Web/Pages/Shared/_Layout.cshtml       full head metadata, JSON-LD, skip link, <main>, favicon links
src/Altura.Web/Pages/Shared/_Header.cshtml       toggler accessible name and state
src/Altura.Web/Pages/Shared/_MobileNav.cshtml    close <button>, <nav> landmark, real LinkedIn URL
src/Altura.Web/Pages/Index.cshtml                h1, metadata, alt text, lazy loading, decorative links
src/Altura.Web/Pages/about.cshtml                h1, metadata
src/Altura.Web/Pages/services-1.cshtml           h1, metadata
src/Altura.Web/Pages/faq.cshtml                  h1, metadata
src/Altura.Web/Pages/contact.cshtml              h1, metadata, real mailto:/tel: on the card headings
src/Altura.Web/Pages/privacy.cshtml              h1
src/Altura.Web/Pages/cookies.cshtml              h1
src/Altura.Web/Pages/Error.cshtml                h1, metadata, dead "#" links repaired, decorative links
src/Altura.Web/Pages/articles/*.cshtml           og:type, h3 -> h2 heading order
src/Altura.Web/wwwroot/assets/css/altura-brand.css        mobile fixes, skip link, button reset, article h2
src/Altura.Web/wwwroot/assets/css/altura.css              h1 added to the h2 selectors
src/Altura.Web/wwwroot/assets/css/altura-responsive.css   h1 added to the h2 selectors
src/Altura.Web/wwwroot/assets/js/altura.js                aria-expanded sync, Escape-to-close
src/Altura.Web/wwwroot/assets/images/favicons/site.webmanifest  rewritten
```

**Modified — binary assets**

```
20 photographs                    23.26 MB -> 4.78 MB  (-79.4%)
6 favicon files                    0.13 MB -> 0.03 MB  (-75.6%)
```

The CSS files `altura.css` and `altura-responsive.css` gained only `h1` alongside existing `h2` selectors (`.banner-one__content .section-title h1`, `.page-header__inner h1`), so the promoted page-header headings keep exactly the type treatment the `h2` had. No property value in either file was altered.

---

## 11. Testing

Local only. Nothing was deployed.

| Suite | Result |
|---|---|
| `dotnet build -c Debug` | Succeeded, 0 warnings, 0 errors |
| `dotnet build -c Release` | Succeeded, 0 warnings, 0 errors |
| `dotnet publish -c Release` | Succeeded (framework-dependent) |
| Functional regression (14 groups, production environment) | **77 passed, 0 failed** |
| axe-core WCAG 2.1 A/AA, 11 pages × 2 viewports | 0 violations outside `color-contrast` and `heading-order` |
| Horizontal overflow, 10 pages × 7 widths | 0 findings in 70 combinations |
| Image fidelity (PSNR vs git original) | Worst case 31.7 dB, best 42.7 dB |
| Favicon pixel verification | All 7 files contain both brand colours; `.ico` has 3 correct entries |
| Visual regression | **Deferred to the client** — see §9 |

The regression suite was run against the Release build in the `Production` environment, which is the only configuration where the security headers, compression and cache headers are active.

**Groups covered:** public routes (10); blocked template pages return 404 (6); Admin/Identity blocked while the database feature is off (3); unknown route handling; `robots.txt` and `sitemap.xml` content and content types; the indexing guard (`X-Robots-Tag`, `meta robots`, canonical); five production security headers; Brotli/Gzip negotiation and JPEG exclusion; both cache-header branches; all 8 favicon/manifest files plus manifest icon resolution; the contact form (anti-forgery present, token rejection, labels, honeypot, Post-Redirect-Get with a 302 to `/contact`, invalid-POST re-render with field errors); the per-IP rate limit (429 on excess POSTs, GETs unthrottled); head metadata and single-`h1` on all 10 public pages; and the five shared layout landmarks.

Two harness notes, for anyone re-running it:

- The suite waits 65 seconds before the contact-form group and again before the throttle group, because the per-IP limiter allows 5 POSTs per minute and the two groups together exceed that.
- The Post-Redirect-Get assertion uses `HttpClient` rather than `Invoke-WebRequest`, because Windows PowerShell 5.1 cannot surface a 3xx response when `-MaximumRedirection` is 0.

With `Email:DeliveryMethod` at its `Disabled` default, a valid submission redirects and the follow-up GET shows the honest alternative-contact notice rather than a false "sent" confirmation. That is the intended behaviour from Task 1 and is asserted by the suite.

---

## 12. Remaining launch blockers

These are carried forward, not introduced by this sweep.

| # | Blocker | Owner | Reference |
|---|---|---|---|
| 1 | **Indexing is off.** `Seo:AllowIndexing` is `false` and `robots.txt` disallows everything. Nothing will be indexed until this is flipped at go-live and the live host matches `Seo:IndexableHosts` | Deploy | §3.4 |
| 2 | **Contact form cannot deliver.** `Email:DeliveryMethod` is `Disabled` in production configuration; the form shows the alternative-contact notice. Needs the Graph app registration secret (or SMTP credentials) set as an environment variable | Client / deploy | `docs/TASK1-graph-email-handover.md` |
| 3 | **Privacy and cookie policy placeholders** still need client confirmation before the site is public | Client | `docs/TASK2-client-compliance-checklist.md` |
| 4 | **Organisation facts in the JSON-LD** — the registered company name, the LinkedIn URL in `sameAs`, and `AreaServed` are taken from configuration and should be confirmed by the client before indexing is enabled | Client | `appsettings.json` → `Seo` |
| 5 | **`AllowedHosts` is `"*"`** — should be restricted to `alturarisk.co.uk` and `www.alturarisk.co.uk` in production | Deploy | carried from the technical audit |
| 6 | **No automated deployment to the production domain.** The GitHub Actions workflow targets SmarterASP.NET manually | Deploy | `.github/workflows/deploy.yml` |
| 7 | **Visual regression not performed** — see §9. The three mobile corrections and the favicon need sign-off on real devices | Client | §9 |
| 8 | **Accessibility items in §8 are unresolved**, including the keyboard focus indicator. The site does not currently meet WCAG 2.1 AA for contrast | Client decision | §8 |

---

## 13. Recommended future maintenance

1. **Re-run the regression suite before each deployment.** It is self-contained and needs only a running instance and a base URL.
2. **Keep `SeoEndpoints.PublicRoutes` in step with the pages.** Adding a Razor Page does not add it to the sitemap; the list is deliberately explicit so blocked and placeholder pages cannot leak into it.
3. **Re-optimise any new photography** before committing it. The same settings — longest edge 1600px, mozjpeg quality 82–88, EXIF stripped — keep new images in line with the existing set.
4. **Revisit the vendor bundle.** The template loads 22 stylesheets and 24 scripts, several of which (Swiper, tiny-slider, Owl Carousel, nouislider, twentytwenty, odometer, the language switcher) are not used by any current page. Removing the unused ones would cut roughly 300 KB of compressed payload, but it needs page-by-page verification and is a larger piece of work than this sweep.
5. **Tighten the Content-Security-Policy.** It still allows `'unsafe-inline'` for scripts and styles because the template relies on inline attributes. Removing those would allow a strict policy.
6. **Address §8 once visual change is approved,** starting with the focus indicator (§8.1) — it is the lowest-risk and highest-value item in the list.
