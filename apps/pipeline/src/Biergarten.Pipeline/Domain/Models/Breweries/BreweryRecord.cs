namespace Biergarten.Pipeline.Domain.Models.Breweries;

/// <summary>A generated brewery that is ready for export.</summary>
/// <param name="PostedByUserAccountId">
///     The account ID of the exported user who owns the brewery.
/// </param>
/// <param name="GenerationRequestId">The ID of the request that generated the record.</param>
public sealed record BreweryRecord(
    BreweryAddress Address,
    GeneratedBrewery Brewery,
    Guid PostedByUserAccountId,
    Guid GenerationRequestId
);
