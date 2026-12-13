using Biergarten.Api.Features.Beers.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Beers.Queries.GetBeerComments;

/// <summary>
///     Requests one page of the comments on a beer post, ordered from newest to oldest.
/// </summary>
/// <param name="BeerPostId">Identifies the beer post.</param>
/// <param name="Limit">
///     Specifies the page size, from 1 to <see cref="BeerListLimits.MaxLimit" />;
///     <see langword="null" /> means <see cref="BeerListLimits.DefaultLimit" />.
/// </param>
/// <param name="Offset">
///     Specifies the number of results to skip; <see langword="null" /> means zero.
/// </param>
public record GetBeerCommentsQuery(Guid BeerPostId, int? Limit, int? Offset)
    : IRequest<IEnumerable<BeerCommentDto>>;
