namespace Biergarten.Api.Features.Beers.Repository;

/// <summary>
///     Defines persistence operations for per-user beer likes.
/// </summary>
public interface IBeerLikeRepository
{
    /// <summary>Records a user's like of a beer post.</summary>
    /// <remarks>
    ///     One SQL batch checks that the beer exists. A user who already likes the post is an
    ///     expected condition, and the active like stays as it is.
    /// </remarks>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the beer post or the user account cannot be found.
    /// </exception>
    Task LikeAsync(Guid beerPostId, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Closes a user's active like of a beer post and keeps the row.</summary>
    /// <remarks>
    ///     A user with no active like on an existing beer is an expected condition, and the likes
    ///     stay as they are.
    /// </remarks>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the beer post cannot be found.
    /// </exception>
    Task UnlikeAsync(Guid beerPostId, Guid userId, CancellationToken cancellationToken = default);
}
