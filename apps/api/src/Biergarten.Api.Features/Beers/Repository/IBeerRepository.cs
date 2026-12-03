using Biergarten.Api.Domain.Entities;

namespace Biergarten.Api.Features.Beers.Repository;

/// <summary>
///     Defines persistence operations for beer posts.
/// </summary>
public interface IBeerRepository
{
    /// <summary>
    ///     Gets a beer post with its poster, brewery and style by identifier.
    /// </summary>
    /// <returns>The post, or <see langword="null" /> when it does not exist.</returns>
    Task<BeerPost?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets one page of the beer posts of all breweries, newest first.
    /// </summary>
    /// <param name="limit">The maximum number of posts to return.</param>
    /// <param name="offset">The number of posts to skip.</param>
    Task<IEnumerable<BeerPost>> GetAllAsync(
        int limit,
        int offset,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Gets one page of the beer posts of one brewery, newest first.
    /// </summary>
    /// <param name="breweryPostId">Identifies the brewery.</param>
    /// <param name="limit">The maximum number of posts to return.</param>
    /// <param name="offset">The number of posts to skip.</param>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the brewery does not exist.
    /// </exception>
    Task<IEnumerable<BeerPost>> GetByBreweryAsync(
        Guid breweryPostId,
        int limit,
        int offset,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Creates a beer post.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the posting user, the brewery or the beer style cannot be found.
    /// </exception>
    Task CreateAsync(BeerPost beer, CancellationToken cancellationToken = default);
}
