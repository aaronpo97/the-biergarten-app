namespace Biergarten.Api.Features.Beers.Repository;

/// <summary>
///     Defines persistence operations for per-user beer ratings.
/// </summary>
public interface IBeerRatingRepository
{
    /// <summary>Records a user's rating for a beer post.</summary>
    /// <remarks>
    ///     One SQL batch checks that the beer exists. The batch closes the previous active rating
    ///     of the user and keeps the row.
    /// </remarks>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the beer post or the user account cannot be found.
    /// </exception>
    Task UpsertAsync(
        Guid beerPostId,
        Guid userId,
        int rating,
        CancellationToken cancellationToken = default
    );

    /// <summary>Closes a user's active rating for a beer post and keeps the row.</summary>
    /// <remarks>
    ///     A user with no active rating on an existing beer is an expected condition, and nothing
    ///     changes.
    /// </remarks>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the beer post cannot be found.
    /// </exception>
    Task RemoveAsync(Guid beerPostId, Guid userId, CancellationToken cancellationToken = default);
}
