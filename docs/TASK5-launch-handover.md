# Task 5 — Production Launch Verification & Final Handover

**Site:** https://alturarisk.co.uk — **LIVE**
**Branch:** `feature/final-launch-verification` (off `main` @ `ff67a2e`)
**Date:** 30 December 2026
**Status:** Live site verified. Two code fixes made, **not yet deployed**. Not merged.

Earlier phases: Task 1 (email), Task 2 (privacy/cookies), Task 3 (SEO, accessibility, performance, mobile), Task 4 (company disclosures, production config). This document covers launch verification and what remains.

> **Verified** below means measured against the live site during this sweep.
> **Manually verified** means confirmed by the client outside this environment.
> **Not verifiable here** means this machine's network prevented the check — see §7.

---

## 1. Launch verification results

**79 automated checks against https://alturarisk.co.uk — 75 verified, 1 expected failure (awaiting deployment), 3 recorded as environment limitations or host actions.**

| Area | Result |
|---|---|
| HTTPS, HTTP→HTTPS redirect, HSTS (`max-age=2592000`) | **Verified** |
| 10 public routes return 200 | **Verified** |
| 6 blocked template pages + `/Admin` + `/Identity` return 404 | **Verified** |
| Unknown route returns 404 with Altura branding, no template copy | **Verified** |
| Canonical URLs on `/`, `/about`, `/contact`, `/privacy`, `/articles/outsourcing` all apex | **Verified** |
| Indexing live: no `X-Robots-Tag`, `<meta name="robots" content="index, follow">` | **Verified** |
| `robots.txt` allows crawling and advertises the sitemap | **Verified** |
| `sitemap.xml` — 10 URLs, all apex, blocked pages excluded, **every URL returns 200** | **Verified** |
| Temporary host excluded from indexing (see §2) | **Verified** |
| Five security headers present, `X-Content-Type-Options: nosniff` | **Verified** |
| Brotli compression active — `altura.css` 232,588 → 27,671 bytes on the wire | **Verified** |
| `Cache-Control` present on static assets; JPEGs not re-compressed | **Verified** |
| Company disclosures in footer (name, England and Wales, 17646513, registered office, "not a visitor address") | **Verified** |
| Privacy policy: controller, company number, retention table, no ICO claim, no stale placeholders | **Verified** |
| JSON-LD: `Organization` (not `LocalBusiness`), `legalName`, company number, registered office, apex URL | **Verified** |
| Contact form: 200, anti-forgery token, honeypot, all five fields labelled | **Verified** |
| **Contact form end to end, live** — POST returned 302, follow-up GET rendered the success banner | **Verified** |
| **Microsoft Graph delivery** — both emails received | **Manually verified** by client |
| `www` → non-`www` redirect and path preservation | **Manually verified** by client (§7) |
| TLS certificate chain and expiry | **Not verifiable here** (§7) |

### DNS records confirmed via public resolvers (1.1.1.1 and 8.8.8.8)

| Record | Value | Purpose |
|---|---|---|
| `alturarisk.co.uk` A | `45.58.160.238` | Website |
| MX | `alturarisk-co-uk.mail.protection.outlook.com` | Microsoft 365 mail — **retained** |
| TXT (SPF) | `v=spf1 include:spf.protection.outlook.com -all` | Sender authorisation |
| `_dmarc` TXT | `v=DMARC1; p=quarantine; adkim=r; aspf=r; rua=mailto:dmarc_rua@onsecureserver.net;` | DMARC at quarantine |
| `selector1._domainkey` CNAME | `selector1-alturarisk-co-uk._domainkey.alturarisk.y-v1.dkim.mail.microsoft` | DKIM — **Valid** per client |
| `selector2._domainkey` CNAME | `selector2-alturarisk-co-uk._domainkey.alturarisk.y-v1.dkim.mail.microsoft` | DKIM — **Valid** per client |
| `autodiscover` CNAME | `autodiscover.outlook.com` | Outlook client configuration |
| TXT | `MS=ms33664388` | Microsoft 365 domain verification |
| TXT | `google-site-verification=1n4qx-ds0JQO5nkHXX_dFS6nc-AcwnVIubZ2iL5X3o8` | Google Search Console |

SPF, DKIM and DMARC are all in place. Email authentication is complete.

> **DMARC note.** `p=quarantine` is stricter than the usual starting point and is fine given SPF and DKIM both pass. The aggregate reports go to `dmarc_rua@onsecureserver.net`, which is the registrar's address, not Altura's — so Altura does not currently see them. Changing `rua` to an Altura address would give visibility of any spoofing. **DNS change, client's decision — not made here.**

---

## 2. Temporary hosting URL — confirmed excluded from indexing

`alturarisk-001-site1.htempurl.com` still resolves and serves, so it was checked explicitly. **All verified:**

- `X-Robots-Tag: noindex, nofollow` on every response
- `<meta name="robots" content="noindex, nofollow">`
- `robots.txt` returns `Disallow: /`
- `<link rel="canonical">` points at `https://alturarisk.co.uk`

This is not a coincidence of configuration. `Seo:IndexableHosts` lists only the two production hostnames, so even with `Seo:AllowIndexing` true the temporary host can never serve indexable content. Confirmed locally by serving the same build under three different `Host` headers:

| Host | meta robots | X-Robots-Tag | robots.txt |
|---|---|---|---|
| `alturarisk.co.uk` | `index, follow` | (none) | `Allow: /` + sitemap |
| `www.alturarisk.co.uk` | `index, follow` | (none) | `Allow: /` + sitemap |
| `alturarisk-001-site1.htempurl.com` | `noindex, nofollow` | `noindex, nofollow` | `Disallow: /` |

**Recommended:** ask SmarterASP.NET to disable the temporary URL now the custom domain is live, then remove it from `AllowedHosts`. Defence in depth is working, but removing the duplicate host entirely is cleaner.

---

## 3. Changes made in this phase

Two genuine defects found by live verification. Both are code-only; neither touches visual design, content or layout.

### 3.1 `X-Powered-By: ASP.NET` removed
The live site was returning `X-Powered-By: ASP.NET` — pure technology disclosure. Added `src/Altura.Web/web.config` containing only `system.webServer/httpProtocol/customHeaders` → `<remove name="X-Powered-By" />`.

That section is delegated to the site by default in IIS, so it is safe on shared hosting. `dotnet publish` was confirmed to inject the `<handlers>` and `<aspNetCore>` elements into this file during its transform step, so the hosting model stays correct and is not duplicated in source.

**Deployment required before this takes effect.**

### 3.2 `Server` header
The live site returns `Server: Microsoft-IIS/10.0`. Removing it needs `system.webServer/security/requestFiltering@removeServerHeader`, which is read-only by default in IIS and commonly **locked** on shared hosting — if locked, IIS fails the entire site with HTTP 500.19. It was therefore **not** put in `web.config`.

`builder.WebHost.ConfigureKestrel(o => o.AddServerHeader = false)` was added to `Program.cs` instead. Under IIS in-process hosting this has no effect (the header is IIS's own), but it guarantees the header never appears if the hosting model ever changes. **Verified** locally: running the published build directly on Kestrel emits no `Server` header.

**Hosting-panel action if wanted:** ask SmarterASP.NET to set `removeServerHeader="true"`, or add it to `web.config` only after confirming the section is unlocked. Low severity — information disclosure, not a vulnerability.

### 3.3 `Seo:AllowIndexing` aligned with the launched state
`appsettings.Production.json` still said `false` while the live site is indexed via the `Seo__AllowIndexing=true` hosting environment variable. Changed the committed value to `true` so the repository reflects reality and indexing cannot silently switch off if that environment variable is ever lost.

This is safe because indexing remains gated on the Production environment **and** the request host being in `Seo:IndexableHosts` — verified above in §2. The hosting environment variable still takes precedence and remains the operative control.

---

## 4. Hosting, DNS and deployment

| Item | Detail |
|---|---|
| Hosting | SmarterASP.NET, Windows/IIS 10, ASP.NET Core 10 in-process |
| Live site | `https://alturarisk.co.uk` → `45.58.160.238` |
| Temporary URL | `alturarisk-001-site1.htempurl.com` — still active, excluded from indexing (§2) |
| Registrar / DNS | 123 Reg |
| Email | Microsoft 365, shared mailbox `enquiries@alturarisk.co.uk`, delivery via Microsoft Graph |
| TLS | Installed, HTTPS enforced, HSTS `max-age=2592000` (30 days) |
| Deployment | GitHub Actions → "Deploy to SmarterASP.NET (Production)", manual trigger, `main` branch only |

**To deploy the fixes in §3:** merge this branch to `main`, then run the workflow from `main`. It publishes Release, syncs with MSDeploy (`AppOffline`, `DoNotDeleteRule`, `App_Data` skipped), and runs an HTTPS smoke test.

**After deploying, confirm:** `X-Powered-By` is gone, `/robots.txt` still reads `Allow: /`, and the home page still returns `index, follow`.

**Rollback:** re-run the workflow from the previous `main` commit — it is a full sync, so re-publishing an earlier commit restores the earlier site. Record the SHA you deployed from first. `App_Data` is never deleted or overwritten.

---

## 5. Email integration

Working and verified. Delivery is via Microsoft Graph (app-only, mailbox-scoped), configured by `Email:DeliveryMethod=Graph` with `Email__ClientSecret` supplied as a hosting environment variable. Full detail in `docs/TASK1-graph-email-handover.md` and `docs/graph-email-setup.md`.

**The one maintenance item that will break the form if missed:** the Entra client secret expires. Diarise a reminder four weeks ahead of expiry and rotate using the overlap method in `docs/graph-email-setup.md` §"Rotate with zero downtime". If it lapses, the form degrades safely — it shows the alternative-contact message rather than failing silently — but enquiries stop arriving by email.

---

## 6. Renewals and maintenance

| What | Provider | Watch for |
|---|---|---|
| Domain `alturarisk.co.uk` | 123 Reg | Annual renewal — **enable auto-renew**. A lapsed domain takes the site and the email with it |
| Hosting | SmarterASP.NET | Renewal; introductory pricing commonly rises at first renewal |
| TLS certificate | Hosting provider | Usually auto-renews; confirm |
| Entra client secret | Microsoft Entra | **Expiry date — see §5** |
| Microsoft 365 | Microsoft | Existing subscription |

**Routine maintenance**
- Send a test enquiry every few months. The form is the only part that can quietly stop working.
- Apply .NET security updates periodically. **No vulnerable or deprecated NuGet packages at handover** (verified).
- Clear enquiry emails older than 12 months that did not lead to work, per the published retention policy.
- Keep company details on the site aligned with Companies House.

**Non-urgent, carried forward:** MailKit 5.2.0 → 5.2.1 (only used on the unused SMTP path). The EF Core and Identity packages show 11.x available — these are a **major version** ahead of this project's `net10.0` target and must **not** be upgraded; the database feature is disabled in any case.

---

## 7. Verification limits of this environment

Recorded honestly so nothing reads as more verified than it is.

| Item | Why | Status |
|---|---|---|
| **`www` → non-`www` redirect and path preservation** | `www.alturarisk.co.uk` does not resolve from this machine ("The remote name could not be resolved"), while the apex returns 200 from the same machine at the same moment. The automated test therefore fails at DNS resolution, **before reaching the hosting server** — it is a testing-environment limitation, not a site fault | **Manually verified by the client.** Not automatically verifiable here |
| **TLS certificate chain and expiry** | This network runs a Zscaler TLS-inspection proxy that re-signs every certificate. The certificate observed is Zscaler's, not the site's, so the real issuer and expiry cannot be read from here | Confirm from an unproxied connection or with SSL Labs. HTTPS itself is **verified** working |
| **Mailbox contents** | Verifying delivery required reading Altura's mailbox | **Manually verified by the client** — both emails received |
| **Visual appearance** | No screenshots or visual tooling, by instruction | Deferred to client (Task 3 §9) |

One test enquiry was submitted to the live form during this sweep, subject `LAUNCH TEST 2026-12-30 13:14`. Both the notification and the acknowledgement were addressed to the enquiries mailbox on purpose, so no third party received anything. It can be deleted.

---

## 8. Outstanding responsibilities

### Client
1. **ICO data protection fee** — complete the self-assessment and register if required, then send the reference for the privacy policy. **No ICO registration is claimed anywhere on the site.** Not dependent on the website. See `docs/TASK4-client-handover.md` §4.
2. **Director approval** of the privacy policy and the published retention periods.
3. **Processor agreements** — confirm and record the data protection terms with Microsoft and SmarterASP.NET.
4. **International transfers** — confirm the data-residency position of both providers and complete privacy policy §12 (currently a marked placeholder).
5. **Registered office format** — Companies House records "33 Mayfair Mount, **Crossgates**, Leeds, England, LS15 8GD"; the site omits "Crossgates". Confirm which to display.
6. **Enable domain auto-renew** and diarise the hosting renewal.
7. **Check the site on a real phone and tablet** — the Task 3 mobile corrections have not been visually verified.
8. **Accessibility decision** — colour contrast and the keyboard focus indicator both need visual change and remain unresolved. The site does not currently meet WCAG 2.1 AA for contrast. Specific colours, ratios and the minimum fixes are in `docs/TASK3-seo-accessibility-performance-handover.md` §8.

### Technical, when convenient
9. **Deploy this branch** to apply the `X-Powered-By` removal (§3.1).
10. **Ask the host to disable the temporary URL**, then remove it from `AllowedHosts` (§2).
11. **Diarise the Entra client secret expiry** (§5).
12. **Optionally** ask the host about `removeServerHeader` (§3.2), and consider pointing DMARC `rua` at an Altura address (§1).
13. **Monitor Google Search Console** over the next few weeks for coverage and any crawl errors.
