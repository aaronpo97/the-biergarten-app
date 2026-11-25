using Biergarten.Api.Features.Breweries.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Queries.GetBreweryById;

/// <summary>
///     Requests a brewery post by its identifier.
/// </summary>
/// <param name="RequestingUserId">
///     The caller's user ID, when authenticated, so the result can include their own rating;
///     null for anonymous requests.
/// </param>
/// <remarks>
///     The handler returns <see langword="null" /> when the post is absent.
/// </remarks>
public record GetBreweryByIdQuery(Guid BreweryPostId, Guid? RequestingUserId = null)
    : IRequest<BreweryDto?>;
