namespace Altura.Web.Services;

/// <summary>A single enquiry captured from the website contact form.</summary>
public record EnquiryMessage(
    string Name,
    string? Phone,
    string Email,
    string? Subject,
    string Message);

/// <summary>Sends enquiry notifications to the business inbox.</summary>
public interface IEnquiryMailer
{
    Task SendAsync(EnquiryMessage enquiry, CancellationToken cancellationToken = default);
}
