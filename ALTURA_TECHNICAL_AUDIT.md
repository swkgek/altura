# Altura Risk & Compliance — Technical Audit

**Prepared:** 21 December 2026
**Repository audited:** `github.com/swkgek/altura` (branch `main`, commit `ddea3a9`)
**Scope:** Read-only inspection. No code was modified, refactored or implemented.
**Brief audited against:** *Altura Risk & Compliance Ltd — Website development brief, 21 December 2026 (client first draft).*

### How to read this report
- **[VERIFIED]** — confirmed directly from repository evidence (file/line cited).
- **[RECOMMENDATION]** — professional advice, not present in the code today.
- **[ASSUMPTION]** — stated where something could not be verified.
- Cost and effort figures are **indicative UK estimates** for planning only, not quotes.
- No passwords, keys, connection strings or secrets are reproduced here.

> **Headline:** What exists today is a **generic third-party HTML template** with the word
> "Conbiz" replaced by "Altura". It is a static front-end shell with placeholder content,
> placeholder branding and one non-functional PHP mail script. Against the client's stated
> **initial launch requirements**, roughly **15–20% is complete** (method in §11). It is
> **not production-ready**.

---

## 1. Current Solution Architecture

### 1.1 Type of solution — [VERIFIED]
A **static website**. The only server-side artefact is a single PHP mail script
(`altura-html-files/assets/inc/sendemail.php`) that is not configured and is not currently
hosted anywhere. There is no application server, no database and no build pipeline.

### 1.2 Languages & frameworks — [VERIFIED]
| Layer | Technology | Evidence |
|---|---|---|
| Markup | HTML5 | 21 page files in `altura-html-files/` |
| Styling | CSS3 (hand-written + vendor) | `assets/css/altura.css`, `altura-responsive.css`, `color-1.css`, `color-2.css` |
| Scripting | JavaScript (jQuery 3.5.1) | `assets/js/altura.js` + `assets/vendors/*` |
| Server | PHP (one file only) | `assets/inc/sendemail.php` |
| Tooling | Node.js (dev preview only) | `package.json` → `http-server` |

No front-end framework (React/Vue/Angular), **no build system** (no Webpack/Vite/Gulp config),
and no server framework. File-type counts under `altura-html-files/`: 166 PNG, 97 JPG, 25 JS,
25 CSS, 22 HTML (21 pages + 1 vendor demo), 1 PHP, 1 ICO, 1 webmanifest.

### 1.3 Front-end libraries — [VERIFIED]
Bootstrap **5.0.0**, Font Awesome Free **5.15.1**, jQuery **3.5.1**, plus ~22 jQuery plugins
(Owl Carousel 2.3.4, Swiper 5.4.5, Magnific Popup 1.1.0, isotope, WOW.js, jarallax, odometer,
countdown, circle-progress, knob, noUiSlider/wNumb, tiny-slider, twentytwenty, jquery-validate,
jquery-ajaxchimp, jquery-appear, bootstrap-select, language-switcher, Animate.css, Icomoon,
Reey font). Web fonts via **Google Fonts** (Manrope, DM Sans, Italianno). Full inventory already
documented in `DEPENDENCIES.md`.

### 1.4 Back-end — [VERIFIED]
None, other than `sendemail.php`, which uses PHP's basic `mail()` function with **hardcoded
placeholder recipients** (`"John Doe"`, `"mail@mail.com"`). No application logic, sessions,
authentication or data persistence exist.

### 1.5 Project / folder structure — [VERIFIED]
```
Altura/
├─ altura-html-files/       ← the website (deployable static output)
│  ├─ *.html (21 pages)
│  └─ assets/ { css, js, images, inc/sendemail.php, vendors }
├─ altura-documentations/   ← original template help docs (not part of the site)
├─ node_modules/            ← dev preview server only (git-ignored)
├─ package.json / package-lock.json
├─ README.md / DEPENDENCIES.md / .gitignore
```

### 1.6 Dependencies & third-party packages — [VERIFIED]
- **Runtime:** none (all vendor JS/CSS is bundled locally in `assets/vendors/`).
- **Dev:** `http-server ^14.1.1` only (`package.json`). `npm audit` reports **0 vulnerabilities**
  for the dev dependency tree. Note: the vendored front-end libraries are **not** tracked by npm
  and are several years old (see §7.3).

### 1.7 Application entry points — [VERIFIED]
`altura-html-files/index.html` (home page). There is no server entry point.

### 1.8 Configuration files — [VERIFIED]
`package.json`, `.gitignore` only. **Absent:** `.env`, `web.config`, `.htaccess`,
`netlify.toml`, `vercel.json`, `Dockerfile`, `.github/workflows`.

### 1.9 Database connections — [VERIFIED]
None. No connection strings, ORM, migrations or data layer anywhere in the repository.

### 1.10 APIs & external integrations — [VERIFIED]
| Integration | State |
|---|---|
| Google Fonts | Active (`<link>` in every page head) |
| Google Maps | `contact.html` **iframe embed**, placeholder location ("Costco Wholesale, USA"). No API key needed. |
| Mailchimp (jquery-ajaxchimp) | **Dormant** — `altura.js` binds `.mc-form` via `data-url`, but **no `.mc-form` exists** in any page. |
| YouTube | Video pop-ups via Magnific Popup (placeholder video). |
| Analytics (GA/GTM) | **None present.** |

### 1.11 GitHub & deployment configuration — [VERIFIED]
Single GitHub repository (`github.com/swkgek/altura`, branch `main`). **No CI/CD, no deployment
configuration, and the site is not hosted anywhere.** Source currently sits in a **personal**
GitHub account.

### 1.12 Static, dynamic or full-stack? — [VERIFIED]
**Static.** The only dynamic capability (PHP mail) is unconfigured and would require PHP hosting.
For all practical purposes this is a static brochure template.

---

## 2. Existing Website Functionality

Status key: **Functional** / **Partial** / **Front-end only** / **Placeholder data** / **Not implemented**.

| Feature | Evidence | Status |
|---|---|---|
| Public-facing pages | 21 template pages (`index`, `about`, `services-1`, `services-details`, `team`, `portfolio-*`, `news-*`, `pricing`, `faq`, `testimonial`, `career`, `company-history`, `contact`, `error`, 3 homepages) | **Front-end only / placeholder** |
| Navigation & dropdowns | `index.html` header: *Home One/Two/Three*, *Services Style 01*, *Team*, *Pages* (portfolio/faq/pricing/career/error), *News*, *Contact* | **Front-end only** — works visually, but it is the template's demo menu, not the brief's structure |
| Homepage components | Sections: banner, features, about, counters, services, team, CTA, testimonials, blog, partners, info | **Front-end only / placeholder** |
| Service pages | `services-1.html`, `services-details.html` only (generic) | **Placeholder** — none of the 8 Altura disciplines exist |
| Responsive design | `<meta viewport>` present; `altura-responsive.css` + Bootstrap grid | **Partial/likely functional** (structure present; not verified across all breakpoints) |
| Branding & styling | `color-1.css` `--thm-base:#15b1c0` (teal) + grey; template logos `logo-1/2/3.png` | **Placeholder** — not Altura blue/yellow/white, not Altura logo |
| Contact / enquiry form | `contact.html` → `assets/inc/sendemail.php`; client-side validation via jquery-validate | **Partial, non-functional** — placeholder recipient, needs PHP host, minor field bugs |
| Quotation forms | — | **Not implemented** |
| Appointment booking | — | **Not implemented** |
| Downloadable documents | No PDF/DOC/brochure links found anywhere | **Not implemented** |
| News & resources | `news.html`, `news-2.html`, `news-details.html` (template blog) | **Front-end only / placeholder**, no CMS |
| Case studies & testimonials | `testimonial.html`, `portfolio-*` | **Front-end only / placeholder** |
| SEO configuration | Generic titles; `index.html` description = *"Crsine HTML Template For Car Services"*; no keywords/canonical/OG/structured data; no `robots.txt`/`sitemap.xml` | **Not implemented** (effectively mis-configured) |
| Administrative functionality | — | **Not implemented** |
| Newsletter signup | Footer form, no action, no `.mc-form` wiring | **Front-end only (dormant)** |
| Site search | `<form class="search-form" action="#">` | **Front-end only (non-functional)** |

**Contact form fields captured — [VERIFIED]:** name, phone, email, subject, message. The subject
input is mis-typed as `type="email"` and named `Subject` while `sendemail.php` reads `subject`
(lower-case) — so even on a PHP host the subject would not be captured. No "service of interest",
company, or consultation-type fields exist.

**Contact details on the site are all placeholders — [VERIFIED]:** e.g. `info@templatepath.com`,
`needhelp@packageName__.com`, `tel:01234789`. None of Altura's real details
(`jen@alturarisk.co.uk`, etc.) are present.

> **Important:** a visible interface does **not** mean working functionality. With the single
> exception of the contact form's *submission path* (which targets an unconfigured script), every
> interactive element is front-end only.

---

## 3. Client Requirements — Gap Analysis

Complexity: **L** low / **M** medium / **H** high. Phase per §10.

| Client requirement (brief) | Current implementation | Status | Outstanding development | Complexity | Dependencies | Phase |
|---|---|---|---|---|---|---|
| Branding: blue/yellow/white + Altura logo | Teal template theme, template logos | Placeholder | Apply brand palette, logo, favicons, imagery | M | Brand assets from client | 1 |
| Tagline / positioning copy | Generic template copy | Placeholder | Write & place real copy | L | Client content | 1 |
| Nav: Home, About, Services▾, Industries, Retained Consultancy, Training, Case Studies & Testimonials, Resources, Contact | Template demo menu | Partial | Rebuild IA & menus | M | Page set below | 1 |
| Dedicated page per service discipline (8 areas) | 2 generic service pages | Not implemented | Build ~8 discipline pages + sub-services | M–H | Content | 1 |
| Industries We Support | — | Not implemented | New section/page | L–M | Content | 1 |
| Retained consultancy packages (Essential/Pro/Premium) | Generic `pricing.html` | Placeholder | Build packages page/tiers | M | Pricing decisions | 1 |
| Homepage (intro, services, industries, benefits, packages, credentials, testimonials, CTAs) | Template homepage | Placeholder | Re-author all sections | M | Content | 1 |
| CTAs (Book consultation / Request quote / Speak to expert / Packages / Compliance review) | Generic buttons | Front-end only | Wire CTAs to real actions/forms | M | Forms/booking | 1 |
| General enquiry form (GDPR-compliant) | Contact form → unconfigured PHP | Partial | Working delivery + validation + consent + spam protection | M | Email integration | 1 |
| Request a Quote form | — | Not implemented | New form + delivery | M | Email integration | 1 |
| Request a Compliance Review form | — | Not implemented | New form + delivery | M | Email integration | 1 |
| Free consultation booking | — | Not implemented | Microsoft Bookings embed (recommended) | M | M365 Bookings | 1–2 |
| Downloadable company brochure | — | Not implemented | Add asset + tracked download | L | Brochure file | 1 |
| News / Resources & Insights (regularly updated) | Template blog pages | Placeholder | Content model + publishing workflow | M–H | CMS (§5) | 1→2 |
| Case studies & testimonials | Template pages | Placeholder | Real content + management | M | CMS/content | 1→2 |
| Team profiles | `team.html` template | Placeholder | Real profiles + management | L–M | CMS/content | 1→2 |
| "Update content ourselves" (self-service) | None | Not implemented | CMS / admin (see §5) | H | Architecture decision | **1-critical / 2** |
| SEO (Yorkshire/H&S keywords, from outset) | Mis-configured | Not implemented | Titles, meta, canonical, sitemap, robots, structured data, on-page SEO | M | Content/keywords | 1 |
| Google Analytics | — | Not implemented | GA4 install | L | GA4 account | 1 |
| Google Search Console | — | Not implemented | Verify (DNS TXT), submit sitemap | L | DNS access | 1 |
| Google Business Profile | — (off-site) | Not implemented | Create & verify profile | L | Client admin | 1 |
| LinkedIn integration | No real links | Not implemented | Add profile links/share | L | LinkedIn page | 1 |
| Secure hosting + SSL | Not hosted | Not implemented | Hosting + TLS (see §6) | L–M | Hosting choice | 1 |
| Privacy & cookie policies + consent | None | Not implemented | Policy pages + consent banner | L–M | Legal text | 1 |
| Backups & security | Git only | Partial | Host backups, headers, hardening | M | Hosting | 1 |
| Spam protection | None | Not implemented | CAPTCHA/honeypot + rate limit | L | Form approach | 1 |
| Microsoft 365 integration (email/calendars/Bookings) | None | Not implemented | Graph/SMTP + Bookings | M | M365 admin | 2 |
| CRM integration | None | Not implemented | Future | M–H | CRM choice | 3+ |
| Customer portal (login, docs, reports, actions, training) | None | Not implemented | Full app build | H | DB/auth | 4 |
| Online training / shop / compliance tools | None | Not implemented | Platform build + payments | H | DB/auth/payments | 5 |

**Launch vs later:** The brief's **§14 initial launch priorities** include several items that are
not achievable with the current static-only approach — notably *working enquiry/quote forms*,
*free consultation booking*, and *"ability to update content ourselves"*. These are flagged in
§10 as Phase-2-type capabilities that must be partially pulled into Phase 1.

---

## 4. Database Requirements

### 4.1 Current state — [VERIFIED]
No database exists. All content is hardcoded in HTML. Enquiries (if the form worked) would be
**emailed, not stored**.

### 4.2 What genuinely needs a database vs alternatives — [RECOMMENDATION]
| Data / feature | Needs a DB? | Lower-cost alternative for launch |
|---|---|---|
| Customer enquiries | Optional at launch | Email via form service / M365 (no DB) |
| Quotation requests | Optional at launch | Email via form service (no DB) |
| Compliance review requests | Optional at launch | Email via form service (no DB) |
| Consultation bookings | No | **Microsoft Bookings** (already in M365) |
| Editable content: services, packages, news, case studies, testimonials, team | Yes *(or a CMS data store)* | Git-based/headless **CMS** instead of a hand-built DB |
| Downloadable documents / brochures | No | **SharePoint/OneDrive** links or static files |
| Administrator accounts | Yes (when admin/portal exists) | Entra ID (Azure AD) / CMS auth |
| Roles & permissions | Yes (Phase 3+) | CMS roles initially |
| Audit logs | Yes (Phase 3+) | — |
| Customer portal data (docs, reports, actions, training) | Yes (Phase 4+) | — |

### 4.3 Recommended database technology — [RECOMMENDATION]
There is **no existing backend constraining the choice**, so the decision should follow the
chosen direction:
- **If content-editing is delivered via a CMS (recommended for launch):** no custom database is
  needed initially — a **headless or git-based CMS** stores content.
- **When a true relational store is required (Phase 2+ enquiry storage, Phase 4 portal):** given
  the client's Microsoft 365 alignment, **Azure SQL Database (serverless tier)** is the natural
  fit; a cost-first alternative is **managed PostgreSQL** (e.g. Supabase/Neon). Avoid provisioning
  a database before it is actually needed.

---

## 5. Administration & CMS

### 5.1 Current state — [VERIFIED]
There is **no admin area, no login and no CMS**. Content can only be changed by editing HTML and
re-deploying. The client's requirement to self-manage content is **not met**.

### 5.2 Key architectural finding — [VERIFIED/RECOMMENDATION]
The site is **hand-coded static HTML with duplicated headers/footers across all 21 pages**. This
is **not CMS-ready**: delivering self-service editing requires converting the design into a
templating system first. Options:

| Approach | Summary | Hosting/cost | Effort | Best when |
|---|---|---|---|---|
| **A. Static Site Generator + headless/git CMS** (e.g. Astro/11ty + Decap/Sanity) | Rebrand design becomes templates + content collections; editors use a web UI | Cheap/static | Medium | **Recommended** — keeps hosting cheap, enables editing, clean base for later APIs |
| B. WordPress | Convert template to a WP theme | Higher (PHP host, updates, security) | Medium–High | Client strongly prefers WP editing |
| C. Git-based CMS on current HTML | Add editing UI over static files | Cheapest | Medium (needs templating refactor anyway) | Minimal content types |
| D. Custom admin + database | Bespoke CMS | Highest | High | Only when custom app features (portal) justify it |

**Recommendation:** adopt **Approach A** for Phase 2, re-expressing the Phase-1 rebranded design
as templates so content (services, news, case studies, testimonials, team, documents) becomes
editable without a developer.

---

## 6. Hosting & Deployment

> Per the brief's instruction, the recommendation follows the **actual architecture**: today the
> app is **static**, so it should be hosted as static — not on an application server.

### 6.1 Recommended architecture — [RECOMMENDATION]
- **Phase 1 (static):** a static host with GitHub integration and automatic TLS — **Cloudflare
  Pages, Netlify, or Azure Static Web Apps** (all have usable free tiers). Azure Static Web Apps
  is attractive for Microsoft alignment and later Azure Functions/Entra ID.
- **Forms/email:** do **not** rely on PHP `mail()`. Use either a form service (Formspree/Netlify
  Forms) or a serverless function sending via **Microsoft 365 (Graph API/SMTP)** so enquiries land
  in `enquiries@alturarisk.co.uk`.
- **Booking:** **Microsoft Bookings** (already included in Business Standard).

### 6.2 Windows vs Linux — [RECOMMENDATION]
Irrelevant for static hosting (served from a CDN). Only if PHP were retained would Linux shared
hosting apply — **not recommended**. A future dynamic backend (Phase 2+) would most naturally be
Linux containers/serverless, or Azure App Service if a .NET/Microsoft path is chosen.

### 6.3 Environments, CI/CD, DNS, SSL — [RECOMMENDATION]
- **Environments:** `main` → production; preview deployments per pull request (built-in on all
  three hosts).
- **CI/CD:** GitHub-triggered auto-deploy (zero-config on Pages/Netlify/SWA; or a GitHub Actions
  workflow).
- **DNS (123 Reg):** point an `A`/`CNAME` (or `www`) to the host. **Preserve the existing
  Microsoft 365 email DNS records (MX, SPF, DKIM, CNAME/autodiscover) unchanged** — only add the
  web records.
- **SSL:** free, auto-provisioned by the host (Let's Encrypt/managed).
- **Secrets:** host environment variables / GitHub Actions secrets — never in the repo.
- **Backups/recovery:** Git is the source of truth; the host retains deploy history for rollback.

### 6.4 Indicative infrastructure costs (GBP) — [ESTIMATE]
| Item | Phase 1 (static) | Phase 2+ (dynamic/DB) |
|---|---|---|
| Static/app hosting | £0 (free tier) – £240/yr | £120 – £500/yr |
| Database | £0 | £60 – £400/yr (serverless) |
| Domain (123 Reg) | already owned (~£10–20/yr) | same |
| Microsoft 365 Business Standard | already owned (~£132–150/yr/licence) | same |
| Form/email service | £0 – £100/yr | included or £0–£150/yr |
| SSL | £0 | £0 |
| **Added infra beyond what's already paid** | **≈ £0 – £350/yr** | **≈ £200 – £900/yr** |

A Phase-1 launch can realistically run at **near-zero additional infrastructure cost** on top of
the domain and M365 the client already pays for.

---

## 7. Security & Compliance

### 7.1 Current controls — [VERIFIED]
- Client-side form validation (jquery-validate) on the contact form.
- Basic server-side input stripping in `sendemail.php` (crude `preg_replace`).
- No real data is stored today (so breach surface is minimal **because nothing works yet**).

### 7.2 Missing / issues to resolve before production — [VERIFIED unless noted]
| Area | Finding |
|---|---|
| Authentication/authorisation | None (not needed until admin/portal) |
| HTTPS | Not configured (not hosted) — **required at launch** |
| Email handler | `sendemail.php` uses `mail()` with user-supplied `From`; weak header handling → header-injection risk; placeholder recipient | 
| Spam protection | **None** — no CAPTCHA/honeypot |
| Rate limiting | **None** |
| CSRF protection | **None** on forms |
| XSS | Template output is static; dynamic echo in `sendemail.php` reflects limited sanitised values — review on any dynamic rebuild |
| SQL injection | N/A today (no DB); must be designed-in (parameterised queries) when a DB is added |
| GDPR / personal data | No privacy policy, **no cookie consent**, no retention policy, no consent checkbox on forms |
| Cookie consent | **None** (19 "privacy/cookie" text mentions but no policy pages and no banner) |
| Dependency vulnerabilities | Dev tree clean (`npm audit` 0); **vendored front-end libs are old** (jQuery 3.5.1, Bootstrap 5.0.0, Swiper 5.4.5, etc.) and unmanaged — review/update |
| Secure document uploads | N/A (no upload feature) |
| Backups/recovery | Git only; no host/DB backups yet |
| Admin audit logging | None (needed from Phase 3) |
| **Secret in git history** | A hardcoded **third-party Google Maps API key** (loaded over `http`) was removed from the working tree during earlier cleanup but **remains in git history at the initial commit**. *Recommendation:* treat it as exposed — it is not Altura's key, so simply ensure no Altura keys are ever committed; if it were Altura's, it would need rotating. (Key not reproduced here.) |

### 7.3 Must-fix before go-live — [RECOMMENDATION]
HTTPS; a reliable, spam-protected, GDPR-compliant enquiry path; privacy + cookie policies and a
consent banner; real contact details; removal of placeholder/foreign content.

---

## 8. External Integrations

| Integration | Essential for launch? | Recommended implementation |
|---|---|---|
| Microsoft 365 email notifications | **Yes** | Serverless function via Graph API/SMTP, or a form service forwarding to `enquiries@alturarisk.co.uk` |
| Microsoft Bookings (free consultation) | High (launch-desirable) | Embed the Bookings page; link from CTAs (uses existing M365) |
| Google Analytics (GA4) | **Yes** | Add GA4 tag sitewide + consent-gated |
| Google Search Console | **Yes** | Verify via DNS TXT at 123 Reg; submit `sitemap.xml` |
| Google Business Profile | **Yes** (off-site) | Create/verify; drives local "…Yorkshire/Leeds" searches |
| LinkedIn | **Yes** (easy) | Real profile links + share metadata (Open Graph) |
| CRM | Defer | Integrate when enquiry volume justifies (Phase 3) |

None of these are implemented today. The first five are low-effort and should be part of Phase 1.

---

## 9. Future Development & Scalability

### 9.1 Can the current architecture support the long-term ambitions? — [RECOMMENDATION]
**Not as-is.** A static HTML template cannot by itself provide logins, customer-specific
documents, dashboards, training records, payments or compliance tooling. Those require
authentication, a database, and a server/serverless backend.

However, the **visual design and brand are reusable**, and the work is **not necessarily
throwaway** if the right foundation is chosen now:

| Ambition (brief §13) | Requires | Reuse of current work |
|---|---|---|
| Secure customer portal | Auth (Entra ID/Identity), DB, backend, access control | Design/brand only |
| Customer-specific compliance docs | DB + secure file storage (SharePoint/Blob) + auth | Design only |
| Inspection/audit reports, action tracking | DB + app logic + roles | Design only |
| Training records / certification | DB + app + file storage | Design only |
| E-commerce / digital document sales | Payments (Stripe) + DB + licensing/delivery | Design only |
| Automated compliance reminders | Scheduled jobs + DB + email | Design only |
| Compliance dashboards / digital audit tools | Full web-app (SPA + API + DB) | Design/brand only |
| Subscription services | Payments + accounts + entitlements | Design only |

### 9.2 Strategic recommendation — [RECOMMENDATION]
Adopt an **SSG + API-ready architecture** at Phase 2 (per §5). That keeps Phase-1 hosting cheap
while establishing a codebase that can grow into a portal/platform by adding serverless APIs, a
database and authentication — avoiding a full rebuild in 12 months (an explicit client concern).

---

## 10. Recommended Development Roadmap

Effort in **developer-days**; commercial value as **indicative UK** figures (freelance/small-agency,
~£350–£600/day, client supplies written content). **Estimates, not quotes.**

### Phase 1 — Launch website & production deployment
- **Work:** rebrand (palette/logo/favicons), information architecture + nav per brief, ~8 service
  discipline pages, About, Retained Consultancy packages, homepage re-author, real contact details,
  working GDPR enquiry + quote + compliance-review forms (via M365/form service), brochure download,
  privacy/cookie policies + consent, SEO foundations (titles/meta/canonical/sitemap/robots/
  structured data), GA4 + Search Console + Business Profile + LinkedIn, hosting + TLS + CI/CD.
- **Dependencies:** brand assets, written content, M365 admin, DNS access.
- **Complexity:** Medium. **Effort:** ~12–22 days. **Infra:** static host (≈£0). 
- **Indicative value:** **£3,000 – £7,000**.
- **Phase-2 items that must be done in Phase 1:** functional enquiry/quote/compliance-review forms;
  consultation booking (Microsoft Bookings); a lightweight way to update news/content (either basic
  CMS now, or accept developer updates until Phase 2).

### Phase 2 — Database-driven enquiries & content management (CMS)
- **Work:** re-express design as SSG templates; headless/git CMS for services, news, case studies,
  testimonials, team, documents; optional enquiry storage + notifications; editor roles.
- **Complexity:** Medium–High. **Effort:** ~15–30 days. **Infra:** ~£120–£500/yr.
- **Indicative value:** **£4,000 – £9,000**.

### Phase 3 — Enhanced integrations & business administration
- **Work:** CRM integration, advanced M365/Bookings automation, richer admin, audit logging,
  reporting.
- **Complexity:** Medium–High. **Effort:** ~15–30 days. **Infra:** +£100–£400/yr.
- **Indicative value:** **£3,000 – £7,000**.

### Phase 4 — Secure customer portal
- **Work:** authentication (Entra ID/Identity), DB, document access, inspection/audit reports,
  compliance actions, deadlines, consultant contact; role-based access; audit logs; backups.
- **Complexity:** High. **Effort:** ~40–80 days. **Infra:** +£300–£1,000/yr.
- **Indicative value:** **£12,000 – £30,000+**.

### Phase 5 — Training, e-commerce & compliance platform
- **Work:** online courses/LMS, certificates, shop + payments (Stripe), document-pack delivery,
  compliance assessments/reminders/dashboards, subscriptions.
- **Complexity:** High. **Effort:** ~60–150+ days. **Infra:** +£500–£2,000+/yr.
- **Indicative value:** **£25,000 – £75,000+**.

---

## 11. Executive Summary

**1. What have you actually built so far?**
A rebranded instance of a third-party business HTML template (the word "Conbiz" replaced with
"Altura"). It is a **static front-end shell** of 21 placeholder pages, one dormant newsletter form,
and one unconfigured PHP contact script. [VERIFIED]

**2. Is the current solution production-ready?**
**No.** Placeholder branding/content/contact details, non-functional forms, no SEO, no privacy/
cookie compliance, not hosted, and third-party template attribution still in the footer. [VERIFIED]

**3. What % of initial launch requirements is complete, and how calculated?**
Scoring the brief's **§14 launch priorities** (0–100% each): branding 20, service pages 10,
About 15, retained packages 10, enquiry/quote forms 15, consultation booking 0, business email
100 *(already provisioned, external to the build)*, SEO 5, LinkedIn 5, brochure 0, mobile-friendly
75, self-service content 0. Average ≈ **21% including the pre-provisioned email, or ≈ 14% of the
website-build items** → headline **~15–20% complete**. (Separately, ~50–65% of the *visual
presentation layer* is reusable after rebrand — reuse ≠ requirement completion.) [ESTIMATE]

**4. What is currently visual-only?**
Navigation, all service/industry/package content, team, case studies, testimonials, news,
newsletter signup, site search, blog comment/review forms, and all CTAs. [VERIFIED]

**5. What back-end functionality is missing?**
Essentially all of it: reliable form handling/email, booking, content management, any data
storage, authentication, admin. [VERIFIED]

**6. What database infrastructure is required?**
None for a Phase-1 static launch. Phase 2 needs a content store (CMS). A relational database
(Azure SQL serverless or managed PostgreSQL) is needed for stored enquiries (optional) and for the
Phase-4 portal. [RECOMMENDATION]

**7. Most cost-effective way to get online?**
Deploy the static site to a free-tier static host (Cloudflare Pages / Netlify / Azure Static Web
Apps) with GitHub auto-deploy and free SSL; handle forms via M365/a form service; booking via
Microsoft Bookings; add web DNS at 123 Reg while preserving M365 email records. [RECOMMENDATION]

**8. Annual infrastructure cost to the client?**
Phase 1: **≈ £0 additional** beyond the domain (~£10–20/yr) and the M365 licence (~£132–150/yr)
already owned — up to ~£350/yr if paid tiers/services are chosen. Phase 2+: **~£200–£900/yr**.
[ESTIMATE]

**9. What development remains before initial launch?**
Branding, full real content, correct IA/navigation, service/industry/package pages, working
GDPR + spam-protected enquiry/quote/compliance-review forms, booking, brochure, privacy/cookie
policies + consent, SEO foundations, analytics/Search Console/Business Profile/LinkedIn, hosting +
TLS + CI/CD. [VERIFIED gap]

**10. Estimated commercial value of the completed initial (Phase 1) solution?**
**≈ £3,000 – £7,000** (indicative UK). [ESTIMATE]

**11. Can the existing architecture support longer-term ambitions?**
Not as a static template. The brand/design carry forward, but portal/training/e-commerce/
compliance tooling require an authenticated, database-backed application. Choosing an SSG + API
foundation at Phase 2 avoids a later full rebuild. [RECOMMENDATION]

**12. Immediate next steps?**
1) Confirm template **commercial licensing** (footer credits a third-party designer).
2) Agree Phase-1 scope, sitemap and content plan.
3) Gather brand assets (logo, palette, imagery) and real contact details.
4) Decide the enquiry/booking mechanism (M365 vs form service + Microsoft Bookings).
5) Stand up hosting + DNS (preserving M365 email records) and a staging URL.
6) Decide whether basic self-service content editing is needed **at** launch (pulls a Phase-2 CMS
   decision forward).

---

*End of audit. Prepared from repository evidence at commit `ddea3a9`. No application code was
modified in producing this report.*
