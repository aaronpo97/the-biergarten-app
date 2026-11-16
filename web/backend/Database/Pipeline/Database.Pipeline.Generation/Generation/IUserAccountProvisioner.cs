using Biergarten.Pipeline.Models.Users;

namespace Biergarten.Pipeline.Generation;

public interface IUserAccountProvisioner
{
    Task<ProvisionedUserAccount> ProvisionAsync(CancellationToken cancellationToken = default);
}
