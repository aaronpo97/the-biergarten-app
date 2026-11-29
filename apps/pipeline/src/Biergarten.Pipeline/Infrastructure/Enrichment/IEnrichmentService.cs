using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>Produces the text of a city's cited sources, used as LLM context when generating content.</summary>
public interface IEnrichmentService
{
    /// <returns>One extract per entry in <see cref="City.Sources" />, in the same order.</returns>
    /// <exception cref="EnrichmentException">Thrown when the city has no sources or a source cannot be read.</exception>
    Task<IReadOnlyList<SourceExtract>> GetLocationContextAsync(
        City city,
        CancellationToken cancellationToken = default
    );
}
