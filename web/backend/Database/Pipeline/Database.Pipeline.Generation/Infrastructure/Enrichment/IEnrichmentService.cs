using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>Produces background text about a city's brewing culture, used as LLM context when generating content.</summary>
public interface IEnrichmentService
{
    /// <returns>Background text for the city, or an empty string if none could be found.</returns>
    Task<string> GetLocationContextAsync(City city, CancellationToken cancellationToken = default);
}
