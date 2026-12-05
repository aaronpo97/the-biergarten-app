using Biergarten.Api.Domain.Entities;

namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Defines persistence operations for brewery posts.
/// </summary>
public interface IBreweryRepository
{
    /// <summary>
    ///     Gets a brewery post and its location data by identifier.
    /// </summary>
    /// <param name="requestingUserId">
    ///     When supplied, the returned post's <see cref="BreweryPost.YourRating" /> is populated
    ///     with this user's active rating, if any.
    /// </param>
    Task<BreweryPost?> GetByIdAsync(
        Guid id,
        Guid? requestingUserId = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Gets the total number of brewery posts.
    /// </summary>
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets brewery posts ordered by creation time descending (most recent first), with
    ///     optional paging.
    /// </summary>
    /// <param name="limit">
    ///     Limits returned posts; <see langword="null" /> applies no limit.
    /// </param>
    /// <param name="offset">
    ///     Skips returned posts; <see langword="null" /> skips none.
    /// </param>
    Task<IEnumerable<BreweryPost>> GetAllAsync(
        int? limit,
        int? offset,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Gets located brewery posts within a radius, ordered by distance.
    /// </summary>
    /// <param name="coords">
    ///     Sets the point from which distance is measured.
    /// </param>
    /// <param name="rangeInMetres">
    ///     Sets the maximum search distance in metres.
    /// </param>
    Task<IEnumerable<BreweryPost>> GetAllLocationsWithinRange(
        CoordinateData coords,
        double rangeInMetres,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Gets brewery posts with location data.
    /// </summary>
    Task<IEnumerable<BreweryPost>> GetAllLocations(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Saves a brewery post and its location using optimistic concurrency, in one SQL batch
    ///     that checks the city and the row version. The caller checks authorization first.
    /// </summary>
    /// <param name="brewery">The new values, with the key and the row version that the caller read.</param>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the brewery post or its requested city cannot be found.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ConflictException">
    ///     Thrown if the supplied row version is no longer current.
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

    /// <summary>
    ///     Deletes a brewery post with its ratings, comments and likes, in one SQL batch, if its
    ///     row version is still the one supplied. Its location and photo links go with it
    ///     through <c>ON DELETE CASCADE</c>.
    /// </summary>
    /// <param name="id">Identifies the brewery post.</param>
    /// <param name="rowVersion">The row version that the authorization check read.</param>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the brewery post cannot be found.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ConflictException">
    ///     Thrown if the supplied row version is no longer current, or if beer posts still
    ///     reference the brewery.
    /// </exception>
    Task DeleteAsync(Guid id, byte[] rowVersion, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Creates a brewery post and its required location.
    /// </summary>
    /// <exception cref="ArgumentException">
    ///     Thrown if <paramref name="brewery" /> has no location.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the posting user or location city cannot be found.
    /// </exception>
    Task CreateAsync(BreweryPost brewery, CancellationToken cancellationToken = default);
}
