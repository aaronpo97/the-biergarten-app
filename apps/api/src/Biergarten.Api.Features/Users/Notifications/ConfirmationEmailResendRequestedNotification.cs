using MediatR;

namespace Biergarten.Api.Features.Users.Notifications;

/// <summary>Tells the Emails slice that a user requested a new confirmation link.</summary>
public record ConfirmationEmailResendRequestedNotification(
    Guid UserId,
    string FirstName,
    string Email,
    string ConfirmationToken
) : INotification;
