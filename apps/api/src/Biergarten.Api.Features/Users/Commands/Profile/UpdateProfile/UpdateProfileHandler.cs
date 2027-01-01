using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Users.Dtos;
using Biergarten.Api.Features.Users.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Biergarten.Api.Features.Users.Commands.Profile.UpdateProfile;

/// <summary>
///     Handles <see cref="UpdateProfileCommand" /> with
///     <see cref="UserManager{TUser}.UpdateAsync" />.
/// </summary>
/// <remarks>
///     The Identity store interfaces have no methods for names and dates of birth, so the handler
///     changes the <see cref="ApplicationUser" /> directly.
/// </remarks>
public class UpdateProfileHandler(UserManager<ApplicationUser> userManager)
    : IRequestHandler<UpdateProfileCommand, UpdateProfilePayload>
{
    /// <exception cref="NotFoundException">Thrown when the account does not exist.</exception>
    /// <exception cref="ConflictException">
    ///     Thrown when the update fails for a different reason.
    /// </exception>
    public async Task<UpdateProfilePayload> Handle(
        UpdateProfileCommand request,
        CancellationToken cancellationToken
    )
    {
        ApplicationUser user =
            await userManager.FindByIdAsync(request.UserAccountId.ToString())
            ?? throw new NotFoundException("User account not found");

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.DateOfBirth = request.DateOfBirth;

        IdentityResult result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new ConflictException(
                string.Join("; ", result.Errors.Select(e => e.Description))
            );

        return new UpdateProfilePayload(user.Id, user.FirstName, user.LastName, user.DateOfBirth);
    }
}
