using System.ComponentModel.DataAnnotations;

namespace TeamFlow.Api.Options;

// Env: Smtp__Host, Smtp__Port, Smtp__From  (.env: SMTP_HOST, SMTP_PORT, SMTP_FROM)
public sealed class SmtpOptions
{
    public const string SectionName = "Smtp";

    [Required]
    public string Host { get; init; } = string.Empty;

    [Range(1, 65535)]
    public int Port { get; init; } = 1025;

    [Required, EmailAddress]
    public string From { get; init; } = string.Empty;
}
