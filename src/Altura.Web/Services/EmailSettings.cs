namespace Altura.Web.Services;

/// <summary>
/// Email configuration. Non-secret values live in appsettings.json; the secrets — the SMTP
/// <see cref="Password"/> and the Graph <see cref="ClientSecret"/> — MUST come from user-secrets
/// (dev) or an environment variable / secret store (prod), and must never be committed.
///
/// Delivery is decoupled from the contact form: <see cref="DeliveryMethod"/> selects which
/// <c>IMailDelivery</c> implementation is used, so a production provider can be swapped in later
/// without changing the form or the enquiry logic.
/// </summary>
public class EmailSettings
{
    public const string SectionName = "Email";

    /// <summary>
    /// Delivery method (case-insensitive): "File" writes emails to disk for local testing
    /// (no credentials); "Smtp" sends via SMTP; "Graph" sends via Microsoft Graph; "Disabled"
    /// (the production default) sends nothing.
    /// </summary>
    public string DeliveryMethod { get; set; } = "Disabled";

    /// <summary>Folder the File delivery writes .html emails to (relative to the content root unless rooted).</summary>
    public string FileDirectory { get; set; } = "App_Data/sent-emails";

    // --- SMTP (Microsoft 365 = smtp.office365.com:587 STARTTLS) ---
    public string Host { get; set; } = "smtp.office365.com";
    public int Port { get; set; } = 587;
    public bool UseStartTls { get; set; } = true;

    /// <summary>Mailbox the app signs in as (an account permitted to send as the shared mailbox).</summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>SMTP app password / secret for <see cref="UserName"/>. Set via user-secrets / environment variable.</summary>
    public string Password { get; set; } = string.Empty;

    // --- Microsoft Graph (app-only / OAuth 2.0 client credentials; mailbox-scoped via Exchange RBAC) ---
    /// <summary>Microsoft Entra tenant (directory) ID. Client-specific; not a secret.</summary>
    public string TenantId { get; set; } = string.Empty;

    /// <summary>Entra application (client) ID of the app registration. Not a secret.</summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>Entra application client secret. Set via user-secrets / environment variable — never commit it.</summary>
    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>
    /// Maximum time, in seconds, to wait for a single Microsoft Graph send before abandoning it, so a
    /// slow or hung Graph call cannot block the contact-form request indefinitely. Defaults to 30.
    /// </summary>
    public int GraphSendTimeoutSeconds { get; set; } = 30;

    // --- Addressing / branding ---
    /// <summary>Address notifications are sent from (defaults to <see cref="UserName"/> if blank for SMTP).</summary>
    public string FromAddress { get; set; } = string.Empty;
    public string FromName { get; set; } = "Altura Risk & Compliance";

    /// <summary>Business inbox that receives enquiry notifications, e.g. enquiries@alturarisk.co.uk.</summary>
    public string ToAddress { get; set; } = string.Empty;

    public string BusinessName { get; set; } = "Altura Risk & Compliance";
    public string WebsiteUrl { get; set; } = "https://www.alturarisk.co.uk";
    public string ContactPhone { get; set; } = "07753 412254";

    /// <summary>
    /// Mailbox Microsoft Graph sends as. The Entra app must hold Mail.Send scoped to this mailbox
    /// (Exchange Online application RBAC). Falls back from <see cref="FromAddress"/> to <see cref="ToAddress"/>.
    /// </summary>
    public string GraphSender =>
        !string.IsNullOrWhiteSpace(FromAddress) ? FromAddress
        : !string.IsNullOrWhiteSpace(ToAddress) ? ToAddress
        : string.Empty;

    /// <summary>True only when the SMTP essentials are present (used before a real send).</summary>
    public bool IsSmtpConfigured =>
        !string.IsNullOrWhiteSpace(Host)
        && !string.IsNullOrWhiteSpace(UserName)
        && !string.IsNullOrWhiteSpace(Password)
        && !string.IsNullOrWhiteSpace(ToAddress);

    /// <summary>True only when the Microsoft Graph essentials are present (used before a real send).</summary>
    public bool IsGraphConfigured =>
        !string.IsNullOrWhiteSpace(TenantId)
        && !string.IsNullOrWhiteSpace(ClientId)
        && !string.IsNullOrWhiteSpace(ClientSecret)
        && !string.IsNullOrWhiteSpace(GraphSender)
        && !string.IsNullOrWhiteSpace(ToAddress);

    /// <summary>
    /// True when a real delivery mechanism is selected ("File", "Smtp" or "Graph"). When false
    /// (DeliveryMethod "Disabled" or unset) the contact page must not claim a successful send —
    /// it shows an alternative contact method instead.
    /// </summary>
    public bool IsDeliveryEnabled =>
        DeliveryMethod.Equals("File", StringComparison.OrdinalIgnoreCase)
        || DeliveryMethod.Equals("Smtp", StringComparison.OrdinalIgnoreCase)
        || DeliveryMethod.Equals("Graph", StringComparison.OrdinalIgnoreCase);
}
