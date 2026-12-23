using Biergarten.Api.Features.Breweries.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Queries.GetFeaturedBrewery;

/// <summary>
///     Requests the brewery post that is featured now.
/// </summary>
/// <param name="RequestingUserId">
///     The caller's user ID, when authenticated, so the result can include their own rating;
///     null for anonymous requests.
/// </param>
/// <remarks>
///     The handler returns <see langword="null" /> when no brewery posts exist.
/// </remarks>
public record GetFeaturedBreweryQuery(Guid? RequestingUserId = null) : IRequest<BreweryDto?>;
