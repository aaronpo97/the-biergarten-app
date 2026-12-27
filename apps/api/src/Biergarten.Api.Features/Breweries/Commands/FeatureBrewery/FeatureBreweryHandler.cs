using Biergarten.Api.Features.Breweries.Repository;
using Biergarten.Api.Features.Breweries.Selection;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Commands.FeatureBrewery;

/// <summary>
///     Handles <see cref="FeatureBreweryCommand" /> with the configured selection strategy.
/// </summary>
public class FeatureBreweryHandler(
    IFeaturedBrewerySelectionStrategy strategy,
    TimeProvider timeProvider
) : IRequestHandler<FeatureBreweryCommand, FeaturedBrewerySelectionResult>
{
    /// <inheritdoc />
    public Task<FeaturedBrewerySelectionResult> Handle(
        FeatureBreweryCommand request,
        CancellationToken cancellationToken
    ) => strategy.SelectAsync(timeProvider.GetUtcNow().UtcDateTime, cancellationToken);
}
