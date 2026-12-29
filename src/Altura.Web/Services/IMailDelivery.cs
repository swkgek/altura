namespace Altura.Web.Services;

/// <summary>
/// Low-level email delivery. Swappable via configuration: a local file writer in development,
/// SMTP (Microsoft 365) in production — and a different provider could be added later.
/// The contact form depends on <see cref="IEnquiryMailer"/>, never on this directly, so the
/// delivery mechanism can change without rewriting the form.
/// </summary>
public interface IMailDelivery
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}
