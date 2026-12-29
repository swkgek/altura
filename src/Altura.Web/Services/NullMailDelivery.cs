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
        _logger.LogWarning(
            "Email delivery is disabled; message to {Recipient} (subject: {Subject}) was not sent.",
            message.ToAddress, message.Subject);
        return Task.CompletedTask;
    }
}
