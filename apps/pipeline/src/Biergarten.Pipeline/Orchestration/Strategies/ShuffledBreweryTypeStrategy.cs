namespace Biergarten.Pipeline.Orchestration.Strategies;

/// <summary>
///     Uses each brewery type one time in a random order before it repeats a type, so the types
///     have equal counts.
/// </summary>
public sealed class ShuffledBreweryTypeStrategy : IBreweryTypeStrategy
{
    /// <summary>
    ///     Every brewery type that this strategy uses. The names match the rows of
    ///     <c>Brewery.BreweryType</c> in the application database.
    /// </summary>
    public static IReadOnlyList<string> BreweryTypes { get; } =
    ["Microbrewery", "Brewpub", "Large-scale", "Contract"];

    private readonly ShuffledDeck _deck;

    /// <param name="random">The source of the shuffles. If it has a seed, the result is repeatable.</param>
    public ShuffledBreweryTypeStrategy(Random random) => _deck = new(BreweryTypes, random);

    /// <inheritdoc />
    public string Next() => _deck.Draw();
}
