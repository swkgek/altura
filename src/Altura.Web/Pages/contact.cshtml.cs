using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Altura.Web.Pages;

/// <summary>
/// Contact / enquiry page. The visual form is preserved from the template.
/// Enquiry handling (validation, persistence and Microsoft 365 email notification) is a
/// Phase 2 feature. For now <see cref="OnPost"/> simply re-displays the page so the form
/// submits gracefully instead of erroring. Wire the real handling in here later.
/// </summary>
public class ContactModel : PageModel
{
    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        // TODO (Phase 2): validate the enquiry, persist it, and notify via Microsoft 365.
        return Page();
    }
}
