using Biergarten.Api.Features.Locations.Repository;
using MediatR;

namespace Biergarten.Api.Features.Locations.Commands.CreateCountry;

public class CreateCountryHandler(ILocationRepository repository)
    : IRequestHandler<CreateCountryCommand, int>
{
    public Task<int> Handle(CreateCountryCommand request, CancellationToken cancellationToken) =>
        repository.CreateCountryAsync(request.CountryName, request.IsoCode, cancellationToken);
}
