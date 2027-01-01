using Biergarten.Api.Features.Locations.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Locations.Queries.GetCityById;

/// <summary>Requests a city by its ID.</summary>
/// <remarks>The result is <see langword="null" /> when the city does not exist.</remarks>
public record GetCityByIdQuery(Guid CityId) : IRequest<CityDto?>;
