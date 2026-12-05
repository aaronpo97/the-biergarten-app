using Biergarten.Api.Features.Beers.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Beers.Queries.GetAllBeerStyles;

/// <summary>
///     Requests beer styles ordered by name.
/// </summary>
/// <param name="Limit">Caps the result count; <see langword="null" /> disables the cap.</param>
/// <param name="Offset">
///     Specifies the number of results to skip; <see langword="null" /> means zero.
/// </param>
public record GetAllBeerStylesQuery(int? Limit, int? Offset) : IRequest<IEnumerable<BeerStyleDto>>;
