using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Infrastructure.Enrichment;

public interface IEnrichmentService
{
    Task<string> GetLocationContextAsync(City city, CancellationToken cancellationToken = default);
}
