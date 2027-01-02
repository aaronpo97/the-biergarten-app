namespace Biergarten.Pipeline.Orchestration.Strategies;

/// <summary>Selects entries at random.</summary>
internal static class RandomSample
{
    /// <summary>Selects different entries with equal probability.</summary>
    /// <returns>
    ///     The entries in the order of their selection. If <paramref name="random" /> has a seed,
    ///     the result is repeatable.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when <paramref name="count" /> is negative.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when <paramref name="items" /> has fewer than <paramref name="count" /> entries.
    /// </exception>
    public static IReadOnlyList<T> WithoutReplacement<T>(
        IReadOnlyList<T> items,
        int count,
        Random random
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        if (items.Count < count)
            throw new InvalidOperationException(
                $"Cannot select {count} different entries: only {items.Count} are available."
            );

        List<T> pool = [.. items];
        List<T> selected = new(count);
        for (int index = 0; index < count; index++)
        {
            int pick = random.Next(pool.Count);
            selected.Add(pool[pick]);
            pool.RemoveAt(pick);
        }

        return selected;
    }
}
