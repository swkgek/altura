using Microsoft.Extensions.Options;

namespace Altura.Web.Services;

/// <summary>
/// Composes and sends the two enquiry emails (internal notification + customer acknowledgement)
/// via <see cref="IMailDelivery"/>. The contact form depends on this interface only, so the
/// underlying delivery mechanism can change without affecting the form.
/// </summary>
public class EnquiryMailer : IEnquiryMailer
{
    private readonly IMailDelivery _delivery;
    private readonly EmailSettings _settings;
    private readonly ILogger<EnquiryMailer> _logger;

    public EnquiryMailer(IMailDelivery delivery, IOptions<EmailSettings> settings, ILogger<EnquiryMailer> logger)
    {
        _delivery = delivery;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SendAsync(EnquiryMessage enquiry, CancellationToken cancellationToken = default)
    {
        // 1) Internal notification to the business inbox. Reply-To is the customer, so hitting
        //    Reply in Outlook responds straight to them.
        var subject = string.IsNullOrWhiteSpace(enquiry.Subject)
            ? $"Website enquiry from {enquiry.Name}"
            : $"Website enquiry: {enquiry.Subject}";

        await _delivery.SendAsync(new EmailMessage
        {
            ToAddress = _settings.ToAddress,
            ToName = _settings.BusinessName,
            Subject = subject,
            HtmlBody = EnquiryEmailTemplates.InternalNotification(enquiry, _settings),
            ReplyToAddress = enquiry.Email,
            ReplyToName = enquiry.Name,
        }, cancellationToken);

        // 2) Acknowledgement to the customer. Best-effort: a bounce here must not fail the
        //    submission, because the internal notification (the actual lead) has already gone.
        try
        {
            await _delivery.SendAsync(new EmailMessage
            {
                ToAddress = enquiry.Email,
                ToName = enquiry.Name,
                Subject = $"Thank you for contacting {_settings.BusinessName}",
                HtmlBody = EnquiryEmailTemplates.CustomerAcknowledgement(enquiry, _settings),
                ReplyToAddress = _settings.ToAddress,
                ReplyToName = _settings.BusinessName,
            }, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Customer acknowledgement email failed; the internal enquiry notification had already been sent.");
        }
    }
}
