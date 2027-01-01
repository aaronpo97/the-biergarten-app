namespace Biergarten.Api.Features.Emails.Services;

/// <summary>Sends emails about user accounts.</summary>
public interface IEmailDispatcher
{
    /// <summary>Sends a welcome email with an account confirmation link to a new user.</summary>
    /// <remarks>The task completes when the mail server accepts or rejects the email.</remarks>
    /// <param name="confirmationToken">
    ///     The token that the method puts in the confirmation link.
    /// </param>
    Task SendRegistrationEmailAsync(string firstName, string email, string confirmationToken);

    /// <summary>
    ///     Sends an email with a new account confirmation link to a user who requested one.
    /// </summary>
    /// <remarks>The task completes when the mail server accepts or rejects the email.</remarks>
    /// <param name="confirmationToken">
    ///     The token that the method puts in the confirmation link.
    /// </param>
    Task SendResendConfirmationEmailAsync(string firstName, string email, string confirmationToken);
}
