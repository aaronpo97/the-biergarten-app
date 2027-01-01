namespace Biergarten.Api.Features.Users.Identity;

/// <summary>
///     The user type of <see cref="Microsoft.AspNetCore.Identity.UserManager{TUser}" />.
/// </summary>
/// <remarks>
///     This class is a plain object and not an <c>IdentityUser&lt;TKey&gt;</c>, because
///     <see cref="DapperUserStore" /> reads and writes it without EF Core.
/// </remarks>
public sealed class ApplicationUser
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? NormalizedUserName { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? NormalizedEmail { get; set; }
    public bool EmailConfirmed { get; set; }

    /// <summary>Gets or sets the current Argon2 hash.</summary>
    /// <remarks>The value <see langword="null" /> means that the account has no password.</remarks>
    public string? PasswordHash { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }

    /// <summary>
    ///     Gets or sets the row version of <c>Auth.UserAccount</c> at the time of the read.
    /// </summary>
    /// <remarks>
    ///     An update or a delete fails with <c>ConflictException</c> if the row changed after the
    ///     read.
    /// </remarks>
    public byte[] RowVersion { get; set; } = [];
}
