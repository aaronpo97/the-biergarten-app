using Biergarten.Api.Features.Locations.Repository;
using MediatR;

namespace Biergarten.Api.Features.Locations.Queries.GetCountry;

public class GetCountryHandler(ILocationRepository repository)
    : IRequestHandler<GetCountryQuery, Guid?>
{
    public Task<Guid?> Handle(GetCountryQuery request, CancellationToken cancellationToken) =>
        repository.GetCountryIdAsync(request.IsoCode, cancellationToken);
}
