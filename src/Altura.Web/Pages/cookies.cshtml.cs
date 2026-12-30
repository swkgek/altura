using Altura.Web.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace Altura.Web.Pages;

/// <summary>
/// Cookie Policy. Describes the (strictly necessary only) cookies the site actually sets. Because
/// the site uses only strictly-necessary first-party cookies and no analytics/advertising/tracking,
/// no consent banner is required under PECR — this is explained on the page.
/// </summary>
public class CookiesModel : PageModel
{
    private readonly EmailSettings _email;

    public CookiesModel(IOptions<EmailSettings> email) => _email = email.Value;

    public string ContactEmail => string.IsNullOrWhiteSpace(_email.ToAddress) ? "enquiries@alturarisk.co.uk" : _email.ToAddress;

    /// <summary>Date this policy was last reviewed/updated.</summary>
    public string LastUpdated => "30 December 2026";

    public void OnGet()
    {
    }
}
