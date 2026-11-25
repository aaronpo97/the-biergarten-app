using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>Provisions real account artifacts (identifiers, password hash, avatar) for a generated user.</summary>
public interface IUserAccountProvisioner
{
    /// <summary>Generates a new account's identifiers and secrets, uploading a generated avatar image.</summary>
    Task<ProvisionedUserAccount> ProvisionAsync(CancellationToken cancellationToken = default);
}
