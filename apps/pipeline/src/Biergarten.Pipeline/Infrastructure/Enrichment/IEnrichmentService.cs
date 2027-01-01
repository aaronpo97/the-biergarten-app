using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>
///     Gets the text of the cited sources of a city, which is the context for the model.
/// </summary>
public interface IEnrichmentService
{
    /// <returns>
    ///     One extract for each entry in <see cref="City.Sources" />, in the same order.
    /// </returns>
    /// <exception cref="EnrichmentException">
    ///     Thrown when the city has no sources, or when the service cannot read a source.
    /// </exception>
    Task<IReadOnlyList<SourceExtract>> GetLocationContextAsync(
        City city,
        CancellationToken cancellationToken = default
    );
}
