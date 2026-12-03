using Biergarten.Api.Features.Beers.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Beers.Queries.GetBeerById;

/// <summary>
///     Requests a beer post by its identifier.
/// </summary>
/// <remarks>
///     The handler returns <see langword="null" /> when the post is absent.
/// </remarks>
public record GetBeerByIdQuery(Guid BeerPostId) : IRequest<BeerDto?>;
