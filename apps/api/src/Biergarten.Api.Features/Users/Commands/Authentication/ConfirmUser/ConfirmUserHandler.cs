using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Users.Dtos;
using Biergarten.Api.Features.Users.Identity;
using Biergarten.Api.Features.Users.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Biergarten.Api.Features.Users.Commands.Authentication.ConfirmUser;

/// <summary>Handles <see cref="ConfirmUserCommand" />.</summary>
public class ConfirmUserHandler(
    UserManager<ApplicationUser> userManager,
    IUserEmailStore<ApplicationUser> emailStore,
    ITokenService tokenService
) : IRequestHandler<ConfirmUserCommand, ConfirmationPayload>
{
    /// <exception cref="UnauthorizedException">
    ///     Thrown when the confirmation token is invalid or expired, or when its user account does
    ///     not exist.
    /// </exception>
    public async Task<ConfirmationPayload> Handle(
        ConfirmUserCommand request,
        CancellationToken cancellationToken
    )
    {
        ValidatedToken validatedToken = await tokenService.ValidateConfirmationTokenAsync(
            request.Token
        );

        ApplicationUser? user = await userManager.FindByIdAsync(validatedToken.UserId.ToString());
        if (user == null)
            throw new UnauthorizedException("User account not found");

        await emailStore.SetEmailConfirmedAsync(user, true, cancellationToken);
        await userManager.UpdateAsync(user);

        return new ConfirmationPayload(user.Id, DateTime.UtcNow);
    }
}
