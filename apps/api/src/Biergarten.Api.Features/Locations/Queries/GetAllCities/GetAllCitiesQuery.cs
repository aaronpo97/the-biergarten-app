using Biergarten.Api.Features.Locations.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Locations.Queries.GetAllCities;

/// <summary>Requests cities ordered by name.</summary>
/// <param name="Limit">
///     Limits the number of results. The value <see langword="null" /> means no limit.
/// </param>
/// <param name="Offset">
///     The number of results to skip. The value <see langword="null" /> means zero.
/// </param>
public record GetAllCitiesQuery(int? Limit, int? Offset) : IRequest<IEnumerable<CityDto>>;
