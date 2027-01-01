using Biergarten.Api.Features.Users.Identity;
using Biergarten.Api.Features.Users.Notifications;
using Biergarten.Api.Features.Users.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Biergarten.Api.Features.Users.Commands.Authentication.ResendConfirmationEmail;

/// <summary>Handles <see cref="ResendConfirmationEmailCommand" />.</summary>
/// <remarks>
///     The handler publishes <see cref="ConfirmationEmailResendRequestedNotification" />, so that
///     the Emails slice sends the email. If the user does not exist, the handler returns with no
///     error, so that a caller cannot find which accounts exist. If the account is already
///     confirmed, the handler sends no email.
/// </remarks>
public class ResendConfirmationEmailHandler(
    UserManager<ApplicationUser> userManager,
    ITokenService tokenService,
    IMediator mediator
) : IRequestHandler<ResendConfirmationEmailCommand>
{
    public async Task Handle(
        ResendConfirmationEmailCommand request,
        CancellationToken cancellationToken
    )
    {
        ApplicationUser? user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user == null)
            return;

        if (await userManager.IsEmailConfirmedAsync(user))
            return;

        string confirmationToken = tokenService.GenerateConfirmationToken(user.Id, user.UserName);
        await mediator.Publish(
            new ConfirmationEmailResendRequestedNotification(
                user.Id,
                user.FirstName,
                user.Email,
                confirmationToken
            ),
            cancellationToken
        );
    }
}
