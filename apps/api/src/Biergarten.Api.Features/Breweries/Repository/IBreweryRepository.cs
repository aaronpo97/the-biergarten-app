using Biergarten.Api.Domain.Entities;

namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Defines the read, ownership check and writes of one brewery post.
/// </summary>
public interface IBreweryRepository
{
    /// <summary>
    ///     Gets a brewery post and its location data by identifier.
    /// </summary>
    /// <param name="requestingUserId">
    ///     The user whose active rating the method puts in <see cref="BreweryPost.YourRating" />.
    /// </param>
    Task<BreweryPost?> GetByIdAsync(
        Guid id,
        Guid? requestingUserId = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>Saves a brewery post and its location with optimistic concurrency.</summary>
    /// <remarks>
    ///     One SQL batch checks the city and the row version. The caller checks authorization
    ///     first.
    /// </remarks>
    /// <param name="brewery">
    ///     The new values, with the key and the row version that the caller read.
    /// </param>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the brewery post, the brewery type or the city does not exist.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ConflictException">
    ///     Thrown when the supplied row version is no longer current.
    /// </exception>
    Task<BreweryPost> UpdateAsync(
        BreweryPost brewery,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Gets the owner and the current row version of a brewery post, for an authorization
    ///     check.
    /// </summary>
    /// <returns>The ownership, or <see langword="null" /> when the post does not exist.</returns>
    Task<BreweryPostOwnership?> GetOwnershipAsync(
        Guid id,
        CancellationToken cancellationToken = default
    );

    /// <summary>Deletes a brewery post if its row version is equal to the supplied one.</summary>
    /// <remarks>
    ///     <c>ON DELETE CASCADE</c> removes its location, photo links, ratings, comments and likes.
    /// </remarks>
    /// <param name="rowVersion">The row version that the authorization check read.</param>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the brewery post cannot be found.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ConflictException">
    ///     Thrown when the supplied row version is no longer current, or if beer posts still
    ///     reference the brewery.
    /// </exception>
    Task DeleteAsync(Guid id, byte[] rowVersion, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Creates a brewery post and its required location.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.InvariantViolationException">
    ///     Thrown when <paramref name="brewery" /> has no location.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the posting user, the brewery type or the city does not exist.
    /// </exception>
    Task CreateAsync(BreweryPost brewery, CancellationToken cancellationToken = default);
}
