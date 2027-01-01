using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>Creates the identifiers, password hash and avatar of a generated user.</summary>
public interface IUserAccountProvisioner
{
    /// <summary>
    ///     Generates the identifiers and secrets of an account and uploads an avatar image.
    /// </summary>
    Task<ProvisionedUserAccount> ProvisionAsync(CancellationToken cancellationToken = default);
}
