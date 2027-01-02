using Biergarten.Pipeline.Domain.Models.Beers;

namespace Biergarten.Pipeline.Orchestration.Strategies;

/// <summary>Selects different styles at random with equal probability.</summary>
/// <param name="random">The source of the picks. If it has a seed, the result is repeatable.</param>
public sealed class RandomBeerStyleStrategy(Random random) : IBeerStyleStrategy
{
    /// <inheritdoc />
    public IReadOnlyList<BeerStyle> SelectStyles(IReadOnlyList<BeerStyle> styles, int count)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);
        if (styles.Count < count)
            throw new InvalidOperationException(
                $"Cannot select {count} distinct beer styles: only {styles.Count} are available."
            );

        return RandomSample.WithoutReplacement(styles, count, random);
    }
}
