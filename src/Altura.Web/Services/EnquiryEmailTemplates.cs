using System.Net;
using System.Text;

namespace Altura.Web.Services;

/// <summary>
/// Branded HTML email templates in Altura's colours (blue #0B54CE / yellow #FFC400 / navy #06224F).
/// Table-based layout with inline styles for broad email-client support.
/// </summary>
public static class EnquiryEmailTemplates
{
    private const string Blue = "#0B54CE";
    private const string Yellow = "#FFC400";
    private const string Navy = "#06224F";
    private const string Ink = "#222631";
    private const string Muted = "#5f636b"; // darkened from #74787c for WCAG AA contrast on white/light backgrounds
    private const string PageBg = "#f4f5f7";

    /// <summary>Internal notification sent to the business inbox with every submitted detail.</summary>
    public static string InternalNotification(EnquiryMessage e, EmailSettings s)
    {
        var rows = new StringBuilder();
        rows.Append(DetailRow("Name", Enc(e.Name)));
        rows.Append(DetailRow("Email", $"<a href=\"mailto:{Enc(e.Email)}\" style=\"color:{Blue};text-decoration:none;\">{Enc(e.Email)}</a>"));
        rows.Append(DetailRow("Phone", string.IsNullOrWhiteSpace(e.Phone) ? "&mdash;" : $"<a href=\"tel:{TelHref(e.Phone)}\" style=\"color:{Blue};text-decoration:none;\">{Enc(e.Phone)}</a>"));
        rows.Append(DetailRow("Subject", string.IsNullOrWhiteSpace(e.Subject) ? "&mdash;" : Enc(e.Subject)));

        var inner = $@"
<h1 style=""margin:0 0 8px;font-size:22px;color:{Ink};"">New website enquiry</h1>
<p style=""margin:0 0 24px;font-size:15px;line-height:1.6;color:{Muted};"">
  A new enquiry has come in through the website. Just reply to this email to respond directly to {Enc(e.Name)}.
</p>
<table role=""presentation"" cellpadding=""0"" cellspacing=""0"" width=""100%"" style=""border-collapse:collapse;"">
  {rows}
</table>
<h2 style=""margin:28px 0 8px;font-size:16px;color:{Ink};"">Message</h2>
<div style=""font-size:15px;line-height:1.7;color:{Ink};background:{PageBg};border-radius:8px;padding:16px 18px;"">
  {MultilineEnc(e.Message)}
</div>";

        return Wrap(s, "New website enquiry", $"New enquiry from {Strip(e.Name)}", inner);
    }

    /// <summary>Automatic acknowledgement sent to the customer (no specific response time promised).</summary>
    public static string CustomerAcknowledgement(EnquiryMessage e, EmailSettings s)
    {
        var recap = new StringBuilder();
        if (!string.IsNullOrWhiteSpace(e.Subject))
        {
            recap.Append(DetailRow("Subject", Enc(e.Subject)));
        }
        recap.Append(DetailRow("Message", MultilineEnc(e.Message)));

        var inner = $@"
<h1 style=""margin:0 0 16px;font-size:22px;color:{Ink};"">Thank you for getting in touch</h1>
<p style=""margin:0 0 14px;font-size:15px;line-height:1.7;color:{Ink};"">Hi {Enc(e.Name)},</p>
<p style=""margin:0 0 14px;font-size:15px;line-height:1.7;color:{Ink};"">
  Thank you for contacting {Enc(s.BusinessName)}. We've received your enquiry and a member of our team will be in touch.
</p>
<p style=""margin:0 0 10px;font-size:15px;line-height:1.7;color:{Muted};"">For your records, here's a copy of what you sent:</p>
<table role=""presentation"" cellpadding=""0"" cellspacing=""0"" width=""100%"" style=""border-collapse:collapse;"">
  {recap}
</table>
<p style=""margin:24px 0 14px;font-size:15px;line-height:1.7;color:{Ink};"">
  If you need to reach us in the meantime, email
  <a href=""mailto:{Enc(s.ToAddress)}"" style=""color:{Blue};text-decoration:none;"">{Enc(s.ToAddress)}</a>
  or call <a href=""tel:{TelHref(s.ContactPhone)}"" style=""color:{Blue};text-decoration:none;"">{Enc(s.ContactPhone)}</a>.
</p>
<p style=""margin:0;font-size:15px;line-height:1.7;color:{Ink};"">Kind regards,<br>The {Enc(s.BusinessName)} Team</p>
<p style=""margin:22px 0 0;font-size:12px;line-height:1.6;color:{Muted};"">
  This is an automated acknowledgement confirming we've received your message.
</p>";

        return Wrap(s, $"Thank you for contacting {Strip(s.BusinessName)}", "We've received your enquiry.", inner);
    }

    private static string DetailRow(string label, string valueHtml) =>
        $@"<tr>
  <td style=""padding:8px 16px 8px 0;font-size:13px;font-weight:bold;color:{Muted};text-transform:uppercase;letter-spacing:.04em;vertical-align:top;white-space:nowrap;"">{label}</td>
  <td style=""padding:8px 0;font-size:15px;color:{Ink};border-bottom:1px solid #ecedf0;"">{valueHtml}</td>
</tr>";

    private static string Wrap(EmailSettings s, string title, string preheader, string innerHtml) => $@"<!DOCTYPE html>
<html lang=""en"">
<head>
<meta charset=""utf-8"">
<meta name=""viewport"" content=""width=device-width, initial-scale=1"">
<title>{Enc(title)}</title>
<style>
  @media only screen and (max-width:620px) {{
    .altura-card {{ width:100% !important; border-radius:0 !important; }}
    .altura-head {{ padding:20px 22px !important; }}
    .altura-pad  {{ padding:24px 22px !important; }}
    .altura-foot {{ padding:18px 22px !important; }}
  }}
</style>
</head>
<body style=""margin:0;padding:0;background:{PageBg};"">
<span style=""display:none;max-height:0;overflow:hidden;opacity:0;"">{Enc(preheader)}</span>
<table role=""presentation"" cellpadding=""0"" cellspacing=""0"" width=""100%"" style=""background:{PageBg};"">
  <tr><td align=""center"" style=""padding:28px 16px;"">
    <table role=""presentation"" class=""altura-card"" cellpadding=""0"" cellspacing=""0"" width=""600"" style=""width:600px;max-width:100%;background:#ffffff;border-radius:14px;overflow:hidden;font-family:Arial,Helvetica,sans-serif;"">
      <tr><td class=""altura-head"" style=""background:{Blue};padding:26px 32px;"">
        <span style=""font-size:21px;font-weight:bold;color:#ffffff;letter-spacing:.2px;"">{Enc(s.BusinessName)}</span>
      </td></tr>
      <tr><td style=""height:4px;line-height:4px;font-size:0;background:{Yellow};"">&nbsp;</td></tr>
      <tr><td class=""altura-pad"" style=""padding:32px;"">{innerHtml}</td></tr>
      <tr><td class=""altura-foot"" style=""background:{Navy};padding:22px 32px;"">
        <p style=""margin:0;font-size:13px;line-height:1.7;color:#c7d0e0;"">
          {Enc(s.BusinessName)} &middot; Yorkshire, United Kingdom<br>
          <a href=""mailto:{Enc(s.ToAddress)}"" style=""color:#ffffff;text-decoration:none;"">{Enc(s.ToAddress)}</a>
          &middot; <a href=""tel:{TelHref(s.ContactPhone)}"" style=""color:#ffffff;text-decoration:none;"">{Enc(s.ContactPhone)}</a>
          &middot; <a href=""{Enc(s.WebsiteUrl)}"" style=""color:#ffffff;text-decoration:none;"">{DisplayUrl(s.WebsiteUrl)}</a>
        </p>
      </td></tr>
    </table>
  </td></tr>
</table>
</body>
</html>";

    private static string Enc(string? value) => WebUtility.HtmlEncode(value ?? string.Empty);

    /// <summary>Builds a tel: target: strip spaces so the dialler receives digits, then HTML-encode for the attribute.</summary>
    private static string TelHref(string? value) => Enc((value ?? string.Empty).Replace(" ", string.Empty));

    private static string MultilineEnc(string? value) =>
        WebUtility.HtmlEncode(value ?? string.Empty).Replace("\r\n", "\n").Replace("\n", "<br>");

    private static string Strip(string? value) => (value ?? string.Empty).Replace("\r", " ").Replace("\n", " ");

    private static string DisplayUrl(string? url) =>
        Enc((url ?? string.Empty).Replace("https://", string.Empty).Replace("http://", string.Empty).TrimEnd('/'));
}
