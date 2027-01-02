using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Orchestration.Strategies;

/// <summary>Selects the persona of each generated user.</summary>
public interface IUserPersonaStrategy
{
    /// <summary>Selects the persona of one user.</summary>
    /// <param name="personas">The personas to choose from. Must not be empty.</param>
    /// <returns>One of <paramref name="personas" />.</returns>
    /// <exception cref="ArgumentException">
    ///     Thrown when <paramref name="personas" /> is empty.
    /// </exception>
    UserPersona Select(IReadOnlyList<UserPersona> personas);
}
