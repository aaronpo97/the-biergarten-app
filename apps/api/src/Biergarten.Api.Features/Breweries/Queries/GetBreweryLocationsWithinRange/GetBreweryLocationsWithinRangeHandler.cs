using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Breweries.Dtos;
using Biergarten.Api.Features.Breweries.Repository;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Queries.GetBreweryLocationsWithinRange;

/// <summary>
///     Handles proximity searches for brewery locations.
/// </summary>
public class GetBreweryLocationsWithinRangeHandler(IBreweryLocationRepository repository)
    : IRequestHandler<GetBreweryLocationsWithinRangeQuery, IEnumerable<BreweryWithLocationDto>>
{
    /// <summary>
    ///     Retrieves and maps nearby brewery locations.
    /// </summary>
    public async Task<IEnumerable<BreweryWithLocationDto>> Handle(
        GetBreweryLocationsWithinRangeQuery request,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<BreweryPost> breweries = await repository.GetAllLocationsWithinRange(
            new CoordinateData(request.Latitude, request.Longitude),
            request.RangeInMetres,
            cancellationToken
        );
        return breweries.Select(b => b.ToSimplifiedDto());
    }
}
