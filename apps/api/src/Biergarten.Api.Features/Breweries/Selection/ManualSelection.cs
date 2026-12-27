using Biergarten.Api.Features.Breweries.Repository;

namespace Biergarten.Api.Features.Breweries.Selection;

/// <summary>
///     Features a specified brewery post.
/// </summary>
/// <remarks>This class is not registered, because no caller supplies a brewery post ID.</remarks>
public class ManualSelection(IFeaturedBreweryRepository repository, Guid breweryPostId)
    : IFeaturedBrewerySelectionStrategy
{
    /// <inheritdoc />
    public async Task<FeaturedBrewerySelectionResult> SelectAsync(
        DateTime instantUtc,
        CancellationToken cancellationToken = default
    )
    {
        await repository.FeatureManualAsync(breweryPostId, instantUtc, cancellationToken);
        return FeaturedBrewerySelectionResult.Featured(breweryPostId);
    }
}
