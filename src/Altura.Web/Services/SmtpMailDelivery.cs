using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;

namespace Altura.Web.Services;

/// <summary>
/// Sends email by SMTP. Built for Microsoft 365 (smtp.office365.com:587, STARTTLS), but the
/// host/port are configurable so any SMTP relay works. Used in production.
/// </summary>
public class SmtpMailDelivery : IMailDelivery
{
    private readonly EmailSettings _settings;
    private readonly ILogger<SmtpMailDelivery> _logger;

    public SmtpMailDelivery(IOptions<EmailSettings> settings, ILogger<SmtpMailDelivery> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        if (!_settings.IsSmtpConfigured)
        {
            throw new InvalidOperationException(
                "SMTP email is not configured. Set Email:UserName, Email:ToAddress and the Email:Password " +
                "secret (user-secrets in dev, environment variable in prod), or use the File delivery method.");
        }

        var fromAddress = string.IsNullOrWhiteSpace(_settings.FromAddress) ? _settings.UserName : _settings.FromAddress;

        var mime = new MimeMessage();
        mime.From.Add(new MailboxAddress(_settings.FromName, fromAddress));
        mime.To.Add(new MailboxAddress(message.ToName ?? string.Empty, message.ToAddress));

        if (!string.IsNullOrWhiteSpace(message.ReplyToAddress))
        {
            mime.ReplyTo.Add(new MailboxAddress(message.ReplyToName ?? string.Empty, message.ReplyToAddress));
        }

        mime.Subject = message.Subject;
        mime.Body = new TextPart(TextFormat.Html) { Text = message.HtmlBody };

        using var client = new SmtpClient();
        try
        {
            var socketOptions = _settings.UseStartTls ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto;
            await client.ConnectAsync(_settings.Host, _settings.Port, socketOptions, cancellationToken);
            await client.AuthenticateAsync(_settings.UserName, _settings.Password, cancellationToken);
            await client.SendAsync(mime, cancellationToken);
            await client.DisconnectAsync(quit: true, cancellationToken);

            _logger.LogInformation("SMTP email sent to {Recipient} (subject: {Subject}).", message.ToAddress, message.Subject);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SMTP send failed for {Recipient} (subject: {Subject}).", message.ToAddress, message.Subject);
            throw;
        }
    }
}
