# Task 4 — Final Production Readiness
## Technical Handover

**Project:** Altura Risk & Compliance Ltd — marketing website (ASP.NET Core, .NET 10, Razor Pages)
**Branch:** `feature/final-production-readiness` (off `main` @ `364b347`)
**Date:** 30 December 2026
**Status:** Merged to `main` and **deployed. The site is live at https://alturarisk.co.uk.**

Earlier phases: `TASK1-graph-email-handover.md` (email), `TASK2-privacy-gdpr-handover.md` (privacy/cookies), `TASK3-seo-accessibility-performance-handover.md` (SEO, accessibility, performance, mobile). This document covers only what changed in this phase.

> **Superseded in part.** The domain, email-authentication and indexing steps described in §5, §6 and §7 below have since been carried out, and the launch blockers in §8 have been reduced. See **`TASK5-launch-handover.md`** for the verified post-launch position and the current outstanding list. The sections below are retained as the record of what was required at the time.

---

## 1. Changes completed

### 1.1 Company information
Confirmed details were verified against the Companies House public register before use:

| Detail | Value | Source |
|---|---|---|
| Registered name | Altura Risk & Compliance Ltd | Client + register |
| Company number | **17646513** | **Companies House — verified** |
| Place of registration | **England and Wales** | **Companies House — verified** |
| Company status | Active, private limited, incorporated 21 December 2026 | Companies House |
| Registered office | 33 Mayfair Mount, Leeds, LS15 8GD, United Kingdom | Client |
| Website | https://alturarisk.co.uk | Client |
| Enquiries / data protection | enquiries@alturarisk.co.uk | Client |

> The register records the registered office as "33 Mayfair Mount, **Crossgates**, Leeds, England, LS15 8GD". The site uses the client-supplied form without "Crossgates". Both resolve to the same address; confirm which form you want displayed.

All values live in the `Seo` configuration section and are read from there by the footer, the privacy policy and the structured data, so they cannot drift apart. The new keys are `CompanyNumber`, `Jurisdiction`, `RegisteredOfficeStreet`, `RegisteredOfficeLocality`, `RegisteredOfficePostalCode`, `RegisteredOfficeCountry` and `RegisteredOfficeCountryCode`.

**Footer.** The bottom bar now carries the trading disclosures a limited company's website must show under the Companies (Trading Disclosures) Regulations 2008 — registered name, place of registration, company number and registered office — using the existing `.altura-footer-legal` class, so no new styling was introduced. The registered office is marked "(not a visitor address)". The customer-facing coverage statement in the contact column is unchanged at "Yorkshire, United Kingdom".

**Structured data.** The Organization JSON-LD gained `legalName`, an `identifier` (`PropertyValue`, "Companies House company number") and a `PostalAddress` named "Registered office". `Email:WebsiteUrl` was aligned to `https://alturarisk.co.uk` (it was the `www.` form while the canonical is apex).

> The type is deliberately left as `schema.org/Organization` and **not** `LocalBusiness`. The only postal address Altura has is its registered office; `LocalBusiness` would invite search engines to present it as somewhere customers can visit.

### 1.2 Privacy and cookie policy
Updated with the proposed business arrangements. Existing structure, section numbering and legal coverage are preserved — only the items needing completion were changed.

| Section | Change |
|---|---|
| 1. Who we are | Registered name, number, jurisdiction, registered office, website and the enquiries address filled in; registered office flagged as correspondence-only; a note that no DPO is appointed and the directors handle data protection |
| 5. Contact form | Now states that enquiries are delivered to the **Microsoft 365 shared enquiries mailbox** and that **the website uses no database** (no copy kept, no login, no accounts, no portal) |
| 6. Microsoft 365 | Notes the shared enquiries mailbox is accessible only to authorised personnel |
| 9. Retention | Placeholder replaced with a retention table: unsuccessful enquiries **12 months from last meaningful contact**; client enquiries kept per contract, professional-indemnity insurance and statutory record-keeping; hosting security logs short-term. Adds "authorised personnel only" access and an explicit no-unsolicited-marketing statement |
| 10. Your rights | All data protection requests handled through enquiries@alturarisk.co.uk |
| 14. Changes | Privacy and cookie policies reviewed **at least annually** and on material change |
| Cookie policy §7 | Same annual review commitment |

No analytics or advertising tracking at launch, and strictly necessary cookies only — both already stated accurately in the existing policies and left unchanged.

**Deliberately still outstanding** (recorded as placeholders on the page, not invented):
- ICO data protection fee self-assessment and, if required, the registration reference.
- Data-residency and international transfer safeguards for hosting and Microsoft 365, and the corresponding processor terms.

### 1.3 Content
- **Error page (`/Error`, the live 404 handler)** — the last publicly visible template copy. `"OPPS!"` → `"Sorry"`; `"This Page Are Can't Be Found"` → `"We can't find that page"`; the two filler cards ("Guide to Becoming a Digital First Organization", "We're Committed to Creating Change That Matters") now link to `/services-1` and `/contact` with real labels. Markup and classes unchanged.
- Template copy elsewhere (`company-history`, `news`, `portfolio-1`, `pricing`, `team-details`, `testimonial`, and the commented-out team grid in `Index.cshtml`) is **not publicly reachable** — those routes return 404 via `Site:BlockedPaths` and the Razor comment is never rendered. Left in place for future development.
- No existing Altura copy or branding was rewritten. No qualifications, accreditations, testimonials, statistics or geographical coverage were added.

### 1.4 Production configuration
`appsettings.Production.json`:

| Setting | Before | After |
|---|---|---|
| `AllowedHosts` | `*` | `alturarisk.co.uk;www.alturarisk.co.uk;alturarisk-001-site1.htempurl.com` |
| `Seo:AllowIndexing` | (inherited `false`) | explicit `false` — **since changed to `true` at launch; see TASK5 §3.3** |
| `Features:Database` | `false` | `false` (unchanged) |
| `Email:DeliveryMethod` | `Disabled` | `Disabled` (unchanged) |

The temporary SmarterASP.NET host is included so the current deployment and the workflow's post-deploy smoke test keep working. **Remove that entry once the custom domain is live.** `Seo:AllowIndexing` is now stated explicitly in the production file so the launch switch is visible where a deployer will look.

---

## 2. Production readiness check

One targeted pass, referencing earlier evidence rather than repeating it.

| Item | Result |
|---|---|
| NuGet vulnerabilities | `dotnet list package --vulnerable --include-transitive` → **none** |
| Deprecated packages | **none** |
| Secrets in the repository | None. No credential values in any `appsettings*.json`; secrets come from environment variables; `.gitignore` covers local artefacts |
| Deployment workflow | Reviewed, no change needed: manual trigger only, main-branch guard, `contents: read` only, secrets presence-validated without echoing, TLS validation on, `App_Data` skipped, `DoNotDeleteRule` and `AppOffline` enabled, post-deploy smoke test |
| `AllowedHosts` | **Fixed** (see §1.4) |
| Pre-launch indexing | Verified still closed: `X-Robots-Tag: noindex, nofollow`, `<meta name="robots">` noindex, `robots.txt` disallows all, sitemap not advertised |
| Custom domain readiness | Application side ready. DNS, TLS and the host binding are outstanding — see §5 |

Non-essential items are listed in §7. Nothing else was changed.

---

## 3. Testing performed in this phase

Only what the changes affect. The Task 3 suite was **not** re-run.

| Test | Result |
|---|---|
| `dotnet build -c Debug` | Succeeded, 0 warnings, 0 errors |
| `dotnet build -c Release` | Succeeded, 0 warnings, 0 errors |
| `dotnet publish -c Release` | Succeeded; published `appsettings.Production.json` verified correct |
| All three `appsettings*.json` parse as strict JSON | Pass |
| **Targeted verification suite, 9 groups, Release build in the Production environment** | **70 passed, 0 failed** |

Groups: affected pages load (7 pages + the 404 handler); `AllowedHosts` (three permitted hosts accepted, unknown Host rejected with 400); footer disclosures present on every page; 19 privacy-policy content assertions including no stale placeholders; cookie policy; JSON-LD parsed and asserted field by field (type, `legalName`, company-number identifier, address components, country code, canonical URL, email); error-page template copy removed; pre-launch indexing still in force; contact form renders with an anti-forgery token and a valid POST still returns 302.

**Not repeated, and not needed** — no code path in this phase touches them: accessibility audits and axe-core, performance benchmarking, image work, responsive viewport testing, visual regression, the full 77-check regression suite, and Microsoft Graph integration testing (email delivery is still `Disabled`; no email code changed).

Previous evidence stands: Task 3 — 77/77 regression checks, zero horizontal overflow across 70 page/viewport combinations, axe-core clean outside the documented contrast and heading-order items.

---

## 4. Deployment and rollback checklist

**Before deploying**
1. Merge this branch to `main` (the workflow only runs from `main`).
2. Confirm the four GitHub secrets exist: `WEBDEPLOY_SERVER`, `WEBDEPLOY_SITE`, `WEBDEPLOY_USERNAME`, `WEBDEPLOY_PASSWORD`.
3. Decide whether `Email__ClientSecret` is being set in this release (if not, the form keeps showing the alternative-contact notice — see Task 1).

**Deploy**
4. Actions → "Deploy to SmarterASP.NET (Production)" → Run workflow from `main`. The run publishes Release, syncs with MSDeploy (`AppOffline`, `DoNotDeleteRule`, `App_Data` skipped) and runs an HTTPS smoke test.

**After deploying**
5. Check `/`, `/privacy`, `/cookies`, `/contact` load and the footer shows the company number and registered office.
6. Check `/robots.txt` still reads `Disallow: /` (indexing must stay off until launch is approved).
7. Submit one test enquiry and confirm the expected outcome for the configured delivery mode.

**Rollback**
8. Re-run the workflow from the previous `main` commit — it is a full MSDeploy sync, so re-publishing an earlier commit restores the earlier site. Record the commit SHA you deployed from before you start.
9. Configuration-only problems (for example a wrong `AllowedHosts` causing HTTP 400) can be fixed on the host without redeploying, by setting the matching environment variable, e.g. `AllowedHosts`, then recycling the app pool.
10. `App_Data` is never deleted or overwritten by the sync, so no runtime data is at risk.

---

## 5. Domain, DNS, SSL

Outstanding — none of this was touched, as instructed.

| Step | Detail |
|---|---|
| DNS (registrar: 123 Reg) | Point `alturarisk.co.uk` and `www.alturarisk.co.uk` at the SmarterASP.NET site per the host's instructions (A record / CNAME as they specify) |
| Host binding | Add both hostnames in the SmarterASP.NET control panel |
| TLS | Issue the free certificate for both hostnames; confirm auto-renewal |
| Canonical host | The site's canonical URLs use the **apex** `https://alturarisk.co.uk`. Configure a 301 from `www` to apex at the host or DNS layer so the two do not compete |
| HSTS | Already enabled in non-Development. Do not submit to the preload list until the certificate and redirects are confirmed working |
| After cutover | Remove `alturarisk-001-site1.htempurl.com` from `AllowedHosts` |

## 6. Email authentication (SPF, DKIM, DMARC)

Outstanding, on 123 Reg DNS for `alturarisk.co.uk`. Carried from Task 1; no email configuration was changed in this phase.

| Record | What to do | How to verify |
|---|---|---|
| **SPF** | One `TXT` record authorising Microsoft 365: `v=spf1 include:spf.protection.outlook.com -all`. Exactly one SPF record per domain | `nslookup -type=txt alturarisk.co.uk` |
| **DKIM** | Enable DKIM signing for the domain in the Microsoft 365 Defender portal and publish the two `CNAME` selector records it gives you | Defender portal shows "Signing DKIM signatures: Enabled" |
| **DMARC** | Start at `v=DMARC1; p=none; rua=mailto:enquiries@alturarisk.co.uk`, review reports, then tighten to `p=quarantine` and later `p=reject` | `nslookup -type=txt _dmarc.alturarisk.co.uk` |
| End-to-end | Send a test enquiry and inspect the received headers for `spf=pass`, `dkim=pass`, `dmarc=pass` | Message header analyser |

## 7. Search engine indexing and Google Search Console

Indexing is **off** and must stay off until launch is approved.

**At go-live, in order:**
1. Confirm the custom domain and TLS are live and `www` redirects to apex.
2. Set `Seo__AllowIndexing=true` as a production environment variable (or flip `Seo:AllowIndexing` in `appsettings.Production.json`) and recycle. No markup change is needed.
3. Verify `https://alturarisk.co.uk/robots.txt` now reads `Allow: /` and advertises the sitemap, and that a page returns `<meta name="robots" content="index, follow">` with no `X-Robots-Tag`.
4. Add the property to **Google Search Console** (domain property preferred — it needs one DNS `TXT` record at 123 Reg and covers apex, `www` and future subdomains).
5. Submit `https://alturarisk.co.uk/sitemap.xml`.
6. Request indexing for the home page; check Coverage after a few days.
7. Optionally add the same property to **Bing Webmaster Tools** (it can import from Search Console).

Indexing stays blocked on the temporary host even after the switch is flipped, because `Seo:IndexableHosts` lists only the two production hostnames.

---

## 8. Remaining launch blockers

> **Historical.** Items 5–8 have since been completed at launch (email delivery enabled and verified;
> domain, DNS and TLS live; SPF, DKIM and DMARC in place; indexing enabled and the sitemap
> submitted). The current outstanding list is in **`TASK5-launch-handover.md` §8**.

| # | Blocker | Owner |
|---|---|---|
| 1 | **Director approval** of the privacy policy and the retention arrangements in §1.2 | Client |
| 2 | **ICO fee self-assessment** and registration if required; add the reference to the privacy policy | Client |
| 3 | **Processor agreement verification** — confirm the data protection terms for Microsoft 365 and the hosting provider are in place and recorded | Client |
| 4 | **International transfer safeguards** — confirm the data-residency position of both plans and complete privacy policy §12 | Client |
| 5 | **Email delivery is disabled.** `Email__ClientSecret` must be set as an environment variable to activate Microsoft Graph delivery (see Task 1) | Deploy |
| 6 | **Domain, DNS and TLS** not configured (§5) | Deploy |
| 7 | **SPF, DKIM and DMARC** not published (§6) | Deploy |
| 8 | **Indexing disabled** until step 2 of §7 is performed | Deploy |
| 9 | **Visual verification of the Task 3 mobile changes** not yet signed off | Client |
| 10 | **Accessibility items requiring visual change** remain open — colour contrast and the keyboard focus indicator. The site does not currently meet WCAG 2.1 AA for contrast | Client decision |
| 11 | **Registered office format** — confirm whether to display "Crossgates" as the register does | Client |

### Non-essential recommendations (future maintenance, not blockers)
- Remove the unused vendor front-end libraries (Swiper, tiny-slider, Owl Carousel, nouislider, twentytwenty, odometer, language switcher) — roughly 300 KB compressed, needs page-by-page verification.
- Tighten the Content-Security-Policy once the template's inline styles and scripts are removed.
- Delete the six blocked template pages when it is clear they will not be developed.
- Add a staging environment so deployments can be smoke-tested before production.
