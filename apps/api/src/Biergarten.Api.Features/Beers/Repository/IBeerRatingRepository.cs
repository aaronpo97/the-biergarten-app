namespace Biergarten.Api.Features.Beers.Repository;

/// <summary>
///     Defines persistence operations for per-user beer ratings.
/// </summary>
public interface IBeerRatingRepository
{
    /// <summary>
    ///     Records a user's rating for a beer post, closing out any previous active rating from
    ///     the same user without deleting it. One SQL batch checks that the beer exists.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the beer post or the user account cannot be found.
    /// </exception>
    Task UpsertAsync(
        Guid beerPostId,
        Guid userId,
        int rating,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Closes out a user's active rating for a beer post without deleting it. A user with no
    ///     active rating on an existing beer is an expected condition, and nothing changes.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the beer post cannot be found.
    /// </exception>
    Task RemoveAsync(Guid beerPostId, Guid userId, CancellationToken cancellationToken = default);
}
