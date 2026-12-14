using Biergarten.Api.Features.Beers.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Beers.Queries.GetBeerById;

/// <summary>
///     Requests a beer post by its identifier.
/// </summary>
/// <param name="BeerPostId">Identifies the beer post.</param>
/// <param name="RequestingUserId">
///     The caller's user ID, when authenticated, so the result can include their own rating and
///     like; null for anonymous requests.
/// </param>
/// <remarks>
///     The handler returns <see langword="null" /> when the post is absent.
/// </remarks>
public record GetBeerByIdQuery(Guid BeerPostId, Guid? RequestingUserId = null) : IRequest<BeerDto?>;
