namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Defines persistence operations for per-user brewery ratings.
/// </summary>
public interface IBreweryRatingRepository
{
    /// <summary>Records a user's rating for a brewery post.</summary>
    /// <remarks>
    ///     One SQL batch checks that the brewery exists. The batch closes the previous active
    ///     rating of the user and keeps the row.
    /// </remarks>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the brewery post cannot be found.
    /// </exception>
    Task UpsertAsync(
        Guid breweryPostId,
        Guid userId,
        int rating,
        CancellationToken cancellationToken = default
    );
}
