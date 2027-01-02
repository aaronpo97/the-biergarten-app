namespace Biergarten.Pipeline.Domain.Models.Breweries;

/// <summary>A generated brewery that is ready for export.</summary>
/// <param name="PostedByUserAccountId">
///     The account ID of the exported user who owns the brewery.
/// </param>
/// <param name="GenerationRequestId">The ID of the request that generated the record.</param>
/// <param name="FoundedYear">The year the brewery was founded.</param>
/// <param name="BreweryType">The name of the brewery type.</param>
/// <param name="Website">The address of the brewery's website.</param>
public sealed record BreweryRecord(
    BreweryAddress Address,
    GeneratedBrewery Brewery,
    Guid PostedByUserAccountId,
    Guid GenerationRequestId,
    short FoundedYear,
    string BreweryType,
    string Website
);
