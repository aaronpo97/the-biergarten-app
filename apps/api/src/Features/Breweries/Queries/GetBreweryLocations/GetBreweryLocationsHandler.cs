using Biergarten.Api.Domain.Entities;
using Features.Breweries.Dtos;
using Features.Breweries.Repository;
using MediatR;

namespace Features.Breweries.Queries.GetBreweryLocations;

/// <summary>
///     Handles queries for brewery posts with locations.
/// </summary>
public class GetBreweryLocationsHandler(IBreweryRepository repository)
    : IRequestHandler<GetBreweryLocationsQuery, IEnumerable<BreweryWithLocationDto>>
{
    /// <summary>
    ///     Retrieves and maps every brewery post that has a location.
    /// </summary>
    public async Task<IEnumerable<BreweryWithLocationDto>> Handle(
        GetBreweryLocationsQuery request,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<BreweryPost> breweries = await repository.GetAllLocations(cancellationToken);
        return breweries.Select(b => b.ToSimplifiedDto());
    }
}
