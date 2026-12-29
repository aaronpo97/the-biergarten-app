using Biergarten.Api.Features.Locations.Repository;
using MediatR;

namespace Biergarten.Api.Features.Locations.Commands.CreateCity;

public class CreateCityHandler(ILocationRepository repository)
    : IRequestHandler<CreateCityCommand, int>
{
    public Task<int> Handle(CreateCityCommand request, CancellationToken cancellationToken) =>
        repository.CreateCityAsync(request.CityName, request.StateProvinceId, cancellationToken);
}
