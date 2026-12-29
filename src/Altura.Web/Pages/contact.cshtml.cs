using System.ComponentModel.DataAnnotations;
using Altura.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace Altura.Web.Pages;

/// <summary>
/// Contact / enquiry page. On submit the form is validated and emailed via <see cref="IEnquiryMailer"/>
/// (internal notification + customer acknowledgement). A hidden honeypot field filters bots.
/// Uses Post-Redirect-Get so a refresh doesn't resubmit; a TempData flag shows the thank-you banner.
///
/// When email delivery is disabled (<see cref="EmailSettings.IsDeliveryEnabled"/> is false — the
/// production default until a provider is configured), the page does NOT claim a successful send;
/// it shows an alternative contact method instead.
/// </summary>
public class ContactModel : PageModel
{
    private readonly IEnquiryMailer _mailer;
    private readonly EmailSettings _email;
    private readonly ILogger<ContactModel> _logger;

    public ContactModel(IEnquiryMailer mailer, IOptions<EmailSettings> emailOptions, ILogger<ContactModel> logger)
    {
        _mailer = mailer;
        _email = emailOptions.Value;
        _logger = logger;
    }

    [BindProperty]
    public ContactForm Form { get; set; } = new();

    /// <summary>Set after a successful send; survives the PRG redirect via TempData.</summary>
    [TempData]
    public bool Submitted { get; set; }

    /// <summary>
    /// Set when email delivery is disabled: the view shows an alternative contact method
    /// rather than falsely confirming the enquiry was sent. Survives the PRG redirect.
    /// </summary>
    [TempData]
    public bool DeliveryUnavailable { get; set; }

    /// <summary>Public enquiry address shown when the form can't deliver (falls back to the known address).</summary>
    public string ContactEmail => string.IsNullOrWhiteSpace(_email.ToAddress) ? "enquiries@alturarisk.co.uk" : _email.ToAddress;

    /// <summary>Public phone number shown when the form can't deliver (falls back to the known number).</summary>
    public string ContactPhone => string.IsNullOrWhiteSpace(_email.ContactPhone) ? "07753 412254" : _email.ContactPhone;

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Honeypot: a hidden field real visitors never see. If it's filled, it's almost certainly
        // a bot — quietly discard the submission (don't reveal the trap). Mirror the outcome a real
        // visitor would see so the trap isn't exposed.
        if (!string.IsNullOrWhiteSpace(Form.Website))
        {
            _logger.LogInformation("Contact form honeypot triggered; enquiry discarded.");
            if (_email.IsDeliveryEnabled) { Submitted = true; } else { DeliveryUnavailable = true; }
            return RedirectToPage();
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Delivery disabled (production default until an email provider is configured): don't pretend
        // the message was sent — direct the visitor to an alternative contact method.
        if (!_email.IsDeliveryEnabled)
        {
            _logger.LogInformation("Contact form submitted while email delivery is disabled; showing alternative contact method.");
            DeliveryUnavailable = true;
            return RedirectToPage();
        }

        try
        {
            await _mailer.SendAsync(new EnquiryMessage(
                Form.Name, Form.Phone, Form.Email, Form.Subject, Form.Message));

            Submitted = true;
            return RedirectToPage();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Contact form submission could not be sent.");
            ModelState.AddModelError(string.Empty,
                $"Sorry, we couldn't send your message right now. Please email us directly at {ContactEmail} or call {ContactPhone}.");
            return Page();
        }
    }
}

/// <summary>The contact-form fields, with validation.</summary>
public class ContactForm
{
    [Required(ErrorMessage = "Please enter your name.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [StringLength(40)]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Subject { get; set; }

    [Required(ErrorMessage = "Please enter a message.")]
    [StringLength(4000)]
    public string Message { get; set; } = string.Empty;

    /// <summary>Honeypot — must remain empty. Hidden from real users; bots tend to fill it in.</summary>
    public string? Website { get; set; }
}
