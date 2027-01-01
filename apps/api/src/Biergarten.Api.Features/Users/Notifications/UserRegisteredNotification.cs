using MediatR;

namespace Biergarten.Api.Features.Users.Notifications;

/// <summary>Tells the Emails slice that a new user registered.</summary>
public record UserRegisteredNotification(
    Guid UserId,
    string FirstName,
    string Email,
    string ConfirmationToken
) : INotification;
