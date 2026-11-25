using Biergarten.Api.Features.Breweries.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Queries.GetBreweryLocations;

/// <summary>
///     Requests brewery posts that include a location.
/// </summary>
public record GetBreweryLocationsQuery : IRequest<IEnumerable<BreweryWithLocationDto>>;
