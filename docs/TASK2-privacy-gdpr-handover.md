# Task 2 — Privacy, Cookies & UK GDPR
## Technical Handover & Implementation Report

**Project:** Altura Risk & Compliance Ltd — marketing website (ASP.NET Core, .NET 10, Razor Pages)
**Branch:** `feature/privacy-gdpr` (off `main` @ `6e682a0`)
**Date:** 30 December 2026
**Status:** Implemented, built (Debug + Release) and locally tested. **Not merged, not deployed** — awaiting review and the client confirmations in the separate checklist.

> **Not legal advice.** This document and the policies were prepared to a practical, good-faith
> standard and verified against current ICO guidance (see §3). They are **not** a substitute for the
> client's own legal/DPO advice. Implementing these website changes does not, by itself, make the
> business "fully GDPR compliant" — see §9 and the client checklist.

---

## 1. Executive summary

Task 2 brings the Altura website in line with UK privacy law (UK GDPR, Data Protection Act 2018, and
the Privacy and Electronic Communications Regulations as amended by the Data (Use and Access) Act
2025). The work was **privacy-first and minimal-by-design**:

- Added a professionally written **Privacy Policy** (`/privacy`) and **Cookie Policy** (`/cookies`),
  built in the existing Altura design system.
- Audited every cookie, script, font and third-party request. The site sets **only two
  strictly-necessary first-party cookies** and uses **no analytics, advertising or tracking**.
- **Removed the only non-essential third-party elements**: the Google Maps `<iframe>` (replaced with
  a non-tracking location card) and **Google Fonts are now self-hosted**, so the site makes **no
  third-party requests** and sets **no third-party cookies**.
- Because only strictly-necessary cookies remain, **no cookie consent banner is legally required** —
  and none was added (avoiding unnecessary friction).
- Added a clear **privacy notice** beside the contact-form submit button and **legal links** in the
  footer.
- Tightened the **Content-Security-Policy** to match (no external font/frame origins).
- Produced a **client confirmation checklist** of the business/legal items only Altura can complete.

Existing functionality — the Microsoft Graph contact-form email (Task 1), anti-forgery, honeypot,
validation, per-IP rate limiting and the branded email templates — is **fully preserved and
re-verified**.

---

## 2. Initial audit findings

| Area | Finding |
|---|---|
| Analytics / advertising / tracking | **None.** No Google Analytics, Tag Manager, Meta Pixel, Hotjar, etc. (confirmed by code search and `DEPENDENCIES.md`). |
| First-party cookies | Two, both ASP.NET Core and strictly necessary (see §6). |
| Google Fonts | Loaded from `fonts.googleapis.com` in `_Layout` (3 families) — a third-party request transmitting the visitor's IP to Google. **Now self-hosted.** |
| Google Maps | An `<iframe>` embed on the About page (`maps.google.com`) that set Google cookies on page load. **Removed / replaced.** |
| Web storage | Only the `tiny-slider` library's optional `localStorage`, and only if a slider is present. **Defensively disabled.** |
| Language switcher (polyglot) | Present in the template but dormant (no trigger element); contained leftover demo code. No cookies; left in place but inert. |
| Mailchimp (ajaxChimp) | Present but dormant (no newsletter form). No requests. |
| Obsolete file | A vendor demo page (`reey-font/reey-regular-demo.html`) loaded jQuery from a remote Google CDN. **Deleted.** |
| Enquiry storage | No database; enquiries are emailed only (nothing persisted by the website). |

**Conclusion:** after removing the Maps iframe, self-hosting fonts and disabling the slider's web
storage, the website uses **only strictly-necessary first-party cookies and makes no third-party
requests**.

---

## 3. Applicable legal requirements & authoritative references

Verified against ICO guidance (United Kingdom), December 2026. *Content below is paraphrased/summarised
for compliance with licensing restrictions.*

- **UK GDPR & Data Protection Act 2018** — the core data-protection framework.
- **Data (Use and Access) Act 2025 (DUAA)** — amends (does not replace) UK GDPR, the DPA 2018 and
  PECR. Its cookie changes took effect **5 February 2026**; they permit **consent-free use of certain
  low-risk cookies** (e.g. first-party statistical/analytics and appearance/performance). Altura uses
  none of these, so its position is unchanged. ICO: https://ico.org.uk/about-the-ico/what-we-do/legislation-we-cover/data-use-and-access-act-2025/
- **PECR / "storage and access technologies"** — the ICO's finalised guidance (29 April 2026)
  requires that you inform users about, and obtain consent for, cookies and similar storage
  **unless an exception applies** (notably *strictly necessary* for a service the user requested).
  Web storage is in scope. Altura's two cookies are strictly necessary → exempt → no banner required.
  ICO: https://ico.org.uk/for-organisations/direct-marketing-and-privacy-and-electronic-communications/guidance-on-the-use-of-storage-and-access-technologies/ (see *What are the exceptions?* and *What are the PECR rules?*).
- **Right to be informed (privacy notice)** — must set out the controller, purposes, lawful basis
  (explaining any legitimate interests), retention, recipients, individual rights, and the right to
  complain to the ICO. ICO: https://ico.org.uk/for-organisations/uk-gdpr-guidance-and-resources/individual-rights/the-right-to-be-informed/
- **Lawful basis** — for responding to enquiries we rely on **legitimate interests** (Art 6(1)(f));
  where an enquiry concerns a possible contract, Art 6(1)(b) may also apply. ICO: https://ico.org.uk/for-organisations/uk-gdpr-guidance-and-resources/lawful-basis/
- **Data protection fee** — most controllers must register/pay the ICO fee (tiered, approx £40–£2,900).
  This is an Altura organisational action. ICO: https://ico.org.uk/for-organisations/data-protection-fee/
- **Complaints** — individuals may complain to the ICO: https://ico.org.uk/make-a-complaint/

**Limitation:** the ICO pages above were used as the authoritative source. Statute text (DUAA 2025 /
PECR) was summarised from ICO guidance rather than quoted from legislation; where precise legal
wording matters, Altura should confirm with its own adviser.

---

## 4. Implementation decisions & rationale

1. **No consent banner.** Only strictly-necessary cookies are used, which are exempt under PECR. A
   banner would add friction and imply a choice that does not exist. We instead explain the position
   transparently in the Cookie Policy. *(This is the ICO-recommended approach — don't ask for consent
   you don't need.)*
2. **Self-host Google Fonts** rather than keep the third-party link. Fonts do not set cookies, but
   loading them from Google transmits the visitor's IP to a third party. Self-hosting removes that
   transfer entirely and improves reliability/performance. The font CSS was mirrored **verbatim**
   from Google (same `@font-face` rules and `unicode-range`), with only the URLs rewritten to local
   files, so rendering is unchanged.
3. **Replace the Maps iframe with a static card**, not gate it behind consent. The embed's only
   purpose was to show a general location ("Leeds, UK"); a branded card plus a user-initiated "View
   on Google Maps" link conveys the same information with **zero third-party cookies** and no consent
   machinery.
4. **Disable tiny-slider web storage** defensively (`useLocalStorage = false`) so that even if a
   slider is used, no non-essential web storage is written.
5. **Privacy notice, not a consent checkbox**, on the contact form. Processing relies on legitimate
   interests, so a mandatory "I consent" tick-box is both unnecessary and (for this basis) wrong. The
   notice explains use and links to the policy, and makes clear enquiries are **not** marketing.
6. **No database for enquiries** (unchanged) — data minimisation; nothing is persisted by the site.
7. **Placeholders, not invented facts.** Registered office, company number, ICO reference, retention
   periods and the transfer position are shown as highlighted "[to be confirmed]" placeholders and
   listed in the client checklist.

---

## 5. Files created and modified

**Created**
- `src/Altura.Web/Pages/privacy.cshtml` (+ `privacy.cshtml.cs`) — Privacy Policy page (`/privacy`).
- `src/Altura.Web/Pages/cookies.cshtml` (+ `cookies.cshtml.cs`) — Cookie Policy page (`/cookies`).
- `src/Altura.Web/wwwroot/assets/css/altura-fonts.css` — self-hosted @font-face rules.
- `src/Altura.Web/wwwroot/assets/fonts/*.woff2` — 13 self-hosted font files (Manrope, DM Sans, Italianno).
- `src/Altura.Web/wwwroot/assets/fonts/{Manrope,DMSans,Italianno}-OFL.txt` + `README.md` — font
  licences (all three families are SIL Open Font License 1.1) and a maintainer note. The OFL requires
  the licence text to be distributed with the fonts; the README also maps each `.woff2` to its family.
- `docs/TASK2-privacy-gdpr-handover.md` (this document).
- `docs/TASK2-client-compliance-checklist.md` — the client confirmation checklist.

**Modified**
- `src/Altura.Web/Pages/Shared/_Layout.cshtml` — swapped 3 Google Font links + gstatic preconnect for the local `altura-fonts.css`.
- `src/Altura.Web/Pages/Shared/_Footer.cshtml` — added Privacy/Cookie links (Company column + copyright bar).
- `src/Altura.Web/Pages/contact.cshtml` — added the privacy notice beside the submit button.
- `src/Altura.Web/Pages/about.cshtml` — replaced the Google Maps iframe with the non-tracking location card.
- `src/Altura.Web/Program.cs` — tightened the CSP (`style-src`/`font-src` drop Google; `frame-src 'none'`).
- `src/Altura.Web/wwwroot/assets/js/altura.js` — tiny-slider `useLocalStorage = false`.
- `src/Altura.Web/wwwroot/assets/css/altura-brand.css` — styles for the legal pages, footer legal links, contact notice and map card.
- `docs/TASK1-graph-email-handover.md` — corrected the unused-secret deletion date to 30 December 2026.

**Deleted**
- `src/Altura.Web/wwwroot/assets/vendors/reey-font/reey-regular-demo.html` — obsolete demo page loading a remote CDN.

**Not touched (intentionally):** Microsoft Graph email code, Entra/Exchange RBAC, production secrets,
hosting configuration, DNS, the database feature (remains off).

---

## 6. Cookie & third-party technology inventory

**Cookies set by the website (first-party, strictly necessary):**

| Cookie | Purpose | Category | Expiry |
|---|---|---|---|
| `.AspNetCore.Antiforgery.<id>` | Anti-CSRF protection for the contact form | Strictly necessary | Session |
| `.AspNetCore.Mvc.CookieTempDataProvider` | Carries the "message sent" confirmation across the post-submit redirect | Strictly necessary | Session / transient |

Both are set only in connection with the contact form, are first-party, and are exempt from consent.

**Web/local/session storage:** none set by the site (tiny-slider storage disabled).

**Third-party requests / cookies:** **none.** Fonts are self-hosted; the Maps iframe was removed; no
analytics/ads/social embeds.

**Client-side libraries (all self-hosted, first-party):** jQuery, Bootstrap, FontAwesome, WOW,
owl-carousel, swiper, tiny-slider, magnific-popup, jarallax and other template vendors. These are
served from the Altura domain and do not call out to third parties or set cookies.

---

## 7. Personal data flow

```
Visitor completes /contact form (name, email, [phone], [subject], message)
        │  HTTPS; anti-forgery + honeypot + per-IP rate limit + validation
        ▼
ContactModel.OnPostAsync  (no database write)
        ▼
IEnquiryMailer → Microsoft Graph (app-only) sends two emails as enquiries@alturarisk.co.uk:
        ├─ internal notification → enquiries@alturarisk.co.uk  (Reply-To = the customer)
        └─ acknowledgement       → the customer               (Reply-To = enquiries@)
        ▼
Emails stored in the Microsoft 365 (Exchange Online) mailbox — the only place the data is retained
```

- **Personal data:** the contact-form fields, plus limited technical data (IP, timestamp) in the
  hosting provider's server logs.
- **Controller:** Altura Risk & Compliance Ltd. **Processors:** the hosting provider; Microsoft 365.
- **Not stored by the website**; not written to application logs (Task 1 removed PII from logs).

---

## 8. Testing results (local)

Environment: ASP.NET Core Production profile locally, File email mode, database feature off. No
production credentials were used.

| Test | Result |
|---|---|
| Build — Debug & Release | ✅ 0 errors, 0 warnings |
| Routes `/`, `/about`, `/services-1`, `/faq`, `/contact`, `/privacy`, `/cookies` | ✅ all HTTP 200 |
| Privacy & Cookie pages render with correct content | ✅ (controller/ICO; cookie inventory) |
| Footer legal links present on pages | ✅ `/privacy` and `/cookies` |
| Self-hosted fonts load; **no** `googleapis` in HTML | ✅ `altura-fonts.css` linked; no Google host |
| CSP header present and tightened | ✅ `frame-src 'none'`, `font-src 'self' data:`, no `googleapis` |
| About page: Maps iframe removed, static card present | ✅ |
| Contact form: privacy notice + policy link shown | ✅ |
| Anti-forgery cookie set on contact page | ✅ |
| Contact — valid submission (File mode) | ✅ redirect + 2 branded emails written |
| Contact — invalid submission | ✅ 200 with validation errors, 0 emails |
| Contact — honeypot | ✅ silently discarded, 0 emails |
| Contact — missing anti-forgery token | ✅ 400, 0 emails |
| Contact — per-IP rate limit (valid submissions) | ✅ 5 allowed, then **429** (unchanged from Task 1) |
| Disabled email mode | ✅ alternative-contact notice, no false success, 0 emails |
| Regression — existing public pages | ✅ load and render correctly |

**Note on the rate-limit test:** a *token-less* rejected POST is shown to the client as `400`
because `UseStatusCodePagesWithReExecute("/Error")` re-executes the request (a known, documented
behaviour from Task 1); a *valid-submission* burst shows the clean `429`, confirming the limiter is
intact.

**Not tested locally (browser-interactive / hosted):** pixel-level mobile rendering and
assistive-technology walkthroughs were reviewed via markup/CSS (semantic headings, focus-visible
styles from Task 1, labelled links) but not run through a screen reader; and behaviour on the live
HTTPS host. See §12 for the hosted re-checks.

---

## 9. Data protection & security review (website vs organisation)

**Controls implemented in the website (our responsibility):**
- **Data minimisation** — only necessary contact fields; no database; optional fields clearly optional.
- **No PII in logs** — delivery/mailer logs record only the business mailbox (Task 1).
- **Transport security** — HTTPS redirection + HSTS (Production); whole site over TLS on the host.
- **Security headers** — CSP (now tightened), `X-Content-Type-Options`, `X-Frame-Options`,
  `Referrer-Policy`, `Permissions-Policy`.
- **Form protection** — anti-forgery tokens, honeypot, server-side validation, per-IP rate limiting.
- **No PII in URLs** — the form posts in the request body; no personal data in query strings.
- **Error handling** — failures show a friendly message and never a false success; no secrets/PII in
  error output.
- **Browser storage** — none non-essential.
- **Credential management** — the Graph secret lives only in the host's environment variables
  (Task 1); nothing in source control.
- **Third-party transfers** — eliminated at the website layer (self-hosted fonts, no embeds).

**Organisational responsibilities (Altura — see the client checklist):**
- ICO data protection fee registration; retention schedule and deletion; handling of access/rights
  requests; breach procedure; processor agreements (Microsoft 365, hosting); confirming the
  international-transfer position; limiting internal mailbox access; approving the policies and
  completing the company-detail placeholders.

**Not modified (as instructed):** Microsoft Entra configuration, Exchange RBAC, production secrets,
hosting environment and DNS.

---

## 10. Client confirmation checklist

A separate, non-technical checklist is provided for the client at
**`docs/TASK2-client-compliance-checklist.md`**. In summary, before public launch Altura must confirm:
registered company details (name/number/place/office), ICO fee registration + reference, enquiry
retention period, readiness for rights requests and breaches, processor terms, and approval of the
policies. Mandatory vs conditional vs recommended items are distinguished there.

---

## 11. Production deployment & acceptance instructions

This is a standard code change (new pages, markup/CSS/JS, CSP) with **no configuration, secret, DNS
or Microsoft 365 changes**. Deployment follows the same controlled path as Task 1.

1. **Review & complete placeholders** — once the client confirms the checklist items, fill the
   privacy-policy placeholders (registered office, company number, ICO reference, retention period,
   transfer position) and the footer company-detail disclosure.
2. **Open a PR** from `feature/privacy-gdpr` → `main`; review the diff.
3. **Merge** to `main`.
4. **Deploy** via the existing GitHub Actions **"Deploy to SmarterASP.NET (Production)"** workflow
   (`workflow_dispatch`, main-only, Release publish, Web Deploy, HTTPS smoke test).
5. **No env/secret/DNS changes** are needed for this task.

**Hosted acceptance checks after deployment:**
- `/privacy` and `/cookies` load and render correctly; footer links work on desktop and mobile.
- View source / network tab: **no requests to `fonts.googleapis.com`, `fonts.gstatic.com` or
  `maps.google.com`**; fonts load from the Altura domain.
- Browser dev-tools → Application → Cookies: only the two `.AspNetCore.*` cookies appear, and only
  after visiting `/contact`; no local/session storage entries.
- Submit a live test enquiry: both emails arrive, Reply-To correct (Task 1 behaviour preserved).
- Confirm the contact page shows the privacy notice and the policy links resolve.

---

## 12. Remaining risks & limitations

- **Placeholders are live until completed.** Until the client confirms the company/ICO/retention
  details, the privacy policy displays visible "[to be confirmed]" markers. These must be filled
  **before public launch** (client checklist). The page should not be publicised until then.
- **Accessibility** was reviewed at the markup/CSS level (headings, labelled links, visible focus,
  responsive tables) but not run through a screen reader; a quick AT pass on the two new pages is
  recommended.
- **Legal content is good-faith, not legal advice** (see the banner at the top). Altura should have
  the policies reviewed/approved.
- **`'unsafe-inline'`** remains in the CSP `script-src`/`style-src` because the template uses inline
  scripts/styles throughout; removing it would require a template-wide refactor (nonces/hashes). Noted
  as a future hardening item; it is unrelated to privacy/cookies.
- **`img-src https:`** was left permissive to avoid breaking any template image reference; it could be
  tightened to `'self' data:` once confirmed no external images are used.
- **Deliverability (SPF/DKIM/DMARC)** and the final custom-domain test remain the Task 1 public-launch
  items and are unaffected by this task.

---

## 13. Recommended future maintenance

- **Review the policies** at least annually, and whenever processing changes, keeping the "last
  updated" date current.
- **Before adding analytics, marketing or any third-party embed**, reassess cookies/consent — most
  such additions will require a consent banner and/or marketing consent, and this task's "no banner"
  position would no longer hold.
- **Keep fonts current** — if the design's fonts change, re-run the self-hosting step so no
  third-party font request is reintroduced.
- **Keep template vendor libraries updated** for security, even though they are inert from a privacy
  standpoint.

---

*Prepared 30 December 2026 on branch `feature/privacy-gdpr`. No production, hosting, Microsoft 365 or
DNS changes were made. Legal guidance verified against ICO sources as described in §3; this document
is not legal advice.*
