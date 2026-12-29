namespace Altura.Web.Services;

/// <summary>
/// No-op delivery used when <see cref="EmailSettings.DeliveryMethod"/> is "Disabled" (or unset) —
/// the production default until a live email provider is configured. It sends nothing and simply
/// records that an enquiry could not be delivered, so the contact page can show an alternative
/// contact method instead of falsely confirming a successful send.
/// </summary>
public class NullMailDelivery : IMailDelivery
{
    private readonly ILogger<NullMailDelivery> _logger;

    public NullMailDelivery(ILogger<NullMailDelivery> logger) => _logger = logger;

    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        // No recipient or subject logged: delivery is off and the enquiry details are not retained.
        _logger.LogWarning("Email delivery is disabled; an enquiry email was not sent.");
        return Task.CompletedTask;
    }
}
