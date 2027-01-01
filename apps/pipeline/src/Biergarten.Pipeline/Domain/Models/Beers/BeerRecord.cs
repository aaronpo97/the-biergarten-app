namespace Biergarten.Pipeline.Domain.Models.Beers;

/// <summary>A generated beer that is ready for export.</summary>
/// <param name="BreweryId">The ID of the exported <c>Generated.Brewery</c> row of the beer.</param>
/// <param name="Style">The style of the beer. The export finds the style row by name.</param>
/// <param name="GenerationRequestId">The ID of the request that generated the record.</param>
public sealed record BeerRecord(
    int BreweryId,
    BeerStyle Style,
    GeneratedBeer Beer,
    Guid GenerationRequestId
);
