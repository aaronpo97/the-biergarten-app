namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Defines persistence operations for per-user brewery ratings.
/// </summary>
public interface IBreweryRatingRepository
{
    /// <summary>
    ///     Records a user's rating for a brewery post, closing out any previous active rating from
    ///     the same user without deleting it. One SQL batch checks that the brewery exists.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the brewery post cannot be found.
    /// </exception>
    Task UpsertAsync(
        Guid breweryPostId,
        Guid userId,
        int rating,
        CancellationToken cancellationToken = default
    );
}
