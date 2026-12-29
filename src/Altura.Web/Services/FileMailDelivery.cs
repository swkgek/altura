using Microsoft.Extensions.Options;

namespace Altura.Web.Services;

/// <summary>
/// Development delivery: writes each email to disk as an .html file instead of sending it, so the
/// whole submission flow and the branded templates can be previewed without any live credentials.
/// Open the generated file in a browser to see exactly what the recipient would receive.
/// </summary>
public class FileMailDelivery : IMailDelivery
{
    private readonly ILogger<FileMailDelivery> _logger;
    private readonly string _directory;

    public FileMailDelivery(IOptions<EmailSettings> settings, IHostEnvironment env, ILogger<FileMailDelivery> logger)
    {
        _logger = logger;
        var configured = string.IsNullOrWhiteSpace(settings.Value.FileDirectory)
            ? "App_Data/sent-emails"
            : settings.Value.FileDirectory;
        _directory = Path.IsPathRooted(configured)
            ? configured
            : Path.Combine(env.ContentRootPath, configured);
    }

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(_directory);

        var timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
        var safeRecipient = string.Concat((message.ToAddress ?? "unknown").Split(Path.GetInvalidFileNameChars()));
        var path = Path.Combine(_directory, $"{timestamp}_{safeRecipient}.html");

        // A readable header (as an HTML comment) so the envelope is visible when the file is opened.
        var header =
            $"<!--\n" +
            $"  To:       {message.ToName} <{message.ToAddress}>\n" +
            $"  Reply-To: {message.ReplyToName} <{message.ReplyToAddress}>\n" +
            $"  Subject:  {message.Subject}\n" +
            $"  (written by FileMailDelivery — not actually sent)\n" +
            $"-->\n";

        await File.WriteAllTextAsync(path, header + message.HtmlBody, cancellationToken);

        // Log the destination folder only — never the recipient (the filename contains their
        // address), the subject or the body.
        _logger.LogInformation("Email written to the {Directory} folder — File delivery, not sent.", _directory);
    }
}
