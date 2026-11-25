using Biergarten.Api.Features.Locations.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Locations.Queries.GetCityById;

public record GetCityByIdQuery(Guid CityId) : IRequest<CityDto?>;
