using Biergarten.Api.Features.Locations.Dtos;
using Biergarten.Api.Features.Locations.Repository;
using MediatR;

namespace Biergarten.Api.Features.Locations.Queries.GetCityById;

public class GetCityByIdHandler(ILocationRepository repository)
    : IRequestHandler<GetCityByIdQuery, CityDto?>
{
    public Task<CityDto?> Handle(GetCityByIdQuery request, CancellationToken cancellationToken) =>
        repository.GetCityByIdAsync(request.CityId, cancellationToken);
}
