using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Users.Dtos;
using Biergarten.Api.Features.Users.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Biergarten.Api.Features.Users.Commands.Account.UpdateUsername;

/// <summary>
///     Handles <see cref="UpdateUsernameCommand" /> with <see cref="UserManager{TUser}" />.
/// </summary>
public class UpdateUsernameHandler(UserManager<ApplicationUser> userManager)
    : IRequestHandler<UpdateUsernameCommand, UpdateUsernamePayload>
{
    /// <exception cref="NotFoundException">Thrown when the account does not exist.</exception>
    /// <exception cref="ConflictException">
    ///     Thrown when a different account uses the username.
    /// </exception>
    public async Task<UpdateUsernamePayload> Handle(
        UpdateUsernameCommand request,
        CancellationToken cancellationToken
    )
    {
        ApplicationUser user =
            await userManager.FindByIdAsync(request.UserAccountId.ToString())
            ?? throw new NotFoundException("User account not found");

        IdentityResult result = await userManager.SetUserNameAsync(user, request.NewUsername);
        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code == "DuplicateUserName"))
                throw new ConflictException("Username already exists");
            throw new ConflictException(
                string.Join("; ", result.Errors.Select(e => e.Description))
            );
        }

        return new UpdateUsernamePayload(user.Id, user.UserName);
    }
}
