using Altura.Web.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace Altura.Web.Pages;

/// <summary>
/// Privacy Policy (UK GDPR / Data Protection Act 2018). Static legal content; contact details are
/// read from <see cref="EmailSettings"/> so they stay consistent with the rest of the site. Items
/// that must be confirmed by the client (registered office, company number, ICO registration,
/// retention periods) are shown as clearly-marked placeholders — nothing is invented.
/// </summary>
public class PrivacyModel : PageModel
{
    private readonly EmailSettings _email;

    public PrivacyModel(IOptions<EmailSettings> email) => _email = email.Value;

    public string ContactEmail => string.IsNullOrWhiteSpace(_email.ToAddress) ? "enquiries@alturarisk.co.uk" : _email.ToAddress;
    public string ContactPhone => string.IsNullOrWhiteSpace(_email.ContactPhone) ? "07753 412254" : _email.ContactPhone;
    public string ContactPhoneHref => ContactPhone.Replace(" ", string.Empty);

    /// <summary>Date this policy was last reviewed/updated. Update when the policy content changes.</summary>
    public string LastUpdated => "30 December 2026";

    public void OnGet()
    {
    }
}
