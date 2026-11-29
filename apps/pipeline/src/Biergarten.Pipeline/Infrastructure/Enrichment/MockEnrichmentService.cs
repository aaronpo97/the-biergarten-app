using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>Returns a fixed, generic brewing-culture blurb for each of a city's sources, for use without network access.</summary>
public sealed class MockEnrichmentService : IEnrichmentService
{
    /// <inheritdoc />
    public Task<IReadOnlyList<SourceExtract>> GetLocationContextAsync(
        City city,
        CancellationToken cancellationToken = default
    )
    {
        if (city.Sources.Count == 0)
            throw new EnrichmentException(city.CityName, null, "the city has no sources");
        return Task.FromResult<IReadOnlyList<SourceExtract>>([
            .. city.Sources.Select(source => new SourceExtract(
                source,
                $"{city.CityName} has a long-standing brewing culture shaped by its position in "
                    + $"{city.Country}, with local water chemistry and regional grain varieties "
                    + "influencing the styles brewed there."
            )),
        ]);
    }
}
