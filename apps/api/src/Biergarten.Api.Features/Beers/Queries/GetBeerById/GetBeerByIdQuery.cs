using Biergarten.Api.Features.Beers.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Beers.Queries.GetBeerById;

/// <summary>
///     Requests a beer post by its identifier.
/// </summary>
/// <param name="RequestingUserId">
///     The user ID of the authenticated caller. The value <see langword="null" /> means an
///     anonymous request. The result contains the rating and like of this user.
/// </param>
/// <remarks>
///     The handler returns <see langword="null" /> when the post is absent.
/// </remarks>
public record GetBeerByIdQuery(Guid BeerPostId, Guid? RequestingUserId = null) : IRequest<BeerDto?>;
