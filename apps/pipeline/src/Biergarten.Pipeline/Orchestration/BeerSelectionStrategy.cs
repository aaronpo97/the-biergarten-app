using Biergarten.Pipeline.Domain.Models.Beers;

namespace Biergarten.Pipeline.Orchestration;

/// <summary>Selects the styles of the beers of a brewery.</summary>
public static class BeerSelectionStrategy
{
    /// <summary>Selects different styles at random with equal probability.</summary>
    /// <returns>
    ///     The styles in the order of their selection. If <paramref name="random" /> has a seed,
    ///     the result is repeatable.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when <paramref name="count" /> is less than one.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when <paramref name="styles" /> has fewer than <paramref name="count" /> entries.
    /// </exception>
    public static IReadOnlyList<BeerStyle> SelectStyles(
        IReadOnlyList<BeerStyle> styles,
        int count,
        Random random
    )
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);
        if (styles.Count < count)
            throw new InvalidOperationException(
                $"Cannot select {count} distinct beer styles: only {styles.Count} are available."
            );

        List<BeerStyle> pool = [.. styles];
        List<BeerStyle> selected = new(count);
        for (int index = 0; index < count; index++)
        {
            int pick = random.Next(pool.Count);
            selected.Add(pool[pick]);
            pool.RemoveAt(pick);
        }

        return selected;
    }
}
