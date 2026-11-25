using MediatR;

namespace Biergarten.Api.Features.Locations.Queries.GetStateProvince;

public record GetStateProvinceQuery(string IsoCode) : IRequest<Guid?>;
