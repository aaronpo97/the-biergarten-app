using Biergarten.Pipeline.Domain.Models.Beers;

namespace Biergarten.Pipeline.Orchestration;

/// <summary>Chooses which reference beer styles a brewery's generated beers are made in.</summary>
public static class BeerSelectionStrategy
{
    /// <summary>Picks <paramref name="count" /> distinct styles uniformly at random, so one brewery never gets the same style twice.</summary>
    /// <returns>The chosen styles, in pick order. Pass a seeded <paramref name="random" /> for a repeatable result.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count" /> is less than one.</exception>
    /// <exception cref="InvalidOperationException"><paramref name="styles" /> has fewer than <paramref name="count" /> entries.</exception>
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
