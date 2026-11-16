using Biergarten.Pipeline.Models.Cities;

namespace Biergarten.Pipeline.Enrichment;

public interface IEnrichmentService
{
    Task<string> GetLocationContextAsync(City city, CancellationToken cancellationToken = default);
}
