using Biergarten.Api.Domain.Entities;

namespace Biergarten.Api.Features.Users.Identity;

/// <summary>Converts a <see cref="UserAccount" /> into an <see cref="ApplicationUser" />.</summary>
/// <remarks>
///     The conversion is in this slice, so that the domain layer does not depend on ASP.NET Core
///     Identity.
/// </remarks>
public static class UserAccountExtensions
{
    public static ApplicationUser ToApplicationUser(this UserAccount userAccount) =>
        new()
        {
            Id = userAccount.UserAccountId,
            UserName = userAccount.Username,
            Email = userAccount.Email,
            FirstName = userAccount.FirstName,
            LastName = userAccount.LastName,
            DateOfBirth = userAccount.DateOfBirth,
        };
}
