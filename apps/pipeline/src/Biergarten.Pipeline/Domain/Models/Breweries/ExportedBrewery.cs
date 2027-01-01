using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Domain.Models.Breweries;

/// <summary>An exported brewery.</summary>
/// <remarks>Later stages attach beers to it.</remarks>
/// <param name="BreweryId">The ID of the exported <c>Generated.Brewery</c> row.</param>
/// <param name="City">
///     The city of the brewery. The type does not contain the region context text, so the run does
///     not keep that text in memory.
/// </param>
public sealed record ExportedBrewery(int BreweryId, City City, GeneratedBrewery Brewery);
