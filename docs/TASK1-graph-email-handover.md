# Task 1 — Microsoft Graph Email Integration
## Technical Handover & Production Readiness Report

**Project:** Altura Risk & Compliance Ltd — marketing website (ASP.NET Core, .NET 10, Razor Pages)
**Scope:** Contact-form email delivery via Microsoft Graph (application / app-only), plus contact-form production hardening.
**Status:** ✅ **LIVE IN PRODUCTION.** Merged to `main` (PR #2), deployed, and verified on the hosted site with Graph delivery enabled. Local development has been restored to File delivery.
**Production:** merged to `main` → **commit `6f7acca`**; GitHub Actions deployment **#4** succeeded (1 min 37 s); SmarterASP.NET env vars set; `Email__DeliveryMethod` = `Graph`; app pool recycled.
**Deployed site:** https://alturarisk-001-site1.htempurl.com/contact
**Security housekeeping:** unused secret "Altura Website Production" deleted; active secret "Altura Website - Graph Email" retained (expires 28 Dec 2028; renew by 28 Nov 2028); pool recycled and a fresh hosted submission re-verified.
**Date:** 29 December 2026 (updated with production deployment, acceptance & final security housekeeping)

> This report is the technical handover for the Microsoft Graph contact-form email integration. It documents what was built, how it was tested, the completed production deployment and hosted acceptance, and the remaining public-launch checks the client is handling (SPF/DKIM/DMARC and final testing on the custom domain).

---

## 0. Production deployment & acceptance record (29 December 2026)

**Deployment**
| Item | Detail |
|---|---|
| Merge | `feature/graph-email` → `main` via **pull request #2** |
| Production commit | **`6f7acca`** (`Merge pull request #2 from swkgek/feature/graph-email`) |
| Deployment | GitHub Actions **"Deploy to SmarterASP.NET (Production)"**, run **#4** — ✅ success, **1 min 37 s** |
| Host configuration | SmarterASP.NET app-pool environment variables set (values masked) |
| Delivery switch | `Email__DeliveryMethod` changed **Disabled → Graph** |
| Application pool | recycled successfully |
| Hosted URL | https://alturarisk-001-site1.htempurl.com/contact |

**Hosted acceptance tests — all passed ✅**
| Check | Result |
|---|---|
| Website loads correctly | ✅ |
| Contact form submits successfully | ✅ |
| Success confirmation displayed | ✅ |
| Internal enquiry received in the Altura enquiries mailbox | ✅ |
| Customer acknowledgement received (external Gmail inbox) | ✅ |
| Both Reply-To addresses verified | ✅ |
| Email branding & formatting | ✅ accepted |

This confirms, in the live environment, the three items that could not be verified before go-live (see §7): the app pool injects the `Email__…` variables, the plan runs the **.NET 10** runtime, and **outbound HTTPS to Microsoft endpoints** is permitted.

**Post-deployment security housekeeping (29 Dec 2026):** the unused original client secret **"Altura Website Production"** was deleted in Entra; the retained secret is **"Altura Website - Graph Email"** (expires **28 December 2028**). The application pool was recycled after the deletion and a **fresh hosted contact-form submission succeeded** — internal notification and customer acknowledgement both received — confirming production email is unaffected by the clean-up.

**Retained as public-launch checks (client-managed, not blocking this sign-off):** SPF/DKIM/DMARC verification and final contact-form testing on the production **custom domain**.

---

## 1. Implementation summary

### 1.1 What was implemented
- A **Microsoft Graph email delivery provider** (`GraphMailDelivery`) using **application (app-only) authentication** — the OAuth 2.0 client-credentials flow — that sends the two contact-form emails **as `enquiries@alturarisk.co.uk`**, with mailbox access restricted to that single mailbox by Exchange Online application RBAC.
- **Production hardening** of the existing contact form: per-IP rate limiting, accessibility, duplicate-submission protection, PII-free logging, a send timeout, and email-template polish.
- The delivery mechanism is **swappable by configuration** (`File` | `Smtp` | `Graph` | `Disabled`); the contact form and enquiry logic were not coupled to Graph.

### 1.2 Files changed (vs `main`)
Two commits on `feature/graph-email`:
- `ea74f7b` — *feat(email): add Microsoft Graph delivery provider (app-only, mailbox-scoped)*
- `2fae82d` — *Harden contact form: per-IP rate limit, accessibility, PII-free logs, Graph timeout, template polish*

| File | Change | Purpose |
|---|---|---|
| `src/Altura.Web/Services/GraphMailDelivery.cs` | **Added** | Graph app-only sender; lazy client; send timeout; PII-free logging |
| `src/Altura.Web/Services/EmailSettings.cs` | Modified | Added `TenantId`, `ClientId`, `ClientSecret`, `GraphSendTimeoutSeconds`, `GraphSender`, `IsGraphConfigured` |
| `src/Altura.Web/Program.cs` | Modified | Graph DI branch; per-IP rate limiter (global limiter) |
| `src/Altura.Web/Services/EnquiryMailer.cs` | Modified | PII-free logging (removed customer address from the warning) |
| `src/Altura.Web/Services/FileMailDelivery.cs` | Modified | Log folder only (no recipient/subject) |
| `src/Altura.Web/Services/SmtpMailDelivery.cs` | Modified | Log sender only (no recipient/subject) |
| `src/Altura.Web/Services/NullMailDelivery.cs` | Modified | Log generic message (no recipient/subject) |
| `src/Altura.Web/Services/EnquiryEmailTemplates.cs` | Modified | AA contrast, mobile media query, `tel:` space-stripping |
| `src/Altura.Web/Pages/contact.cshtml` | Modified | Accessibility (labels, ARIA, live regions, focus), double-submit guard |
| `src/Altura.Web/wwwroot/assets/css/altura-brand.css` | Modified | `.altura-sr-only`, `:focus-visible` |
| `src/Altura.Web/appsettings.json` | Modified | Empty Graph placeholders (`TenantId`/`ClientId`/`ClientSecret` = "") |
| `src/Altura.Web/Altura.Web.csproj` | Modified | Added Graph + Azure.Identity packages |
| `docs/graph-email-setup.md` | **Added** | Full setup / go-live / rollback guide |
| `docs/contact-form-email.md` | Modified | Updated for the Graph option |

Files **not** changed (pre-existing email abstraction reused as-is): `IMailDelivery.cs`, `IEnquiryMailer.cs`, `EmailMessage.cs`, `ContactModel` (`contact.cshtml.cs`).

### 1.3 Dependencies introduced
- `Microsoft.Graph` **6.13.0**
- `Azure.Identity` **1.21.0**

(Existing and unchanged: `MailKit` 5.2.0 for the SMTP option; EF Core / Identity packages, which remain dormant because the database feature flag is off.)

### 1.4 Key architectural decisions
- **App-only (client credentials)**, not delegated — no user sign-in, suitable for an unattended website.
- **Mailbox scoping via Exchange Online RBAC**, **not** a tenant-wide Graph `Mail.Send` grant — least privilege; the app can send **only** as `enquiries@alturarisk.co.uk`.
- **Provider pattern** (`IMailDelivery`) so Graph can be swapped for SMTP/File/Disabled by one config value, with no form changes.
- **Fail loud, never false-positive**: if Graph is misconfigured or a send fails, the visitor sees a friendly error and an alternative contact method; the form never claims success when nothing was sent.
- **Secrets never in source**: `appsettings*.json` ship the secret empty; the real secret comes from user-secrets (dev) or an environment variable (prod).

---

## 2. Email architecture (end-to-end)

```
Visitor → /contact (GET)                     Razor Page renders the branded form
        → /contact (POST)  ───────────────►  ContactModel.OnPostAsync
                                              │
     [per-IP rate limit 5/min]  ◄────────────┤  (global limiter; 429 if exceeded)
     [anti-forgery token check] ◄────────────┤  (400 if missing/invalid)
     [honeypot check]           ◄────────────┤  (silently discarded if the hidden field is filled)
     [model validation]         ◄────────────┤  (re-renders with errors if invalid)
     [delivery enabled?]        ◄────────────┤  (if Disabled → "alternative contact" notice, no send)
                                              ▼
                                   IEnquiryMailer (EnquiryMailer)
                                   builds two EmailMessage objects:
                                   ┌─────────────────────────────────────────────┐
                                   │ (1) Internal notification                   │
                                   │     To:       enquiries@alturarisk.co.uk    │
                                   │     Reply-To: the customer                  │  ← mandatory (the lead)
                                   │ (2) Customer acknowledgement                │
                                   │     To:       the customer                  │
                                   │     Reply-To: enquiries@alturarisk.co.uk    │  ← best-effort
                                   └─────────────────────────────────────────────┘
                                              ▼
                                   IMailDelivery (GraphMailDelivery)
                                   ClientSecretCredential → GraphServiceClient
                                   POST /users/enquiries@alturarisk.co.uk/sendMail
                                   (SaveToSentItems = true; 30s timeout)
                                              ▼
                                   Microsoft Graph → Exchange Online (sends as enquiries@)
                                              ▼
                                   PRG redirect → "Your message has been sent"
```

### 2.1 Enquiry → emails
- Enquiry captured as `EnquiryMessage(Name, Phone?, Email, Subject?, Message)`.
- **Internal notification** (the actual lead) is sent **first and is mandatory** — if it fails, the submission is reported as failed.
- **Customer acknowledgement** is **best-effort** — wrapped in try/catch so a bounce on the customer's address cannot fail the lead that already went to the business.
- Both bodies are built by `EnquiryEmailTemplates` — table-based, inline-styled, Altura-branded HTML (blue `#0B54CE` / yellow `#FFC400` / navy `#06224F`), with all user input **HTML-encoded**.

### 2.2 Graph send
- `GraphMailDelivery` builds a `ClientSecretCredential(tenantId, clientId, clientSecret)` and a `GraphServiceClient` with scope `https://graph.microsoft.com/.default`, lazily on first send.
- Calls `Users[sender].SendMail.PostAsync(..., SaveToSentItems = true)` where `sender` = `GraphSender` (`FromAddress`, falling back to `ToAddress`) = `enquiries@alturarisk.co.uk`.
- A **30-second timeout** (linked `CancellationTokenSource`) bounds each send; a timeout is surfaced distinctly from the caller cancelling the request.

---

## 3. Microsoft 365 configuration

| Item | Value |
|---|---|
| Tenant | Altura Risk & Compliance — `alturarisk.onmicrosoft.com` |
| Tenant (Directory) ID | `3b032b46-d8e4-4955-b626-e048ffd7bd22` |
| Entra app | "Altura Website – Email Integration" |
| Application (client) ID | `4481398b-f600-4f40-9a05-5532d968c45c` |
| Enterprise app (service principal) object ID | `814ae23c-4e8f-4e16-b658-28462ed8a6e4` |
| Authentication | OAuth 2.0 **client credentials** (app-only); `ClientSecretCredential`; scope `…/.default` |
| Tenant-wide Graph `Mail.Send` consent | **None** (deliberately — Entra shows no admin-consented application permissions) |
| Mailbox scoping | **Exchange Online RBAC for Applications** |
| Service principal (Exchange) | `New-ServicePrincipal` for the app above |
| Management scope | "Altura Enquiries Mailbox" — filter `PrimarySmtpAddress -eq 'enquiries@alturarisk.co.uk'` (resolves to exactly 1 mailbox) |
| Role assignment | `Application Mail.Send`, `-CustomResourceScope "Altura Enquiries Mailbox"` |
| Target mailbox | `enquiries@alturarisk.co.uk` (**shared mailbox** — no licence/password needed for app-only sendMail) |
| Org customization | `Enable-OrganizationCustomization` was run (prerequisite for RBAC) |

**Scope verification** (`Test-ServicePrincipalAuthorization`, cache-bypassing):
- `enquiries@alturarisk.co.uk` → **True** (allowed)
- `jen@alturarisk.co.uk` → **False**
- `admin@alturarisk.co.uk` → **False**
- `accounts@alturarisk.co.uk` → **False**

No additional administrator permissions were required, and none were added beyond the scoped role assignment above.

---

## 4. Security and hardening

- **Credential management** — the client secret is never in source control. `appsettings*.json` ship it empty. Locally it lives in **.NET user-secrets** (`%APPDATA%\Microsoft\UserSecrets\…`, outside the repo). In production it will be an **app-pool environment variable**. `TenantId`/`ClientId` are not secret.
- **Rate limiting** — **per client IP**, **POST-only**, **5 submissions/minute**, implemented as an ASP.NET Core **global limiter** (fixed window, `QueueLimit = 0` → immediate `429`). The client is identified by the **connection remote IP** (`HttpContext.Connection.RemoteIpAddress`), **not** the spoofable `X-Forwarded-For`/`Forwarded` headers. GET page loads and the internal error-page re-execution are never throttled, and the budget is **isolated per IP** (one abusive client cannot lock out others).
- **Duplicate-submission protection** — client-side: the submit button is disabled on a valid submit (jQuery-Validate `submitHandler`, with a native-submit fallback). Server-side: **Post-Redirect-Get** prevents refresh resubmission, and the rate limiter caps bursts. (No server idempotency key — accepted and documented; PRG + rate limit are sufficient for a contact form.)
- **Validation** — data-annotation rules (`Required`, `EmailAddress`, `Phone`, `StringLength`), a **honeypot** hidden field (bot submissions are silently discarded), and an **anti-forgery token** on every POST.
- **Error handling** — per-send **30s timeout**; `GraphMailDelivery` catches and rethrows after logging; `EnquiryMailer` treats the internal notification as mandatory and the acknowledgement as best-effort; `ContactModel` catches any failure and shows a friendly "couldn't send — email/call us" message, **never a false success**; `Disabled` mode uses a no-op provider that shows the alternative-contact notice.
- **Logging / privacy** — **no customer PII in logs**. Delivery and mailer logs record only the **business sender mailbox** (or, for File mode, the output folder) — never the recipient address, subject, message body, or any credential. Verified live (a test with `secret.customer@…` / `CONFIDENTIAL SUBJECT` / `private body text` logged none of them). No customer data is persisted (the database is off).
- **Mailbox restriction** — enforced by Exchange RBAC at the actual Graph send: attempting to send as a different mailbox is refused by Microsoft 365. This was verified **locally against the real Microsoft 365 tenant** (§5.2), not from the hosted site — it is a tenant-level control that applies identically in production.

---

## 5. Testing results

### 5.1 Completed — build & local regression (File / Disabled modes)
| Test | Result |
|---|---|
| `dotnet build` **Debug** and **Release** | ✅ 0 errors, 0 warnings |
| GET `/contact` not rate-limited (8 rapid GETs) | ✅ all `200` |
| Valid submission | ✅ `302` PRG → success banner → 2 emails written |
| Invalid submission (missing/invalid fields) | ✅ `200`, validation errors shown, 0 emails |
| Honeypot triggered | ✅ `200` (mimics success), 0 emails (silently discarded) |
| Missing anti-forgery token | ✅ `400`, 0 emails |
| Rate limit — per IP | ✅ 5 submissions succeed, 6th+ `429` |
| Rate limit — isolation between IPs | ✅ second IP still served while first was blocked |
| `Disabled` mode | ✅ honest "unavailable" notice, no false success, 0 emails |
| PII-free logging (File + Disabled) | ✅ no recipient/subject/body in logs |
| Email template rendering | ✅ injected `<script>`/`&` HTML-encoded; `tel:` spaces stripped; mobile media query + AA contrast present |

### 5.2 Completed — live Microsoft Graph (real tenant, local app)
| Test | Result |
|---|---|
| Token acquisition (client credentials, real tenant) | ✅ succeeded |
| Internal notification send | ✅ `Graph email sent from enquiries@alturarisk.co.uk` |
| Customer acknowledgement send | ✅ `Graph email sent from enquiries@alturarisk.co.uk` |
| Success flow | ✅ `302` → "message has been sent" banner |
| **Out-of-scope mailbox** (sender forced to `jen@`) | ✅ Graph returned **"Access is denied"** → graceful error, **no email**, no false success |
| Graceful failure on a bad secret (`AADSTS7000215`) | ✅ friendly error, no false success, **no secret in logs** |
| Logs during live sends | ✅ PII-free (sender mailbox only) |

> **Scope note:** the out-of-scope mailbox test was performed **locally against the real Microsoft 365 tenant** (by temporarily pointing the sender at `jen@`), **not** from the hosted website. The restriction is enforced by Exchange Online RBAC at the tenant level, so it applies identically to the production app and was deliberately not repeated from the hosted site (which only ever sends as the in-scope `enquiries@` mailbox).

### 5.3 Completed — manual inbox verification (confirmed by the business)
| Check | Result |
|---|---|
| Internal notification arrived at `enquiries@alturarisk.co.uk` | ✅ confirmed |
| Acknowledgement arrived at the external test inbox (`swkgek@gmail.com`) | ✅ confirmed (reached the inbox, not spam) |
| Internal notification **Reply-To = customer** | ✅ confirmed |
| Acknowledgement **Reply-To = `enquiries@`** | ✅ confirmed |
| Branding / layout | ✅ accepted (no logo by design choice) |

### 5.4 Completed — production deployment & hosted acceptance (29 Dec 2026)
See **§0** for the full record. Summary: merged to `main` (PR #2, commit `6f7acca`), deployment run #4 succeeded, env vars set, `DeliveryMethod` flipped to `Graph`, pool recycled; on the hosted site the form submits, both emails are delivered, both Reply-To addresses are correct, and branding is accepted. This also confirmed env-var injection, the .NET 10 runtime, and outbound HTTPS to Microsoft (previously §7 unknowns).

### 5.5 Outstanding — public-launch checks (retained by the client)
| Test | Status |
|---|---|
| **SPF / DKIM / DMARC** alignment for `alturarisk.co.uk` | Retained by the client as a public-launch check |
| Final contact-form test on the production **custom domain** | Retained by the client as a public-launch check |

(One external Gmail delivery already succeeded to the inbox; formal DNS alignment is the remaining deliverability assurance.)

---

## 6. Production configuration

Configuration is supplied as **application-pool environment variables** (double underscore `__` maps to the `:` config separator).

| Environment variable | Config key | Secret? | Value (production) |
|---|---|---|---|
| `Email__DeliveryMethod` | `Email:DeliveryMethod` | no | `Graph` |
| `Email__TenantId` | `Email:TenantId` | no | `3b032b46-d8e4-4955-b626-e048ffd7bd22` |
| `Email__ClientId` | `Email:ClientId` | no | `4481398b-f600-4f40-9a05-5532d968c45c` |
| `Email__ClientSecret` | `Email:ClientSecret` | **YES** | *(the secret **Value** from Entra — never commit, never log; set only as an env var)* |

`Email__FromAddress` and `Email__ToAddress` already default to `enquiries@alturarisk.co.uk` in `appsettings.json`, so they need not be set unless you want to override them.

**How ASP.NET Core loads it (order, later wins):**
`appsettings.json` → `appsettings.{Environment}.json` → **user-secrets (Development only)** → **environment variables** → command-line.
In production (`Environment = Production`), `appsettings.Production.json` keeps `DeliveryMethod = Disabled`, and the **environment variables override it to `Graph`** and supply the credentials. Because env vars outrank the JSON files, **no secret is ever committed**, and the deployed content folder contains no credentials.

**Hosting requirements:** .NET 10 ASP.NET Core runtime; outbound HTTPS (443) to `login.microsoftonline.com` (token) and `graph.microsoft.com` (send).

---

## 7. SmarterASP.NET readiness

**Supported — confirmed on this hosting plan.** SmarterASP.NET provides per-account **environment variables at the IIS application-pool level**, managed via **Control Panel → Advanced → Pool Manager → Actions → Environment Variables**, and readable by an ASP.NET Core app through the standard configuration / `Environment` APIs. Variable names must be **unique within the application pool** (the `Email__…` names here are), and changes take effect only **after the application pool is recycled**. Environment-variable support has now been **confirmed on the client's own plan** (previously confirmed only from vendor documentation).
*(Vendor sources: SmarterASP.NET KB "How to set an Environment Variable" and "How to use an Environment Variable". Content rephrased for compliance.)*

**Hosting configuration — COMPLETED (29 Dec 2026).** The four application-pool environment variables have been added and saved; their values are **masked** in the control panel:

| Variable | Value set |
|---|---|
| `Email__TenantId` | *(tenant ID — set)* |
| `Email__ClientId` | *(client ID — set)* |
| `Email__ClientSecret` | *(secret **Value** — set, masked)* |
| `Email__DeliveryMethod` | set to `Disabled` for the staged deploy, then changed to **`Graph`** at go-live |

At go-live, `Email__DeliveryMethod` was changed **Disabled → `Graph`** and the application pool was recycled.

**Confirmed in production (29 Dec 2026)** — the successful hosted send (§0) proves all three previously-open items:
1. ✅ The app pool **injects the `Email__…` variables** into the running process (Graph authenticated and sent using them).
2. ✅ The plan runs the **.NET 10** runtime (the app is live and serving).
3. ✅ **Outbound HTTPS to Microsoft endpoints** (`login.microsoftonline.com`, `graph.microsoft.com`) is permitted (token acquisition + sendMail succeeded).

No code changes were required.

---

## 8. GitHub readiness

| Item | State |
|---|---|
| Feature branch | `feature/graph-email` — **merged** to `main` via **PR #2** |
| `main` (production) | **`6f7acca`** — deployed (Actions run #4) |
| Code commits in the release | `ea74f7b` (Graph provider), `2fae82d` (hardening), `79f7c09` (this report, initial) |
| This sign-off update | committed on `docs/task1-production-signoff` → open a PR to merge into `main` (see delivery note) |
| Local repository | synced: local `main` fast-forwarded to `6f7acca`; local Graph user-secrets cleared (dev back on File) |

---

## 9. Production deployment plan — EXECUTED (29 Dec 2026)

**This sequence was executed successfully on 29 December 2026 (all steps ✅).** It is retained as the record of what was done and as the template for future releases. Each step was reversible and the site was never left broken: the code deployed while email stayed `Disabled`, then delivery was switched on by a single environment-variable change.

1. **Review** — open the PR (link in §8), review the commits. *(You are performing the GitHub steps manually.)*
2. **Merge** `feature/graph-email` → `main` (code only; `appsettings.Production.json` stays `Disabled`, so production remains safe after deploy).
3. **Deploy** — run the GitHub Actions workflow **"Deploy to SmarterASP.NET (Production)"** (`.github/workflows/deploy.yml`): manual `workflow_dispatch`, main-only, Release publish, Web Deploy (MSDeploy), post-deploy HTTPS smoke test. The site now runs the Graph code with email **Disabled** → alternative-contact notice.
4. **Configure host** — ✅ **done (29 Dec 2026):** the four `Email__…` variables are set in Pool Manager with `Email__DeliveryMethod = Disabled` (credentials staged, delivery off, values masked).
5. **Recycle to load** — recycle the application pool and confirm the site is healthy and **still shows the alternative-contact notice** (this proves the variables load without turning email on).
6. **Enable (go-live moment)** — change `Email__DeliveryMethod` to **`Graph`** and recycle the pool.
7. **Verify on the hosted site** — submit a real test enquiry; confirm both emails arrive, Reply-To is correct, and the page shows success. (Out-of-scope mailbox denial is already proven and need not be repeated.)
8. **Confirm deliverability** — check the external acknowledgement did not land in spam.

---

## 10. Rollback plan

- **Instant disable (no redeploy):** set `Email__DeliveryMethod = Disabled` in Pool Manager and **recycle**. The contact form immediately reverts to showing the alternative contact method (email/phone); nothing else on the site is affected. This is the primary rollback.
- **Code rollback:** re-run the deploy workflow from a previous known-good `main`, or `git revert` the merge commit and redeploy.
- **Blast radius:** email is fully isolated behind `IEnquiryMailer`/`IMailDelivery`; the rest of the website (all other pages, static content) is independent of the email path, and the database remains off. Disabling or reverting email changes nothing else.

---

## 11. Ongoing maintenance

**Active client secret register**

| Field | Value |
|---|---|
| Entra app | "Altura Website – Email Integration" (`4481398b-f600-4f40-9a05-5532d968c45c`) |
| Secret in use | **"Altura Website - Graph Email"** — created 29 Dec 2026 during go-live; set in the SmarterASP.NET `Email__ClientSecret` env var |
| Created | 29 December 2026 |
| **Expires** | **28 December 2028** |
| **Recommended renewal** | **28 November 2028** (~4 weeks before expiry) |
| Previous secret | "Altura Website Production" — **deleted 29 December 2026** (was unused) |

- **Client-secret renewal** — rotate by **28 November 2028** (before the 28 December 2028 expiry), **without downtime**: add a new secret → update `Email__ClientSecret` on SmarterASP.NET → recycle → verify a test enquiry → delete the old secret. Full steps in `docs/graph-email-setup.md` (Part H). If a secret is ever leaked, rotate immediately.
- **Unused secrets** — ✅ **done:** the original unused secret **"Altura Website Production" was deleted** (29 Dec 2026); only the active **"Altura Website - Graph Email"** remains on the app. The pool was recycled afterwards and a fresh hosted submission confirmed email still works. Going forward, keep only the in-use secret and **never delete the active production secret**.
- **Local development** — the temporary local Graph secret has been **removed** (`dotnet user-secrets clear`); local development is back on **File** delivery. No credentials remain on the developer machine.
- **Email monitoring** — watch application logs for `Microsoft Graph send failed…`; consider an alert. Logs are safe to retain (PII-free).
- **SPF / DKIM / DMARC** — ensure `alturarisk.co.uk` has aligned SPF, Microsoft 365 **DKIM** signing enabled, and a **DMARC** record, so acknowledgements to external customers are not spam-filtered. (Mail is sent *as* `enquiries@alturarisk.co.uk`, so domain alignment matters.)

---

## 12. Outstanding risks and actions

**Production blockers — all RESOLVED ✅ (deployed & verified 29 Dec 2026):**
- ✅ .NET 10 runtime on the plan — confirmed (app is live).
- ✅ Outbound HTTPS to Microsoft endpoints — confirmed (Graph send succeeded).
- ✅ App pool injects the `Email__…` env vars — confirmed (Graph authenticated with them).
- ✅ Merged (PR #2) and deployed (run #4); hosted acceptance passed.

**Security housekeeping — COMPLETED ✅ (29 Dec 2026):**
- ✅ Unused original secret "Altura Website Production" deleted; pool recycled; fresh hosted submission re-verified (§0, §11).

**Remaining — public-launch checks (client-managed, not blocking Task 1 sign-off):**
- **SPF/DKIM/DMARC** alignment for `alturarisk.co.uk` (reliable external deliverability).
- Final contact-form test on the production **custom domain**.

**Optional / future enhancements (not required for Task 1):**
- Email **logo/brand image** (currently text wordmark — accepted as-is).
- Server-side **idempotency key** for stricter duplicate protection.
- Tighten the **Content-Security-Policy** / self-host fonts.
- Image/asset optimisation noted in the earlier site review.

---

## 13. Final readiness assessment

**Task 1 is complete and deployed to production.** The build is clean (Debug + Release); the full contact-form regression passed; the Microsoft Graph integration was verified end-to-end both locally and **on the live hosted site**; credentials are handled securely and logs are PII-free. Production acceptance (§0) passed in full: the hosted form submits, both emails are delivered, both Reply-To addresses are correct, and branding is accepted. The out-of-scope mailbox denial was verified **locally against the real tenant** (§5.2) — a tenant-level RBAC control that applies identically in production.

**Remaining before public launch (client-managed, not blocking this sign-off):** SPF/DKIM/DMARC alignment and a final contact-form test on the production custom domain (§5.5). The unused original Entra secret has since been removed, and the active secret ("Altura Website - Graph Email") expires 28 Dec 2028 (§11). These do not affect the deployed functionality.

**Assessment: Task 1 is functionally delivered and operating in production.** The recommended follow-ups are the public-launch DNS checks and the secret clean-up above. Rollback, if ever needed, is a single environment-variable change (§10).

---

*Updated 29 December 2026 to record the completed production deployment (commit `6f7acca`, GitHub Actions run #4), hosted acceptance, and final security housekeeping (unused secret "Altura Website Production" deleted; active secret "Altura Website - Graph Email" retained, expires 28 Dec 2028). Microsoft Graph email delivery is live in production; the remaining public-launch items (SPF/DKIM/DMARC and the custom-domain test) are client-managed and do not affect the deployed functionality.*
