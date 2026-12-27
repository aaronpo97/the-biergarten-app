using Biergarten.Api.Features.Breweries.Repository;

namespace Biergarten.Api.Features.Breweries.Selection;

/// <summary>
///     Features a random brewery post that is not in cooldown.
/// </summary>
public class RandomSelection(
    IFeaturedBreweryRepository repository,
    FeaturedBrewerySelectionOptions options
) : IFeaturedBrewerySelectionStrategy
{
    /// <summary>
    ///     The key and setting value of this strategy.
    /// </summary>
    public const string Name = "Random";

    /// <inheritdoc />
    public Task<FeaturedBrewerySelectionResult> SelectAsync(
        DateTime instantUtc,
        CancellationToken cancellationToken = default
    ) => repository.FeatureRandomAsync(instantUtc, options.CooldownDays, cancellationToken);
}
