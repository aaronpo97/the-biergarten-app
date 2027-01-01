using Biergarten.Api.Features.Breweries.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Queries.GetAllBreweries;

/// <summary>
///     Requests brewery posts ordered from newest to oldest.
/// </summary>
/// <param name="Limit">
///     Limits the number of results. The value <see langword="null" /> means no limit.
/// </param>
/// <param name="Offset">
///     Specifies the number of results to skip. The value <see langword="null" /> means zero.
/// </param>
public record GetAllBreweriesQuery(int? Limit, int? Offset) : IRequest<IEnumerable<BreweryDto>>;
