using Biergarten.Api.Domain.Exceptions;
using Biergarten.Configuration;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace Biergarten.Api.Features.Emails.Services;

/// <summary>Sends emails through SMTP with MailKit.</summary>
public class SmtpEmailProvider : IEmailProvider
{
    private readonly string _fromEmail;
    private readonly string _fromName;
    private readonly string _host;
    private readonly string? _password;
    private readonly int _port;
    private readonly string? _username;
    private readonly bool _useSsl;

    /// <summary>
    ///     Initializes a new instance of the <see cref="SmtpEmailProvider" /> class from the
    ///     <c>SMTP_*</c> settings.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when <c>SMTP_HOST</c>, <c>SMTP_PORT</c> or <c>SMTP_FROM_EMAIL</c> is not set, or
    ///     when <c>SMTP_PORT</c> is not a whole number.
    /// </exception>
    public SmtpEmailProvider(IConfiguration configuration)
    {
        _host = ConfigurationHelpers.GetKeyOrThrow(configuration, ConfigurationKeys.SmtpHost);

        _port = ConfigurationHelpers.GetIntKeyOrThrow(configuration, ConfigurationKeys.SmtpPort);

        _username = configuration[ConfigurationKeys.SmtpUsername];
        _password = configuration[ConfigurationKeys.SmtpPassword];

        string useSslString = configuration[ConfigurationKeys.SmtpUseSsl] ?? "true";
        _useSsl = bool.Parse(useSslString);

        _fromEmail = ConfigurationHelpers.GetKeyOrThrow(
            configuration,
            ConfigurationKeys.SmtpFromEmail
        );

        _fromName = configuration[ConfigurationKeys.SmtpFromName] ?? "The Biergarten";
    }

    /// <inheritdoc/>
    public async Task SendAsync(string to, string subject, string body, bool isHtml = true)
    {
        await SendAsync([to], subject, body, isHtml);
    }

    /// <inheritdoc/>
    /// <remarks>
    ///     If SSL is on, the connection uses StartTLS. If SSL is off, the connection has no
    ///     encryption. The provider authenticates only if the settings contain credentials.
    /// </remarks>
    /// <exception cref="EmailDeliveryException">
    ///     Thrown when the connection, the authentication or the send fails. The inner exception is
    ///     the original one.
    /// </exception>
    public async Task SendAsync(
        IEnumerable<string> to,
        string subject,
        string body,
        bool isHtml = true
    )
    {
        MimeMessage message = new();
        message.From.Add(new MailboxAddress(_fromName, _fromEmail));

        foreach (string recipient in to)
            message.To.Add(MailboxAddress.Parse(recipient));

        message.Subject = subject;

        BodyBuilder bodyBuilder = new();
        if (isHtml)
            bodyBuilder.HtmlBody = body;
        else
            bodyBuilder.TextBody = body;

        message.Body = bodyBuilder.ToMessageBody();

        using SmtpClient client = new();

        try
        {
            SecureSocketOptions secureSocketOptions = _useSsl
                ? SecureSocketOptions.StartTls
                : SecureSocketOptions.None;

            await client.ConnectAsync(_host, _port, secureSocketOptions);

            if (!string.IsNullOrEmpty(_username) && !string.IsNullOrEmpty(_password))
                await client.AuthenticateAsync(_username, _password);

            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            throw new EmailDeliveryException($"Failed to send email: {ex.Message}", ex);
        }
    }
}
