using Altura.Web.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace Altura.Web.Pages;

/// <summary>
/// Privacy Policy (UK GDPR / Data Protection Act 2018). Static legal content. Contact details come
/// from <see cref="EmailSettings"/> and the company identity from <see cref="SeoOptions"/>, so the
/// policy, the footer disclosures and the Schema.org structured data cannot drift apart.
///
/// The company name, registration number, jurisdiction and registered office are confirmed values
/// (the number and jurisdiction were verified against the Companies House public register). The two
/// items still awaiting the client — the ICO registration reference and the international-transfer
/// position — remain clearly-marked placeholders. Nothing is invented.
/// </summary>
public class PrivacyModel : PageModel
{
    private readonly EmailSettings _email;
    private readonly SeoOptions _company;

    public PrivacyModel(IOptions<EmailSettings> email, IOptions<SeoOptions> company)
    {
        _email = email.Value;
        _company = company.Value;
    }

    public string ContactEmail => string.IsNullOrWhiteSpace(_email.ToAddress) ? "enquiries@alturarisk.co.uk" : _email.ToAddress;
    public string ContactPhone => string.IsNullOrWhiteSpace(_email.ContactPhone) ? "07753 412254" : _email.ContactPhone;
    public string ContactPhoneHref => ContactPhone.Replace(" ", string.Empty);

    // --- Confirmed company identity (see SeoOptions for provenance) ---
    public string CompanyName => _company.OrganisationName;
    public string CompanyNumber => _company.CompanyNumber;
    public string Jurisdiction => _company.Jurisdiction;
    public string RegisteredOffice => _company.RegisteredOfficeOneLine;

    /// <summary>Public website URL, used for the href.</summary>
    public string WebsiteUrl => _company.ProductionBaseUrl.TrimEnd('/');

    /// <summary>The same URL without the scheme, for display.</summary>
    public string WebsiteUrlDisplay => WebsiteUrl.Replace("https://", string.Empty).Replace("http://", string.Empty);

    /// <summary>Date this policy was last reviewed/updated. Update when the policy content changes.</summary>
    public string LastUpdated => "30 December 2026";

    public void OnGet()
    {
    }
}
