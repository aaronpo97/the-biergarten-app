using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Orchestration.Strategies;

/// <summary>
///     Gives each brewery to the next user in export order, and starts again after the last user.
/// </summary>
public sealed class RoundRobinBreweryOwnerStrategy : IBreweryOwnerStrategy
{
    /// <inheritdoc />
    public UserRecord SelectOwner(IReadOnlyList<UserRecord> users, int breweryIndex)
    {
        if (users.Count == 0)
            throw new ArgumentException(
                "Cannot select a brewery owner: the user list is empty.",
                nameof(users)
            );
        ArgumentOutOfRangeException.ThrowIfNegative(breweryIndex);

        return users[breweryIndex % users.Count];
    }
}
