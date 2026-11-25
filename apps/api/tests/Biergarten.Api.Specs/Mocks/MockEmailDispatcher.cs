using Biergarten.Api.Features.Emails.Services;

namespace Biergarten.Api.Specs.Mocks;

/// <summary>
///     Test double for <see cref="IEmailDispatcher" /> that records dispatches instead of sending
///     them. Registered as a singleton so a scenario can inspect what the app dispatched across
///     requests.
/// </summary>
public class MockEmailDispatcher : IEmailDispatcher
{
    /// <summary>
    ///     When set, every dispatch is recorded as an attempt and then fails with this exception,
    ///     simulating an unavailable mail server.
    /// </summary>
    public Exception? FailWith { get; set; }

    /// <summary>Registration emails that were dispatched successfully.</summary>
    public List<RegistrationEmail> SentRegistrationEmails { get; } = new();

    /// <summary>
    ///     Every registration dispatch that was attempted, including ones that failed.
    /// </summary>
    public List<RegistrationEmail> RegistrationEmailAttempts { get; } = new();

    /// <summary>Resend-confirmation emails that were dispatched successfully.</summary>
    public List<ResendConfirmationEmail> SentResendConfirmationEmails { get; } = new();

    /// <summary>
    ///     Every resend-confirmation dispatch that was attempted, including ones that failed.
    /// </summary>
    public List<ResendConfirmationEmail> ResendConfirmationEmailAttempts { get; } = new();

    public Task SendRegistrationEmailAsync(string firstName, string email, string confirmationToken)
    {
        RegistrationEmail sent = new()
        {
            FirstName = firstName,
            Email = email,
            ConfirmationToken = confirmationToken,
            SentAt = DateTime.UtcNow,
        };
        RegistrationEmailAttempts.Add(sent);

        if (FailWith is not null)
            return Task.FromException(FailWith);

        SentRegistrationEmails.Add(sent);
        return Task.CompletedTask;
    }

    public Task SendResendConfirmationEmailAsync(
        string firstName,
        string email,
        string confirmationToken
    )
    {
        ResendConfirmationEmail sent = new()
        {
            FirstName = firstName,
            Email = email,
            ConfirmationToken = confirmationToken,
            SentAt = DateTime.UtcNow,
        };
        ResendConfirmationEmailAttempts.Add(sent);

        if (FailWith is not null)
            return Task.FromException(FailWith);

        SentResendConfirmationEmails.Add(sent);
        return Task.CompletedTask;
    }

    public void Clear()
    {
        FailWith = null;
        SentRegistrationEmails.Clear();
        RegistrationEmailAttempts.Clear();
        SentResendConfirmationEmails.Clear();
        ResendConfirmationEmailAttempts.Clear();
    }

    public class RegistrationEmail
    {
        public string FirstName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string ConfirmationToken { get; init; } = string.Empty;
        public DateTime SentAt { get; init; }
    }

    public class ResendConfirmationEmail
    {
        public string FirstName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string ConfirmationToken { get; init; } = string.Empty;
        public DateTime SentAt { get; init; }
    }
}
