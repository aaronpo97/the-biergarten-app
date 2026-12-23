using Biergarten.Api.Domain.Entities;

namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Defines the reads of brewery posts that have coordinates.
/// </summary>
public interface IBreweryLocationRepository
{
    /// <summary>
    ///     Gets brewery posts within <paramref name="rangeInMetres" /> of
    ///     <paramref name="coords" />, nearest first.
    /// </summary>
    Task<IEnumerable<BreweryPost>> GetAllLocationsWithinRange(
        CoordinateData coords,
        double rangeInMetres,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Gets brewery posts that have coordinates.
    /// </summary>
    Task<IEnumerable<BreweryPost>> GetAllLocations(CancellationToken cancellationToken = default);
}
