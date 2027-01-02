namespace Biergarten.Pipeline.Orchestration.Strategies;

/// <summary>Selects each founding year at random, with equal probability for each year.</summary>
public sealed class RandomFoundedYearStrategy : IFoundedYearStrategy
{
    /// <summary>The earliest year that the default range uses.</summary>
    public const short DefaultEarliestYear = 1960;

    /// <summary>The latest year that the default range uses.</summary>
    public const short DefaultLatestYear = 2020;

    private readonly Random _random;
    private readonly short _earliestYear;
    private readonly short _latestYear;

    /// <param name="random">The source of the years. If it has a seed, the result is repeatable.</param>
    /// <param name="earliestYear">The earliest year to select.</param>
    /// <param name="latestYear">The latest year to select. Must not be before the earliest year.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when <paramref name="latestYear" /> is before <paramref name="earliestYear" />.
    /// </exception>
    public RandomFoundedYearStrategy(
        Random random,
        short earliestYear = DefaultEarliestYear,
        short latestYear = DefaultLatestYear
    )
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(latestYear, earliestYear);
        _random = random;
        _earliestYear = earliestYear;
        _latestYear = latestYear;
    }

    /// <inheritdoc />
    public short Next() => (short)_random.Next(_earliestYear, _latestYear + 1);
}
