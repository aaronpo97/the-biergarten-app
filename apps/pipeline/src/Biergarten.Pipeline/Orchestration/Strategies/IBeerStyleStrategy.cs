using Biergarten.Pipeline.Domain.Models.Beers;

namespace Biergarten.Pipeline.Orchestration.Strategies;

/// <summary>Selects the styles of the beers of a brewery.</summary>
public interface IBeerStyleStrategy
{
    /// <summary>Selects different styles for one brewery.</summary>
    /// <returns>The styles in the order of their selection.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when <paramref name="count" /> is less than one.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when <paramref name="styles" /> has fewer than <paramref name="count" /> entries.
    /// </exception>
    IReadOnlyList<BeerStyle> SelectStyles(IReadOnlyList<BeerStyle> styles, int count);
}
