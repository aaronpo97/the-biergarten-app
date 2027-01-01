using Biergarten.Api.Features.Emails.Services;

namespace Biergarten.Api.Specs.Mocks;

/// <summary>Records emails and does not send them.</summary>
/// <remarks>
///     The container registers this class as a singleton, so a scenario can read the emails of all
///     its requests.
/// </remarks>
public class MockEmailDispatcher : IEmailDispatcher
{
    /// <summary>
    ///     Gets or sets the exception that each dispatch throws after it records the attempt.
    /// </summary>
    /// <remarks>
    ///     The value <see langword="null" /> means success. Use this property to simulate a mail
    ///     server that is not available.
    /// </remarks>
    public Exception? FailWith { get; set; }

    /// <summary>Gets the registration emails without an error.</summary>
    public List<RegistrationEmail> SentRegistrationEmails { get; } = new();

    /// <summary>Gets all registration attempts, with the failed ones.</summary>
    public List<RegistrationEmail> RegistrationEmailAttempts { get; } = new();

    /// <summary>Gets the resend-confirmation emails without an error.</summary>
    public List<ResendConfirmationEmail> SentResendConfirmationEmails { get; } = new();

    /// <summary>Gets all resend-confirmation attempts, with the failed ones.</summary>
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
