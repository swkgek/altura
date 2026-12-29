# Microsoft Graph email — setup & go-live guide

The website can send its contact-form emails through **Microsoft Graph** using **application
(app-only) authentication** — the OAuth 2.0 **client credentials** flow against Microsoft Entra.
The provider (`GraphMailDelivery`) is already implemented and wired in; it only needs the external
Microsoft 365 configuration below plus three values, after which you switch `Email:DeliveryMethod`
to `Graph`.

Until then the app stays on its safe defaults: **File** delivery in Development and **Disabled** in
Production (the contact form shows an alternative contact method instead of claiming a false send).

## How it works

- Authentication: `ClientSecretCredential(tenantId, clientId, clientSecret)` → `GraphServiceClient`
  with scope `https://graph.microsoft.com/.default` (app-only; no signed-in user).
- Send: `POST /users/{enquiries@alturarisk.co.uk}/sendMail` with `saveToSentItems = true`.
- The two branded emails are unchanged: an internal notification to `enquiries@alturarisk.co.uk`
  with **Reply-To = the customer**, and a branded acknowledgement to the customer. Both are sent
  **as** `enquiries@alturarisk.co.uk`.
- Access is restricted to that single mailbox via **Exchange Online RBAC for Applications** — not a
  tenant-wide Graph grant.

## Configuration keys (`Email` section)

| Config key | Environment variable | Secret? | Value |
|------------|----------------------|---------|-------|
| `Email:DeliveryMethod` | `Email__DeliveryMethod` | no | `Graph` to enable |
| `Email:TenantId` | `Email__TenantId` | no | Entra **Directory (tenant) ID** |
| `Email:ClientId` | `Email__ClientId` | no | Entra **Application (client) ID** |
| `Email:ClientSecret` | `Email__ClientSecret` | **YES** | App client secret **value** |
| `Email:FromAddress` | `Email__FromAddress` | no | Sender mailbox — already `enquiries@alturarisk.co.uk` |
| `Email:ToAddress` | `Email__ToAddress` | no | Internal inbox — already `enquiries@alturarisk.co.uk` |

`appsettings.json` ships `TenantId`, `ClientId` and `ClientSecret` **empty**. The secret must only
ever be supplied via user-secrets (dev) or the host's environment variables (prod) — never committed.
`GraphMailDelivery` refuses to send and logs a clear reason (naming the missing keys, never their
values) if tenant/client/secret/sender is missing, so the contact form shows a friendly error rather
than a false success.

(The double underscore `__` in an environment-variable name maps to the `:` config separator, e.g.
`Email__ClientSecret` → `Email:ClientSecret`.)

---

## Part A — Microsoft Entra app registration

Requires an account that can register apps (e.g. Application Administrator) and, for Part B,
**Exchange Administrator**.

1. **Microsoft Entra admin center → Identity → Applications → App registrations → New registration.**
   - Name: `Altura Website Mailer`
   - Supported account types: **Accounts in this organizational directory only** (single tenant)
   - Redirect URI: leave blank (this is not an interactive app). **Register.**
2. On the app **Overview**, copy:
   - **Application (client) ID** → `Email:ClientId`
   - **Directory (tenant) ID** → `Email:TenantId`
3. **Certificates & secrets → Client secrets → New client secret.** Description `Altura website`,
   expiry 12–24 months. **Copy the secret _Value_ immediately** (it is shown only once) →
   `Email:ClientSecret`. Record the expiry date and set a renewal reminder.
4. Record the **enterprise application (service principal) Object ID** — needed in Part B:
   **Entra admin center → Identity → Applications → Enterprise applications →** find
   `Altura Website Mailer` → copy its **Object ID**.
   (This is a *different* value from the App registration's own Object ID — use the Enterprise
   applications one.)
5. **Do not grant a tenant-wide Microsoft Graph `Mail.Send` application permission / admin consent.**
   Mailbox scoping is provided entirely by Exchange Online RBAC in Part B. Per Microsoft, an Entra
   grant is *not* constrained by RBAC (the two are additive), so a tenant-wide consent would defeat
   the scoping and let the app send as any mailbox. If such a grant already exists on this app,
   remove it.

---

## Part B — Exchange Online RBAC for Applications (scope to one mailbox)

This grants the app the **`Application Mail.Send`** role limited to `enquiries@alturarisk.co.uk`
only, using the modern RBAC-for-Applications model (which replaces the deprecated Application Access
Policies). Run in **Exchange Online PowerShell** (`Install-Module ExchangeOnlineManagement`), signed
in as an admin in the **Organization Management** role group.

```powershell
Connect-ExchangeOnline -UserPrincipalName admin@alturarisk.co.uk

# 1) Point Exchange at the Entra app. Use the Application (client) ID and the ENTERPRISE
#    APPLICATION object ID from Part A (steps 2 and 4).
New-ServicePrincipal -AppId <Application (client) ID> `
                     -ObjectId <Enterprise application Object ID> `
                     -DisplayName "Altura Website Mailer"

# 2) Define a scope that contains only the enquiries mailbox.
New-ManagementScope -Name "Altura Enquiries Mailbox" `
                    -RecipientRestrictionFilter "PrimarySmtpAddress -eq 'enquiries@alturarisk.co.uk'"

# 3) Assign the scoped Mail.Send application role to the service principal.
New-ManagementRoleAssignment -App <Application (client) ID> `
                             -Role "Application Mail.Send" `
                             -CustomResourceScope "Altura Enquiries Mailbox"

# 4) Verify. InScope must be TRUE for the enquiries mailbox...
Test-ServicePrincipalAuthorization -Identity "Altura Website Mailer" -Resource enquiries@alturarisk.co.uk | Format-Table
#    ...and FALSE for any other mailbox (proves it cannot send as anyone else):
Test-ServicePrincipalAuthorization -Identity "Altura Website Mailer" -Resource ceo@alturarisk.co.uk | Format-Table
```

Notes:
- RBAC changes are cached for roughly **30 minutes to 2 hours**, so a first live send may return
  `403` until the cache refreshes. `Test-ServicePrincipalAuthorization` bypasses the cache — trust
  it for immediate verification.
- `enquiries@alturarisk.co.uk` must be a real mailbox; a **shared mailbox is fine**. App-only Graph
  `sendMail` needs **no licence and no password** on that mailbox.

---

## Part C — Configure the credentials on SmarterASP.NET (production)

Set the values as **application-pool environment variables** so they live at the IIS level — **not**
in the Git repo and **not** in the deployed content folder, so the GitHub Actions Web Deploy never
overwrites or exposes them.

> **Hosting support confirmed.** SmarterASP.NET supports per-account environment variables set at the
> IIS **application-pool** level — the exact mechanism this provider depends on. They are managed from
> **Control Panel → Advanced → Pool Manager → Actions → Environment Variables** and are readable from
> the app through the normal .NET configuration / `Environment` APIs. Two caveats: variable names must
> be **unique within the application pool** (the `Email__…` names here are), and a change only takes
> effect once the **app pool is recycled**.
> _(Sources: SmarterASP.NET KB — [set an environment variable](https://www.smarterasp.net/support/kb/a2437/how-to-set-environment-variable-for-your-account.aspx) and [use an environment variable](https://www.smarterasp.net/support/kb/a2157/how-to-use-environment-variable-that-set-in-your-account.aspx). Content was rephrased for compliance with licensing restrictions.)_

1. SmarterASP.NET **Control Panel → Advanced → Pool Manager → Actions → Environment Variables**.
2. Add:
   - `Email__DeliveryMethod` = `Graph`
   - `Email__TenantId` = *(tenant ID)*
   - `Email__ClientId` = *(client ID)*
   - `Email__ClientSecret` = *(client secret value)*
3. **Recycle the application pool** (Pool Manager → Actions → Recycle) — environment-variable
   changes only take effect on restart.

Because these override `appsettings.json`, `appsettings.Production.json` can stay on
`DeliveryMethod = Disabled` in the repo (the safe default) and **no secret is ever committed**.

> The non-secret values (`TenantId`, `ClientId`, `DeliveryMethod`) may alternatively be committed to
> `appsettings.Production.json` via a normal pull request when going live. **`ClientSecret` must only
> ever be an environment variable / secret — never commit it.**

> Do **not** place the secret in `web.config`: the deployment pipeline overwrites `web.config` on
> every run, so it would be lost and could end up in source control. The app-pool environment
> variables above are the durable, safe location.

---

## Part D — Optional: test real Graph locally (needs Part A/B done)

Once the Entra app and RBAC exist, you can verify end-to-end from your machine without committing
anything:

```powershell
cd src/Altura.Web
dotnet user-secrets set "Email:TenantId"       "<tenant id>"
dotnet user-secrets set "Email:ClientId"       "<client id>"
dotnet user-secrets set "Email:ClientSecret"   "<client secret>"
dotnet user-secrets set "Email:DeliveryMethod" "Graph"   # overrides the dev File default
dotnet run
```

Submit the contact form; a real email should arrive at `enquiries@alturarisk.co.uk` (with
Reply-To = your test address), plus an acknowledgement to the address you entered. Afterwards run
`dotnet user-secrets clear` to return to the File-delivery default.

---

## Part E — Go-live checklist

- [ ] Entra app registered; Tenant ID, Client ID and client-secret value recorded (Part A).
- [ ] **No** tenant-wide Graph `Mail.Send` consent on the app (Part A, step 5).
- [ ] Exchange RBAC: service principal + management scope + `Application Mail.Send` assignment created (Part B).
- [ ] `Test-ServicePrincipalAuthorization` = **True** for `enquiries@alturarisk.co.uk`, **False** for other mailboxes.
- [ ] SPF / DKIM / DMARC aligned for `alturarisk.co.uk` (123 Reg DNS + Microsoft 365 DKIM) so mail to external customers is not marked as spam.
- [ ] SmarterASP.NET environment variables set and the app pool recycled (Part C).
- [ ] Live test from the production site: both emails arrive; **Reply** on the internal notification goes to the customer; the acknowledgement reaches an external inbox.
- [ ] Client-secret expiry diarised for renewal.

---

## Part F — What cannot be tested until Microsoft 365 access is available

Already verified locally: the build, dependency-injection wiring, configuration binding, the
graceful "not configured" path (honest error, **no false success**, no email sent, no secrets in
logs), and that the File and Disabled modes are unaffected.

Requires the live tenant, so **cannot** be verified yet:
- Token acquisition via client credentials against the real tenant.
- An actual Graph `sendMail` (HTTP 202 Accepted).
- Enforcement of the mailbox scope (send-as-another-mailbox denied) through RBAC.
- Real delivery, Reply-To behaviour in Outlook, and SPF/DKIM/DMARC alignment.
- End-to-end from the deployed SmarterASP.NET site with `DeliveryMethod = Graph`.

---

## Part G — Rollback

To disable Graph instantly, set `Email__DeliveryMethod` back to `Disabled` on SmarterASP.NET and
recycle the app pool. The contact form reverts to showing the alternative contact method; no
redeploy is required.

---

## Part H — Client-secret rotation & renewal

The Entra **client secret expires** (you chose a 12–24 month expiry in Part A, step 3). When it
lapses, Graph token acquisition fails and the contact form shows its friendly "couldn't send"
message — **no false success and no data lost**; the visitor simply sees the alternative contact
details. Rotate the secret **before** expiry, and immediately if it is ever exposed.

**Diarise the expiry** when you create the secret, with a reminder ~4 weeks ahead.

### Rotate with zero downtime (overlap method)

Entra lets an app hold **more than one** client secret at once, so you can roll the new secret in
before retiring the old one:

1. **Entra admin center → App registrations →** `Altura Website Mailer` **→ Certificates & secrets →
   New client secret.** Description e.g. `Altura website 2026-12`, expiry 12–24 months. **Copy the new
   _Value_ immediately** (shown only once).
2. Update `Email__ClientSecret` on SmarterASP.NET (Part C) to the **new** value and **recycle the app
   pool.** The old secret is still valid at this moment, so there is no outage.
3. Submit a test enquiry (or use Part D locally) to confirm sending still works on the new secret.
4. Back in **Certificates & secrets**, **delete the old secret.** Only the new one remains.

Nothing in the repository changes during a rotation — the secret lives only in the app-pool
environment variable. `TenantId` and `ClientId` are untouched (rotation replaces the secret only).

> **If a secret is leaked**, skip the overlap: delete it in Entra at once (which blocks it
> immediately), create a replacement, set it on the host and recycle. Until the new secret is in
> place the form degrades safely to the alternative-contact message.

---

## Part I — Deploying the Graph code & going live

The Graph provider code lives on the **`feature/graph-email`** branch. Deployment to production is
driven by the repository's existing GitHub Actions workflow, **"Deploy to SmarterASP.NET
(Production)"** (`.github/workflows/deploy.yml`):

- It is **manual only** (`workflow_dispatch`) and **guarded to the `main` branch**, so a deploy can
  never run from a feature branch.
- It builds and publishes **Release**, syncs the output to SmarterASP.NET via **Web Deploy
  (MSDeploy)** using the `WEBDEPLOY_*` GitHub secrets, and finishes with a post-deploy HTTPS smoke
  test.

**Go-live sequence:**

1. Merge `feature/graph-email` into `main` via a reviewed pull request.
2. Complete the Microsoft 365 setup (Parts A–B) and set the SmarterASP.NET environment variables
   (Part C) — including `Email__DeliveryMethod = Graph` — then recycle the app pool.
3. Run the **Deploy to SmarterASP.NET (Production)** workflow from `main`.
4. Work through the live test in the Part E checklist.

Once the code is deployed, **turning Graph on or off is purely an environment-variable change**
(`Email__DeliveryMethod` = `Graph` ↔ `Disabled`) plus an app-pool recycle — **no redeploy required.**
See **Part G** for the one-step rollback.
