using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Orchestration.Strategies;

/// <summary>Selects the cities of a run.</summary>
public interface ICitySamplingStrategy
{
    /// <summary>Selects different cities.</summary>
    /// <param name="cities">All the available cities.</param>
    /// <param name="count">
    ///     The number of cities to select. If <paramref name="cities" /> has fewer entries, the
    ///     strategy selects all of them.
    /// </param>
    /// <returns>The selected cities in the order of their selection.</returns>
    IReadOnlyList<City> Sample(IReadOnlyList<City> cities, int count);
}
