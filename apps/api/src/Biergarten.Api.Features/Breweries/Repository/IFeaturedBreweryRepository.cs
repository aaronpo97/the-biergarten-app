using Biergarten.Api.Domain.Entities;

namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Defines the read of the featured brewery post.
/// </summary>
public interface IFeaturedBreweryRepository
{
    /// <summary>
    ///     Gets the brewery post featured at a UTC instant.
    /// </summary>
    /// <remarks>
    ///     Falls back to the newest brewery (issue #587) when no window covers the instant or
    ///     its brewery was deleted.
    /// </remarks>
    /// <param name="requestingUserId">
    ///     When supplied, sets <see cref="BreweryPost.YourRating" /> to this user's rating.
    /// </param>
    /// <returns>The post, or <see langword="null" /> when no brewery posts exist.</returns>
    /// <exception cref="ArgumentException">
    ///     Thrown if <paramref name="instantUtc" /> is not a UTC value.
    /// </exception>
    Task<BreweryPost?> GetFeaturedAsync(
        DateTime instantUtc,
        Guid? requestingUserId = null,
        CancellationToken cancellationToken = default
    );
}
