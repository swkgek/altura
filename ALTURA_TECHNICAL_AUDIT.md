# Altura Risk & Compliance — Technical Architecture & Hosting Assessment

**Type of document:** Read-only technical audit of the existing codebase.
**Scope:** Entire solution as it exists in the repository. Findings are based on the actual code, configuration and Git state — not on development plans, comments describing future phases, or proposed functionality.
**Prepared for:** An external technical advisor with no direct repository access.
**Repository:** `https://github.com/swkgek/altura.git` — branch `feature/recolour`.

> **Reading note.** Several source-code comments in this solution describe *intended future* work ("Phase 2", "Phase 4", "add entities later", etc.). Those are explicitly **not** treated as implemented functionality. Where a feature is only scaffolding or a placeholder, it is labelled as such.

---

## 1. Application Overview

### 1.1 Solution & project structure
- **Solution:** `Altura.sln` (repository root).
- **Projects:** A **single** web project — `src/Altura.Web/Altura.Web.csproj`. There are no class libraries, test projects or separate API projects.
- **Top-level project layout** (`src/Altura.Web/`):
  - `Program.cs` — application entry point / composition root.
  - `Pages/` — Razor Pages (all public content + the contact form).
  - `Pages/Shared/` — `_Layout`, `_Header`, `_Footer`, `_MobileNav`, `_ViewImports`, `_ViewStart`.
  - `Areas/Admin/Pages/` — a single secured placeholder admin page.
  - `Areas/Portal/` — reserved folder, **README only, no code**.
  - `Data/ApplicationDbContext.cs` + `Data/Migrations/` — EF Core context and one migration.
  - `Models/ApplicationUser.cs` — Identity user.
  - `Services/` — email/enquiry services (contact-form pipeline).
  - `wwwroot/assets/` — the static front-end template (CSS/JS/vendors/images).
  - `appsettings.json`, `appsettings.Development.json`, `appsettings.Production.json`.
  - `Properties/launchSettings.json`.
  - `App_Data/sent-emails/` — development-only email output (git-ignored).

### 1.2 Framework & architecture
- **ASP.NET Core Razor Pages** web application using the **minimal hosting model** (`WebApplication.CreateBuilder`).
- Page-centric architecture (no MVC controllers, no minimal-API endpoints, no SPA).
- Content is almost entirely **static markup** rendered through a shared layout; the only server-side behaviour is the contact-form POST handler.

### 1.3 Target framework & runtime
- **`net10.0`** (`Altura.Web.csproj` → `<TargetFramework>net10.0</TargetFramework>`).
- Requires the **.NET 10 / ASP.NET Core 10 runtime** on the host.
- `<Nullable>enable</Nullable>` and `<ImplicitUsings>enable</ImplicitUsings>`.

### 1.4 Languages & technologies
- **C#** (back end), **Razor (`.cshtml`)** views, **HTML/CSS/JavaScript** (front end), **JSON** configuration.

### 1.5 Front-end frameworks & libraries
The UI is a purchased static HTML template ("Conbiz"-style) rebranded for Altura. Vendor libraries in `wwwroot/assets/vendors/` include: **Bootstrap**, **jQuery**, **jQuery Validate**, **Owl Carousel**, **Swiper**, **WOW.js**, **Jarallax**, **Magnific Popup**, **tiny-slider**, **odometer**, **nouislider**, **bootstrap-select**, **FontAwesome** and an **icomoon** icon font. Custom branding is layered on top via `wwwroot/assets/css/altura-brand.css` (loaded last in `_Layout.cshtml`).
- **External runtime dependencies:** Google Fonts (loaded in `_Layout.cshtml`) and a **Google Maps embed** `<iframe>` on the About page. These are relevant to GDPR/cookie considerations (see §5).

### 1.6 NuGet packages and their purpose
From `Altura.Web.csproj`:

| Package | Version | Purpose | Actively used? |
|---|---|---|---|
| `MailKit` | 5.2.0 | SMTP email sending (contact form) | Yes (production SMTP path) |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | 10.0.16 | Identity user store on EF Core | Configured; used only by the admin placeholder |
| `Microsoft.AspNetCore.Identity.UI` | 10.0.16 | Default Identity login/logout/register UI (`/Identity/Account/*`) | Configured; not reached by public site |
| `Microsoft.EntityFrameworkCore.SqlServer` | 10.0.16 | SQL Server provider | Registered; no runtime queries from public site |
| `Microsoft.EntityFrameworkCore.Design` | 10.0.16 | Design-time (migrations) | Build/tooling only (`PrivateAssets`) |
| `Microsoft.EntityFrameworkCore.Tools` | 10.0.16 | Migration tooling | Build/tooling only (`PrivateAssets`) |
| `MimeKit.Core` | 5.2.0 (transitive via MailKit) | MIME message construction | Yes (indirect) |

- **Local tool:** `.config/dotnet-tools.json` pins `dotnet-ef` 10.0.16 (EF migrations).

### 1.7 Application entry point
- `src/Altura.Web/Program.cs` (top-level statements). It: reads `ConnectionStrings:DefaultConnection` (**throws if absent**), registers `ApplicationDbContext` (SQL Server), ASP.NET Core Identity (`AddDefaultIdentity` + roles + EF stores), Razor Pages, the `EmailSettings` options and the email services, then builds the standard pipeline (HSTS/exception handler in production, HTTPS redirection, static files, routing, authN/authZ, `MapRazorPages`).

### 1.8 Local development & execution
- `Properties/launchSettings.json` profiles: **http** → `http://localhost:5109`; **https** → `https://localhost:7142;http://localhost:5109`. Both set `ASPNETCORE_ENVIRONMENT=Development`.
- `run-altura.cmd` (repo root) runs `dotnet watch --project src/Altura.Web` (uses the first/http profile, port 5109).
- Development uses **LocalDB** (`appsettings.Development.json`) and the **File** email delivery method (no credentials needed).

---

## 2. Current Website Functionality

### 2.1 Public-facing pages (`src/Altura.Web/Pages/`)
Fully implemented, static marketing pages rendered via `_Layout`:
- `Index.cshtml` — home (hero/banner, "How We Can Help" services grid, "Why Choose" band, consultant, sectors grid).
- `about.cshtml` — About + a coverage card and Google Maps embed.
- `services-1.cshtml` — **Services as an accordion** (11 services with descriptions + checklists) + a closing CTA.
- `faq.cshtml` — **FAQ accordion** (28 Q&As) + closing CTA.
- `contact.cshtml` (+ `contact.cshtml.cs`) — contact details cards + the enquiry form (the only interactive page).
- `articles/legal-compliance.cshtml`, `articles/fire-risk-assessments.cshtml`, `articles/outsourcing.cshtml` — three article pages.
- **Template leftover pages, present but not linked from navigation:** `portfolio-1.cshtml`, `testimonial.cshtml`, `team-details.cshtml`, `news.cshtml`, `pricing.cshtml`, `company-history.cshtml`. These are reachable by direct URL but are not part of the current site journey.
- `Error.cshtml` — a static, 404-styled page wired as the production exception handler (see §9).

### 2.2 Navigation & routing
- Routing is **convention-based Razor Pages** (file path → URL). No custom routes.
- Header/footer navigation (`Pages/Shared/_Header.cshtml`, `_Footer.cshtml`) expose: **Home, About, Services, FAQ, Contact**. A mobile off-canvas menu is in `_MobileNav.cshtml` (email, phone, location, LinkedIn link).

### 2.3 Services & industry pages
- One services page (`/services-1`) presenting all service lines in an accordion. "Sectors/industries" appear as a static card grid on the home page. **No per-service or per-industry detail pages** and no dynamic data.

### 2.4 FAQs
- Fully implemented as a static accordion on `/faq` (28 entries). No search/filtering; content is hard-coded.

### 2.5 Contact / enquiry form
- **Fully implemented** (see §4 for detail). `contact.cshtml` + `contact.cshtml.cs` (`ContactModel`). Server + client validation, honeypot, anti-forgery, Post-Redirect-Get, friendly error handling.

### 2.6 Email notifications
- **Implemented in code.** On submit, two emails are composed and dispatched: an **internal enquiry notification** and a **customer acknowledgement**. **Not yet active for live delivery** because production SMTP credentials are not configured (see §4.9).

### 2.7 Automatic customer acknowledgement emails
- **Implemented** (`Services/EnquiryMailer.cs` + `Services/EnquiryEmailTemplates.cs`), branded, with no response-time promise. Sent "best-effort" (a failure here does not fail the submission). Active only once SMTP is configured.

### 2.8 Microsoft Bookings integration
- **Not implemented.** A full-text search for `booking`/`Bookings`/Outlook booking URLs across the solution returned **no matches**. There is no Bookings embed, link or API usage anywhere.

### 2.9 Administrator functionality
- **Placeholder only.** `Areas/Admin/Pages/Index.cshtml` is a single secured page (`@attribute [Authorize]`) with static text and a sign-out link. There is **no** content management, enquiry management or any admin behaviour.

### 2.10 Authentication & authorisation
- **ASP.NET Core Identity is configured** (`Program.cs`: `AddDefaultIdentity<ApplicationUser>` + `AddRoles<IdentityRole>` + EF stores). The default Identity UI (`/Identity/Account/Login|Logout|Register`) is available via the `Identity.UI` package.
- The **only** protected resource is the admin placeholder, guarded by a bare `[Authorize]` (any authenticated user; **no role/policy requirement**). No roles are seeded. `SignIn.RequireConfirmedAccount = false`.
- The **public website uses no authentication** and never invokes Identity.

### 2.11 Dynamic vs static content
- **≈99% static.** All page content is hard-coded in `.cshtml`. The **only dynamic/server-side behaviour** is the contact-form POST → validation → email. There is no database-driven content, CMS, blog engine or search.

### 2.12 Functionality status summary

| Area | Status |
|---|---|
| Marketing pages, nav, routing | **Fully implemented** (static) |
| Services accordion, FAQ accordion | **Fully implemented** (static) |
| Contact form → validation → email (internal + acknowledgement) | **Fully implemented in code; inactive for live delivery** (no SMTP creds) |
| Local email testing (File delivery) | **Fully implemented & verified** |
| ASP.NET Core Identity + Admin area | **Configured but inactive** (secured placeholder, no real content/roles) |
| Database schema | **Identity tables only** (no business data) |
| Microsoft Bookings | **Not implemented** |
| Customer portal (`Areas/Portal`) | **Reserved / not implemented** (README only) |
| CMS, payments, blog, search, cookie consent, analytics | **Not implemented** |

---

## 3. Database and Data Storage

### 3.1 What exists
- **EF Core + SQL Server provider are installed and registered.** `Program.cs` calls `AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(connectionString))`.
- **`ApplicationDbContext`** (`Data/ApplicationDbContext.cs`) derives from `IdentityDbContext<ApplicationUser>` and declares **no `DbSet<>` of its own** — i.e. **only ASP.NET Core Identity tables**, no business entities.
- **`ApplicationUser`** (`Models/ApplicationUser.cs`) is an empty subclass of `IdentityUser` (no custom columns).
- **Migrations:** one — `Data/Migrations/20261221135404_InitialCreate.cs` — which creates the standard Identity schema (AspNetUsers, AspNetRoles, etc.). No business tables.
- **Connection string:** `DefaultConnection` is present only in `appsettings.Development.json` (LocalDB: `AlturaDb`). It is **not** in `appsettings.json` or `appsettings.Production.json`.

### 3.2 Read/write operations & enquiry storage
- **No application code performs any database read or write.** There are no `DbSet` queries, no `SaveChanges` calls outside Identity.
- **Customer enquiries are NOT stored.** The contact handler emails the enquiry and discards it; nothing is persisted. (If an email send fails, the enquiry is lost — see §9.)

### 3.3 Does authentication depend on the database?
- Yes — Identity uses the EF store. **But** the public site never authenticates, and the admin area is a non-functional placeholder. So in practice no database activity occurs unless someone manually visits the Identity login/admin URLs.

### 3.4 Can the website operate without a database?
- **Functionally, yes** for everything the public site actually does (serve pages + email enquiries).
- **Two caveats grounded in the code:**
  1. `Program.cs` **throws at startup** if `ConnectionStrings:DefaultConnection` is null:
     ```
     var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
         ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found. ...");
     ```
     So the app currently **requires a connection-string value to be present to boot**, even though it is never queried by the public site. `AddDbContext` is lazy, so **no connection to SQL Server is opened at startup** and the public pages never hit the database.
  2. A **reachable** SQL Server is only needed if/when the Admin/Identity login is actually used.

### 3.5 Definitive conclusion
> **A production database is NOT functionally required** to launch and run the current public website (static pages + email-only contact form). **No application data is stored in a database today.**
>
> To deploy the code *as-is*, a `DefaultConnection` **value** must be supplied in production (otherwise the app won't start), but the SQL Server it points at **does not need to be reachable** for the public site to serve pages — it is only exercised by the (placeholder) admin login. A trivial code change could make the DbContext/Identity optional and remove the connection-string-at-startup requirement entirely.

---

## 4. Contact Form and Email Integration

### 4.1 Submission processing
- `Pages/contact.cshtml` posts to `Pages/contact.cshtml.cs` → `ContactModel.OnPostAsync()`.
- Bound model `ContactForm` (Name, Phone, Email, Subject, Message, + honeypot `Website`), `[BindProperty]`.
- Flow: honeypot check → `ModelState` validation → `IEnquiryMailer.SendAsync(...)` → **Post-Redirect-Get** (`RedirectToPage()`), with a `[TempData]` success flag driving a "thank you" banner.

### 4.2 Server-side validation
- DataAnnotations on `ContactForm`: `Name` required (max 100), `Email` required + `[EmailAddress]` (max 150), `Message` required (max 4000), `Phone` `[Phone]` (max 40), `Subject` (max 150).

### 4.3 Client-side validation
- jQuery Validate initialised on `#contactForm` via a `@section Scripts` block in `contact.cshtml`. (The template's own `.contact-form-validated` auto-handler was deliberately **not** used — it performs an AJAX submit that would bypass the Razor POST.) The form carries `novalidate`; server validation remains the authoritative guard.

### 4.4 Spam prevention
- **Honeypot field** (`Form.Website`) hidden via the `.altura-hp` CSS rule; if populated, the submission is silently accepted and discarded (`ContactModel.OnPostAsync`). No CAPTCHA, no rate limiting.

### 4.5 Email delivery architecture (decoupled)
- `IEnquiryMailer` (`EnquiryMailer`) composes the two emails and calls `IMailDelivery`.
- `IMailDelivery` is the **swappable transport**, chosen in `Program.cs` by `Email:DeliveryMethod`:
  - **`FileMailDelivery`** — writes each email to `App_Data/sent-emails/*.html` (development; no credentials).
  - **`SmtpMailDelivery`** — sends via SMTP using **MailKit** (production).
- This means the **delivery mechanism can be changed (e.g. to Microsoft Graph) without touching the form or the enquiry logic**, satisfying the "configurable independently of the form" requirement.

### 4.6 SMTP / Graph / service dependencies
- **SMTP via MailKit**, defaulted to Microsoft 365 (`smtp.office365.com:587`, STARTTLS) in `EmailSettings`. **No Microsoft Graph** and no third-party email API are used. Settings bind from the `Email` configuration section.

### 4.7 Internal enquiry notification
- Sent to `Email:ToAddress` (configured `enquiries@alturarisk.co.uk`). **`Reply-To` is set to the customer's email**, so replying in Outlook goes straight to the enquirer (`EnquiryMailer`).

### 4.8 Customer acknowledgement
- Sent to the enquirer, thanking them and confirming receipt, **with no response-time promise**. Best-effort (failure is logged, doesn't fail the request).

### 4.9 Templates, branding & Reply-To
- `Services/EnquiryEmailTemplates.cs` builds two responsive, table-based HTML emails using Altura brand colours (blue `#0B54CE`, yellow `#FFC400`, navy `#06224F`), with HTML-encoded user input (injection-safe). Subject is auto-built (`Website enquiry: <subject>` or `Website enquiry from <name>`).

### 4.10 Error handling & logging
- `OnPostAsync` wraps the send in try/catch, logs failures via `ILogger<ContactModel>`, and shows a friendly message directing the visitor to email/phone instead. `SmtpMailDelivery` logs and rethrows; `IsSmtpConfigured` guards against sending with missing settings.

### 4.11 Local development testing
- With `Email:DeliveryMethod=File` (default in `appsettings.Development.json`), submitting the form writes both emails to `src/Altura.Web/App_Data/sent-emails/` as `.html` files for preview — **no live credentials required**. This path was exercised during development (sample output files exist in that folder).

### 4.12 Outstanding production configuration (client-confirmed context)
Confirmed: domain `alturarisk.co.uk`; registrar **123 Reg**; email **Microsoft 365**; enquiry address `enquiries@alturarisk.co.uk`; **shared mailbox** via Outlook.
Remaining to go live with email:
1. Set `Email:DeliveryMethod = Smtp` in the production environment.
2. Because `enquiries@` is a **shared mailbox** (no own password), authenticate as a **licensed user account with _Send As_ permission** and set `Email:FromAddress = enquiries@alturarisk.co.uk` — **or** switch delivery to **Microsoft Graph** (recommended if the tenant blocks SMTP AUTH).
3. Provide `Email:UserName` and the `Email:Password` **secret** via environment variable (`Email__Password`) — never committed.
4. Enable **Authenticated SMTP** for the sending account in Microsoft 365 (and confirm it isn't disabled tenant-wide).
5. Configure **SPF/DKIM** for `alturarisk.co.uk` (123 Reg DNS + M365) so the acknowledgement emails pass authentication and avoid spam folders.
6. Confirm the host permits **outbound SMTP (port 587)** — see §7/§8.

> Full step-by-step is documented in `docs/contact-form-email.md`.

---

## 5. Configuration and Security

### 5.1 Configuration files
- `appsettings.json` — `Logging`, `AllowedHosts: "*"`, and the `Email` section (`DeliveryMethod: "Smtp"`, host/port/STARTTLS, **empty** `UserName`/`Password`, from/to/branding fields). No connection string.
- `appsettings.Development.json` — LocalDB `DefaultConnection`, `DetailedErrors: true`, verbose logging, `Email:DeliveryMethod: "File"`.
- `appsettings.Production.json` — `Logging` (Warning) + `AllowedHosts: "*"` only. **No connection string and no Email overrides**, so production inherits `DeliveryMethod: Smtp` with empty credentials (i.e. email will fail until configured).

### 5.2 Secrets & credential management
- **User Secrets** enabled (`<UserSecretsId>` in the csproj). SMTP password and the production connection string are expected via User Secrets (dev) or environment variables (prod). **No secrets are committed** — `appsettings*.json` contain empty password fields, and `.gitignore` documents the policy. ✔️

### 5.3 HTTPS
- `app.UseHttpsRedirection()` always; `app.UseHsts()` in non-development. Dev HTTPS uses the local dev certificate (port 7142). Production TLS must be provided by the host (see §7).

### 5.4 Security headers
- **None.** No Content-Security-Policy, X-Content-Type-Options, X-Frame-Options, Referrer-Policy or Permissions-Policy are emitted (no custom middleware — `app.Use(...)` is not present). *(Recommended, §9.)*

### 5.5 Anti-forgery
- The contact form includes `@Html.AntiForgeryToken()` and Razor Pages validates anti-forgery tokens on POST by default. ✔️

### 5.6 Rate limiting
- **None.** No `AddRateLimiter`/`UseRateLimiter`. The honeypot is the only abuse control.

### 5.7 Personal data handling (GDPR-relevant)
- The contact form collects personal data (name, email, phone, message). It is **emailed, not stored** — minimal data footprint.
- **No privacy policy page** and **no cookie-consent mechanism** exist in the codebase.
- **Third-party calls from the browser:** Google Fonts (`_Layout`) and a Google Maps embed (About page) — these set cookies / share IP with Google and should be covered by a privacy/cookie notice, or self-hosted/removed. *(Recommended, §9.)*

### 5.8 Logging & error handling
- Default ASP.NET Core logging (console/stdout). No file sink or external log service. Email failures are logged. Production uses `UseExceptionHandler("/Error")`.

### 5.9 Hardcoded URLs / localhost dependencies
- **None in application code.** A search for `localhost`/`127.0.0.1` across `Pages/**` found nothing. `localhost` appears only in `run-altura.cmd` and `launchSettings.json` (local dev only). Internal links are root-relative (`/about`, `/services-1`, etc.). `WebsiteUrl`/addresses are configurable in `EmailSettings`.
- `AllowedHosts` is `"*"` — functional, but should be restricted to the live domain in production. *(Recommended, §9.)*

---

## 6. GitHub and Deployment

- **Repository:** `https://github.com/swkgek/altura.git` (`origin`). **Current branch: `feature/recolour`** (not `main`). Last commit `4ad2b77`.
- **Uncommitted work (critical):** a large body of work is **not committed** — including the **entire email/contact pipeline** (`Services/*.cs`), `docs/`, the new `StockImages/*`, and modifications to `Program.cs`, `appsettings*.json`, the csproj (MailKit) and several pages. `git status` shows ~14 modified + ~25 untracked files. **None of the contact-form/email functionality is in source control yet.**
- **CI/CD:** **None.** There is **no `.github/` directory and no GitHub Actions workflows**. No Azure/other pipeline files, no `Dockerfile`, no deployment scripts.
- **.gitignore:** sensible — ignores `bin/`/`obj/`, `.vs/`, EF local DB files, and `**/App_Data/sent-emails/`; documents that secrets live outside the repo.
- **Build/publish commands (standard):**
  - Build: `dotnet build -c Release`
  - Publish: `dotnet publish src/Altura.Web/Altura.Web.csproj -c Release -o ./publish`
  - EF (only if the DB/admin is activated): `dotnet ef database update`
- **Deployment model:** **Framework-dependent** publish (host supplies .NET 10) is simplest and smallest; **self-contained** is also possible (`-r <rid> --self-contained`) if the host lacks .NET 10.
- **OS suitability:** The application has **no Windows-specific dependencies** (SQL client, MailKit and Razor Pages are all cross-platform). **Linux hosting is fully suitable**; Windows is also fine.
- **Automated deployment from GitHub:** **Not currently configured.** It would need to be added (e.g. a GitHub Actions workflow, or the host's Git/Web Deploy/FTP integration).

---

## 7. Minimum Production Hosting Requirements

Based solely on the current app (static site + email-only contact form):

- **Runtime:** ASP.NET Core **.NET 10** (LTS). Host must offer .NET 10, or deploy self-contained.
- **CPU / memory:** Minimal. **1 vCPU and 512 MB–1 GB RAM** is comfortable for low traffic.
- **Storage:** Small — roughly **150–300 MB** (app + static template assets). No media library.
- **Database:** **Not required** for the public site (see §3). (Only needed if the admin/Identity login is later activated.)
- **Persistent file storage:** **Not required** for the public site. In production (SMTP delivery) nothing is written to disk. *Note:* ASP.NET Core Data Protection keys (used for anti-forgery/cookies) default to a per-host location; on a single instance this is fine. For multi-instance/scale-out, keys should be persisted to shared storage.
- **OS:** **Linux is suitable** (recommended for cost); Windows also works.
- **Outbound email connectivity:** **Required** — outbound **SMTP on port 587** to `smtp.office365.com`. Some budget shared hosts block outbound SMTP; if so, use **Microsoft Graph (HTTPS 443)** instead (the delivery layer is swappable).
- **SSL / custom domain:** **Required** — TLS certificate + binding for `alturarisk.co.uk` (and `www`). Managed/free certificates (Let's Encrypt or host-provided) are sufficient.
- **Background processing:** **None** required (no jobs, queues or schedulers).
- **Backup:** Source code is the source of truth (Git). No production data to back up unless/until the DB/admin is used.
- **Logging:** stdout/console is sufficient at launch; a log sink can be added later.

**Simplest viable architecture:** a **single small ASP.NET Core web app instance** (Linux), TLS + custom domain, outbound SMTP (or Graph) to Microsoft 365, **no database**, **no extra infrastructure**.

---

## 8. Affordable Hosting Assessment

Priority: affordable, reliable hosting for a low-traffic UK consultancy brochure site. A database is **not** required at launch, which widens the options and lowers cost.

> **Pricing note:** figures below are **indicative** and were taken from vendor/third-party pages at the time of writing; several are promotional. **Confirm current pricing at purchase.** "Verified" = taken from a cited source during this audit; "Estimate" = not individually verified.

### 8.1 Budget Windows ASP.NET shared hosting
- **SmarterASP.NET** — ASP.NET Core plans advertised from **~$2.95/mo** (promotional rates ~$2.37/mo seen), explicitly supporting current **.NET / ASP.NET Core** and **SQL Server**, with **free SSL**. Suitable and very cheap. *(Verified — [SmarterASP.NET hosting plans](https://www.smarterasp.net/hosting_plans); promotional.)* ✔️ Check outbound SMTP policy and that .NET 10 is offered.
- **HostForLIFE.eu** — Windows ASP.NET Core shared hosting from **~€3.49/mo** (promo ~€2.97), supporting **ASP.NET Core 10/11** and **SQL Server**, EU (Amsterdam) data centre, free SSL. *(Verified — [HostForLIFE.eu](https://hostforlife.eu/); promotional.)* ✔️ Good EU data-residency story for GDPR.
- **HostPresto** (UK) — UK-based host; typically ~£5–10/mo for Windows/ASP.NET. **.NET 10 support and exact pricing not verified in this audit.** *(Estimate — confirm .NET 10 + outbound SMTP directly.)*

*Trade-offs:* cheapest option; bundles SQL Server (handy if the admin/DB is activated later); but shared Windows hosts can be slower, some **block outbound SMTP**, and .NET 10 availability must be confirmed.

### 8.2 Managed cloud (Microsoft Azure)
- **Azure App Service** — **Free F1 = $0** (but no production SLA, app idles/sleeps, limited CPU minutes, and custom-domain TLS is not practical on Free). **Basic B1 (Linux) ≈ $13.14/month (~£10–11)** is the realistic entry tier for a custom-domain production site; **UK South** region gives **UK data residency**. *(Verified ranges — [Microsoft App Service pricing](https://azure.microsoft.com/en-us/pricing/details/app-service/linux/), and third-party summaries [opslyft](https://www.opslyft.com/blog/azure-app-service-pricing), [usage.ai](https://www.usage.ai/blogs/azure/app-service-pricing/); Windows ≈ 1.2–2× Linux.)* ✔️
- *Strengths:* first-class **GitHub Actions** deployment, managed free TLS, UK region, easy scaling, reliable; outbound SMTP/Graph both fine. *Trade-off:* ~3–4× the price of budget shared hosting.

### 8.3 AWS / Google Cloud
- Both can host this app (e.g. **AWS Lightsail** container/instance ~$5–12/mo *estimate*, or Elastic Beanstalk; **GCP Cloud Run** scales to zero, pennies at low traffic *estimate*). **More setup/operational overhead** than needed for a brochure site. *(Estimate.)* Not recommended for simplicity unless the client already uses these clouds.

### 8.4 Recommendation
- **Lowest cost, DB-included, EU/UK data:** **SmarterASP.NET** or **HostForLIFE.eu** (~£3–5/mo). Best if budget is the top priority. **Must confirm .NET 10 support and that outbound SMTP to Office 365 is allowed** (or plan to use Microsoft Graph).
- **Best balance of reliability, UK data residency, and painless GitHub CI/CD:** **Azure App Service Basic B1 (Linux), UK South** (~£10/mo), with managed TLS and GitHub Actions. Recommended if the client values UK hosting, GDPR posture and future growth over absolute lowest cost.
- Either way: **no database needs to be provisioned** at launch, so **avoid paying for SQL/managed DB** until the admin/portal is actually built.

| Provider | Indicative £/mo | OS | DB incl.? | GitHub deploy | UK/EU data | Notes |
|---|---|---|---|---|---|---|
| SmarterASP.NET | ~£2.50–4 (promo) | Windows | Yes (SQL Server) | Git/Web Deploy/FTP | EU DC option | Verify .NET 10 + outbound SMTP |
| HostForLIFE.eu | ~£3–5 (promo) | Windows | Yes (SQL Server) | Web Deploy/FTP | EU (NL) | Good GDPR; verify SMTP |
| HostPresto | ~£5–10 (est.) | Windows | Usually | Varies | UK | Verify .NET 10 + SMTP |
| Azure App Service B1 (Linux) | ~£10–11 | Linux | No (add only if needed) | GitHub Actions ✔ | UK South ✔ | Best CI/CD + growth |
| AWS/GCP | ~£4–12 (est.) | Linux | Optional | Yes | UK/EU regions | More ops overhead |

---

## 9. Production Readiness Assessment

### 🔴 Critical — must resolve before launch
1. **Commit & push the uncommitted work.** The entire contact-form/email feature (`Services/*`, `contact.cshtml[.cs]`, `Program.cs`, `appsettings*.json`, csproj) is **not in Git** (§6). It must be committed and merged (`feature/recolour` → `main`, or a deliberate deploy branch) before anything can be deployed.
2. **Production connection-string requirement.** `Program.cs` throws at startup if `DefaultConnection` is absent, and `appsettings.Production.json` has none (§3.4). Deploying as-is will **fail to start** unless a `DefaultConnection` environment variable is set — even though the DB isn't used. Either supply a value or make the DbContext/Identity registration conditional.
3. **Email not live.** Production inherits `DeliveryMethod: Smtp` with **empty credentials**, so enquiries will **fail to send** (the user sees a friendly error; the lead is not captured anywhere). Configure SMTP (shared-mailbox sender + Send As, or Microsoft Graph) and the `Email__Password` secret (§4.12).
4. **Email deliverability (SPF/DKIM).** Without SPF/DKIM for `alturarisk.co.uk`, acknowledgement emails to customers will likely be spam-filtered or rejected (§4.12).
5. **TLS + custom domain** binding for `alturarisk.co.uk`/`www` (host-dependent).

### 🟡 Recommended — should resolve before launch
- **Lock down the admin/Identity surface.** `Areas/Admin/Pages/Index.cshtml` uses a bare `[Authorize]` (any authenticated user) and the default Identity UI exposes **open self-registration** (`/Identity/Account/Register`). If the DB/Identity is live, a stranger could register and reach `/Admin`. Require an **Admin role/policy** and **disable public registration** — or remove Identity entirely until the admin is actually built.
- **Restrict `AllowedHosts`** to `alturarisk.co.uk;www.alturarisk.co.uk` in production (§5.9).
- **Add security headers** (CSP, X-Content-Type-Options, X-Frame-Options, Referrer-Policy) (§5.4).
- **Privacy/cookie compliance** (GDPR): add a privacy policy + cookie notice, and address the **Google Fonts / Google Maps** third-party calls (self-host fonts or disclose) (§5.7).
- **Branded error/404 handling.** `Error.cshtml` is only wired as the *exception* handler and is titled "404". Real 404s show the default host page. Add `UseStatusCodePagesWithReExecute("/Error")` (or a dedicated 404) (§2.1).
- **Enquiry resilience.** Enquiries are email-only; if the send fails the lead is lost. Consider also persisting enquiries (would introduce the first real DB use) or logging them durably.
- **Set up CI/CD** (GitHub Actions) for repeatable deployments (§6).

### 🟢 Optional — can follow after launch
- Remove or finish the **unlinked template pages** (`portfolio-1`, `testimonial`, `team-details`, `news`, `pricing`, `company-history`).
- Add **rate limiting** on the contact POST (honeypot already present).
- Standardise **image filename casing** for case-sensitive (Linux) hosting; self-host Google Fonts for performance/privacy.
- Tidy the **stale `Services/README.md`** ("intentionally empty" — no longer true).
- Future phases: admin CMS, enquiry management, customer **Portal**, Microsoft Bookings, analytics.

---

## 10. Executive Summary

- **Application type:** ASP.NET Core **Razor Pages** website (single project) — a largely static marketing/brochure site with one interactive contact form.
- **Framework & runtime:** **.NET 10** (`net10.0`), ASP.NET Core 10, C# / Razor.
- **Current implemented functionality:** Static pages (home, about, services accordion, FAQ accordion, articles, contact details) + a **fully coded contact form** that validates input, blocks bots (honeypot), and emails an **internal notification (Reply-To = customer)** plus a **branded customer acknowledgement**. Email delivery is **abstracted** (local File delivery in dev; SMTP in prod).
- **Database required:** **No** (no data is stored; enquiries are emailed). A connection-string *value* is currently needed only because of a startup guard; the DB itself is unused by the public site.
- **Windows hosting required:** **No** — Linux is fully suitable (and cheaper).
- **Email integration status:** **Implemented in code; not yet active in production** (needs SMTP/Graph credentials for the shared mailbox + SPF/DKIM).
- **GitHub deployment readiness:** **Not ready** — work is **uncommitted**, on `feature/recolour`, with **no CI/CD** and no deployment scripts.
- **Recommended hosting architecture:** A single small **Linux** ASP.NET Core web app, TLS + custom domain, outbound SMTP/Graph to Microsoft 365, **no database**, no extra infrastructure.
- **Minimum hosting requirements:** .NET 10, 1 vCPU / 512 MB–1 GB RAM, ~150–300 MB storage, outbound SMTP (587) or Graph (443), SSL + custom domain. No DB, no persistent storage, no background jobs.
- **Estimated monthly running cost:** **~£3–5/mo** on budget Windows ASP.NET shared hosting (SmarterASP.NET / HostForLIFE), or **~£10–11/mo** on **Azure App Service B1 (Linux, UK South)** for better CI/CD and UK data residency. *(Indicative — confirm at purchase.)*
- **Outstanding deployment tasks:** commit & merge the code; set a production `DefaultConnection` (or make the DB optional); configure SMTP/Graph credentials + secret; set `DeliveryMethod=Smtp`; SPF/DKIM; TLS + domain; restrict `AllowedHosts`; lock down admin/registration; add security headers; set up CI/CD.
- **Information / access required from the client:**
  1. The **licensed Microsoft 365 account** to send through (with *Send As* on `enquiries@`), or a decision to use **Microsoft Graph**; and an **app password/secret** or app-registration.
  2. **DNS access at 123 Reg** for domain pointing and **SPF/DKIM** records.
  3. Chosen **hosting provider/account** (and region).
  4. Confirmation whether the **admin area/database** is needed at launch (affects whether a DB is provisioned).
- **Recommended next steps:**
  1. Commit, push and merge the current work; tag a release.
  2. Decide hosting (Azure B1 Linux for CI/CD + UK data, or SmarterASP.NET/HostForLIFE for lowest cost) and confirm **.NET 10** + **outbound SMTP** support.
  3. Make the database optional (or provide a prod connection string) so the app boots without SQL.
  4. Configure production email (SMTP/Graph + secret) and DNS **SPF/DKIM**; send a live test.
  5. Bind TLS + custom domain; restrict `AllowedHosts`; add security headers; lock down admin/registration.
  6. Add a GitHub Actions deploy workflow.

---

*End of assessment. No source files, packages or infrastructure were modified in producing this report.*
