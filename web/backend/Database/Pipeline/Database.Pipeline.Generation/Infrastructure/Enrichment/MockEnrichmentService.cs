using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Infrastructure.Enrichment;

public sealed class MockEnrichmentService : IEnrichmentService
{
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
