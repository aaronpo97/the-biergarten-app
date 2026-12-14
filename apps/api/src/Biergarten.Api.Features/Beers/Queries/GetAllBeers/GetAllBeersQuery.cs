using Biergarten.Api.Features.Beers.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Beers.Queries.GetAllBeers;

/// <summary>
///     Requests one page of the beer posts of all breweries, ordered from newest to oldest.
/// </summary>
/// <param name="Limit">
///     Specifies the page size, from 1 to <see cref="BeerListLimits.MaxLimit" />;
///     <see langword="null" /> means <see cref="BeerListLimits.DefaultLimit" />.
/// </param>
/// <param name="Offset">
///     Specifies the number of results to skip; <see langword="null" /> means zero.
/// </param>
/// <param name="RequestingUserId">
///     The caller's user ID, when authenticated, so each result can include their own rating and
///     like; null for anonymous requests.
/// </param>
public record GetAllBeersQuery(int? Limit, int? Offset, Guid? RequestingUserId = null)
    : IRequest<IEnumerable<BeerDto>>;
