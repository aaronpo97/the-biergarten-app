using Biergarten.Api.Features.Beers.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Beers.Queries.GetAllBeerStyles;

/// <summary>
///     Requests beer styles ordered by name.
/// </summary>
/// <param name="Limit">
///     Limits the number of results. The value <see langword="null" /> means no limit.
/// </param>
/// <param name="Offset">
///     Specifies the number of results to skip. The value <see langword="null" /> means zero.
/// </param>
public record GetAllBeerStylesQuery(int? Limit, int? Offset) : IRequest<IEnumerable<BeerStyleDto>>;
