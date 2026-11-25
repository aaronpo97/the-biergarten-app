using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Domain.Models.Breweries;

/// <summary>A brewery that has been exported, kept so later stages (beers) can attach records to it.</summary>
/// <param name="BreweryId">Identifier of the exported <c>Generated.Brewery</c> row.</param>
/// <param name="City">The brewery's city. Holds the reference row only, so the region context text is not retained for the whole run.</param>
public sealed record ExportedBrewery(int BreweryId, City City, GeneratedBrewery Brewery);
