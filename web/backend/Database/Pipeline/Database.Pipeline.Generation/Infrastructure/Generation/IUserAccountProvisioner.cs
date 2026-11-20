using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.Generation;

public interface IUserAccountProvisioner
{
    Task<ProvisionedUserAccount> ProvisionAsync(CancellationToken cancellationToken = default);
}
