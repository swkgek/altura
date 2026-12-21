# Altura — Dependencies & Structure

A living reference for what this site is built from and where to change things.
Altura is a **static website**: plain HTML + CSS + JavaScript (jQuery), with **no build
step**. You edit files directly and refresh the browser.

---

## 1. Languages

| Language | Where | Role |
|---|---|---|
| HTML5 | 21 `.html` pages in `altura-html-files/` | Page content & structure |
| CSS3 | `assets/css` + `assets/vendors/*` | Styling (compiled CSS only — no SASS source) |
| JavaScript | `assets/js/altura.js` + `assets/vendors/*` | Interactivity, all jQuery-based |
| PHP | `assets/inc/sendemail.php` | The **only** server file — contact-form mail handler |

---

## 2. Root structure

```
Altura/
├─ altura-html-files/        ← THE WEBSITE — this is what you deploy
│  ├─ index.html + 20 more   ← one file per page
│  └─ assets/
│     ├─ css/
│     │   ├─ altura.css              ← main theme styles (edit these)
│     │   ├─ altura-responsive.css   ← mobile/tablet rules
│     │   ├─ color-1.css             ← colour skin (active accent colour)
│     │   └─ color-2.css             ← alternate colour skin
│     ├─ js/  altura.js        ← all custom behaviour lives here
│     ├─ images/              ← all imagery (2.3 MB)
│     ├─ inc/  sendemail.php   ← contact-form backend (needs PHP to run)
│     └─ vendors/             ← 25 third-party libraries
├─ altura-documentations/     ← the original template's help docs (NOT part of the site)
├─ node_modules/              ← local preview server only (git-ignored)
├─ package.json               ← defines `npm start` (local preview)
├─ README.md
├─ DEPENDENCIES.md            ← this file
└─ .gitignore
```

**Deploy only** `altura-html-files/`. Everything else is tooling or reference.

---

## 3. CSS / styling dependencies

| Library | Version | Purpose |
|---|---|---|
| Bootstrap | 5.0.0 | Layout grid + base components (the backbone) |
| Font Awesome Free | 5.15.1 | Icon set |
| Icomoon | custom font | Extra custom icons |
| Animate.css | — | Scroll/entrance animations (used with WOW.js) |
| bootstrap-select | — | Styled `<select>` dropdowns |
| Reey font | — | Decorative script font |

**Google Fonts** (loaded from the web in every page `<head>`):
`Manrope`, `DM Sans`, `Italianno`. To work offline or avoid the external request,
download these and self-host under `assets`.

---

## 4. JavaScript dependencies (jQuery plugins)

All 25 vendor folders under `assets/vendors/` are referenced by at least one page.

| Area | Libraries | Version |
|---|---|---|
| Core | jQuery | 3.5.1 |
| Core | Bootstrap bundle | 5.0.0 |
| Sliders | Owl Carousel / Swiper / tiny-slider | 2.3.4 / 5.4.5 / — |
| Animation | WOW.js, jarallax (parallax), jquery.appear | — |
| Popups / galleries | Magnific Popup | 1.1.0 |
| Counters / progress | odometer, jquery-circle-progress, knob, countdown | — |
| Portfolio filtering | isotope | — |
| Forms | jquery-validate, jquery-ajaxchimp (Mailchimp) | — |
| Range sliders | noUiSlider + wNumb | — |
| Before/after image | twentytwenty | — |
| Language menu | language-switcher (jquery.polyglot) | — |

> These load on most pages regardless of whether that page uses the feature. If you
> later delete pages/features, you can remove the matching folder **and** its
> `<link>`/`<script>` tag from the pages that referenced it.

---

## 5. External / API dependencies (the ones to actively manage)

| Service | Where | Status / action needed |
|---|---|---|
| **Google Fonts** | `<link>` in every page `<head>` | Works out of the box. Self-host to remove the external call. |
| **Google Maps** | `contact.html` — an `<iframe>` embed | Shows a **placeholder location (Costco, USA)**. Replace the iframe `src` with your own embed from [google.com/maps → Share → Embed a map]. No API key needed for the iframe. |
| **Mailchimp newsletter** | `altura.js` (ajaxChimp) | **Dormant.** The script looks for a form with `class="mc-form"` and a `data-url="<your Mailchimp form-action URL>"`, but no page has one yet. Add those to a form to activate it. |
| **YouTube** | video-popup links (e.g. `index.html`) | Replace the placeholder `youtube.com/watch?v=…` URLs with your own videos. |
| **Contact form email** | `contact.html` → `assets/inc/sendemail.php` | Needs **PHP hosting** to actually send mail, and the recipient address must be set inside `sendemail.php`. For free static hosting (Netlify/Vercel/GitHub Pages), swap the form to a service like Formspree/Netlify Forms and delete the PHP file. |
| Analytics | — | **None installed.** Add Google Analytics / Plausible yourself if you want tracking. |

---

## 6. What was removed in the cleanup (so the site is leaner)

- **Unused libraries deleted:** `vendors/responsive` (empty), `vendors/custom-scroolbar`
  (tinyscrollbar — not loaded anywhere), `vendors/typed-2.0.11` (typing effect — not
  loaded anywhere).
- **Dead Typed init** removed from `altura.js` (it was guarded by a `.typed-effect`
  element that no page uses). A comment marks where to restore it.
- **Redundant Google Maps JS API script removed from all 21 pages.** It loaded over
  insecure `http://` with a third-party hardcoded API key and nothing used it (the real
  map is the iframe embed). Removing it drops a broken external request from every page.

None of these change how the site looks or behaves today.

---

## 7. How to manage content (where to edit what)

| I want to change… | Edit… |
|---|---|
| Text / sections on a page | that page's `.html` in `altura-html-files/` |
| Accent colours | `assets/css/color-1.css` (and `altura.css`) |
| Fonts | the `<link>` tags in each page `<head>` + `font-family` in `altura.css` |
| Images | replace files in `assets/images/` (keep the same filename, or update the `src`) |
| Behaviour / sliders / counters | `assets/js/altura.js` |
| Contact-form recipient | `assets/inc/sendemail.php` |
| Map location | the `<iframe>` in `contact.html` |

> ⚠️ **Important for a static site:** the header, navigation menu, and footer are
> **copied into every one of the 21 pages**. Changing the menu means making the same
> edit in all pages. Tell me the change and I can apply it across every page at once.

---

## 8. Hosting

- **Fully static route (recommended, free):** deploy `altura-html-files/` to
  Netlify / Vercel / GitHub Pages. Requires moving the contact form off PHP (see §5).
- **PHP route:** use any PHP host (shared hosting, etc.) so `sendemail.php` can send mail.
