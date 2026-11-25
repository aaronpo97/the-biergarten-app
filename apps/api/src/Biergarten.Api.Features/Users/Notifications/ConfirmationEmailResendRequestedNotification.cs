using MediatR;

namespace Biergarten.Api.Features.Users.Notifications;

/// <summary>
///     Published after a user requests a fresh confirmation link. Handled by Biergarten.Api.Features.Emails to
///     send the resend confirmation email.
/// </summary>
public record ConfirmationEmailResendRequestedNotification(
    Guid UserId,
    string FirstName,
    string Email,
    string ConfirmationToken
) : INotification;
