using Biergarten.Api.Domain.Entities;

namespace Biergarten.Api.Features.Beers.Repository;

/// <summary>
///     Defines persistence operations for beer posts.
/// </summary>
/// <remarks>
///     Each post that a read returns carries its rating and like aggregates. A
///     <c>requestingUserId</c> adds that user's own rating and like; with <see langword="null" />,
///     both are null.
/// </remarks>
public interface IBeerRepository
{
    /// <summary>
    ///     Gets a beer post with its poster, brewery and style by identifier.
    /// </summary>
    /// <returns>The post, or <see langword="null" /> when it does not exist.</returns>
    Task<BeerPost?> GetByIdAsync(
        Guid id,
        Guid? requestingUserId = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Gets one page of the beer posts of all breweries, newest first.
    /// </summary>
    /// <param name="limit">The maximum number of posts to return.</param>
    /// <param name="offset">The number of posts to skip.</param>
    Task<IEnumerable<BeerPost>> GetAllAsync(
        int limit,
        int offset,
        Guid? requestingUserId = null,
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
        Guid? requestingUserId = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Creates a beer post.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the posting user, the brewery or the beer style cannot be found.
    /// </exception>
    Task CreateAsync(BeerPost beer, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Saves the name, description, ABV, IBU and style of a beer post with optimistic
    ///     concurrency, and returns the post as stored. One SQL batch checks the style and the row
    ///     version. The caller checks authorization first.
    /// </summary>
    /// <param name="beer">The new values, with the key and the row version that the caller read.</param>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the beer post or the beer style cannot be found.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ConflictException">
    ///     Thrown if the supplied row version is no longer current.
    /// </exception>
    Task<BeerPost> UpdateAsync(
        BeerPost beer,
        Guid? requestingUserId = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Gets the owner and the current row version of a beer post, for an authorization check.
    /// </summary>
    /// <returns>The ownership, or <see langword="null" /> when the post does not exist.</returns>
    Task<BeerPostOwnership?> GetOwnershipAsync(
        Guid id,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Deletes a beer post if its row version is still the one supplied. Its comments and
    ///     photo links go with it through <c>ON DELETE CASCADE</c>.
    /// </summary>
    /// <param name="id">Identifies the beer post.</param>
    /// <param name="rowVersion">The row version that the authorization check read.</param>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the beer post cannot be found.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ConflictException">
    ///     Thrown if the supplied row version is no longer current.
    /// </exception>
    Task DeleteAsync(Guid id, byte[] rowVersion, CancellationToken cancellationToken = default);
}
