namespace Altura.Web.Services;

/// <summary>A single, ready-to-send email. The From address is supplied by the delivery layer.</summary>
public class EmailMessage
{
    public required string ToAddress { get; init; }
    public string? ToName { get; init; }
    public required string Subject { get; init; }
    public required string HtmlBody { get; init; }
    public string? ReplyToAddress { get; init; }
    public string? ReplyToName { get; init; }
}
