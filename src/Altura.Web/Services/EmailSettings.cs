namespace Altura.Web.Services;

/// <summary>
/// Email configuration. Non-secret values live in appsettings.json; the <see cref="Password"/>
/// MUST come from user-secrets (dev) or an environment variable / secret store (prod) — never commit it.
///
/// Delivery is decoupled from the contact form: <see cref="DeliveryMethod"/> selects which
/// <c>IMailDelivery</c> implementation is used, so a production provider can be swapped in later
/// without changing the form or the enquiry logic.
/// </summary>
public class EmailSettings
{
    public const string SectionName = "Email";

    /// <summary>
    /// Delivery method: "File" writes emails to disk for local testing (no credentials),
    /// "Smtp" sends for real, "Disabled" (the production default) sends nothing.
    /// </summary>
    public string DeliveryMethod { get; set; } = "Disabled";

    /// <summary>Folder the File delivery writes .html emails to (relative to the content root unless rooted).</summary>
    public string FileDirectory { get; set; } = "App_Data/sent-emails";

    // --- SMTP (production: Microsoft 365 = smtp.office365.com:587 STARTTLS) ---
    public string Host { get; set; } = "smtp.office365.com";
    public int Port { get; set; } = 587;
    public bool UseStartTls { get; set; } = true;

    /// <summary>Mailbox the app signs in as (an account permitted to send as the shared mailbox).</summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>App password / secret for <see cref="UserName"/>. Set via user-secrets / environment variable.</summary>
    public string Password { get; set; } = string.Empty;

    // --- Addressing / branding ---
    /// <summary>Address notifications are sent from (defaults to <see cref="UserName"/> if blank).</summary>
    public string FromAddress { get; set; } = string.Empty;
    public string FromName { get; set; } = "Altura Risk & Compliance";

    /// <summary>Business inbox that receives enquiry notifications, e.g. enquiries@alturarisk.co.uk.</summary>
    public string ToAddress { get; set; } = string.Empty;

    public string BusinessName { get; set; } = "Altura Risk & Compliance";
    public string WebsiteUrl { get; set; } = "https://www.alturarisk.co.uk";
    public string ContactPhone { get; set; } = "07753 412254";

    /// <summary>True only when the SMTP essentials are present (used before a real send).</summary>
    public bool IsSmtpConfigured =>
        !string.IsNullOrWhiteSpace(Host)
        && !string.IsNullOrWhiteSpace(UserName)
        && !string.IsNullOrWhiteSpace(Password)
        && !string.IsNullOrWhiteSpace(ToAddress);

    /// <summary>
    /// True when a real delivery mechanism is selected ("File" or "Smtp"). When false
    /// (DeliveryMethod "Disabled" or unset) the contact page must not claim a successful
    /// send — it shows an alternative contact method instead.
    /// </summary>
    public bool IsDeliveryEnabled =>
        DeliveryMethod.Equals("File", StringComparison.OrdinalIgnoreCase)
        || DeliveryMethod.Equals("Smtp", StringComparison.OrdinalIgnoreCase);
}
