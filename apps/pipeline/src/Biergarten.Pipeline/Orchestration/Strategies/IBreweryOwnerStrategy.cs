using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Orchestration.Strategies;

/// <summary>
///     Selects the user who owns each generated brewery and posts it in the application.
/// </summary>
public interface IBreweryOwnerStrategy
{
    /// <summary>Selects the owner of one brewery.</summary>
    /// <remarks>One user can own more than one brewery.</remarks>
    /// <param name="users">
    ///     The users that this run exported, in export order. Must not be empty.
    /// </param>
    /// <param name="breweryIndex">
    ///     The number of breweries that this run exported before this brewery.
    /// </param>
    /// <returns>One of <paramref name="users" />.</returns>
    /// <exception cref="ArgumentException">
    ///     Thrown when <paramref name="users" /> is empty.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when <paramref name="breweryIndex" /> is negative.
    /// </exception>
    UserRecord SelectOwner(IReadOnlyList<UserRecord> users, int breweryIndex);
}
