using Biergarten.Api.Features.Breweries.Repository;

namespace Biergarten.Api.Features.Breweries.Selection;

/// <summary>
///     Selects a brewery post and features it for one UTC day.
/// </summary>
public interface IFeaturedBrewerySelectionStrategy
{
    /// <summary>
    ///     Features a brewery post for the UTC day of an instant. If the day has a featured
    ///     brewery, that brewery stays.
    /// </summary>
    /// <returns>The featured post, or the cause if this call features no post.</returns>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown by a strategy with a specified post if that post does not exist.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ConflictException">
    ///     Thrown by a strategy with a specified post if the day has a featured brewery, because
    ///     the call cannot do what the caller specified.
    /// </exception>
    Task<FeaturedBrewerySelectionResult> SelectAsync(
        DateTime instantUtc,
        CancellationToken cancellationToken = default
    );
}
