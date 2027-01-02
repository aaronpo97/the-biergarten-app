using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Orchestration.Strategies;

/// <summary>Selects each persona at random with equal probability.</summary>
/// <param name="random">The source of the picks. If it has a seed, the result is repeatable.</param>
public sealed class RandomUserPersonaStrategy(Random random) : IUserPersonaStrategy
{
    /// <inheritdoc />
    public UserPersona Select(IReadOnlyList<UserPersona> personas)
    {
        if (personas.Count == 0)
            throw new ArgumentException(
                "Cannot select a user persona: the persona list is empty.",
                nameof(personas)
            );

        return personas[random.Next(personas.Count)];
    }
}
