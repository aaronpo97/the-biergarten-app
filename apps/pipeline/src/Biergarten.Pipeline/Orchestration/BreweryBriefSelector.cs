using Biergarten.Pipeline.Domain.Models.Breweries;

namespace Biergarten.Pipeline.Orchestration;

/// <summary>
///     Chooses the <see cref="BreweryBrief" /> of each brewery in a run. Each list is shuffled, and
///     every entry is used once before any entry repeats.
/// </summary>
/// <remarks>
///     Each brewery is a separate model request, so the model cannot avoid text that it wrote for
///     another brewery.
/// </remarks>
/// <param name="random">Source of the shuffles. Pass a seeded instance for a repeatable result.</param>
public sealed class BreweryBriefSelector(Random random)
{
    // Entries must suit any city: they name no climate, coast, or landmark.
    /// <summary>Every opening subject that a brief can use.</summary>
    public static IReadOnlyList<string> Openings { get; } =
    [
        "a sound from the street early in the morning",
        "a smell from a neighbouring kitchen or workshop",
        "the air in the first hour after the weather changes",
        "the sound of the neighbourhood late at night",
        "the feel of the air when the brewery door opens at dawn",
        "the sound of the busiest day of the week",
        "a smell that marks the start of one season",
        "how the pavement feels underfoot in one season",
        "a quiet hour in the middle of the day",
        "the sound of local transport nearby",
        "the smell of the street at the end of the working day",
        "how the weather changes the sound of the street",
    ];

    /// <summary>Every building detail that a brief can use.</summary>
    public static IReadOnlyList<string> BuildingDetails { get; } =
    [
        "an uneven or worn floor",
        "a staircase",
        "the roof or a place where it once leaked",
        "a doorway or threshold",
        "a load-bearing column or beam",
        "a patched or rebuilt section of wall",
        "old painted lettering or a former tenant's sign",
        "a floor drain or gutter",
        "a courtyard or yard",
        "old tiles",
        "a gate, railing, or hinge",
        "an alteration made by a former tenant",
    ];

    /// <summary>Every ending place that a brief can use.</summary>
    public static IReadOnlyList<string> EndingPlaces { get; } =
    [
        "the table nearest the brewing equipment",
        "the front step",
        "the end of the bar",
        "a long shared table",
        "the side door",
        "a corner of the yard",
        "the bottom of the stairs",
        "a shelf near the entrance",
        "the street corner nearest the brewery",
        "the cellar door",
        "a wall beside the taps",
        "a nearby public square, market, or street",
    ];

    /// <summary>Every brewing method that a brief can use.</summary>
    public static IReadOnlyList<string> BrewingMethods { get; } =
    [
        "a decoction mash",
        "a cereal mash with an unmalted grain",
        "a change to the minerals in the brewing water",
        "kettle souring",
        "first wort hopping",
        "whirlpool hopping",
        "dry hopping during active fermentation",
        "open fermentation",
        "mixed-culture fermentation",
        "barrel ageing",
        "kräusening for natural carbonation",
        "a long boil that concentrates the wort",
    ];

    private readonly ShuffledDeck _openings = new(Openings, random);
    private readonly ShuffledDeck _buildingDetails = new(BuildingDetails, random);
    private readonly ShuffledDeck _endingPlaces = new(EndingPlaces, random);
    private readonly ShuffledDeck _brewingMethods = new(BrewingMethods, random);

    /// <summary>Returns the brief for the next brewery.</summary>
    public BreweryBrief Next() =>
        new(
            _openings.Draw(),
            _buildingDetails.Draw(),
            _endingPlaces.Draw(),
            _brewingMethods.Draw()
        );

    private sealed class ShuffledDeck(IReadOnlyList<string> entries, Random random)
    {
        private readonly string[] _order = [.. entries];
        private int _next = entries.Count;

        public string Draw()
        {
            if (_next == _order.Length)
            {
                random.Shuffle(_order);
                _next = 0;
            }

            return _order[_next++];
        }
    }
}
