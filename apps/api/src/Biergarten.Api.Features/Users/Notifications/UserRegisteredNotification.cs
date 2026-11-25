using MediatR;

namespace Biergarten.Api.Features.Users.Notifications;

/// <summary>
///     Published after a new user registers. Handled by Biergarten.Api.Features.Emails to send the registration
///     confirmation email.
/// </summary>
public record UserRegisteredNotification(
    Guid UserId,
    string FirstName,
    string Email,
    string ConfirmationToken
) : INotification;
