namespace Biergarten.Pipeline.Domain.Models.Breweries;

/// <summary>A fully generated brewery ready for export, combining its address, generated content, and provenance.</summary>
public sealed record BreweryRecord(
    BreweryAddress Address,
    GeneratedBrewery Brewery,
    GenerationMetadata Metadata
);
