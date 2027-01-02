using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Orchestration.Strategies;

/// <summary>Selects different cities at random with equal probability.</summary>
/// <param name="random">The source of the picks. If it has a seed, the result is repeatable.</param>
public sealed class RandomCitySamplingStrategy(Random random) : ICitySamplingStrategy
{
    /// <inheritdoc />
    public IReadOnlyList<City> Sample(IReadOnlyList<City> cities, int count) =>
        RandomSample.WithoutReplacement(cities, Math.Min(count, cities.Count), random);
}
