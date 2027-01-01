using Biergarten.Api.EmailTemplates.Rendering;
using Biergarten.Configuration;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;

namespace Biergarten.Api.Features.Emails.Services;

/// <summary>
///     Builds the account emails from templates and sends them through
///     <see cref="IEmailProvider" />.
/// </summary>
public class EmailDispatcher(
    IEmailProvider emailProvider,
    IEmailTemplateProvider emailTemplateProvider,
    IConfiguration configuration
) : IEmailDispatcher
{
    /// <summary>
    ///     Gets the base URL of the website for confirmation links, from <c>WEBSITE_BASE_URL</c>.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when <c>WEBSITE_BASE_URL</c> is not set.
    /// </exception>
    private string WebsiteBaseUrl =>
        ConfigurationHelpers.GetKeyOrThrow(configuration, ConfigurationKeys.WebsiteBaseUrl);

    /// <inheritdoc />
    public async Task SendRegistrationEmailAsync(
        string firstName,
        string email,
        string confirmationToken
    )
    {
        string confirmationLink = QueryHelpers.AddQueryString(
            $"{WebsiteBaseUrl}/confirm",
            "token",
            confirmationToken
        );

        string emailHtml = await emailTemplateProvider.RenderUserRegisteredEmailAsync(
            firstName,
            confirmationLink
        );

        await emailProvider.SendAsync(email, "Welcome to The Biergarten App!", emailHtml);
    }

    /// <inheritdoc />
    public async Task SendResendConfirmationEmailAsync(
        string firstName,
        string email,
        string confirmationToken
    )
    {
        string confirmationLink = QueryHelpers.AddQueryString(
            $"{WebsiteBaseUrl}/confirm",
            "token",
            confirmationToken
        );

        string emailHtml = await emailTemplateProvider.RenderResendConfirmationEmailAsync(
            firstName,
            confirmationLink
        );

        await emailProvider.SendAsync(
            email,
            "Confirm Your Email - The Biergarten App",
            emailHtml,
            true
        );
    }
}
