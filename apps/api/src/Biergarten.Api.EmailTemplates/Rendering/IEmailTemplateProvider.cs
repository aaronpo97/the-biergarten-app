namespace Biergarten.Api.EmailTemplates.Rendering;

/// <summary>Renders Razor email templates to HTML.</summary>
public interface IEmailTemplateProvider
{
    /// <summary>Renders the registration confirmation email template.</summary>
    /// <param name="username">The name that the greeting shows.</param>
    /// <param name="confirmationLink">The URL that confirms the account of the recipient.</param>
    /// <returns>The HTML for the email body.</returns>
    Task<string> RenderUserRegisteredEmailAsync(string username, string confirmationLink);

    /// <summary>Renders the resend-confirmation email template.</summary>
    /// <param name="username">The name that the greeting shows.</param>
    /// <param name="confirmationLink">The URL that confirms the account of the recipient.</param>
    /// <returns>The HTML for the email body.</returns>
    Task<string> RenderResendConfirmationEmailAsync(string username, string confirmationLink);
}
