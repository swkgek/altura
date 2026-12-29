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
