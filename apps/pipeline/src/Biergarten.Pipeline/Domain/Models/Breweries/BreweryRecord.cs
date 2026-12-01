namespace Biergarten.Pipeline.Domain.Models.Breweries;

/// <summary>A fully generated brewery ready for export, combining its address, generated content, owner, and provenance.</summary>
/// <param name="PostedByUserAccountId">Account of the exported user who owns the brewery.</param>
public sealed record BreweryRecord(
    BreweryAddress Address,
    GeneratedBrewery Brewery,
    Guid PostedByUserAccountId,
    GenerationMetadata Metadata
);
