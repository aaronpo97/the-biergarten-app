using Biergarten.Api.Domain.Entities;

namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Defines the paged list reads of brewery posts.
/// </summary>
public interface IBreweryListRepository
{
    /// <summary>
    ///     Gets the total number of brewery posts.
    /// </summary>
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets brewery posts, newest first, then by identifier descending.
    /// </summary>
    /// <remarks>
    ///     <see cref="IFeaturedBreweryRepository.GetFeaturedAsync" /> falls back to the first post
    ///     in this order.
    /// </remarks>
    /// <param name="limit">The value <see langword="null" /> means no limit.</param>
    /// <param name="offset">The value <see langword="null" /> means zero.</param>
    Task<IEnumerable<BreweryPost>> GetAllAsync(
        int? limit,
        int? offset,
        CancellationToken cancellationToken = default
    );
}
