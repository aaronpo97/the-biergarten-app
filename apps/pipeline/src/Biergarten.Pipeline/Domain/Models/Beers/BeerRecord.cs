namespace Biergarten.Pipeline.Domain.Models.Beers;

/// <summary>A fully generated beer ready for export, combining its brewery, style, generated content, and provenance.</summary>
/// <param name="BreweryId">Identifier of the exported <c>Generated.Brewery</c> row the beer belongs to.</param>
/// <param name="Style">The reference style the beer was generated for; exported by name to resolve the style row.</param>
/// <param name="GenerationRequestId">Identifier of the request that generated the record.</param>
public sealed record BeerRecord(
    int BreweryId,
    BeerStyle Style,
    GeneratedBeer Beer,
    Guid GenerationRequestId
);
