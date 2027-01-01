using Biergarten.Api.Features.Breweries.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Queries.GetBreweryById;

/// <summary>
///     Requests a brewery post by its identifier.
/// </summary>
/// <param name="RequestingUserId">
///     The user ID of the authenticated caller. The value <see langword="null" /> means an
///     anonymous request. The result contains the rating of this user.
/// </param>
/// <remarks>
///     The handler returns <see langword="null" /> when the post is absent.
/// </remarks>
public record GetBreweryByIdQuery(Guid BreweryPostId, Guid? RequestingUserId = null)
    : IRequest<BreweryDto?>;
