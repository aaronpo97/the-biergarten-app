namespace Biergarten.Pipeline.Domain.Models.Breweries;

/// <summary>A fully generated brewery ready for export, combining its address, generated content, owner, and provenance.</summary>
/// <param name="PostedByUserAccountId">Account of the exported user who owns the brewery.</param>
/// <param name="GenerationRequestId">Identifier of the request that generated the record.</param>
public sealed record BreweryRecord(
    BreweryAddress Address,
    GeneratedBrewery Brewery,
    Guid PostedByUserAccountId,
    Guid GenerationRequestId
);
