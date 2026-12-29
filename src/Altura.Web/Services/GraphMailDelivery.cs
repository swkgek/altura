using Azure.Identity;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Graph.Users.Item.SendMail;

namespace Altura.Web.Services;

/// <summary>
/// Production email delivery via Microsoft Graph using application (app-only) authentication —
/// the OAuth 2.0 client credentials flow against Microsoft Entra. The Entra app registration is
/// expected to hold the Mail.Send APPLICATION permission restricted to a single mailbox through
/// Exchange Online application RBAC (no tenant-wide mailbox access). All credentials come from
/// secure configuration; none are hardcoded. The From address is the configured sender mailbox.
/// </summary>
public class GraphMailDelivery : IMailDelivery
{
    private static readonly string[] Scopes = { "https://graph.microsoft.com/.default" };

    private readonly EmailSettings _settings;
    private readonly ILogger<GraphMailDelivery> _logger;
    private GraphServiceClient? _client;

    public GraphMailDelivery(IOptions<EmailSettings> settings, ILogger<GraphMailDelivery> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        if (!_settings.IsGraphConfigured)
        {
            // Fail loudly, not silently: the contact page surfaces a friendly error and the
            // enquiry is never reported as sent.
            throw new InvalidOperationException(
                "Microsoft Graph email is not configured. Set Email:TenantId, Email:ClientId, the " +
                "Email:ClientSecret secret and a sender mailbox (Email:FromAddress), or choose a " +
                "different Email:DeliveryMethod.");
        }

        var sender = _settings.GraphSender;

        var graphMessage = new Message
        {
            Subject = message.Subject,
            Body = new ItemBody { ContentType = BodyType.Html, Content = message.HtmlBody },
            ToRecipients = new List<Recipient>
            {
                new() { EmailAddress = new EmailAddress { Address = message.ToAddress, Name = message.ToName } }
            }
        };

        // The internal notification carries Reply-To = the customer, so replying in Outlook
        // responds straight to them.
        if (!string.IsNullOrWhiteSpace(message.ReplyToAddress))
        {
            graphMessage.ReplyTo = new List<Recipient>
            {
                new() { EmailAddress = new EmailAddress { Address = message.ReplyToAddress, Name = message.ReplyToName } }
            };
        }

        try
        {
            await GetClient().Users[sender].SendMail.PostAsync(
                new SendMailPostRequestBody { Message = graphMessage, SaveToSentItems = true },
                cancellationToken: cancellationToken);

            _logger.LogInformation(
                "Graph email sent from {Sender} to {Recipient} (subject: {Subject}).",
                sender, message.ToAddress, message.Subject);
        }
        catch (Exception ex)
        {
            // Log the failure WITHOUT the message body or any credential material.
            _logger.LogError(ex,
                "Microsoft Graph send failed from {Sender} to {Recipient} (subject: {Subject}).",
                sender, message.ToAddress, message.Subject);
            throw;
        }
    }

    /// <summary>
    /// Builds the Graph client lazily on first send (never at construction), so simply loading the
    /// contact page needs no credentials. One transient instance serves both enquiry emails, so the
    /// client and its cached token are reused within a single submission.
    /// </summary>
    private GraphServiceClient GetClient()
    {
        if (_client is not null)
        {
            return _client;
        }

        var credential = new ClientSecretCredential(_settings.TenantId, _settings.ClientId, _settings.ClientSecret);
        _client = new GraphServiceClient(credential, Scopes);
        return _client;
    }
}
