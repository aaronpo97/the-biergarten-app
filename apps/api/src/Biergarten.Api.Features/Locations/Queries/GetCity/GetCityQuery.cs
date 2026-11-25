using MediatR;

namespace Biergarten.Api.Features.Locations.Queries.GetCity;

public record GetCityQuery(string CityName, string StateProvinceIsoCode) : IRequest<Guid?>;
