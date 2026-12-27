using Biergarten.Api.Features.Breweries.Repository;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Commands.FeatureBrewery;

/// <summary>
///     Features a brewery post for the current UTC day.
/// </summary>
/// <remarks>The result is the featured post, or the cause if the call features no post.</remarks>
public record FeatureBreweryCommand : IRequest<FeaturedBrewerySelectionResult>;
