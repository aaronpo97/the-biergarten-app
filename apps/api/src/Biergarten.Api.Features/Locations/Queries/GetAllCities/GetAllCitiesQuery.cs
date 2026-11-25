using Biergarten.Api.Features.Locations.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Locations.Queries.GetAllCities;

public record GetAllCitiesQuery(int? Limit, int? Offset) : IRequest<IEnumerable<CityDto>>;
