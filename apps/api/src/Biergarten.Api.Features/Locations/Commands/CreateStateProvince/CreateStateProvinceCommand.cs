using MediatR;

namespace Biergarten.Api.Features.Locations.Commands.CreateStateProvince;

public record CreateStateProvinceCommand(string StateProvinceName, string IsoCode, int CountryId)
    : IRequest<int>;
