namespace Biergarten.Api.Features.Beers.Repository;

/// <summary>
///     Defines persistence operations for beer comments.
/// </summary>
public interface IBeerCommentRepository
{
    /// <summary>
    ///     Stores a user's comment on a beer post and returns the new comment.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the beer post or the user account cannot be found.
    /// </exception>
    Task<BeerComment> CreateAsync(
        Guid beerPostId,
        Guid userId,
        string comment,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Returns one page of the comments on a beer post, newest first.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the beer post cannot be found.
    /// </exception>
    Task<IEnumerable<BeerComment>> GetByBeerAsync(
        Guid beerPostId,
        int limit,
        int offset,
        CancellationToken cancellationToken = default
    );
}
