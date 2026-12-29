# Contact form & email — how it works and what production needs

The website contact form (`/contact`) validates each submission, filters bots, and sends **two
branded HTML emails**:

1. **Internal notification** → the business inbox (`enquiries@alturarisk.co.uk`) with every
   submitted field. **Reply-To is set to the customer**, so hitting *Reply* in Outlook responds
   straight to them.
2. **Customer acknowledgement** → the person who filled in the form, thanking them and confirming
   the enquiry was received. (No response time is promised.)

## Architecture (why it's easy to change later)

Delivery is **decoupled from the form**:

- `IEnquiryMailer` (`EnquiryMailer`) — composes the two emails from the submission. The page only
  depends on this.
- `IMailDelivery` — the actual send. Three implementations:
  - `FileMailDelivery` — writes each email to disk as `.html` (local development / testing).
  - `SmtpMailDelivery` — sends via SMTP (MailKit); built for Microsoft 365.
  - `NullMailDelivery` — sends nothing (used when delivery is "Disabled", the production default).
- `EnquiryEmailTemplates` — the branded HTML (Altura blue `#0B54CE`, yellow `#FFC400`, navy `#06224F`).

Which delivery is used is chosen by **config only** (`Email:DeliveryMethod` = `File` | `Smtp` |
`Disabled`), so a different production provider (e.g. Microsoft Graph, SendGrid) can be added as a
new `IMailDelivery` **without touching the form, the templates or the enquiry logic**.

When delivery is `Disabled`, the contact page does **not** claim a successful send — it shows an
alternative contact method (email + phone) so a visitor is never falsely told their enquiry went
through. This is the production default until a live email provider is configured.

All settings live in the `Email` section of configuration and bind to `EmailSettings`.

## Local development & testing (no credentials needed)

`appsettings.Development.json` sets `Email:DeliveryMethod = "File"`. When you run the site in
Development and submit the form, **two `.html` files are written to**:

```
src/Altura.Web/App_Data/sent-emails/
```

Open them in a browser to preview exactly what each recipient would receive. Nothing is sent, and
**no credentials or Microsoft 365 access are required**. (That folder is git-ignored.)

Spam protection (honeypot) and both server- and client-side validation are active in this mode too,
so the whole submission journey can be tested locally.

## Going to production

**Production defaults to `Email:DeliveryMethod = "Disabled"`** (set in `appsettings.json`, reaffirmed
in `appsettings.Production.json`): the site deploys with the contact form showing an alternative
contact method and **no credentials required**. To turn on real sending, switch the method to `Smtp`
(or add Graph — see below) and supply the mailbox credentials via environment variables. `File`
delivery may also be enabled in production for controlled deployment testing.

### 1. Microsoft 365 — the shared mailbox nuance

`enquiries@alturarisk.co.uk` is a **shared mailbox**. Shared mailboxes don't have their own sign-in
password. To send "as" it over SMTP, authenticate as a **licensed user account that has _Send As_ (or
_Send on behalf_) permission** on the shared mailbox, and leave `FromAddress` as the shared address:

- `Email:UserName` = the licensed sending account (e.g. `jen@alturarisk.co.uk` or a dedicated sender).
- `Email:FromAddress` = `enquiries@alturarisk.co.uk` (already set).
- `Email:ToAddress` = `enquiries@alturarisk.co.uk` (already set).

Also in Microsoft 365:

- **Authenticated SMTP** must be enabled for that sending account
  (admin centre → the user → *Mail* → *Manage email apps* → *Authenticated SMTP*), **and** SMTP AUTH
  must not be disabled org-wide (`Get-TransportConfig | fl SmtpClientAuthenticationDisabled`).
- If the account has MFA / Security Defaults, SMTP AUTH may be blocked. If so, use the Graph option
  below instead.

### 2. Supply the secret (never commit it)

The SMTP password is read from `Email:Password`, supplied **outside** the code:

- Local (only if testing real SMTP in dev):
  ```
  dotnet user-secrets set "Email:Password" "THE-APP-PASSWORD" --project src/Altura.Web/Altura.Web.csproj
  ```
- Production: environment variable (double underscore):
  ```
  Email__Password = THE-APP-PASSWORD
  Email__UserName = the-sending-account@alturarisk.co.uk   # if not set in appsettings
  ```

`appsettings.json` ships with `UserName` and `Password` **empty** and `DeliveryMethod` **Disabled**.
If SMTP is selected but not fully configured, the form shows a friendly error and logs the exact
reason — it won't crash. While delivery is Disabled, the form shows the alternative contact method.

### 3. (Recommended alternative) Microsoft Graph

If the tenant blocks SMTP AUTH, add a `GraphMailDelivery : IMailDelivery` using an Entra app
registration (client credentials) with the **Mail.Send** application permission, then set
`Email:DeliveryMethod` accordingly. Because delivery is abstracted, this is a drop-in addition — the
form and templates don't change.

## Remaining production checklist

- [ ] Decide the sending account (licensed user with *Send As* on the shared mailbox) **or** choose Graph.
- [ ] Enable Authenticated SMTP for that account (or set up the Graph app registration).
- [ ] Set `Email:UserName` (if not in appsettings) and the `Email__Password` secret on the server.
- [ ] Switch `Email:DeliveryMethod` from `Disabled` to `Smtp` (or `Graph`) in the production environment.
- [ ] Verify SPF/DKIM for `alturarisk.co.uk` so the acknowledgement to customers doesn't land in spam
      (123 Reg DNS + Microsoft 365 DKIM).
- [ ] Send one live test and confirm both emails arrive and *Reply* on the internal one goes to the customer.

## Optional future enhancements

- Persist each enquiry to the database (`ApplicationDbContext`) as a backup / admin inbox.
- Add Microsoft Graph delivery (above).
- Add a CAPTCHA if honeypot proves insufficient against spam.
