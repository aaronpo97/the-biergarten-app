using Biergarten.Api.Features.Emails.Services;
using Biergarten.Api.Features.Users.Notifications;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Biergarten.Api.Features.Emails.Notifications;

/// <summary>
///     Sends a new confirmation email when the Users slice publishes
///     <see cref="ConfirmationEmailResendRequestedNotification" />.
/// </summary>
public class ConfirmationEmailResendRequestedNotificationHandler(
    IEmailDispatcher emailDispatcher,
    ILogger<ConfirmationEmailResendRequestedNotificationHandler> logger
) : INotificationHandler<ConfirmationEmailResendRequestedNotification>
{
    /// <remarks>
    ///     The handler logs a delivery failure and does not rethrow it. Thus, a mail server fault
    ///     does not fail the request that already succeeded.
    /// </remarks>
    public async Task Handle(
        ConfirmationEmailResendRequestedNotification notification,
        CancellationToken cancellationToken
    )
    {
        try
        {
            await emailDispatcher.SendResendConfirmationEmailAsync(
                notification.FirstName,
                notification.Email,
                notification.ConfirmationToken
            );
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to send resend confirmation email to user {UserId}",
                notification.UserId
            );
        }
    }
}
