using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>Returns a fixed, generic brewing-culture blurb for every city, for use without network access.</summary>
public sealed class MockEnrichmentService : IEnrichmentService
{
    /// <inheritdoc />
    public Task<string> GetLocationContextAsync(
        City city,
        CancellationToken cancellationToken = default
    ) =>
        Task.FromResult(
            $"{city.CityName} has a long-standing brewing culture shaped by its position in "
                + $"{city.Country}, with local water chemistry and regional grain varieties "
                + "influencing the styles brewed there."
        );
}
