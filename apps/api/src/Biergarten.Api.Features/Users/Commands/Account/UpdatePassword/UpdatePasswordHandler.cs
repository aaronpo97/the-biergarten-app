using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Users.Dtos;
using Biergarten.Api.Features.Users.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Biergarten.Api.Features.Users.Commands.Account.UpdatePassword;

/// <summary>
///     Handles <see cref="UpdatePasswordCommand" /> with
///     <see cref="UserManager{TUser}.ChangePasswordAsync" />.
/// </summary>
/// <remarks>
///     That method checks the current password before it saves the hash of the new one.
/// </remarks>
public class UpdatePasswordHandler(UserManager<ApplicationUser> userManager)
    : IRequestHandler<UpdatePasswordCommand, UpdatePasswordPayload>
{
    /// <exception cref="NotFoundException">Thrown when the account does not exist.</exception>
    /// <exception cref="UnauthorizedException">
    ///     Thrown when the current password is incorrect.
    /// </exception>
    /// <exception cref="ConflictException">
    ///     Thrown when the update fails for a different reason.
    /// </exception>
    public async Task<UpdatePasswordPayload> Handle(
        UpdatePasswordCommand request,
        CancellationToken cancellationToken
    )
    {
        ApplicationUser user =
            await userManager.FindByIdAsync(request.UserAccountId.ToString())
            ?? throw new NotFoundException("User account not found");

        IdentityResult result = await userManager.ChangePasswordAsync(
            user,
            request.CurrentPassword,
            request.NewPassword
        );
        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code == "PasswordMismatch"))
                throw new UnauthorizedException("Current password is incorrect");
            throw new ConflictException(
                string.Join("; ", result.Errors.Select(e => e.Description))
            );
        }

        return new UpdatePasswordPayload(user.Id, DateTime.UtcNow);
    }
}
