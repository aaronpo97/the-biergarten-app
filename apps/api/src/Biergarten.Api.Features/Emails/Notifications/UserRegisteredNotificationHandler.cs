using Biergarten.Api.Features.Emails.Services;
using Biergarten.Api.Features.Users.Notifications;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Biergarten.Api.Features.Emails.Notifications;

/// <summary>
///     Sends the confirmation email when the Users slice publishes
///     <see cref="UserRegisteredNotification" />.
/// </summary>
public class UserRegisteredNotificationHandler(
    IEmailDispatcher emailDispatcher,
    ILogger<UserRegisteredNotificationHandler> logger
) : INotificationHandler<UserRegisteredNotification>
{
    /// <remarks>
    ///     The handler logs a delivery failure and does not rethrow it. Thus, a mail server fault
    ///     does not fail the registration that already succeeded.
    /// </remarks>
    public async Task Handle(
        UserRegisteredNotification notification,
        CancellationToken cancellationToken
    )
    {
        try
        {
            await emailDispatcher.SendRegistrationEmailAsync(
                notification.FirstName,
                notification.Email,
                notification.ConfirmationToken
            );
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to send registration confirmation email to user {UserId}",
                notification.UserId
            );
        }
    }
}
