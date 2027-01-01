using Biergarten.Security;
using Microsoft.AspNetCore.Identity;

namespace Biergarten.Api.Features.Users.Identity;

/// <summary>
///     Lets ASP.NET Core Identity use <see cref="IPasswordInfrastructure" /> to hash passwords.
/// </summary>
public sealed class Argon2PasswordHasher(IPasswordInfrastructure passwordInfrastructure)
    : IPasswordHasher<ApplicationUser>
{
    /// <inheritdoc />
    public string HashPassword(ApplicationUser user, string password) =>
        passwordInfrastructure.Hash(password);

    /// <inheritdoc />
    /// <remarks>
    ///     This method does not return
    ///     <see cref="PasswordVerificationResult.SuccessRehashNeeded" />, so
    ///     <see cref="UserManager{TUser}" /> does not hash a password again.
    ///     <see cref="IPasswordInfrastructure" /> sets the Argon2 parameters.
    /// </remarks>
    public PasswordVerificationResult VerifyHashedPassword(
        ApplicationUser user,
        string hashedPassword,
        string providedPassword
    ) =>
        passwordInfrastructure.Verify(providedPassword, hashedPassword)
            ? PasswordVerificationResult.Success
            : PasswordVerificationResult.Failed;
}
