namespace Biergarten.Api.Features.Emails.Services;

/// <summary>Sends emails.</summary>
public interface IEmailProvider
{
    /// <summary>Sends an email to a single recipient.</summary>
    /// <param name="isHtml">
    ///     The value <see langword="true" /> sends <paramref name="body" /> as HTML. The value
    ///     <see langword="false" /> sends it as plain text.
    /// </param>
    Task SendAsync(string to, string subject, string body, bool isHtml = true);

    /// <summary>Sends an email to multiple recipients.</summary>
    /// <param name="isHtml">
    ///     The value <see langword="true" /> sends <paramref name="body" /> as HTML. The value
    ///     <see langword="false" /> sends it as plain text.
    /// </param>
    Task SendAsync(IEnumerable<string> to, string subject, string body, bool isHtml = true);
}
