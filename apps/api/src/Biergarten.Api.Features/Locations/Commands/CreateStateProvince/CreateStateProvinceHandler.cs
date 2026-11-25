using Biergarten.Api.Features.Locations.Repository;
using MediatR;

namespace Biergarten.Api.Features.Locations.Commands.CreateStateProvince;

public class CreateStateProvinceHandler(ILocationRepository repository)
    : IRequestHandler<CreateStateProvinceCommand, Guid>
{
    public Task<Guid> Handle(
        CreateStateProvinceCommand request,
        CancellationToken cancellationToken
    ) =>
        repository.CreateStateProvinceAsync(
            request.StateProvinceName,
            request.IsoCode,
            request.CountryId,
            cancellationToken
        );
}
