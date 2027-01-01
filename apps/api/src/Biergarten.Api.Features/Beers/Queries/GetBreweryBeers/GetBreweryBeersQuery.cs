using Biergarten.Api.Features.Beers.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Beers.Queries.GetBreweryBeers;

/// <summary>
///     Requests one page of the beer posts of one brewery, ordered from newest to oldest.
/// </summary>
/// <param name="Limit">
///     Specifies the page size, from 1 to <see cref="BeerListLimits.MaxLimit" />. The value
///     <see langword="null" /> means <see cref="BeerListLimits.DefaultLimit" />.
/// </param>
/// <param name="Offset">
///     Specifies the number of results to skip. The value <see langword="null" /> means zero.
/// </param>
/// <param name="RequestingUserId">
///     The user ID of the authenticated caller. The value <see langword="null" /> means an
///     anonymous request. Each result contains the rating and like of this user.
/// </param>
public record GetBreweryBeersQuery(
    Guid BreweryPostId,
    int? Limit,
    int? Offset,
    Guid? RequestingUserId = null
) : IRequest<IEnumerable<BeerDto>>;
